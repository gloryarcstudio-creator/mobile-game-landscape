Shader "TerraMir/Village"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} _CutAt ("A look into the house", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Beside.cginc"
        #include "Snowcap.cginc"
        #include "Grit.cginc"
        #include "Cutaway.cginc"
        sampler2D _MainTex;
        // The lit windows (step U679). HeadlandArt gives the panes of glass the vertex alpha 0; _Lamps is the evening, 0..1. Each building has
        // its own moment to put the light on and its own warmth; one that is still going up (scaled down in y) stays dark.
        float _Lamps;
        // step U1152: what goes from corner to point travels in ten parcels at most, and each of these names was one: with the wood's there were eleven, Unity gave the shader up and drew the village with its plain one, bright in
        // the dark and without a lit window. own: how much the lamp shines, how warm, how much snow lies, how much of the wood's grain is seen; grain: where it lies on a board
        struct Input { float2 uv_MainTex; float4 color : COLOR; float3 worldPos; float3 worldNormal; float4 own; float2 grain; };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float own = frac(dot(floor(float2(unity_ObjectToWorld._m03, unity_ObjectToWorld._m23) + .5), float2(.6180, .4142)));
            o.own = float4(smoothstep(.12 + own * .5, .3 + own * .5, _Lamps) * step(.97, unity_ObjectToWorld._m11), frac(own * 7.3), v.texcoord.z, v.texcoord1.w);
            o.grain = v.texcoord1.xy;      // step U1141 (Core/Planks)
        }
        void surf(Input i, inout SurfaceOutput o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            if (_LeafSight.w > 0 && _CutAt.w < .5) clip(Beside(i.worldPos) + Laid(i.worldPos));      // step U941: an old olive before the lens hid the whole companion
            if (_PostSight.w > 0) clip(Gone(i.worldPos, i.worldNormal.y));
            if (_AwningLow.w > 0) clip(Awning(i.worldPos));      // step U1251
            #endif
            if (_CutAt.w > 0) clip(Cutaway(i.worldPos));      // step U1187
            o.Albedo = tex2D(_MainTex, i.uv_MainTex).rgb * i.color.rgb * Fibres(i.grain, i.own.w);
            o.Albedo = Grit(o.Albedo, i.worldPos, step(i.own.w, -.5));      // step U1142
            o.Albedo = snowcap(o.Albedo, i.worldPos, i.worldNormal.y, i.own.z);
            float lit = (1 - i.color.a) * i.own.x;
            o.Albedo *= 1 - lit;
            o.Emission = lerp(float3(1, .69, .25), float3(1, .47, .12), i.own.y) * lit;   // 0xffd88a to 0xffb661, linear
            o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
