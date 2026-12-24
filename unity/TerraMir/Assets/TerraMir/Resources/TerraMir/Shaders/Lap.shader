// The edge of a small wave on the sand (step U761, Core/Laps): a torn white lip in front, lace that opens behind it and a thin film of water running back. On the strip's corners: how far along
// the shore and how far behind the front, in units of the world; how much of it is seen (0 at the strip's ends, 1 inside), and how long the film is. No depth writes, fogged, dimmer in the evening.
Shader "TerraMir/Lap"
{
    Properties
    {
        _Color ("Foam (linear) and opacity", Color) = (1, 1, 1, 1)
        _Film ("Film of water (linear) and opacity", Color) = (0.55, 0.84, 0.86, 0.3)
        _Own ("Own light, 0 to 1: the evening does not dim it (step U765)", Float) = 0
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

            float3 _Night; float4 _Color; float4 _Film; float _Own;

            struct appdata { float4 vertex : POSITION; float4 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                v2f o;
                o.uv = v.uv;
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
                float2 p = i.uv.xy + 7; float back = i.uv.y - .010 - (noise(float2(p.x * 11, 3)) - .5) * .022 - (noise(float2(p.x * 37, 9)) - .5) * .009;
                float lip = smoothstep(-.006, .002, back) * (1 - smoothstep(.007, .021, back)) * (.75 + .25 * noise(p * 60));
                float net = noise(p * float2(26, 34) + _Time.y * .2) * .6 + noise(p * float2(61, 73) - _Time.y * .1) * .4, lace = (1 - smoothstep(.02, .13, abs(net - .5))) * smoothstep(0, .012, back) * (1 - smoothstep(.02, .1, back)) * .8;
                float foam = saturate(lip + lace) * _Color.a, film = smoothstep(-.005, .004, back) * (1 - smoothstep(.35, 1, i.uv.y / max(.02, i.uv.w))) * _Film.a, a = foam + film * (1 - foam), ends = i.uv.z;
                half4 o = half4(lerp(_Film.rgb, _Color.rgb, saturate(foam / max(1e-3, a))) * (1 - _Night * .75 * (1 - _Own)), a * ends);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
