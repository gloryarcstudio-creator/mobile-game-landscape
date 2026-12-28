// Step U790: the three monuments of the islands, which the voyages lead to: the circle of the solstice, the sanctuary of the tide, the observatory of the stars. They were stacked from plain boxes, brown as
// wood. Now they are of hewn stone, drawn with the rock of the slopes (Shaders/Stone: moss in the meadows, snow on the peak), and what the study of a monument brings back can be seen: until then two lintels
// lie in the grass, the bowl is dry, the sphere has fallen from its pedestal; afterwards the bronze sun, the water and the sphere are in their places, with lamps that are lit in the evening.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Monuments
    {
        public static readonly string[] KEYS = { "solstice", "tide", "stars" };          // as in IslandCampaign.Wonders
        // its stones; those before and after it was studied; and what is no stone, before and after
        public enum Of { Stone, Fallen, Raised, Wild, Restored }

        public static bool Make(string key, Of part, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); if (key == "solstice") Circle(m, part); else if (key == "tide") Sanctuary(m, part); else if (key == "stars") Observatory(m, part); else if (key == ARCH) { if (part == Of.Stone) GardenStones(m); else if (part == Of.Wild) GardenRoses(m); } else if (!Old(m, key, part)) return false; return tri.Count > 0;
        }

        // the trees before a monument, seen from where the camera looks at first, are young ones: a grown tree hid all of it. 1: any other tree
        public const double SAPLING = .46;
        public static double Young(int i, int j) { foreach (var w in IslandCampaign.Wonders) { int x = i - w.X, z = j - w.Z; if (Math.Abs(x) <= 2 && z >= -1 && z <= 4) return SAPLING; } return 1; }

        static double[] C(params double[] c) => c;
        static readonly double[] ROCK = { .92, .90, .86 }, PALE = { 1, .97, .90 }, DARK = { .66, .64, .62 }, JADE = { .52, .80, .72 }, BRONZE = { .72, .42, .10 }, GOLD = { .92, .66, .18 }, WATER = { .05, .44, .52 }, FOAM = { .62, .86, .84 }, BLUE = { .05, .20, .50 }, CREAM = { .88, .82, .68 }, IVY = { .16, .36, .05 }, GRASS = { .22, .42, .06 }, DRY = { .50, .46, .16 }, CLAY = { .60, .23, .09 }, SAND = { .84, .66, .38 }, WEED = { .20, .22, .05 };

        // ---- stones
        static double Bumpy(double a, double b, double seed) => .5 * Math.Sin(a * 2.1 + seed) * Math.Sin(b * 5.3 + seed * 1.7) + .5 * Math.Sin(a * 3.7 - b * 8.1 + seed * 2.3);
        // a hewn stone from a to b; side: the way of its width; half so wide and so deep at either end
        static void Hewn(Sculpt m, double[] a, double[] b, double[] side, double w0, double d0, double w1, double d1, double[] c, double seed)
        {
            const int N = 16; double[] at = { 0, .035, .18, .40, .62, .82, .955, 1 }, full = { .84, 1, 1, 1, 1, 1, .98, .80 }; var way = Sculpt.Less(b, a); double len = Math.Sqrt(Rounding.Dot(way, way)); var d = Sculpt.Unit(way); double q = Rounding.Dot(side, d); side = Sculpt.Unit(C(side[0] - d[0] * q, side[1] - d[1] * q, side[2] - d[2] * q)); var deep = Rounding.Cross(d, side); int from = m.Count, first = m.Tri.Count; double own = .88 + .20 * Sculpt.Dice(seed, 3);
            for (int u = 0; u < at.Length; u++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * (k + .5) / N, co = Math.Cos(w), si = Math.Sin(w), box = 1 / Math.Pow(Math.Pow(Math.Abs(co), 6) + Math.Pow(Math.Abs(si), 6), 1 / 6.0), t = at[u], r = full[u] * (1 + .045 * Bumpy(w, t * 1.4, seed) + .035 * (Sculpt.Dice(k + seed * 3, u) - .5)), x = co * box * r * (w0 + (w1 - w0) * t), z = si * box * r * (d0 + (d1 - d0) * t), y = t * len + (u == at.Length - 1 || u == 0 ? 0 : Math.Min(.012, len * .06) * (Sculpt.Dice(k, seed + u) - .5));
                double edge = Math.Abs(Math.Abs(co) - Math.Abs(si)) < .32 ? 1.10 : .97; m.Corner(C(a[0] + d[0] * y + side[0] * x + deep[0] * z, a[1] + d[1] * y + side[1] * x + deep[1] * z, a[2] + d[2] * y + side[2] * x + deep[2] * z), C(side[0] * co + deep[0] * si, side[1] * co + deep[1] * si, side[2] * co + deep[2] * si), c, own * edge * (u == 0 ? .80 : u >= 6 ? 1.08 : 1) * (.93 + .12 * Sculpt.Dice(seed + k * 5, u + 7)));
            }
            for (int u = 0; u + 1 < at.Length; u++) for (int k = 0; k < N; k++) { int i = from + u * N + k, j = from + u * N + (k + 1) % N; m.Face(i, j, i + N); m.Face(j, j + N, i + N); }
            for (int e = 0; e < 2; e++) { int row = from + (e == 0 ? 0 : at.Length - 1) * N, mid = m.Corner(C(a[0] + d[0] * len * e, a[1] + d[1] * len * e, a[2] + d[2] * len * e), C(d[0] * (e * 2 - 1), d[1] * (e * 2 - 1), d[2] * (e * 2 - 1)), c, own * 1.04); for (int k = 0; k < N; k++) m.Face(mid, row + k, row + (k + 1) % N); }
            m.Light(from, first);
        }
        // a block that lies: (x, z) its middle, (ox, oz) the way it looks, half so long across that and half so deep along it, from y0 up to y1
        static void Block(Sculpt m, double x, double z, double ox, double oz, double along, double deep, double y0, double y1, double[] c, double seed)
        {
            const int N = 16; double edge = Math.Min(.022, (y1 - y0) * .3), own = .86 + .24 * Sculpt.Dice(seed, 5), tilt = .010 * (Sculpt.Dice(seed, 9) - .5); double[] y = { y0, y1 - edge * 2, y1 - edge * .5, y1 }, r = { 1, 1, .97, 1 - edge * .8 / Math.Min(along, deep) }; int from = m.Count, first = m.Tri.Count;
            for (int u = 0; u < 4; u++) for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * (k + .5) / N, co = Math.Cos(w), si = Math.Sin(w), box = 1 / Math.Pow(Math.Pow(Math.Abs(co), 9) + Math.Pow(Math.Abs(si), 9), 1 / 9.0), e = r[u] * (.985 + .03 * Sculpt.Dice(seed * 3 + k, 11)), a = co * box * along * e, d = si * box * deep * e;
                m.Corner(C(x - oz * a + ox * d, y[u] + (u > 0 ? tilt * co + .006 * (Sculpt.Dice(seed + k, u) - .5) : 0), z + ox * a + oz * d), C(-oz * co + ox * si, u * .7, ox * co + oz * si), c, own * (u == 0 ? .78 : u == 2 ? 1.12 : .98) * (.94 + .12 * Sculpt.Dice(seed + k * 7, 13)));
            }
            for (int u = 0; u < 3; u++) for (int k = 0; k < N; k++) { int i = from + u * N + k, j = from + u * N + (k + 1) % N; m.Face(i, j, i + N); m.Face(j, j + N, i + N); }
            int mid = m.Corner(C(x, y1 + .003, z), C(0, 1, 0), c, own); for (int k = 0; k < N; k++) m.Face(mid, from + 3 * N + k, from + 3 * N + (k + 1) % N); m.Light(from, first);
        }
        // a ring of such blocks round the middle, from r0 to r1
        static void Round(Sculpt m, double r0, double r1, int n, double y0, double y1, double[] c, double seed, double turn = 0) { for (int k = 0; k < n; k++) { double w = 2 * Math.PI * (k + .5) / n + turn, r = (r0 + r1) / 2; Block(m, Math.Cos(w) * r, Math.Sin(w) * r, Math.Cos(w), Math.Sin(w), Math.PI * r / n - .004, (r1 - r0) / 2 - .003, y0, y1 + .010 * (Sculpt.Dice(k, seed) - .5), Sculpt.Dice(k, seed + 1) < .3 ? PALE : c, seed * 31 + k); } }
        static double[] At(double r, double a, double y) => C(Math.Cos(a) * r, y, Math.Sin(a) * r);

        // ---- small things
        // a ring of metal in the plane of u and v
        static void Hoop(Sculpt m, double[] o, double[] u, double[] v, double r, double wide, double thick, double[] c, double from0 = 0, double to = 1)
        {
            const int N = 40, S = 6; u = Sculpt.Unit(u); double q = Rounding.Dot(u, v); v = Sculpt.Unit(C(v[0] - u[0] * q, v[1] - u[1] * q, v[2] - u[2] * q)); var g = Rounding.Cross(u, v); bool whole = to - from0 > .999; int n = whole ? N : N + 1, from = m.Count;
            for (int k = 0; k < n; k++) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * (from0 + (to - from0) * k / N), a = 2 * Math.PI * (s + .5) / S, co = Math.Cos(w), si = Math.Sin(w), o1 = Math.Cos(a), o2 = Math.Sin(a); var e = C(u[0] * co + v[0] * si, u[1] * co + v[1] * si, u[2] * co + v[2] * si); m.Corner(C(o[0] + e[0] * (r + o1 * thick) + g[0] * o2 * wide, o[1] + e[1] * (r + o1 * thick) + g[1] * o2 * wide, o[2] + e[2] * (r + o1 * thick) + g[2] * o2 * wide), C(e[0] * o1 + g[0] * o2, e[1] * o1 + g[1] * o2, e[2] * o1 + g[2] * o2), c, .88 + .30 * Math.Pow(Math.Abs(Math.Cos(w * 2 + 1)), 6)); }
            for (int k = 0; k < (whole ? N : N); k++) for (int s = 0; s < S; s++) { int a = from + k * S + s, b = from + (k + 1) % n * S + s, a1 = from + k * S + (s + 1) % S, b1 = from + (k + 1) % n * S + (s + 1) % S; m.Face(a, b, a1); m.Face(b, b1, a1); }
        }
        // a flat star with four or more points, a little raised in the middle; g: the way it looks
        static void Star(Sculpt m, double[] o, double[] u, double[] v, double r, double inner, int points, double[] c, double light = 1)
        {
            var g = Sculpt.Unit(Rounding.Cross(v, u)); for (int side = 0; side < 2; side++) { double s = side == 0 ? 1 : -1; int mid = m.Corner(C(o[0] + g[0] * s * r * .16, o[1] + g[1] * s * r * .16, o[2] + g[2] * s * r * .16), C(g[0] * s, g[1] * s, g[2] * s), c, light); for (int k = 0; k < points * 2; k++) { double w = Math.PI * k / points, q = (k & 1) == 0 ? r : r * inner; m.Corner(C(o[0] + (u[0] * Math.Cos(w) + v[0] * Math.Sin(w)) * q, o[1] + (u[1] * Math.Cos(w) + v[1] * Math.Sin(w)) * q, o[2] + (u[2] * Math.Cos(w) + v[2] * Math.Sin(w)) * q), C(g[0] * s, g[1] * s, g[2] * s), c, light); } for (int k = 0; k < points * 2; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % (points * 2)); }
        }
        // a clay lamp with a flame in it, lit in the evening
        static void Lamp(Sculpt m, double x, double y, double z, double r)
        {
            Ornaments.Lathe(m, x, z, new[] { r * .55, y, r * .95, y + r * .30, r, y + r * .62, r * .84, y + r * .95, r * .74, y + r * .90, r * .72, y + r * .70 }, CLAY, 14, .25); int from = m.Count; const int S = 10, U = 5; for (int u = 0; u <= U; u++) for (int k = 0; k < S; k++) { double t = (double)u / U, w = 2 * Math.PI * k / S, o = r * .62 * Math.Sin(Math.PI * (.32 + .66 * t)); m.Corner(C(x + Math.Cos(w) * o, y + r * (.72 + 1.15 * t), z + Math.Sin(w) * o), C(Math.Cos(w), .5, Math.Sin(w)), Festivities.PAPER); }
            for (int u = 0; u < U; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
        }
        // leaves that climb from a to b on a stone; g: the way out of it
        internal static void Ivy(Sculpt m, double[] a, double[] b, double[] g, double wide, int n, double seed)
        {
            var side = Sculpt.Unit(Rounding.Cross(Sculpt.Less(b, a), g)); for (int k = 0; k < n; k++) { double t = Sculpt.Dice(k, seed), s = (Sculpt.Dice(k, seed + 1) - .5) * wide * (1.1 - .7 * t), w = Sculpt.Dice(k, seed + 2) * 6.283; var o = C(a[0] + (b[0] - a[0]) * t + side[0] * s + g[0] * .012, a[1] + (b[1] - a[1]) * t + .014 * Math.Sin(s * 40), a[2] + (b[2] - a[2]) * t + side[2] * s + g[2] * .012); Crowns.Blade(m, o, Sculpt.Unit(C(side[0] * Math.Cos(w) + g[0] * .35, Math.Sin(w) * .8 - .3, side[2] * Math.Cos(w) + g[2] * .35)), g, .052 + .026 * Sculpt.Dice(k, seed + 3), IVY, .75 + .55 * Sculpt.Dice(k, seed + 4)); }
        }

        // ---- the circle of the solstice: eight gates, an altar in the middle, slabs along the way of the light
        const double GATE = 1.10, FIRST = .15; static double Way(int k) => FIRST + k * Math.PI / 4; static double High(int k) => .80 + .13 * Sculpt.Dice(k, 71) + (k % 4 == 0 ? .10 : 0);
        static readonly int[] BARE = { 1, 5 };                                         // the two gates whose lintels lie on the ground before they are studied
        static void Upright(Sculpt m, int k, int s, double lean = 0) { double a = Way(k) + s * .168, h = High(k), t = lean * .30; var o = C(Math.Cos(a), 0, Math.Sin(a)); var side = C(-o[2], 0, o[0]); Hewn(m, At(GATE, a, -.22), C(o[0] * (GATE + .012 + t) + side[0] * lean * .10, h * (1 - Math.Abs(lean) * .06), o[2] * (GATE + .012 + t) + side[2] * lean * .10), side, .094, .078, .080, .066, k % 4 == 0 ? PALE : ROCK, k * 7 + s + 3); }
        static void Lintel(Sculpt m, int k) { double a = Way(k), h = High(k) + .062; var o = C(Math.Cos(a), 0, Math.Sin(a)); var side = C(-o[2], 0, o[0]); double l = .315; Hewn(m, C(o[0] * (GATE - .01) - side[0] * l, h + .004 * (k % 3), o[2] * (GATE - .01) - side[2] * l), C(o[0] * (GATE - .01) + side[0] * l, h, o[2] * (GATE - .01) + side[2] * l), C(0, 1, 0), .068, .088, .064, .084, k % 4 == 0 ? PALE : ROCK, k * 5 + 60); }
        static void Circle(Sculpt m, Of part)
        {
            if (part == Of.Stone)
            {
                for (int k = 0; k < 8; k++) { bool bare = Array.IndexOf(BARE, k) >= 0; Upright(m, k, -1); if (!bare || k != BARE[0]) Upright(m, k, 1); if (!bare) Lintel(m, k); }
                Round(m, .24, .41, 9, -.20, .055, ROCK, 5); Ornaments.Lathe(m, 0, 0, new[] { .262, .02, .258, .118, .250, .138, .232, .146 }, PALE, 26, 0, .14); Ornaments.Disc(m, C(0, .146, 0), .234, PALE, C(.93, .90, .84), 26);
                foreach (int k in new[] { 0, 4 }) for (int e = 0; e < 4; e++) { double a = Way(k), r = .50 + e * .158; Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a), Math.Sin(a), .115 + .02 * Sculpt.Dice(e, k), .070, -.18, .032 + .008 * Sculpt.Dice(k, e), PALE, k * 9 + e + 200); }
                for (int k = 0; k < 6; k++) { double a = Way(k % 4 == 0 ? k + 1 : k) + .39, r = .70 + .30 * Sculpt.Dice(k, 81); Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a * 3), Math.Sin(a * 3), .07, .055, -.18, .020 + .02 * Sculpt.Dice(k, 83), DARK, k + 300); }
            }
            else if (part == Of.Fallen)
            {
                Upright(m, BARE[0], 1, .62); double a = Way(BARE[0]) - .10, b = Way(BARE[1]) + .06; Hewn(m, At(.72, a - .42, .055), At(.88, a + .26, .045), C(0, 1, 0), .062, .086, .058, .082, ROCK, 91);
                Hewn(m, At(1.30, b - .22, .040), At(1.34, b + .02, .050), C(0, 1, 0), .062, .084, .056, .080, ROCK, 92); Hewn(m, At(1.36, b + .09, .035), At(1.27, b + .26, .055), C(0, 1, .2), .056, .080, .060, .074, ROCK, 93);
            }
            else if (part == Of.Raised) { Upright(m, BARE[0], 1); foreach (int k in BARE) Lintel(m, k); }
            else if (part == Of.Wild)
            {
                foreach (int k in new[] { 0, 2, 5, 7 }) for (int s = -1; s <= 1; s += 2) { if (k == 0 && s > 0) continue; double a = Way(k) + s * .168; var g = C(Math.Cos(a), 0, Math.Sin(a)); if (g[2] < 0) g = C(-g[0], 0, -g[2]); double r = GATE + (Math.Sin(a) < 0 ? -.078 : .080); Ivy(m, At(r, a, .02), At(r, a, High(k) * (.55 + .35 * Sculpt.Dice(k, s))), g, .17, 26, k * 3 + s); }
                for (int k = 0; k < 26; k++) { double a = k * 2.4, r = .30 + .60 * Sculpt.Dice(k, 5); Courtyard.Tuft(m, Math.Cos(a) * r, -.01, Math.Sin(a) * r, .10 + .06 * Sculpt.Dice(k, 7), 6, k % 3 == 0 ? DRY : GRASS, k); }
            }
            else
            {
                // the bronze sun on the altar, its pointer, and the line of the light in the slabs
                Ornaments.Lathe(m, 0, 0, new[] { .098, .144, .100, .156, .088, .160 }, GOLD, 26, .3); Ornaments.Disc(m, C(0, .160, 0), .089, GOLD, BRONZE, 26); for (int k = 0; k < 16; k++) { double a = Way(0) + k * Math.PI / 8, l = (k & 1) == 0 ? .215 : .168, w = .11; int f = m.Count; foreach (var q in new[] { (.104, -w), (.104, w), (l, 0.0) }) m.Corner(C(Math.Cos(a + q.Item2) * q.Item1, .1505, Math.Sin(a + q.Item2) * q.Item1), C(0, 1, 0), (k & 1) == 0 ? GOLD : BRONZE); m.Face(f, f + 1, f + 2); }
                double w0 = Way(0); m.Stick(new[] { C(0, .155, 0), C(-Math.Cos(w0) * .055, .30, -Math.Sin(w0) * .055) }, new[] { .013, .004 }, BRONZE, t => 1.05, 8); foreach (int k in new[] { 0, 4 }) for (int e = 0; e < 4; e++) { double a = Way(k), r = .50 + e * .158; var u = C(Math.Cos(a), 0, Math.Sin(a)); Star(m, At(r, a, .046), u, C(-u[2], 0, u[0]), .046, .34, 4, GOLD); }
                // wreaths on the two gates of the light, lamps before the others
                foreach (int k in new[] { 0, 4, 2 }) { double a = Way(k), h = High(k) + .055; var o = C(Math.Cos(a), 0, Math.Sin(a)); if (o[2] < 0 || k == 0) o = C(-o[0], 0, -o[2]); var side = C(-o[2], 0, o[0]); double r = GATE - .01; Wreath(m, C(Math.Cos(a) * r + o[0] * .098, h, Math.Sin(a) * r + o[2] * .098), side, o, .082, k); }
                foreach (int k in new[] { 1, 3, 5, 7 }) { double a = Way(k), r = GATE - .30; Lamp(m, Math.Cos(a) * r, .0, Math.Sin(a) * r, .048); }
                for (int k = 0; k < 18; k++) { double a = k * 2.4 + 1, r = GATE + .10 + .10 * Sculpt.Dice(k, 15); Courtyard.Tuft(m, Math.Cos(a) * r, -.01, Math.Sin(a) * r, .085 + .04 * Sculpt.Dice(k, 17), 5, GRASS, k + 50); }
            }
        }
        // a ring of leaves with flowers; it hangs in the plane of side and up, and looks along g
        static void Wreath(Sculpt m, double[] o, double[] side, double[] g, double r, double seed)
        {
            for (int k = 0; k < 40; k++) { double w = 2 * Math.PI * k / 40, q = r * (1 + .16 * (Sculpt.Dice(k, seed) - .5)); var at = C(o[0] + side[0] * Math.Cos(w) * q + g[0] * .010, o[1] + Math.Sin(w) * q, o[2] + side[2] * Math.Cos(w) * q + g[2] * .010); double t = w + 1.2 + (k % 3 - 1) * .7; Crowns.Blade(m, at, Sculpt.Unit(C(side[0] * Math.Cos(t) + g[0] * .3, Math.Sin(t), side[2] * Math.Cos(t) + g[2] * .3)), g, .046, IVY, .85 + .5 * Sculpt.Dice(k, seed + 2)); }
            for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 9 + seed; Shrubs.Bloom(m, C(o[0] + side[0] * Math.Cos(w) * r + g[0] * .030, o[1] + Math.Sin(w) * r, o[2] + side[2] * Math.Cos(w) * r + g[2] * .030), g, .034, 6, k % 3 == 0 ? C(.80, .05, .06) : k % 3 == 1 ? C(.95, .90, .78) : C(.93, .58, .08), C(.95, .72, .18), .3, k); }
        }

        // ---- the sanctuary of the tide: four terraces of blocks, stairs, a gate of green stone, a bowl; a post that shows how high the water comes
        static readonly double[] WIDE = { .97, .80, .63, .46 }, DEEP = { .91, .75, .59, .43 }; static double Top(int k) => k < 0 ? 0 : .16 + .14 * k; const double GZ = -.10, PX = .70, PZ = .66, BZ = .16;
        static void Sanctuary(Sculpt m, Of part)
        {
            if (part == Of.Stone)
            {
                int seed = 0; for (int t = 0; t < 4; t++) for (int side = 0; side < 4; side++)
                {
                    bool front = side % 2 == 0; double half = front ? WIDE[t] : DEEP[t] - .20, far = front ? DEEP[t] : WIDE[t], s = side < 2 ? 1 : -1; int n = Math.Max(2, (int)Math.Round(half * 2 / .29)); double at = -half; double[] cut = new double[n + 1]; for (int k = 0; k <= n; k++) cut[k] = -half + 2 * half * (k + (k == 0 || k == n ? 0 : .34 * (Sculpt.Dice(k, t * 5 + side) - .5))) / n;
                    for (int k = 0; k < n; k++) { double c0 = (cut[k] + cut[k + 1]) / 2, l = (cut[k + 1] - cut[k]) / 2 - .003; seed++; var c = Sculpt.Dice(seed, 21) < .25 ? PALE : Sculpt.Dice(seed, 23) < .2 ? DARK : ROCK; if (front) Block(m, c0, s * (far - .10), 0, s, l, .10, t == 0 ? -.40 : Top(t - 1) - .03, Top(t), c, seed); else Block(m, s * (far - .10), c0, s, 0, l, .10, t == 0 ? -.40 : Top(t - 1) - .03, Top(t), c, seed); }
                }
                for (int i = -1; i <= 1; i++) for (int j = 0; j < 2; j++) Block(m, i * .176, (j - .5) * .235, 0, 1, .085, .114, .40, Top(3) - .004 * ((i + j) & 1), PALE, 400 + i * 3 + j);
                // half steps in the middle of the front, so that one can walk up
                for (int t = 0; t < 4; t++) Block(m, 0, DEEP[t] + .040, 0, 1, .20, .050, t == 0 ? -.40 : Top(t - 1) - .02, (Top(t) + Top(t - 1)) / 2 + .005, PALE, 420 + t);
                for (int s = -1; s <= 1; s += 2) { Block(m, s * .34, GZ, 0, 1, .098, .095, Top(3) - .02, Top(3) + .050, ROCK, 430 + s); Hewn(m, C(s * .34, Top(3) + .03, GZ), C(s * .328, 1.14, GZ), C(1, 0, 0), .066, .064, .054, .052, JADE, 440 + s); }
                Ornaments.Lathe(m, 0, BZ, new[] { .110, Top(3) - .01, .105, Top(3) + .022, .070, Top(3) + .040, .085, Top(3) + .060, .165, Top(3) + .090, .222, Top(3) + .130, .232, Top(3) + .150, .220, Top(3) + .160, .196, Top(3) + .150, .170, Top(3) + .110, .100, Top(3) + .085, 0, Top(3) + .080 }, PALE, 26, 0, .10);
                Block(m, PX, PZ, 0, 1, .085, .085, Top(0) - .02, Top(0) + .05, DARK, 450); Hewn(m, C(PX, Top(0) + .03, PZ), C(PX, .86, PZ), C(1, 0, 0), .048, .048, .040, .040, PALE, 451);
            }
            else if (part == Of.Fallen)
            {
                Hewn(m, C(-.34, Top(2) + .070, .52), C(-.70, Top(1) + .055, .60), C(0, 1, .3), .070, .098, .066, .094, ROCK, 460); Hewn(m, C(.30, Top(3) + .068, -.30), C(.62, Top(2) + .060, -.46), C(0, 1, 0), .068, .096, .070, .098, ROCK, 461); Block(m, -.52, .30, .8, .6, .06, .05, Top(2) - .02, Top(2) + .05, DARK, 462);
            }
            else if (part == Of.Raised) { Hewn(m, C(-.56, 1.205, GZ), C(.56, 1.205, GZ), C(0, 1, 0), .072, .104, .072, .104, ROCK, 465); Hewn(m, C(-.45, 1.010, GZ), C(.45, 1.010, GZ), C(0, 1, 0), .034, .046, .034, .046, JADE, 466); }
            else if (part == Of.Wild)
            {
                double y = Top(3) + .118; Ornaments.Disc(m, C(0, y, BZ), .182, SAND, C(.70, .54, .30), 20); for (int k = 0; k < 9; k++) { double w = k * 2.4, r = .05 + .11 * Sculpt.Dice(k, 3); Weed(m, C(Math.Cos(w) * r, y, BZ + Math.Sin(w) * r), w, .13, k); }
                for (int k = 0; k < 30; k++) { int t = k % 4; double s = Sculpt.Dice(k, 31) * 2 - 1, y1 = Top(t) + .002; bool front = k % 3 != 0; double x = front ? s * WIDE[t] * .92 : (k % 2 * 2 - 1) * (WIDE[t] - .02), z = front ? DEEP[t] - .015 : s * DEEP[t] * .9; if (Math.Abs(x) < .24 && front) continue; Weed(m, C(x, y1, z), front ? 1.57 + s : k % 2 == 0 ? 3.14 : 0, .16, k + 20); }
                foreach (var q in new[] { C(-.62, .15), C(.50, .71), C(-.30, -.55) }) Courtyard.Tuft(m, q[0], Top(1) - .01, q[1], .11, 6, DRY, q[0] * 9);
            }
            else
            {
                double y = Top(3) + .138; int mid = m.Corner(C(0, y, BZ), C(0, 1, 0), FOAM); const int A = 30, U = 6; for (int u = 1; u <= U; u++) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A, r = .190 * u / U, g = Math.Sin(u * 2.1 + .8 * Math.Sin(w * 3)); m.Corner(C(Math.Cos(w) * r, y + .0025 * g, BZ + Math.Sin(w) * r), C(.12 * Math.Cos(w) * g, 1, .12 * Math.Sin(w) * g), g > .5 ? C(.16, .58, .62) : WATER, .95 + .12 * g); } for (int k = 0; k < A; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % A); for (int u = 0; u + 1 < U; u++) for (int k = 0; k < A; k++) { int a = mid + 1 + u * A + k, b = mid + 1 + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); }
                Hoop(m, C(0, Top(3) + .146, BZ), C(1, 0, 0), C(0, 0, 1), .232, .010, .006, BRONZE);
                // waves of blue enamel and bronze along the lintel, a sun in their middle
                foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double x = s * (.17 + k * .135), z = GZ + .109; var line = new double[9][]; var thin = new double[9]; for (int e = 0; e <= 8; e++) { double t = e / 8.0, w = t * 5.4; line[e] = C(x + s * (.050 - .045 * t) * Math.Cos(w + .4), 1.203 + (.040 - .030 * t) * Math.Sin(w + .4), z + .002); thin[e] = .0095 - .005 * t; } m.Stick(line, thin, k % 2 == 0 ? BLUE : WATER, t => 1, 5); }
                m.Stick(new[] { C(-.50, 1.150, GZ + .106), C(0, 1.150, GZ + .110), C(.50, 1.150, GZ + .106) }, new[] { .008, .008, .008 }, BRONZE, t => 1, 5); Star(m, C(0, 1.205, GZ + .112), C(1, 0, 0), C(0, 1, 0), .058, .55, 8, GOLD);
                // the marks of the water on the post
                for (int k = 0; k < 7; k++) { double h = Top(0) + .10 + k * .078; bool great = k % 3 == 0; Hoop(m, C(PX, h, PZ), C(1, 0, 0), C(0, 0, 1), great ? .056 : .052, great ? .012 : .007, .006, great ? BRONZE : BLUE); } Shell(m, C(PX, .905, PZ + .01), C(0, .1, 1), .066, C(.90, .62, .46), 0);
                foreach (var q in new[] { C(-.30, 0, 1), C(.33, 1, 2), C(-.52, 1, 3), C(.44, 2, 4), C(-.27, 2, 5), C(.62, 0, 6) }) { int t = (int)q[1]; Shell(m, C(q[0], Top(t) + .012, DEEP[t] - .075), C(.2 * Math.Sin(q[2]), 1, .5), .050 + .012 * Sculpt.Dice(q[2], 3), q[2] % 2 == 0 ? C(.90, .60, .44) : C(.93, .84, .68), q[2]); }
                foreach (int s in new[] { -1, 1 }) { Lamp(m, s * .27, Top(1), DEEP[1] - .07, .046); Lamp(m, s * .30, Top(3), .30, .042); }
            }
        }
        static void Weed(Sculpt m, double[] o, double way, double l, double seed)
        {
            for (int k = 0; k < 3; k++) { double w = way + (k - 1) * .5, a = .6 + .5 * Sculpt.Dice(k, seed); var at = new double[5][]; var thick = new double[5]; for (int e = 0; e < 5; e++) { double t = e / 4.0; at[e] = C(o[0] + Math.Cos(w) * l * t * a + .012 * Math.Sin(t * 7 + seed), o[1] + .010 + .020 * Math.Sin(t * 3) - .10 * t * t * a, o[2] + Math.Sin(w) * l * t * a); thick[e] = .010 * (1 - .75 * t); } m.Stick(at, thick, WEED, t => .85 + .5 * t, 4); }
        }
        // a scallop: ribs from its hinge outward; up: the way it looks
        static void Shell(Sculpt m, double[] o, double[] up, double r, double[] c, double turn)
        {
            up = Sculpt.Unit(up); var u = Sculpt.Unit(Rounding.Cross(up, C(Math.Sin(turn), .1, Math.Cos(turn)))); var v = Rounding.Cross(u, up); const int N = 18, U = 4; int from = m.Count, first = m.Tri.Count;
            for (int e = 0; e <= U; e++) for (int k = 0; k <= N; k++) { double t = (double)e / U, w = Math.PI * (-.36 + .72 * k / N) + Math.PI / 2, rib = (k & 1) == 0 ? 1 : 0, q = r * (.10 + 1.15 * t) * (1 + .03 * rib), h = r * (.42 * Math.Sin(Math.PI * Math.Min(1, t * .9 + .1)) + .06 * rib * t); double a = Math.Cos(w) * q, b = Math.Sin(w) * q - r * .6; m.Corner(C(o[0] + u[0] * a + v[0] * b + up[0] * h, o[1] + u[1] * a + v[1] * b + up[1] * h, o[2] + u[2] * a + v[2] * b + up[2] * h), up, c, (rib > 0 ? 1.06 : .80) * (e == 2 ? .88 : 1)); }
            for (int e = 0; e < U; e++) for (int k = 0; k < N; k++) { int a = from + e * (N + 1) + k; m.Face(a, a + 1, a + N + 1); m.Face(a + 1, a + N + 2, a + N + 1); } m.Light(from, first);
        }

        // ---- the observatory: two round terraces, three stones with sights, in the middle the sphere of rings
        static double Sight(int k) => new[] { .72, .98, 1.24 }[k]; const double SIGHT = .80; static double Bearing(int k) => k * 2 * Math.PI / 3;
        static void Pillar(Sculpt m, int k, double low, double top) { double a = Bearing(k); var side = C(-Math.Sin(a), 0, Math.Cos(a)); double q0 = (low - .10) / Sight(k), q1 = (top - .10) / Sight(k); Hewn(m, At(SIGHT, a, low), At(SIGHT, a, top), side, .125 - .045 * q0, .105 - .040 * q0, .125 - .045 * q1, .105 - .040 * q1, PALE, k * 7 + 500); }
        static void Prongs(Sculpt m, int k) { double a = Bearing(k), y = Sight(k); var side = C(-Math.Sin(a), 0, Math.Cos(a)); foreach (int s in new[] { -1, 1 }) { var o = At(SIGHT, a, y - .03); Hewn(m, C(o[0] + side[0] * s * .055, o[1], o[2] + side[2] * s * .055), C(o[0] + side[0] * s * .068, o[1] + .185, o[2] + side[2] * s * .068), side, .028, .058, .020, .044, PALE, k * 5 + s + 520); } }
        static void Observatory(Sculpt m, Of part)
        {
            if (part == Of.Stone)
            {
                Round(m, .82, 1.10, 20, -.09, .17, ROCK, 7); Ornaments.Lathe(m, 0, 0, new[] { 1.180, -1.70, 1.135, -.90, 1.105, -.40, 1.080, -.045, .90, -.040 }, DARK, 48, 0, .12);      // a wall under them where the peak falls away
                Round(m, .52, .815, 14, -.10, .172, ROCK, 8, .2); Round(m, .29, .58, 11, .10, .33, ROCK, 9, .1); Ornaments.Lathe(m, 0, 0, new[] { .292, .20, .290, .335, .280, .345 }, PALE, 28, 0, .10); Ornaments.Disc(m, C(0, .345, 0), .281, PALE, ROCK, 28);
                Ornaments.Lathe(m, 0, 0, new[] { .150, .33, .148, .375, .128, .390, .085, .410, .072, .470, .072, .540, .092, .575, .126, .592, .130, .622, .118, .632, 0, .632 }, PALE, 22, 0, .10);
                Pillar(m, 0, .10, Sight(0)); Prongs(m, 0); Pillar(m, 1, .10, Sight(1)); Prongs(m, 1); { int k = 2; double a = Bearing(k) + Math.PI / 3, r = 1.13; Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a), Math.Sin(a), .19, .09, -.60, .075, PALE, k + 540); }
            }
            else if (part == Of.Fallen)
            {
                Pillar(m, 2, .10, .60); double a = Bearing(2); Hewn(m, C(-.10, .275, -.80), C(.42, .265, -.92), C(0, 1, 0), .072, .084, .055, .062, PALE, 550); Block(m, .02, -.62, .5, .85, .055, .045, .15, .215, ROCK, 551); Block(m, -.60, -.52, .8, -.5, .050, .040, .15, .205, ROCK, 552);
            }
            else if (part == Of.Raised) { Pillar(m, 2, .10, Sight(2)); Prongs(m, 2); }
            else if (part == Of.Wild)
            {
                // the sphere fell from its pedestal: its rings are bent and green
                var old = C(.24, .36, .22); var o = C(.30, .345, .34); Hoop(m, C(o[0], .40, o[2]), C(1, .35, 0), C(0, .3, 1), .165, .010, .008, old); Hoop(m, C(o[0] + .02, .45, o[2]), C(1, .2, .3), C(-.1, 1, .5), .150, .009, .007, old, .08, .80); m.Stick(new[] { C(.62, .195, .22), C(.40, .37, .36), C(.12, .42, .52) }, new[] { .008, .010, .008 }, old, t => 1, 6);
            }
            else
            {
                double y = .632, cy = .905; m.Stick(new[] { C(0, y - .01, 0), C(0, y + .055, 0) }, new[] { .030, .018 }, BRONZE, t => 1, 12); var tip = Sculpt.Unit(C(.42, 1, .10)); Hoop(m, C(0, cy, 0), C(1, 0, 0), C(0, 1, 0), .222, .014, .009, BRONZE); Hoop(m, C(0, cy, 0), C(1, 0, 0), C(0, 0, 1), .238, .017, .009, GOLD); var e1 = Sculpt.Unit(C(1, -.42, 0)); Hoop(m, C(0, cy, 0), e1, C(.04, .1, 1), .200, .010, .008, BRONZE); Hoop(m, C(0, cy, 0), C(-.1, .3, 1), C(.3, 1, -.3), .188, .007, .007, GOLD);
                m.Stick(new[] { C(-tip[0] * .27, cy - tip[1] * .27, -tip[2] * .27), C(tip[0] * .285, cy + tip[1] * .285, tip[2] * .285) }, new[] { .0065, .0065 }, GOLD, t => 1, 6); Star(m, C(tip[0] * .31, cy + tip[1] * .31, tip[2] * .31), C(1, 0, 0), C(0, 1, 0), .050, .42, 5, GOLD);
                int from = m.Count; const int S = 14, U = 8; for (int u = 0; u <= U; u++) for (int k = 0; k < S; k++) { double a = Math.PI * (.02 + .96 * u / U), w = 2 * Math.PI * k / S; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(d[0] * .066, cy + d[1] * .066, d[2] * .066), d, Festivities.PAPER); } for (int u = 0; u < U; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); }
                // sights: a ring with a cross of wires between the prongs; twelve stars for the months round the rim, lines from the sphere to the sights
                for (int k = 0; k < 3; k++) { double a = Bearing(k); var o = At(SIGHT, a, Sight(k) + .075); var side = C(-Math.Sin(a), 0, Math.Cos(a)); Hoop(m, o, side, C(0, 1, 0), .046, .012, .007, GOLD); foreach (var w in new[] { side, C(0, 1, 0) }) m.Stick(new[] { C(o[0] - w[0] * .046, o[1] - w[1] * .046, o[2] - w[2] * .046), C(o[0] + w[0] * .046, o[1] + w[1] * .046, o[2] + w[2] * .046) }, new[] { .0028, .0028 }, BRONZE, t => 1, 4); foreach (double r in new[] { .60, .68 }) Star(m, At(r, a, .186), C(Math.Cos(a), 0, Math.Sin(a)), side, .034, .32, 4, GOLD); }
                for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6 + Math.PI / 12; var u = C(Math.Cos(a), 0, Math.Sin(a)); Star(m, At(.975, a, .190), u, C(-u[2], 0, u[0]), .062, .36, k % 3 == 1 ? 8 : 5, Festivities.PAPER); }
                Hoop(m, C(0, .348, 0), C(1, 0, 0), C(0, 0, 1), .235, .010, .006, BRONZE);
            }
        }
    }
}
