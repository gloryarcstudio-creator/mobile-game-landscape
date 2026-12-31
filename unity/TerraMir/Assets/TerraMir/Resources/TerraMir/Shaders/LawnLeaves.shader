// Step U1016: the lawn where the plants of the jungle stand in it (Core/Undergrowth): some of their faces are cards with the pictures of Core/Fronds, cut out of them. Apart from Lawn.shader, so that the grass
// everywhere else is not slowed down by it. uv2: the place in the picture; its third number: 1 for a card.
Shader "TerraMir/LawnLeaves"
{
    Properties { _Grow ("Grown", Float) = 1 _Near ("Seen from, to", Vector) = (26, 40, 0, 0) _Close ("Fine heads within, these are they", Vector) = (0, 0, 0, 0) _Fronds ("Leaves", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest+10" }
        LOD 200
        Cull Off
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert nolightmap nodynlightmap nodirlightmap nometa noforwardadd
        #pragma target 3.5
        #define LEAVES 1
        #include "ThreeLambert.cginc"
        #include "Meadow.cginc"
        struct Input { float4 color : COLOR; float3 green; float flower; float3 card; };
        #include "Lawn.cginc"

        sampler2D _Fronds;

        void surf(Input IN, inout SurfaceOutput o)
        {
            float up = saturate(IN.color.a);
            float3 grass = IN.green * lerp(float3(.52, .62, .66), float3(2.0, 1.40, 1.55), up * sqrt(up)) * (.82 + .30 * IN.color.g) * lerp(.84, 1.12, step(.5, IN.color.b));      // step U1076: folded along its middle, one half in the light
            float3 c = lerp(grass, IN.color.rgb, IN.flower); float4 leaf = tex2D(_Fronds, IN.card.xy); float card = step(.5, IN.card.z);
            clip(leaf.a - .40 * card);
            float3 own = lerp(lerp(c, float3(.05, .25, .06), leaf.b), float3(.42, .56, .17), leaf.g) * (.24 + 1.30 * leaf.r);
            float bract = card * step(.8, IN.card.x); own = lerp(own, lerp(c, float3(.98, .80, .76), leaf.g * .85) * (.30 + 1.10 * leaf.r), bract);      // step U1120
            o.Albedo = lerp(c, own, card); o.Emission = o.Albedo * (.05 * card); o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
}
