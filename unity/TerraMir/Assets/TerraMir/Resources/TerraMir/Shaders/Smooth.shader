// Bushes and boulders, like the prototype's matSmooth: Lambert with vertex colours, drawn with instancing.
Shader "TerraMir/Smooth"
{
    Properties
    {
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
        #include "Fibres.cginc"

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Step)
        UNITY_INSTANCING_BUFFER_END(Props)

        float _Cull;

        struct Input
        {
            float4 color : COLOR;
            float face : VFACE;
            float3 hide, away;      // step U996: the place on the model and its normal, for Pelt.cginc; of a board (step U1146, Core/Carpentry): its fibres, and no normal
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); o.hide = v.vertex.xyz; o.away = v.normal; Timbered(v.texcoord, o.hide, o.away); Walk(v, UNITY_ACCESS_INSTANCED_PROP(Props, _Step));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = peltLight(IN.color.rgb, IN.hide, IN.away, IN.color.a) * Timber(IN.hide, IN.away);
            o.Alpha = 1;
            o.Gloss = _Cull > 1 ? 1 : IN.face;      // step U1181: the other side of a feather has its own light
        }
        ENDCG
    }
    FallBack "Diffuse"
}
