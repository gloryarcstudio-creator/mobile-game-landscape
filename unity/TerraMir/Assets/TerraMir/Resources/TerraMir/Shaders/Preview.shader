// step U482: the build menu's small pictures of the buildings. Vertex colours (times the painted atlas, white when
// there is none) under one fixed light, so a picture needs no scene lights and can be drawn outside a camera.
Shader "TerraMir/Preview"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} _Clad ("Laid on by Core/Cladding", Float) = 0 _Shade ("A shadow of this strength", Float) = 0 }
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
            sampler2D _MainTex; float _Clad, _Shade;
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
                if (_Shade > 0) return fixed4(0, 0, 0, _Shade);
                float3 n = normalize(i.n + 1e-5);
                // step U834: the sun from the left and from before, the sky from above, a little light from the ground: the roof, the front and the side each in a tone of its own
                float sun = saturate(dot(n, normalize(float3(-.42, .74, -.52)))), sky = n.y * .5 + .5;
                float3 lit = lerp(float3(.50, .48, .50), float3(.70, .74, .80), sky) + float3(.62, .56, .44) * sun;
                float3 seen = _Clad > .5 ? cladLight(i.uv, i.tile.xy, i.color.a).xxx : tex2D(_MainTex, i.uv).rgb;
                return fixed4(seen * i.color.rgb * lit, 1);
            }
            ENDCG
        }
    }
}
