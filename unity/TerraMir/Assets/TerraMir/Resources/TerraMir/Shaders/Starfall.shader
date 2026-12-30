// Step U1137 (Runtime/EveningView, Core/FallingStars): a falling star. Sixteen round lights one behind another looked like a stroke of white paint; this is a thread of light that grows thin and blue towards its end,
// a small bright head with four rays, and sparks that stay behind and go out. The strip: along it 0 (the tail's end) to 1 (the head) and a little over, across it -1 to 1. Added light; no fog, it is in the sky.
Shader "TerraMir/Starfall"
{
    Properties
    {
        _Streak ("Its length by its half breadth; how bright; how old (0 to 1)", Vector) = (12, 1, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+8" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Streak;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 at : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                float3 p = v.vertex.xyz; p.x *= 1 + 1 / _Streak.x;
                o.at = p.xy;
                o.pos = UnityObjectToClipPos(float4(p, 1));
                return o;
            }

            float2 Dice(float n) { return frac(sin(float2(n * 12.989, n * 78.233)) * 43758.5453); }

            half4 frag(v2f i) : SV_Target
            {
                float x = i.at.x, y = i.at.y, on = saturate(x), wide = .012 + .085 * on * on * on;
                float thread = exp(-y * y / (wide * wide)) * pow(on, 1.7) * step(x, 1), veil = exp(-y * y / (wide * wide * 14)) * on * on * on * .20 * smoothstep(1.02, .92, x);
                float2 d = float2((x - 1) * _Streak.x, y);
                float r = dot(d, d), head = exp(-r * 190) * 1.6 + exp(-r * 16) * .30 + (exp(-abs(d.x) * 7) * exp(-abs(d.y) * 60) + exp(-abs(d.y) * 7) * exp(-abs(d.x) * 60)) * .55;
                float sparks = 0;
                for (int k = 0; k < 9; k++)
                {
                    float2 luck = Dice(k + 1), at = float2(.08 + .80 * luck.x, (luck.y - .5) * .5 - _Streak.z * .16 * luck.x), s = float2((x - at.x) * _Streak.x, y - at.y);
                    sparks += exp(-dot(s, s) * 900) * (.35 + .65 * at.x) * (.6 + .4 * sin(_Streak.z * 40 + k * 2.4));
                }
                float3 c = lerp(float3(.30, .48, 1), float3(1, .93, .76), smoothstep(.25, .95, x)) * (thread + veil + sparks * .8) + float3(1, .94, .80) * head;
                float rim = saturate((1 - abs(y)) * 5);
                return half4(c * _Streak.y * rim, 1);
            }
            ENDCG
        }
    }
}
