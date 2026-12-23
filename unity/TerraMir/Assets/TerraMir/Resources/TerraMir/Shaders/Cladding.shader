// The plain buildings of the U455 island (step U692): vertex colours times a tile of VillageSurfaces divided by its mean light, laid on by Core/Cladding.
// uv: the place on the picture in tiles; uv2: the tile's column and row, which stuff it is, 1; the colour's alpha: how much of the picture is seen.
Shader "TerraMir/Cladding"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; float4 color : COLOR; float2 tile; float seen; };
        // how light the tiles are on average, linear, by Cladding.STUFF
        static const float MEAN[11] = { 1, 0.453, 0.196, 0.225, 0.824, 0.583, 0.411, 0.473, 0.294, 0.507, 0.743 };
        static const float3 LIGHT = float3(.3, .5, .2);
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.tile = v.texcoord1.xy;
            o.seen = v.texcoord1.w / MEAN[(int)(v.texcoord1.z + .5)];
        }
        void surf(Input i, inout SurfaceOutput o)
        {
            float2 cell = float2(.125, .25), size = cell * .96, at = (float2(i.tile.x, 3 - i.tile.y) + .02) * cell + frac(i.uv_MainTex) * size;
            float2 dx = ddx(i.uv_MainTex), dy = ddy(i.uv_MainTex);
            float far = max(length(dx), length(dy)), keep = min(1, .06 / max(far, 1e-5));   // tiles in a pixel: from a 16th on the neighbours on the picture would show
            float light = dot(tex2Dgrad(_MainTex, at, dx * size * keep, dy * size * keep).rgb, LIGHT);
            o.Albedo = i.color.rgb * lerp(1, light * i.seen, i.color.a * smoothstep(.16, .05, far));
            o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
