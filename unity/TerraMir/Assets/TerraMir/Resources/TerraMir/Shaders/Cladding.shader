// The plain buildings of the U455 island (step U692): vertex colours times a tile of VillageCladding, laid on by Core/Cladding.
// uv: the place on the picture in tiles; uv2: the tile's column and row, which stuff it is, 1 and as much more as the wind moves the corner (the farm's plants, step U741); the colour's alpha: how much of the picture is seen.
// Below 0 that last number says that the corner is of glass that shines in the evening (step U797, Core/Quayside): -1, and as much less as this pane waits for its turn.
Shader "TerraMir/Cladding"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} _CutAt ("A look into the house", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        sampler2D _MainTex;
        #include "Cladding.cginc"
        #include "Grit.cginc"
        #include "Cutaway.cginc"
        #include "Snowcap.cginc"
        struct Input { float2 uv_MainTex; float4 color : COLOR; float3 tile; float lamp; float3 worldPos; float3 worldNormal; float snow; };
        float _Breeze, _Lamps;
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.tile = v.texcoord1.xyz; float turn = saturate(-v.texcoord1.w - 1) * .5; o.lamp = step(v.texcoord1.w, -.5) * smoothstep(.12 + turn, .3 + turn, _Lamps); float sway = max(0, v.texcoord1.w - 1);
            float3 at = mul(unity_ObjectToWorld, v.vertex).xyz; o.snow = v.texcoord.z; float wave = sin(_Breeze * 1.9 - dot(at.xz, float2(1.9, -1.2))), gust = .55 + .45 * sin(_Breeze * .37 + dot(at.xz, float2(.09, .13)));
            v.vertex.xyz += mul(float3(.044, -.005, .026), (float3x3)unity_ObjectToWorld) * sway * ((wave * .5 + .5) * gust + .14 * sin(_Breeze * 5.3 + at.x * 9 + at.z * 13));
        }
        void surf(Input i, inout SurfaceOutput o)
        {
            if (_CutAt.w > 0) clip(Cutaway(i.worldPos));      // step U1187
            o.Albedo = i.color.rgb * cladLight(i.uv_MainTex, i.tile.xy, i.color.a);
            o.Albedo *= abs(i.tile.x - 2) + i.tile.y > .1 ? 1 : Fibres(i.uv_MainTex, i.color.a);      // step U1141: the boards
            o.Albedo = Grit(o.Albedo, i.worldPos, step(abs(i.tile.x - 3) + abs(i.tile.y - 2) + i.color.a, .1));      // step U1142; a tile of clay is told by the picture of birch bark, of which nothing is seen (SiteView.Leaf)
            o.Albedo = snowcap(o.Albedo, i.worldPos, i.worldNormal.y, i.snow);
            float lit = saturate(i.lamp); o.Albedo *= 1 - lit;
            o.Emission = float3(1, .60, .20) * lit;
            o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
