// Step U1265: a small thing of clear glass that stands close to the eye (a jam jar): one sees through its middle, its edges throw back the sky, and the sun makes a small spot and a long gleam on it. Drawn twice: the far side first.
Shader "TerraMir/Jar"
{
    Properties
    {
        _Shine ("How much it shines", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        float _Shine;

        struct Input { float3 worldPos; float3 worldNormal; };

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 n = normalize(IN.worldNormal), v = normalize(_WorldSpaceCameraPos - IN.worldPos), h = normalize(v + _WorldSpaceLightPos0.xyz);
            float edge = 1 - saturate(dot(n, v));
            float rim = edge * edge;
            float sun = saturate(dot(n, h));
            float streak = pow(sun, 14) * .30;
            float spot = pow(sun, 120) * 1.6;
            o.Albedo = float3(.70, .84, .86);
            o.Emission = _HemiSky * _Shine * (.16 * rim * edge + streak + spot);
            o.Alpha = saturate(.03 + .66 * rim + streak * .6 + spot * .7);
            o.Gloss = 1;
        }
        ENDCG
    }
}
