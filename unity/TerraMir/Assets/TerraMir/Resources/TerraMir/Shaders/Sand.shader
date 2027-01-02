// Step U1285: what is built of wet sand (Core/Sandware): its colour comes with the model, here it gets its grains: lighter, darker and a few that glitter as one goes round it, and the clouds of damper and drier sand.
Shader "TerraMir/Sand"
{
    Properties
    {
        _Shine ("How much its grains glitter", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Grit.cginc"

        float _Shine;

        struct Input
        {
            float4 color : COLOR;
            float3 worldPos;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 at = IN.worldPos, dx = ddx(at), dy = ddy(at), col = IN.color.rgb; float dot_ = min(length(dx), length(dy)), fine = _GroundFine * (1 - smoothstep(.0010, .0030, dot_)), wide = _GroundFine * (1 - smoothstep(.0040, .0120, dot_)); float3 glow = float3(0, 0, 0);
            UNITY_BRANCH if (wide > .004)
            {
                float cloud = Clump(at * 21 + 3), lump = Clump(at * 74 + 11); col *= 1 + wide * ((cloud - .5) * .20 + (lump - .5) * .17);
                float4 luck = Flake(floor(at * 430)); float pale = step(.93, luck.y), dark = step(.90, luck.z);
                col *= 1 + fine * ((luck.x - .5) * .30 + .42 * pale - .34 * dark);
                float3 way = normalize(_WorldSpaceCameraPos - at); float turns = saturate(sin(luck.x * 47 + dot(way, float3(23, 31, 19))) * 4 - 3);
                glow = _HemiSky * (_Shine * fine * step(.975, luck.w) * turns * .55);
            }
            o.Albedo = col; o.Emission = glow; o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
