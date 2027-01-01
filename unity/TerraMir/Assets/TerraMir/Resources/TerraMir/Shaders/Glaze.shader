// Step U1234: a pot the player has made (Core/Claypot): its picture with the shine as alpha; wet clay and glaze throw back the sun and, along their edges, the sky. _Heat: how it glows in the kiln.
Shader "TerraMir/Glaze"
{
    Properties
    {
        _MainTex ("Picture (alpha: how it shines)", 2D) = "white" {}
        _Sheen ("Shine", Float) = 1
        _Heat ("Glow of the kiln", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        sampler2D _MainTex; float _Sheen, _Heat;

        struct Input { float2 uv_MainTex; float3 worldPos; float3 worldNormal; };

        void surf(Input IN, inout SurfaceOutput o)
        {
            float4 skin = tex2D(_MainTex, IN.uv_MainTex); float3 n = normalize(IN.worldNormal), v = normalize(_WorldSpaceCameraPos - IN.worldPos), h = normalize(v + _WorldSpaceLightPos0.xyz);
            float shine = skin.a * _Sheen, sun = saturate(dot(n, h)), edge = 1 - saturate(dot(n, v)); edge *= edge;
            o.Albedo = skin.rgb * (1 - .7 * _Heat);
            o.Alpha = 1;
            o.Gloss = 1;
            o.Emission = _HemiSky * shine * (1.5 * pow(sun, 90) + .16 * pow(sun, 10) + .30 * edge * edge * saturate(.5 + .5 * n.y)) + float3(1.5, .34, .045) * _Heat * (.55 + .45 * (1 - edge));
        }
        ENDCG
    }
    FallBack "Diffuse"
}
