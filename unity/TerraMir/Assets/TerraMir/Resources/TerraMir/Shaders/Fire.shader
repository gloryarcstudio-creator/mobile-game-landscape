// A living flame (step U724) on a quad that faces the camera, its foot at the quad's lower edge: a tongue that narrows upwards, sways and is torn by noise rising
// through it, from a pale core through yellow to a red rim. The instance's own number, 1 and more, is the length of its matrix's z axis, so that no two burn alike.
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

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float own = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                o.uv = float4(v.uv.x * 2 - 1, v.uv.y, own, smoothstep(.5, 2.2, -UnityObjectToViewPos(float4(0, 0, 0, 1)).z));      // step U912: a flame right before the lens of a walk hides nothing
                o.pos = UnityObjectToClipPos(v.vertex);
                // the quad leans back with the camera; its depth is that of a flame standing upright, or a bank behind the fire would cut its top off
                float high = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21));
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

            half4 frag(v2f i) : SV_Target
            {
                float y = i.uv.y, t = fmod(_Time.y, 100) * 1.0, own = i.uv.z * 5.7;
                float slow = noise(float2(own, y * 1.6 - t * 1.7)) - .5, quick = noise(float2(i.uv.x * 2.6 + own, y * 3.4 - t * 3.3));
                float x = i.uv.x + slow * 1.1 * y, wide = .72 * pow(saturate(1 - y), .7) * smoothstep(-.12, .22, y);
                float f = 1 - abs(x) / max(.02, wide) - y * (1 - quick) * 1.15 + .12;
                float a = smoothstep(0, .3, f) * smoothstep(0, .06, y) * i.uv.w;
                float3 c = lerp(float3(1, .22, .03), float3(1, .58, .10), smoothstep(.08, .55, f)); c = lerp(c, float3(1, .90, .48), smoothstep(.5, 1.05, f - y * .3));
                half4 o = half4(c * 1.25, a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
