// Step U752: the palms of the southern lands and of the harbour. In the exported model a frond is one broad folded sheet, so a grove of palms looks like a heap of cabbage leaves. Here a palm has a
// ringed trunk that bends as the exported one does, and feathered fronds: a rib that arches over and leaflets on both sides that hang from it; the young ones stand, the oldest hang down, brown at
// their ends, with nuts under them. As high and as wide as before, no more triangles.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Palms
    {
        static readonly double[] BARK = { .50, .345, .19 }, LEAF = { .15, .43, .055 }, YOUNG = { .34, .62, .09 }, OLD = { .37, .33, .07 }, NUT = { .20, .115, .04 };

        // far: for a palm a long way off, about a third of the triangles
        public static void Make(int seed, bool far, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); double Dice(double a) => Sculpt.Dice(a, seed);
            int rings = far ? 5 : 11; var at = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= rings; k++) { double t = (double)k / rings; at.Add(Trunk(t)); wide.Add((.088 - .046 * t + .03 * Math.Pow(1 - t, 7)) * (k % 2 == 0 || far ? 1.06 : .9)); }
            int from = m.Count; m.Stick(at, wide, BARK, t => .72 + .4 * t, far ? 5 : 8); if (!far) for (int k = from; k < m.Count; k++) if ((k - from) / 8 % 2 == 1) for (int i = 0; i < 3; i++) col[k * 3 + i] *= .74;   // the scars of the old fronds
            double[] top = Trunk(1); top[1] += .015; int n = 14;
            for (int k = 0; k < n; k++)
            {
                // from the youngest, which stand in the middle, to the oldest
                double age = (k + .5) / n, w = k * 2.39996 + (Dice(k) - .5) * .5, up = 1.25 - 1.5 * age + (Dice(k + 40) - .5) * .16, len = .50 + .26 * Math.Sin(Math.PI * Math.Min(1, age * 1.15 + .12)) + .06 * Dice(k + 80); var c = new double[3];
                for (int i = 0; i < 3; i++) c[i] = LEAF[i] + (age < .35 ? (YOUNG[i] - LEAF[i]) * (1 - age / .35) : 0) + (age > .84 ? (OLD[i] - LEAF[i]) * .75 : 0); Frond(m, top, w, up, len, 1.35 + .5 * age, c, .84 + .26 * Dice(k + 120) - .18 * age, far, k + seed * 20);
            }
            if (!far) for (int k = 0; k < 4; k++) { double w = k * 1.7 + seed; double[] o = { top[0] + Math.Cos(w) * .062, top[1] - .05 - .02 * (k % 2), top[2] + Math.Sin(w) * .062 }; Features.Ball(o, new[] { .036, 0, 0 }, new[] { 0, .041, 0 }, new[] { 0, 0, .036 }, 1, 1, 1, (p, g) => m.Corner(p, g, NUT, .8 + .5 * Math.Max(0, g[1])), tri, 6, 4); }
        }

        // the middle of the trunk, t: 0 at the ground, 1 under the crown
        public static double[] Trunk(double t) => new[] { .035 * t + .175 * t * t * t, -.07 + 1.37 * t, -.03 * Math.Sin(Math.PI * t) + .04 * t * t };

        // w: which way, up: how steep at its root, bend: how far it arches over
        static void Frond(Sculpt m, double[] foot, double w, double up, double len, double bend, double[] c, double light, bool far, int seed)
        {
            double cs = Math.Cos(w), sn = Math.Sin(w); int steps = far ? 4 : 7, pairs = far ? 6 : 11; double[] side = { -sn, 0, cs };
            // its rib as a line in its own upright plane
            const int FINE = 24; var x = new double[FINE + 1]; var y = new double[FINE + 1]; double Lean(double t) => up - bend * Math.Pow(t, 1.25); for (int k = 1; k <= FINE; k++) { double e = Lean((k - .5) / FINE); x[k] = x[k - 1] + Math.Cos(e) * len / FINE; y[k] = y[k - 1] + Math.Sin(e) * len / FINE; }
            double[] On(double t) { double q = Math.Min(FINE - 1e-6, Math.Max(0, t * FINE)); int k = (int)q; double a = x[k] + (x[k + 1] - x[k]) * (q - k), b = y[k] + (y[k + 1] - y[k]) * (q - k); return new[] { foot[0] + cs * a, foot[1] + b, foot[2] + sn * a }; }
            double[] Along(double t) { double e = Lean(t); return new[] { cs * Math.Cos(e), Math.Sin(e), sn * Math.Cos(e) }; }
            double[] Up(double t) { double e = Lean(t); return new[] { -cs * Math.Sin(e), Math.Cos(e), -sn * Math.Sin(e) }; }
            var rib = new[] { c[0] * 1.25 + .06, c[1] * 1.05 + .02, c[2] }; int last = -1;
            for (int k = 0; k <= steps; k++) { double t = (double)k / steps, h = .013 * (1 - .8 * t); var p = On(t); var u = Up(t); int a = m.Corner(new[] { p[0] + side[0] * h, p[1], p[2] + side[2] * h }, u, rib, light), b = m.Corner(new[] { p[0] - side[0] * h, p[1], p[2] - side[2] * h }, u, rib, light); if (last >= 0) { m.Face(last, last + 1, a); m.Face(last + 1, b, a); } last = a; }
            for (int k = 0; k < pairs; k++)
                for (int s = -1; s <= 1; s += 2)
                {
                    double t = .13 + .87 * (k + .5 * (s + 1) * .35) / (pairs - .5), shape = Math.Pow(Math.Sin(Math.PI * (.10 + .84 * t)), .75), l = (.27 * shape + .02) * (.9 + .2 * Sculpt.Dice(k * 2 + s, seed)), wide = (far ? .064 : .036) * (.55 + .45 * shape), hang = .30 + .55 * Sculpt.Dice(k, seed + 7) * .5 + .25 * t; var p = On(Math.Min(1, t)); double[] f = Along(t), u = Up(t), d = new double[3], g = new double[3], mid = new double[3], tip = new double[3], b = new double[3];
                    for (int i = 0; i < 3; i++) d[i] = side[i] * s * (1 - .45 * t) + f[i] * (.42 + .75 * t) - u[i] * .06; d = Sculpt.Unit(d); b = Sculpt.Unit(Rounding.Cross(d, u)); for (int i = 0; i < 3; i++) g[i] = u[i] * .75 + side[i] * s * .28; g[1] += .25;
                    for (int i = 0; i < 3; i++) { double down = i == 1 ? 1 : 0; mid[i] = p[i] + d[i] * l * .45 - down * l * .1 * hang; tip[i] = p[i] + d[i] * l * .96 - down * l * .52 * hang; } double shade = light * (.9 + .22 * Sculpt.Dice(k * 3 + s, seed + 3));
                    int r = m.Corner(p, g, c, shade * .72), a = m.Corner(new[] { mid[0] + b[0] * wide, mid[1] + b[1] * wide, mid[2] + b[2] * wide }, g, c, shade), e = m.Corner(new[] { mid[0] - b[0] * wide, mid[1] - b[1] * wide, mid[2] - b[2] * wide }, g, c, shade * .92), z = m.Corner(tip, g, c, shade * 1.16); m.Face(r, a, e); m.Face(a, z, e);
                }
        }
    }
}
