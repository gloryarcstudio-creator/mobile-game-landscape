// The campaign's rainbow (step U902, Core/Bow): light added to what lies behind it, not paint over it. The vertex colours (linear) are the light itself, times _Opacity; _Paint: how much of what is
// behind it takes away, so that it can be seen before a bright sky as well. _ZTest 8 (Always): it stands in the air before the whole view; 4 on a walk, where hills and houses stand before it.
Shader "TerraMir/Bow"
{
    Properties
    {
        _Opacity ("Opacity", Float) = 0
        _Paint ("Paint", Float) = .6
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("Depth test", Float) = 8
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        ZTest [_ZTest]
        Cull Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float _Opacity, _Paint;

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
                float3 lit = i.color.rgb * _Opacity;
                return float4(lit, max(lit.r, max(lit.g, lit.b)) * _Paint);
            }
            ENDCG
        }
    }
}
