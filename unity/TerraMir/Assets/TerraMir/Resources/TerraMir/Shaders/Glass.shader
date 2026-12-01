// The greenhouse glass, like the prototype's ghGlassMat: Lambert with vertex colours, both sides, see-through (opacity
// .34), no depth writes, and a warm glow in the evening (its emissive, linear, set by StudioView in _Glow).
Shader "TerraMir/Glass"
{
    Properties
    {
        _Glow ("Emissive (linear)", Color) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        Cull Off
        ZWrite Off
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        fixed4 _Glow;

        struct Input
        {
            float4 color : COLOR;
            float face : VFACE;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = IN.color.rgb;
            o.Emission = _Glow.rgb;
            o.Alpha = .34;
            o.Gloss = IN.face < 0 ? -1 : 1;
        }
        ENDCG
    }
}
