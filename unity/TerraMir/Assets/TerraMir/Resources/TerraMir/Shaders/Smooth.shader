// Bushes and boulders, like the prototype's matSmooth: Lambert with vertex colours, drawn with instancing.
Shader "TerraMir/Smooth"
{
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        struct Input
        {
            float4 color : COLOR;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = IN.color.rgb;
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
