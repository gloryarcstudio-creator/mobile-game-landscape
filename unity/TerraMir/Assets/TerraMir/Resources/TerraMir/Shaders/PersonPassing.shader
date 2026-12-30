// Person during a walk (step U894, Runtime/Figures): whoever stands or passes right before the camera is sifted away, dot by dot, instead of filling the picture. Dots and not a see-through colour:
// a person is laid of parts that lie in each other, and all the others keep the light and the shadows they have. How much of each is there comes in the colour's alpha; the album's pictures show
// everybody (as in Passing.cginc, by the nearer clip plane of AlbumView's lens).
Shader "TerraMir/PersonPassing"
{
    Properties
    {
        _Color ("Colour (linear)", Color) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Linen.cginc"

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
        UNITY_INSTANCING_BUFFER_END(Props)

        struct Input
        {
            float4 color : COLOR;
            float3 at, weave;      // step U1143
            float3 worldPos;
        };

        void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); o.at = v.vertex.xyz; o.weave = v.texcoord1.xyz; }

        void surf(Input IN, inout SurfaceOutput o)
        {
            // 1/17 to 16/17 in an order that spreads them over four by four dots of the screen
            float4 at = UnityWorldToClipPos(IN.worldPos); float2 dot4 = fmod(floor((at.xy / at.w * .5 + .5) * _ScreenParams.xy), 4.), two = fmod(dot4, 2.), one = floor(dot4 * .5);
            float order = 4. * (two.x * 2. + two.y * 3. - 4. * two.x * two.y) + (one.x * 2. + one.y * 3. - 4. * one.x * one.y);
            clip((abs(_ProjectionParams.y - .3) < .05 ? 1 : UNITY_ACCESS_INSTANCED_PROP(Props, _Color).a) - (order + 1.) / 17.);
            o.Albedo = IN.color.rgb * lerp(float3(1, 1, 1), UNITY_ACCESS_INSTANCED_PROP(Props, _Color).rgb, IN.color.a);
            o.Albedo = Linen(o.Albedo, IN.at, IN.weave);
            o.Alpha = 1;
            o.Gloss = 1;
            o.Specular = .95;      // step U975, U1006: a face is no moonlit stone
        }
        ENDCG
    }
    FallBack "TerraMir/Person"
}
