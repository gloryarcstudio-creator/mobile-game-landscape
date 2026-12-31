// Step U913 (Core/Trodden): ground trodden bare by children who run in a round. The vertex colour's alpha says how much of it there is, and it ends in tufts as the grass does on Land.shader; nothing is
// blended, so that shadows and mist lie on it as on the ground beside it. _Seabed: the sand of the ground, tinted here to dry earth; on snow (the vertex colour's red) it is only pressed, on rock (its green) only dusty.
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
            float2 p = IN.worldPos.xz; float tufts = noise(p * 26) * .42 + noise(p * 9 + 7) * .30 + noise(p * 71 + 3) * .28, w = IN.color.a;
            clip(w - .18 - tufts * .62);
            // step U1191: the sand's own yellow made it orange beside the brown banks; from close by it has grains and little stones
            float3 sand = tex2D(_Seabed, p * .62).rgb; sand = lerp(sand, dot(sand, float3(.3, .5, .2)).xxx, .50);
            float near = saturate(1.6 - distance(IN.worldPos, _WorldSpaceCameraPos) * .35), stone = noise(p * 34 + 11), grain = noise(p * 120);
            float3 earth = sand * float3(.50, .37, .265) * (.80 + .36 * noise(p * 5 + 3)) * (1 + near * (.30 * grain - .15)) * lerp(.72, 1, saturate((w - .18 - tufts * .62) * 7));
            earth = lerp(earth, float3(.40, .35, .29), near * smoothstep(.86, .93, stone) * .8);
            earth = lerp(earth, dot(sand, float3(.3, .5, .2)) * float3(.47, .435, .37) * (.88 + .24 * noise(p * 5 + 3)) * (1 + near * (.24 * grain - .12)), IN.color.g);
            o.Albedo = lerp(earth, float3(.52, .62, .74), IN.color.r);
            o.Alpha = 1;
            o.Gloss = 1;
        }
        ENDCG
    }
}
