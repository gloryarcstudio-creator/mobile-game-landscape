// Step U1285: the sea water in the ditch of a sand castle and the sheet of foam that brought it. Red of the model: how much of it is foam; green: how much of it there is at all.
Shader "TerraMir/Moat"
{
    Properties
    {
        _Calm ("How still it lies", Float) = 1
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Offset -1, -1
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"
            #include "Dusk.cginc"
            #include "Grit.cginc"

            float3 _HemiSky, _HemiGround;
            float _Calm;

            struct appdata { float4 vertex : POSITION; float4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 mark : TEXCOORD0; float3 world : TEXCOORD1; UNITY_FOG_COORDS(2) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.world = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;
                o.mark = v.color;
                o.pos = UnityWorldToClipPos(o.world);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float foam = saturate(i.mark.r), there = saturate(i.mark.g), t = _Time.y;
                float3 view = normalize(_WorldSpaceCameraPos - i.world);
                float a = Clump(float3(i.world.x * 21 + t * .55, t * .42, i.world.z * 21 - t * .30)), b = Clump(float3(i.world.x * 47 - t * .8, t * .6 + 9, i.world.z * 47 + t * .5)), wave = a * .65 + b * .35;
                float graze = 1 - saturate(view.y), back = saturate(.22 + .60 * graze * graze + (wave - .5) * .55);
                float3 sky = _HemiSky * float3(.46, 1.02, 1.04), deep = _HemiSky * float3(.090, .740, .720);
                float3 c = lerp(deep, sky, back) + _HemiSky * (1.1 * smoothstep(.68, .82, wave) * (1 - foam));
                float lace = smoothstep(.34, .66, foam * 1.15 + (b - .5) * .8 + (a - .5) * .4);
                c = lerp(c, _HemiSky * float3(1.85, 1.90, 1.82), lace);
                c = Dusky(c, .5); c *= lerp(1, float3(.20, .84, .74), _Moonlit.w * (1 - lace));      // the evening sea is no violet
                fixed4 o = fixed4(max(c, 0), there * lerp(.78 + .14 * saturate(_Moonlit.w), .95, lace) * lerp(1, lerp(.45, 1, lace), step(.001, foam)));
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
