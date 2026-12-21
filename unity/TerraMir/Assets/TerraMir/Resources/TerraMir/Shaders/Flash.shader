// Far light in the sky (step U541: the heat lightning's sprite, the prototype's SpriteMaterial with fog off, additive):
// the vertex colour (the picture's brightness) times the colour in _Color.rgb and the opacity in _Color.a, both faces,
// no depth writes, no fog.
Shader "TerraMir/Flash"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(i.color.rgb * _Color.rgb * _Color.a, 1);
            }
            ENDCG
        }
    }
}
