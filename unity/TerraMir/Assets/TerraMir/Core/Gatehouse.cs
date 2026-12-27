// Step U994: the fort's gatehouse was one bare box, its great tower four bare walls. The gatehouse gets corner stones, a course under its battlements, a stone arch over the lintel with a shield in
// it, the great tower two long banners. They lie on the page's walls (Core/Garrison calls them); in the model's own space, y up, z toward the gate.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] ASHLAR = { .500, .475, .400 }, HERALD = { .580, .055, .045 }, OR = { .860, .560, .090 };
        public const double GATE_FACE = 1.900, GATE_HALF = .475, KEEP_FACE = .300;

        internal static void Gatehouse(Sculpt m)
        {
            // the corners: long and short stones by turns
            const int N = 9; const double LOW = .085, HIGH = 1.060; for (int k = 0; k < N; k++) foreach (int s in new[] { -1, 1 })
            {
                double h = (HIGH - LOW) / N, hx = k % 2 == 0 ? .0580 : .0380, hz = k % 2 == 0 ? .0380 : .0580; Beam(m, C(s * (GATE_HALF + .0130 - hx), LOW + h * (k + .5), GATE_FACE + .0130 - hz), C(hx, h / 2 - .0035, hz), Lit(ASHLAR, .86 + .26 * Sculpt.Dice(k, 10601 + s)), 10603 + k, 1, .22);
            }
            for (int k = 0; k < 6; k++) Beam(m, C(-.4150 + .1660 * k, 1.0800, GATE_FACE + .0060), C(.0810, .0190, .0240), Lit(ASHLAR, .90 + .2 * Sculpt.Dice(k, 10611)), 10613 + k, 1, .25);
            // the arch: wedges round the shield, the one on top larger
            const int W = 9; for (int k = 0; k < W; k++)
            {
                double a = Math.PI * (.045 + .91 * k / (W - 1)), r = .2350; bool key = k == W / 2; double[] d = C(Math.Cos(a), Math.Sin(a), 0); Posed(m, C(d[0] * r, .6900 + d[1] * r * .92, GATE_FACE + .0080), d, C(0, 0, 1), e => Beam(e, C(0, key ? .0080 : 0, 0), C(key ? .0370 : .0350, key ? .0480 : .0360, key ? .0170 : .0120), Lit(ASHLAR, key ? 1.12 : .88 + .24 * Sculpt.Dice(k, 10621)), 10623 + k, 1, .3));
            }
            Shield(m, C(0, .7850, GATE_FACE + .0060), .0900, .1100);
        }

        static void Shield(Sculpt m, double[] o, double half, double high)
        {
            double Edge(double t) => t < .45 ? 1 : Math.Sqrt(Math.Max(0, 1 - Math.Pow((t - .45) / .55, 2.0))) * .98 + .02; foreach (var (big, lift, rim) in new[] { (1.0, .0, true), (.84, .0050, false) })
                Plate(m, 8, 9, (s, t) => { double r = s * 2 - 1, w = Edge(t) * half * big; return C(o[0] + r * w, o[1] + (high - 2 * high * t) * big, o[2] + lift + .0120 * (1 - r * r)); }, (s, t) => .0030, (s, t, up) => rim ? OR : s < .5 == t < .46 ? HERALD : C(.90, .85, .70));
            Starlet(m, C(o[0] + half * .40, o[1] + high * .42, o[2] + .0235), C(.12, 0, 1), .0240, OR); Starlet(m, C(o[0] - half * .34, o[1] - high * .22, o[2] + .0240), C(-.12, 0, 1), .0220, HERALD);
        }

        // two long banners on the great tower, each on its rod: red with a golden border, a star, two tails
        internal static void KeepBanners(Sculpt m)
        {
            foreach (double x in new[] { -.5950, .0950 })
            {
                const double TOP = 1.9200, LONG = .7600, HALF = .1150; double z = KEEP_FACE + .0260; double own = x * 5; Ornaments.Bar(m, C(x - HALF - .0260, TOP, z), C(x + HALF + .0260, TOP, z), .0105, C(.30, .16, .065), 7); foreach (int s in new[] { -1, 1 }) { Orb(m, C(x + s * (HALF + .0320), TOP, z), .0170, .0170, .0170, y => OR, 9, 6); m.Stick(new[] { C(x + s * HALF * .6, TOP, z), C(x + s * HALF * .6, TOP, KEEP_FACE - .0050) }, Even(2, .0065), WROUGHT, t => 1.6, 5); }
                double[] On(double s, double t) { double r = s * 2 - 1, l = LONG * (1 - .16 * (1 - Math.Abs(r))); return C(x + r * HALF, TOP - .0060 - l * t, z + .0110 * Math.Sin(t * 5.2 + own) * t + .0060 * Math.Sin(s * 7 + own)); }
                Plate(m, 10, 11, On, (s, t) => .0016, (s, t, up) => { double r = Math.Abs(s * 2 - 1); return Lit(r > .80 || t < .05 || t > .91 ? OR : HERALD, up < 0 ? .7 : .94 + .10 * Math.Sin(s * 7 + own + 1)); });
                var mid = On(.5, .40); Starlet(m, C(mid[0], mid[1], mid[2] + .0090), C(0, 0, 1), .0620, OR); Starlet(m, C(mid[0], On(.5, .60)[1], On(.5, .60)[2] + .0090), C(0, 0, 1), .0300, C(.93, .88, .72)); Starlet(m, C(mid[0], On(.5, .20)[1], On(.5, .20)[2] + .0090), C(0, 0, 1), .0300, C(.93, .88, .72));
            }
        }
    }
}
