// Step U759: mushrooms. The page makes one of a barrel and half a ball; here a boletus has a stout stem and a cushion of a cap with a yellow sponge under it, a fly agaric a skirt, a bulb and
// flat white flakes on its red cap, and the glowing ones of the warm land's forest slender bent stems and bells that are deep teal at the top and pale at the rim, with light gills under them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fungi
    {
        static readonly HashSet<string> THESE = new HashSet<string> { "mushroom", "fly_agaric", "grb_mush", "glm_stem", "glm_cap" };
        public static bool Is(string type) => THESE.Contains(type);

        // a cap: how wide and high, where its rim is, how pointed (1: half a ball, more: a bell), how far its rim comes in, how deep it is under the rim
        struct Cap { public double R, H, Y, Bell, In, Deep; public double[] Top, Mid, Rim, Under, Gill; public int Sides, Rings; }

        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var s = new Sculpt(pos, nor, col, tri); double[] cream = { .80, .72, .55 }, sponge = { .62, .47, .17 };
            switch (type)
            {
                case "mushroom": case "grb_mush":
                {
                    double k = type == "mushroom" ? 1 : .48, up = type == "mushroom" ? 0 : -.021; double[] At(double x, double y, double z) => new[] { x * k, y * k + up, z * k };
                    s.Stick(new[] { At(0, .003, 0), At(.001, .016, 0), At(.002, .036, .001), At(.001, .056, .001), At(0, .074, 0) }, new[] { .019 * k, .027 * k, .0225 * k, .018 * k, .0185 * k }, cream, q => .72 + .3 * q, type == "mushroom" ? 10 : 7);
                    Top(s, new Cap { R = .051 * k, H = .038 * k, Y = .071 * k + up, Bell = .82, In = .1, Deep = .003 * k, Top = new[] { .15, .055, .012 }, Mid = new[] { .27, .105, .024 }, Rim = new[] { .47, .24, .075 }, Under = sponge, Gill = sponge, Sides = type == "mushroom" ? 18 : 10, Rings = type == "mushroom" ? 7 : 4 }); return true;
                }
                case "fly_agaric":
                {
                    double[] white = { .9, .87, .8 }; s.Stick(new[] { new[] { 0, .003, 0 }, new[] { 0, .012, 0 }, new[] { .001, .026, 0 }, new[] { .002, .052, .001 }, new[] { 0, .084, 0 } }, new[] { .017, .0215, .0145, .012, .0115 }, white, q => .74 + .28 * q, 10);
                    // the skirt
                    int from = s.Count, first = tri.Count; const int SKIRT = 14; for (int r = 0; r < 2; r++) for (int i = 0; i < SKIRT; i++) { double w = 2 * Math.PI * i / SKIRT, far = r == 0 ? .0115 : .0215 + .0015 * (i % 2); s.Corner(new[] { .001 + Math.Cos(w) * far, r == 0 ? .0665 : .0565 - .0012 * (i % 2), Math.Sin(w) * far }, new[] { Math.Cos(w), 1.4, Math.Sin(w) }, white, r == 0 ? .82 : 1.05); }
                    for (int i = 0; i < SKIRT; i++) { int o = (i + 1) % SKIRT; s.Face(from + i, from + SKIRT + i, from + SKIRT + o); s.Face(from + i, from + SKIRT + o, from + o); }
                    var cap = new Cap { R = .053, H = .034, Y = .079, Bell = .9, In = .07, Deep = .006, Top = new[] { .60, .018, .01 }, Mid = new[] { .72, .03, .014 }, Rim = new[] { .80, .10, .03 }, Under = new[] { .83, .79, .7 }, Gill = new[] { .6, .56, .48 }, Sides = 24, Rings = 7 }; Top(s, cap);
                    int n = 0; foreach (var (t, many) in new[] { (.12, 1), (.42, 5), (.66, 8), (.86, 10) }) for (int i = 0; i < many; i++) { n++; Flake(s, cap, t + .07 * (Sculpt.Dice(n, 3) - .5), 2 * Math.PI * (i + .7 * Sculpt.Dice(n, 1)) / many + t * 5, .0072 - .0036 * t + .0014 * Sculpt.Dice(n, 2)); } return true;
                }
                case "glm_stem": s.Stick(new[] { new[] { .004, .001, -.002 }, new[] { .0055, .02, -.0025 }, new[] { .003, .045, -.001 }, new[] { 0, .07, 0 } }, new[] { .0115, .0085, .0068, .0072 }, new[] { .62, .82, .66 }, q => .5 + .6 * q, 7); return true;
                case "glm_cap": Top(s, Glowing); foreach (var (t, w, r) in new[] { (.3, .4, .0042), (.46, 2.3, .0048), (.42, 4.5, .0044), (.7, 1.4, .0036), (.72, 3.4, .004), (.68, 5.6, .0034) }) Flake(s, Glowing, t, w, r, new[] { .66, .98, .84 }); return true;
            }
            return false;
        }
        static readonly Cap Glowing = new Cap { R = .0365, H = .036, Y = .0665, Bell = 1.35, In = .06, Deep = .007, Top = new[] { .035, .30, .25 }, Mid = new[] { .11, .52, .41 }, Rim = new[] { .62, .95, .80 }, Under = new[] { .55, .98, .76 }, Gill = new[] { .25, .72, .52 }, Sides = 16, Rings = 6 };

        // a place on the cap: t from its tip (0) to its rim (1), w round about; n: its light
        static double[] On(Cap c, double t, double w, double[] n)
        {
            double[] P(double u) { double a = u * Math.PI / 2, r = Math.Pow(Math.Sin(a), c.Bell) * (1 + .018 * Math.Sin(3 * w + 1) * u + .012 * Math.Sin(5 * w) * u), y = Math.Cos(a); return new[] { c.R * r, c.Y + c.H * y }; }
            var p = P(t); double t0 = Math.Max(1e-3, t - .02), t1 = t0 + .04; double[] a0 = P(t0), a1 = P(t1); double dr = a1[0] - a0[0], dy = a1[1] - a0[1]; if (n != null) { n[0] = -dy * Math.Cos(w); n[1] = dr; n[2] = -dy * Math.Sin(w); if (t < 1e-6) { n[0] = n[2] = 0; n[1] = 1; } }
            return new[] { p[0] * Math.Cos(w), p[1], p[0] * Math.Sin(w) };
        }
        static double[] Mix(double[] a, double[] b, double t) { t = Math.Max(0, Math.Min(1, t)); return new[] { a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t }; }
        static void Top(Sculpt s, Cap c)
        {
            var n = new double[3]; int tip = s.Corner(On(c, 0, 0, n), new double[] { 0, 1, 0 }, c.Top), from = s.Count;
            for (int r = 1; r <= c.Rings; r++) for (int i = 0; i < c.Sides; i++) { double t = r / (double)c.Rings, w = 2 * Math.PI * i / c.Sides; var p = On(c, t, w, n); s.Corner(p, n, t < .55 ? Mix(c.Top, c.Mid, t / .55) : Mix(c.Mid, c.Rim, (t - .55) / .45 * ((t - .55) / .45))); }
            for (int i = 0; i < c.Sides; i++) { int o = (i + 1) % c.Sides; s.Face(tip, from + i, from + o); for (int r = 0; r + 1 < c.Rings; r++) { int a = from + r * c.Sides; s.Face(a + i, a + c.Sides + i, a + c.Sides + o); s.Face(a + i, a + c.Sides + o, a + o); } }
            // under it: the rim turns in, then the gills run up to the stem, every other one darker
            int under = s.Count; for (int r = 0; r < 3; r++) for (int i = 0; i < c.Sides; i++)
            {
                double w = 2 * Math.PI * i / c.Sides; var p = On(c, 1, w, null); double k = r == 0 ? 1 : r == 1 ? 1 - c.In : .3, y = r == 0 ? 0 : r == 1 ? -c.R * .045 : c.Deep; s.Corner(new[] { p[0] * k, p[1] + y, p[2] * k }, r == 0 ? new[] { p[0] / c.R, -.4, p[2] / c.R } : new[] { -.25 * p[0] / c.R, -1, -.25 * p[2] / c.R }, r == 0 ? c.Rim : i % 2 == 0 ? c.Under : c.Gill, r == 2 ? .62 : 1);
            }
            for (int i = 0; i < c.Sides; i++) { int o = (i + 1) % c.Sides; for (int r = 0; r < 2; r++) { int a = under + r * c.Sides; s.Face(a + i, a + c.Sides + i, a + c.Sides + o); s.Face(a + i, a + c.Sides + o, a + o); } }
        }

        // a flake on the cap: flat, five-sided, not quite even
        static void Flake(Sculpt s, Cap c, double t, double w, double r, double[] col = null)
        {
            const int N = 6; col = col ?? new[] { .93, .9, .82 }; double[] n = new double[3], m = On(c, t, w, n); double l = Math.Sqrt(Rounding.Dot(n, n)); for (int i = 0; i < 3; i++) n[i] /= l; double[] a = { -Math.Sin(w), 0, Math.Cos(w) }, b = Rounding.Cross(n, a); int mid = s.Corner(new[] { m[0] + n[0] * r * .3, m[1] + n[1] * r * .3, m[2] + n[2] * r * .3 }, n, col), from = s.Count;
            for (int k = 0; k < 2; k++) for (int i = 0; i < N; i++) { double q = 2 * Math.PI * i / N, f = r * (.82 + .36 * Sculpt.Dice(t * 31 + i, w)) * (k == 0 ? .8 : 1), x = Math.Cos(q) * f, y = Math.Sin(q) * f, up = k == 0 ? r * .22 : -r * .3; s.Corner(new[] { m[0] + a[0] * x + b[0] * y + n[0] * up, m[1] + a[1] * x + b[1] * y + n[1] * up, m[2] + a[2] * x + b[2] * y + n[2] * up }, new[] { n[0] + (a[0] * x + b[0] * y) / f * (k == 0 ? .3 : 1), n[1] + (a[1] * x + b[1] * y) / f * (k == 0 ? .3 : 1), n[2] + (a[2] * x + b[2] * y) / f * (k == 0 ? .3 : 1) }, col, k == 0 ? 1 : .8); }
            for (int i = 0; i < N; i++) { int o = (i + 1) % N; s.Face(mid, from + i, from + o); s.Face(from + i, from + N + i, from + N + o); s.Face(from + i, from + N + o, from + o); }
        }
    }
}
