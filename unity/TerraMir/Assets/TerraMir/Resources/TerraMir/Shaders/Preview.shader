// step U482: the build menu's small pictures of the buildings. Vertex colours (times the painted atlas, white when
// there is none) under one fixed light, so a picture needs no scene lights and can be drawn outside a camera.
Shader "TerraMir/Preview"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} _Clad ("Laid on by Core/Cladding", Float) = 0 }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        Pass
        {
            Cull Off ZWrite On ZTest LEqual
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex; float _Clad;
            #include "Cladding.cginc"
            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float4 on : TEXCOORD1; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 tile : TEXCOORD2; float4 color : COLOR; };
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv; o.color = v.color; o.tile = v.on.xyz;
                o.n = UnityObjectToWorldNormal(v.normal);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float3 n = normalize(i.n + 1e-5);
                float lit = .58 + .42 * abs(dot(n, normalize(float3(.45, .8, -.4))));
                float3 seen = _Clad > .5 ? cladLight(i.uv, i.tile.xy, i.tile.z, i.color.a).xxx : tex2D(_MainTex, i.uv).rgb;
                return fixed4(seen * i.color.rgb * lit, 1);
            }
            ENDCG
        }
    }
}
