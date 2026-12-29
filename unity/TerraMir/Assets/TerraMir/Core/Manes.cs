// Step U1121: the manes and tails of the horses. They were flat pointed blades with saw teeth, and the tail began as a square bar. Now they are tresses: each a rounded, tapering strand that bends, with a sheen along
// its ridge. The mane lies on the neck (it goes along the hide), longer on the right; the forelock falls over the brow; the tail leaves the croup in a bow and hangs in a cone of tresses.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a tress along a way (t from its root 0 to its tip 1); outward: where its ridge looks to; wide: half its width, thick: how high the ridge stands
        static void Tress(Sculpt m, Func<double, double[]> way, Func<double, double[]> outward, double wide, double thick, double[] c, double light, int rows = 5)
        {
            int from = m.Count; for (int k = 0; k <= rows; k++)
            {
                double t = (double)k / rows, w = t < .3 ? .72 + .28 * Ease(0, .3, t) : Math.Pow(Math.Max(0, 1 - Math.Pow((t - .3) / .7, 2.2)), .80); double[] p = way(t), d = Sculpt.Unit(Sculpt.Less(way(Math.Min(1, t + .04)), way(Math.Max(0, t - .04)))), g = outward(t); double along = Rounding.Dot(g, d);
                g = Sculpt.Unit(C(g[0] - d[0] * along, g[1] - d[1] * along, g[2] - d[2] * along)); var side = Sculpt.Unit(Rounding.Cross(d, g)); double sheen = light * (.80 + .20 * t + 1.05 * Math.Exp(-Math.Pow((t - .38) / .20, 2)));
                if (k == rows) { m.Corner(p, g, c, light * .9); break; }
                double[] Off(double s, double up) => C(p[0] + side[0] * wide * w * s + g[0] * thick * w * up, p[1] + side[1] * wide * w * s + g[1] * thick * w * up, p[2] + side[2] * wide * w * s + g[2] * thick * w * up); double[] N(double s) => C(g[0] + side[0] * s, g[1] + side[1] * s, g[2] + side[2] * s);
                m.Corner(Off(-1, -.35), N(-1.3), c, light * .62); m.Corner(Off(-.12, 1), N(-.1), c, sheen); m.Corner(Off(1, -.35), N(1.3), c, light * .74);
            }
            for (int k = 0; k < rows; k++) for (int s = 0; s < 2; s++) { int a = from + k * 3 + s, b = a + 3; if (k == rows - 1) m.Face(a, a + 1, from + rows * 3); else { m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); } }
        }

        // The mane on this neck, from its row u0 to u1: tresses to the right and shorter ones to the left, those nearer to the head over those behind; reach: how far round the neck they fall. The neck rises steeply, so hair
        // that hangs straight down runs along it, more towards the shoulders than round it (`back`)
        static void HorseMane(Sculpt m, Hide neck, double u0, double u1, double[] c, double light = 1)
        {
            foreach (var (n, s, reach, wide, lift, seed) in new[] { (8, -1, .95, .0155, .0015, 7), (10, 1, 1.35, .0165, .0015, 8), (9, 1, .70, .0148, .0040, 9), (5, -1, .45, .0150, .0040, 10) }) for (int k = 0; k < n; k++)
            {
                double own = Sculpt.Dice(k, seed), far = reach * (.84 + .32 * own), u = u0 + (u1 - u0) * (k + .5 + .5 * (own - .5)) / n, back = Math.Min(u - .45 - .75 * Sculpt.Dice(k, seed + 50), 1.20 + .70 * Sculpt.Dice(k, seed + 20)), bow = .22 * (Sculpt.Dice(k, seed + 30) - .5), high = lift + .0022 * (k % 2);
                double U(double t) => Math.Max(0, Math.Min(neck.N - 1, u + .10 * Math.Sin(Math.PI * t) - back * t + bow * Math.Sin(2 * Math.PI * t))); double W(double t) => Math.PI / 2 + s * .10 - s * (.10 + far) * Math.Pow(t, .80);
                double[] Out(double t) => neck.Out(U(t), W(t)); Tress(m, t => { var p = neck.At(U(t), W(t)); var g = Out(t); double up = high + .0030 * t + .0035 * Math.Sin(Math.PI * Math.Min(1, t * .9 + .12)); return C(p[0] + g[0] * up, p[1] + g[1] * up, p[2] + g[2] * up); }, Out, wide * (.86 + .28 * own), .0042, c, light * (.80 + .60 * Sculpt.Dice(k, seed + 40)), 4);
            }
        }
        // the forelock, from between the ears down over the brow; top: how high the head is at this z
        static void Forelock(Sculpt m, Func<double, double> top, double z0, double z1, double[] c, double light = 1)
        {
            for (int k = 0; k < 5; k++)
            {
                double own = Sculpt.Dice(k, 51), x = (k - 2) * .0062, l = (z1 - z0) * (.72 + .28 * own) * (k == 2 ? 1.08 : 1), lift = .0055 + .0016 * (k % 2); double Z(double t) => z0 + l * t;
                Tress(m, t => C(x * (1 + 1.5 * t) + .004 * Math.Sin(Math.PI * t) * (own - .5), top(Z(t)) + lift * (1 - .7 * t) + .0050 * Math.Sin(Math.PI * t), Z(t)), t => C(x * 26 * (1 + t), 1, .35), .0082, .0040, c, light * (.95 + .5 * own), 3);
            }
        }
        // a tail that leaves the body at this place and hangs so far down
        static void HorseTail(Sculpt m, double[] at, double length, double[] c, double light = 1)
        {
            // before its beginning it runs on inside the body, so that nobody sees where the hair starts
            double[] Way(double t) => t < 0 ? C(at[0], at[1] + t * .22, at[2] - .052 * Ease(-.12, .34, 0) + .006 - t * .55) : C(at[0], at[1] + .010 * Math.Sin(Math.PI * Math.Min(1, t * 3.2)) - length * Math.Pow(t, 1.35), at[2] - .052 * Ease(-.12, .34, t) + .006 + .016 * Ease(.55, 1, t)); const int CORE = 7; var line = new double[CORE][]; var r = new double[CORE];
            for (int k = 0; k < CORE; k++) { double t = -.08 + .98 * k / (CORE - 1); line[k] = Way(t); r[k] = .0080 + .0045 * Ease(0, .2, t) + .0085 * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, t * .95 + .05))) - .010 * Ease(.55, .9, t); } m.Stick(line, r, c, t => light * (.8 + .3 * Math.Sin(Math.PI * t)), 5);
            for (int layer = 0; layer < 2; layer++) for (int k = 0; k < 6; k++)
            {
                double own = Sculpt.Dice(k, 61 + layer), w = 2 * Math.PI * (k + .5 * layer) / 6 + .3 * (own - .5), co = Math.Cos(w), si = Math.Sin(w), start = layer == 0 ? .10 + .10 * own : -.09 + .02 * own, end = layer == 0 ? .94 + .12 * own : .62 + .16 * own, full = layer == 0 ? .0170 : .0215;
                double[] Out(double t) => C(co, .12, si); Tress(m, t => { double v = start + (end - start) * t; var p = Way(v); double f = .0040 + .0055 * Ease(.12, .42, t) + full * Ease(.10, .40, t) * Math.Pow(Math.Sin(Math.PI * Math.Min(1, t * .80 + .10)), .8) + .003 * Math.Sin(7 * t + k); return C(p[0] + co * f, p[1], p[2] + si * f); }, Out, .0155, .0046, c, light * (.90 + .55 * Sculpt.Dice(k, 71 + layer)), 4);
            }
        }
    }
}
