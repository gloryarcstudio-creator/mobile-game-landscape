// The greenhouse glass, like the prototype's ghGlassMat: Lambert with vertex colours, both sides, see-through (opacity
// .34), no depth writes, and a warm glow in the evening (its emissive, linear, set by StudioView in _Glow).
Shader "TerraMir/Glass"
{
    Properties
    {
        _Glow ("Emissive (linear)", Color) = (0, 0, 0, 0)
        _Clear ("Step U1029: 1: clear glass", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        Cull Off
        ZWrite Off
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        fixed4 _Glow;
        float _Clear;      // one sees through it to what grows behind it; it shines where one looks along it and in two slanting streaks

        struct Input
        {
            float4 color : COLOR;
            float face : VFACE;
            float3 worldPos;
            float3 worldNormal;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            o.Albedo = IN.color.rgb;
            o.Emission = _Glow.rgb;
            float3 way = normalize(_WorldSpaceCameraPos - IN.worldPos);
            float along = 1 - saturate(abs(dot(way, IN.worldNormal)));
            float slant = frac((IN.worldPos.x + IN.worldPos.z) * 1.7 + IN.worldPos.y * 2.3 + way.x * .8);
            float streak = smoothstep(.10, .14, slant) * smoothstep(.34, .30, slant) + .6 * smoothstep(.40, .43, slant) * smoothstep(.50, .47, slant);
            float sheen = .07 + .13 * streak + .50 * along * along * along * along;
            o.Albedo = lerp(o.Albedo, float3(.80, .92, .95), _Clear * .7);
            o.Alpha = lerp(.34, sheen + .12 * _Glow.r, _Clear);      // a warm veil in the evening
            o.Gloss = IN.face < 0 ? -1 : 1;
        }
        ENDCG
    }
}
