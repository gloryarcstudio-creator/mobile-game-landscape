// The sky of a walk (step U903, Runtime/HeavenView, colours by Core/Heaven): from the mist's colour at the horizon up to the sky's own, warm round a low sun, the sun or the moon, and the clouds of the picture
// that Core/Heaven paints: red is how deep inside a cloud a point lies, green how much light it gets there, blue the thin high clouds. Drawn after the land and before all that is seen through.
Shader "TerraMir/Heaven"
{
    Properties
    {
        _MainTex ("Clouds", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "Queue" = "Geometry+480" "RenderType" = "Background" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Comet.cginc"

            sampler2D _MainTex;
            float4 _Low, _High, _Glow, _Lit, _Dim, _Disc;   // linear; _Glow.w how strong it is; _Disc.w how much of the sun or the moon there is
            float4 _Way, _Bite;                              // to the sun or the moon; w: 0 the sun, 1 the moon. _Bite: how far aside of the moon the dark disc lies that makes it a sickle
            float4 _Cover;                                   // from which depth on a point is cloud, over how much more it grows dense, how much there is of the thin clouds, how far the clouds have gone round

            float4 _Comet, _CometTail;                       // step U1168: the way to its head; w: how bright. Which way its tail goes from there; w: how long it is (radians)

            struct appdata { float4 vertex : POSITION; float4 texcoord : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float3 way : TEXCOORD0; float3 at : TEXCOORD1; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.way = v.vertex.xyz;
                o.at = float3(v.texcoord.x + _Cover.w, v.texcoord.y, v.texcoord.z);
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float3 way = normalize(i.way); float up = saturate(way.y), down = 1 - up;
                float toward = saturate(dot(way, _Way.xyz)), height = 1 - down * down * down;
                float3 sky = lerp(_Low.rgb, _High.rgb, height);
                float warm = _Glow.w * (.35 + .65 * toward * toward) * exp(-up * 5) * saturate(way.y * 14 + .7);
                sky = lerp(sky, _Glow.rgb, warm);

                float halo = toward * toward; halo *= halo; halo *= halo; halo *= halo; halo *= halo;      // to the 32nd
                float within = saturate(1 - dot(way - _Way.xyz, way - _Way.xyz) * 230);                              // 1 in the middle, 0 at four degrees
                float disc = smoothstep(.5, .54, within); float3 off = way - _Way.xyz - _Bite.xyz;
                disc *= 1 - _Way.w * .97 * smoothstep(.5, .56, saturate(1 - dot(off, off) * 230));                // the moon is a sickle
                sky += _Disc.rgb * _Disc.w * (halo * lerp(.35, .05, _Way.w) + within * within * lerp(.3, .05, _Way.w));
                sky = lerp(sky, _Disc.rgb, disc * _Disc.w);

                float3 c = tex2D(_MainTex, float2(i.at.x, clamp(i.at.y, .004, .996))).rgb;
                float thin = c.b * _Cover.z * i.at.z; sky = lerp(sky, _Lit.rgb, thin * .55);
                UNITY_BRANCH if (_Comet.w > 0)                                                                    // the comet: the clouds go before it (Comet.cginc)
                {
                    float3 far = way - _Comet.xyz; float3 side = cross(_Comet.xyz, _CometTail.xyz);
                    sky += CometLight(dot(far, _CometTail.xyz) / _CometTail.w, dot(far, side) / _CometTail.w, length(far)) * _Comet.w * (1 - thin * .7) * saturate(up * 14);
                }
                float cloud = smoothstep(_Cover.x, _Cover.x + _Cover.y, c.r) * i.at.z;
                float3 col = lerp(_Dim.rgb, _Lit.rgb, c.g); col = lerp(col, _Low.rgb, exp(-up * 11) * .62);
                col += _Disc.rgb * _Disc.w * halo * .25 * (1 - _Way.w);
                sky = lerp(sky, col, cloud);

                sky += (frac(sin(dot(i.pos.xy, float2(12.9898, 78.233))) * 43758.5453) - .5) / 255;               // no steps in the smooth part
                return float4(sky, 1);
            }
            ENDCG
        }
    }
}
