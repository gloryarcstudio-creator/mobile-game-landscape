// Step U791: what hangs before the hall once the feast of the islands was held. It was eight triangles that hung in the air between two bare poles. Now a rope goes from mast to mast, and on it the banners of
// the eight lands, each with its sign (the sun of the Southern land, the peaks, the fir, the star of the Big island, the brook, the bird, the volcano, the shell of the atoll), with lanterns between them that
// are lit in the evening. The cloths and ribbons are a mesh of their own: the wind moves them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Jubilee
    {
        public const double MAST = .96, TOP = 1.60; const double SAG = .27, WIDE = .188, LONG = .275;
        static double[] C(params double[] c) => c;
        static readonly double[] CREAM = { .92, .85, .68 }, GOLD = { .92, .62, .10 }, ROPE = { .74, .56, .28 }, LOG = { .26, .13, .055 }, RED = { .74, .10, .05 }, BRASS = { .74, .46, .10 }, TEAL = { .02, .36, .34 };
        static readonly double[][] CLOTH = { C(.88, .34, .04), C(.16, .30, .58), C(.05, .34, .12), C(.30, .11, .44), C(.02, .42, .46), C(.30, .54, .72), C(.42, .06, .26), C(.90, .40, .30) };      // land 1 … 8

        static double Rope(double x) => TOP - .055 - SAG * (1 - x / MAST * x / MAST);
        static double Spot(int k) => -.80 + 1.60 * k / 7;
        // a place on banner k: u down from the rope, v across; off: before it (or, below 0, behind)
        static double[] On(int k, double u, double v, double off)
        {
            double x = Spot(k), fold = (.004 + .020 * u) * Math.Sin(v * 6.2 + k * 1.9 + u * 2.2); return C(x + (v - .5) * WIDE * (1 - .05 * u), Rope(x + (v - .5) * WIDE) * (1 - u) + (Rope(x) - .012) * u - LONG * u, fold + off);
        }
        static double End(double v) => 1 - .24 * (1 - Math.Abs(v * 2 - 1));                  // cut in like a swallow's tail

        public static void Banners(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); for (int k = 0; k < 8; k++)
            {
                int n = k; var c = CLOTH[k]; Trinkets.Sheet(m, 9, 8, (u, v) => On(n, u * End(v), v, 0), (u, v) => u < .12 ? GOLD : C(c[0] * (.92 + .16 * Math.Sin(v * 6.2 + n * 1.9)), c[1] * (.92 + .16 * Math.Sin(v * 6.2 + n * 1.9)), c[2] * (.92 + .16 * Math.Sin(v * 6.2 + n * 1.9))), .80);
                foreach (int side in new[] { 1, -1 }) Sign(m, k, side);
            }
            // ribbons from the masts' tops
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double a = (k - 1) * .75 + (s > 0 ? 0 : Math.PI), l = .30 + .07 * k; var c = k == 0 ? RED : k == 1 ? CREAM : TEAL; double x = s * MAST; Trinkets.Sheet(m, 10, 1, (u, v) => C(x + Math.Cos(a) * (.03 + l * u), TOP - .010 + (v - .5) * .042 * (1 - .35 * u) - .20 * u * u + .018 * Math.Sin(u * 9 + k), Math.Sin(a) * (.03 + l * u) + .018 * Math.Sin(u * 8 + k * 2)), (u, v) => c, .85); }
        }
        // how far a corner gives way to the wind: the lower end of a cloth, the far end of a ribbon
        public static double Sway(double x, double y, double z) { foreach (int s in new[] { -1, 1 }) { double d = Math.Sqrt((x - s * MAST) * (x - s * MAST) + z * z); if (d < .52 && y > TOP - .30 && Math.Abs(x) > MAST - .02 || d < .52 && y > Rope(x) + .02) return 1.3 * Math.Max(0, d - .04); } return Math.Max(0, Math.Min(1, (Rope(x) - y) / LONG)) * .55; }

        // the sign of a land, on a banner's face: its corners in the banner's own measure, each a little before the cloth
        static void Sign(Sculpt m, int k, int side)
        {
            double off = side * .0045; int P(double a, double b, double[] c, double light = 1) { double v = .5 + a / WIDE, u = .52 - b / LONG; var o = On(k, u, v, off); var e = On(k, u + .02, v, off); var w = On(k, u, v + .02, off); var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(e, o), Sculpt.Less(w, o))); if (g[2] * side < 0) g = C(-g[0], -g[1], -g[2]); return m.Corner(o, g, c, light); }
            void Fan(double[] c, double cx, double cy, params double[] at) { int mid = P(cx, cy, c), n = at.Length / 2, f = m.Count; for (int i = 0; i < n; i++) P(at[i * 2], at[i * 2 + 1], c, .96); for (int i = 0; i < n; i++) m.Face(mid, f + i, f + (i + 1) % n); }
            void Rays(double[] c, double cx, double cy, double r, double inner, int points, double turn) { var at = new double[points * 4]; for (int i = 0; i < points * 2; i++) { double w = turn + Math.PI * i / points, q = (i & 1) == 0 ? r : r * inner; at[i * 2] = cx + Math.Sin(w) * q; at[i * 2 + 1] = cy + Math.Cos(w) * q; } Fan(c, cx, cy, at); }
            void Strip(double[] c, double thick, params double[] at) { int n = at.Length / 2, f = m.Count; for (int i = 0; i < n; i++) { int a = Math.Max(0, i - 1), b = Math.Min(n - 1, i + 1); double dx = at[b * 2] - at[a * 2], dy = at[b * 2 + 1] - at[a * 2 + 1], l = Math.Sqrt(dx * dx + dy * dy) + 1e-9, t = thick * (i == 0 || i == n - 1 ? .35 : 1); P(at[i * 2] - dy / l * t, at[i * 2 + 1] + dx / l * t, c); P(at[i * 2] + dy / l * t, at[i * 2 + 1] - dx / l * t, c); } for (int i = 0; i + 1 < n; i++) { m.Face(f + i * 2, f + i * 2 + 1, f + i * 2 + 2); m.Face(f + i * 2 + 1, f + i * 2 + 3, f + i * 2 + 2); } }
            switch (k)
            {
                case 0: Rays(CREAM, 0, 0, .062, .62, 10, 0); break;                                                                             // the sun
                case 1: Fan(CREAM, -.012, -.010, -.066, -.042, -.014, .056, .030, -.042); Fan(C(.70, .80, .92), .034, -.018, .000, -.042, .036, .022, .068, -.042); break;      // two peaks
                case 2: for (int i = 0; i < 3; i++) Fan(CREAM, 0, .036 - i * .034, -.028 - i * .010, .008 - i * .034, 0, .066 - i * .034, .028 + i * .010, .008 - i * .034); Fan(CREAM, 0, -.068, -.008, -.058, .008, -.058, .008, -.080, -.008, -.080); break;      // a fir
                case 3: Rays(CREAM, 0, 0, .068, .40, 8, 0); Rays(GOLD, 0, 0, .034, .55, 8, 0); break;                                                                                // the star; step U1039: a compass of eight points, for one of five on red looked like the flag of a country
                case 4: for (int i = 0; i < 3; i++) { var at = new double[18]; for (int e = 0; e < 9; e++) { at[e * 2] = -.060 + .015 * e; at[e * 2 + 1] = .036 - .036 * i + .010 * Math.Sin(e * 1.45 + i); } Strip(CREAM, .0075, at); } break;      // the brook
                case 5: Strip(CREAM, .010, -.068, -.004, -.050, .026, -.026, .030, 0, .000, .026, .030, .050, .026, .068, -.004); Fan(CREAM, 0, -.012, -.010, .002, .010, .002, .006, -.030, -.006, -.030); break;      // a bird
                case 6: Fan(CREAM, 0, -.030, -.060, -.056, -.020, .010, .020, .010, .060, -.056); Fan(GOLD, 0, .032, -.014, .014, -.016, .040, -.004, .034, .002, .066, .012, .038, .014, .014); break;      // the volcano
                default: for (int i = 0; i < 5; i++) { double w = (i - 2) * .42; Fan(i % 2 == 0 ? CREAM : C(.96, .92, .84), Math.Sin(w) * .030, -.046 + Math.Cos(w) * .056, 0, -.050, Math.Sin(w - .20) * .092, -.046 + Math.Cos(w - .20) * .092, Math.Sin(w) * .100, -.046 + Math.Cos(w) * .100, Math.Sin(w + .20) * .092, -.046 + Math.Cos(w + .20) * .092); } break;      // a shell
            }
        }

        // the masts, the rope and the lanterns
        public static void Masts(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); foreach (int s in new[] { -1, 1 }) { Pleasures.Mast(m, s * MAST, 0, TOP, -.35); Tub(m, s * MAST, s); }
            var line = new double[25][]; var thin = new double[25]; for (int k = 0; k <= 24; k++) { double x = -MAST + 2 * MAST * k / 24; line[k] = C(x, Rope(x), 0); thin[k] = .0062; } m.Stick(line, thin, ROPE, t => .92 + .10 * Math.Sin(t * 160), 5);
            for (int k = 0; k < 7; k++) { double x = (Spot(k) + Spot(k + 1)) / 2; Festivities.Lantern(m, C(x, Rope(x), 0), .034, k % 2 == 0 ? Festivities.PAPER : Festivities.ROSE); }
        }
        static void Tub(Sculpt m, double x, double s)
        {
            Ornaments.Lathe(m, x, 0, new[] { .100, -.08, .104, -.01, .128, .105, .136, .107, .137, .128, .122, .129, .118, .112 }, TEAL, 22, .14, .05); Ornaments.Disc(m, C(x, .113, 0), .120, C(.12, .06, .025), C(.10, .05, .02), 18);
            for (int k = 0; k < 26; k++) { double w = k * 2.4, r = .055 + .040 * Sculpt.Dice(k, s); Crowns.Blade(m, C(x + Math.Cos(w) * r, .115, Math.Sin(w) * r), Sculpt.Unit(C(Math.Cos(w) * 1.1, .62, Math.Sin(w) * 1.1)), C(-Math.Cos(w) * .3, 1, -Math.Sin(w) * .3), .075 + .030 * Sculpt.Dice(k, 5), C(.16, .44, .06), .8 + .4 * Sculpt.Dice(k, 7)); }
            for (int k = 0; k < 11; k++) { double w = k * 2.4 + .7, r = .066 + .040 * Sculpt.Dice(k, 11); Shrubs.Bloom(m, C(x + Math.Cos(w) * r, .162 + .014 * Sculpt.Dice(k, 13), Math.Sin(w) * r), Sculpt.Unit(C(Math.Cos(w) * .5, 1, Math.Sin(w) * .5)), .040, 6, k % 3 == 0 ? CREAM : k % 3 == 1 ? C(.78, .03, .07) : C(.92, .30, .01), C(.95, .75, .2), .3, k); }
        }
    }
}
