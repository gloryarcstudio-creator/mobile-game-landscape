// Step U750: boulders and crags (Core/Boulders). The same painted rock as on the slopes, laid over them from three sides, so that a boulder belongs to its hill; in the snow it has a cap of snow, in
// the meadows and the forest moss on its upper side, in the sea it is wet and dark. The vertex colour is the stone's own tint and shade.
Shader "TerraMir/Stone"
{
    Properties
    {
        _MainTex ("Painted rock", 2D) = "white" {}
        [NoScaleOffset] _Biomes ("Climate: jungle, rock, snow, sand", 2D) = "black" {}
        _MapScale ("Inverse map size", Vector) = (.014286,.005882,0,0)
        _Grey ("How grey it is where the rock is brown (step U790: the monuments)", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert fullforwardshadows addshadow
        #pragma multi_compile_instancing
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        #include "Cinder.cginc"
        sampler2D _MainTex, _Biomes;
        float4 _MapScale; float _Grey, _GroundFine;
        #include "Chisel.cginc"
        struct Input { float4 color : COLOR; float3 worldPos; float3 worldNormal; };
        void vert(inout appdata_full v, out Input o) { UNITY_INITIALIZE_OUTPUT(Input, o); }
        void surf(Input i, inout SurfaceOutput o)
        {
            float3 p = i.worldPos, n = normalize(i.worldNormal);
            float4 zones = tex2D(_Biomes, float2(p.x, -p.z) * _MapScale.xy);
            float snow = smoothstep(.3, .8, zones.b), rock = saturate(zones.g + zones.b), meadow = saturate(1 - zones.g - zones.b - zones.a);
            float3 w = pow(abs(n), 4); w /= max(.0001, w.x + w.y + w.z);
            float3 mineral = tex2D(_MainTex, p.zy * .52).rgb * w.x + tex2D(_MainTex, p.xz * .52 + .37).rgb * w.y + tex2D(_MainTex, p.xy * .52).rgb * w.z;
            float3 bend = float3(sin(p.y * 9.1 + p.x * 6.3), sin(p.x * 7.7 + p.z * 5.9), sin(p.z * 8.3 - p.y * 5.1)) * .16; mineral *= Chisel(p, bend, min(length(ddx(p)), length(ddy(p))));      // step U1138
            float light = dot(mineral, float3(.3, .5, .2));
            // step U1126: the banks between the meadows are of earth with grey stones in it, and what lies on the meadows is of that stone; in the dry lands it stays as red as the rock there
            float3 local = lerp(mineral, light * float3(1.13, 1.02, .87), saturate(meadow * 1.4) * .80);
            float3 stone = lerp(local, light * float3(1.06, 1.1, 1.12), max(rock * .75, _Grey)) * i.color.rgb * float3(1.05, 1.07, 1.06);
            float top = n.y + (light - .42) * .9;
            float moss = smoothstep(.58, .86, top) * meadow * smoothstep(1.35, 1.7, p.y) * smoothstep(-.35, .5, sin(p.x * 2.7 + 1.3 * sin(p.z * 2.1)) + sin(p.z * 3.1 + p.x));
            stone = lerp(stone, float3(.17, .36, .045) * (.55 + light), moss * .78);
            stone = lerp(stone, float3(.80, .88, .95) * (.86 + .2 * light), smoothstep(.60, .82, top) * snow);
            float2 cinder = Cinder(p, 0); stone = lerp(stone, Basalt(light, .12) * 1.15, cinder.x * .9);      // step U972
            float wet = 1 - smoothstep(.93, 1.16, p.y + (light - .42) * .3);
            stone *= lerp(float3(1, 1, 1), float3(.62, .70, .68), wet);
            stone = lerp(stone, float3(.058, .253, .227), smoothstep(.5, 3.8, max(0, .93 - p.y)) * .58);
            o.Albedo = max(.001, stone); o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
