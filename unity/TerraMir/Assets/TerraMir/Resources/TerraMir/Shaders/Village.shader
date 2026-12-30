Shader "TerraMir/Village"
{
    Properties { _MainTex ("Painted surfaces", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Beside.cginc"
        #include "Snowcap.cginc"
        #include "Grit.cginc"
        sampler2D _MainTex;
        // The lit windows (step U679). HeadlandArt gives the panes of glass the vertex alpha 0; _Lamps is the evening, 0..1. Each building has
        // its own moment to put the light on and its own warmth; one that is still going up (scaled down in y) stays dark.
        float _Lamps;
        struct Input { float2 uv_MainTex; float4 color : COLOR; float lamp; float warm; float3 worldPos; float3 worldNormal; float snow; float3 wood; };
        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float own = frac(dot(floor(float2(unity_ObjectToWorld._m03, unity_ObjectToWorld._m23) + .5), float2(.6180, .4142)));
            o.lamp = smoothstep(.12 + own * .5, .3 + own * .5, _Lamps) * step(.97, unity_ObjectToWorld._m11);
            o.warm = frac(own * 7.3);
            o.snow = v.texcoord.z;
            o.wood = v.texcoord1.xyw;      // step U1141 (Core/Planks): where it lies on a board, and how much of the grain is seen
        }
        void surf(Input i, inout SurfaceOutput o)
        {
            #ifndef UNITY_PASS_SHADOWCASTER
            if (_LeafSight.w > 0) clip(Beside(i.worldPos));      // step U941: an old olive before the lens hid the whole companion
            if (_PostSight.w > 0) clip(Gone(i.worldPos, i.worldNormal.y));
            #endif
            o.Albedo = tex2D(_MainTex, i.uv_MainTex).rgb * i.color.rgb * Fibres(i.wood.xy, i.wood.z);
            o.Albedo = Grit(o.Albedo, i.worldPos, step(i.wood.z, -.5));      // step U1142
            o.Albedo = snowcap(o.Albedo, i.worldPos, i.worldNormal.y, i.snow);
            float lit = (1 - i.color.a) * i.lamp;
            o.Albedo *= 1 - lit;
            o.Emission = lerp(float3(1, .69, .25), float3(1, .47, .12), i.warm) * lit;   // 0xffd88a to 0xffb661, linear
            o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
