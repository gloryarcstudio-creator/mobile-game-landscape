// Step U789: the festive grove and the weavers' fair. The grove's two trees were cut balls that went through the awning, its dishes six discs; the fair sold eight coloured boards out of three tubs with a
// flat lid of colour. Now the grove has leafy trees in blossom with stones round their feet, lanterns that are lit in the evening, laid tables; the fair has rolls of cloth unrolled over the counter, folded
// pieces behind them and vats of dye. The floors of all four squares of the island stand on a frame of logs, a little above the grass, which used to grow through their edges; the ring toss is played on raked sand.
using System;

namespace TerraMir.Core
{
    public static class Festivities
    {
        internal const double UP = .045;                                              // how much higher the four squares stand now
        // step U792: how far and how bright its lanterns light the place (Core/Lamplight)
        public static bool Glows(string kind, out double high, out double far, out double power) { bool yes = kind == "feastgrove"; high = .80; far = 2.5; power = 1; return yes; }
        internal static readonly double[] PAPER = { .985, .520, .095 }, ROSE = { .975, .235, .105 };      // the lanterns, lit in the evening: corners of exactly these colours
        public static bool Lit(double r, double g, double b) => r == PAPER[0] && g == PAPER[1] && b == PAPER[2] || r == ROSE[0] && g == ROSE[1] && b == ROSE[2];
        public static double Rise(string key) => key.StartsWith("bld_songcourt") || key.StartsWith("bld_ringyard") || key.StartsWith("bld_feastgrove") || key.StartsWith("bld_dyefair") ? UP : 0;

        static double[] C(params double[] c) => c;
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);
        static readonly double[] LOG = { .26, .13, .055 }, CUT = { .60, .38, .18 }, BARK = { .30, .17, .08 }, STONE = { .46, .43, .37 }, LEAF = { .27, .47, .05 }, LINEN = { .90, .84, .70 }, RED = { .66, .10, .05 }, CHINA = { .86, .84, .78 }, BLUE = { .10, .24, .52 }, CRUST = { .66, .33, .08 }, JAM = { .52, .02, .04 },
            WOOD = { .34, .17, .07 }, PALE = { .56, .36, .17 }, CLAY = { .60, .23, .09 }, IRON = { .16, .17, .18 }, ROPE = { .74, .56, .28 }, SAND = { .88, .68, .36 }, CREAM = { .90, .82, .64 };
        static readonly double[][] FRUIT = { C(.78, .07, .04), C(.62, .70, .16), C(.92, .46, .05), C(.36, .06, .26) }, CLOTH = { C(.74, .13, .08), C(.90, .56, .09), C(.02, .42, .40), C(.36, .20, .52) };

