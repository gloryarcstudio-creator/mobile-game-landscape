// A ring on the water (step U742) on a quad that lies on it: a crest and two weaker ones that follow it, light where they lean away from the camera and the sky shines in them, dark where
// they lean toward it and the deep water shows. The matrix's x axis is as long as half the quad, its y axis as the width of a wave. In the instance's linear colour with its opacity,
// no depth writes, fogged, dimmer in the evening.
Shader "TerraMir/Ripple"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+2" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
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

            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float2 lit : TEXCOORD1; half4 color : COLOR; UNITY_FOG_COORDS(2) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float reach = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20)), wide = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21));
                float3 mid = float3(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, unity_ObjectToWorld._m23);
                o.uv = float4(v.vertex.xz * reach, reach - wide * 2.6, wide);
                float2 away = normalize(mid.xz - _WorldSpaceCameraPos.xz + float2(.001, 0)); o.lit = normalize(away + .55 * float2(away.y, -away.x));
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float r = length(i.uv.xy); float2 dir = i.uv.xy / max(r, 1e-4);
                float d = (r - i.uv.z * (1 + .025 * dir.x * dir.y)) / i.uv.w; float3 x = d + float3(0, 2.5, 5), h = exp(-x * x) * float3(1, .5, .22);
                float crest = h.x + h.y + h.z, slope = dot(h, x) * 2.2;
                float lean = slope * dot(dir, i.lit), light = saturate(lean) * .9 + crest * .3, dark = saturate(-lean) * .42;
                half4 o = half4((i.color.rgb * light * (1 - _Night * .7) + float3(.012, .085, .105) * dark) / (light + dark + 1e-4), (1 - (1 - saturate(light)) * (1 - dark)) * i.color.a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
