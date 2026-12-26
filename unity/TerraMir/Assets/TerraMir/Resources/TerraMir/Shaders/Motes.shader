// Step U940 (Core/Motes, Runtime/MotesView): what drifts in the air. Every mote is a small square whose vertex is only a throw of the dice; here it gets its place in a box round the point one looks at.
// The box goes with the camera but the motes do not: one that leaves it on one side comes in at the other, and they are faint at its sides. The colour's four parts say of which kind it is
// (sand, jungle, snow, meadow), and the picture of the map how much of that kind there is where it is.
Shader "TerraMir/Motes"
{
    Properties
    {
        [NoScaleOffset] _Places ("How much of each kind a place has", 2D) = "black" {}
        [NoScaleOffset] _Ground ("How high the ground is", 2D) = "black" {}
        _Middle ("The box's middle, how high a white ground is", Vector) = (0, 0, 0, 0)
        _Box ("Its side and height, one by the map's width and length", Vector) = (36, 7, .0143, .0059)
        _Drift ("How far the wind has carried them, the clock, the least size at a distance of one", Vector) = (0, 0, 0, .001)
        _Toward ("The way to the sun, and how strongly they glint before it", Vector) = (0, 1, 0, 0)
        _Sand ("Sand", Vector) = (1, 1, 1, .3)
        _Jungle ("Jungle", Vector) = (1, 1, 1, .3)
        _Snow ("Snow", Vector) = (1, 1, 1, .3)
        _Meadow ("Meadow", Vector) = (1, 1, 1, .3)
    }
    SubShader
    {
        Tags { "Queue" = "Transparent+5" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_fog
            #include "UnityCG.cginc"

            sampler2D _Places, _Ground;
            float4 _Middle, _Box, _Drift, _Toward, _Sand, _Jungle, _Snow, _Meadow;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
                float4 uv : TEXCOORD0;                                                     // z: a dandelion's, w: a snowflake
                UNITY_FOG_COORDS(1)
            };

            v2f vert(appdata v)
            {
                v2f o;
                float4 kind = v.color;
                float3 seed = v.vertex.xyz;
                float3 dice = frac(seed * float3(71.3, 113.9, 47.7) + seed.yzx * 13.1);
                float3 turn = dice.yzx * 6.2832;
                float clock = _Drift.z;
                float3 box = float3(_Box.x, _Box.y, _Box.x);
                float3 p = seed * box;
                p.xz += _Drift.xy * dot(kind, float4(3.2, .7, 1.4, 1));
                p.x += sin(clock * (.40 + .30 * dice.x) + turn.x) * lerp(.26, .16, kind.b);
                p.z += cos(clock * (.33 + .30 * dice.y) + turn.y) * lerp(.26, .16, kind.b);
                p.y += lerp(sin(clock * (.40 + .25 * dice.z) + turn.z) * .34, -clock * (.32 + .28 * dice.x), kind.b);
                float2 at = frac((p.xz - _Middle.xz) / box.xz) - .5;
                float up = frac(p.y / box.y);
                float3 world = float3(_Middle.x + at.x * box.x, 0, _Middle.z + at.y * box.z);
                float4 here = tex2Dlod(_Places, float4(world.x * _Box.z, -world.z * _Box.w, 0, 0));
                world.y = tex2Dlod(_Ground, float4(world.x * _Box.z, -world.z * _Box.w, 0, 0)).r * _Middle.w + .08 + up * box.y;
                float2 side = saturate((.5 - abs(at)) * 7);
                float4 paint = _Sand * kind.r + _Jungle * kind.g + _Snow * kind.b + _Meadow * kind.a;
                float glint = .5 + .5 * sin(clock * (.9 + 1.6 * dice.y) + turn.z);
                float a = paint.a * dot(here, kind) * side.x * side.y * saturate(up * 12) * saturate((1 - up) * 3) * lerp(.30 + .85 * glint * glint, .92, kind.b);
                float3 look = world - _WorldSpaceCameraPos;
                float sun = pow(saturate(dot(normalize(look), _Toward.xyz)), 6) * _Toward.w;
                float3 right = UNITY_MATRIX_V[0].xyz, top = UNITY_MATRIX_V[1].xyz;
                float deep = -dot(look, UNITY_MATRIX_V[2].xyz);
                float fluff = step(.90, dice.z) * kind.a;                                   // one in ten over a meadow is a dandelion's
                float size = dot(kind, float4(.028, .034, .046, .036)) * (.7 + .7 * dice.x) * lerp(1, 1.7, fluff);
                float seen = max(size, deep * _Drift.w);                                 // never less than a dot of the picture, but then fainter
                a = saturate(a * (1 + 1.5 * sun)) * (size / seen) * smoothstep(.6, lerp(1.6, 3.2, fluff), deep);
                float w = turn.x + sin(clock * .6 + turn.y) * .5, s = sin(w) * lerp(1, .35, fluff), c = sqrt(1 - s * s);
                world += (right * (v.uv.x * c - v.uv.y * s) + top * (v.uv.x * s + v.uv.y * c)) * seen * step(.006, a);
                o.pos = UnityWorldToClipPos(world);
                o.color = float4(paint.rgb * (1 + 1.2 * sun), a);
                o.uv = float4(v.uv, fluff, kind.b);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float r = length(i.uv.xy);
                float dot1 = smoothstep(1, lerp(.15, .55, i.uv.w), r);
                // the parachute: hairs from one point, a stalk with its seed below
                float2 q = i.uv.xy - float2(0, -.05);
                float hair = abs(frac(atan2(q.x, q.y) * 1.7507) - .5) * 2, far = length(q);
                float top = smoothstep(.62, 1., hair + (1 - far) * .30) * step(-.12, q.y) * smoothstep(.95, .75, far);
                float stalk = smoothstep(.09, .03, abs(i.uv.x)) * step(-.85, i.uv.y) * step(i.uv.y, 0) + smoothstep(.16, .08, length((i.uv.xy - float2(0, -.85)) * float2(1, .55)));
                float a = i.color.a * lerp(dot1, saturate(top * .8 + stalk), i.uv.z);
                clip(a - .004);
                fixed4 c = fixed4(i.color.rgb * lerp(float3(1, 1, 1), lerp(float3(1, 1, 1), float3(.60, .72, .86), smoothstep(.25, .8, r)), i.uv.w), a);      // over snow a flake is seen by its rim
                UNITY_APPLY_FOG(i.fogCoord, c);
                return c;
            }
            ENDCG
        }
    }
}
