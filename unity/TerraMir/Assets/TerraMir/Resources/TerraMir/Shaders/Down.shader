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
                half4 o = half4(t.rgb * float3(1, .995, .97) * (.92 + .10 * i.uv.z) * (1 - _Night * .85), t.a * i.uv.w);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
