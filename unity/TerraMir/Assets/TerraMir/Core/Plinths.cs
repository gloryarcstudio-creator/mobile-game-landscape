// Step U1068: what the statues of Core/Statues stand on. Those were three blocks with flat sides, a drum for the wooden ones and a lump for the dolphin's wave. Now a step of laid stones, a shaft with
// framed fields and a moulded cornice, ivy up one corner and moss on the step; a stump with cracks, toadstools and a new shoot; a wave with crests that curl over.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a block with a profile: rows of how far it stands out beyond hx, hz and how high, from below upwards; flat sides that meet in the corners. stones: of how many pieces each side is, with
        // seams between them; seamed: up to which row. No colour is over 1
        static void Moulding(Sculpt m, double hx, double hz, double[,] row, Func<int, double[]> paint, int seed, int stones = 1, int seamed = 0)
        {
            double[] Tame(double[] c) => C(Math.Min(1, c[0]), Math.Min(1, c[1]), Math.Min(1, c[2])); int n = row.GetLength(0);
            for (int side = 0; side < 4; side++)
            {
                double a = side * Math.PI / 2; int co = (int)Math.Round(Math.Cos(a)), si = (int)Math.Round(Math.Sin(a)); double along = side % 2 == 0 ? hx : hz, out0 = side % 2 == 0 ? hz : hx;
                // s: −1…1 along the side, seen from outside; f: how far out
                double[] At(double s, double f, double y) { double u = s * (along + f), v = out0 + f; return C(co * u + si * v, y, -si * u + co * v); }
                for (int k = 0; k + 1 < n; k++)
                {
                    double f0 = row[k, 0], y0 = row[k, 1], f1 = row[k + 1, 0], y1 = row[k + 1, 1]; var g = Sculpt.Unit(C(0, f0 - f1, y1 - y0)); if (Math.Abs(f0 - f1) < 1e-9 && Math.Abs(y1 - y0) < 1e-9) continue; g = C(si * g[2], g[1], co * g[2]); int parts = k < seamed ? stones : 1; var c = paint(k);
                    for (int p = 0; p < parts; p++)
                    {
                        double shift = parts > 1 ? .10 : 0, from = p == 0 ? -1 : -1 + 2.0 * p / parts + shift * (Sculpt.Dice(p, seed + side) - .5), to = p == parts - 1 ? 1 : -1 + 2.0 * (p + 1) / parts + shift * (Sculpt.Dice(p + 1, seed + side) - .5), own = parts > 1 ? .86 + .26 * Sculpt.Dice(p * 3 + side, seed + 5) : 1, seam = parts > 1 ? .0024 / along : 0; if (p > 0) from += seam; if (p < parts - 1) to -= seam;
                        void Quad(double s0, double s1, double[] tint) { int q = m.Corner(At(s0, f0, y0), g, tint, 1); m.Corner(At(s1, f0, y0), g, tint, 1); m.Corner(At(s1, f1, y1), g, tint, 1); m.Corner(At(s0, f1, y1), g, tint, 1); m.Face(q, q + 1, q + 2); m.Face(q, q + 2, q + 3); }
                        Quad(from, to, Tame(Lit(c, own))); if (p < parts - 1) Quad(to, to + 2 * seam, Tame(Lit(c, .38)));
                    }
                }
            }
            double fin = row[n - 1, 0], top = row[n - 1, 1]; int o = m.Count; foreach (var (u, v) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) m.Corner(C(u * (hx + fin), top, v * (hz + fin)), C(0, 1, 0), Tame(paint(n - 1)), 1); m.Face(o, o + 1, o + 2); m.Face(o, o + 2, o + 3);
        }

        internal static void Plinth(Sculpt m, double hx, double hz, double up, double low, double under, double[] c, bool gold)
        {
            double[] line = gold ? C(.92, .56, .10) : Lit(c, 1.26); int seed = 7501 + (int)(hx * 1000);
            Moulding(m, hx, hz, new[,] { { .055, -under }, { .055, low - .012 }, { .051, low - .004 }, { .043, low } }, k => Lit(c, k == 0 ? .84 : k == 1 ? 1.12 : 1), seed, 4, 3);
            Moulding(m, hx, hz, new[,] { { .016, low - .004 }, { .016, low + .012 }, { .006, low + .020 }, { 0, low + .030 }, { 0, up - .052 }, { .008, up - .044 }, { .010, up - .036 }, { .024, up - .028 }, { .024, up - .008 }, { .019, up }, { -.022, up }, { -.022, up - .0015 }, { -.029, up - .0015 }, { -.029, up } }, k => k == 0 || k == 7 || k == 5 ? line : k == 3 ? c : k == 10 || k == 11 ? Lit(c, .5) : Lit(c, k == 2 || k == 6 ? .86 : k == 13 ? 1.02 : 1.14), seed);
            // a framed field on the three sides without a plate
            double y0 = low + .042, y1 = up - .064; if (y1 - y0 > .035) for (int side = 1; side < 4; side++)
            {
                double a = side * Math.PI / 2, co = Math.Round(Math.Cos(a)), si = Math.Round(Math.Sin(a)), half = (side % 2 == 0 ? hx : hz) - .032, far = side % 2 == 0 ? hz : hx; bool x = side % 2 == 0;
                void Bar(double u, double y, double wide, double high) => Tooth(m, C(co * u + si * far, y, -si * u + co * far), x ? wide : .0036, high, x ? .0036 : wide, line); foreach (double y in new[] { y0, y1 }) Bar(0, y, half, .0042); foreach (int s in new[] { -1, 1 }) Bar(s * (half - .0042), (y0 + y1) / 2, .0042, (y1 - y0) / 2 - .0042);
            }
            if (gold) { foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Orb(m, C(a * (hx + .034), low + .012, b * (hz + .034)), .0165, .0165, .0165, y => C(.92, .56 + .06 * y, .10), 10, 7); return; }
            // ivy up a corner, moss on the step, a few flowers at its foot
            Monuments.Ivy(m, C(-hx - .004, low, -hz * .55), C(-hx - .010, up - .016, -hz * .10), C(-1, 0, 0), hz * .85, 30, seed); Monuments.Ivy(m, C(-hx * .80, low, -hz - .004), C(-hx * .92, up - .030, -hz - .010), C(0, 0, -1), hx * .55, 16, seed + 3);
            for (int k = 0; k < 7; k++) { int s = k % 2 == 0 ? 1 : -1; double t = Sculpt.Dice(k, seed + 7), x = k < 4 ? s * (hx + .046) : (2 * t - 1) * hx, z = k < 4 ? (2 * t - 1) * hz : s * (hz + .046), r = .012 + .010 * Sculpt.Dice(k, seed + 8); Orb(m, C(x, low - .002, z), r * (k < 4 ? .7 : 1.5), r * .42, r * (k < 4 ? 1.5 : .7), y => C(.120 + .05 * y, .270 + .08 * y, .045), 8, 4); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++)
            {
                double x = s * (hx + .010 + .026 * k), z = Math.Min(.468, hz + .070 + .008 * (k % 2)), high = .030 + .022 * Sculpt.Dice(k, seed + 9 + s); m.Stick(new[] { C(x, -Math.Min(.02, under), z), C(x + .004 * s, high, z + .003) }, Even(2, .0024), C(.170, .380, .090), t => .8 + .2 * t, 3); Shrubs.Bloom(m, C(x + .004 * s, high, z + .003), Sculpt.Unit(C(.2 * s, 1, .45)), .0170 + .004 * Sculpt.Dice(k, seed + 11), 6, k == 1 ? C(.850, .530, .050) : C(.860, .850, .800), C(.800, .480, .050), .20, k);
                for (int b = 0; b < 3; b++) { double w = b * 2.1 + k + s; Crowns.Blade(m, C(x, .002, z), Sculpt.Unit(C(.5 * Math.Cos(w), 1, .3 * Math.Sin(w))), Sculpt.Unit(C(Math.Cos(w), .4, Math.Sin(w))), .036, C(.150, .400, .070), .9); }
            }
        }
        // four toes and a pad
        internal static void Pawprint(Sculpt m, double x, double y, double z, double size, double[] c)
        {
            Orb(m, C(x, y - size * .22, z), size * .44, size * .34, size * .16, q => c, 9, 5); for (int k = 0; k < 4; k++) { double a = (k - 1.5) * .55; Orb(m, C(x + Math.Sin(a) * size * .72, y - size * .22 + Math.Cos(a) * size * .66, z), size * .17, size * .22, size * .13, q => c, 7, 4); }
        }

        // ---- a stump: bark in ridges that spreads into roots, the rings of its cut with a crack across, moss, toadstools at its foot and a shoot
        internal static void Treestump(Sculpt m, double r, double high, int seed, double under)
        {
            const int N = 34, U = 6; int from = m.Count, first = m.Tri.Count; double R(double w, double t) => r * (1 + .04 * Math.Sin(3 * w + seed) + .24 * Math.Pow(1 - t, 2.4) * Math.Pow(.5 + .5 * Math.Cos(5 * w + seed), 1.5)); double[] bark = C(.200, .112, .055), cut = C(.690, .455, .215);
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, t = Math.Max(0, (u - 1) / (U - 1.0)); bool deep = k % 2 == 1; double a = R(w, t) * (deep ? .945 : 1 + .02 * (Sculpt.Dice(k, u + seed) - .5)); m.Corner(C(Math.Cos(w) * a, u == 0 ? -under : high * t, Math.Sin(w) * a), C(Math.Cos(w), .15, Math.Sin(w)), bark, (deep ? .55 : 1.10 + .35 * Sculpt.Dice(k, seed + 2)) * (.80 + .25 * t)); }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first);
            double[] rings = { 0, .10, .13, .24, .27, .38, .41, .52, .55, .66, .69, .80, .83, .925, .945, 1 }; int top = m.Count, last = rings.Length - 1;
            for (int q = 0; q <= last; q++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, wave = q > 0 && q < last - 1 ? 1 + .022 * Math.Sin(3 * w + q) : 1, a = R(w, 1) * rings[q] * wave * (k % 2 == 1 && q >= last - 1 ? .955 : 1); m.Corner(C(Math.Cos(w) * a, high + (q == last ? -.004 : 0), Math.Sin(w) * a), C(0, 1, 0), q >= last - 1 ? bark : cut, q >= last - 1 ? 1.2 : (q % 4 == 1 || q % 4 == 2 ? .74 : 1.02) * (1 + .06 * Math.Sin(2 * w))); }
            for (int q = 0; q < last; q++) for (int k = 0; k < N; k++) { int a = top + q * N + k, b = top + q * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); }
            for (int k = 0; k < 4; k++) { double w = seed + k * 1.75, l = r * (.46 + .30 * Sculpt.Dice(k, seed + 3)), e = .0065; int f = m.Corner(C(Math.Cos(w) * r * .10, high + .0012, Math.Sin(w) * r * .10), C(0, 1, 0), C(.150, .080, .035), 1); m.Corner(C(Math.Cos(w) * (r * .94) - Math.Sin(w) * e, high + .0012, Math.Sin(w) * (r * .94) + Math.Cos(w) * e), C(0, 1, 0), C(.150, .080, .035), .8); m.Corner(C(Math.Cos(w) * (r * .94) + Math.Sin(w) * e, high + .0012, Math.Sin(w) * (r * .94) - Math.Cos(w) * e), C(0, 1, 0), C(.150, .080, .035), .8); m.Face(f, f + 1, f + 2); }
            for (int k = 0; k < 9; k++) { double w = 2.3 + k * .27 + .3 * Sculpt.Dice(k, seed + 4), t = .25 + .75 * Sculpt.Dice(k, seed + 5), a = R(w, t) * .99, s = .022 + .016 * Sculpt.Dice(k, seed + 6); Orb(m, C(Math.Cos(w) * a, high * t - .004, Math.Sin(w) * a), s, s * .8, s, y => C(.115 + .05 * y, .270 + .08 * y, .045), 8, 5); }
            // toadstools, and a shoot with new leaves
            for (int k = 0; k < 3; k++) { double w = .95 + k * .24, far = r * 1.22 + .024 * (k % 2); Toadstool(m, Math.Cos(w) * far, 0, Math.Sin(w) * far, .052 + .016 * ((k + 1) % 3), seed + k); }
            { double w = 3.6, a = R(w, .9), x = Math.Cos(w) * a, z = Math.Sin(w) * a; var tip = C(x * 1.18, high + .085, z * 1.18); m.Stick(new[] { C(x * .97, high * .75, z * .97), C(x * 1.10, high + .020, z * 1.10), tip }, new[] { .0060, .0044, .0024 }, C(.230, .300, .080), t => 1, 5); for (int k = 0; k < 7; k++) { double t = .25 + .75 * k / 6, b = k * 2.4; Crowns.Blade(m, C(x * (1.04 + .14 * t), high + .085 * t, z * (1.04 + .14 * t)), Sculpt.Unit(C(Math.Cos(b), .55, Math.Sin(b))), C(0, 1, 0), .044 - .012 * t, C(.200, .460, .080), .85 + .2 * t); } }
        }

        // ---- the wave a bronze dolphin leaps from: a foot of small crests that curl outwards, and a twisted column of water between them; pale where it foams
        internal static void Leapwave(Sculpt m, double y0, double high, double[] deep, double[] foam)
        {
            const int N = 28, U = 11; int from = m.Count, first = m.Tri.Count;
            for (int u = 0; u <= U; u++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * k / N, t = (double)u / U, lobe = Math.Cos(4 * w + 5.5 * t), r = (.030 + .150 * Math.Pow(1 - t, 1.8) + .022 * Math.Sin(Math.PI * t)) * (1 + (.10 + .16 * t) * lobe); m.Corner(C(Math.Cos(w) * r, y0 + high * t + (u == U ? .014 * lobe : 0), Math.Sin(w) * r - .13 * t * t - .02), C(Math.Cos(w), .3, Math.Sin(w)), Mix(deep, foam, Math.Max(0, lobe) * (.25 + .75 * t)));
            }
            for (int u = 0; u < U; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } m.Light(from, first);
            for (int k = 0; k < 8; k++)
            {
                double w = k * Math.PI / 4 + .2, size = .062 + .022 * Sculpt.Dice(k, 7601), cx = Math.Cos(w) * .150, cz = Math.Sin(w) * .140 - .02; var way = new List<double[]>(); var wide = new List<double>(); for (int i = 0; i <= 9; i++) { double t = i / 9.0, a = -1.2 + t * 4.4, r = size * (1 - .62 * t); way.Add(C(cx + Math.Cos(w) * (r * Math.Sin(a) * -.9 + .020), y0 + size * .80 - r * Math.Cos(a) * .95, cz + Math.Sin(w) * (r * Math.Sin(a) * -.9 + .020))); wide.Add(.0240 * (1 - .72 * t)); }
                m.Stick(way, wide, Mix(deep, foam, .35), t => .72 + .75 * t, 7); Orb(m, way[9], .0100, .0100, .0100, y => foam, 7, 5);
            }
            for (int k = 0; k < 12; k++) { double w = k * 2.39996, r = .10 + .09 * Sculpt.Dice(k, 7602), s = .0060 + .0050 * Sculpt.Dice(k, 7603); Orb(m, C(Math.Cos(w) * r, y0 + high * (.35 + .55 * Sculpt.Dice(k, 7604)), Math.Sin(w) * r - .05), s, s, s, y => foam, 7, 5); }
        }
    }
}
