// The funnel of the waterspout (step U743) on a ribbon that faces the camera: uv.x runs over it in radii of the funnel, uv.y from the water (0) to the cloud (1). The place on the ribbon is
// taken for the place on a round wall that spins, so its wisps run across it, faster in the middle, and wind upwards; the far side of the wall shows through. Lit from one side, no depth writes.
Shader "TerraMir/Funnel"
{
    Properties
    {
        _Turn ("Time, tip", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+4" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            float3 _Night; float4 _Turn;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float dice(float2 p) { p = frac(p * float2(.1031, .1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x * 17.17); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
                return lerp(lerp(dice(i), dice(i + float2(1, 0)), f.x), lerp(dice(i + float2(0, 1)), dice(i + float2(1, 1)), f.x), f.y);
            }
            float wisps(float turn, float h) { return noise(float2(turn * 1.3, h * 15 + turn * 1.1)) * .6 + noise(float2(turn * 2.9 + 7, h * 34 + turn * 2.3)) * .4; }

            half4 frag(v2f i) : SV_Target
            {
                float t = _Turn.x, h = i.uv.y, s = i.uv.x; s += (noise(float2(h * 9 - t * 1.7, t * .8)) - .5) * .22;
                float r = abs(s), round = asin(clamp(s, -1, 1)), spin = t * (3.4 - 1.6 * h);
                float near = wisps(round - spin + 40, h - t * .02), far = wisps(-round - spin + 90, h - t * .02 + 3);
                float wall = 1 - smoothstep(.86, 1.02, r), limb = smoothstep(.35, .95, r) * wall, mist = exp(-max(r - .8, 0) * 7) * (1 - smoothstep(1.2, 1.5, r));
                float a = wall * (.44 + .5 * smoothstep(.42, .72, near) + .2 * smoothstep(.45, .75, far)) + limb * .3; a = max(saturate(a), mist * .38);
                a *= smoothstep(_Turn.y - .001, _Turn.y + .06, h + .02) * (1 - smoothstep(.93, 1.03, h) * .7);
                float3 c = lerp(float3(.22, .29, .35), float3(.74, .82, .88), saturate(.38 - s * .34 + (near - .5) * 1.1 + limb * .15)) * lerp(1.06, .78, h * h) * (1 - _Night * .8);
                half4 o = half4(c, a * .92);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
