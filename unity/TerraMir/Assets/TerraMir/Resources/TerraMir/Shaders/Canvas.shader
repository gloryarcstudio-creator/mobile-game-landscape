// Step U1029: a picture on an easel (Core/Canvases). The texture keeps the root of the linear colour and, in alpha, when each dab of paint is put there; _Color.x (0..1, one for each easel) is how far the painter is; _Color.y: so much of the sky shines through the cloth (step U1239: the sail of a kite).
Shader "TerraMir/Canvas"
{
    Properties
    {
        _MainTex ("The picture", 2D) = "white" {}
        _Color ("How much is painted (x), how clear the cloth is (y)", Vector) = (1, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        sampler2D _MainTex;

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
        UNITY_INSTANCING_BUFFER_END(Props)

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 paint = tex2D(_MainTex, IN.uv_MainTex);
            float4 how = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
            clip(how.x - paint.a);
            o.Albedo = paint.rgb * paint.rgb;
            o.Emission = o.Albedo * how.y;
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
}
