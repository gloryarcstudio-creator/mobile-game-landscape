// The mountain brook's ribbon (step U261), like the prototype's brkMat: Lambert with the streak texture (brkTex, its colours taken
// as they are; scrolled by the material's texture offset), see-through (opacity in _Color's alpha, .9), no depth writes, pulled
// towards the camera (polygonOffset -2) so it lies on the ground it is laid over.
Shader "TerraMir/Brook"
{
    Properties
    {
        _MainTex ("Streaks", 2D) = "white" {}
        _Color ("Tint (linear) and opacity", Color) = (1, 1, 1, 0.9)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        Offset -2, -2
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        sampler2D _MainTex;
        fixed4 _Color;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            o.Albedo = c.rgb * _Color.rgb;
            o.Alpha = _Color.a;
            o.Gloss = 1;
        }
        ENDCG
    }
}
