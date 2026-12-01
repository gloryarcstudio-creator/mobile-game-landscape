// See-through Lambert with vertex colours (step U139), like the prototype's tadpole jar (opacity .42) and the water in it
// (opacity .6): the colour from the vertices, the opacity in _Color's alpha, no depth writes, drawn with instancing. The
// jar's mesh is exported with both sides, so the back faces are culled as usual.
Shader "TerraMir/SeeThrough"
{
    Properties
    {
        _Color ("Tint, opacity", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        fixed4 _Color;

        struct Input
        {
            float4 color : COLOR;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = IN.color.rgb * _Color.rgb;
            o.Alpha = _Color.a;
            o.Gloss = 1;
        }
        ENDCG
    }
}
