// Step U900: the rye on the ploughed field (Core/Tilth, Runtime/FieldView). Each place of a row was sown at its own moment: from how long ago that was follows how high the plant is, whether it has ears yet and how yellow it is.
// uv: where the plant stands, w: how far from the end where the sower began; uv2: the plant's own chance, 1 on an ear, how high on the plant the corner is, 1 on a leaf. The vertex colour is that of ripe rye.
// _Sown: seconds since the sower began the row, seconds to a cell, how far was sown, how far it is reaped (stubble there, _Stub high)
// _Grows: seconds after which the shoots come out, are whole, the stalks go up, are whole; _Turns: begin to turn yellow, are ripe; so much earlier or later each; how high the shoots are
Shader "TerraMir/Rye"
{
    Properties { _Sown ("Sown", Vector) = (0, 3.3, 0, 0) _Grows ("Grows", Vector) = (6, 44, 60, 130) _Turns ("Turns yellow", Vector) = (120, 168, 7, .3) _Stub ("Stubble", Float) = .03 }
    SubShader
    {
        Tags { "RenderType" = "Opaque" }
        LOD 200
        Cull Off
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert addshadow nolightmap nodynlightmap nodirlightmap nometa noforwardadd
        #pragma target 3.0
        #include "ThreeLambert.cginc"

        float _Breeze, _Stub; float4 _Sown, _Grows, _Turns;
        struct Input { float4 color : COLOR; float gold; float up; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 root = v.texcoord.xyz; float along = v.texcoord.w, age = _Sown.x - along * _Sown.y - v.texcoord1.x * _Turns.z, ear = v.texcoord1.y, up = v.texcoord1.z;
            float tall = _Turns.w * smoothstep(_Grows.x, _Grows.y, age) + (1 - _Turns.w) * smoothstep(_Grows.z, _Grows.w, age); tall *= step(along, _Sown.z) * smoothstep(.5, 1.3, distance(root, _WorldSpaceCameraPos));   // nor right before the camera of a walk
            float3 off = v.vertex.xyz - root; float2 stem = off.xz * saturate(tall * 2.4);
            off = float3(stem.x, off.y * tall, stem.y); off *= lerp(1, smoothstep(_Turns.x - 55, _Turns.x - 15, age), ear * step(age, _Turns.x)) * lerp(1, .8 + .2 * tall, ear);
            float cut = step(along, _Sown.w); off = lerp(off, float3(off.x * .5, min(off.y, _Stub * (.7 + .6 * v.texcoord1.x)), off.z * .5) * (1 - ear) * (1 - v.texcoord1.w) * step(.001, tall), cut);
            float wave = sin(_Breeze * 1.7 - dot(root.xz, float2(1.5, -1.0))), gust = .55 + .45 * sin(_Breeze * .37 + dot(root.xz, float2(.09, .13)));
            float bend = ((wave * .5 + .5) * gust + .14 * sin(_Breeze * 4.7 + root.x * 7 + root.z * 9)) * up * up * tall * tall * (1 - cut);
            v.vertex.xyz = root + off + float3(.060, -.010, .034) * bend;
            o.gold = smoothstep(_Turns.x, _Turns.y, age); o.up = up;
        }

        void surf(Input IN, inout SurfaceOutput o)
        {
            float light = dot(IN.color.rgb, float3(.5, .5, .2));
            float3 green = lerp(float3(.13, .37, .035), float3(.34, .60, .10), IN.up) * (.55 + .95 * light);
            o.Albedo = lerp(green, IN.color.rgb, IN.gold); o.Alpha = 1; o.Gloss = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
