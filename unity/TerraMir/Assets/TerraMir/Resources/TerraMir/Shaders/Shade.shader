// A cloud's shadow (step U249), like the prototype's cshM planes: MeshBasicMaterial in the shadow's colour with the canvas as its
// alpha map (here _MainTex's alpha), see-through with its opacity in _Color.a, no depth test or writes (it shades whatever is under
// it on the screen), drawn late (renderOrder 6), no fog (fog: false).
Shader "TerraMir/Shade"
{
    Properties
    {
        _MainTex ("Alpha map", 2D) = "white" {}
        _Color ("Colour (linear), opacity", Color) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+6" "IgnoreProjector" = "True" }
        Blend SrcAlpha OneMinusSrcAlpha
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
            fixed4 _Color;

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

            fixed4 frag(v2f i) : SV_Target
            {
                return fixed4(_Color.rgb, tex2D(_MainTex, i.uv).a * _Color.a);
            }
            ENDCG
        }
    }
}
