// Step U1102: the water of the warm spring (Core/Hotspring). In the middle one looks down into a deep blue throat; towards the rim the water is shallow, and what lives in it by its warmth colours the bottom in rings:
// turquoise, green, yellow, orange, rust. The bottom lies deeper than the surface, so it moves against the rim when one walks past. Where the water wells up the picture trembles; the sky glints on it.
// uv: x and z over the way to the rim, 1 at the rim.
Shader "TerraMir/Spring"
{
    Properties
    {
        [HideInInspector] _MainTex ("(for its uv)", 2D) = "white" {}
        _Flow ("Seconds", Float) = 0
        _Boil ("How hard it bubbles, 0 to 1", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        Offset -1, -1
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        float _Flow, _Boil;
        float4 _Dome0, _Dome1, _Dome2, _Dome3, _Dome4, _Dome5, _Dome6;      // the bubbles that lie on the water: where, how large (both as uv)
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; float3 eye; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            float3 on = _WorldSpaceCameraPos - mul(unity_ObjectToWorld, v.vertex).xyz; o.eye = mul(on, (float3x3)unity_ObjectToWorld);      // the spring is turned, never made larger
        }

        float2 dice(float2 p) { float3 q = frac(p.xyx * float3(.1031, .1030, .0973)); q += dot(q, q.yzx + 33.33); return frac((q.xx + q.yz) * q.zy); }
        float noise(float2 p)
        {
            float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
            return lerp(lerp(dice(i).x, dice(i + float2(1, 0)).x, f.x), lerp(dice(i + float2(0, 1)).x, dice(i + float2(1, 1)).x, f.x), f.y);
        }

        // a bubble: a thin skin that shines at its edge, a window of sky on it, and round it a ring on the water
        void dome(float4 d, float2 at, float2 light, inout float3 c)
        {
            float2 to = (at - d.xy) / max(.0004, d.z); float q = length(to), in1 = 1 - smoothstep(.90, 1.04, q);
            c = lerp(c, float3(.80, .93, .92), in1 * (.10 + .62 * smoothstep(.55, .98, q)) + .20 * smoothstep(1.15, 1.40, q) * (1 - smoothstep(1.45, 1.80, q)));
            c = lerp(c, float3(1, 1, 1), in1 * (1 - smoothstep(.10, .26, length(to - light * .48))));
        }

        void surf(Input i, inout SurfaceOutput o)
        {
            float2 at = i.uv_MainTex; float far = length(at); float3 eye = normalize(i.eye);
            float slow = noise(at * 5 + float2(_Flow * .35, -_Flow * .21) + 20), quick = noise(at * 13 + float2(-_Flow * .62, _Flow * .47) + 50);
            float2 shake = (float2(slow, quick) - .5) * (.05 + .07 * _Boil) * (1.2 - far);
            // the bottom: .02 deep at the rim, .3 in the throat
            float2 down = eye.xz / max(.35, eye.y), p = at - down * lerp(.30, .03, saturate(far * 1.15)) + shake; float r = length(p); float2 way = p / max(.001, r);
            // the rings: their borders are ragged, with threads that point at the rim
            float rag = (noise(way * 3 + 7) - .5) * .16 + (noise(way * 9 + r * 1.5 + 31) - .5) * .09 + (noise(way * 26 + r * 2 + 3) - .5) * .05; float ring = r + rag * smoothstep(.2, .8, r);
            float3 c = float3(.008, .085, .23);
            c = lerp(c, float3(.012, .26, .42), smoothstep(.10, .30, ring));
            c = lerp(c, float3(.045, .52, .55), smoothstep(.28, .50, ring));
            c = lerp(c, float3(.24, .66, .40), smoothstep(.52, .68, ring));
            c = lerp(c, float3(.78, .66, .13), smoothstep(.66, .77, ring));
            c = lerp(c, float3(.80, .32, .040), smoothstep(.77, .87, ring));
            c = lerp(c, float3(.40, .115, .025), smoothstep(.88, .99, ring));
            c *= .88 + .24 * noise(way * 34 + r * 6) * smoothstep(.55, .8, r) + .12 * (1 - smoothstep(.55, .8, r));
            // light that the ripples gather on the bottom
            float net = 1 - abs(noise(p * 8 + shake * 6 + float2(_Flow * .23, 9)) - noise(p * 8.7 - shake * 6 + float2(40, _Flow * .19))) * 3.2; c += float3(.07, .14, .13) * smoothstep(.62, 1.0, net) * smoothstep(.18, .5, r);
            // the sky on it: more the flatter one looks
            float glint = smoothstep(.56, .84, slow * .42 + quick * .28 + noise(float2(at.x * .8 - at.y * .6, at.x * .6 + at.y * .8) * 19 + float2(_Flow * .5, 71)) * .30), slant = pow(1 - saturate(eye.y), 3); c = lerp(c, float3(.55, .78, .86), saturate(glint * (.16 + .16 * _Boil) + slant * .42));
            float2 light = -normalize(eye.xz + float2(.001, 0)); light = float2(light.x * .8 - light.y * .6, light.x * .6 + light.y * .8);
            dome(_Dome0, at, light, c); dome(_Dome1, at, light, c); dome(_Dome2, at, light, c); dome(_Dome3, at, light, c); dome(_Dome4, at, light, c); dome(_Dome5, at, light, c); dome(_Dome6, at, light, c);
            // a thin light line where it touches the sinter
            c = lerp(c, float3(.86, .84, .72), smoothstep(.945, .985, far + (quick - .5) * .03) * .55);
            o.Albedo = c; o.Alpha = .97 * (1 - smoothstep(.985, 1.0, far)); o.Gloss = 1;
        }
        ENDCG
    }
}
