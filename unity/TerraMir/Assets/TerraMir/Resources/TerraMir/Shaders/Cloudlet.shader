// Step U1136 (Core/Cloudlet, Runtime/WeatherView): the small cloud with its shower. Warm white where the sun falls on it, blue-grey below where the rain hangs in it, light at its thin rims; the rims fray into wisps,
// and its heads swell and sink a little. Without depth: whatever lies behind a thin rim, another part of the cloud or the land, is seen through it.
Shader "TerraMir/Cloudlet"
{
    Properties
    {
        _Lit ("Where the sun falls on it (linear); how much of it there is", Color) = (1, .98, .94, 1)
        _Dim ("Below (linear)", Color) = (.35, .42, .52, 1)
        _Clock ("Seconds", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+7" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Back
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            float4 _Lit, _Dim, _SeaDay;      // _SeaDay (EveningView): where the sun is
            float _Clock;

            float Dice(float3 p) { p = frac(p * .1031); p += dot(p, p.zyx + 31.32); return frac((p.x + p.y) * p.z); }
            float Wool(float3 p)
            {
                float3 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
                float a = lerp(lerp(Dice(i), Dice(i + float3(1, 0, 0)), f.x), lerp(Dice(i + float3(0, 1, 0)), Dice(i + float3(1, 1, 0)), f.x), f.y);
                float b = lerp(lerp(Dice(i + float3(0, 0, 1)), Dice(i + float3(1, 0, 1)), f.x), lerp(Dice(i + float3(0, 1, 1)), Dice(i + float3(1, 1, 1)), f.x), f.y);
                return lerp(a, b, f.z);
            }

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float3 own : TEXCOORD0; float3 world : TEXCOORD1; float3 normal : TEXCOORD2; float4 round : TEXCOORD3; };

            v2f vert(appdata v)
            {
                v2f o;
                float3 p = v.vertex.xyz;
                p += v.normal * (.035 * sin(_Clock * .55 + p.x * 3.1 + p.z * 2.3) + .025 * sin(_Clock * .83 + p.y * 5.2 - p.x * 2.1));
                o.own = v.vertex.xyz;
                o.world = mul(unity_ObjectToWorld, float4(p, 1)).xyz;
                o.normal = mul((float3x3)unity_ObjectToWorld, v.normal);
                o.round = float4(mul((float3x3)unity_ObjectToWorld, normalize(v.vertex.xyz * float3(.42, 1.6, .76))), v.uv.x);
                o.pos = UnityWorldToClipPos(o.world);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 drift = float3(_Clock * .05, -_Clock * .03, 0);
                float big = Wool(i.own * 5.2 + drift), fine = Wool(i.own * 12.7 + drift * 2.3), wool = big * .62 + fine * .38;
                float3 n = normalize(i.normal), view = normalize(_WorldSpaceCameraPos - i.world);
                float faces = dot(n, view), edge = saturate(faces + (wool - .5) * .55);
                edge = max(edge, smoothstep(.22, .62, dot(normalize(i.round.xyz), view) + (wool - .5) * .3));      // only the cloud's own rim is thin, not that of a head before another
                float sun = saturate(dot(n, _SeaDay.xyz) * .62 + .38 + (wool - .5) * .30), high = smoothstep(-.34, .42, i.own.y + (big - .5) * .22);
                float lit = saturate(sun * (.35 + .65 * high) * (.36 + .64 * i.round.w) * 1.02);
                float3 c = lerp(_Dim.rgb, _Lit.rgb, lit * lit * (3 - 2 * lit));
                c = lerp(c, _Lit.rgb, .35 * (1 - smoothstep(.10, .55, faces)) * (.35 + .65 * high));
                float a = smoothstep(.08, .58, edge) * _Lit.a;
                return fixed4(c, a * .97);
            }
            ENDCG
        }
    }
}
