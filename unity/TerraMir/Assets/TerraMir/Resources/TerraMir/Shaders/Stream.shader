// Step U891: the water of the mountain brook (Core/BrookBed). Through it one sees the pebbles of its bed, deeper and bluer towards the middle; ripples run down it, faster and white where it falls, and froth gathers below a
// fall and along the edge, which is ragged and runs out into wet earth. uv: across (-1..1), along in cells. Colour of the corners: how steep it is, how much froth, half the width in cells, how much is left at the mouth.
Shader "TerraMir/Stream"
{
    Properties
    {
        [HideInInspector] _MainTex ("(for its uv)", 2D) = "white" {}
        _Flow ("Seconds it has flowed", Float) = 0
        _Fall ("Where water falls into the pool: x, z, 1", Vector) = (0, 0, 0, 0)
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        Offset -2, -2
        CGPROGRAM
        #pragma surface surf ThreeLambert vertex:vert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        float _Flow;
        float4 _Fall;
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; float4 more; float2 fall; };

        void vert(inout appdata_full v, out Input o)
        {
            UNITY_INITIALIZE_OUTPUT(Input, o);
            o.more = v.color;
            o.fall = v.vertex.xz - _Fall.xy;
        }

        float2 dice(float2 p) { float3 q = frac(p.xyx * float3(.1031, .1030, .0973)); q += dot(q, q.yzx + 33.33); return frac((q.xx + q.yz) * q.zy); }
        float noise(float2 p)
        {
            float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
            return lerp(lerp(dice(i).x, dice(i + float2(1, 0)).x, f.x), lerp(dice(i + float2(0, 1)).x, dice(i + float2(1, 1)).x, f.x), f.y);
        }
        // how far it is to the nearest seam between two pebbles, and which pebble this is
        float2 pebbles(float2 p)
        {
            float2 cell = floor(p), at = p - cell; float a = 9, b = 9, own = 0;
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float2 g = float2(x, y), d = dice(cell + g + 17); float2 r = g + .15 + .7 * d - at; float l = dot(r, r);
                    if (l < a) { b = a; a = l; own = d.x; } else if (l < b) b = l;
                }
            return float2(sqrt(b) - sqrt(a), own);
        }

        void surf(Input i, inout SurfaceOutput o)
        {
            float u = i.uv_MainTex.x, s = i.uv_MainTex.y, far = abs(u), steep = i.more.x, froth = i.more.y;
            float2 m = float2(u * i.more.z, s);                                         // in cells
            float slow = noise(float2(m.x * 9 + 3, s * 5 - _Flow * .9)), quick = noise(float2(m.x * 26 + 40, s * 7 - _Flow * 1.9)), fine = noise(float2(m.x * 60, s * 17 - _Flow * 3.1));
            float deep = 1 - far * far;
            float2 stone = pebbles(m * 19 + (float2(slow, quick) - .5) * .5);
            float3 bed = lerp(float3(.30, .20, .11), float3(.42, .38, .30), stone.y) * (.55 + .55 * smoothstep(0, .35, stone.x));
            float3 water = lerp(float3(.26, .56, .54), float3(.035, .30, .40), saturate(deep * .9 + (slow - .5) * .5));
            float3 c = lerp(bed, water, .30 + .52 * deep);
            float light = smoothstep(.58, .82, slow * .45 + quick * .55);               // the sky on the ripples
            c = lerp(c, float3(.62, .86, .90), light * (.30 + .25 * steep));
            float rag = far + (noise(float2(s * 9, u * 1.5 + 5)) - .5) * .26 + (noise(float2(s * 31, u * 4 + 9)) - .5) * .10;
            float torn = quick * .55 + fine * .45, white = smoothstep(.82 - .44 * froth, 1.0 - .34 * froth, torn) * saturate(froth * 1.6) * (.75 + .25 * steep);
            float lip = smoothstep(.70, .80, rag) * (1 - smoothstep(.84, .92, rag)) * (.30 + .5 * smoothstep(.35, .7, torn));      // a thin white line along the edge
            white = saturate(white + lip * (.55 + .45 * froth));
            c = lerp(c, float3(.90, .96, .97), white);
            // step U1104: rings run out from the place where the trough's water falls, a light crest and a dark hollow behind it; not on that water itself, which is steep
            float reach = length(i.fall) + (slow - .5) * .018, crest = 0;
            for (int k = 0; k < 3; k++) { float age = frac(_Flow * .42 + k / 3.0), off = reach - .03 - .23 * age, broad = .007 + .010 * age; crest += (exp(-off * off / (broad * broad)) - .55 * exp(-(off + broad * 1.7) * (off + broad * 1.7) / (broad * broad))) * smoothstep(0, .12, age) * (1 - age); }
            crest *= _Fall.z * saturate(1 - steep * 10); c = lerp(c, crest > 0 ? float3(.86, .96, .98) : float3(.02, .20, .28), saturate(abs(crest) * .75));
            float wet = smoothstep(.86, .94, rag); c = lerp(c, float3(.13, .085, .045), wet);      // wet earth outside of it
            o.Albedo = c;
            o.Alpha = lerp(.94, .55, wet) * (1 - smoothstep(.93, 1.0, rag)) * i.more.w * saturate((1 - far) * 14);
            o.Gloss = 1;
        }
        ENDCG
    }
}
