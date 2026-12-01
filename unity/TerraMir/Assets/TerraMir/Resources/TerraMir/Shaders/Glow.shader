// The warm pool of light before a door in the evening (poolMat, step U30): additive, the vertex colour (warm at the
// centre, black at the rim) times the opacity in _Color.a, both faces, no depth writes. Fog fades it to nothing, as
// it should for added light.
Shader "TerraMir/Glow"
{
    Properties
    {
        _Color ("Colour (linear) and opacity", Color) = (1, 1, 1, 0)
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull (Off for the flat pools, Back for the lanterns' balls)", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull [_Cull]
        Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            fixed4 _Color;

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; UNITY_FOG_COORDS(1) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = fixed4(i.color.rgb * _Color.rgb * _Color.a, 1);
                UNITY_APPLY_FOG_COLOR(i.fogCoord, c, fixed4(0, 0, 0, 0));
                return c;
            }
            ENDCG
        }
    }
}
