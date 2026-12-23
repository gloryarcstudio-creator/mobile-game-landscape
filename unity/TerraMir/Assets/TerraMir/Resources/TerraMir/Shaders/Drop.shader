// A drop of water (step U729) on a quad that faces the camera: clear in the middle, denser and darker towards the top of its rim, the light gathered at its foot, a bright spot where the
// sun meets it; or a glint, a soft star of four rays. The length of the matrix's z axis says which: 1 a drop, 2 a star. In the instance's linear colour with its opacity, no depth writes,
// fogged; a drop is darker in the evening.
Shader "TerraMir/Drop"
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

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; half4 color : COLOR; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float kind = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                o.uv = float3(v.uv * 2 - 1, kind);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv.xy, q = abs(p); float r = length(p);
                float rays = exp(-q.x * 13) * pow(saturate(1 - q.y), 1.6) + exp(-q.y * 13) * pow(saturate(1 - q.x), 1.6), star = saturate(rays * .85 + exp(-r * r * 26));
                float rim = smoothstep(.3, .92, r), foot = smoothstep(.5, .85, r) * saturate(dot(p, float2(.5, -.85))), spot = 1 - smoothstep(.13, .36, length(p - float2(-.28, .36)));
                float3 c = i.color.rgb * lerp(1.05, .55, rim * saturate(.6 + p.y * .7)) + foot * .5; c = lerp(c, float3(1, 1, 1), spot) * (1 - _Night * .7);
                float a = max(max(lerp(.3, .78, rim), foot), spot) * (1 - smoothstep(.8, 1, r));
                float two = step(1.5, i.uv.z);
                half4 o = half4(lerp(c, i.color.rgb, two), lerp(a, star, two) * i.color.a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
