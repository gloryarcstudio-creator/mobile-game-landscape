// Step U752: the fiery brook (Core/LavaBed): a dark crust in plates that drifts down the slope, the glow between them, brightest along the middle, in waves that run down as on the page. By day the
// crust is what one sees, at dusk the glow. Its edge is ragged and runs out into the ground. uv: across (-1..1), along in metres.
Shader "TerraMir/Lava"
{
    Properties
    {
        [HideInInspector] _MainTex ("(for its uv)", 2D) = "white" {}
        _Flow ("Seconds it has flowed", Float) = 0
        _Glow ("Glow, 0..1", Float) = .3
        _Dusk ("Dusk, 0..1", Float) = 0
        _Whole ("Opacity", Float) = 1
        _Pool ("How wide the lake is, 0: a brook", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent" "IgnoreProjector" = "True" }
        LOD 200
        ZWrite Off
        Offset -2, -2
        CGPROGRAM
        #pragma surface surf ThreeLambert alpha:fade noshadow nolightmap nodynlightmap nodirlightmap nometa
        #pragma target 3.0
        #include "ThreeLambert.cginc"
        float _Flow, _Glow, _Dusk, _Whole, _Pool;
        struct Input { float2 uv_MainTex; };
        sampler2D _MainTex;

        float2 dice(float2 p) { float3 q = frac(p.xyx * float3(.1031, .1030, .0973)); q += dot(q, q.yzx + 33.33); return frac((q.xx + q.yz) * q.zy); }
        float noise(float2 p)
        {
            float2 i = floor(p), f = p - i; f = f * f * (3 - 2 * f);
            return lerp(lerp(dice(i).x, dice(i + float2(1, 0)).x, f.x), lerp(dice(i + float2(0, 1)).x, dice(i + float2(1, 1)).x, f.x), f.y);
        }
        // how far it is to the nearest seam between two plates, and which plate this is
        float2 plates(float2 p)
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
            float u = i.uv_MainTex.x, s = i.uv_MainTex.y, far = abs(u);
            float2 p = float2(u * 1.5 + .35 * noise(float2(s * 3, 7)), s * 7 - _Flow * .3);
            // step U972: the lake in the crater, uv: metres from its middle. It turns slowly, and its plates come apart in the middle and pile up at the shore
            if (_Pool > .01) { far = length(i.uv_MainTex) / _Pool; float turn = _Flow * .03; float2 at = float2(u * cos(turn) - s * sin(turn), u * sin(turn) + s * cos(turn)); p = at * 2.6 + .5 * float2(noise(at * .9 + _Flow * .05), noise(at * .9 + 40 - _Flow * .05)); }
            p += (float2(noise(p * 1.7 + 31), noise(p * 1.7 + 57)) - .5) * .9; float crack = noise(p * 1.1 + 80);
            float2 plate = plates(p); float grain = noise(p * 6 + 3);
            float rag = far + (noise(float2(s * 11, u * 2 + 5)) - .5) * .45, crust = 1 - smoothstep(.72, .95, rag);
            float seam = 1 - smoothstep(.02, .06 + .42 * crack * crack * (1.2 - far), plate.x), middle = 1 - smoothstep(.25, .85, far);
            float wave = .5 + .5 * sin(_Flow * 2.2 - s * 3.05);
            float heat = saturate(seam * (.35 + .85 * middle) + middle * .35 * noise(p * 2.3 + 9)) * (.72 + .28 * wave);
            float3 fire = lerp(float3(.62, .035, .004), float3(1, .50, .045), saturate(heat * (.65 + .55 * wave)));
            float3 rock = float3(.075, .055, .050) * (.7 + .7 * plate.y) * (.8 + .4 * grain);
            float lit = heat * saturate(.42 + .75 * _Glow);
            o.Albedo = rock * (1 - .85 * lit);
            o.Emission = fire * lit * (.85 + .75 * _Dusk) + float3(.35, .035, .003) * middle * _Glow * .28;
            o.Alpha = crust * _Whole;
            o.Gloss = 1;
        }
        ENDCG
    }
}
