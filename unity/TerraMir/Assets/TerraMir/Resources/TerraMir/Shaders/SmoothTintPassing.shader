// SmoothTint for a flier that passes close to the camera (step U825, Runtime/Draws): see-through there, gone at last.
Shader "TerraMir/SmoothTintPassing"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
        _Clear ("On a walk: so far before the companion they are seen through (Core/Passing)", Float) = .6
        _Step ("Step of a walking animal", Vector) = (0, 0, 0, 0)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (Off for feathers and grass from close by: Core/Undersides)", Float) = 2
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+50" }
        LOD 200
        Cull [_Cull]

        // its depth first, so that one does not see through its near side into it
        Pass
        {
            ZWrite On
            ColorMask 0
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "Passing.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 at : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.at = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                clip(Kept(i.at) - .02);
                return 0;
            }
            ENDCG
        }

        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Gait.cginc"
        #include "Pelt.cginc"
        #include "Passing.cginc"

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
            float3 worldPos;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); o.hide = v.vertex.xyz; o.away = v.normal; Walk(v, UNITY_ACCESS_INSTANCED_PROP(Props, _Step));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float4 tint = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
            o.Albedo = peltLight(IN.color.rgb * tint.rgb, IN.hide, IN.away, IN.color.a);
            o.Emission = IN.color.rgb * tint.rgb * float3(1.15, .84, .46) * (max(0, tint.a - 1) * (.84 - .34 * IN.away.y));      // step U1240, as in SmoothTint
            o.Alpha = Kept(IN.worldPos);
            o.Gloss = _Cull > 1 ? 1 : IN.face;      // step U1181: the other side of a feather has its own light
        }
        ENDCG
    }
    FallBack "Diffuse"
}
