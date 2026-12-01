// The hopscotch chalk (step U103), like the prototype's hopM material: MeshBasicMaterial with the chalked squares' texture
// (Textures/hop, exported from the prototype's canvas), each one's grey-white (setColorAt, linear here), added to what is
// below it (AdditiveBlending), no depth writes, pulled toward the camera so it lies on the ground (polygonOffset -2).
Shader "TerraMir/Chalk"
{
    Properties
    {
        _MainTex ("Chalk", 2D) = "white" {}
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+2" "IgnoreProjector" = "True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off
        Offset -2, -2
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                fixed4 m = tex2D(_MainTex, i.uv);
                return fixed4(m.rgb * UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb, m.a);
            }
            ENDCG
        }
    }
}
