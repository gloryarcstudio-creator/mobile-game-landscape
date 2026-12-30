// Step U1168 (Runtime/EveningView): the comet on the still sea, seen from above. Two white wedges with sharp edges had looked like a searchlight; now it is the comet of the sky (Comet.cginc), softer and broken by the
// ripples. The strip: x along the tail from a little before the head, y aside, both in lengths of the tail. Added light.
Shader "TerraMir/Comet"
{
    Properties
    {
        _Bright ("How bright", Float) = 0
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+9" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend One One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "Comet.cginc"

            float _Bright;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float2 at : TEXCOORD0; float2 sea : TEXCOORD1; };

            v2f vert(appdata v)
            {
                v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.at = v.vertex.xy; o.sea = mul(unity_ObjectToWorld, v.vertex).xz; return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                float2 s = i.sea; float a = sin(s.y * 5.1 + sin(s.x * 1.3 + _Time.y * .7) * 1.6 + _Time.y * 1.5), b = sin(s.y * 11.7 + s.x * 2.3 - _Time.y * 2.1);
                float2 at = i.at + float2(b * .006, a * .010 + b * .006);
                float3 c = CometLight(at.x, at.y, length(at) * .30) * (.74 + .26 * a * b);
                float2 rim = saturate(float2(min(i.at.x + .30, 1.05 - i.at.x), .5 - abs(i.at.y)) * 8);
                return half4(c * _Bright * 1.7 * rim.x * rim.y, 1);
            }
            ENDCG
        }
    }
}
