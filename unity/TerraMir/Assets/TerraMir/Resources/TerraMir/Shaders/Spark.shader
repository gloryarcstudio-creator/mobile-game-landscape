// Glowing bits, each with its own colour (step U50: the fire pits' glow and sparks, the prototype's additive THREE.Points
// with glowTex): additive, the vertex colour (the glow's fall-off from the centre) times the instance's linear colour,
// both faces, no depth writes. Fog fades it to nothing, as it should for added light.
Shader "TerraMir/Spark"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
        _Lens ("So near to the lens it is gone (x) and so far it is whole (y)", Vector) = (.4, 2, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend One One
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

            float4 _Lens;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color * UNITY_ACCESS_INSTANCED_PROP(Props, _Color) * smoothstep(_Lens.x, _Lens.y, -UnityObjectToViewPos(v.vertex).z);      // step U909: on a walk a light right before the lens is not a lamp; step U969: the fireflies themselves grow smaller there
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                half4 c = half4(i.color.rgb, 1);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, c, half4(0, 0, 0, 0));
                return c;
            }
            ENDCG
        }
    }
}
