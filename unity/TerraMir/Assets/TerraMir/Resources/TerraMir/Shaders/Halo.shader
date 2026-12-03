// A soft see-through halo, each with its own colour (step U224: the will-o'-the-wisps' bogH, a MeshBasicMaterial with bogTex at
// opacity .7, normal blending, no fog): the instance's linear colour, its alpha the vertex colour's red (the texture's fall-off
// from the centre) times the instance's alpha, both faces, no depth writes, no fog.
Shader "TerraMir/Halo"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 1)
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
            #include "UnityCG.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                float4 c = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                o.color = half4(c.rgb, c.a * v.color.r);
                return o;
            }

            half4 frag(v2f i) : SV_Target { return i.color; }
            ENDCG
        }
    }
}
