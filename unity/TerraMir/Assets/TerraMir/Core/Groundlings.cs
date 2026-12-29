// Step U1076: the small plants round the trees that Glory's version U444 brought (Runtime/HabitatView): tufts in the meadows, ferns in the warm woods, alpine plants in the snow. Each was a handful of straight
// triangles; on a walk a fern was seen to be a stalk with arrowheads. From close by they are drawn anew here: blades that bend and are folded along their middle, ferns whose fronds arch over and bear leaflets that
// grow shorter towards the tip, cushions of grey leaves with small white stars. The places, the sizes and the colours stay, and so do the plants of before from afar.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Groundlings
    {
        public const int TUFT = 0, FERN = 1, ALPINE = 2, KINDS = 3; public const double NEAR = 13;      // so near the camera they are drawn like this
        static readonly double[][] FOOT = { Evening.Lin(0x63913f), Evening.Lin(0x3f7a4f), Evening.Lin(0x707a61) }, TIP = { Evening.Lin(0xadc466), Evening.Lin(0x7aad63), Evening.Lin(0xc9d6c9) }; static readonly double[] STAR = Evening.Lin(0xf4f1e6), HEART = Evening.Lin(0xd9b84e);
        static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };

        public static void Make(int kind, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); if (kind == FERN) Fern(m); else if (kind == ALPINE) Cushion(m); else for (int k = 0; k < 11; k++) { bool stands = k % 3 == 0; double own = Sculpt.Dice(k, 1076), h = stands ? .19 + .05 * own : .11 + .07 * own; Blade(m, k * 2.39996, .012 + .012 * own, stands ? .02 + .03 * own : .07 + .06 * own, h, .0105, FOOT[TUFT], TIP[TUFT], .90 + .2 * own); }
        }

        // both sides are seen, in the same light
        static void Sheet(Sculpt m, int a, int b, int c) { m.Tri.Add(a); m.Tri.Add(b); m.Tri.Add(c); m.Tri.Add(a); m.Tri.Add(c); m.Tri.Add(b); }
        // a leaf from its foot over its widest place to its tip, folded along its middle: the two halves lie differently to the light
        static void Fold(Sculpt m, double[] foot, double[] left, double[] right, double[] tip, double[] over, double[] side, double[] from, double[] to, double light)
        {
            for (int s = -1; s <= 1; s += 2)
            {
                var n = new[] { over[0] + side[0] * .42 * s, over[1] + side[1] * .42 * s, over[2] + side[2] * .42 * s }; double l = light * (s < 0 ? .84 : 1.10); var c = Mix(from, to, .5); int a = m.Corner(foot, n, from, l), b = m.Corner(s < 0 ? left : right, n, c, l), d = m.Corner(tip, n, to, l); Sheet(m, a, b, d);
            }
        }
        static void Blade(Sculpt m, double turn, double off, double lean, double h, double half, double[] from, double[] to, double light)
        {
            double cs = Math.Cos(turn), sn = Math.Sin(turn); double[] At(double r, double s, double y) => new[] { cs * r - sn * s, y, sn * r + cs * s }; var foot = At(off * .4, 0, 0); var tip = At(off + lean, 0, h);
            Fold(m, foot, At(off + lean * .32, -half, h * .56), At(off + lean * .32, half, h * .56), tip, new[] { cs * .3, 1, sn * .3 }, new[] { -sn, 0, cs }, from, to, light);
        }
        static void Fern(Sculpt m)
        {
            const int FRONDS = 7, PAIRS = 13, RIB = 3; for (int k = 0; k < FRONDS; k++)
            {
                double own = Sculpt.Dice(k, 1077), turn = k * 2.39996, cs = Math.Cos(turn), sn = Math.Sin(turn), l = .23 + .05 * own, h = .155 + .045 * (k % 3) / 2, light = .88 + .24 * Sculpt.Dice(k, 1078); double[] side = { -sn, 0, cs };
                double[] On(double t) { double r = l * t * (1 - .12 * t), y = h * Math.Sin(Math.PI * (.70 * t)) * 1.08 - .02 * t * t; return new[] { cs * r, y, sn * r }; }
                int last = -1; for (int q = 0; q <= RIB; q++) { double t = (double)q / RIB, w = .0045 * (1.15 - t); var p = On(t); int a = m.Corner(new[] { p[0] - side[0] * w, p[1], p[2] - side[2] * w }, new[] { 0, 1.0, 0 }, TIP[FERN], light * .95), b = m.Corner(new[] { p[0] + side[0] * w, p[1], p[2] + side[2] * w }, new[] { 0, 1.0, 0 }, TIP[FERN], light * .95); if (last >= 0) { Sheet(m, last, last + 1, a); Sheet(m, last + 1, b, a); } last = a; }
                for (int q = 0; q < PAIRS; q++) for (int s = -1; s <= 1; s += 2)
                {
                    // leaflets like the teeth of a comb, foot by foot along the rib, longest a third of the way up; one side of the frond in the light, the other not
                    double step = .86 / PAIRS, t = .12 + step * q, wide = .078 * Math.Pow(Math.Sin(Math.PI * Math.Pow(.10 + .88 * t, .62)), .9) + .004; var p = On(t); var e = On(Math.Min(1, t + step * .92)); var tip = On(Math.Min(1, t + step * .5 + wide * .9)); double drop = wide * .22;
                    var n = new[] { cs * .10 + side[0] * s * .55, 1.0, sn * .10 + side[2] * s * .55 }; var from = Mix(FOOT[FERN], TIP[FERN], .15 + .25 * t); double l2 = light * (s < 0 ? .90 : 1.08) * (q % 2 == 0 ? 1.04 : .95);
                    int a = m.Corner(p, n, from, l2 * .82), b = m.Corner(e, n, from, l2 * .92), c = m.Corner(new[] { tip[0] + side[0] * s * wide, tip[1] - drop, tip[2] + side[2] * s * wide }, n, Mix(from, TIP[FERN], .8), l2 * 1.12); Sheet(m, a, b, c);
                }
            }
        }
        static void Cushion(Sculpt m)
        {
            for (int k = 0; k < 12; k++) { double own = Sculpt.Dice(k, 1079); Blade(m, k * 2.39996, .010 + .010 * own, .030 + .040 * own, .035 + .045 * Sculpt.Dice(k, 1080), .0085, FOOT[ALPINE], TIP[ALPINE], .88 + .2 * own); }
            for (int k = 0; k < 3; k++)
            {
                double w = k * 2.1 + .4, r = .034 + .012 * k / 2, x = Math.Cos(w) * r, z = Math.Sin(w) * r, y = .085 + .012 * (k % 2); int a = m.Corner(new[] { x * .4 - .003, 0, z * .4 }, new[] { 0, 1.0, 0 }, FOOT[ALPINE]), b = m.Corner(new[] { x * .4 + .003, 0, z * .4 }, new[] { 0, 1.0, 0 }, FOOT[ALPINE]), c = m.Corner(new[] { x, y, z }, new[] { 0, 1.0, 0 }, TIP[ALPINE]); Sheet(m, a, b, c);
                for (int q = 0; q < 6; q++) { double t = q * Math.PI / 3 + k, u = .24, tall = q % 2 == 0 ? .026 : .021; double[] At(double d, double e, double up) => new[] { x + Math.Cos(t + e) * d, y + up, z + Math.Sin(t + e) * d }; int o = m.Corner(At(0, 0, .002), new[] { 0, 1.0, 0 }, STAR, .92), l = m.Corner(At(tall * .55, -u, .003), new[] { 0, 1.0, 0 }, STAR), g = m.Corner(At(tall * .55, u, .003), new[] { 0, 1.0, 0 }, STAR, .9), e2 = m.Corner(At(tall, 0, -.002), new[] { 0, 1.0, 0 }, STAR, 1.02); Sheet(m, o, l, g); Sheet(m, l, e2, g); }
                for (int q = 0; q < 4; q++) { double t = q * Math.PI / 2 + k; int o = m.Corner(new[] { x, y + .008, z }, new[] { 0, 1.0, 0 }, HEART, 1.1), l = m.Corner(new[] { x + Math.Cos(t) * .008, y + .004, z + Math.Sin(t) * .008 }, new[] { Math.Cos(t), .6, Math.Sin(t) }, HEART, .9), g = m.Corner(new[] { x + Math.Cos(t + Math.PI / 2) * .008, y + .004, z + Math.Sin(t + Math.PI / 2) * .008 }, new[] { Math.Cos(t + Math.PI / 2), .6, Math.Sin(t + Math.PI / 2) }, HEART, .9); Sheet(m, o, l, g); }
            }
        }
    }
}
