// Step U779: the small things of the catalogue, which the page puts together from a few boxes: the lantern, the nest boxes' round doors, the young fir, the hammock's cloth, the letter box, the children's
// tent, the vase, the soil in the beds; and what their own views draw: the sunflowers with leaves and two rows of petals, the four ponies of the merry-go-round under a striped canopy, the pinwheel of
// folded paper, the cock on the weather vane. In the model's own space (y up, z toward the front), each as large as before and in its old colours.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Trinkets
    {
        static double[] C(params double[] c) => c;
        static readonly double[] CREAM = { .92, .82, .62 }, RED = { .66, .07, .05 }, GOLD = { .92, .62, .16 }, IRON = { .05, .08, .10 }, SOIL = { .125, .062, .028 }, LEAF = { .11, .36, .07 }, DARK = { .035, .018, .010 }, WOOD = { .22, .12, .055 };

        static readonly HashSet<string> TYPES = new HashSet<string> { "dec_11", "dec_19", "dec_21", "dec_24", "dec_29", "dec_30", "dec_37", "dec_39", "dec_40", "dec_42", "dec_43", "dec_44", "dec_49", "dec_55", "dec_61", "rs_wnd_stem", "rs_wnd_head", "rs_wnd_pin", "rs_wnd_vane", "cartop" };
        public static bool Is(string type) => TYPES.Contains(type);

        // rest: the corners that stay; false: nothing here is made anew
        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!TYPES.Contains(type)) return false; var m = new Sculpt(pos, nor, col, tri);
            foreach (var q in Sculpt.Split(p, c))
            {
                if (!Goes(type, q)) { rest.AddRange(q.At); continue; }
                if (Earth(q)) Soil(m, q.Mid(0), q.Hi[1], q.Mid(2), q.Half(0), q.Half(2), q.Mid(2) * 3 + q.Half(0));
                else if (type == "dec_19" || type == "dec_39") Hole(m, q);
            }
            switch (type)
            {
                case "dec_11": Lantern(m); break;
                case "dec_21": Vase(m); break;
                case "dec_24": RoseArch(m); break;
                case "dec_29": Haystack(m); break;
                case "dec_30": Skep(m); break;
                case "dec_37": Vines(m); break;
                case "dec_42": Nest(m); break;
                case "dec_43": Ornaments.Put(m, s => Firs.Make("fir", false, s.Pos, s.Nor, s.Col, s.Tri), C(0, 0, 0), .365); break;
                case "dec_44": Hammock(m); break;
                case "dec_49": Letters(m); break;
                case "dec_55": Barrow(m); break;
                case "dec_61": Tent(m); break;
                case "rs_wnd_stem": Stalk(m); break;
                case "rs_wnd_head": Sunflower(m); break;
                case "rs_wnd_pin": Herds.Whirligig(m); break;                                               // step U1036
                case "rs_wnd_vane": Cock(m); break;
                case "cartop": MerryGoRound(m); break;
            }
            return rest.Count < p.Count / 3;
        }

        static bool Earth(Sculpt.Part q) => q.Faces == 12 && q.Half(1) < .016 && q.Col[0] < .16 && q.Col[1] < .075 && q.Half(0) > .12 && q.Half(2) > .09;

        // the parts that give way
        static bool Goes(string type, Sculpt.Part q)
        {
            if (Earth(q)) return true;
            switch (type)
            {
                case "dec_11": return q.Mid(1) > .7;
                case "dec_19": case "dec_39": return q.Col[0] < .08 && q.Half(1) < .05;                       // the dark squares of their doors
                case "dec_21": return q.Faces != 20;                                                          // its flowers are Core/Posies' and Crowns'
                case "dec_29": return q.Half(1) < .39;                                                        // all but the pole
                case "dec_30": return q.Mid(1) > .24 || q.Mid(1) < .06;                                       // the stand stays
                case "dec_37": return q.Faces == 12 && q.Half(1) < .01;
                case "dec_24": case "dec_42": case "dec_43": return true;
                case "dec_44": return Math.Abs(q.Mid(0)) < .40;
                case "dec_49": return q.Mid(1) > .5;
                case "dec_55": return q.Faces == 40 || q.Half(2) > .15 && q.Half(0) < .02;                    // the wheel and the handles
                case "dec_61": return q.Mid(1) < .5 || q.Mid(1) > .9;
                case "rs_wnd_stem": case "rs_wnd_head": case "rs_wnd_pin": return true;
                case "rs_wnd_vane": return q.Col[0] > .3;
                case "cartop": return q.Faces != 64 && q.Faces != 20;
            }
            return false;
        }

        // ---- tools
        // a thin cloth or board: a grid of points, seen from both sides; paint gives a colour and how light it is
        internal static void Sheet(Sculpt m, int nu, int nv, Func<double, double, double[]> at, Func<double, double, double[]> paint, double under = .72, int sides = 2)
        {
            for (int side = 0; side < sides; side++)
            {
                int from = m.Count; for (int u = 0; u <= nu; u++) for (int v = 0; v <= nv; v++)
                {
                    double a = u / (double)nu, b = v / (double)nv; const double E = .01; var g = Rounding.Cross(Sculpt.Less(at(Math.Min(1, a + E), b), at(Math.Max(0, a - E), b)), Sculpt.Less(at(a, Math.Min(1, b + E)), at(a, Math.Max(0, b - E)))); double turn = side == 0 ? 1 : -1; g = Sculpt.Unit(g);
                    var o = at(a, b); m.Corner(C(o[0] + g[0] * turn * .0012, o[1] + g[1] * turn * .0012, o[2] + g[2] * turn * .0012), C(g[0] * turn, g[1] * turn, g[2] * turn), paint(a, b), side == 0 ? 1 : under);
                }
                for (int u = 0; u < nu; u++) for (int v = 0; v < nv; v++) { int a = from + u * (nv + 1) + v; m.Face(a, a + 1, a + nv + 1); m.Face(a + 1, a + nv + 2, a + nv + 1); }
            }
        }
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);
        static double[] Lit(double[] c, double k) => C(c[0] * k, c[1] * k, c[2] * k);

        // a leaf or a petal from its foot along d, its face toward g: broad in the middle (at `where`), pointed, bent over by `bow`
        static void Petal(Sculpt m, double[] foot, double[] d, double[] g, double size, double wide, double bow, double[] low, double[] high, double where = .55, double groove = .25, int nu = 4)
        {
            d = Sculpt.Unit(d); double q = Rounding.Dot(g, d); g = Sculpt.Unit(C(g[0] - d[0] * q, g[1] - d[1] * q, g[2] - d[2] * q)); var s = Rounding.Cross(d, g);
            Sheet(m, nu, 2, (u, v) => { double w = (v * 2 - 1), f = u < where ? Math.Sin(Math.PI / 2 * (.22 + .78 * u / where)) : Math.Cos(Math.PI / 2 * Math.Pow((u - where) / (1 - where), 1.3)), x = w * wide * Math.Max(.03, f), y = Math.Abs(w) * groove * wide * f - bow * u * u * size; return C(foot[0] + d[0] * u * size + s[0] * x + g[0] * y, foot[1] + d[1] * u * size + s[1] * x + g[1] * y, foot[2] + d[2] * u * size + s[2] * x + g[2] * y); },
                (u, v) => Lit(Mix(low, high, u), Math.Abs(v - .5) < .1 ? .84 : 1.04));
        }

        // ---- the things
        // earth in a bed: furrows and clods, lower at the edge
        static void Soil(Sculpt m, double x, double y, double z, double wide, double deep, double seed)
        {
            const int N = 9, K = 8; int from = m.Count, first = m.Tri.Count; for (int u = 0; u <= N; u++) for (int v = 0; v <= K; v++) { bool rim = u == 0 || v == 0 || u == N || v == K; double r = Sculpt.Dice(u * 5 + v, seed + v), h = rim ? -.012 : .004 + .016 * r + .010 * Math.Cos(u * Math.PI); m.Corner(C(x + (u * 2.0 / N - 1) * wide + (rim ? 0 : (Sculpt.Dice(u, v + seed) - .5) * wide * .1), y + h, z + (v * 2.0 / K - 1) * deep + (rim ? 0 : (Sculpt.Dice(v, u + seed) - .5) * deep * .1)), C(0, 1, 0), SOIL, rim ? .75 : .82 + .55 * r); }
            for (int u = 0; u < N; u++) for (int v = 0; v < K; v++) { int a = from + u * (K + 1) + v; m.Face(a, a + 1, a + K + 1); m.Face(a + 1, a + K + 2, a + K + 1); } m.Light(from, first);
        }

        // the round door of a nest box in its wooden ring, on whichever wall the page has its square
        static void Hole(Sculpt m, Sculpt.Part q)
        {
            int i = q.Half(0) < q.Half(2) ? 0 : 2; double s = q.Mid(i) < 0 ? -1 : 1, r = Math.Min(.038, q.Half(1) * 1.05); var d = C(i == 0 ? s : 0, 0, i == 2 ? s : 0); var o = C(q.Mid(0), q.Mid(1), q.Mid(2)); o[i] -= s * q.Half(i); Fittings.Drum(m, o, d, q.Half(i) * 2 + .004, r * 1.28, r * 1.18, WOOD, 14, WOOD); o[i] += s * (q.Half(i) * 2 + .0052); Fittings.Drum(m, o, d, .001, r, r, DARK, 14, DARK);
        }

        static void Lantern(Sculpt m)
        {
            // foot, four warm panes between iron bars, a roof with a knob and a ring to carry it
            void Square(double[] rim, double[] c) { int n = rim.Length / 2; for (int k = 0; k < 4; k++) for (int u = 0; u + 1 < n; u++) { double w0 = Math.PI / 4 + Math.PI / 2 * k, w1 = w0 + Math.PI / 2, mid = w0 + Math.PI / 4, dr = rim[u * 2 + 2] - rim[u * 2], dy = rim[u * 2 + 3] - rim[u * 2 + 1]; var g = C(Math.Cos(mid) * dy, -dr * .7071, Math.Sin(mid) * dy); double L(int e) => .85 + .25 * e / n; int a = m.Corner(C(Math.Cos(w0) * rim[u * 2], rim[u * 2 + 1], Math.Sin(w0) * rim[u * 2]), g, c, L(u)); m.Corner(C(Math.Cos(w1) * rim[u * 2], rim[u * 2 + 1], Math.Sin(w1) * rim[u * 2]), g, c, L(u)); m.Corner(C(Math.Cos(w0) * rim[u * 2 + 2], rim[u * 2 + 3], Math.Sin(w0) * rim[u * 2 + 2]), g, c, L(u + 1)); m.Corner(C(Math.Cos(w1) * rim[u * 2 + 2], rim[u * 2 + 3], Math.Sin(w1) * rim[u * 2 + 2]), g, c, L(u + 1)); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
            Square(C(.055, .765, .135, .785, .135, .800, .112, .806, 0, .806), IRON); Square(C(.128, .958, .162, .966, .162, .974, .118, 1.000, .072, 1.045, .040, 1.075, .040, 1.090, 0, 1.090), IRON);
            // the panes: brightest where the flame is
            for (int k = 0; k < 4; k++) { double w = Math.PI / 2 * k, co = Math.Cos(w), si = Math.Sin(w); int from = m.Count; for (int u = 0; u <= 4; u++) for (int v = 0; v <= 4; v++) { double a = u / 2.0 - 1, y = .806 + .155 * v / 4.0, r = .068 + .012 * v / 4.0, near = Math.Exp(-(a * a * 1.6 + Math.Pow((y - .868) / .050, 2))); m.Corner(C(co * r - si * a * r, y, si * r + co * a * r), C(co, 0, si), Mix(C(.95, .60, .16), C(1, .95, .70), near), .92 + .1 * near); } for (int u = 0; u < 4; u++) for (int v = 0; v < 4; v++) { int a = from + u * 5 + v; m.Face(a, a + 1, a + 5); m.Face(a + 1, a + 6, a + 5); } }
            for (int k = 0; k < 4; k++) { double w = Math.PI / 4 + Math.PI / 2 * k, co = Math.Cos(w), si = Math.Sin(w); Ornaments.Bar(m, C(co * .098, .800, si * .098), C(co * .115, .966, si * .115), .008, IRON, 5); double w1 = w + Math.PI / 2; Ornaments.Bar(m, C(co * .108, .915, si * .108), C(Math.Cos(w1) * .108, .915, Math.Sin(w1) * .108), .0045, IRON, 4); }
            Fittings.Ball(m, C(0, 1.096, 0), .017, IRON, 8, 5); var ring = new double[13][]; for (int k = 0; k < 13; k++) { double w = 2 * Math.PI * k / 12; ring[k] = C(Math.Cos(w) * .024, 1.134 + Math.Sin(w) * .024, 0); } var thin = new double[13]; for (int k = 0; k < 13; k++) thin[k] = .0045; m.Stick(ring, thin, IRON, t => 1.3, 4);
        }

        static void Vase(Sculpt m)
        {
            double[] blue = { .06, .20, .54 }, white = { .88, .86, .80 }; Ornaments.Lathe(m, 0, 0, C(.098, 0, .102, .014, .088, .030, .096, .055, .126, .105, .154, .165), blue, 20, .16); Ornaments.Lathe(m, 0, 0, C(.154, .165, .166, .205, .168, .245), white, 20, .10); Ornaments.Lathe(m, 0, 0, C(.168, .245, .160, .290, .134, .345, .112, .385, .108, .410), blue, 20, .16); Ornaments.Lathe(m, 0, 0, C(.108, .410, .118, .432, .134, .446, .136, .452, .126, .452, .104, .430, .098, .400), white, 20, .10); Ornaments.Disc(m, C(0, .418, 0), .104, SOIL, null, 14);
            // small blue leaves on the white band
            for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 9, co = Math.Cos(w), si = Math.Sin(w); foreach (int s in new[] { -1, 1 }) Petal(m, C(co * .170, .205, si * .170), C(-si * s * .7, 1, co * s * .7), C(co, 0, si), .038, .008, 0, blue, blue, .5, 0, 2); }
            Ornaments.Hoop(m, C(0, .453, 0), .118, .134, C(.80, .58, .18), 18);
        }

        // step U782: an arch of two painted hoops with rungs between them, and a climbing rose up both its sides
        static void RoseArch(Sculpt m)
        {
            const double FOOT = .60, R = .305; double[] paint = { .86, .78, .62 }, leaf = { .10, .36, .065 }; double all = 2 * FOOT + Math.PI * R;
            // the way over the arch: 0 at the left foot, 1 at the right one; out: from the middle of the arch
            double[] On(double q, double z, out double[] along, out double[] outer)
            {
                double d = q * all; if (d < FOOT) { along = C(0, 1, 0); outer = C(-1, 0, 0); return C(-R, d, z); } if (d > all - FOOT) { along = C(0, -1, 0); outer = C(1, 0, 0); return C(R, all - d, z); }
                double w = Math.PI - (d - FOOT) / R; along = C(Math.Sin(w), -Math.Cos(w), 0); outer = C(Math.Cos(w), Math.Sin(w), 0); return C(Math.Cos(w) * R, FOOT + Math.Sin(w) * R, z);
            }
            const double DEEP = .062; foreach (int s in new[] { -1, 1 }) { var line = new double[15][]; var thick = new double[15]; for (int k = 0; k < 15; k++) { double q = k == 0 ? 0 : k == 14 ? 1 : (FOOT + (k - 1) / 12.0 * Math.PI * R) / all; line[k] = On(q, s * DEEP, out _, out _); thick[k] = .0105; } m.Stick(line, thick, paint, t => 1, 6); }
            for (int k = 0; k < 15; k++) { double q = .04 + .92 * k / 14.0; Ornaments.Bar(m, On(q, -DEEP, out _, out _), On(q, DEEP, out _, out _), .0060, paint, 5); }
            // two stems that wind about the rungs, leaves on both sides of them, thicker overhead
            foreach (int s in new[] { 0, 1 }) { var line = new double[16][]; var thick = new double[16]; for (int k = 0; k < 16; k++) { double u = k / 15.0, q = .60 * u; var p = On(s == 0 ? q : 1 - q, .045 * Math.Sin(k * 1.35 + s), out _, out var o); double off = .016 * Math.Cos(k * 1.9 + s); line[k] = C(p[0] + o[0] * off, p[1] + o[1] * off, p[2]); thick[k] = .0095 * (1 - .6 * u); } m.Stick(line, thick, C(.20, .13, .05), t => .9 + .3 * t, 5); }
            for (int k = 0; k < 330; k++)
            {
                double q = Sculpt.Dice(k, 301); if (Math.Abs(q - .5) > .28 && Sculpt.Dice(k, 302) < .42) continue; double w = 2 * Math.PI * Sculpt.Dice(k, 303); var p = On(q, 0, out var a, out var o); double co = Math.Cos(w), si = Math.Sin(w); var g = C(o[0] * co, o[1] * co, si); double far = .012 + .022 * Sculpt.Dice(k, 304), slip = 1.4 * (Sculpt.Dice(k, 305) - .5);
                var foot = C(p[0] + g[0] * far, Math.Max(.03, p[1] + g[1] * far), p[2] + g[2] * (far + .045)); Crowns.Blade(m, foot, Sculpt.Unit(C(g[0] * .7 + a[0] * slip, g[1] * .7 + a[1] * slip - .25, g[2] * .7 + .001)), g, .056 + .026 * Sculpt.Dice(k, 306), leaf, .75 + .55 * Sculpt.Dice(k, 307));
            }
            double[][] rose = { C(.89, .25, .43), C(.98, .50, .20), C(.96, .52, .60), C(.74, .07, .12) };
            for (int k = 0; k < 20; k++) { double q = .07 + .86 * (k + .6 * Sculpt.Dice(k, 311)) / 20; double w = (k & 1) * Math.PI + 1.15 * (Sculpt.Dice(k, 312) - .5) + (k % 3 == 0 ? .8 : -.5); var p = On(q, 0, out _, out var o); var g = Sculpt.Unit(C(o[0] * Math.Sin(w) * .8, o[1] * Math.Sin(w) * .8 + .1, Math.Cos(w))); Rose(m, C(p[0] + g[0] * .052, p[1] + g[1] * .052, p[2] + g[2] * .085), g, .031 + .010 * Sculpt.Dice(k, 313), rose[(int)(Sculpt.Dice(k, 314) * 3.99)]); }
        }
        // a full rose that looks along g: a cup, darker in its heart, and five outer petals
        static void Rose(Sculpt m, double[] at, double[] g, double r, double[] c)
        {
            const int S = 8; var s = Sculpt.Unit(Rounding.Cross(g, Math.Abs(g[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var t = Rounding.Cross(s, g); double[] Way(double w) => C(s[0] * Math.Cos(w) + t[0] * Math.Sin(w), s[1] * Math.Cos(w) + t[1] * Math.Sin(w), s[2] * Math.Cos(w) + t[2] * Math.Sin(w)); double[] R = { .30, .74, .66, .40, .34 }, H = { -.40, .02, .50, .42, .56 }, L = { .70, .95, 1.10, .62, .95 }; int from = m.Count;
            for (int u = 0; u < 5; u++) for (int k = 0; k < S; k++) { var d = Way(2 * Math.PI * (k + .5 * (u & 1)) / S); double up = u < 2 ? .1 : u == 3 ? 1.5 : .8; m.Corner(C(at[0] + (d[0] * R[u] + g[0] * H[u]) * r, at[1] + (d[1] * R[u] + g[1] * H[u]) * r, at[2] + (d[2] * R[u] + g[2] * H[u]) * r), C(d[0] + g[0] * up, d[1] + g[1] * up, d[2] + g[2] * up), c, L[u] * ((k & 1) == 0 ? 1.03 : .93)); }
            for (int u = 0; u < 4; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } int mid = m.Corner(C(at[0] + g[0] * r * .50, at[1] + g[1] * r * .50, at[2] + g[2] * r * .50), g, c, .60); for (int k = 0; k < S; k++) m.Face(from + 4 * S + k, from + 4 * S + (k + 1) % S, mid);
            for (int k = 0; k < 5; k++) { var d = Way(2 * Math.PI * k / 5 + .3); Crowns.Blade(m, C(at[0] - g[0] * r * .15, at[1] - g[1] * r * .15, at[2] - g[2] * r * .15), Sculpt.Unit(C(d[0] + g[0] * .28, d[1] + g[1] * .28, d[2] + g[2] * .28)), g, r * 1.35, c, .98 + .1 * (k & 1)); }
        }

        // step U782: the storks' nest: an old cart wheel on the pole, on it a heap of twigs laid round and round, soft with hay inside
        static void Nest(Sculpt m)
        {
            m.Stick(new[] { C(0, -.02, 0), C(.006, .5, .004), C(-.004, .95, 0), C(0, 1.30, 0) }, new[] { .044, .039, .036, .034 }, WOOD, t => 1.15 + .35 * t, 8); for (int k = 0; k < 4; k++) { double w = Math.PI * k / 2 + .4, co = Math.Cos(w), si = Math.Sin(w); Ornaments.Bar(m, C(co * .02, 1.12, si * .02), C(co * .155, 1.262, si * .155), .0125, WOOD, 5); Ornaments.Bar(m, C(0, 1.268, 0), C(co * .172, 1.268, si * .172), .011, WOOD, 5); }
            var ring = new List<double[]>(); var wide = new double[17]; for (int k = 0; k <= 16; k++) { double w = 2 * Math.PI * k / 16; ring.Add(C(Math.Cos(w) * .175, 1.268, Math.Sin(w) * .175)); wide[k] = .014; } m.Stick(ring, wide, WOOD, t => 1.5, 6);
            double[] twig = { .30, .19, .10 }; Ornaments.Lathe(m, 0, 0, C(.150, 1.275, .205, 1.30, .232, 1.345, .226, 1.392, .190, 1.402, .165, 1.388, .10, 1.380, .001, 1.378), Lit(twig, .55), 14);
            for (int k = 0; k < 150; k++)
            {
                double t = Sculpt.Dice(k, 401), w = 2 * Math.PI * Sculpt.Dice(k, 402), y = 1.282 + .135 * t, r = .168 + .075 * Math.Sin(Math.PI * Math.Min(1, .25 + t * .75)) + .014 * Sculpt.Dice(k, 403), l = .055 + .055 * Sculpt.Dice(k, 404), up = .55 * (Sculpt.Dice(k, 405) - .5), away = .50 * (Sculpt.Dice(k, 406) - .35), co = Math.Cos(w), si = Math.Sin(w); var d = Sculpt.Unit(C(-si + co * away, up, co + si * away));
                Twig(m, C(co * r - d[0] * l, y - d[1] * l, si * r - d[2] * l), C(co * r + d[0] * l, y + d[1] * l, si * r + d[2] * l), .0062, twig, .70 + .75 * Sculpt.Dice(k, 407));
            }
            for (int k = 0; k < 34; k++) { double w = 2 * Math.PI * Sculpt.Dice(k, 411), r = .15 * Math.Sqrt(Sculpt.Dice(k, 412)), a = 6.3 * Sculpt.Dice(k, 413); Wisp(m, C(Math.Cos(w) * r, 1.388 + .008 * Sculpt.Dice(k, 414), Math.Sin(w) * r), C(Math.Cos(a), .10, Math.Sin(a)), C(0, 1, 0), .075, .008, HAY, .75 + .35 * Sculpt.Dice(k, 415)); }
        }
        // three narrow sides, open at the ends, thinner toward b
        static void Twig(Sculpt m, double[] a, double[] b, double r, double[] c, double light)
        {
            var d = Sculpt.Unit(Sculpt.Less(b, a)); var s = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var u = Rounding.Cross(s, d); int from = m.Count;
            for (int e = 0; e < 2; e++) for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3 + .5, co = Math.Cos(w), si = Math.Sin(w), q = e == 0 ? r : r * .5; var g = C(s[0] * co + u[0] * si, s[1] * co + u[1] * si, s[2] * co + u[2] * si); var p = e == 0 ? a : b; m.Corner(C(p[0] + g[0] * q, p[1] + g[1] * q, p[2] + g[2] * q), g, c, light); }
            for (int k = 0; k < 3; k++) { int n = (k + 1) % 3; m.Face(from + k, from + n, from + 3 + k); m.Face(from + n, from + 3 + n, from + 3 + k); }
        }

        // step U781: hay thrown up round a pole: broad below, combed down by the rake, a tuft where the pole comes out; before it were three balls
        static readonly double[] HAY = { .74, .50, .11 }, OLD = { .50, .31, .055 };
        internal static void Haystack(Sculpt m)
        {
            double[] R = { .285, .312, .318, .300, .262, .212, .158, .104, .056, .022 }, Y = { -.01, .045, .12, .20, .285, .37, .445, .51, .565, .61 }; const int S = 34; int from = m.Count, first = m.Tri.Count;
            double Wide(int u, int k) => R[u] * (1 + .035 * Math.Sin(2 * Math.PI * k / S * 3 + 1.3) + .06 * (Sculpt.Dice(k % S, u + 3) - .5));
            for (int u = 0; u < R.Length; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S; m.Corner(C(Math.Cos(w) * Wide(u, k), Y[u], Math.Sin(w) * Wide(u, k)), C(Math.Cos(w), .5, Math.Sin(w)), Mix(OLD, HAY, .25 + .55 * u / (R.Length - 1.0)), .62 + .42 * Sculpt.Dice(k * 3, 7) + .12 * Sculpt.Dice(k, u * .31)); }
            for (int u = 0; u + 1 < R.Length; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            m.Light(from, first);
            // the stalks that hang down its sides, row over row
            for (int row = 0; row < 12; row++)
            {
                double t = row / 11.0, y = .13 + t * .46; int n = (int)(46 - 34 * t); for (int k = 0; k < n; k++)
                {
                    double w = 2 * Math.PI * (k + .5 * (row & 1) + .9 * Sculpt.Dice(k, row)) / n, high = y + .05 * (Sculpt.Dice(k, row + 40) - .5); int u = 0; while (u + 2 < Y.Length && Y[u + 1] < high) u++; double f = Math.Max(0, Math.Min(1, (high - Y[u]) / (Y[u + 1] - Y[u]))), r = R[u] + (R[u + 1] - R[u]) * f, dr = R[u] - R[u + 1], dy = Y[u + 1] - Y[u], l = Math.Sqrt(dr * dr + dy * dy), co = Math.Cos(w), si = Math.Sin(w), side = .9 * (Sculpt.Dice(k, row + 80) - .5);
                    Wisp(m, C(co * (r + .006), high, si * (r + .006)), C(co * (dr / l + .13) - si * side, -dy / l, si * (dr / l + .13) + co * side), C(co * dy / l, dr / l + .2, si * dy / l), .10 + .06 * Sculpt.Dice(k, row + 120), .0085, HAY, .72 + .55 * Sculpt.Dice(k, row + 160));
                }
            }
            for (int k = 0; k < 14; k++) { double w = 2 * Math.PI * k / 14, up = .1 + .9 * Sculpt.Dice(k, 9); Wisp(m, C(Math.Cos(w) * .010, .595, Math.Sin(w) * .010), C(Math.Cos(w), up, Math.Sin(w)), C(Math.Cos(w) * -up, 1, Math.Sin(w) * -up), .085, .009, HAY, .9 + .3 * Sculpt.Dice(k, 5)); }
            // what fell from the fork
            for (int k = 0; k < 26; k++) { double w = 2 * Math.PI * Sculpt.Dice(k, 200), r = .30 + .075 * Sculpt.Dice(k, 201), a = 6.3 * Sculpt.Dice(k, 202); Wisp(m, C(Math.Cos(w) * r, .012, Math.Sin(w) * r), C(Math.Cos(a), .05, Math.Sin(a)), C(0, 1, 0), .075, .007, HAY, .85 + .3 * Sculpt.Dice(k, 203)); }
        }
        // one stalk from its foot along d, seen from the side g points to
        static void Wisp(Sculpt m, double[] foot, double[] d, double[] g, double size, double wide, double[] c, double light)
        {
            d = Sculpt.Unit(d); var s = Sculpt.Unit(Rounding.Cross(d, g)); g = Rounding.Cross(s, d); int a = m.Corner(C(foot[0] - s[0] * wide * .6, foot[1] - s[1] * wide * .6, foot[2] - s[2] * wide * .6), g, c, light * .75), b = m.Corner(C(foot[0] + s[0] * wide * .6, foot[1] + s[1] * wide * .6, foot[2] + s[2] * wide * .6), g, c, light * .75);
            double[] mid = { foot[0] + d[0] * size * .55 + g[0] * size * .05, foot[1] + d[1] * size * .55 + g[1] * size * .05, foot[2] + d[2] * size * .55 + g[2] * size * .05 }; int p = m.Corner(C(mid[0] - s[0] * wide, mid[1] - s[1] * wide, mid[2] - s[2] * wide), g, c, light), q = m.Corner(C(mid[0] + s[0] * wide, mid[1] + s[1] * wide, mid[2] + s[2] * wide), g, c, light), e = m.Corner(C(foot[0] + d[0] * size, foot[1] + d[1] * size, foot[2] + d[2] * size), g, c, light * 1.1);
            m.Face(a, b, p); m.Face(b, q, p); m.Face(p, q, e);
        }

        // a hive of straw rope laid in coils, with a round door over a little step, a loop to lift it by, and a flower at two of its feet
        static void Skep(Sculpt m)
        {
            const int COILS = 9, S = 16; double y0 = .232, step = .0355; double[] rope = { .70, .43, .10 }; double Wide(double t) => .178 * Math.Pow(Math.Max(0, 1 - Math.Pow(t, 2.7)), .5); int from = m.Count, first = m.Tri.Count, rows = 0;
            for (int u = 0; u < COILS; u++) for (int e = 0; e < 3; e++)
            {
                double r = Wide(Math.Min(.985, (u + e / 3.0) / COILS)) + (e == 0 ? -.004 : .009), y = y0 + (u + e / 3.0) * step; rows++;
                for (int k = 0; k < S; k++) { double w = 2 * Math.PI * (k + u * .5) / S; m.Corner(C(Math.Cos(w) * r, y, Math.Sin(w) * r), C(Math.Cos(w), .3, Math.Sin(w)), rope, e == 0 ? .58 : (k & 1) == 0 ? 1.10 : .92); }
            }
            for (int u = 0; u + 1 < rows; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            int top = m.Corner(C(0, y0 + COILS * step + .004, 0), C(0, 1, 0), rope, 1.1); for (int k = 0; k < S; k++) m.Face(from + (rows - 1) * S + k, from + (rows - 1) * S + (k + 1) % S, top); m.Light(from, first);
            double up = y0 + COILS * step - .004; m.Stick(new[] { C(-.034, up - .012, 0), C(-.031, up + .022, 0), C(0, up + .044, 0), C(.031, up + .022, 0), C(.034, up - .012, 0) }, new[] { .010, .009, .009, .009, .010 }, rope, t => .9 + .2 * t, 6);
            Fittings.Drum(m, C(0, .278, .165), C(0, .1, 1), .030, .040, .036, rope, 14, rope); Fittings.Drum(m, C(0, .278, .194), C(0, .1, 1), .003, .026, .026, DARK, 14, DARK); m.Stick(new[] { C(-.045, .236, .205), C(.045, .236, .205) }, new[] { .012, .012 }, WOOD, t => 1.25, 6);
            Bloom(m, .24, .16, C(.90, .30, .48), 1); Bloom(m, -.22, .20, C(.98, .66, .14), 2);
        }
        static void Bloom(Sculpt m, double x, double z, double[] c, double seed)
        {
            double[] foot = { x, 0, z }, head = { x + .012, .085, z + .012 }, up = Sculpt.Unit(C(.25, .9, .35)), s = Sculpt.Unit(Rounding.Cross(up, C(1, 0, 0))), q = Rounding.Cross(up, s); m.Stick(new[] { foot, C(x + .002, .045, z), head }, new[] { .006, .005, .004 }, LEAF, t => .8 + .2 * t, 5);
            for (int k = 0; k < 4; k++) { double w = 1.571 * k + seed; Petal(m, foot, C(Math.Cos(w), .9, Math.Sin(w)), C(-Math.Cos(w), 1.1, -Math.Sin(w)), .065, .013, .5, Lit(LEAF, .8), LEAF, .55, .25, 3); }
            for (int k = 0; k < 6; k++) { double w = 2 * Math.PI * k / 6; var d = C(s[0] * Math.Cos(w) + q[0] * Math.Sin(w), s[1] * Math.Cos(w) + q[1] * Math.Sin(w), s[2] * Math.Cos(w) + q[2] * Math.Sin(w)); Petal(m, head, C(d[0] + up[0] * .35, d[1] + up[1] * .35, d[2] + up[2] * .35), up, .040, .014, .15, Lit(c, .8), c, .65, .2, 2); }
            Ornaments.Egg(m, C(head[0] + up[0] * .004, head[1] + up[1] * .004, head[2] + up[2] * .004), C(.012, .009, .012), GOLD, 8, 4);
        }

        // two long shafts from the axle to the handles, a wheel with spokes in its iron tyre, two legs to stand on
        static void Barrow(Sculpt m)
        {
            double[] hub = { 0, .076, .205 }, shaft = { .26, .145, .06 }; const double R = .074;
            var ring = new List<double[]>(); var iron = new List<double[]>(); for (int k = 0; k <= 16; k++) { double w = 2 * Math.PI * k / 16; ring.Add(C(0, hub[1] + Math.Cos(w) * (R - .013), hub[2] + Math.Sin(w) * (R - .013))); iron.Add(C(0, hub[1] + Math.Cos(w) * (R - .004), hub[2] + Math.Sin(w) * (R - .004))); }
            Wheel(ring, .0115, WOOD, 1.5); Wheel(iron, .0075, IRON, 1.6); void Wheel(List<double[]> at, double r, double[] c, double light) { var wide = new double[at.Count]; for (int k = 0; k < wide.Length; k++) wide[k] = r; m.Stick(at, wide, c, t => light, 6); }
            for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3 + .3; Ornaments.Bar(m, hub, C(0, hub[1] + Math.Cos(w) * (R - .012), hub[2] + Math.Sin(w) * (R - .012)), .0065, Lit(WOOD, 1.7), 5); }
            Fittings.Drum(m, C(-.019, hub[1], hub[2]), C(1, 0, 0), .038, .017, .017, WOOD, 10, Lit(WOOD, .7)); Ornaments.Bar(m, C(-.062, hub[1], hub[2]), C(.062, hub[1], hub[2]), .0065, IRON, 6);
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(s * .052, hub[1] - .004, hub[2] + .022), C(s * .060, .088, .14), C(s * .098, .118, -.10), C(s * .118, .146, -.27), C(s * .120, .150, -.35) }, new[] { .0125, .0135, .0135, .012, .0095 }, shaft, t => .9 + .2 * t, 6);
                Ornaments.Bar(m, C(s * .095, .125, -.085), C(s * .112, .004, -.105), .011, shaft, 6);
            }
            Ornaments.Bar(m, C(-.103, .060, -.096), C(.103, .060, -.096), .0075, shaft, 5);
        }

        static void Vines(Sculpt m)
        {
            double[][][] ways = { new[] { C(-.27, .100, -.20), C(-.17, .118, -.13), C(-.08, .104, -.07), C(.02, .116, .0), C(.13, .104, .08), C(.27, .100, .21) }, new[] { C(.26, .100, -.22), C(.15, .118, -.12), C(.09, .104, -.05), C(.0, .118, .02), C(-.10, .104, .12), C(-.24, .100, .22) } };
            foreach (var way in ways) { m.Stick(way, new[] { .004, .008, .009, .009, .008, .004 }, C(.10, .30, .06), t => 1, 6); for (int k = 1; k < 5; k++) { var o = way[k]; var curl = new double[7][]; var thin = new double[7]; for (int j = 0; j < 7; j++) { double w = j * 1.15 + k; curl[j] = C(o[0] + .030 * Math.Cos(w) * (j / 6.0) + j * .004, o[1] + .008 + j * .006, o[2] + .030 * Math.Sin(w) * (j / 6.0)); thin[j] = .0025; } m.Stick(curl, thin, C(.22, .46, .12), t => 1, 4); } }
        }

        static void Hammock(Sculpt m)
        {
            // the cloth hangs in a curve, its long edges higher than its middle; stripes along it
            double Sag(double a) => .272 + .118 * Math.Pow(Math.Abs(a), 2.4); double Wide(double a) => .135 - .035 * a * a; double[] On(double u, double v) { double a = u * 2 - 1, b = v * 2 - 1; return C(a * .335, Sag(a) + .034 * b * b, b * Wide(a)); }
            Sheet(m, 14, 10, On, (u, v) => { int k = (int)Math.Min(9, v * 10); double[] c = k == 0 || k == 9 ? CREAM : k % 3 == 1 ? RED : k % 3 == 2 ? C(.80, .16, .08) : CREAM; return Lit(c, .90 + .12 * Math.Abs(v * 2 - 1)); }, .66);
            foreach (int s in new[] { -1, 1 })
            {
                Ornaments.Bar(m, C(s * .335, Sag(1) + .034, -.103), C(s * .335, Sag(1) + .034, .103), .0085, WOOD, 7); var ring = C(s * .408, .500, 0);
                for (int k = 0; k < 7; k++) m.Stick(new[] { C(s * .336, Sag(1) + .030, (k / 3.0 - 1) * .094), C(s * .372, .447, (k / 3.0 - 1) * .044), ring }, new[] { .0032, .0032, .0032 }, C(.74, .62, .40), t => 1, 4);
                m.Stick(new[] { ring, C(s * .425, .512, .030), C(s * .450, .512, 0), C(s * .425, .512, -.030), ring }, new[] { .006, .007, .007, .007, .006 }, C(.70, .58, .36), t => 1, 5);
                for (int k = 0; k < 15; k++) { double u = .08 + .84 * k / 14.0; var o = On(u, s < 0 ? 0 : 1); m.Stick(new[] { o, C(o[0] + .003, o[1] - .030, o[2] + s * .004) }, new[] { .0035, .0022 }, CREAM, t => .92, 4); }   // the fringe
            }
            // a pillow with four corners
            { int from = m.Count, first = m.Tri.Count; const int N = 6; for (int side = 0; side < 2; side++) for (int u = 0; u <= N; u++) for (int v = 0; v <= N; v++) { double a = u * 2.0 / N - 1, b = v * 2.0 / N - 1, f = Math.Pow(Math.Max(0, (1 - a * a) * (1 - b * b)), .38), x = -.150 + a * .056 * (1 - .10 * (1 - b * b)), y = Sag(x / .335) + .030 + a * -.012 + (side == 0 ? 1 : -.7) * .024 * f, z = b * .090 * (1 - .10 * (1 - a * a)); m.Corner(C(x, y, z), C(a * .3, side == 0 ? 1 : -1, b * .3), C(.95, .92, .86), .92 + .08 * f); }
              for (int side = 0; side < 2; side++) for (int u = 0; u < N; u++) for (int v = 0; v < N; v++) { int q = from + (side * (N + 1) + u) * (N + 1) + v; m.Face(q, q + 1, q + N + 1); m.Face(q + 1, q + N + 2, q + N + 1); } m.Light(from, first); }
        }

        static void Letters(Sculpt m)
        {
            // a tin box with an arched back, along z; its little door in front with a slot, a handle and a painted letter
            double[] blue = { .07, .25, .60 }, deep = { .035, .14, .36 }; const int N = 12; double[] Rim(int k, double g) { if (k == 0) return C(-.080 - g, .498 - g); if (k == N) return C(.080 + g, .498 - g); double w = Math.PI * (1 - (k - 1) / (double)(N - 2)); return C(Math.Cos(w) * (.080 + g), .585 + Math.Sin(w) * (.074 + g)); }
            void Shell(double z0, double z1, double g, double[] c) { int from = m.Count; for (int e = 0; e < 2; e++) for (int k = 0; k <= N; k++) { var o = Rim(k, g); var way = Sculpt.Unit(C(o[0], k == 0 || k == N ? 0 : Math.Max(0, o[1] - .585), 0)); m.Corner(C(o[0], o[1], e == 0 ? z0 : z1), way, c, .86 + 1.4 * (o[1] - .5)); } for (int k = 0; k < N; k++) { m.Face(from + k, from + k + 1, from + k + N + 1); m.Face(from + k + 1, from + k + N + 2, from + k + N + 1); } }
            void Front(double z, double s, double g, double[] c, double light) { int mid = m.Corner(C(0, .57, z), C(0, 0, s), c, light); for (int k = 0; k <= N; k++) { var o = Rim(k, g); m.Corner(C(o[0], o[1], z), C(0, 0, s), c, light); } for (int k = 0; k <= N; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % (N + 1)); }
            Shell(-.120, .120, 0, blue); Shell(.104, .126, .006, deep); Shell(-.126, -.108, .006, deep); Front(-.126, -1, .006, deep, .8); Front(.126, 1, .006, deep, 1); Front(.128, 1, -.010, blue, 1.08);
            { int a = m.Corner(C(-.080, .498, -.12), C(0, -1, 0), deep); m.Corner(C(.080, .498, -.12), C(0, -1, 0), deep); m.Corner(C(-.080, .498, .12), C(0, -1, 0), deep); m.Corner(C(.080, .498, .12), C(0, -1, 0), deep); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            void Slab(double x0, double x1, double y0, double y1, double z, double[] c) { int a = m.Corner(C(x0, y0, z), C(0, 0, 1), c); m.Corner(C(x1, y0, z), C(0, 0, 1), c); m.Corner(C(x0, y1, z), C(0, 0, 1), c); m.Corner(C(x1, y1, z), C(0, 0, 1), c); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            Slab(-.052, .052, .602, .614, .1290, C(.01, .02, .04)); Slab(-.040, .040, .522, .574, .1290, C(.94, .90, .78)); void Line(double x0, double y0, double x1, double y1) => Ornaments.Bar(m, C(x0, y0, .1292), C(x1, y1, .1292), .0018, C(.45, .32, .18), 4); Line(-.038, .572, 0, .546); Line(.038, .572, 0, .546); Fittings.Ball(m, C(0, .588, .131), .006, GOLD, 7, 4);
        }

        static void Tent(Sculpt m)
        {
            // canvas over eight poles, a little hollow between them, with a zigzag and two stripes; the door's flaps are folded back
            const int P = 8; const double TOP = .635; double Out(double t, double w) { double k = (w / (2 * Math.PI) * P) % 1; if (k < 0) k += 1; return (.318 * (1 - t) + .016) * (1 - .10 * Math.Sin(Math.PI * k) * (.35 + .65 * (1 - t))); } double[] On(double t, double w, double off = 0) { double r = Out(t, w) + off; return C(Math.Sin(w) * r, t * TOP + off * .5, Math.Cos(w) * r); }
            // the door is on the front (w = 0), between two poles: an arch cut as a dark cloth, since nobody sees farther in
            double half = Math.PI / P; void Skin(double t0, double t1, double w0, double w1, int nu, int nv, double off, Func<double, double, double[]> paint) { int from = m.Count, first = m.Tri.Count; for (int u = 0; u <= nu; u++) for (int v = 0; v <= nv; v++) { double t = t0 + (t1 - t0) * u / nu, w = w0 + (w1 - w0) * v / nv; m.Corner(On(t, w, off), C(Math.Sin(w), .5, Math.Cos(w)), paint(t, w)); } for (int u = 0; u < nu; u++) for (int v = 0; v < nv; v++) { int a = from + u * (nv + 1) + v; m.Face(a, a + 1, a + nv + 1); m.Face(a + 1, a + nv + 2, a + nv + 1); } m.Light(from, first); }
            double[] cloth = { .84, .74, .52 }; Skin(0, 1, half, half + 2 * Math.PI, 5, P * 4, 0, (t, w) => { double k = Math.Abs(((w - half) / (2 * Math.PI) * P) % 1); return Lit(cloth, .86 + .16 * t + .10 * Math.Abs(k - .5) * 2); });
            void Band(double t0, double t1, double[] c) => Skin(t0, t1, half * 1.25, 2 * Math.PI - half * 1.25, 1, P * 4, .0035, (t, w) => c); Band(.10, .125, C(.60, .08, .04)); Band(.335, .36, C(.60, .08, .04)); Band(.60, .66, C(.05, .20, .56));
            for (int k = 0; k < 28; k++) { double w0 = half * 1.3 + (2 * Math.PI - 2.6 * half) * k / 28, w1 = half * 1.3 + (2 * Math.PI - 2.6 * half) * (k + 1) / 28, w = (w0 + w1) / 2; double[] g = C(Math.Sin(w), .5, Math.Cos(w)), c = k % 2 == 0 ? C(.66, .10, .05) : C(.90, .56, .10); int a = m.Corner(On(.145, w0, .004), g, c); m.Corner(On(.145, w1, .004), g, c); m.Corner(On(.305, w, .004), g, c); m.Face(a, a + 1, a + 2); }
            Skin(0, .56, -half * .80, half * .80, 5, 6, .004, (t, w) => DARK);
            // the arch narrows upward: cloth laid over the dark at both sides, then the flaps
            foreach (int s in new[] { -1, 1 })
            {
                int from = m.Count; for (int u = 0; u <= 6; u++) { double t = .60 * u / 6, open = half * .72 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(t / .54, 2.2))); foreach (double w in new[] { s * half * 1.02, s * open }) { var g = C(Math.Sin(w), .5, Math.Cos(w)); m.Corner(On(t, w, .008), g, cloth, .94 + .12 * t); } } for (int u = 0; u < 6; u++) { int a = from + u * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
                m.Stick(new[] { On(.02, s * half * .80, .016), On(.16, s * half * .84, .020), On(.32, s * half * .66, .018), On(.47, s * half * .38, .012), On(.53, s * half * .10, .008) }, new[] { .020, .022, .018, .011, .004 }, Lit(cloth, 1.06), t => 1.05 - .1 * t, 7); m.Stick(new[] { On(.17, s * half * .55, .040), On(.17, s * half * .84, .044), On(.17, s * half * 1.15, .014) }, new[] { .004, .004, .004 }, RED, t => 1, 4);
            }
            for (int k = 0; k < P; k++) { double w = half + 2 * Math.PI * k / P; var o = On(.03, w, .010); m.Stick(new[] { o, C(o[0] * 1.18, .002, o[2] * 1.18) }, new[] { .006, .006 }, WOOD, t => 1, 5); }
            // its pennant
            Ornaments.Bar(m, C(0, .75, 0), C(0, .985, 0), .0055, WOOD, 6); Fittings.Ball(m, C(0, .990, 0), .010, GOLD, 7, 4); Sheet(m, 6, 2, (u, v) => C(.006 + u * .125, .962 - .032 * (v * (1 - u) + u * .5) * 2 + .006 * Math.Sin(u * 5), .012 * Math.Sin(u * 6)), (u, v) => Lit(C(.89, .55, .04), .9 + .2 * Math.Abs(Math.Sin(u * 6))), .85);
        }

        // ---- sunflowers
        static void Stalk(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, 0), C(.006, .25, .004), C(-.004, .52, 0), C(.004, .80, -.006), C(0, .985, -.004), C(0, 1.0, .004) }, new[] { .019, .017, .015, .013, .013, .009 }, C(.15, .38, .07), t => .85 + .25 * t, 8);
            void Leaf(double y, double w, double size) { double co = Math.Cos(w), si = Math.Sin(w); var o = C(co * .055, y + .035, si * .055); m.Stick(new[] { C(0, y, 0), o }, new[] { .006, .004 }, C(.17, .42, .09), t => 1, 5); Petal(m, o, C(co, .30, si), C(-co * .3, 1, -si * .3), size, size * .42, .42, C(.09, .32, .05), C(.24, .54, .12), .34, .22, 5); }
            Leaf(.22, .4, .125); Leaf(.36, 2.7, .145); Leaf(.50, 4.8, .140); Leaf(.63, 1.3, .125); Leaf(.75, 3.5, .105);
        }

        static void Sunflower(Sculpt m)
        {
            // the seeds in rings on a low dome, lighter toward the rim
            const int S = 16; double[] r = { .020, .038, .052, .066, .073 }, z = { .026, .024, .020, .012, 0 }; double[][] tone = { C(.24, .20, .05), C(.10, .040, .012), C(.20, .085, .022), C(.075, .028, .010), C(.15, .065, .018) }; int mid = m.Corner(C(0, 0, .026), C(0, 0, 1), C(.30, .26, .07)), from = m.Count;
            for (int u = 0; u < 5; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * (k + .5 * (u & 1)) / S; m.Corner(C(Math.Cos(w) * r[u], Math.Sin(w) * r[u], z[u]), C(Math.Cos(w) * (.1 + .25 * u), Math.Sin(w) * (.1 + .25 * u), 1), tone[u], .85 + .4 * Sculpt.Dice(k, u)); } for (int k = 0; k < S; k++) m.Face(mid, from + k, from + (k + 1) % S); for (int u = 0; u < 4; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            for (int row = 0; row < 2; row++) { int n = 13; for (int k = 0; k < n; k++) { double w = 2 * Math.PI * (k + row * .5 + .22 * (Sculpt.Dice(k, row) - .5)) / n, co = Math.Cos(w), si = Math.Sin(w), size = (row == 0 ? .098 : .088) * (.92 + .16 * Sculpt.Dice(k, row + 4)); Petal(m, C(co * .064, si * .064, row == 0 ? -.004 : .004), C(co, si, row == 0 ? .05 : .30), C(-co * .1, -si * .1, 1), size, .0205, row == 0 ? .16 : .10, C(.93, .42, .02), row == 0 ? C(1.0, .60, .05) : C(1.0, .72, .10), .5, .22, 3); } }
            // green behind it
            for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 9 + .2, co = Math.Cos(w), si = Math.Sin(w); Petal(m, C(co * .040, si * .040, -.014), C(co, si, .12), C(0, 0, -1), .064, .019, -.1, C(.11, .32, .05), C(.18, .42, .09), .35, .1, 2); } Ornaments.Egg(m, C(0, 0, -.010), C(.056, .056, .018), C(.13, .34, .06), 10, 5);
        }

        // ---- wind
        static void Cock(Sculpt m)
        {
            // gilded, beak toward the arrow's head; the arrow's feathers behind
            double[] tin = { .85, .50, .10 }; m.Stick(new[] { C(-.030, .092, 0), C(.005, .076, 0), C(.045, .078, 0), C(.074, .104, 0), C(.086, .140, 0), C(.090, .156, 0) }, new[] { .012, .030, .032, .023, .014, .014 }, tin, t => .92 + .16 * t, 8); Fittings.Ball(m, C(.090, .160, 0), .0165, tin, 8, 5); m.Stick(new[] { C(.103, .160, 0), C(.124, .155, 0) }, new[] { .006, .001 }, C(.95, .70, .20), t => 1, 5);
            for (int k = 0; k < 3; k++) Ornaments.Egg(m, C(.078 + k * .012, .180 - k * .002, 0), C(.008, .012, .004), RED, 7, 4); Ornaments.Egg(m, C(.102, .143, 0), C(.005, .010, .004), RED, 6, 4); for (int s = -1; s <= 1; s += 2) { Fittings.Ball(m, C(.096, .164, s * .0145), .0032, C(.02, .02, .02), 5, 3); Ornaments.Egg(m, C(.030, .088, s * .026), C(.034, .018, .008), C(.72, .38, .07), 9, 5); }
            for (int k = 0; k < 5; k++) { double w = 1.75 + k * .27, r = .085 + .018 * Math.Sin(k * 1.1); m.Stick(new[] { C(-.022, .092, 0), C(-.030 + Math.Cos(w) * r * .55, .092 + Math.Sin(w) * r * .85, (k - 2) * .004), C(-.034 + Math.Cos(w) * r * 1.02 - .010, .088 + Math.Sin(w) * r, (k - 2) * .006), C(-.040 + Math.Cos(w) * r * 1.2 - .016, .070 + Math.Sin(w) * r * .8, (k - 2) * .007) }, new[] { .008, .010, .008, .002 }, k % 2 == 0 ? C(.62, .30, .06) : tin, t => .95 + .2 * t, 5); }
            Ornaments.Bar(m, C(.030, .01, 0), C(.030, .056, 0), .006, IRON, 5); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double x = -.215 + k * .030; Petal(m, C(x + .040, s * .008, 0), C(-1, s * 1.15, 0), C(0, 0, 1), .070, .014, 0, C(.50, .06, .04), C(.72, .12, .07), .5, 0, 2); }
        }

        // ---- the merry-go-round; step U1039: teal and cream like the awnings of the village
        static readonly double[] RIDETEAL = { .020, .350, .360 };
        static void MerryGoRound(Sculpt m)
        {
            // the canopy: sixteen strips, a hanging edge in scallops, gold beads between them
            const int G = 16; double[] R = { .486, .440, .330, .200, .090, .022 }, Y = { .872, .908, .962, 1.030, 1.100, 1.150 }; for (int k = 0; k < G; k++)
            {
                var c = k % 2 == 0 ? RIDETEAL : CREAM; double w0 = 2 * Math.PI * (k - .5) / G, w1 = 2 * Math.PI * (k + .5) / G; int from = m.Count; for (int u = 0; u < 6; u++) for (int v = 0; v < 3; v++) { double w = w0 + (w1 - w0) * v / 2, r = R[u] * (v == 1 ? .985 : 1); m.Corner(C(Math.Sin(w) * r, Y[u] - (v == 1 ? .008 * R[u] / .48 : 0), Math.Cos(w) * r), C(Math.Sin(w) * .55 + (v - 1) * .22 * Math.Cos(w), .8, Math.Cos(w) * .55 - (v - 1) * .22 * Math.Sin(w)), c, .86 + .034 * u + (v == 1 ? -.05 : .03)); } for (int u = 0; u < 5; u++) for (int v = 0; v < 2; v++) { int a = from + u * 3 + v; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); }
                Sheet(m, 6, 2, (u, v) => { double w = w0 + (w1 - w0) * u, deep = .030 + .040 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(u * 2 - 1, 2))); return C(Math.Sin(w) * (.486 + .004 * v), .874 - deep * v, Math.Cos(w) * (.486 + .004 * v)); }, (u, v) => v > .9 ? GOLD : c, .8); Fittings.Ball(m, C(Math.Sin(w0) * .491, .846, Math.Cos(w0) * .491), .0095, GOLD, 6, 4);
            }
            { int from = m.Count; for (int e = 0; e < 2; e++) for (int k = 0; k < G; k++) { double w = 2 * Math.PI * k / G, r = e == 0 ? .484 : .05; m.Corner(C(Math.Sin(w) * r, e == 0 ? .870 : 1.06, Math.Cos(w) * r), C(-Math.Sin(w) * .4, -1, -Math.Cos(w) * .4), Lit(CREAM, .62)); } for (int k = 0; k < G; k++) { int a = from + k, b = from + (k + 1) % G; m.Face(a, b, a + G); m.Face(b, b + G, a + G); } }
            // the mast with gold rings, the painted edge of the floor
            Ornaments.Lathe(m, 0, 0, C(.075, .09, .075, .120, .045, .150, .036, .200, .036, .640, .046, .700, .070, .800, .110, .900), CREAM, 14); foreach (var (y, r) in new[] { (.118, .078), (.205, .0385), (.42, .0385), (.64, .0385) }) Ornaments.Lathe(m, 0, 0, C(r, y - .010, r + .006, y, r, y + .010), GOLD, 14, .3); foreach (int s in new[] { 0, 1, 2, 3, 4, 5, 6, 7 }) { double w = 2 * Math.PI * s / 8; m.Stick(new[] { C(Math.Sin(w) * .037, .23, Math.Cos(w) * .037), C(Math.Sin(w + .8) * .037, .42, Math.Cos(w + .8) * .037), C(Math.Sin(w + 1.6) * .037, .61, Math.Cos(w + 1.6) * .037) }, new[] { .005, .005, .005 }, s % 2 == 0 ? RIDETEAL : C(.90, .36, .22), t => 1, 4); }
            for (int k = 0; k < 24; k++) { double w0 = 2 * Math.PI * k / 24, w1 = 2 * Math.PI * (k + 1) / 24; int a = m.Count; var c = k % 2 == 0 ? RIDETEAL : CREAM; foreach (double w in new[] { w0, w1 }) foreach (double y in new[] { .044, .088 }) m.Corner(C(Math.Sin(w) * .4045, y, Math.Cos(w) * .4045), C(Math.Sin(w), 0, Math.Cos(w)), c, y > .05 ? 1.05 : .85); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } Ornaments.Lathe(m, 0, 0, C(.402, .086, .409, .089, .407, .094, .398, .0935), GOLD, 24, .3);
            // step U1039: the floor in planks like the slices of a cake, a dark ring where the ponies' rods go in
            for (int k = 0; k < 32; k++) { double w0 = 2 * Math.PI * (k + .03) / 32, w1 = 2 * Math.PI * (k + .97) / 32; var c = C(.62, .34, .13); double light = .86 + .34 * Sculpt.Dice(k, 77); for (int e = 0; e < 2; e++) { double r0 = e == 0 ? .078 : .318, r1 = e == 0 ? .282 : .398; int a = m.Count; foreach (double w in new[] { w0, w1 }) foreach (double r in new[] { r0, r1 }) m.Corner(C(Math.Sin(w) * r, .0916, Math.Cos(w) * r), C(0, 1, 0), c, light * (e == 0 ? 1 : 1.12)); m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } int o = m.Count; foreach (double w in new[] { w0 - .006, w1 + .006 }) foreach (double r in new[] { .282, .318 }) m.Corner(C(Math.Sin(w) * r, .0912, Math.Cos(w) * r), C(0, 1, 0), C(.24, .11, .045), 1); m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
            // the ponies on their twisted rods, each where the page has its boxes
            double[][] coat = { C(.93, .88, .76), C(.42, .20, .08), C(.90, .42, .52), C(.30, .52, .78) }, hair = { C(.55, .34, .12), C(.08, .04, .02), C(.95, .88, .80), C(.94, .92, .86) }, cloth = { C(.10, .30, .62), C(.70, .08, .05), C(.52, .14, .46), C(.88, .56, .10) };
            for (int k = 0; k < 4; k++) { double w = Math.PI / 2 * k; int n = k; Ornaments.Put(m, s => Pony(s, coat[n], hair[n], cloth[n], n % 2 == 0 ? .5 : -.5), C(Math.Sin(w) * .3, 0, Math.Cos(w) * .3), 1, w + Math.PI / 2); }
        }

        // a pony at a gallop, toward +z, its back where a child sits
        static void Pony(Sculpt m, double[] coat, double[] hair, double[] cloth, double beat)
        {
            void Limb(double[] c, double[] r, params double[][] at) => m.Stick(at, r, c, t => .94 + .08 * t, 8);
            Ornaments.Bar(m, C(0, .092, 0), C(0, .862, 0), .0065, GOLD, 6); for (int k = 0; k < 3; k++) Fittings.Ball(m, C(0, .44 + k * .20, 0), .010, C(.96, .74, .28), 7, 4);
            Limb(coat, C(.018, .034, .036, .033, .035, .024), C(0, .306, -.088), C(0, .305, -.066), C(0, .300, -.022), C(0, .300, .022), C(0, .306, .058), C(0, .316, .082)); Limb(coat, C(.032, .025, .020, .018), C(0, .312, .056), C(0, .350, .086), C(0, .386, .102), C(0, .408, .108)); Limb(coat, C(.016, .0205, .017, .0135, .012), C(0, .412, .100), C(0, .408, .118), C(0, .394, .142), C(0, .381, .160), C(0, .377, .166));
            foreach (int s in new[] { -1, 1 })
            {
                double f = beat * s; Limb(coat, C(.017, .012, .009, .0085), C(s * .018, .290, .060), C(s * .022, .242, .092 + f * .020), C(s * .022, .212, .070 + f * .050), C(s * .022, .190, .054 + f * .080)); Limb(coat, C(.020, .013, .009, .0085), C(s * .018, .288, -.066), C(s * .022, .244, -.092 - f * .010), C(s * .022, .212, -.082 - f * .046), C(s * .022, .186, -.102 - f * .056));
                Fittings.Ball(m, C(s * .022, .186, .052 + f * .083), .0115, hair, 7, 4); Fittings.Ball(m, C(s * .022, .182, -.105 - f * .058), .0115, hair, 7, 4); Fittings.Ball(m, C(s * .0175, .408, .127), .0046, C(.01, .01, .01), 6, 3); m.Stick(new[] { C(s * .010, .424, .102), C(s * .013, .446, .104) }, new[] { .007, .0015 }, coat, t => .95, 5);
                m.Stick(new[] { C(s * .0175, .394, .143), C(s * .024, .360, .090), C(s * .020, .338, .026) }, new[] { .002, .002, .002 }, RED, t => 1, 4);
            }
            for (int k = 0; k < 7; k++) { double u = k / 6.0; for (int s = -1; s <= 1; s += 2) Crowns.Blade(m, C(s * .003, .430 - .090 * u, .098 - .062 * u), Sculpt.Unit(C(s * .8, -.6, -.8)), C(s * .6, .3, -.8), .040, hair, .9 + .4 * Sculpt.Dice(k, s)); } m.Stick(new[] { C(0, .318, -.090), C(0, .322, -.114), C(0, .296, -.132), C(0, .250, -.134), C(0, .226, -.126) }, new[] { .006, .011, .015, .011, .002 }, hair, t => .95 + .3 * t, 7);
            // cloth and saddle, which follow its back
            void Over(double z0, double z1, double r, double wide, double[] c) { const int N = 8; int from = m.Count; for (int e = 0; e < 2; e++) for (int k = 0; k <= N; k++) { double w = (k / (double)N * 2 - 1) * wide; m.Corner(C(Math.Sin(w) * r, .300 + Math.Cos(w) * r, e == 0 ? z0 : z1), C(Math.Sin(w), Math.Cos(w), 0), c, .9 + .12 * Math.Cos(w)); } for (int k = 0; k < N; k++) { int a = from + k; m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); } }
            Over(-.046, .038, .0375, 1.7, cloth); Over(-.046, -.040, .0385, 1.7, GOLD); Over(.032, .038, .0385, 1.7, GOLD); Over(-.032, .024, .0415, 1.0, C(.30, .12, .05)); Ornaments.Egg(m, C(0, .342, -.030), C(.022, .010, .007), C(.30, .12, .05), 8, 4); Ornaments.Egg(m, C(0, .341, .024), C(.010, .010, .006), C(.30, .12, .05), 7, 4);
        }
    }
}
