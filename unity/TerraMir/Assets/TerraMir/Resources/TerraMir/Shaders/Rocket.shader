// The lights of a salute (step U1175, Core/Rockets): each instance is one spark, a ribbon laid along the way it has flown in the last moments and a soft glow at its head.
// The way back is reckoned here: with a drag k and a fall g the spark was, u seconds ago, at p - (v + g/k)(e^(ku) - 1)/k + g u/k. So a tail bends as the spark sinks.
// A spark needs no turn and no size, so the columns of its matrix carry the rest: the speed (x, y, z); how many seconds long its tail is, the drag, the fall; half the ribbon's width, how large the
// glow is, how white its heart is. The last column is where it is. _Color: its linear colour.
// A light without a tail is the flash of a burst.
// It covers a little of what is behind it, so that a coloured spark keeps its colour over a bright lawn. No depth writes; fog fades it to nothing.
Shader "TerraMir/Rocket"
{
    SubShader
    {
        Tags { "Queue" = "Transparent+6" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 color : COLOR; float3 at : TEXCOORD0; UNITY_FOG_COORDS(1) };

            // the mesh: x across, -1 to 1; y along the ribbon, 0 at the head and 1 at the end of the tail; z 1: a corner (x, y) of the glow
            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o; float4x4 m = unity_ObjectToWorld; float4 ray = float4(m._m00, m._m10, m._m20, m._m01), air = float4(m._m11, m._m21, m._m02, m._m12);
                float3 p = float3(m._m03, m._m13, m._m23), eye = _WorldSpaceCameraPos - p; float away = length(eye);
                if (v.vertex.z > .5) p += (UNITY_MATRIX_V[0].xyz * v.vertex.x + UNITY_MATRIX_V[1].xyz * v.vertex.y) * air.w;
                else
                {
                    float k = max(.05, air.x), u = v.vertex.y * ray.w, e = exp(k * u); float3 sink = float3(0, air.y / k, 0), gone = (ray.xyz + sink) * e;
                    float3 way = gone - sink; p += sink * u - (gone - ray.xyz - sink) / k;
                    float3 side = cross(way, eye); p += side * (v.vertex.x * max(air.z, away * .0011) * (1 - .55 * v.vertex.y) / max(1e-4, length(side)));
                }
                o.pos = UnityWorldToClipPos(p); o.at = v.vertex.xyz; o.at.z *= ray.w > 0 ? 1 : 2; o.color = float4(UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb, m._m22); o.color.rgb *= smoothstep(.3, 1.2, away);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float3 c = i.color.rgb; float a, white = i.color.a;
                if (i.at.z > 1.5) { float r = saturate(1 - length(i.at.xy)); a = 1.25 * r * r * r; white = white * smoothstep(.45, 1, r); }      // step U1201: the flash of a burst has no edge
                else if (i.at.z > .5) { float r = length(i.at.xy); a = r < 1 ? .55 * pow(1 - r, 2.6) : 0; white = white * smoothstep(.30, .0, r) + smoothstep(.16, .04, r); a += smoothstep(.17, .07, r); }
                else { float x = 1 - abs(i.at.x), y = saturate(1 - i.at.y); a = smoothstep(0, .8, x) * y * sqrt(y); white = white * y + .75 * smoothstep(.75, 1, y) * smoothstep(.4, 1, x); }
                float bright = max(c.r, max(c.g, c.b)); c = lerp(c, float3(1, .97, .90) * bright, saturate(white)) * a; half4 fog = half4(1, 1, 1, 1);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, fog, half4(0, 0, 0, 0));
                return half4(c * 1.35, saturate(a * bright * .7)) * fog.r;
            }
            ENDCG
        }
    }
}
