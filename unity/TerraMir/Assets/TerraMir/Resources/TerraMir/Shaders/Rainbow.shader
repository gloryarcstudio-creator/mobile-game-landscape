// The rainbow after the rain (rbMat, step U82): unlit vertex colours (linear) with their own alpha, fading at the rims
// and the ends, times the opacity in _Opacity; both faces, no depth writes, no fog.
Shader "TerraMir/Rainbow"
{
    Properties
    {
        _Opacity ("Opacity", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Opacity;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                return o;
            }

            float4 frag(v2f i) : SV_Target
            {
                return float4(i.color.rgb, i.color.a * _Opacity);
            }
            ENDCG
        }
    }
}
