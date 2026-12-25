// The part of a thing that stands behind something else (step U835): what the player is about to put down shows through the trees
// and houses before it, in its own colours, see-through as one whole. The first pass marks where the thing itself is seen; over the
// rest of its outline the depth is put back to the far end and the thing's own depth laid down; then it is painted, every point once.
Shader "TerraMir/Hidden"
{
    Properties
    {
        _MainTex ("Painted surfaces", 2D) = "white" {}
        _Clad ("Laid on by Core/Cladding", Float) = 0
        _Color ("Colour (linear) and opacity", Color) = (0.7, 1, 0.4, 0.7)
        _Wash ("How much of that colour, 1: nothing else", Float) = 0.2
        _Floor ("Nothing under this height: posts in the ground and in the sea", Float) = -100
    }
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        Pass
        {
            ColorMask 0 ZTest LEqual ZWrite Off Offset -1, -1
            Stencil { Ref 1 Comp Always Pass Replace }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Floor;
            struct v2f { float4 pos : SV_POSITION; float up : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.up = mul(unity_ObjectToWorld, v).y - _Floor; return o; }
            fixed4 frag(v2f i) : SV_Target { clip(i.up); return 0; }
            ENDCG
        }
        Pass
        {
            ColorMask 0 ZTest Always ZWrite On
            Stencil { Ref 1 Comp NotEqual }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Floor;
            struct v2f { float4 pos : SV_POSITION; float up : TEXCOORD0; };
            v2f vert(float4 v : POSITION)
            {
                v2f o; o.pos = UnityObjectToClipPos(v); o.up = mul(unity_ObjectToWorld, v).y - _Floor;
                #if defined(UNITY_REVERSED_Z)
                o.pos.z = o.pos.w * 1e-6;
                #else
                o.pos.z = o.pos.w * (1 - 1e-6);
                #endif
                return o;
            }
            fixed4 frag(v2f i) : SV_Target { clip(i.up); return 0; }
            ENDCG
        }
        Pass
        {
            ColorMask 0 ZTest LEqual ZWrite On
            Stencil { Ref 1 Comp NotEqual }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Floor;
            struct v2f { float4 pos : SV_POSITION; float up : TEXCOORD0; };
            v2f vert(float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.up = mul(unity_ObjectToWorld, v).y - _Floor; return o; }
            fixed4 frag(v2f i) : SV_Target { clip(i.up); return 0; }
            ENDCG
        }
        Pass
        {
            ZTest LEqual ZWrite Off
            Offset -1, -1
            Blend SrcAlpha OneMinusSrcAlpha
            Stencil { Ref 1 Comp NotEqual Pass Replace }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Clad, _Wash, _Floor; float4 _Color; float3 _HemiSky, _HemiGround;
            #include "Cladding.cginc"
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float4 on : TEXCOORD1; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 tile : TEXCOORD2; float up : TEXCOORD3; float4 color : COLOR; };
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv; o.color = v.color; o.tile = v.on.xyz;
                o.n = UnityObjectToWorldNormal(v.normal); o.up = mul(unity_ObjectToWorld, v.vertex).y - _Floor;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                clip(i.up); float3 n = normalize(i.n + 1e-5);
                float3 lit = lerp(_HemiGround, _HemiSky, n.y * .5 + .5) * (1.2 + 1.4 * saturate(dot(n, normalize(float3(-.42, .74, -.52)))));   // the hour's own light, the sides of the thing told apart as in Shaders/Preview
                float3 seen = _Clad > .5 ? cladLight(i.uv, i.tile.xy, i.color.a).xxx : tex2D(_MainTex, i.uv).rgb;
                return fixed4(lerp(seen * i.color.rgb * lit, _Color.rgb, _Wash), _Color.a);
            }
            ENDCG
        }
    }
}
