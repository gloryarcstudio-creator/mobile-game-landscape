// A soft puff of smoke or steam (step U723) on a quad that faces the camera: a round cloud whose rim is eaten away by slowly moving noise, lit from above, in the
// instance's linear colour with its opacity. The instance's own number, 1 and more, is the length of its matrix's z axis (as in Cloud.shader), so that no two look
// the same. No depth writes, fogged, darker in the evening like the clouds.
Shader "TerraMir/Puff"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+4" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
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

            float3 _Night;
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; half4 color : COLOR; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float own = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                o.uv = float3(v.uv * 2 - 1, own);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = UNITY_ACCESS_INSTANCED_PROP(Props, _Color); float wide = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                o.color.a *= smoothstep(min(.5, wide * 1.5), min(2.2, wide * 5), -UnityObjectToViewPos(float4(0, 0, 0, 1)).z);      // step U912: nor does smoke; step U1036: a small puff may come nearer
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
                float2 p = i.uv.xy, at = p * 1.9 + float2(i.uv.z * 7.3, i.uv.z * 3.1 - _Time.y * .22);
                float n = noise(at) * .65 + noise(at * 2.3 + 5) * .35, r = length(p) + (.5 - n) * .75;
                float a = 1 - smoothstep(.12, .92, r); a *= 1 - smoothstep(.8, 1, length(p));
                float3 c = i.color.rgb * lerp(.74, 1.06, saturate(.55 + p.y * .5 + (n - .5) * .7)) * (1 - _Night * .85);
                half4 o = half4(c, a * i.color.a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
