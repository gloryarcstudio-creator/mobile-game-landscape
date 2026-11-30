// Trees, like the prototype's forestMat118: Lambert with vertex colours, both sides, the leafy sprig cards cut
// out of the twig picture (twig118.z > .5, alpha below .38 is dropped), the leaf surface texture mapped from
// three sides on leaf-coloured parts, and a light breeze that moves the upper part of each tree.
// Mesh z is mirrored against the prototype (see LandView.ToWorld), so z is turned back where the prototype's
// object coordinates matter.
Shader "TerraMir/Foliage"
{
    Properties
    {
        _TwigTex ("Twig cards", 2D) = "white" {}
        _LeafTex ("Leaf surface", 2D) = "gray" {}
    }
    SubShader
    {
        Tags { "RenderType" = "TransparentCutout" "Queue" = "AlphaTest" }
        LOD 200
        Cull Off
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert addshadow fullforwardshadows nolightmap nodynlightmap nodirlightmap nometa
        #pragma multi_compile_instancing
        #pragma target 3.5
        #include "ThreeLambert.cginc"

        sampler2D _TwigTex, _LeafTex;
        float _Breeze;   // set every frame by FloraView: breeze118 = time * .9

        struct Input
        {
            float4 color : COLOR;
            float4 sprig;      // twig118 uv and card flag, w: leafMask118
            float3 leafPos;
            float3 leafNorm;
            float face : VFACE;
        };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.sprig = float4(v.texcoord1.xyz, step(v.color.r * 1.16, v.color.g) + step(v.color.g * 1.26, v.color.b));
            o.leafPos = float3(v.vertex.x, v.vertex.y, -v.vertex.z);
            o.leafNorm = float3(v.normal.x, v.normal.y, -v.normal.z);
            float tipWind = smoothstep(.32, 1.62, v.vertex.y);
            float3 at = float3(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, unity_ObjectToWorld._m23);
            float phaseWind = dot(float2(at.x, -at.z), float2(.34, .22));
            v.vertex.x += sin(_Breeze + phaseWind) * .022 * tipWind;
            v.vertex.z -= sin(_Breeze * .73 + phaseWind * .8) * .014 * tipWind;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 c = IN.color.rgb;
            if (IN.sprig.z > .5)
            {
                float4 twig = tex2D(_TwigTex, IN.sprig.xy);
                clip(twig.a - .38);
                c *= .60 + .64 * twig.r;
            }
            else if (IN.sprig.w > .45)
            {
                float3 w = pow(abs(normalize(IN.leafNorm)), 3);
                w /= max(.001, w.x + w.y + w.z);
                float3 l = tex2D(_LeafTex, IN.leafPos.yz * .83).rgb * w.x + tex2D(_LeafTex, IN.leafPos.xz * .83).rgb * w.y + tex2D(_LeafTex, IN.leafPos.xy * .83).rgb * w.z;
                c *= .64 + .61 * l.r + .23 * (l.g - l.b);
            }
            o.Albedo = c;
            o.Alpha = 1;
            o.Gloss = IN.face < 0 ? -1 : 1;   // back side of a leaf card: light it from its own side
        }
        ENDCG
    }
    FallBack "Diffuse"
}
