// The soap bubbles (step U102), like the prototype's bubM material: MeshPhongMaterial, white tinted by each bubble's
// colour (setColorAt, linear here), see-through (opacity .55), shiny (shininess 160, a white highlight), a cool emissive
// 0x34404c (linear, set by BubbleView in _Glow), no depth writes, drawn after the other see-through things (renderOrder 3).
Shader "TerraMir/Bubble"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
        _Glow ("Emissive (linear)", Color) = (0, 0, 0, 0)
        _SpecColor ("Highlight", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+3" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        CGPROGRAM
        #pragma surface surf BlinnPhong alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0

        fixed4 _Glow;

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
            o.Emission = _Glow.rgb;
            o.Specular = 1;
            o.Gloss = 1;
            o.Alpha = .55;
        }
        ENDCG
    }
}
