// Step U739: the blades of grass and the small flowers of the meadows (Core/Lawn, Runtime/LawnView). A blade is as green at its root as the ground it stands on and lighter toward its tip;
// the wind runs over the meadow in waves, and far from the camera the blades sink into the ground.
// uv: where the plant stands; w: 1 for a flower, whose colour is the vertex colour, 0 for grass (red: the forest's share, green: its own tone), 2 more for a plant that is growing up now (_Grow),
// a quarter more for a tall one of the jungle or the sands (step U957).
// alpha: how high the corner is, 0 to 1
// _PartAt, _PartBy: who stands among the tall plants (Core/Parting): the middle and direction, half the length, half the thickness, how far they have parted
// _LeafSight: the companion of a walk and how wide the sight on them is (CameraRig.Beside), 0: no walk
// _SpreadAt, _SpreadBy: what lies on the grass (Core/Spreads): its middle and direction, half its sides, whether it is round, how far the grass has lain down
Shader "TerraMir/Lawn"
{
    Properties { _Grow ("Grown", Float) = 1 _Near ("Seen from, to", Vector) = (26, 40, 0, 0) _Close ("Fine heads within, these are they", Vector) = (0, 0, 0, 0) }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" }
        LOD 200
        Cull Off
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert nolightmap nodynlightmap nodirlightmap nometa noforwardadd
        #pragma target 3.5
        #include "ThreeLambert.cginc"
        #include "Meadow.cginc"

        struct Input { float4 color : COLOR; float3 green; float flower; };
        #include "Lawn.cginc"

        void surf(Input IN, inout SurfaceOutput o)
        {
            float up = IN.color.a;
            float3 grass = IN.green * lerp(float3(.52, .62, .66), float3(2.0, 1.40, 1.55), up * sqrt(up)) * (.82 + .30 * IN.color.g) * lerp(.84, 1.12, step(.5, IN.color.b));      // step U1076: folded along its middle, one half in the light
            o.Albedo = lerp(grass, IN.color.rgb, IN.flower); o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
}
