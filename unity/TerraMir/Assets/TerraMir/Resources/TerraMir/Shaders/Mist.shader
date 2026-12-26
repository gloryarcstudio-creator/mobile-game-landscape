// Step U919 (Core/MistSheet, Runtime/MistView): the evening's mist, a sheet over the water. The vertex colour's alpha says how much of it a place has; two layers of wisps are cut from one picture, the upper one
// a little aside by the way one looks at it, and each drifts at its own pace, so that it has some depth.
Shader "TerraMir/Mist"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Wisps", 2D) = "gray" {}
        _Color ("Colour", Color) = (.5, .6, .8, 1)
        _Thick ("How thick", Float) = 1
        _Drift ("How far it has drifted, and the wind's sine and cosine", Vector) = (0, 0, 0, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+3" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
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

            sampler2D _MainTex;
            float4 _Color, _Drift;
            float _Thick;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float3 world : TEXCOORD0;
                float much : TEXCOORD2;
                UNITY_FOG_COORDS(1)
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.much = v.color.a;
                o.pos = UnityObjectToClipPos(v.vertex);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            // along the wind the wisps are twice as long as they are wide
            float wisp(float2 p, float size)
            {
                p = float2(p.x * _Drift.w - p.y * _Drift.z, p.x * _Drift.z + p.y * _Drift.w);
                return tex2D(_MainTex, p * float2(.115, .055) * size).r;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 look = i.world - _WorldSpaceCameraPos;
                float far = length(look);
                float2 aside = look.xz / max(-look.y, far * .3) * .28;
                float low = wisp(i.world.xz - _Drift.xy, 1), high = wisp(i.world.xz - aside - _Drift.xy * 1.6 + 7.3, 1.9);
                float w = smoothstep(.36, .80, low * .62 + high * .38);
                float a = i.much * _Thick * (.08 + .54 * w) * saturate((far - 1.2) / 3);
                clip(a - .004);
                fixed4 c = fixed4(_Color.rgb * (.86 + .28 * high), a);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
}
