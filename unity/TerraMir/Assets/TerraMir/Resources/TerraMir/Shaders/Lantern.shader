// A sky lantern (step U1177, Core/SkyLanterns): paper with a flame in it. The paper is lit from within: nearly white by the flame, amber above, a dusky red in the dome; along the edge, where one looks through more
// of it, darker; its inside, seen from below through the hoop, is the brighter side. Every lantern flickers in its own time. No light from outside: it is flown in the evening only.
Shader "TerraMir/Lantern"
{
    Properties
    {
        _Color ("Unused: a part's colour", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Geometry+10" "RenderType" = "Opaque" }
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; fixed4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float4 at : TEXCOORD0; float3 n : TEXCOORD1; float3 to : TEXCOORD2; UNITY_FOG_COORDS(3) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex); o.color = v.color; o.n = UnityObjectToWorldNormal(v.normal); o.to = _WorldSpaceCameraPos - mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;
                float own = unity_ObjectToWorld._m03 * 1.7 + unity_ObjectToWorld._m23 * 2.3, t = _Time.y;
                o.at = float4(v.vertex.xyz, 1 + .05 * sin(t * 7.3 + own) + .035 * sin(t * 12.1 + own * 2.1));
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 p = i.at.xyz - float3(0, -.072, 0); float far = length(p) / .23, near = i.at.w / (1 + 3.2 * far * far);
                float faces = dot(normalize(i.n), normalize(i.to)), edge = abs(faces), inside = faces < 0 ? 1 : 0;
                float3 lit = lerp(float3(.60, .125, .022), float3(1.0, .43, .085), smoothstep(.20, .52, near)); lit = lerp(lit, float3(1.0, .80, .40), smoothstep(.50, 1.0, near));
                lit *= lerp(lerp(.62, 1.08, sqrt(edge)), 1.2, inside);
                fixed4 c = fixed4(i.color.rgb * lit, 1);
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
}
