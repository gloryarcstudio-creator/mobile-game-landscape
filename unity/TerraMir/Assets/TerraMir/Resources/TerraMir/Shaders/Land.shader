// Ground: vertex colours from LandSurface lit like the prototype's Lambert material (ThreeLambert.cginc), plus the terrace
// lines of the prototype's ground shader (v121/v283: "strata"), driven by the layer value in uv.x.
Shader "TerraMir/Land"
{
    Properties
    {
        _Ink ("Terrace lines", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        float _Ink;

        struct Input
        {
            float4 color : COLOR;
            float layer;
            float3 worldPos;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.layer = v.texcoord.x;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 c = IN.color.rgb;
            float phase = frac(IN.layer), footprint = fwidth(IN.layer);
            float aa = clamp(footprint * .65, .014, .11);
            float inclination = footprint / max(.003, length(fwidth(IN.worldPos.xz)));
            float edgeInk = _Ink * smoothstep(.06, .32, inclination) * (1. - smoothstep(.22, .55, footprint));
            edgeInk *= smoothstep(.99, 1.36, IN.worldPos.y);
            float detailFade = 1. - smoothstep(.07, .23, footprint);
            float minor = smoothstep(.12 - aa, .12 + aa, phase) * (1. - smoothstep(.33 - aa, .33 + aa, phase));
            float major = smoothstep(.57 - aa, .57 + aa, phase) * (1. - smoothstep(.82 - aa, .82 + aa, phase));
            float lower = 1. - smoothstep(.025, .085 + aa, abs(phase - .59));
            float lip = 1. - smoothstep(.018, .073 + aa, abs(phase - .85));
            float lipMinor = (1. - smoothstep(.02, .07 + aa, abs(phase - .35))) * detailFade;
            float sand = 1. - smoothstep(-.17, .23, IN.worldPos.y - .93);
            float3 faceColor = lerp(float3(.83, .78, .69), float3(.69, .84, .83), sand);
            c *= lerp(float3(1, 1, 1), faceColor, (minor * .18 * detailFade + major * .66) * edgeInk);
            c *= 1. - edgeInk * (lower * .14 + major * .055);
            c += float3(.065, .093, .030) * edgeInk * (lip + .32 * lipMinor);
            o.Albedo = c;
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
