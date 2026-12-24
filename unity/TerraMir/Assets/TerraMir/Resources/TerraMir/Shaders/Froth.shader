// A whitecap (step U743) on a quad that lies on the water, its lower edge downwind: a bowed crest that is bright and sharp in front and trails off in threads behind it, or, spent, the lace
// of foam that is left. The tears are its own by the quad's turn. In a linear colour with its opacity, no depth writes, fogged, dimmer in the evening.
Shader "TerraMir/Froth"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 1)
        _Spent ("Spent", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+1" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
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

            float3 _Night; float4 _Color; float _Spent;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; float own : TEXCOORD1; UNITY_FOG_COORDS(2) };

            v2f vert(appdata v)
            {
                v2f o;
                float2 x = float2(unity_ObjectToWorld._m00, unity_ObjectToWorld._m20), z = float2(unity_ObjectToWorld._m02, unity_ObjectToWorld._m22); float2 size = float2(length(x), length(z)), turn = x / max(size.x, 1e-4);
                o.uv = float4(v.uv.x * 2 - 1, v.uv.y, v.uv.x * size.x, v.uv.y * size.y); o.own = frac(turn.x * 91.7 + turn.y * 57.3) * 40;
                o.pos = UnityObjectToClipPos(v.vertex);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float dice(float2 p) { p = frac(p * float2(.1031, .1130)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x * 17.17); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
                return lerp(lerp(dice(i), dice(i + float2(1, 0)), f.x), lerp(dice(i + float2(0, 1)), dice(i + float2(1, 1)), f.x), f.y);
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 own = float2(i.own, i.own * 1.7); float side = i.uv.x, wave = (noise(float2(i.uv.z * 7, 1) + own) - .5) * .2;
                float back = i.uv.y - .12 - .34 * side * side - wave, ends = 1 - smoothstep(.55, 1, abs(side) + (noise(i.uv.zw * 14 + own) - .5) * .3);
                float threads = noise(float2(i.uv.z * 34 + i.uv.w * 9, i.uv.w * 11) + own) * .55 + noise(i.uv.zw * float2(61, 30) + own) * .45, lace = noise(i.uv.zw * 19 + own + _Time.y * .15) * .6 + noise(i.uv.zw * 43 + own) * .4;
                float crest = smoothstep(-.05, .02, back) * (1 - smoothstep(.06, .2, back)), trail = smoothstep(0, .08, back) * (1 - smoothstep(.06, .6, back)) * smoothstep(.28, .78, threads) * .8;
                float2 q = float2(side, i.uv.y * 2 - 1); float cells = 1 - smoothstep(.02, .20, abs(lace - .5)), spent = (1 - smoothstep(.15, 1, length(q) + (threads - .5) * .3)) * (cells * .62 + .10);
                half4 o = half4(_Color.rgb * (1 - _Night * .75), lerp(saturate(crest + trail) * ends, spent, _Spent) * _Color.a * (1 - _Night.r * .45));
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
