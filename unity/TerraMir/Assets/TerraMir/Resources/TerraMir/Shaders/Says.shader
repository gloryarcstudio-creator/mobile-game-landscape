// The cards over neighbours who talk (step U1123, Core/Says): one picture of the row on a square, in its own colours whatever the light, over everything, no fog. The row is kept as painted (not
// linear), so the colours are turned here. _Color.a: how clear it is.
Shader "TerraMir/Says"
{
    Properties
    {
        _MainTex ("The row of cards", 2D) = "white" {}
        _Color ("Tint, opacity", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        ZTest Always
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            fixed4 _Color;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv);
                #ifndef UNITY_COLORSPACE_GAMMA
                c.rgb = c.rgb * (c.rgb * (c.rgb * .305306011 + .682171111) + .012522878);
                #endif
                return c * _Color;
            }
            ENDCG
        }
    }
}
