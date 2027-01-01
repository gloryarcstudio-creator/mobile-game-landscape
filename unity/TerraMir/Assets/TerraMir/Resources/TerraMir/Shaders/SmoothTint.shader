// Vertex colours times a colour per instance (step U136, the hobby horses' heads: lshHd.setColorAt over its merged colours),
// Lambert like Smooth, drawn with instancing; the colour is linear.
Shader "TerraMir/SmoothTint"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
        _Step ("Step of a walking animal", Vector) = (0, 0, 0, 0)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (Off for feathers and grass from close by: Core/Undersides)", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        Cull [_Cull]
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

        float _Cull;

        struct Input
        {
            float4 color : COLOR;
            float face : VFACE;
            float3 hide, away;      // step U996: the place on the model and its normal, for Pelt.cginc
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); o.hide = v.vertex.xyz; o.away = v.normal; Walk(v, UNITY_ACCESS_INSTANCED_PROP(Props, _Step));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float4 tint = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
            o.Albedo = peltLight(IN.color.rgb * tint.rgb, IN.hide, IN.away, IN.color.a);
            o.Alpha = 1;
            o.Emission = IN.color.rgb * tint.rgb * float3(1.15, .84, .46) * (max(0, tint.a - 1) * (.84 - .34 * IN.away.y));      // step U1240: an alpha over 1: a fire behind the cloth of the balloon
            o.Gloss = _Cull > 1 ? 1 : IN.face;      // step U1181: the other side of a feather has its own light
        }
        ENDCG
    }
    FallBack "Diffuse"
}
