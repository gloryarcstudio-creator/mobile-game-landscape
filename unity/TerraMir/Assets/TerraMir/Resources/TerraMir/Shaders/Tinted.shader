// Residents' bodies and heads, like the prototype's MeshLambertMaterial with a colour per instance
// (bodyMesh.setColorAt): Lambert lighting from ThreeLambert.cginc, one colour per instance, linear.
Shader "TerraMir/Tinted"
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
            float3 worldPos;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb;
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
