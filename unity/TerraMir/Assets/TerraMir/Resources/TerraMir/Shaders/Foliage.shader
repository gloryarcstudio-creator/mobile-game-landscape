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
        _Needles ("Bough of a conifer", 2D) = "white" {}
        _Bark ("Bark", 2D) = "gray" {}
        _Moss ("Hanging moss", 2D) = "white" {}
        _Corolla ("Blossom and leaf", 2D) = "white" {}
        _Whole ("Reach of a bush that goes as a whole, 0 for a tree", Float) = 0
        _Frond ("Its boughs are the fronds of a palm", Float) = 0
        _Leafy ("How often the painted leaves come again on a crown, a metre", Float) = 1
        _Shades ("How far each tree has a shade of its own", Float) = 0
        _Crown ("A tree that goes as a whole: its leaves from (x) up to (y), how wide (z), 0: it is cut", Vector) = (0, 0, 0, 0)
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
        #include "Beside.cginc"

        sampler2D _TwigTex, _LeafTex, _Needles, _Bark, _Moss, _Corolla;
        float _Breeze;   // set every frame by FloraView: breeze118 = time * .9
        float _Whole;    // step U957: on a walk a bush so wide right before the lens is not cut but fades by dots, all of it
        float4 _Crown;   // step U969: the same for a tree when the camera is in its crown or right before it: from inside, what the lens had not cut away hung there like a green sack
        float _Frond;    // step U1090: 1: the boughs are a palm's fronds (Core/Pinnate)
        float _Leafy;
        float _Shades;   // step U1002: from blue-green to golden green, by the place where the tree stands
        float _LeafLens; // step U894, CameraRig: on a walk no leaf is nearer to the camera than this; else 0

        sampler2D _Bough, _Canopy;
        struct Input
        {
            float4 color : COLOR;
            float4 sprig;      // twig118 uv and card flag, w: leafMask118
            float3 leafPos;
            float3 leafNorm;
            float canopyTone;
            float deep;        // how far from the camera, along its view
            float apart;        // how far the camera is out of the crown, 1: at its edge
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
            o.canopyTone = _Shades > 0 ? frac(at.x * .7548777 + at.z * .5698403) : .5 + .5 * sin(at.x * 1.71 + at.z * 2.37);
            float phaseWind = dot(float2(at.x, -at.z), float2(.34, .22));
            float branchPhase = phaseWind + v.vertex.x * 2.4 + v.vertex.z * 1.6;
            float flutter = sin(_Breeze * 2.15 + branchPhase) * .008 * tipWind;
            v.vertex.x += sin(_Breeze + phaseWind) * .028 * tipWind + flutter;
            v.vertex.z -= sin(_Breeze * .73 + phaseWind * .8) * .014 * tipWind;
            // step U1018: a berry (Core/Sprigs): its card is drawn apart from its middle, always towards the camera; leafPos, which only leaves need, tells from where the sun shines on it
            if (v.texcoord1.z > 8.5)
            {
                float3 across = normalize(mul(UNITY_MATRIX_V[0].xyz, (float3x3)unity_ObjectToWorld)), upright = normalize(mul(UNITY_MATRIX_V[1].xyz, (float3x3)unity_ObjectToWorld));
                v.vertex.xyz += (across * v.texcoord1.x + upright * (v.texcoord1.y * (v.texcoord1.z > 9.5 ? 1.6 : 1))) * frac(v.texcoord1.z);
                o.leafPos = float3(dot(UNITY_MATRIX_V[0].xyz, _WorldSpaceLightPos0.xyz), dot(UNITY_MATRIX_V[1].xyz, _WorldSpaceLightPos0.xyz), dot(UNITY_MATRIX_V[2].xyz, _WorldSpaceLightPos0.xyz));
            }
            #ifdef UNITY_PASS_SHADOWCASTER
            o.deep = 9; o.apart = 9;
            #else
            o.deep = _Whole > 0 ? distance(_WorldSpaceCameraPos, at + float3(0, .4, 0)) - _LeafLens - _Whole : -UnityObjectToViewPos(v.vertex).z; o.apart = 9;
            if (_Crown.z > 0 && _LeafLens > 0)
            {
                float size = length(float3(unity_ObjectToWorld._m01, unity_ObjectToWorld._m11, unity_ObjectToWorld._m21)), more = .6 * _LeafLens;
                o.apart = max(distance(_WorldSpaceCameraPos.xz, at.xz) / (_Crown.z * size + more), abs(_WorldSpaceCameraPos.y - at.y - .5 * (_Crown.x + _Crown.y) * size) / (.5 * (_Crown.y - _Crown.x) * size + more));
                // step U1014: the wood stays, dissolving upwards, or whoever sits on its bark hangs in the air; not right before the lens
                if (v.texcoord1.z > 5.5 && v.texcoord1.z < 6.5) o.apart = max(o.apart, 1.3 * (1 - .24 * smoothstep(lerp(_Crown.x, _Crown.y, .06), lerp(_Crown.x, _Crown.y, .42), v.vertex.y)) * smoothstep(.75, 1.05, -UnityObjectToViewPos(v.vertex).z / _LeafLens));
            }
            #endif
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            if (_Whole <= 0 && _Crown.z <= 0) clip(IN.deep - _LeafLens);
            #ifndef UNITY_PASS_SHADOWCASTER
            if (_LeafSight.w > 0) clip(min(Aside(IN.worldPos), Roomy(IN.worldPos)) - Dots(IN.worldPos));      // step U941: the trunk too: one close before the lens hid the whole companion
            if (_Crown.z > 0 && IN.apart < 1.2) clip(smoothstep(1., 1.2, IN.apart) - Dots(IN.worldPos));
            if (_Whole > 0) { if (_LeafLens > 0) clip(smoothstep(-.25, .15, IN.deep) - Dots(IN.worldPos)); }
            // step U957: a crown whose near side is cut away there was a hollow shell with sticks in it: its far side goes as well, and one looks through
            else if (_LeafLens > 0 && IN.face < 0 && IN.deep < _LeafLens + 2.6 && (IN.sprig.z > 2.5 && IN.sprig.z < 5.5 || IN.sprig.z < .5 && IN.sprig.w > .45)) clip(-1);
            #endif
            float3 c = IN.color.rgb;
            float small = length(fwidth(IN.sprig.xy * float2(256, 512)));
            // step U1018: a berry: a round ball on a flat card, light towards the sun, dark at its rim, with a glint and the dry end of its blossom below
            if (IN.sprig.z > 8.5)
            {
                float2 at = IN.sprig.xy; float off = dot(at, at); clip(1 - off);
                float3 n = float3(at, sqrt(1 - off)), sun = normalize(IN.leafPos + float3(0, 0, .001));
                c *= lerp(.42, 1.12, smoothstep(-.7, .9, dot(n, sun))) * (1 - .30 * off * off);
                c *= lerp(.38, 1, smoothstep(.10, .24, length((at - float2(.10, -.66)) * float2(1, 1.7))));
                c += (float3(.85, .85, .85) - c) * (IN.sprig.z > 9.5 ? .34 : .62) * smoothstep(.90, .975, dot(n, normalize(sun + float3(0, .1, 1))));
                o.Albedo = c; o.Alpha = 1; o.Gloss = 1; return;
            }
            // step U1015: a blossom or a leaf (Core/Corollas) or a sprig of leaves (Core/Sprigs): red its light, green the yellow throat
            if (IN.sprig.z > 7.5)
            {
                float4 petal = tex2D(_Corolla, IN.sprig.xy);
                clip(petal.a - .42);
                c = lerp(c, float3(.92, .56, .05), petal.g) * (.22 + 1.34 * petal.r);
                if (IN.sprig.y > .5) c *= lerp(float3(1, 1, 1), lerp(float3(.74, .90, 1.16), float3(1.26, 1.04, .72), IN.canopyTone), _Shades);      // step U1019: sprigs have the shade of their tree
                o.Emission = c * .05;
            }
            // step U1008: a beard of moss (Core/Mosses)
            else if (IN.sprig.z > 6.5)
            {
                float4 moss = tex2D(_Moss, IN.sprig.xy);
                clip(moss.a - .33);
                c *= .30 + 1.25 * moss.r;
            }
            // step U1006: wood (Core/Barks): plates with furrows between them, half as light as white on the whole
            else if (IN.sprig.z > 5.5) c *= .34 + 1.32 * tex2D(_Bark, IN.sprig.xy).r;
            else if (IN.sprig.z > 3.5)
            {
                // step U1000: a bough of needles (Core/Needles); its edge is cut out of the picture
                float4 needles = tex2D(_Needles, IN.sprig.xy);
                // step U1110: snow lies over the gaps between the needles as well
                float lies = IN.sprig.z > 4.5 ? smoothstep(.42, .58, needles.g) : 0;
                clip(max(needles.a, lies) - .42);
                c *= (.34 + 1.22 * needles.r) * lerp(.95, 1.05, IN.canopyTone);
                // step U1090: from the map the picture of a frond is so small that its leaflets run together to one pale sheet; the dark between them stays there, and one half of the frond lies in the light
                if (_Frond > 0) c *= lerp(float3(1, 1, 1), lerp(float3(.46, .68, .34), float3(.86, .98, .66), smoothstep(.44, .56, IN.sprig.x)) * (.74 + .62 * abs(IN.sprig.x - .5)) * (.86 + .30 * IN.sprig.y), smoothstep(1.8, 5, small));
                // and the needles that stand out of it are white with rime at their tips; the snow is blue where it goes round downwards
                if (IN.sprig.z > 4.5) { float thick = saturate(needles.b * 5 - 4); c = lerp(lerp(c, float3(.66, .78, .84), .06 + .28 * needles.r * needles.r), lerp(float3(.52, .67, .87), float3(.92, .95, .98), smoothstep(0, .62, thick * thick)), lies); }
            }
            else if (IN.sprig.z > 2.5)
            {
                // An opaque canopy keeps its outline as the camera moves between near and distant meshes.
                // step U1109: the leaves were drawn by the mesh's own places in the picture, which on most of the crown are pulled out into streaks. Now the picture lies on it from three sides, twice: leaves above leaves and the dark between them
                float3 w = pow(abs(normalize(IN.leafNorm)), 6); w /= max(.001, w.x + w.y + w.z);
                float3 at = IN.leafPos * _Leafy, more = at * 1.63 + float3(.37, .61, .19);
                float3 over = tex2D(_Canopy, at.zy).rgb * w.x + tex2D(_Canopy, at.xz).rgb * w.y + tex2D(_Canopy, at.xy).rgb * w.z;
                float3 under = tex2D(_Canopy, more.zy).rgb * w.x + tex2D(_Canopy, more.xz).rgb * w.y + tex2D(_Canopy, more.xy).rgb * w.z;
                float high = saturate((over.r - over.g) * 12 + 1), low = saturate((under.r - under.g) * 12 + 1);
                float painted = lerp(lerp(.70, .52 + .50 * under.g, low), .26 + 1.02 * over.g, high);
                c *= painted * lerp(.965, 1.035, IN.canopyTone);
                c *= lerp(float3(1, 1, 1), lerp(float3(.74, .90, 1.16), float3(1.26, 1.04, .72), IN.canopyTone), _Shades);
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
