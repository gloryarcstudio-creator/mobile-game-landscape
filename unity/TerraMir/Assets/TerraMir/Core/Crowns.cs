// Step U751: the crowns of the small trees that belong to a scene (the baobab, the apple tree of the pickers). On the page each clump is a smooth green
// ball. Here a clump is a dark heart with leaves all over it, lighter toward the top; it is as large as the ball was, so what sits on it still sits on it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Crowns
    {
        static readonly HashSet<string> TREES = new HashSet<string> { "bao_tree", "rs_app_crown", "kdu_shrub" };
        public static bool Is(string type) => TREES.Contains(type);
        static bool Green(double[] c) => c[1] > 1.35 * c[0] && c[1] > 1.6 * c[2];

        // rest: the corners of what is no foliage
        public static bool Shape(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); int seed = 0;
            foreach (var q in Sculpt.Split(p, c)) { seed++; if (!Green(q.Col) || q.Hi[1] - q.Lo[1] < .02 && q.Faces > 12) rest.AddRange(q.At); else if (q.Faces <= 12) Leaf(m, q, seed); else Clump(m, q, seed); }
            return tri.Count > 0;
        }

        // step U753: the green balls that stand for bushes and crowns in a building, a ruin or a decoration (and the flowers of Core/Posies); rest: the corners of all the other triangles. False: there are none
        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri) => Strip(type, p, c, rest, pos, nor, col, tri, null);
        // coat: which corners wear bark (step U1007)
        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri, Barks.Coat coat)
        {
            var m = new Sculpt(pos, nor, col, tri); int seed = 0; bool posy = Posies.Is(type); var parts = Sculpt.Split(p, c); if (Leafage.Awake) foreach (var q in parts) if (Ball(q) && Green(q.Col)) Fresh(q.Col); var trees = Boughs.Of(parts.FindAll(q => Ball(q) && Green(q.Col)));      // step U965: a tree is more than a large bush
            var stems = new List<(Sculpt.Part wood, Sculpt.Part ball)>(); foreach (var q in trees) { var s = parts.Find(x => Boughs.Stem(x, q)); if (s != null && !stems.Exists(x => x.wood == s)) stems.Add((s, q)); } bool bears = trees.Count > 0 && Boughs.Bearer(type); double[] bark = null;
            foreach (var q in parts) { seed++; if (trees.Contains(q) || stems.Exists(x => x.wood == q)) continue; if (bears && Boughs.Timber(type, q)) { bark ??= q.Col; continue; } if (trees.Count > 0 && Boughs.Fruit(q, trees)) { Boughs.Hang(m, q, trees); continue; } if (Ball(q) || posy && (q.Faces == 80 || q.Faces == 20) && q.Half(1) > .3 * q.Half(0) && Green(q.Col)) Clump(m, q, seed); else if (posy && Posies.Flower(q)) Posies.Make(m, q, seed); else rest.AddRange(q.At); }
            if (trees.Count > 0) { Boughs.Note(type, trees); Boughs.Grow(m, trees); for (int k = 0; k < stems.Count; k++) Boughs.Wood(m, stems[k].wood, stems[k].ball, k + 1, coat); if (bark != null) Boughs.Bear(m, type, bark, coat); } return tri.Count > 0;
        }
        static bool Ball(Sculpt.Part q) { double most = Math.Max(q.Half(0), Math.Max(q.Half(1), q.Half(2))), least = Math.Min(q.Half(0), Math.Min(q.Half(1), q.Half(2))); return (q.Faces == 80 && most > .075 || q.Faces == 20 && most > .065) && least > .32 * most && Math.Abs(q.Half(0) - q.Half(2)) < .25 * most && (Green(q.Col) || most > .12 && Rosy(q.Col)); }
        // step U1150: the bushes of the big island and the mills were olive brown, withered beside the meadow's grass: nearer to its green, each still a little its own
        public static void Fresh(double[] c) { double r = c[0] / c[1]; if (r <= FRESH) return; double g = c[1] + .6 * Math.Max(0, .38 - c[1]); c[2] = Math.Min(c[2] * 1.12, g * .26); c[0] = g * (FRESH + .35 * (r - FRESH)); c[1] = g; }
        internal const double FRESH = .34;
        static bool Rosy(double[] c) => c[0] > .85 && c[0] > 1.2 * c[1] && c[2] > 1.04 * c[1];   // a cherry in blossom (step U754)

        // a single leaf in the place of a flat little box
        static void Leaf(Sculpt m, Sculpt.Part q, int seed)
        {
            double w = Sculpt.Dice(seed, 5) * 6.283; double[] t = { Math.Cos(w), .1, Math.Sin(w) }; double size = Math.Max(q.Half(0), q.Half(2)) * 1.5; for (int k = 0; k < 3; k++) { double v = w + k * 2.09; Blade(m, new[] { q.Mid(0), q.Mid(1), q.Mid(2) }, new[] { Math.Cos(v), .15, Math.Sin(v) }, new double[] { 0, 1, 0 }, size, q.Col, 1 + .25 * (k - 1)); }
        }

        static void Clump(Sculpt m, Sculpt.Part q, int seed) => Clump(m, new[] { q.Mid(0), q.Mid(1), q.Mid(2) }, new[] { q.Half(0), q.Half(1), q.Half(2) }, q.Col, seed);
        internal static void Clump(Sculpt m, double[] mid, double[] half, double[] c, int seed)
        {
            double wide = Math.Sqrt(half[0] * half[2]), leaf = Math.Max(.045, Math.Min(.085, wide * .42)) + .11 * Math.Max(0, wide - .3), flat = Math.Max(half[1], leaf * .45);
            // the heart
            const int AROUND = 9, UP = 5; int from = m.Count; for (int u = 0; u <= UP; u++) for (int k = 0; k < AROUND; k++) { double a = Math.PI * u / UP, w = 2 * Math.PI * (k + u * .5) / AROUND; double[] d = { Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w) }; double r = u == 0 || u == UP ? .9 : .86 + .08 * Sculpt.Dice(k + seed * 7, u); m.Corner(On(mid, half, d, r), Out(half, d), c, .55 + .25 * (d[1] + 1) / 2); }
            for (int u = 0; u < UP; u++) for (int k = 0; k < AROUND; k++) { int a = from + u * AROUND + k, b = from + u * AROUND + (k + 1) % AROUND; m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); } Leafage.Heart(m, from);
            // the leaves, evenly spread, none right below
            double area = 4 * Math.PI * Math.Pow((Math.Pow(half[0] * flat, 1.6) + Math.Pow(half[2] * flat, 1.6) + Math.Pow(half[0] * half[2], 1.6)) / 3, 1 / 1.6); int n = (int)Math.Max(26, Math.Min(210, area / (leaf * leaf * .62)));
            for (int k = 0; k < n; k++)
            {
                double y = 1 - (2 * k + 1.0) / n; if (y < -.62) break; double w = k * 2.39996 + seed, s = Math.Sqrt(1 - y * y); double[] d = { s * Math.Cos(w), y, s * Math.Sin(w) }, g = Out(half, d); double turn = Sculpt.Dice(k, seed) * 6.283;
                double[] side = Sculpt.Unit(Rounding.Cross(g, Math.Abs(g[1]) < .95 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })), down = Rounding.Cross(side, g); if (down[1] > 0) for (int i = 0; i < 3; i++) down[i] = -down[i];
                var t = new double[3]; for (int i = 0; i < 3; i++) t[i] = side[i] * Math.Cos(turn) + down[i] * (.55 + .75 * Math.Sin(turn)) + g[i] * (.35 + .3 * Sculpt.Dice(k, seed + 9)); double light = (.78 + .42 * (y + 1) / 2) * (.82 + .4 * Sculpt.Dice(k + 3, seed + 1));
                Blade(m, On(mid, half, d, .9), Sculpt.Unit(t), g, leaf * (.8 + .45 * Sculpt.Dice(k, seed + 4)), c, light);
            }
        }

        static double[] On(double[] mid, double[] half, double[] d, double r) => new[] { mid[0] + d[0] * half[0] * r, mid[1] + d[1] * half[1] * r, mid[2] + d[2] * half[2] * r };
        static double[] Out(double[] half, double[] d) => Sculpt.Unit(new[] { d[0] / half[0], d[1] / half[1], d[2] / half[2] });

        // one leaf: from its foot along t, folded along its middle; g: the way out of the crown, by which it is lit
        public static void Blade(Sculpt m, double[] foot, double[] t, double[] g, double size, double[] c, double light)
        {
            double[] b = Sculpt.Unit(Rounding.Cross(t, g)), up = Rounding.Cross(b, t); if (Rounding.Dot(up, g) < 0) for (int i = 0; i < 3; i++) up[i] = -up[i]; var n = new double[3]; double[] a = new double[3], l = new double[3], r = new double[3], e = new double[3], nl = new double[3], nr = new double[3], warm = { c[0] * (light > 1 ? 1 + (light - 1) * 1.6 : 1), c[1], c[2] };
            for (int i = 0; i < 3; i++) { n[i] = g[i] * .6 + up[i] * .4; a[i] = foot[i] - t[i] * size * .15; e[i] = foot[i] + t[i] * size - up[i] * size * .12; l[i] = foot[i] + t[i] * size * .38 + b[i] * size * .3 - up[i] * size * .1; r[i] = foot[i] + t[i] * size * .38 - b[i] * size * .3 - up[i] * size * .1; nl[i] = n[i] + b[i] * .3; nr[i] = n[i] - b[i] * .3; }
            int k = m.Corner(a, n, warm, light * .8), q = m.Corner(e, n, warm, light * 1.08), x = m.Corner(l, nl, warm, light), z = m.Corner(r, nr, warm, light); m.Face(k, x, q); m.Face(k, q, z); Leafage.Heard(m, k);
        }
    }
}
