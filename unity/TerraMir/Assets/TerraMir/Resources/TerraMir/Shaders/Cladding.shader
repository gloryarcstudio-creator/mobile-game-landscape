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
        #include "Cladding.cginc"
        struct Input { float2 uv_MainTex; float4 color : COLOR; float3 tile; };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.tile = v.texcoord1.xyz;
        }
        void surf(Input i, inout SurfaceOutput o)
        {
            o.Albedo = i.color.rgb * cladLight(i.uv_MainTex, i.tile.xy, i.tile.z, i.color.a);
            o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
