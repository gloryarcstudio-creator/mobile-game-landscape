// A living flame (step U724) on a quad that faces the camera, its foot at the quad's lower edge. Step U1028: five tongues that rise and sink each in its own time, bent by two winds of noise that
// run up through them, and now and then a lick torn off above; from a pale heart through yellow and orange to a red rim. On a wide quad the tongues stand side by side as over a heap of logs, on a
// narrow one they are one torch. The instance's own number, 1 and more, is the length of its matrix's z axis, so that no two burn alike.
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
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float spread : TEXCOORD2; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float own = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                o.uv = float4(v.uv.x * 2 - 1, v.uv.y, own, smoothstep(.30, .75, -UnityObjectToViewPos(float4(0, 0, 0, 1)).z));      // step U912: a flame right before the lens of a walk hides nothing
                if (_LeafSight.w > 0) o.uv.w *= .12 + .88 * Aside(mul(unity_ObjectToWorld, float4(0, v.vertex.y * .5, 0, 1)).xyz);      // step U1097: nor does one between the camera and whoever it goes with
                o.pos = UnityObjectToClipPos(v.vertex);
                // the quad leans back with the camera; its depth is that of a flame standing upright, or a bank behind the fire would cut its top off
                float high = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21));
                o.spread = smoothstep(.40, .85, length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20)) / high);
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

            // one tongue: 1 along its middle, 0 at its rim; c: where it stands, h: how high, w: how wide
            float tongue(float x, float y, float c, float h, float w, float seed, float t)
            {
                h *= .66 + .52 * noise(float2(seed, t * 1.9 + seed)); float v = min(1, y / h), wide = w * 1.12 * pow(1 - v + .0001, .72) * (.50 + 2 * v * (1.15 - v));
                return y < h ? 1 - abs(x - c * (.80 - .18 * v)) / max(.01, wide) : -9;
            }

            half4 frag(v2f i) : SV_Target
            {
                float y = i.uv.y, s = i.spread, x = i.uv.x * (.58 + .42 * s), t = fmod(_Time.y, 100), own = i.uv.z * 5.7;
                float slow = noise(float2(x * 1.1 + own, y * 1.6 - t * 1.4)) - .5, quick = noise(float2(x * 3 + own * 2, y * 4 - t * 2.9)) - .5, bent = x + (slow * .70 + quick * .34) * pow(y + .0001, .9) * (.5 + .5 * s);
                float f = tongue(bent, y, .02 * s, .96, .34, own, t); f = max(f, tongue(bent, y, -.29 * s, .74, .27, own + 7.3, t)); f = max(f, tongue(bent, y, .33 * s, .66, .27, own + 14.6, t));
                f = max(f, tongue(bent, y, -.60 * s, .44, .20, own + 21.9, t)); f = max(f, tongue(bent, y, .62 * s, .48, .20, own + 29.2, t));
                float way = t * .62 + i.uv.z * .37, p = way - floor(way), size = .085 * sin(3.14159 * min(1, p * 1.15)), side = (noise(float2(floor(way) * 3.7 + own, .5)) - .5) * .7 * s * (1 - .2 * p), up = y - .66 - .40 * p;      // the lick
                float2 off = float2(bent - side, up * (up > 0 ? 1.04 : .64)); f = max(f, (1 - length(off) / max(.004, size)) * .8);
                float a = smoothstep(0, .13, f) * smoothstep(-.005, .09, y - (.20 * x * x + .10 * (quick + .5)) * s) * smoothstep(1, .93, y) * i.uv.w, heat = f * (.86 - .66 * y) + .26 * (1 - y) - .20 + quick * .42;
                float3 c = lerp(float3(.90, .11, .012), float3(1, .36, .035), smoothstep(-.06, .16, heat)); c = lerp(c, float3(1, .68, .14), smoothstep(.16, .50, heat)); c = lerp(c, float3(1, .92, .55), smoothstep(.52, .92, heat));
                half4 o = half4(c * 1.2, a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
