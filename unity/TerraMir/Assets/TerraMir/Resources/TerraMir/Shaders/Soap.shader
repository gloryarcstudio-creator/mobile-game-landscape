// A soap bubble (step U1175) on a quad that faces the camera, reckoned as a ball: clear in the middle, a thin bright rim, over it the colours of the film, which drift and run down it,
// a window of sky up on the left and its small image upside down on the right below. The length of the matrix's z axis, 1 and more, tells the bubbles apart.
// In the instance's linear colour, no depth writes, fogged; dimmer in the evening.
Shader "TerraMir/Soap"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+3" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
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

            float3 _Night;
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float3 uv : TEXCOORD0; half4 color : COLOR; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o; float own = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                o.uv = float3(v.uv * 2 - 1, own); o.pos = UnityObjectToClipPos(v.vertex); o.color = UNITY_ACCESS_INSTANCED_PROP(Props, _Color);
                o.color.a = smoothstep(.12, .45, -UnityObjectToViewPos(float4(0, 0, 0, 1)).z);      // right before the lens of a walk it is gone
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            // a window of sky in the ball: at this angle, so far from the middle, half so high and so wide
            float pane(float2 p, float2 at, float2 size) { float2 way = normalize(at); float r = length(p), side = dot(p, float2(-way.y, way.x)); return smoothstep(size.x, size.x * .55, abs(r - length(at))) * smoothstep(size.y, size.y * .7, abs(side)); }

            half4 frag(v2f i) : SV_Target
            {
                float2 p = i.uv.xy; float r = length(p), t = fmod(_Time.y, 200), z = sqrt(saturate(1 - r * r)), rim = pow(1 - z, 1.9), own = i.uv.z * 7.3;
                float film = .75 + .45 * p.y + 1.1 * rim + .20 * sin(p.x * 3.1 + sin(p.y * 2.6 + t * .7 + own) * 1.4 + own) + .12 * sin(p.y * 5.3 - t * .5 + p.x * 2.2 + own * 2);
                float3 hue = .5 + .5 * cos(6.2832 * (film * float3(1.00, 1.17, 1.38) + float3(.02, .36, .66))); float3 c = lerp(hue * hue * 1.1 + .12, i.color.rgb, .30);
                float a = lerp(.10, .86, rim), up = pane(p, float2(-.42, .46), float2(.15, .30)), low = pane(p, float2(.46, -.50), float2(.09, .20));
                float3 lit = c * a + float3(1, 1, 1) * (up * .62 + low * .28 + .25 * rim * saturate(p.y)); a = saturate(a * .75 + up * .55 + low * .22);
                float edge = smoothstep(1, .93, r) * i.color.a; half4 fog = half4(1, 1, 1, 1), o = half4(lit * (1 - _Night * .62), a);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, fog, half4(0, 0, 0, 0));
                return o * (edge * fog.r);
            }
            ENDCG
        }
    }
}
