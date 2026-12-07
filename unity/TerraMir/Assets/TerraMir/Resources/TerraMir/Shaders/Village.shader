Shader "TerraMir/Village"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf ThreeLambert fullforwardshadows addshadow
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; float4 color : COLOR; };
        void surf(Input i, inout SurfaceOutput o)
        {
            o.Albedo = tex2D(_MainTex, i.uv_MainTex).rgb * i.color.rgb;
            o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
