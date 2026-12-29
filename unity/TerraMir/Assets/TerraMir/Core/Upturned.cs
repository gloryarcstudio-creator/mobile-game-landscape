// Step U1095: the boat that is tarred on the bank (Core/BoatTarring). The page builds it of five boxes in a row, a bar on their backs and two cubes set on edge at the ends: seen from a walk past it that was a pile of crates.
// Here it lies keel up on its trestles: lapped planks over a round belly, a keel that runs down into the stems at both ends, copper rivets, a painted plank and a rail at the edge, ribs and benches under it. Its bottom is in
// five parts, white, so that the scene gives each its colour as it is tarred; they are as long, as wide and as high as the page's. x along the boat, the ground at 0.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Skiffs
    {
        public const int HULLPARTS = 5; public const double HULLSTEP = .135, HULLEND = .360, TRESTLE = .111;       // the parts of its bottom, how long one is, where the stems are, the top of the trestles
        const double PAINTED = .80;          // from here to the rail the planks are painted, not tarred

        // the lines of it at x: the rail, the keel, half its width at the rail
        static double Railing(double x) { double q = x / .2; return TRESTLE + .012 * (1 - q * q); }
        static double Keeling(double x) { double t = Math.Min(1, Math.Abs(x) / HULLEND), q = x / .27; return TRESTLE + .095 - .020 * q * q - .0785 * Math.Pow(Math.Max(0, (t - .72) / .28), 2.4); }
        static double Beaming(double x) { double t = Math.Min(1, Math.Abs(x) / HULLEND); return .118 * Math.Pow(1 - Math.Pow(t, 2.5), .75) + .0035; }
        // a place of the skin, s from the keel (0) to the rail (1)
        static double[] Bottom(double x, double s, double side, double less = 0) => C(x, Keeling(x) + (Railing(x) - Keeling(x)) * Math.Pow(s, 1.35) - less * .6 * (1 - s), side * Math.Max(.0005, Beaming(x) * Math.Pow(1 - Math.Pow(1 - s, 2.2), .72) - less));

        // a plank from a to b (v: across it) that lies over the edge of the one before it, thick there
        static double[] Lapped(double x, double a, double b, double v, double side, double lap)
        {
            double o = lap * (1 - v) * Math.Min(1, (HULLEND - Math.Abs(x)) * 25); var p = Bottom(x, a + (b - a) * v, side); p[2] += side * o * .7; p[1] += o * .7; return p;
        }
        // its edge, which looks towards the keel
        static void Edged(Sculpt m, int nu, Func<double, double> at, double a, double side, double lap, double[] c, double light) => Patch(m, nu, 1, (u, v) => Lapped(at(u), a, a, 0, side, lap * v), C(0, 1, -side), (u, v) => c, (u, v) => light * (v < .5 ? .55 : 1));

        // how high the skin is there: where the brush touches it
        public static double Belly(double x, double z)
        {
            double q = Math.Min(1, Math.Pow(Math.Abs(z) / Beaming(x), 1 / .72)), s = 1 - Math.Pow(1 - q, 1 / 2.2); return Bottom(x, s, 1)[1];
        }

        // one of the five, from the left; the first and the last have a stem
        internal static void Hullpart(Sculpt m, int part)
        {
            const int STRAKES = 4; double x0 = part == 0 ? -HULLEND : (part - 2.5) * HULLSTEP, x1 = part == HULLPARTS - 1 ? HULLEND : (part - 1.5) * HULLSTEP; bool end = part == 0 || part == HULLPARTS - 1; int nu = end ? 9 : 5; double[] white = C(1, 1, 1);
            // close together towards a stem, where it bends most
            double X(double u) { if (!end) return x0 + (x1 - x0) * u; double e = 1 - Math.Pow(part == 0 ? u : 1 - u, 1.5); return part == 0 ? x1 + (x0 - x1) * e : x0 + (x1 - x0) * e; }
            foreach (int side in new[] { -1, 1 })
                for (int k = 0; k < STRAKES; k++)
                {
                    double a = PAINTED * k / STRAKES, b = PAINTED * (k + 1) / STRAKES, tone = .80 + .13 * Sculpt.Dice(k * 5 + side, 61), lap = k == 0 ? 0 : .0042; int plank = k;
                    if (k > 0) Edged(m, nu, X, a, side, lap, white, .85);
                    Patch(m, nu, 4, (u, v) => Lapped(X(u), a, b, v, side, lap), C(0, .4, side), (u, v) => white,
                        (u, v) => Math.Min(1, tone * (plank > 0 && v < .1 ? 1.12 : v > .9 ? .72 : 1) * (.93 + .14 * Sculpt.Dice((int)Math.Round(X(u) * 60) + plank * 7, 67))));
                    if (k == 0) continue; double from = Math.Max(x0, -.315), to = Math.Min(x1, .315); for (double x = from + .0225; x < to; x += .045) { var p = Bottom(x, a + (b - a) * .16, side); Stud(m, C(p[0], p[1] + .0026, p[2] + side * .0030), C(0, .6, side), .0026); }
                }
            // the keel and, at the ends, the stems: a squared timber that follows the back of the hull
            const double WIDE = .0085, HIGH = .0125; double[] Along(double x) { const double e = 1e-3; double d = Math.Abs(x) > HULLEND - 2 * e ? (Keeling(x) - Keeling(x - e * Math.Sign(x))) / (e * Math.Sign(x)) : (Keeling(x + e) - Keeling(x - e)) / (2 * e), l = Math.Sqrt(1 + d * d); return C(-d / l, 1 / l, 0); }
            double[] Timber(double x, double up, double z) { var n = Along(x); double y = Keeling(x) - .004; return C(x + n[0] * up, y + n[1] * up, z); }
            Patch(m, nu, 1, (u, v) => Timber(X(u), HIGH + .004, WIDE * (2 * v - 1)), C(0, 1, 0), (u, v) => white, (u, v) => .97); foreach (int side in new[] { -1, 1 }) Patch(m, nu, 1, (u, v) => Timber(X(u), (HIGH + .004) * (1 - v), side * WIDE), C(0, 0, side), (u, v) => white, (u, v) => v < .5 ? .84 : .58);
            if (!end) return; double tip = part == 0 ? x0 : x1; Patch(m, 1, 1, (u, v) => Timber(tip, (HIGH + .004) * (u * 1.0), WIDE * (2 * v - 1)), C(Math.Sign(tip), -.4, 0), (u, v) => white, (u, v) => .62);
        }

        // the head of a rivet: a low pyramid that looks out of the skin
        static void Stud(Sculpt m, double[] o, double[] way, double r)
        {
            var n = Sculpt.Unit(way); var a = Sculpt.Unit(Rounding.Cross(n, C(1, 0, 0))); var top = m.Corner(C(o[0] + n[0] * r * .8, o[1] + n[1] * r * .8, o[2] + n[2] * r * .8), n, C(1, 1, 1), 1); int from = m.Count;
            for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * k / 5, c = Math.Cos(w), s = Math.Sin(w); var g = C(c + n[0] * .8, a[1] * s + n[1] * .8, a[2] * s + n[2] * .8); m.Corner(C(o[0] + r * c, o[1] + r * a[1] * s, o[2] + r * a[2] * s), g, C(1, 1, 1), .72); }
            for (int k = 0; k < 5; k++) m.Face(top, from + k, from + (k + 1) % 5);
        }

        // what is not tarred: the painted plank with its line, the rail, and what is seen from below
        internal static void Hullrim(Sculpt m)
        {
            double[] paint = C(.030, .165, .150), line = C(.80, .72, .55), bare = C(.40, .26, .13); const int N = 30; double X(double u) => HULLEND * Math.Sin((u - .5) * Math.PI) * .999;
            foreach (int side in new[] { -1, 1 })
            {
                Edged(m, N, X, PAINTED, side, .0044, paint, 1);
                Patch(m, N, 4, (u, v) => Lapped(X(u), PAINTED, 1, v, side, .0044), C(0, .2, side),
                    (u, v) => Sculpt.Dice((int)Math.Round(u * N) * 5 + (int)Math.Round(v * 5), 71 + side) > .90 ? bare : v > .2 && v < .3 ? line : paint, (u, v) => (.88 + .20 * Sculpt.Dice((int)Math.Round(u * N), 73)));
                var rail = new double[N + 1][]; for (int k = 0; k <= N; k++) { rail[k] = Bottom(X(k / (double)N), 1, side); rail[k][2] += side * .0015; rail[k][1] -= .001; } m.Stick(rail, Each(N + 1, .0062), OAK, t => 1.1 + .25 * Math.Sin(t * 40), 6);
                Patch(m, 14, 4, (u, v) => { double x = X(.03 + .94 * u); return Bottom(x, v, side, .009); }, C(0, -.4, -side), (u, v) => PALE, (u, v) => .40 + .30 * v);
                for (int k = 0; k < 7; k++) { double x = -.27 + .09 * k; var rib = new double[5][]; for (int i = 0; i < 5; i++) rib[i] = Bottom(x, i / 4.0, side, .012); m.Stick(rib, Each(5, .0055), OAK, t => .6 + .3 * t, 4); }
            }
            foreach (double x in new[] { -.150, .010, .165 }) foreach (int up in new[] { -1, 1 }) Patch(m, 1, 4, (u, v) => { double q = x + .026 * (2 * u - 1); return C(q, Railing(q) + .024 + up * .004, (2 * v - 1) * (Beaming(q) - .008)); }, C(0, up, 0), (u, v) => PALE, (u, v) => up < 0 ? .72 : .5);
        }
        static double[] Each(int n, double r) { var a = new double[n]; for (int k = 0; k < n; k++) a[k] = r; return a; }
    }
}
