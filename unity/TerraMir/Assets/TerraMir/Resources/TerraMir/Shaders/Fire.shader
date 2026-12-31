// A living flame (step U724) on a quad that faces the camera, its foot at the quad's lower edge. Step U1174: three tongues that flow into one another, bent by noise that runs upwards
// and eats at their rims, and now and then a lick torn off above; from a pale heart through yellow and orange to a red rim. On a wide quad it is a heap of logs that burns, on a narrow one a torch.
// Sparks fly up out of it, above the quad's height too (REACH). The instance's own number, 1 and more, is the length of its matrix's z axis, so that no two burn alike.
// Unlit and a little brighter than white, so that it glows; no depth writes, fogged.
Shader "TerraMir/Fire"
{
    SubShader
    {
        Tags { "Queue" = "Transparent+3" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Beside.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float2 shape : TEXCOORD2; UNITY_FOG_COORDS(1) };
            #define REACH float2(1.15, 1.5)

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o; v.vertex.xy *= REACH;
                float own = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                o.uv = float4((v.uv.x * 2 - 1) * REACH.x, v.uv.y * REACH.y, own, smoothstep(.30, .75, -UnityObjectToViewPos(float4(0, 0, 0, 1)).z));      // step U912: a flame right before the lens of a walk hides nothing
                if (_LeafSight.w > 0 && own < 90) o.uv.w *= .12 + .88 * Aside(mul(unity_ObjectToWorld, float4(0, v.vertex.y * .5, 0, 1)).xyz);      // step U1097: nor does one between the camera and whoever it goes with
                o.pos = UnityObjectToClipPos(v.vertex);
                // the quad leans back with the camera; its depth is that of a flame standing upright, or a bank behind the fire would cut its top off
                float high = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21)), wide = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                o.shape = float2(smoothstep(.40, .85, wide / high), wide * .5 / high);
                float4 axis = UnityObjectToClipPos(float4(0, v.vertex.y * unity_ObjectToWorld._m11 / high, v.vertex.y * high * unity_ObjectToWorld._m12 / (own * own), 1));   // straight up from the foot
                o.pos.z = axis.z / axis.w * o.pos.w;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float dice(float2 p) { p = frac(p * float2(.1031, .1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x * 17.17); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
                return lerp(lerp(dice(i), dice(i + float2(1, 0)), f.x), lerp(dice(i + float2(0, 1)), dice(i + float2(1, 1)), f.x), f.y);
            }

            // one tongue, a drop that is drawn out: 1 along its middle, 0 at its rim; c: where it stands, h: how high, w: half its width, lean: how far it bends to the middle, wild: how much it rises and sinks
            float tongue(float x, float y, float c, float h, float w, float lean, float wild, float seed, float t)
            {
                h *= 1 - wild * .5 + wild * noise(float2(seed, t * 2.3 + seed)); float v = saturate(y / h), foot = 1 - saturate(v / .26);
                return y < h ? 1 - abs(x - c * (1 - lean * v)) / max(.012, w * sqrt(max(.0001, 1 - foot * foot)) * (1 - saturate((v - .20) / .80))) : -3;
            }

            half4 frag(v2f i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, s = i.shape.x, t = fmod(_Time.y, 100), own = i.uv.z * 5.7, up = saturate(y);
                float sway = noise(float2(own, y * 1.3 - t * 1.25)) - .5, curl = noise(float2(x * 1.5 + own, y * 2.4 - t * 2.3)) - .5; x += (sway * .60 + curl * .80) * pow(up + .0001, .8) * (.45 + .55 * s);
                float one = tongue(x, y, .02 * s, 1, lerp(.42, .62, s), 0, .34, own, t), two = tongue(x, y, -.50 * s, .66, .36 * s + .01, .25, .6, own + 7.3, t), three = tongue(x, y, .52 * s, .60, .34 * s + .01, .25, .6, own + 14.6, t);
                float most = max(one, max(two, three)), f = most + log(exp((one - most) * 9) + exp((two - most) * 9) + exp((three - most) * 9)) / 9;      // they flow into one another
                float eaten = noise(float2(x * 2.6 + own * 3, y * 2.0 - t * 2.2)) * .6 + noise(float2(x * 5.2 + own, y * 4.2 - t * 3.9)) * .4; f -= (eaten - .30) * (.35 + 1.20 * up);
                float way = t * .62 + i.uv.z * .37, p = way - floor(way), size = .10 * smoothstep(.88, .66, i.shape.y) * sin(3.14159 * min(1, p * 1.15)), side = (noise(float2(floor(way) * 3.7 + own, .5)) - .5) * .6 * s * (1 - .2 * p), rise = y - .70 - .42 * p;      // a lick torn off above, none of a low fire under a pot
                float2 off = float2(x - side, rise * (rise > 0 ? .9 : .5)); f = max(f, (1 - length(off) / max(.004, size)) * .55);
                float a = smoothstep(0, .17, f) * smoothstep(-.01, .11, y), heat = f * (1.05 - .55 * up) + .10 * (1 - up);
                float3 c = lerp(float3(.86, .085, .010), float3(1, .31, .025), smoothstep(.04, .26, heat)); c = lerp(c, float3(1, .62, .10), smoothstep(.24, .54, heat)); c = lerp(c, float3(1, .90, .48), smoothstep(.54, .95, heat));
                // sparks: each climbs in its own time, swinging, and goes out
                float glow = 0;
                for (int k = 0; k < 4; k++)
                {
                    float go = t * (.46 + .05 * k) + k * .27 + own, q = frac(go), n = floor(go); float2 at = float2((dice(float2(n, k + 3)) - .5) * .9 * s + .10 * sin(t * 3.1 + k * 2 + own) * (q + .3), .34 + 1.10 * q) - float2(i.uv.x, y);
                    at.x *= i.shape.y; glow += smoothstep(.022, .006, length(at)) * (1 - q * q);
                }
                glow = saturate(glow) * step(.30, s); c = lerp(c, float3(1, .62, .16), glow * (1 - a)); a = max(a, glow);
                half4 o = half4(c * 1.2, a * i.uv.w);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
