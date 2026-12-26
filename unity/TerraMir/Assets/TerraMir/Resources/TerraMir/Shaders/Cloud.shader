// Cloud puffs, like the prototype's cloudVeil117 material: a 2x2 atlas of soft cloud pictures on camera-facing
// quads, almost unlit, 87% opaque, alpha test .015, no depth writes, fogged. Which picture a puff shows is
// stored in the length of the instance matrix's z axis (1..4), as in the prototype's vertex shader; what is over
// that number (0 to .4) says how far the puff has melted away before the camera (step U733).
Shader "TerraMir/Cloud"
{
    Properties
    {
        _MainTex ("Atlas", 2D) = "white" {}
        _Opacity ("Opacity", Float) = 0.87
        _Light ("Lighter", Float) = 0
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
            #pragma multi_compile_instancing
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Opacity, _Light;
            float3 _Night;   // the evening (step U678)
            float4 _CloudLit, _CloudDim;   // step U908: a puff where the light falls on it and where it does not (Core/Heaven); w: how much of that there is, by a fine day nothing

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float seen : TEXCOORD2;
                UNITY_FOG_COORDS(1)
            };

            v2f vert(appdata v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                v2f o;
                float kind = length(float3(unity_ObjectToWorld._m02, unity_ObjectToWorld._m12, unity_ObjectToWorld._m22));
                float tile = floor(kind + .5) - 1;
                o.seen = 1 - saturate((kind - tile - 1) / .4);
                o.uv = (v.uv + float2(fmod(tile, 2), floor(tile * .5))) * .5;
                o.pos = UnityObjectToClipPos(v.vertex);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 c = tex2D(_MainTex, i.uv);
                c.a *= _Opacity * i.seen;
                clip(c.a - .015);
                float lit = .3 + .7 * smoothstep(.40, .78, dot(c.rgb, float3(.3, .5, .2)));   // the picture has its own light and shade
                c.rgb = lerp(c.rgb, 1, _Light);
                c.rgb = lerp(c.rgb * (1 - _Night), lerp(_CloudDim.rgb, _CloudLit.rgb, lit), _CloudLit.w) * .996;   // outgoingLight = diffuse * (.995 + .018 * emissive) in the prototype
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
}
