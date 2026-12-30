// Step U1135 (Runtime/FogView): the fog of a foggy spell. It lies on the sea and creeps over the lowest terraces, and whatever stands higher looks out of it. One level sheet is drawn over
// the houses; how much fog one looks through comes from the depth of the picture: from where the look enters it down to the ground or the water. Its upper side is hilly, so that it has banks, holes and tongues, and it drifts.
Shader "TerraMir/Fog"
{
    Properties
    {
        [NoScaleOffset] _MainTex ("Wisps", 2D) = "gray" {}
        _Color ("Colour", Color) = (.9, .95, 1, 1)
        _Thick ("How thick, how hilly its upper side is, the water's level, how far it reaches", Vector) = (1, 1, .93, 60)
        _Drift ("How far it has drifted, and the wind's sine and cosine", Vector) = (0, 0, 0, 1)
        _Middle ("What one looks at; w: how high its hills reach", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+4" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);
            sampler2D _MainTex;
            float4 _Color, _Drift, _Thick, _Middle;

            struct appdata { float4 vertex : POSITION; };
            struct v2f { float4 pos : SV_POSITION; float4 screen : TEXCOORD0; float3 world : TEXCOORD1; float eye : TEXCOORD2; };

            v2f vert(appdata v)
            {
                v2f o;
                o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screen = ComputeScreenPos(o.pos);
                o.eye = -UnityObjectToViewPos(v.vertex).z;
                return o;
            }

            // along the wind the wisps are twice as long as they are wide
            float wisp(float2 p, float size)
            {
                p = float2(p.x * _Drift.w - p.y * _Drift.z, p.x * _Drift.z + p.y * _Drift.w);
                return tex2D(_MainTex, p * float2(.115, .062) * size).r;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float3 toCamera = _WorldSpaceCameraPos.xyz - i.world;
                float down = max(toCamera.y, .05);
                float seen = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.screen))) / max(.001, i.eye);
                float on = min(seen, (_WorldSpaceCameraPos.y - _Thick.z) / down);      // the water does not stand in the depth: the look ends on its surface
                float3 end = _WorldSpaceCameraPos.xyz - toCamera * on;
                float full = max(0, _Middle.w - end.y);                                 // how deep under the fog's highest hills the ground lies there
                float2 top = _WorldSpaceCameraPos.xz - toCamera.xz * min(on, (_WorldSpaceCameraPos.y - _Middle.w) / down);      // where the look goes into it
                float2 middle = lerp(top, end.xz, .30);
                float wide = wisp(middle - _Drift.xy, .42), low = wisp(middle - _Drift.xy * 1.25 + 3.1, 1.05), high = wisp(top - _Drift.xy * 1.7 + 7.3, 2.3);
                float hill = saturate((wide * .52 + low * .33 + high * .15 - .26) * 1.9);
                float deep = max(0, full - _Thick.y * (1 - hill));
                float a = 1 - exp(-deep * _Thick.x * 1.75);
                // thin wisps cling to the higher terraces too, fewer the higher one gets
                float veil = smoothstep(.40, .78, wide * .45 + low * .35 + high * .20) * .66 * exp(-max(0, end.y - 1.6) * .26) * saturate((i.world.y - end.y) * .8);
                a = 1 - (1 - a) * (1 - veil * _Thick.x);
                float away = length(end.xz - _Middle.xz) / _Thick.w;
                a *= .90 * (1 - smoothstep(.62, 1, away)) * saturate(on * i.eye * .4 - .6);
                float lit = .80 + .30 * smoothstep(.25, .80, low * .55 + high * .45) * hill;
                return fixed4(_Color.rgb * lit, a * _Color.a);
            }
            ENDCG
        }
    }
}
