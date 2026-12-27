// Vertex colours times a colour per instance (step U136, the hobby horses' heads: lshHd.setColorAt over its merged colours),
// Lambert like Smooth, drawn with instancing; the colour is linear.
Shader "TerraMir/SmoothTint"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
        _Step ("Step of a walking animal", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Gait.cginc"
        #include "Pelt.cginc"

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Step)
        UNITY_INSTANCING_BUFFER_END(Props)

        struct Input
        {
            float4 color : COLOR;
            float3 hide, away;      // step U996: the place on the model and its normal, for Pelt.cginc
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); o.hide = v.vertex.xyz; o.away = v.normal; Walk(v, UNITY_ACCESS_INSTANCED_PROP(Props, _Step));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = peltLight(IN.color.rgb * UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb, IN.hide, IN.away, IN.color.a);
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
