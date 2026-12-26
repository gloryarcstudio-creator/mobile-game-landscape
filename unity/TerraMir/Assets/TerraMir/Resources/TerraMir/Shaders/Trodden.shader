// Step U913 (Core/Trodden): ground trodden bare by children who run in a round. The vertex colour's alpha says how much of it there is, and it ends in tufts as the grass does on Land.shader; nothing is
// blended, so that shadows and mist lie on it as on the ground beside it. _Seabed: the sand of the ground, tinted here to dry earth; on snow (the vertex colour's red) it is only pressed.
Shader "TerraMir/Trodden"
{
    Properties
    {
        [NoScaleOffset] _Seabed ("Sand", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+1" }
        LOD 200
        Offset -1, -1
        CGPROGRAM
        #pragma surface surf ThreeLambert fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        sampler2D _Seabed;

        struct Input
        {
            float4 color : COLOR;
            float3 worldPos;
        };

        float dice(float2 p) { p = frac(p * float2(.1031, .1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x * 17.17); }
        float noise(float2 p)
        {
            float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
            return lerp(lerp(dice(i), dice(i + float2(1, 0)), f.x), lerp(dice(i + float2(0, 1)), dice(i + float2(1, 1)), f.x), f.y);
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float2 p = IN.worldPos.xz; float tufts = noise(p * 26) * .6 + noise(p * 9 + 7) * .4, w = IN.color.a;
            clip(w - .18 - tufts * .62);
            float3 earth = tex2D(_Seabed, p * .62).rgb * float3(.59, .44, .31) * (.82 + .36 * noise(p * 5 + 3)) * lerp(.80, 1, saturate((w - .18 - tufts * .62) * 7));
            o.Albedo = lerp(earth, float3(.52, .62, .74), IN.color.r);
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
}
