// Step U1134 (Core/Rainfall, Runtime/WeatherView): the streaks of the rain. A vertex is only a throw of the dice; here the streak gets its place in a box round the point one looks at, falls through it from top to
// bottom and comes in again above. The box goes with the camera but the streaks do not. Never thinner than a dot of the picture, but then fainter; faint at the sides of the box and close before the eye.
Shader "TerraMir/Rain"
{
    Properties
    {
        _Middle ("The box's middle; y: its floor", Vector) = (0, 0, 0, 0)
        _Box ("Its side and height, how long a streak is, how thick", Vector) = (17, 11, .4, .006)
        _Fallen ("How far they have come; the least thickness at a distance of one", Vector) = (0, 0, 0, .001)
        _Way ("Where they fall to; how many there are, 0 to 1", Vector) = (0, -1, 0, 1)
        _Color ("Colour (linear) and opacity", Color) = (.8, .9, .96, .4)
        _Round ("1: the box is a round one (under a small cloud); how brightly the sun shines in the streaks", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+6" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Middle, _Box, _Fallen, _Way, _Color, _Round;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; };

            v2f vert(appdata v)
            {
                v2f o;
                float3 seed = v.vertex.xyz;
                float3 dice = frac(seed.zxy * float3(71.3, 113.9, 47.7) + seed * 13.1);
                float3 box = float3(_Box.x, _Box.y, _Box.x);
                float3 at = frac(seed + (_Fallen.xyz * (.86 + .28 * dice.x) - _Middle.xyz) / box);
                float3 foot = _Middle.xyz + float3(at.x - .5, at.y, at.z - .5) * box;
                float2 side = saturate((.5 - abs(at.xz - .5)) * 6);
                side = lerp(side, smoothstep(.5, .36, length(at.xz - .5)).xx, _Round.x);
                float3 look = foot - _WorldSpaceCameraPos;
                float deep = -dot(look, UNITY_MATRIX_V[2].xyz);
                float shown = side.x * side.y * saturate((1 - at.y) * 8) * smoothstep(.8, 3.2, deep) * step(dice.z, _Way.w) * (.55 + .45 * dice.y);
                float3 across = cross(_Way.xyz, look); across /= max(1e-5, length(across));
                float thick = _Box.w * (.8 + .5 * dice.y), seen = max(thick, deep * _Fallen.w);
                float3 world = foot - _Way.xyz * (_Box.z * (.7 + .6 * dice.x) * (v.uv.y - .1)) + across * (v.uv.x * seen * step(.004, shown));
                o.pos = UnityWorldToClipPos(world);
                // step U1136: with the sun in it every drop flashes up for a moment on its way
                float flash = frac(dice.z * 9.7 + at.y * (1.5 + dice.x)); flash = _Round.y * smoothstep(.16, .0, abs(flash - .5)) * step(.45, dice.y);
                o.uv = float4(v.uv, shown * max(.62, thick / seen) * (1 + 1.2 * flash), flash);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float a = (1 - i.uv.x * i.uv.x) * smoothstep(0, .12, i.uv.y) * pow(saturate(1 - i.uv.y), 1.3);
                return fixed4(_Color.rgb * (1 + i.uv.w * float3(1.1, .85, .45)), saturate(saturate(a * 1.5) * i.uv.z * _Color.a));
            }
            ENDCG
        }
    }
}
