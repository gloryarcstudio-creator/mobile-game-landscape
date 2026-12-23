// The fluff of the poplars (step U744) on quads: in the air a tuft that faces the camera, a soft heart with fine hairs round it; on the ground (_Flat 1) a flat wad of lint with a ragged rim,
// so that many of them make a drift. Each its own by its place in the matrix. In the material's linear colour with its opacity, no depth writes, fogged.
Shader "TerraMir/Tuft"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 1)
        _Flat ("On the ground", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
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

            float4 _Color; float _Flat;

            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float3 x = float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20), z = float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22), mid = float3(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, unity_ObjectToWorld._m23);
                float size = length(x); float2 p = v.vertex.xz; float3 on = normalize(_WorldSpaceCameraPos - mid), side = normalize(cross(float3(0, 1, 0), on) + float3(1e-5, 0, 0)), up = cross(on, side), turn = x / max(size, 1e-5);
                float3 at = mid + lerp((side * p.x + up * p.y) * size, x * p.x + z * p.y, _Flat) + on * .012 * _Flat;
                o.uv = float3(p / .06, frac(turn.x * 37.3 + turn.y * 11.7 + turn.z * 71.9) * 30);
                o.pos = UnityWorldToClipPos(at);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float dice(float2 p) { p = frac(p * float2(.1031, .1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x * 17.17); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
                return lerp(lerp(dice(i), dice(i + float2(1, 0)), f.x), lerp(dice(i + float2(0, 1)), dice(i + float2(1, 1)), f.x), f.y);
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv.xy, own = float2(i.uv.z, i.uv.z * 1.7 + 3); float r = length(p); float2 dir = p / max(r, 1e-4);
                float hairs = smoothstep(.42, .8, noise(dir * 3.1 + own + 20) * .6 + noise(dir * 7.3 + own * 2 + 40) * .4), air = saturate(exp(-r * r * 11) * .95 + hairs * saturate(1 - r) * .75);
                float rag = noise(p * 2.6 + own + 20) * .6 + noise(p * 6.1 + own + 50) * .4, wad = (1 - smoothstep(.3, .95, r + (.5 - rag) * .8)) * (.5 + .5 * smoothstep(.3, .6, rag));
                half4 o = half4(_Color.rgb * lerp(1, lerp(.78, 1.04, rag), _Flat), lerp(air, wad, _Flat) * _Color.a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
