// Step U1134: a puddle. It was a flat grey disc with a sharp edge. Now it has an outline of its own in every place, a dark wet rim, lets the ground shine through where it is shallow, gives back the sky the more
// one looks along it, and the drops draw rings on it (Rain.cginc). The model is a disc; _Rim is its radius. In the instance's colour: the page's own for it (only its opacity is used).
Shader "TerraMir/Pool"
{
    Properties
    {
        _Color ("The page's colour, opacity", Color) = (1, 1, 1, 1)
        _Rim ("The disc's radius", Float) = .5
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Offset -2, -2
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
            #include "Rain.cginc"

            float3 _HemiSky, _HemiGround;
            float _Rim;
            UNITY_INSTANCING_BUFFER_START(Props)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
            UNITY_INSTANCING_BUFFER_END(Props)

            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 pos : SV_POSITION; float4 at : TEXCOORD0; float3 world : TEXCOORD1; UNITY_FOG_COORDS(2) };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                o.world = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;
                float2 middle = float2(unity_ObjectToWorld._m03, unity_ObjectToWorld._m23);
                o.at = float4(v.vertex.xz / _Rim, dot(floor(middle * 3), float2(1.7, 2.3)), UNITY_ACCESS_INSTANCED_PROP(Props, _Color).a);
                o.pos = UnityWorldToClipPos(o.world);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float r = length(i.at.xy), turn = atan2(i.at.y, i.at.x), own = i.at.z;
                float bank = .82 + .07 * sin(turn * 2 + own) + .055 * sin(turn * 3 + own * 1.7) + .035 * sin(turn * 5 + own * 2.9);
                float deep = bank - r, soft = fwidth(deep) + .012;
                float water = smoothstep(0, soft * 1.5, deep), damp = smoothstep(-.17, -.01, deep) * (1 - water);
                float3 view = normalize(_WorldSpaceCameraPos - i.world);
                float graze = 1 - saturate(view.y), back = .30 + .62 * graze * graze;
                float pixel = length(fwidth(i.world.xz)) * .7, ring = Rings(i.world.xz, pixel, Rained(i.world.xz).y) * water * smoothstep(0, .12, deep);
                float3 sky = _HemiSky * float3(.27, .34, .40), mud = _HemiSky * float3(.055, .058, .050);
                float veil = .5 + .5 * sin(i.world.x * 1.9 + i.world.z * 1.3 + .8 * sin(i.world.z * 2.1));      // a cloud's paler and darker part in it
                float3 c = lerp(mud, sky * (.78 + .34 * veil), back) + sky * ring * 1.15;
                c = lerp(c, mud * .8, .5 * (1 - smoothstep(0, .10, deep)) * water);
                c = lerp(mud, Dusky(c, .5), water);
                float a = max(water * lerp(.55, .90, smoothstep(0, .30, deep)), damp * .42) * saturate(i.at.w * 1.3) * saturate(1 - smoothstep(.96, 1, r));
                fixed4 o = fixed4(max(c, 0), a);
                UNITY_APPLY_FOG(i.fogCoord, o);
                return o;
            }
            ENDCG
        }
    }
}
