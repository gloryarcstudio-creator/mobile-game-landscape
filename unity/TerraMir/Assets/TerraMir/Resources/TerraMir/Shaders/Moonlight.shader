// The moon on the sea and its path (step U798, Core/Moonlight) on a strip that lies on the water. On the strip's corners: how far beside the moon and how far from it toward the viewer, in units of the world. Small waves
// shift the picture row by row, more in its lower part, where it falls apart into bars; below it the bars go on as the path. No depth writes, no fog: it is light.
Shader "TerraMir/Moonlight"
{
    Properties
    {
        [NoScaleOffset] _Moon ("Picture of the moon", 2D) = "black" {}
        _Size ("Its radius across and along, length of the path", Vector) = (1, 2, 10, 0)
        _Color ("Colour of the path (linear) and opacity", Color) = (1, .93, .72, 1)
        _Glow ("Tint of the moon (linear) and opacity", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+2" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _Moon; float4 _Size, _Color, _Glow;

            struct appdata { float4 vertex : POSITION; float4 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                o.uv = v.uv;
                o.pos = UnityObjectToClipPos(v.vertex);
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
                float t = _Time.y; float2 d = i.uv.xy / _Size.xy; float row = d.y + 20;
                float shake = (noise(float2(row * 5.5 - t * .8, 3 + d.x * .5)) - .5) + .6 * (noise(float2(row * 13 + t * 1.3, 9 + d.x)) - .5), deep = smoothstep(-.9, 1, d.y);
                float2 q = float2(d.x + shake * (.07 + .42 * deep * deep), d.y + (noise(float2(d.x * 2.5 + 7, row * 3 - t * .6)) - .5) * .14);
                float4 moon = tex2D(_Moon, float2(q.x, q.y) * .46875 + .5); moon.a *= (1 - smoothstep(1.02, 1.06, max(abs(q.x), abs(q.y)))) * _Glow.a;
                float gaps = noise(float2(d.x * .9 + 3, row * 7.5 - t * 1.1)); moon.a *= 1 - smoothstep(.2, .95, deep) * smoothstep(.42, .58, gaps) * .92;
                float s = saturate((i.uv.y - _Size.y * .55) / max(.01, _Size.z - _Size.y * .55)), wide = _Size.x * (.62 + .5 * s), u = i.uv.x / wide + shake * .7;
                float bars = noise(float2(i.uv.x / _Size.x * 1.4 + 11, i.uv.y * 5.2 - t * 1.4)) * .6 + noise(float2(i.uv.x / _Size.x * 3.3 - 5, i.uv.y * 12 + t * 2.1)) * .4;
                float a = saturate(exp(-u * u * 2.4) * smoothstep(.44 + .14 * s, .70 + .1 * s, bars + .12 * (1 - s)) * smoothstep(0, .05, s) * pow(1 - s, 1.2) * 1.5) * _Color.a;
                float side = saturate(1 - abs(d.x) / 2.55), shine = exp(-dot(d, d) * .55) * .22 * _Glow.a * side * smoothstep(-1.7, -1, d.y);
                return half4(moon.rgb * moon.a + _Color.rgb * a * (1 - moon.a) + _Glow.rgb * float3(1, .94, .76) * shine, saturate(moon.a + a * .7 * (1 - moon.a)));
            }
            ENDCG
        }
    }
}
