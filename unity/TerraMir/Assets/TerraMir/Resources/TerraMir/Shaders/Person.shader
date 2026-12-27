// Step U819: the figures of the residents and children. As SmoothTint, but the colour of the instance (the cloth, the skin, the hair) is laid only
// on the corners whose alpha is 1: eyes, belts, aprons and boots (alpha 0) keep their own colour, and a person is one mesh for each part.
Shader "TerraMir/Person"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
        UNITY_INSTANCING_BUFFER_END(Props)

        struct Input
        {
            float4 color : COLOR;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = IN.color.rgb * lerp(float3(1, 1, 1), UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb, IN.color.a);
            o.Alpha = 1;
            o.Gloss = 1;
            o.Specular = .95;      // step U975, U1006: a face is no moonlit stone
        }
        ENDCG
    }
    FallBack "Diffuse"
}
