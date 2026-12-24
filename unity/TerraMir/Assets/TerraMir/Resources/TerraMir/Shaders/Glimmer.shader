// The light of a lamp on the sea (step U797, Core/Glimmer): a warm path that small waves break into trembling bars. On the strip's corners: across it and along it (-1 to 1), how far along it in units of the world, and a
// number of its own; the colour's alpha is how bright it is. No depth writes; the fog takes it.
Shader "TerraMir/Glimmer"
{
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
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                v2f o;
                o.uv = v.uv; o.color = v.color;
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
                float t = _Time.y, own = i.uv.w * 37 + 5, s = i.uv.z + 9, far = abs(i.uv.y);
                float u = i.uv.x + (noise(float2(s * 5.5 - t * .9, own)) - .5) * (.3 + .6 * far);
                float bars = noise(float2(i.uv.x * 1.2 + own, s * 10 - t * 1.6)) * .62 + noise(float2(i.uv.x * 2.6 - own, s * 23 + t * 2.4)) * .38;
                float core = exp(-u * u * 6.5) * saturate(1 - i.uv.x * i.uv.x), ends = 1 - far * far;
                float a = saturate(core * ends * 1.5 * smoothstep(.31 + .24 * far, .56 + .2 * far, bars + .22 * (1 - far))) * i.color.a;
                half4 o = half4(lerp(i.color.rgb, float3(1, .88, .58), saturate(core * bars * 1.1 - .25)) * a * 1.15, a * .8);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, o, half4(0, 0, 0, 0));
                return o;
            }
            ENDCG
        }
    }
}
