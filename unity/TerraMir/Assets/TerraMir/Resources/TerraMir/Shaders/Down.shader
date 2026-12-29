// The down of the dandelions (step U1013) on squares that face the camera: the picture of Core/Downs, a little darker below, darker in the evening like the clouds. No depth writes, fogged; right before
// the lens there is nothing of it.
Shader "TerraMir/Down"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("A clock and a parachute", 2D) = "black" {}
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
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _MainTex; float3 _Night;

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 uv : TEXCOORD0; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float3 at = mul(unity_ObjectToWorld, v.vertex).xyz, middle = mul(unity_ObjectToWorld, float4(0, 0, 0, 1)).xyz;
                o.pos = UnityWorldToClipPos(at);
                float size = length(float3(unity_ObjectToWorld._m00, unity_ObjectToWorld._m10, unity_ObjectToWorld._m20));
                o.uv = float4(v.uv, (at.y - middle.y) / max(size, .0001), smoothstep(.35, .9, distance(middle, _WorldSpaceCameraPos)));
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 t = tex2D(_MainTex, i.uv.xy);
                // step U1090: from the map a clock is a dozen points wide and its hairs came out as a grey ring; there it is a white ball, light above, its edge soft and a little ragged
                float2 b = (i.uv.xy - float2(.25, .5)) * float2(4, 2) / .9;
                float far = smoothstep(2.5, 9, length(fwidth(i.uv.xy) * float2(512, 256)) * .7) * step(i.uv.x, .5), r = length(b), round = 1 - r * r;
                float ragged = .06 * sin(atan2(b.y, b.x) * 9 + b.x * 3);
                t.a = lerp(t.a, .94 * smoothstep(1.02, .62, r + ragged), far);
                t.rgb = lerp(t.rgb, lerp(float3(.80, .83, .84), float3(1, 1, .98), saturate(.62 + .30 * b.y + .25 * round)) * (1 - .16 * smoothstep(.30, .0, length(b - float2(.05, -.05)))), far);
                half4 o = half4(t.rgb * float3(1, .995, .97) * (.92 + .10 * i.uv.z) * (1 - _Night * .85), t.a * i.uv.w);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
