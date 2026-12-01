// The puddles after the rain, like the prototype's pudMesh material: Lambert in one colour (linear, in _Color's rgb),
// see-through (opacity in _Color's alpha, .72), no depth writes, pulled towards the camera (polygonOffset -2) so the
// puddle lies on the ground it is laid over.
Shader "TerraMir/Puddle"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (0.15, 0.35, 0.48, 0.72)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        Offset -2, -2
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        fixed4 _Color;

        struct Input
        {
            float3 worldPos;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = _Color.rgb;
            o.Alpha = _Color.a;
            o.Gloss = 1;
        }
        ENDCG
    }
}
