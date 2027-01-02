// Step U1275: the coat of a cat that is stroked (Core/Pussfur). The skin is drawn once (shell 0) and then several times again, each time a little further out along its hairs; of each such shell only the spots that belong to a hair are left.
// The hair lies the way it is combed (second uv: the way, and how long); where a hand lies on it, it is pressed down and goes with the hand, and behind the hand it rises again. _Color.x: which shell this is, 0..1.
Shader "TerraMir/Fur"
{
    Properties
    {
        _MainTex ("The hairs from above: how high (r), their tint (g)", 2D) = "gray" {}
        _Color ("Which shell this is (x)", Vector) = (0, 0, 0, 0)
        _Hand ("Where a hand lies, how broad it is", Vector) = (0, 0, 0, 1)
        _Stroke ("The way it goes, how hard it lies", Vector) = (0, 0, 0, 0)
        _Wake ("Where it was just now", Vector) = (0, 0, 0, 1)
        _Wakeway ("The way it went there", Vector) = (0, 0, 0, 0)
        _Long ("How long the hair is", Float) = 1
        _Tiles ("How often the sheet of hairs goes into one", Float) = 7
        _Sheen ("How it shines", Float) = 1
        _Rest ("1: a skin that bends; the first uv says where its corners are at rest", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        LOD 200
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.5
        #include "ThreeLambert.cginc"

        sampler2D _MainTex; float4 _Hand, _Stroke, _Wake, _Wakeway; float _Long, _Tiles, _Sheen, _Rest;

        UNITY_INSTANCING_BUFFER_START(Props)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Color)
        UNITY_INSTANCING_BUFFER_END(Props)

        struct Input { float4 tone : COLOR; float3 worldPos; float3 worldNormal; float4 root; float3 face; float3 lies; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o); float shell = UNITY_ACCESS_INSTANCED_PROP(Props, _Color).x; float3 p = v.vertex.xyz, n = v.normal, comb = v.texcoord1.xyz; float tall = v.texcoord1.w * _Long;
            float3 a = p - _Hand.xyz, b = p - _Wake.xyz; float lies = _Stroke.w * exp(-dot(a, a) / (_Hand.w * _Hand.w)), was = _Wakeway.w * exp(-dot(b, b) / (_Wake.w * _Wake.w)), all = saturate(lies + was);
            float3 drawn = _Stroke.xyz * lies + _Wakeway.xyz * was; drawn -= n * dot(drawn, n); comb = lerp(comb, drawn, saturate(all * .85));
            float sway = sin(_Time.y * 1.3 + p.x * 31 + p.y * 23) * .05 + sin(_Time.y * 2.9 + p.y * 47 + p.z * 29) * .03;
            float deep1 = floor(v.texcoord.y); float3 rest = float3(v.texcoord.x, v.texcoord.y - deep1 - .25, deep1 * .00025 - .25); o.root = float4(lerp(p, rest, _Rest), tall); o.face = n;
            float3 hair = n * (shell * (1 - .60 * all) * (.80 - .26 * shell)) + comb * (shell * (.34 + .78 * shell + .30 * all + sway * shell));
            v.vertex.xyz = p + hair * tall - n * (all * .0022);
            o.lies = mul((float3x3)unity_ObjectToWorld, comb + n * .35);
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float shell = UNITY_ACCESS_INSTANCED_PROP(Props, _Color).x; float3 p = IN.root.xyz * _Tiles, dx = ddx(p), dy = ddy(p), side = abs(lerp(IN.face, normalize(cross(dx, dy) + 1e-12), _Rest));
            float2 uv, ux, uy; if (side.x > side.y && side.x > side.z) { uv = p.zy; ux = dx.zy; uy = dy.zy; } else if (side.y > side.z) { uv = p.xz; ux = dx.xz; uy = dy.xz; } else { uv = p.xy; ux = dx.xy; uy = dy.xy; }
            float4 hair = tex2Dgrad(_MainTex, uv, ux, uy); float there = step(.0008, IN.root.w);
            clip(shell < .001 ? 1 : hair.r * there - shell * .93 - .02);
            float deep = lerp(1, lerp(lerp(.46, .78, saturate(dot(IN.tone.rgb, float3(.3, .5, .2)) * 1.15)), 1.12, saturate(shell * 1.05)), there); float3 coat = IN.tone.rgb * deep * (1 + (.30 * hair.g - .15) * there); coat = lerp(coat, coat * 1.12 + .012, shell * shell * there);
            float3 n = normalize(IN.worldNormal), v = normalize(_WorldSpaceCameraPos - IN.worldPos), h = normalize(v + _WorldSpaceLightPos0.xyz), along = normalize(IN.lies + n * .001); float th = dot(along, h), shine = pow(saturate(1 - th * th), 22) * saturate(dot(n, _WorldSpaceLightPos0.xyz) * 1.5 + .2), edge = 1 - saturate(dot(n, v));
            o.Albedo = coat; o.Alpha = 1; o.Gloss = 1;
            o.Emission = _HemiSky * there * (shell * .5 + .5) * _Sheen * (shine * (.045 + .22 * coat) + edge * edge * edge * shell * (.05 + .30 * coat));
        }
        ENDCG
    }
}
