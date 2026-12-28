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
    Properties { _Grow ("Grown", Float) = 1 _Near ("Seen from, to", Vector) = (26, 40, 0, 0) }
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

        float _Breeze, _Grow, _Spreads; float4 _Near, _SpreadAt[12], _SpreadBy[12], _PartAt[12], _PartBy[12], _LeafSight; float _Parts;
        struct Input { float4 color : COLOR; float3 green; float flower; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 root = v.texcoord.xyz; float far = distance(root, _WorldSpaceCameraPos), up = v.color.a, big = step(.1, frac(v.texcoord.w));
            float tall = lerp(1, _Grow, step(1.5, v.texcoord.w)) * (1 - smoothstep(_Near.x, _Near.y, far + 5 * frac(root.x * 7.3 + root.z * 3.1))) * smoothstep(.6 + .7 * big, 1.6 + .8 * big, far);   // nor right before the camera of a walk (step U875)
            for (int k = 0; k < 12; k++)
            {
                if (k >= (int)_Spreads) break;
                float2 way = _SpreadAt[k].zw, from = root.xz - _SpreadAt[k].xy, off = abs(float2(dot(from, way), from.y * way.x - from.x * way.y)) / (_SpreadBy[k].xy + .50 * big);
                tall *= 1 - _SpreadBy[k].w * (1 - smoothstep(.92, 1.12, lerp(max(off.x, off.y), length(off), _SpreadBy[k].z)));
            }
            float2 aside = 0; float low = 0;
            if (big > .5) for (int q = 0; q < 12; q++)
            {
                if (q >= (int)_Parts) break;
                float2 along = _PartAt[q].zw, out2 = root.xz - _PartAt[q].xy; out2 -= along * clamp(dot(out2, along), -_PartBy[q].x, _PartBy[q].x);
                float off2 = length(out2), press = _PartBy[q].w * (1 - smoothstep(_PartBy[q].y, _PartBy[q].y + .36, off2)); aside += press * out2 / max(off2, .001); low = max(low, press);
            }
            tall *= 1 - .80 * low;
            if (big > .5 && _LeafSight.w > 0)
            {
                float3 to = _LeafSight.xyz - _WorldSpaceCameraPos; float way = max(.01, length(to.xz)), at = dot(root.xz - _WorldSpaceCameraPos.xz, to.xz) / way, off3 = abs((root.x - _WorldSpaceCameraPos.x) * to.z - (root.z - _WorldSpaceCameraPos.z) * to.x) / way;
                float under = _WorldSpaceCameraPos.y + to.y * at / way - .16 - root.y; tall *= lerp(clamp(under / .75, .22, 1), 1, max(smoothstep(.60, 1.15, off3 / _LeafSight.w), step(way, at)));
            }
            v.vertex.xyz = lerp(root - float3(0, .02, 0), v.vertex.xyz, tall);
            v.vertex.xz += aside * (.42 * up * up * tall);
            float wave = sin(_Breeze * 1.9 - dot(root.xz, float2(.62, -.41))), gust = .55 + .45 * sin(_Breeze * .37 + dot(root.xz, float2(.09, .13)));
            float bend = (wave * .5 + .5) * gust + .16 * sin(_Breeze * 5.1 + root.x * 5 + root.z * 9);
            v.vertex.xyz += float3(.062, -.012, .034) * bend * up * up * tall;
            o.green = Meadow(root.xz, v.color.r) * float3(.120, .497, .051); o.flower = saturate(v.texcoord.w - 2 * step(1.5, v.texcoord.w));
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float up = IN.color.a;
            float3 grass = IN.green * lerp(float3(.58, .66, .70), float3(2.1, 1.42, 1.7), up) * (.90 + .22 * IN.color.g);
            o.Albedo = lerp(grass, IN.color.rgb, IN.flower); o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
}
