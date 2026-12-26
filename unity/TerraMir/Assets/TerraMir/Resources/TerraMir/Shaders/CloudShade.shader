// Step U897: the shadow of a cloud on Glory's island. Shaders/Shade lays a dark veil over the picture, as the page does; over the turquoise shallows it looked like silt. A shadow takes light away, and the light of the sky, which
// is blue, stays: what lies under it is multiplied, red the most and blue the least. _MainTex's alpha: where the shadow is; _Color's alpha: how strong.
Shader "TerraMir/CloudShade"
{
    Properties
    {
        _MainTex ("Alpha map", 2D) = "white" {}
        _Color ("Strength in its alpha", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+6" "IgnoreProjector" = "True" }
        Blend Zero SrcColor
        ZWrite Off
        ZTest Always
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                float much = tex2D(_MainTex, i.uv).a * _Color.a;
                return float4(1. - saturate(much * float3(1.25, .98, .55)), 1);
            }
            ENDCG
        }
    }
}
