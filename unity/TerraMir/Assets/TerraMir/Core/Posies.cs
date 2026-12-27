// Step U754: the coloured balls that stand for flowers in a bed, a barrel, a cart, an arch, and beside the restored manor, terem and apiary, as flowers with petals: daisies, tulips and peonies.
// The balls of the same models that are no flowers (gilded knobs, stone balls, the lime's pale tufts) stay.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Posies
    {
        static readonly HashSet<string> WITH = new HashSet<string> { "dec_10", "dec_21", "dec_24", "dec_31", "dec_55", "manor", "terem", "apiary", "bld_inn", "bld_nhall", "bld_school" };
        public static bool Is(string type) => WITH.Contains(type);

        public static bool Flower(Sculpt.Part q)
        {
            double most = Math.Max(q.Half(0), Math.Max(q.Half(1), q.Half(2))), least = Math.Min(q.Half(0), Math.Min(q.Half(1), q.Half(2))); if (q.Faces != 80 && q.Faces != 20 || most > .075 || most < .03 || least < .7 * most) return false;
            double r = q.Col[0], g = q.Col[1], b = q.Col[2]; if (g > 1.35 * r && g > 1.6 * b) return false;                                     // a leaf
            if (q.Faces == 80 && (r > .75 && g > .8 && b < .86 || r < .85 && g > .4 && b < .06)) return false;                                      // a stone or gilded ball, a tuft of the lime
            return Math.Max(r, Math.Max(g, b)) > .5 && Math.Max(r, Math.Max(g, b)) - Math.Min(r, Math.Min(g, b)) > .3 || Math.Min(r, Math.Min(g, b)) > .6;
        }

        public static void Make(Sculpt m, Sculpt.Part q, int seed)
        {
            double w = Sculpt.Dice(seed, 3) * 6.283, lean = .12 + .38 * Sculpt.Dice(seed, 8), size = (q.Faces == 80 ? 1.42 : 1.2) * Math.Max(q.Half(0), q.Half(2));
            double[] up = Sculpt.Unit(new[] { lean * Math.Cos(w), 1, lean * Math.Sin(w) }), x = Sculpt.Unit(Rounding.Cross(up, new[] { Math.Sin(w), 0, -Math.Cos(w) })), y = Rounding.Cross(up, x), foot = { q.Mid(0) - up[0] * size * .35, q.Mid(1) - up[1] * size * .35, q.Mid(2) - up[2] * size * .35 };
            bool yellow = q.Col[0] > .7 && q.Col[1] > .45 && q.Col[2] < .3; double[] heart = yellow ? new[] { .30, .13, .03 } : new[] { .95, .62, .07 };
            // its stem and a few leaves, down to where the ball ended
            double[] green = { .09, .33, .07 }, low = { q.Mid(0), q.Lo[1] - .15 * q.Half(1), q.Mid(2) }; m.Stick(new[] { low, foot }, new[] { size * .07, size * .06 }, green, t => .7 + .2 * t, 4);
            for (int k = 0; k < 4; k++) { double a = w + .5 + k * 1.571, rise = .35 + .5 * Sculpt.Dice(seed + k, 31); Crowns.Blade(m, new[] { low[0], low[1] + size * .1, low[2] }, new[] { Math.Cos(a) * Math.Cos(rise), Math.Sin(rise), Math.Sin(a) * Math.Cos(rise) }, new double[] { 0, 1, 0 }, size * (.95 + .3 * Sculpt.Dice(seed + k, 37)), green, .85 + .3 * Sculpt.Dice(seed + k, 41)); }
            switch ((int)(Sculpt.Dice(seed, 11) * 3))
            {
                case 0: Ring(9, .16, 1.12, .40, 0); Heart(.27, .16); break;                      // a daisy
                case 1: Ring(3, 1.12, 1.20, .72, 0); Ring(3, 1.02, 1.22, .72, 1.047); break;      // a tulip
                default: Ring(6, .22, 1.02, .62, 0); Ring(5, .68, .86, .56, .5); Ring(4, 1.12, .66, .5, .2); Heart(.16, .30); break;     // a peony
            }

            void Ring(int petals, double rise, double far, double wide, double from) { for (int k = 0; k < petals; k++) Petal(from + 2 * Math.PI * k / petals, rise + .12 * (Sculpt.Dice(seed + k, 17) - .5), far * size * (.92 + .16 * Sculpt.Dice(seed + k, 23)), wide * size, .9 + .16 * Sculpt.Dice(seed + k, 29)); }

            // a petal from the middle: narrow at its foot, wide, round at its end, which bends down; both sides of it are seen
            void Petal(double a, double rise, double far, double wide, double light)
            {
                double c = Math.Cos(a), s = Math.Sin(a); double[] e = { x[0] * c + y[0] * s, x[1] * c + y[1] * s, x[2] * c + y[2] * s }, side = { y[0] * c - x[0] * s, y[1] * c - x[1] * s, y[2] * c - x[2] * s };
                double[] Way(double angle) => new[] { e[0] * Math.Cos(angle) + up[0] * Math.Sin(angle), e[1] * Math.Cos(angle) + up[1] * Math.Sin(angle), e[2] * Math.Cos(angle) + up[2] * Math.Sin(angle) };
                double[] t = Way(rise), t2 = Way(rise > .9 ? rise + .35 : rise - .35), n = Way(rise + Math.PI / 2), mid = Go(foot, t, far * .62), end = Go(mid, t2, far * .38);
                double[] l = Go(mid, side, wide * .5), r = Go(mid, side, -wide * .5), l2 = Go(end, side, wide * .22), r2 = Go(end, side, -wide * .22); double[] lit = Sculpt.Unit(new[] { n[0] * .5 + up[0] * .5, n[1] * .5 + up[1] * .5, n[2] * .5 + up[2] * .5 }), under = { e[0] * .8 + up[0] * .5, e[1] * .8 + up[1] * .5, e[2] * .8 + up[2] * .5 };
                for (int k = 0; k < 2; k++)
                {
                    var g = k == 0 ? lit : under; double much = light * (k == 0 ? 1 : .86); int p = m.Corner(foot, g, q.Col, much * .62), b1 = m.Corner(l, g, q.Col, much * .94), b2 = m.Corner(r, g, q.Col, much * .94), e1 = m.Corner(l2, g, q.Col, much * 1.1), e2 = m.Corner(r2, g, q.Col, much * 1.1);
                    One(p, b1, b2, k > 0); One(b1, e1, e2, k > 0); One(b1, e2, b2, k > 0);
                }
                void One(int p, int b, int d, bool turned) { m.Tri.Add(p); m.Tri.Add(turned ? b : d); m.Tri.Add(turned ? d : b); }
            }
            void Heart(double wide, double high)
            {
                int top = m.Corner(Go(foot, up, size * (high + .12)), up, heart, 1.1), first = top + 1; const int N = 6;
                for (int k = 0; k < N; k++) { double a = 2 * Math.PI * k / N, c = Math.Cos(a) * wide * size, s = Math.Sin(a) * wide * size; double[] o = { x[0] * c + y[0] * s, x[1] * c + y[1] * s, x[2] * c + y[2] * s }; m.Corner(new[] { foot[0] + o[0] + up[0] * size * high * .5, foot[1] + o[1] + up[1] * size * high * .5, foot[2] + o[2] + up[2] * size * high * .5 }, new[] { o[0] / size + up[0] * .3, o[1] / size + up[1] * .3, o[2] / size + up[2] * .3 }, heart, .72); }
                for (int k = 0; k < N; k++) m.Face(top, first + k, first + (k + 1) % N);
            }
        }
        static double[] Go(double[] p, double[] d, double far) => new[] { p[0] + d[0] * far, p[1] + d[1] * far, p[2] + d[2] * far };
    }
}