        // ---- the floor: logs under its edge, crossed at the corners, and posts that go down into the slope
        public static bool Floor(Sculpt.Part q) => q.Faces == 12 && Math.Abs(q.Half(0) - .83) < .01 && Math.Abs(q.Half(2) - .81) < .01 && Math.Abs(q.Half(1) - .04) < .005;
        internal static void Frame(Sculpt m)
        {
            const double X = .800, Z = .780, R = .036, Y = -.022;
            foreach (int s in new[] { -1, 1 })
            {
                Log(m, C(-X - .085, Y - .012, s * Z), C(X + .085, Y - .012, s * Z), R, s * 3); Log(m, C(s * X, Y, -Z - .085), C(s * X, Y, Z + .085), R * .94, s * 5 + 1);
                foreach (double e in new[] { -1, 0, 1 }) { m.Stick(new[] { C(s * X * .97, Y, e * Z * .97), C(s * X * .985, -.20, e * Z * .985), C(s * X, -.40, e * Z) }, new[] { .044, .048, .050 }, LOG, t => .92 - .25 * t, 9); if (e != 0) Stones(m, s * X, e * Z); }
            }
        }
        static void Log(Sculpt m, double[] a, double[] b, double r, double seed)
        {
            const int N = 7, S = 9; var d = Sculpt.Unit(Sculpt.Less(b, a)); var side = Sculpt.Unit(C(-d[2], 0, d[0])); double long_ = Math.Sqrt(Rounding.Dot(Sculpt.Less(b, a), Sculpt.Less(b, a))); int from = m.Count;
            for (int k = 0; k <= N; k++) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * s / S, co = Math.Cos(w), si = Math.Sin(w), t = (double)k / N, thick = r * (.95 + .10 * Sculpt.Dice(k, seed)); m.Corner(C(a[0] + d[0] * long_ * t + side[0] * co * thick, a[1] + si * thick + .004 * Math.Sin(t * 9 + seed), a[2] + d[2] * long_ * t + side[2] * co * thick), C(side[0] * co, si, side[2] * co), LOG, (.92 + .20 * si) * (.86 + .28 * Sculpt.Dice(s, seed + 2))); }
            for (int k = 0; k < N; k++) for (int s = 0; s < S; s++) { int i = from + k * S + s, j = from + k * S + (s + 1) % S; m.Face(i, j, i + S); m.Face(j, j + S, i + S); }
            for (int e = 0; e < 2; e++) { var o = e == 0 ? a : b; var g = C(d[0] * (e * 2 - 1), 0, d[2] * (e * 2 - 1)); int mid = m.Corner(C(o[0], o[1], o[2]), g, CUT, .82); foreach (double q in new[] { .55, 1 }) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * s / S; m.Corner(C(o[0] + side[0] * Math.Cos(w) * r * q, o[1] + Math.Sin(w) * r * q, o[2] + side[2] * Math.Cos(w) * r * q), g, CUT, q < 1 ? 1.10 : .72); } for (int s = 0; s < S; s++) { int n = (s + 1) % S; m.Face(mid, mid + 1 + s, mid + 1 + n); m.Face(mid + 1 + s, mid + 1 + S + s, mid + 1 + n); m.Face(mid + 1 + S + s, mid + 1 + S + n, mid + 1 + n); } }
        }
        static void Stones(Sculpt m, double x, double z) { for (int k = 0; k < 2; k++) { double w = Math.Atan2(z, x) + (k - .5) * 1.5, r = .055 + .02 * Sculpt.Dice(k, x * 5 + z * 3), h = .030 + .012 * Sculpt.Dice(x * 7, z + k); Pebble(m, C(x + Math.Cos(w) * .085, -UP - .004, z + Math.Sin(w) * .085), r * .72, h, x * 3 + z * 7 + k); } }
        static void Pebble(Sculpt m, double[] at, double r, double h, double seed)
        {
            const int S = 9, U = 4; int from = m.Count, first = m.Tri.Count; double own = .80 + .40 * Sculpt.Dice(seed, 3); var c = Mix(STONE, C(.52, .44, .33), Sculpt.Dice(seed, 5));
            for (int u = 0; u <= U; u++) for (int k = 0; k < S; k++) { double a = .5 * Math.PI * u / U, w = 2 * Math.PI * k / S + seed, e = r * (.90 + .20 * Sculpt.Dice(k, seed)) * Math.Cos(a * .96); m.Corner(C(at[0] + Math.Cos(w) * e * 1.15, at[1] - .02 + (h + .02) * Math.Sin(a), at[2] + Math.Sin(w) * e), C(Math.Cos(w), .4 + u, Math.Sin(w)), c, own * (.74 + .10 * u)); }
            for (int u = 0; u < U; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } m.Light(from, first);
        }

        // ---- the ring toss: sand that was raked, lighter on the ridges
        internal static void Sand(Sculpt m, Sculpt.Part q)
        {
            const int N = 30, M = 44; double x0 = q.Lo[0], z0 = q.Lo[2], wide = 2 * q.Half(0), deep = 2 * q.Half(2), y = q.Hi[1]; int from = m.Count, first = m.Tri.Count;
            double High(double x, double z) { double near = 9; foreach (double px in new[] { -.36, 0, .36 }) near = Math.Min(near, Math.Sqrt((x - px) * (x - px) + (z + .34) * (z + .34))); double lane = Math.Min(1, Math.Max(0, (near - .10) / .14)); return .0050 * Math.Sin(z * 88 + 1.6 * Math.Sin(x * 5.2 + 1) + .8 * Math.Sin(x * 11)) * lane + .006 * (Math.Sin(x * 7.3 + 2) * Math.Sin(z * 6.1)); }
            for (int i = 0; i <= N; i++) for (int j = 0; j <= M; j++) { double x = x0 + wide * i / N, z = z0 + deep * j / M, h = High(x, z); bool rim = i == 0 || j == 0 || i == N || j == M; m.Corner(C(x, y + (rim ? -.014 : h), z), C(0, 1, 0), SAND, .97 + 14 * h + .05 * (Sculpt.Dice(i, j) - .5)); }
            for (int i = 0; i < N; i++) for (int j = 0; j < M; j++) { int a = from + i * (M + 1) + j; m.Face(a, a + 1, a + M + 1); m.Face(a + 1, a + M + 2, a + M + 1); } m.Light(from, first);
        }

        // ---- the grove
        internal static bool Grove(Sculpt m, Sculpt.Part q)
        {
            if (Pleasures.Poles(m, q)) return true; double x = q.Mid(0), z = q.Mid(2); int side = x < 0 ? -1 : 1;
            if (q.Faces == 72 && q.Half(0) > .4) return true;                                                          // the crown: it comes with its trunk
            if (q.Faces == 21 && Math.Abs(q.Half(1) - .33) < .01) { Tree(m, side); Lights(m, side); return true; }
            if (q.Faces == 36 && q.Half(0) < .065) { Dish(m, side, x, .309, z, (int)Math.Round((z + .03) / .18)); return true; }
            if (q.Faces == 12 && Math.Abs(q.Half(2) - .295) < .005) { Linen(m, x, .306, z, .212, .304, side); return true; }
            return false;
        }

        static void Tree(Sculpt m, int side)
        {
            double x = side * .52, z = -.585, seed = side * 4 + 9; var way = new[] { C(x, -.02, z), C(x + side * .012, .22, z - .012), C(x - side * .010, .50, z - .030), C(x + side * .015, .80, z - .045), C(x + side * .010, 1.10, z - .050) };
            m.Stick(way, new[] { .078, .054, .047, .042, .026 }, BARK, t => .82 + .30 * t + .10 * Math.Sin(t * 40), 11); for (int k = 0; k < 6; k++) { double w = 2 * Math.PI * k / 6 + seed; m.Stick(new[] { C(x + Math.Cos(w) * .035, .10, z + Math.Sin(w) * .035), C(x + Math.Cos(w) * .070, .055, z + Math.Sin(w) * .070), C(x + Math.Cos(w) * .118, .030, z + Math.Sin(w) * .118) }, new[] { .026, .022, .010 }, BARK, t => .86, 6); }
            for (int k = 0; k < 4; k++) { double w = seed + k * 1.7, h = .72 + .09 * k; m.Stick(new[] { C(x, h, z - .04), C(x + Math.Cos(w) * .10, h + .12, z - .05 + Math.Sin(w) * .08), C(x + Math.Cos(w) * .19, h + .27, z - .05 + Math.Sin(w) * .14) }, new[] { .024, .018, .010 }, BARK, t => .9, 6); }
            // the crown in five heaps of leaves, behind the awning and above it
            var heaps = new[] { C(0, 1.235, -.045, .235, .185, .200), C(-.170, 1.120, -.010, .165, .130, .140), C(.175, 1.135, -.030, .160, .130, .145), C(.02, 1.105, -.130, .190, .140, .100), C(-.03, 1.400, -.050, .150, .115, .135) };
            for (int k = 0; k < heaps.Length; k++) { var h = heaps[k]; Crowns.Clump(m, C(x + side * h[0], h[1], z + h[2]), C(h[3], h[4], h[5]), Mix(C(.130, .390, .050), C(.250, .520, .080), .22 * k), (int)seed + k * 3); }
            for (int k = 0; k < 26; k++) { var h = heaps[k % 5]; double w = k * 2.4 + seed, up = .10 + .80 * Sculpt.Dice(k, seed), r = Math.Sqrt(1 - up * up); var d = C(Math.Cos(w) * r, up, Math.Sin(w) * r); Shrubs.Bloom(m, C(x + side * h[0] + d[0] * h[3] * 1.10, h[1] + d[1] * h[4] * 1.12, z + h[2] + d[2] * h[5] * 1.10), Sculpt.Unit(C(d[0], d[1] + .3, d[2])), .040, 5, k % 3 == 0 ? C(.95, .62, .62) : C(.96, .88, .80), C(.92, .62, .12), .35, k); }
            // a ring of stones where the floor is cut out for it, earth and grass inside
            Ornaments.Disc(m, C(x, .046, z), .150, C(.20, .11, .045), C(.16, .085, .035), 18); for (int k = 0; k < 11; k++) { double w = 2 * Math.PI * k / 11 + seed; Pebble(m, C(x + Math.Cos(w) * .152, .035, z + Math.Sin(w) * .152), .036 + .010 * Sculpt.Dice(k, seed), .038 + .016 * Sculpt.Dice(seed, k), k + seed * 11); }
            for (int k = 0; k < 7; k++) { double w = k * 2.4, r = .085 + .040 * Sculpt.Dice(k, 3); Courtyard.Tuft(m, x + Math.Cos(w) * r, .042, z + Math.Sin(w) * r, .060 + .030 * Sculpt.Dice(k, 5), 5, C(.22, .42, .06), k + seed); }
        }

        // lanterns of paper on a string: from the tree to the front pole, and from there to the middle of the awning's edge
        static void Lights(Sculpt m, int side)
        {
            double[] tree = C(side * .565, 1.02, -.600), pole = C(side * .668, .815, .365), mid = C(0, .765, .388); int n = 0;
            foreach (var (a, b, sag, many) in new[] { (tree, pole, .10, 4), (pole, mid, .055, 2) })
            {
                double[] On(double t) => C(a[0] + (b[0] - a[0]) * t + (a == tree ? side * .10 * Math.Sin(Math.PI * t) : 0), a[1] + (b[1] - a[1]) * t - 4 * sag * t * (1 - t), a[2] + (b[2] - a[2]) * t); var line = new double[11][]; var thin = new double[11]; for (int k = 0; k <= 10; k++) { line[k] = On(k / 10.0); thin[k] = .0042; } m.Stick(line, thin, ROPE, t => .9, 4);
                for (int k = 0; k < many; k++) { var o = On((k + (many == 2 ? .62 : .5)) / many); Lantern(m, o, .040 + .006 * Sculpt.Dice(k, side + 3), n++ % 2 == 0 ? PAPER : ROSE); }
            }
        }
        internal static void Lantern(Sculpt m, double[] at, double r, double[] c)
        {
            const int S = 14, U = 8; double x = at[0], y = at[1] - .022 - r * .92, z = at[2]; m.Stick(new[] { at, C(x, y + r * .86, z) }, new[] { .0028, .0028 }, ROPE, t => .8, 4); int from = m.Count;
            for (int u = 0; u <= U; u++) for (int k = 0; k < S; k++) { double a = Math.PI * (.12 + .76 * u / U), w = 2 * Math.PI * k / S, rib = 1 - .05 * (u & 1), o = Math.Sin(a) * r * rib; m.Corner(C(x + Math.Cos(w) * o, y + Math.Cos(a) * r * .92, z + Math.Sin(w) * o), C(Math.Cos(w) * Math.Sin(a), Math.Cos(a) + ((u & 1) == 0 ? .25 : -.25), Math.Sin(w) * Math.Sin(a)), c); }
            for (int u = 0; u < U; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            foreach (int e in new[] { -1, 1 }) Ornaments.Lathe(m, x, z, new[] { r * .40, y + e * r * .83 - .005, r * .43, y + e * r * .83, r * .40, y + e * r * .83 + .005, 0, y + e * r * .83 + .006 }, LOG, 12); m.Stick(new[] { C(x, y - r * .85, z), C(x + .002, y - r * .85 - .034, z) }, new[] { .0035, .0075 }, RED, t => 1, 5);
        }

        // a cloth on a table: it lies flat, falls over the edge in folds and has a red border
        internal static void Linen(Sculpt m, double x, double y, double z, double a, double b, double seed)
        {
            const int N = 72; double[] r = { .55, .97, 1.0, 1.015, 1.03, 1.045, 1.055 }, h = { 0, 0, -.006, -.040, -.060, -.076, -.100 }; int from = m.Count, first = m.Tri.Count;
            for (int u = 0; u < r.Length; u++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * (k + .5) / N, co = Math.Cos(w), si = Math.Sin(w), box = 1 / Math.Pow(Math.Pow(Math.Abs(co), 14) + Math.Pow(Math.Abs(si), 14), 1 / 14.0), px = co * box * a * (1 + (r[u] - 1) * (u > 2 ? .28 / a : 1)), pz = si * box * b * (1 + (r[u] - 1) * (u > 2 ? .28 / b : 1)), corner = Math.Pow(Math.Abs(Math.Sin(2 * Math.Atan2(pz / b, px / a))), 6), fold = u < 3 ? 0 : (.004 + .009 * (u - 2) / 4) * Math.Sin(w * 17 + seed) + .012 * (u - 2) / 4 * corner; var g = Math.Abs(px) / a > Math.Abs(pz) / b ? C(Math.Sign(px), 0, 0) : C(0, 0, Math.Sign(pz));
                m.Corner(C(x + px + g[0] * fold, y + h[u] - (u > 3 ? .012 * corner : 0), z + pz + g[2] * fold), C(co, u < 2 ? 5 : .2, si), u == 4 || u == 5 ? RED : LINEN, 1.02 - .015 * u + .03 * (u > 2 ? Math.Sin(w * 17 + seed) : 0));
            }
            int mid = m.Corner(C(x, y, z), C(0, 1, 0), LINEN, 1.02); for (int k = 0; k < N; k++) m.Face(mid, from + k, from + (k + 1) % N); for (int u = 0; u + 1 < r.Length; u++) for (int k = 0; k < N; k++) { int i = from + u * N + k, j = from + u * N + (k + 1) % N; m.Face(i, j, i + N); m.Face(j, j + N, i + N); } m.Light(from, first);
        }

        // what stands on the tables: a pie, jugs and cups, a bowl of fruit, a tureen; a plate for everyone who sits there
        static void Dish(Sculpt m, int side, double x, double y, double z, int place)
        {
            foreach (int e in new[] { -1, 1 }) { double px = x + e * .148, pz = z + .03 * Math.Sin(place * 3 + e); Ornaments.Lathe(m, px, pz, new[] { .016, y, .034, y + .004, .036, y + .0065, .024, y + .0045 }, CHINA, 14); Ornaments.Disc(m, C(px, y + .0046, pz), .0245, CHINA, C(.78, .75, .68), 14); Ornaments.Hoop(m, C(px, y + .0072, pz), .029, .033, side < 0 ? BLUE : RED, 14); }
            int what = side < 0 ? place : 3 + place; if (what == 0) Pie(m, x, y, z); else if (what == 1 || what == 5) Jug(m, x, y, z, what == 1 ? CLAY : BLUE, what); else if (what == 2) Basket(m, x, y, z); else if (what == 3) Loaves(m, x, y, z); else Tureen(m, x, y, z);
        }
        internal static void Pie(Sculpt m, double x, double y, double z)
        {
            Ornaments.Lathe(m, x, z, new[] { .058, y, .074, y + .022, .078, y + .024, .076, y + .029, .068, y + .031, .062, y + .026 }, CRUST, 26, 0, .22); Ornaments.Disc(m, C(x, y + .0262, z), .065, JAM, C(.44, .02, .03), 22);
            for (int s = 0; s < 2; s++) for (int k = -2; k <= 2; k++) { double o = k * .023, l = Math.Sqrt(.064 * .064 - o * o), t = .6 + s * Math.PI / 2, co = Math.Cos(t), si = Math.Sin(t); m.Stick(new[] { C(x + co * -l - si * o, y + .029, z + si * -l + co * o), C(x - si * o, y + .033 + s * .002, z + co * o), C(x + co * l - si * o, y + .029, z + si * l + co * o) }, new[] { .0045, .0055, .0045 }, CRUST, q => 1.12, 5); }
        }
        internal static void Jug(Sculpt m, double x, double y, double z, double[] c, double seed)
        {
            double a = seed * 2.1, co = Math.Cos(a), si = Math.Sin(a); Ornaments.Lathe(m, x, z, new[] { .026, y, .038, y + .016, .042, y + .036, .036, y + .060, .021, y + .078, .020, y + .092, .027, y + .102, .023, y + .102, .016, y + .090 }, c, 18, .30); Ornaments.Hoop(m, C(x, y + .090, z), 0, .0165, C(.30, .10, .06), 12);
            m.Stick(new[] { C(x + co * .020, y + .094, z + si * .020), C(x + co * .048, y + .088, z + si * .048), C(x + co * .056, y + .062, z + si * .056), C(x + co * .038, y + .038, z + si * .038) }, new[] { .0050, .0055, .0055, .0045 }, c, t => .95, 6);
            for (int k = 0; k < 3; k++) { double w = a + 1.6 + k * 1.2, px = x + Math.Cos(w) * .066, pz = z + Math.Sin(w) * .066; Ornaments.Lathe(m, px, pz, new[] { .011, y, .0145, y + .010, .0150, y + .026, .0125, y + .026, .0115, y + .020 }, k == 1 ? CHINA : c, 12, .2); Ornaments.Disc(m, C(px, y + .0205, pz), .0118, C(.46, .16, .03), C(.36, .11, .02), 12); }
        }
        internal static void Basket(Sculpt m, double x, double y, double z)
        {
            const int S = 22, R = 5; int from = m.Count; for (int u = 0; u <= R; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S, over = ((u + k) & 1) == 0 ? 1 : -1, far = .050 + .024 * u / R + over * .0022; m.Corner(C(x + Math.Cos(w) * far, y + .040 * u / R, z + Math.Sin(w) * far), C(Math.Cos(w), .2 * over, Math.Sin(w)), ROPE, over > 0 ? .92 : .52); } for (int u = 0; u < R; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
            Ornaments.Lathe(m, x, z, new[] { .078, y + .036, .080, y + .041, .074, y + .044, .069, y + .036 }, ROPE, S, 0, .3); Ornaments.Disc(m, C(x, y + .034, z), .071, C(.16, .08, .03), null, 16);
            for (int k = 0; k < 13; k++) { double w = k * 2.4, r = k == 0 ? 0 : k < 5 ? .026 : .052, h = k == 0 ? .066 : k < 5 ? .056 : .044, s = .0165 + .004 * Sculpt.Dice(k, 3); Fittings.Ball(m, C(x + Math.Cos(w) * r, y + h, z + Math.Sin(w) * r), s, FRUIT[k % 4 == 3 ? 3 : (k * 2 + k / 4) % 3], 9, 6); if (k % 2 == 0) m.Stick(new[] { C(x + Math.Cos(w) * r, y + h + s * .9, z + Math.Sin(w) * r), C(x + Math.Cos(w) * r + .003, y + h + s * 1.45, z + Math.Sin(w) * r) }, new[] { .0016, .0012 }, BARK, t => 1, 4); }
        }
        static void Loaves(Sculpt m, double x, double y, double z)
        {
            Ornaments.Lathe(m, x, z, new[] { .080, y, .083, y + .003, .083, y + .009, .080, y + .011 }, PALE, 24, .1); Ornaments.Disc(m, C(x, y + .011, z), .081, C(PALE[0] * 1.1, PALE[1] * 1.1, PALE[2] * 1.1), PALE, 24);
            for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * k / 5 + .3; bool top = k == 4; double px = x + (top ? 0 : Math.Cos(Math.PI * k / 2 + .4) * .040), pz = z + (top ? 0 : Math.Sin(Math.PI * k / 2 + .4) * .040), h = y + .010 + (top ? .020 : 0); Bun(m, px, h, pz, .034, w); }
        }
        // a round bun: brown on top, floury below, a cross cut in it
        internal static void Bun(Sculpt m, double x, double y, double z, double r, double turn)
        {
            const int A = 18, U = 7; int from = m.Count, first = m.Tri.Count; double[] flour = { .90, .70, .40 };
            for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double t = u / (double)U, w = 2 * Math.PI * k / A, e = u == 0 ? .84 : Math.Sqrt(Math.Max(0, 1 - Math.Pow(t, 2.4))), px = Math.Cos(w) * e, pz = Math.Sin(w) * e, a = Math.Abs(px * Math.Cos(turn) + pz * Math.Sin(turn)), b = Math.Abs(pz * Math.Cos(turn) - px * Math.Sin(turn)), cut = t > .5 ? Math.Max(0, 1 - Math.Min(a, b) / .13) : 0; m.Corner(C(x + px * r, y + r * .92 * t * (1 - .08 * cut), z + pz * r), C(px, .1, pz), Mix(CRUST, flour, Math.Min(1, cut + Math.Max(0, .3 - t) * 1.6)), .88 + .22 * t); }
            for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int i = from + u * A + k, j = from + u * A + (k + 1) % A; m.Face(i, j, i + A); m.Face(j, j + A, i + A); } m.Light(from, first);
        }
        static void Tureen(Sculpt m, double x, double y, double z)
        {
            Ornaments.Lathe(m, x, z, new[] { .034, y, .036, y + .006, .030, y + .010, .056, y + .024, .070, y + .042, .073, y + .054, .076, y + .057, .072, y + .060, .066, y + .052 }, CHINA, 24, .2); Ornaments.Lathe(m, x, z, new[] { .0655, y + .036, .0715, y + .044 }, BLUE, 24, .1); Ornaments.Disc(m, C(x, y + .0525, z), .0675, C(.80, .34, .06), C(.66, .24, .04), 22);
            for (int k = 0; k < 9; k++) { double w = k * 2.4, r = .012 + .012 * Math.Sqrt(k) * 1.3; if (k % 3 == 0) Ornaments.Egg(m, C(x + Math.Cos(w) * r, y + .0535, z + Math.Sin(w) * r), C(.009, .005, .008), C(.90, .50, .08), 8, 4); else Crowns.Blade(m, C(x + Math.Cos(w) * r, y + .0545, z + Math.Sin(w) * r), C(Math.Cos(w * 3), .05, Math.Sin(w * 3)), C(0, 1, 0), .016, C(.20, .46, .06), 1); }
            m.Stick(new[] { C(x + .010, y + .050, z - .012), C(x + .052, y + .078, z - .040), C(x + .086, y + .108, z - .062) }, new[] { .0055, .0045, .0050 }, PALE, t => 1.05, 6); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(x - .014, y + .046, z + e * .070), C(x, y + .050, z + e * .086), C(x + .014, y + .046, z + e * .070) }, new[] { .005, .0055, .005 }, CHINA, t => .95, 6);
        }

        // ---- the weavers' fair
        internal static bool Fair(Sculpt m, Sculpt.Part q)
        {
            if (Pleasures.Poles(m, q)) return true; double x = q.Mid(0), z = q.Mid(2);
            if (q.Faces == 12 && Math.Abs(q.Half(0) - .06) < .004 && q.Half(1) < .02) { int k = (int)Math.Round((Math.Abs(x) - .17) / .14); Roll(m, x, x < 0 ? 3 - k : k, (x < 0 ? 3 - k : k) + (x < 0 ? 0 : 5)); return true; }
            if (q.Faces != 30) return false; int which = (int)Math.Round(x / .42) + 1; if (q.Half(1) > .05) Vat(m, x, .036, z, q.Half(0), .222, CLOTH[which == 0 ? 0 : which == 1 ? 2 : 1], which); return true;
        }

        // a roll of cloth on the counter, unrolled over its edge; behind it folded pieces of another colour
        static void Roll(Sculpt m, double x, int column, int kind)
        {
            const double TOP = .372, Z = -.058, R = .043, HALF = .058, EDGE = .066; var c = CLOTH[column]; var other = kind % 3 == 0 ? CREAM : kind % 3 == 1 ? CLOTH[(column + 1) % 4] : CLOTH[(column + 2) % 4];
            double[] Paint(double v, double s)      // v: across the cloth, 0 to 1; s: along it
            {
                switch (kind % 4)
                {
                    case 0: return Math.Abs(v - .5) > .34 && Math.Abs(v - .5) < .43 ? other : c;                    // a stripe at either edge
                    case 1: return (Math.Floor(s * 26) + Math.Floor(v * 6)) % 2 == 0 ? c : Mix(c, other, .75);      // checks
                    case 2: { double a = s * 26 % 1 - .5, b = v * 4 % 1 - .5; return a * a + b * b < .07 ? other : c; } // dots
                    default: return Math.Sin(s * 82) > .35 ? other : c;                                            // bands
                }
            }
            // the roll: turns of cloth to be seen at its ends, a core of wood
            const int S = 16, V = 12, TURNS = 4; int from = m.Count;      // step U1065: eight of these were most of the ground
             for (int k = 0; k <= S; k++) for (int j = 0; j <= V; j++) { double w = 2 * Math.PI * k / S; m.Corner(C(x + (j * 2.0 / V - 1) * HALF, TOP + R + Math.Cos(w) * R, Z + Math.Sin(w) * R), C(0, Math.Cos(w), Math.Sin(w)), Paint((double)j / V, k * R * 2 * Math.PI / S), .98 + .10 * Math.Cos(w)); }
            for (int k = 0; k < S; k++) for (int j = 0; j < V; j++) { int a = from + k * (V + 1) + j; m.Face(a, a + 1, a + V + 1); m.Face(a + 1, a + V + 2, a + V + 1); }
            foreach (int e in new[] { -1, 1 }) { int o = m.Count; double px = x + e * HALF; var g = C(e, 0, 0); for (int u = 0; u < TURNS; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S, r = R * (.22 + .78 * (u + (double)k / S * .9) / (TURNS - .1)); r = Math.Min(r, R); m.Corner(C(px + e * (u == TURNS - 1 ? 0 : .0015), TOP + R + Math.Cos(w) * r, Z + Math.Sin(w) * r), g, u % 2 == 0 ? c : C(c[0] * .62, c[1] * .62, c[2] * .62), 1); } for (int u = 0; u + 1 < TURNS; u++) for (int k = 0; k < S; k++) { int a = o + u * S + k, b = o + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } Fittings.Drum(m, C(px - e * .002, TOP + R, Z), g, .010, .0105, .0095, PALE, 10); }
            // what is unrolled: along the counter, round its edge and down, a little wavy at the end
            double drop = .105 + .045 * Sculpt.Dice(kind, 7); double[] At(double u, double v)
            {
                double flat = EDGE - Z, s = u * (flat + drop), wave = Math.Sin(v * 9 + kind), px = x + (v * 2 - 1) * HALF * .985; if (s < flat - .010) return C(px, TOP + .0035 + .0025 * wave * s / flat, Z + s); double t = (s - flat + .010) / (drop + .010), bend = Math.Min(1, t * 5); return C(px + .004 * Math.Sin(kind) * t, TOP + .0035 + .0025 * wave * (1 - bend) - (drop) * t, EDGE - .010 + .016 * bend + (.0015 + .008 * t) * wave * bend + .010 * t);
            }
            Trinkets.Sheet(m, 10, 12, At, (u, v) => Paint(v, .30 + u * (EDGE - Z + drop)), .70); for (int k = 0; k < 7; k++) { double v = (k + .5) / 7; var f = At(1, v); m.Stick(new[] { C(f[0], f[1] + .003, f[2]), C(f[0] + .001, f[1] - .016, f[2] + .001) }, new[] { .0036, .0018 }, other == CREAM ? CREAM : c, t => 1, 4); }
            var back = CLOTH[(column + 2 + kind / 4) % 4]; for (int k = 0; k < 2 + kind % 2; k++) Pleasures.Cushion(m, x, TOP - .002 + k * .0225, -.175, .055, .050, k % 2 == 0 ? back : kind % 2 == 0 ? CREAM : CLOTH[(column + 3) % 4], kind * 7 + k * 3 + x);
        }

        // a vat of staves and hoops with dye in it; in the middle one a paddle, on the rim of the others a cloth that drips
        internal static void Vat(Sculpt m, double x, double low, double z, double r, double high, double[] dye, int which)
        {
            const int N = 18; double h = high + .030 - low; double[] Side(double u) => C(r * (.88 + .10 * u + .045 * Math.Sin(Math.PI * u)), low + h * u);
            for (int k = 0; k < N; k++)
            {
                int from = m.Count; double light = .82 + .36 * Sculpt.Dice(k, which + 3), up = .008 * Sculpt.Dice(k, which + 9), gap = .012; for (int u = 0; u <= 4; u++) for (int e = 0; e < 3; e++) { double w = 2 * Math.PI * (k + (e == 0 ? gap * N / 6.28 : e == 1 ? .5 : 1 - gap * N / 6.28)) / N; var p = Side(u / 4.0); m.Corner(C(x + Math.Cos(w) * p[0], p[1] + (u == 4 ? up : 0), z + Math.Sin(w) * p[0]), C(Math.Cos(w), .05, Math.Sin(w)), WOOD, light * (e == 1 ? 1.06 : .86) * (.86 + .18 * u / 4)); }
                for (int u = 0; u < 4; u++) for (int e = 0; e < 2; e++) { int a = from + u * 3 + e; m.Face(a, a + 1, a + 3); m.Face(a + 1, a + 4, a + 3); }
                // its end: where the stave was sawn, and its inner side stained by the dye
                int top = m.Count; double wide = Side(1)[0]; for (int e = 0; e < 2; e++) { double w = 2 * Math.PI * (k + (e == 0 ? .04 : .96)) / N; foreach (double q in new[] { wide, wide - .022 }) m.Corner(C(x + Math.Cos(w) * q, low + h + up, z + Math.Sin(w) * q), C(0, 1, 0), PALE, light * 1.02); } m.Face(top, top + 1, top + 2); m.Face(top + 1, top + 3, top + 2);
                int ins = m.Count; for (int e = 0; e < 2; e++) { double w = 2 * Math.PI * (k + e) / N; m.Corner(C(x + Math.Cos(w) * (wide - .022), low + h + up, z + Math.Sin(w) * (wide - .022)), C(-Math.Cos(w), 0, -Math.Sin(w)), Mix(WOOD, dye, .45), .9); m.Corner(C(x + Math.Cos(w) * (wide - .026), high - .012, z + Math.Sin(w) * (wide - .026)), C(-Math.Cos(w), 0, -Math.Sin(w)), Mix(WOOD, dye, .85), .7); } m.Face(ins, ins + 1, ins + 2); m.Face(ins + 1, ins + 3, ins + 2);
            }
            Ornaments.Lathe(m, x, z, new[] { Side(0)[0] - .004, low + .001, Side(1)[0] - .010, low + h - .012 }, LOG, N, 0, .1);                                          // dark between the staves
            foreach (double u in new[] { .14, .80 }) { double o = Side(u)[0]; Ornaments.Lathe(m, x, z, new[] { o - .002, low + h * u - .013, o + .0055, low + h * u - .012, o + .0065, low + h * u + .012, o - .002, low + h * u + .013 }, IRON, 24, .55); }
            double wet = high - .006, rim = Side(1)[0] - .024; var deep = C(dye[0] * .62, dye[1] * .62, dye[2] * .62); int mid = m.Corner(C(x, wet, z), C(0, 1, 0), dye, 1); const int A = 26, U = 6; for (int u = 1; u <= U; u++) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A, q = rim * u / U, swirl = Math.Sin(w * 2 + u * 1.1 + which); m.Corner(C(x + Math.Cos(w) * q, wet + .0022 * swirl, z + Math.Sin(w) * q), C(.10 * Math.Cos(w * 2 + u), 1, .10 * Math.Sin(w * 2 + u)), Mix(dye, u == U ? deep : swirl > .45 ? C(Math.Min(1, dye[0] * 1.35 + .06), Math.Min(1, dye[1] * 1.35 + .06), Math.Min(1, dye[2] * 1.35 + .06)) : deep, u == U ? .8 : swirl > .45 ? .75 : .30)); }
            for (int k = 0; k < A; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % A); for (int u = 0; u + 1 < U; u++) for (int k = 0; k < A; k++) { int a = mid + 1 + u * A + k, b = mid + 1 + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); }
            if (which == 1) { m.Stick(new[] { C(x - .035, wet - .02, z + .030), C(x + .060, wet + .115, z - .050), C(x + .150, wet + .245, z - .125) }, new[] { .0125, .0110, .0120 }, PALE, t => 1.02, 8); return; }
            double way = which == 0 ? 2.35 : .75, c0 = Math.Cos(way), s0 = Math.Sin(way), edge = Side(1)[0], over = low + h + .012; double[] Wet(double u, double v)
            {
                double s = (u * 1.0 - .30) * .24, a = (v - .5) * .150, wave = Math.Sin(v * 13 + which) * (.004 + .008 * Math.Abs(u - .3)); double o, y; if (s < 0) { o = edge - .016 + s * .75; y = over + s * .85; } else { double t = Math.Min(1, s / .03); o = edge - .016 + .036 * Math.Sin(t * Math.PI / 2) + .012 * u; y = over + .004 * Math.Sin(t * Math.PI) - Math.Max(0, s - .012); } o += wave; return C(x + c0 * o - s0 * a, y, z + s0 * o + c0 * a);
            }
            Trinkets.Sheet(m, 14, 12, Wet, (u, v) => Mix(dye, deep, .25 + .25 * Math.Sin(v * 13 + which)), .75);
        }
    }
}
