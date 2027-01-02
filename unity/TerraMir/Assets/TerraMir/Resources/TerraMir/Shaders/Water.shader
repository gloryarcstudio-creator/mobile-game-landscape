// Depth-aware coastal water for the perspective island camera.
Shader "TerraMir/Water"
{
    Properties
    {
        [NoScaleOffset] _Biomes ("Regional materials", 2D) = "black" {}
        _MapScale ("Inverse map size", Vector) = (.014286,.005882,0,0)
        _Ripples ("Moving sea surface", 2D) = "gray" {}
        _Shallow ("Lagoon", Color) = (0.105, 0.87, 0.78, 0.40)
        _Deep ("Open sea", Color) = (0.075, 0.385, 0.69, 0.985)
        _DepthRange ("Optical depth", Range(1, 15)) = 2.05
        _Reef ("Clear water over the reef: centre, half size", Vector) = (0,0,0,0)
        _ReefClear ("How clear it is", Range(0, 1)) = 0
        [NoScaleOffset] _SeaFloor ("Depth of the sea under each point, around it, and how much it differs there, 4 m in all", 2D) = "white" {}
        _SeaMap ("Its scale and offset", Vector) = (1,1,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "CoastalWater.cginc"
            #include "Dusk.cginc"
            #include "Rain.cginc"
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            sampler2D _Biomes;
            float4 _MapScale;
            sampler2D _Ripples;
            float4 _Shallow, _Deep;
            float _DepthRange;
            float4 _Reef;
            float _ReefClear;
            sampler2D _SeaFloor;
            float4 _SeaMap;
            float3 _Night;   // what the evening takes away of red, green and blue (0: nothing)
            // Step U905, on a walk only (Runtime/HeavenView): the sky over the horizon and how much of it the sea gives back (0 from above); the way to the sun or the moon and how strong its path on the sea is; its colour.
            float4 _SeaSky, _SeaSun, _SeaTint;
            // Step U976, from above: the way to the sun and how strong its glitter is (all 0: the page's sea).
            float4 _SeaDay;
            // Step U1271: the shells that burn over the bay just now (place, how bright), their colours; _BayOn 0: none.
            float4 _BayA, _BayB, _BayC, _BayD, _BayTintA, _BayTintB, _BayTintC, _BayTintD; float _BayOn;
            // Step U1277: the light of a lighthouse that somebody points: where it lies and which way it comes; half its length and its width, how bright it is (0: none).
            float4 _Beacon, _BeaconWide;
            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 screen : TEXCOORD0;
                float3 world : TEXCOORD1;
                float eye : TEXCOORD2;
            };
            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screen = ComputeScreenPos(o.pos);
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.eye = -UnityObjectToViewPos(v.vertex).z;
                return o;
            }
            // Step U934: how much a wave leans to the light, about 0 on the whole: two pictures of other sizes that move against one another, so that it never repeats and twinkles.
            float Glitter(float2 p, float2 dx, float2 dy, float size, float t)
            {
                float2x2 one = .97*size*float2x2(.86,.51,-.51,.86), two = 1.38*size*float2x2(.31,-.95,.95,.31);
                float a = tex2Dgrad(_Ripples, mul(one,p)+t*float2(.021,.034), mul(one,dx), mul(one,dy)).r;
                float b = tex2Dgrad(_Ripples, mul(two,p)+t*float2(-.037,.018), mul(two,dx), mul(two,dy)).r;
                return a+b-1.;
            }
            // what the sea gives back of one shell: a long path under it, as wide as the shell, torn by the waves. back: the way a ray goes on from a smooth sea
            float3 Shell(float4 from, float3 tint, float3 p, float3 back, float wave)
            {
                float3 to = from.xyz-p; float far = length(to.xz)+1e-4, side = dot(back.xz, float2(to.z,-to.x))/far/max(length(back.xz),1e-4), rise = atan2(to.y,far)-atan2(back.y,max(length(back.xz),1e-4));
                float wide = .055+1.15/(far+1.), high = rise > 0. ? .85 : .24, path = exp(-side*side/(wide*wide)-rise*rise/(high*high))*smoothstep(-1.5,1.5,dot(back.xz,to.xz)/max(length(back.xz),1e-4)); return tint*(from.w*path*(.42+1.70*smoothstep(.34-.30*path,.66-.30*path,wave)));
            }
            float4 Chance(float2 p) { float4 q = frac(p.xyxy*float4(.1031,.1030,.0973,.1099)); q += dot(q,q.wzxy+33.33); return frac((q.xxyz+q.yzzw)*q.zywx); }
            // Step U1084: a wave of the open sea that breaks for a moment: a white crest bent like a bow, a torn trail of foam behind it, then nothing. One in a cell of the sea at most, and at another place of it each
            // time. gust: how ruffled the sea is there; grain: a picture that tears the foam (its third colour is the net of light: lace).
            float Whitecap(float2 p, float t, float gust, float2 along, float2 across, float pixel)
            {
                const float2 CELL = float2(2.1,2.3); float2 q = float2(dot(p,float2(.995,.10)),dot(p,float2(-.10,.995)))/CELL; q.x += .5*frac(.5*floor(q.y))*2.; float2 id = floor(q);
                float when = t*.105+7.*Chance(id+3.7).x, age = frac(when); float4 luck = Chance(id+17.*frac(floor(when)*.618)+floor(when)*float2(3.,5.));
                float swells = smoothstep(0.,.09,age)*(1.-smoothstep(.20,.46,age)); swells *= smoothstep(-.10,.10,.10+.62*smoothstep(-.16,.18,gust)-luck.w); if (swells <= 0.) return 0.;
                float3 grain = tex2Dgrad(_Ripples,.61*p-.03*t,.61*along,.61*across).rgb, fine = tex2Dgrad(_Ripples,1.9*p.yx+.02*t,1.9*along.yx,1.9*across.yx).rgb;
                float2 o = (q-id-.5-(luck.xy-.5)*float2(.34,.34))*CELL; o.x -= 1.1*age-.25;
                float span = .30+.40*luck.z, v = o.y/span, body = saturate(1.-v*v), bow = o.x+.30*span*v*v*(1.4-luck.z)+.022*sin(o.y*13.+luck.x*6.3), back = max(0.,-bow)/(.13+.16*luck.z+.42*age);
                // a bright edge in front, frayed behind (step U1099: it was a ribbon as if cut out); behind it a veil under which the foam opens into lace, and is gone
                float full = saturate(1.-back); full *= body*swells; bow += (fine.x-.5)*.08*span;
                float front = saturate(1.+bow/((.030+.110*grain.x)*body*swells+.001+pixel)), edge = smoothstep(.10,.75,front*(1.35+1.6*(fine.y-.5))), net = max(grain.z*(.72+.56*fine.x),.9*fine.z), lace = smoothstep(.56-.60*full,1.04-.60*full,net+(grain.y-.5)*.7+.06)*smoothstep(.02,.34,full);
                return max(edge*smoothstep(0.,.25,body*swells),lace*(.10+.34*full)*(.35+1.3*fine.y)+.46*full*full*(.35+1.3*grain.y))*(1.-smoothstep(0.,.014+pixel,bow));
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float sceneDepth = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.screen)));
                float depth = max(0., sceneDepth - i.eye);
                // Convert optical-axis depth into vertical thickness at this pixel.
                float3 toCamera = _WorldSpaceCameraPos.xyz - i.world;
                float3 view = normalize(toCamera);
                depth *= abs(toCamera.y) / max(.001, i.eye);
                float2 wp = i.world.xz;
                // Step U684: past the edge of a bank that falls away from the camera the view goes on to the bottom of the sea; the depth under
                // the point itself grows evenly, so it leads the colour from the one to the other.
                float3 sounding = 4.*tex2D(_SeaFloor,float2(wp.x,-wp.y)*_SeaMap.xy+_SeaMap.zw).rgb;
                float under = sounding.r;
                float charted = step(.0001,_SeaMap.z);
                // Step U798: over the edge of a bank the water takes the colour of the depth around it, the same on both sides of the edge, and hides the bottom; not at the very shore, where it has to thin out.
                float brink = charted*smoothstep(.6,1.7,sounding.b), level = lerp(under,sounding.g,brink);
                // Step U897: the deeper it is, the closer the colour keeps to that depth: a third more on the far side of a bank was still seen as a line.
                depth = min(depth, under*lerp(1.3,1.05,charted*smoothstep(.7,1.7,under))+.06); brink *= smoothstep(.05,.24,depth); depth = lerp(depth,level,brink);
                // Step U773: behind the outline of a bank the depth along the view jumps, and the outline stood in the sea like a cut. Where the bottom itself is seen
                // (not a fish, a pile or a hull over it), deep water takes its colour from the depth under its own surface, which knows no jumps.
                float3 seen = _WorldSpaceCameraPos.xyz - toCamera*(sceneDepth/max(.001,i.eye));
                float over = 4.*tex2D(_SeaFloor,float2(seen.x,-seen.z)*_SeaMap.xy+_SeaMap.zw).r - (i.world.y-seen.y);
                float reef=_ReefClear*(1.-smoothstep(0.,2.4,length(max(abs(wp-_Reef.xy)-_Reef.zw,0.))));
                float thing = charted*smoothstep(.5,1.1,over)*smoothstep(.35,1.5,under)*(1.-reef), thin = depth;
                depth = lerp(depth, max(depth,under*.92), charted*(1.-reef)*smoothstep(.35,1.5,under));
                // The shelf keeps its broad turquoise.
                depth -= charted*.40*depth*smoothstep(.2,.8,depth)*exp(-.28*depth*depth);
                float2 chart = float2(wp.x,-wp.y)*_MapScale.xy;
                float3 zones = tex2D(_Biomes,chart).rgb;
                // Step U796: the cold blue of the snow lands went on in straight beams beyond the map's edge; the open sea is one sea.
                zones *= 1.-charted*smoothstep(0.,18.,length(max(abs(chart-.5)-.5,0.)/max(_MapScale.xy,1e-6)));
                float detail=1.-smoothstep(.105,.66,length(fwidth(wp)));
                float t=_Time.y;
                // Step U934: the wind strokes the sea in broad patches, stronger here and weaker there, and bends the swell: its picture no longer repeats in rows.
                float2 wind=tex2D(_Ripples,float2(.0131*wp.x+.0047*wp.y,.0118*wp.y-.0052*wp.x)+float2(.0013,-.0009)*t).xy-.5;
                float3 swell=tex2D(_Ripples,CoastSwellUV(wp,t)+.42*wind).rgb;
                float3 chop=tex2D(_Ripples,CoastChopUV(wp,t)-.36*wind.yx).rgb;
                detail*=saturate(.80+1.1*wind.x);
                float4 c=ShadeCoast(wp,t,depth,saturate(view.y),detail,zones.r,zones.b,
                                    swell,chop,_Shallow.rgb,_Deep.rgb,float2(_Shallow.a,_Deep.a),_DepthRange*(1.+1.3*reef));
                // A whale, a pile, a hull: a dark shape in the blue of the place, fainter the deeper it is; it used to shine like the shallows.
                c.a=lerp(c.a, lerp(.30,_Deep.a,smoothstep(0.,.86,1.-exp(-thin/_DepthRange)))*smoothstep(0.,.019,thin), thing);
                c.a=lerp(c.a, max(c.a,lerp(.89,.972,smoothstep(.65,1.15,under))), brink*(1.-thing)*(1.-reef));      // step U1129: a tenth of the pale sand was still a line
                // Step U796: over the deep nothing shines through any more: the made bottom ends eight cells beyond the map, and its end was a straight line in the blue.
                c.a=lerp(c.a,1.,charted*(1.-thing)*smoothstep(1.9,3.5,under));
                // The corals and fish are seen through it: thinner and a brighter turquoise than the shelf.
                c.rgb=lerp(c.rgb,float3(.012,.52,.60),.5*reef);
                c.a*=1.-.44*reef;
                // Step U1074: the shallows were an even turquoise and ended at the sand like cut paper. The sun draws its net of light on the bottom (two nets that slide over one another and are bent by the swell),
                // and where the water meets sand, a stone or a pile it breathes in a thin white rim with holes, a fainter one behind it.
                float2 dwx = ddx(wp), dwy = ddy(wp); float leans = length(float2(ddx(thin),ddy(thin)))/max(1e-5,sqrt(dot(dwx,dwx)+dot(dwy,dwy)));
                UNITY_BRANCH if (thin < 1.6 && detail > .01)
                {
                    float2 bend = (swell.xy-.5)*.13+(chop.yx-.5)*.045;
                    float one = tex2Dgrad(_Ripples, .171*wp+bend+t*float2(.0117,.0083), .171*dwx, .171*dwy).b;
                    float two = tex2Dgrad(_Ripples, .227*float2(wp.y,-wp.x)-bend.yx+t*float2(-.0099,.0137), .227*float2(dwx.y,-dwx.x), .227*float2(dwy.y,-dwy.x)).b;
                    float net = saturate(one*.62+two*.62)*(.35+.65*smoothstep(.30,.62,swell.x*.6+chop.y*.4));
                    float lit = net*smoothstep(.05,.30,thin)*(1.-smoothstep(.75,1.6,thin))*detail*(1.-.6*reef);
                    c.rgb += float3(.17,.25,.19)*lit; c.a = max(c.a, lit*.42);
                    UNITY_BRANCH if (thin < .30)
                    {
                        // Step U1107: from close by the rim was a white saw. It is foam now: whole at the water's edge, then it opens into lace (the net of light, small), and the lace is gone.
                        float blur = max(.021,.83*max(length(dwx),length(dwy))); float2 bent = tex2Dgrad(_Ripples, 1.7*wp, float2(2.*blur,0.), float2(0.,2.*blur)).rg-.5;
                        float2 fuv = .83*float2(wp.y,-wp.x)+(chop.xy-.5)*.10+bent.yx*.075+t*float2(.006,-.004);
                        float lace = tex2Dgrad(_Ripples, fuv, float2(blur,0.), float2(0.,blur)).b*.80+tex2Dgrad(_Ripples, 1.9*fuv.yx+.37, float2(1.3*blur,0.), float2(0.,1.3*blur)).b*.70;
                        float breath = sin(t*.62+.75*wp.x+.48*wp.y+2.6*wind.x), wide = max(.035,.105+.030*breath+(chop.y-.5)*.10+(swell.y-.5)*.06), out1 = saturate(thin/wide);
                        float rim = max(1.-smoothstep(.12,.42,out1+.25*(.3-lace)), smoothstep(.62*out1-.04,.62*out1+.20,lace)*(1.-smoothstep(.55,1.,out1))*.80);
                        float front = .170+.045*breath+(chop.y-.5)*.06+(swell.y-.5)*.04, second = (1.-smoothstep(0.,.050,abs(thin-front)))*smoothstep(.12,.42,lace)*smoothstep(.44,.58,swell.y)*.45;
                        // a stone's flat top a finger under the water is no shore
                        float froth = saturate(max(rim*.90,second))*smoothstep(0.,.010,thin)*saturate(detail*1.5)*(1.-smoothstep(.26,.62,thin/max(.02,leans)))*(1.-.8*smoothstep(.16,.36,under-thin));
                        c.rgb = lerp(c.rgb, float3(.76,.87,.84), froth); c.a = max(c.a, froth*.93);
                    }
                }
                // Step U1134: under the clouds the sea is greyer, and the drops of the rain draw their rings on it
                float pours = Rained(wp).y, dots = .7*length(fwidth(wp));
                UNITY_BRANCH if (pours > .01)
                {
                    float ring = Rings(wp, dots, pours);
                    c.rgb = lerp(c.rgb, dot(c.rgb,float3(.22,.50,.28))*float3(.80,1.03,1.10), .30*_Wet.y*(1.-_Wet.w)); c.rgb += float3(.21,.24,.24)*ring; c.a = max(c.a, saturate(abs(ring))*.45);
                }
                c.rgb=Dusky(c.rgb*(1.-_Night), .45)*(1.-.30*_Moonlit.w);
                float shine = 0.;
                float2 along = ddx(wp), across = ddy(wp);
                // Step U976: from above the open sea was one even blue. The wind lies on it in broad lanes, lighter where it ruffles the water and darker where it is smooth, and the sun glitters in the ruffled ones.
                float open = charted*smoothstep(.9,2.4,under)*saturate(4.*dot(_SeaDay.xyz,_SeaDay.xyz))*(1.-thing);
                float2 lane = tex2D(_Ripples,float2(.0061*wp.x+.0263*wp.y,.0322*wp.y-.0118*wp.x)+float2(-.0021,.0043)*t+.12*wind).xy-.5;
                UNITY_BRANCH if (open > .01)
                {
                    float gust = 1.1*lane.x+.9*wind.x+.35*lane.y;
                    c.rgb *= 1.+open*clamp(gust,-.45,.55)*float3(.90,.58,.24);
                    float wide = length(fwidth(wp)), caps = Whitecap(wp,t,gust,along,across,wide)*open*smoothstep(1.6,3.2,under)*(1.-smoothstep(.09,.22,wide));
                    c.rgb = lerp(c.rgb, Dusky(float3(.79,.90,.92)*(1.-_Night), .45)*(1.-.30*_Moonlit.w), .74*caps);
                    float3 back = float3(-view.x,view.y,-view.z);
                    float lit = _SeaDay.w*open*(.05+.95*pow(saturate(dot(back,_SeaDay.xyz)),6.))*smoothstep(-.12,.42,gust);
                    UNITY_BRANCH if (lit > .01)
                    {
                        float far = log2(max(length(toCamera),6.)/6.), near = floor(far), part = far-near;
                        float wave = Glitter(wp,along,across,2.*exp2(-near),t)*(1.-part)+Glitter(wp,along,across,exp2(-near),t)*part;
                        wave /= sqrt(part*part+(1.-part)*(1.-part));
                        c.rgb += float3(.95,.93,.82)*lit*smoothstep(.42,.66,wave);
                    }
                }
                if (_SeaSky.w > 0.)
                {
                    float graze = 1.-saturate(view.y);
                    c.rgb = lerp(c.rgb, _SeaSky.rgb, _SeaSky.w*.62*graze*graze*graze*graze*(.72+.56*swell.x));
                    // The path of a low light: glints on the slopes that face it, close together under it and scarce at the sides, on to the one who looks.
                    float below = saturate(dot(normalize(-view.xz+1e-5), normalize(_SeaSun.xz+1e-5)));
                    float path = exp((below-1.)*46.)*exp(-max(0.,view.y-_SeaSun.y)*3.4);
                    // Step U934: the swell's own picture repeats every few metres, and from a hill its glints lay in the sea like a knitted pattern. These keep their size in the picture, whatever the distance.
                    float far = log2(max(length(toCamera),6.)/6.), near = floor(far), part = far-near;
                    float wave = Glitter(wp,along,across,exp2(-near),t)*(1.-part)+Glitter(wp,along,across,exp2(-near-1.),t)*part;
                    wave = wave/sqrt(part*part+(1.-part)*(1.-part));      // two sizes at once are flatter than one
                    float glint = smoothstep(.28-.29*path, .46-.27*path, wave);
                    shine = saturate(_SeaSun.w*path*(.16+.95*glint)); c.rgb = lerp(c.rgb, _SeaTint.rgb, shine); c.a = lerp(c.a, 1., shine);
                    UNITY_BRANCH if (_BayOn > 0.)
                    {
                        float3 back = float3(-view.x,view.y,-view.z); float3 glow = Shell(_BayA,_BayTintA.rgb,i.world,back,wave)+Shell(_BayB,_BayTintB.rgb,i.world,back,wave)+Shell(_BayC,_BayTintC.rgb,i.world,back,wave)+Shell(_BayD,_BayTintD.rgb,i.world,back,wave);
                        glow *= .55+.45*graze; c.rgb += glow; c.a = max(c.a, saturate(.9*max(glow.r,max(glow.g,glow.b))));
                    }
                }
                UNITY_BRANCH if (_BeaconWide.z > 0.)
                {
                    float2 off = i.world.xz-_Beacon.xy, rel = float2(dot(off,_Beacon.zw),dot(off,float2(_Beacon.w,-_Beacon.z)))/max(_BeaconWide.xy,.01); float inside = saturate(1.-dot(rel,rel));
                    UNITY_BRANCH if (inside > 0.)
                    {
                        float spot = _BeaconWide.z*smoothstep(0.,.62,inside), crest = smoothstep(.24,.56,.6*Glitter(wp,along,across,.5,t)+.6*Glitter(wp,along,across,1.1,t));
                        c.rgb += float3(1.,.80,.46)*spot*(.17+.50*crest); c.a = max(c.a,.75*spot); shine = max(shine,spot*(.55+.45*crest));
                    }
                }
                // Fog per pixel from the eye depth: on Vulkan and Metal phones Unity fogs per vertex, and the sea
                // quad's corners behind the camera would push the fog onto the near water.
                #if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
                UNITY_CALC_FOG_FACTOR_RAW(i.eye);
                c.rgb = lerp(unity_FogColor.rgb, c.rgb, saturate(unityFogFactor + .6*shine));      // the path of the light is seen through the mist, up to the horizon
                #endif
                return c;
            }
            ENDCG
        }
    }
}
