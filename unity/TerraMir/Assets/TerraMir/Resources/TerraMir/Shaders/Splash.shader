// Step U1134 (Core/Rainfall, Runtime/WeatherView): a drop of rain that has come down. The colour's four parts: how far it has come (0 to 1), 1 on water, its size, a throw of the dice. On the ground it bursts: a low
// ring and a few droplets that fly up and fall. On water it draws two rings that grow and fade.
Shader "TerraMir/Splash"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (.8, .9, .96, .6)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+6" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Offset -1, -1
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Color;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 drop : TEXCOORD1; };

            v2f vert(appdata v)
            {
                v2f o;
                float3 right = UNITY_MATRIX_V[0].xyz, top = UNITY_MATRIX_V[1].xyz, world = v.vertex.xyz;
                float size = v.color.b;
                // on the ground the picture stands before the eye, its lower quarter under the place where the drop fell; on water it lies
                world += lerp((right * v.uv.x + top * (v.uv.y + .55)) * size, float3(v.uv.x, 0, v.uv.y) * size, v.color.g);
                o.pos = UnityWorldToClipPos(world);
                o.uv = v.uv;
                o.drop = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float age = i.drop.x, dice = i.drop.w, r = length(i.uv), soft = fwidth(r) + .02;
                float x1 = (r - .92 * age) / (.07 + soft), x2 = (r - .92 * saturate(age * 1.5 - .5)) / (.06 + soft);
                float water = (exp(-x1 * x1) + .7 * exp(-x2 * x2) * step(.34, age)) * (1 - age);
                float2 p = i.uv + float2(0, .55);
                float e = length(p * float2(1, 1.7)), ring = (e - .55 * age) / (.06 + soft), burst = exp(-ring * ring) * .5 * (1 - age);
                for (int k = 0; k < 4; k++)
                {
                    float turn = (k - 1.5) * .62 + (frac(dice * (7.3 + k * 5.1)) - .5) * .5, up = 2.3 + 1.1 * frac(dice * (3.7 + k * 2.9));
                    float2 at = float2(sin(turn) * 1.15 * age, up * age - (up + .25) * age * age) * float2(1, 1.35);
                    burst += smoothstep(.13 + soft, .13 - soft, length(p - at) * (1 + .9 * age)) * (1 - .6 * age);
                }
                float a = lerp(saturate(burst), water, i.drop.y);
                return fixed4(_Color.rgb, a * _Color.a);
            }
            ENDCG
        }
    }
}
