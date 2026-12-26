// Trees, like the prototype's forestMat118: Lambert with vertex colours, both sides, the leafy sprig cards cut
// out of the twig picture (twig118.z > .5, alpha below .38 is dropped), the leaf surface texture mapped from
// three sides on leaf-coloured parts, and a light breeze that moves the upper part of each tree.
// Mesh z is mirrored against the prototype (see LandView.ToWorld), so z is turned back where the prototype's
// object coordinates matter.
Shader "TerraMir/Foliage"
{
    Properties
    {
        _Canopy ("Painted canopy", 2D) = "white" {}
        _Bough ("Oak leaves", 2D) = "white" {}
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
        float _LeafLens; // step U894, CameraRig: on a walk no leaf is nearer to the camera than this; else 0
        float4 _LeafSight; // step U909, CameraRig: whom a walk goes with (world) and how far round them no leaf hides them; w 0: no walk

        sampler2D _Bough, _Canopy;
        struct Input
        {
            float4 color : COLOR;
            float4 sprig;      // twig118 uv and card flag, w: leafMask118
            float3 leafPos;
            float3 leafNorm;
            float canopyTone;
            float deep;        // how far from the camera, along its view
            float3 worldPos;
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
            o.canopyTone = .5 + .5 * sin(at.x * 1.71 + at.z * 2.37);
            float phaseWind = dot(float2(at.x, -at.z), float2(.34, .22));
            float branchPhase = phaseWind + v.vertex.x * 2.4 + v.vertex.z * 1.6;
            float flutter = sin(_Breeze * 2.15 + branchPhase) * .008 * tipWind;
            v.vertex.x += sin(_Breeze + phaseWind) * .028 * tipWind + flutter;
            v.vertex.z -= sin(_Breeze * .73 + phaseWind * .8) * .014 * tipWind;
            #ifdef UNITY_PASS_SHADOWCASTER
            o.deep = 9;
            #else
            o.deep = -UnityObjectToViewPos(v.vertex).z;
            #endif
        }

        // step U909: 0 on the way from the camera to whoever a walk goes with, 1 beside it, by dots between (their order as in PersonPassing)
        float Beside(float3 at)
        {
            float3 way = _LeafSight.xyz - _WorldSpaceCameraPos, to = at - _WorldSpaceCameraPos; float part = dot(to, way) / max(.01, dot(way, way)), off = length(to - way * part) / _LeafSight.w;
            float kept = max(smoothstep(.75, 1.25, off / max(.3, min(1, part))), smoothstep(.86, 1, part));
            float4 c = UnityWorldToClipPos(at); float2 dot4 = fmod(floor((c.xy / c.w * .5 + .5) * _ScreenParams.xy), 4.), two = fmod(dot4, 2.), one = floor(dot4 * .5);
            return kept - (4. * (two.x * 2. + two.y * 3. - 4. * two.x * two.y) + (one.x * 2. + one.y * 3. - 4. * one.x * one.y) + 1.) / 17.;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            clip(IN.deep - _LeafLens);
            #ifndef UNITY_PASS_SHADOWCASTER
            if (_LeafSight.w > 0 && IN.sprig.z + IN.sprig.w > .45) clip(Beside(IN.worldPos));
            #endif
            float3 c = IN.color.rgb;
            if (IN.sprig.z > 2.5)
            {
                // An opaque canopy keeps its outline as the camera moves between near and distant meshes.
                float painted = tex2D(_Canopy, IN.sprig.xy).g;
                c *= (.64 + .71 * painted) * lerp(.965, 1.035, IN.canopyTone);
            }
            else if (IN.sprig.z > 1.5)
            {
                float4 leaves = tex2D(_Bough,IN.sprig.xy);
                clip(leaves.a - .40);
                c = leaves.rgb * c * lerp(.93,1.07,IN.canopyTone);
                o.Emission = c * .09;
            }
            else if (IN.sprig.z > .5)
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
                // Readable leaf masses, without dirty high-contrast speckling.
                c *= .86 + .27 * l.r + .10 * (l.g - l.b);
                c *= lerp(float3(.94,1.00,1.02),float3(1.07,1.025,.94),IN.canopyTone);
            }
            o.Albedo = c;
            o.Alpha = 1;
            o.Gloss = IN.face < 0 ? -1 : 1;   // back side of a leaf card: light it from its own side
        }
        ENDCG
    }
    FallBack "Diffuse"
}
