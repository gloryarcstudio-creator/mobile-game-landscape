// Step U965: the trees that belong to a building, a ruin or a decoration (the lindens of the manor, the birches of the terem, the apple tree of the apiary, the birch of the school). On the page a crown
// is a smooth ball, and as one ball with leaves on it (Core/Crowns) it still looked like a sweet on a stick. Here the ball is made of round boughs, one beside and above the other, dark between
// them and light where the sun comes; the trunk stands on roots and goes into the crown with branches. The crown is as large as the ball was.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Boughs
    {
        public const double LARGE = .26;                                    // a smaller ball is a bush
        const double OUT = .54, BOUGH = .50;                                // how far from the middle a bough has its own, and how large it is: shares of the ball
        static readonly double[] FRESH = { .15, .40, .045 }, SUN = { .44, .70, .11 };
        static double[] C(params double[] c) => c;
        static double[] Mix(double[] a, double[] b, double k) => C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);
        static double Most(Sculpt.Part q) => Math.Max(q.Half(0), Math.Max(q.Half(1), q.Half(2)));
        // which of a model's green balls are the crowns of trees: the large ones, and the smaller ones that grow out of them
        public static List<Sculpt.Part> Of(List<Sculpt.Part> balls)
        {
            var r = balls.FindAll(q => Most(q) > LARGE); int large = r.Count; foreach (var q in balls) for (int k = 0; k < large && !r.Contains(q); k++) if (Touch(q, r[k])) r.Add(q); return r;
        }
        // step U969: where the crowns of a model are, in its own coordinates: what a camera must keep out of. Each tree by itself: x, z, how wide, from what height up to what height
        static readonly Dictionary<string, List<double[]>> tops = new Dictionary<string, List<double[]>>();
        public static List<double[]> Tops(string type) { lock (tops) return tops.TryGetValue(type, out var l) ? l : null; }
        public static void Note(string type, List<Sculpt.Part> balls)
        {
            const double MORE = 1.04; var left = new List<Sculpt.Part>(balls); var all = new List<double[]>();
            while (left.Count > 0)
            {
                var tree = new List<Sculpt.Part> { left[0] }; left.RemoveAt(0); for (int k = 0; k < tree.Count; k++) for (int q = left.Count - 1; q >= 0; q--) if (Touch(left[q], tree[k])) { tree.Add(left[q]); left.RemoveAt(q); }
                double[] lo = { 1e9, 1e9, 1e9 }, hi = { -1e9, -1e9, -1e9 }; foreach (var q in tree) for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], q.Lo[i]); hi[i] = Math.Max(hi[i], q.Hi[i]); }
                all.Add(C((lo[0] + hi[0]) / 2, (lo[2] + hi[2]) / 2, (hi[0] - lo[0] + hi[2] - lo[2]) / 4 * MORE, lo[1], hi[1]));
            }
            lock (tops) tops[type] = all;
        }

        static bool Touch(Sculpt.Part a, Sculpt.Part b) { double s = 0; for (int i = 0; i < 3; i++) { double d = (a.Mid(i) - b.Mid(i)) / (a.Half(i) + b.Half(i)); s += d * d; } return s < .8; }

        // the boughs of one ball: where each has its middle, and its halves
        static List<double[]> Parted(Sculpt.Part q, int seed)
        {
            var r = new List<double[]>(); int n = Most(q) > .38 ? 11 : 7; for (int k = 0; k < n; k++)
            {
                double y = 1 - 1.52 * (k + .4) / n, w = k * 2.39996 + seed * 1.7, s = Math.Sqrt(Math.Max(0, 1 - y * y)), far = OUT * (.94 + .12 * Sculpt.Dice(k, seed)), size = BOUGH * (.86 + .22 * Sculpt.Dice(k + 4, seed));
                r.Add(C(q.Mid(0) + s * Math.Cos(w) * far * q.Half(0), q.Mid(1) + y * far * q.Half(1), q.Mid(2) + s * Math.Sin(w) * far * q.Half(2), size * q.Half(0), size * q.Half(1) * .92, size * q.Half(2)));
            }
            return r;
        }
        static bool Within(double[] b, double[] p, double share) { double s = 0; for (int i = 0; i < 3; i++) { double d = (p[i] - b[i]) / (b[i + 3] * share); s += d * d; } return s < 1; }

        // the crowns of a model, each made of its boughs; `balls`: all of them, large and small, for one hides what is within another
        public static void Grow(Sculpt m, List<Sculpt.Part> balls)
        {
            var all = new List<(Sculpt.Part of, double[] b)>(); for (int k = 0; k < balls.Count; k++) foreach (var b in Parted(balls[k], k + 3)) all.Add((balls[k], b));
            for (int n = 0; n < all.Count; n++)
            {
                var (q, b) = all[n]; var low = Mix(q.Col, FRESH, .72); var top = Mix(q.Col, SUN, .80); double wide = Math.Sqrt(b[3] * b[5]);
                // how much sun comes to a place of the crown: from above and from without; g: the way out of the bough, o: out of the crown
                double[] Out(double[] p) => Sculpt.Unit(C((p[0] - q.Mid(0)) / q.Half(0), (p[1] - q.Mid(1)) / q.Half(1) + .1, (p[2] - q.Mid(2)) / q.Half(2)));
                double Far(double[] p) { double x = (p[0] - q.Mid(0)) / q.Half(0), y = (p[1] - q.Mid(1)) / q.Half(1), z = (p[2] - q.Mid(2)) / q.Half(2); return Math.Min(1, Math.Sqrt(x * x + y * y + z * z)); }
                const int AROUND = 8, UP = 4; int from = m.Count;
                for (int u = 0; u <= UP; u++) for (int k = 0; k < AROUND; k++)
                {
                    double a = Math.PI * u / UP, w = 2 * Math.PI * (k + u * .5) / AROUND, r = .84 + .09 * Sculpt.Dice(k + n * 9, u); var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); var p = C(b[0] + d[0] * b[3] * r, b[1] + d[1] * b[4] * r, b[2] + d[2] * b[5] * r); var o = Out(p); double deep = Math.Max(0, Far(p) - .45) / .55;
                    m.Corner(p, C(d[0] * .5 + o[0] * .5, d[1] * .5 + o[1] * .5 + .1, d[2] * .5 + o[2] * .5), Mix(low, top, .30 * Math.Max(0, d[1]) * deep), .38 + .34 * deep + .16 * d[1]);
                }
                // what lies wholly within the other boughs nobody sees
                bool Deep(int c) { var p = C(m.Pos[c * 3], m.Pos[c * 3 + 1], m.Pos[c * 3 + 2]); for (int j = 0; j < all.Count; j++) if (j != n && Within(all[j].b, p, .80)) return true; return false; }
                var deepAt = new bool[(UP + 1) * AROUND]; for (int k = 0; k < deepAt.Length; k++) deepAt[k] = Deep(from + k); void Skin(int a, int c, int e) { if (!(deepAt[a - from] && deepAt[c - from] && deepAt[e - from])) m.Face(a, c, e); }
                for (int u = 0; u < UP; u++) for (int k = 0; k < AROUND; k++) { int a = from + u * AROUND + k, c = from + u * AROUND + (k + 1) % AROUND; Skin(a, c, a + AROUND); Skin(c, c + AROUND, a + AROUND); } Leafage.Heart(m, from);
                // step U1172: a large bough had few leaves, each as long as a hand, and its ball looked out between them like a melon; now they are alike on all boughs, and as many as cover it
                double leaf = Math.Max(.050, Math.Min(.074, wide * .46)); int leaves = (int)Math.Max(18, Math.Min(84, 4 * Math.PI * wide * wide / (leaf * leaf) * .95));
                for (int k = 0; k < leaves; k++)
                {
                    double y = 1 - 1.86 * (k + .5) / leaves, w = k * 2.39996 + n, s = Math.Sqrt(1 - y * y), r = .86 + .16 * Sculpt.Dice(k, n); var d = C(s * Math.Cos(w), y, s * Math.Sin(w)); var p = C(b[0] + d[0] * b[3] * r, b[1] + d[1] * b[4] * r, b[2] + d[2] * b[5] * r);
                    bool within = false; for (int j = 0; j < all.Count && !within; j++) within = j != n && Within(all[j].b, p, .86); if (within) continue;
                    var o = Out(p); var g = Sculpt.Unit(C(d[0] * .6 + o[0] * .4, d[1] * .6 + o[1] * .4 + .05, d[2] * .6 + o[2] * .4)); var side = Sculpt.Unit(Rounding.Cross(g, Math.Abs(g[1]) < .95 ? C(0, 1, 0) : C(1, 0, 0))); var down = Rounding.Cross(side, g); if (down[1] > 0) down = C(-down[0], -down[1], -down[2]);
                    double turn = Sculpt.Dice(k, n + 5) * 6.283, sun = Math.Max(0, Math.Min(1, .34 + .42 * d[1] + .30 * o[1] + .34 * (Sculpt.Dice(k, n + 8) - .5))); var t = new double[3]; for (int i = 0; i < 3; i++) t[i] = side[i] * Math.Cos(turn) + down[i] * (.45 + .6 * Math.Sin(turn)) + g[i] * .32;
                    Crowns.Blade(m, p, Sculpt.Unit(t), g, leaf * (.82 + .42 * Sculpt.Dice(k, n + 4)), Mix(low, top, sun), (.74 + .34 * (d[1] + 1) / 2) * (.88 + .24 * Sculpt.Dice(k + 3, n + 1)));
                }
            }
        }

        // the fruit that hung on the ball: it goes along the line from the middle of the ball to where the crown ends now
        static readonly double[] GOLD = { .84, .56, .075 }, BLUSH = { .70, .10, .035 };
        public static bool Fruit(Sculpt.Part f, List<Sculpt.Part> balls) => (f.Faces == 20 || f.Faces == 80) && Most(f) < .05 && Math.Min(f.Half(0), f.Half(1)) > .7 * Most(f) && !(f.Col[1] > f.Col[0]) && balls.Exists(q => Off(q, f) is > .6 and < 1.9);
        static double Off(Sculpt.Part q, Sculpt.Part f) { double s = 0; for (int i = 0; i < 3; i++) { double d = (f.Mid(i) - q.Mid(i)) / q.Half(i); s += d * d; } return Math.Sqrt(s); }
        // where a line from o along d goes into the boughs and out of them
        static List<(double from, double to)> Cuts(List<Sculpt.Part> balls, double[] o, double[] d)
        {
            var cuts = new List<(double from, double to)>(); for (int k = 0; k < balls.Count; k++) foreach (var b in Parted(balls[k], k + 3))
            {
                double aa = 0, ab = 0, bb = -1; for (int i = 0; i < 3; i++) { double u = d[i] / b[i + 3], v = (o[i] - b[i]) / b[i + 3]; aa += u * u; ab += u * v; bb += v * v; } double root = ab * ab - aa * bb; if (root <= 0) continue; root = Math.Sqrt(root); if ((-ab + root) / aa > 0) cuts.Add(((-ab - root) / aa, (-ab + root) / aa));
            }
            return cuts;
        }
        // step U1038: how far from o the crown ends that way
        public static double Rim(List<Sculpt.Part> balls, double[] o, double[] d) { double end = 0; foreach (var c in Cuts(balls, o, d)) end = Math.Max(end, c.to); return end; }
        public static void Hang(Sculpt m, Sculpt.Part f, List<Sculpt.Part> balls)
        {
            int near = 0; for (int k = 1; k < balls.Count; k++) if (Off(balls[k], f) < Off(balls[near], f)) near = k; var q = balls[near]; var o = C(q.Mid(0), q.Mid(1), q.Mid(2)); var d = Sculpt.Unit(C(f.Mid(0) - o[0], f.Mid(1) - o[1], f.Mid(2) - o[2])); double r = Most(f), end = 0;
            var cuts = Cuts(balls, o, d);
            cuts.Sort((x, y) => x.from.CompareTo(y.from)); foreach (var c in cuts) if (c.from <= end + .06) end = Math.Max(end, c.to);
            var at = C(o[0] + d[0] * end, o[1] + d[1] * end - r * .4, o[2] + d[2] * end); bool apple = r > .03; bool pale = f.Col[1] > .7 * f.Col[0]; var skin = pale ? GOLD : f.Col; const int AROUND = 8, UP = 6; int first = m.Count;
            for (int u = 0; u <= UP; u++) for (int k = 0; k < AROUND; k++)
            {
                double a = Math.PI * u / UP, w = 2 * Math.PI * k / AROUND; var g = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); double lean = Math.Max(0, g[0] * .8 + g[2] * .3), high = apple && u == 0 ? .74 : 1;
                m.Corner(C(at[0] + g[0] * r, at[1] + g[1] * r * high, at[2] + g[2] * r), g, pale ? Mix(skin, BLUSH, .75 * lean * lean) : skin, u == 0 && apple ? .6 : .92 + .16 * g[1]);
            }
            for (int u = 0; u < UP; u++) for (int k = 0; k < AROUND; k++) { int a = first + u * AROUND + k, b = first + u * AROUND + (k + 1) % AROUND; m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); }
        }

        // the trunks of a model: what stands under a crown, up to it
        public static bool Stem(Sculpt.Part s, Sculpt.Part ball) =>
            s.Faces >= 20 && s != ball && Math.Abs(s.Mid(0) - ball.Mid(0)) < .06 && Math.Abs(s.Mid(2) - ball.Mid(2)) < .06 && s.Half(0) < .14 && s.Half(2) < .14 && s.Half(1) > 2 * Math.Max(s.Half(0), s.Half(2)) && s.Lo[1] < ball.Lo[1] && s.Hi[1] > ball.Lo[1] - .02;
        // step U1007: the trunk itself too: one tube with roots and bark that goes into the crown, and boughs that grow out of it
        public static void Wood(Sculpt m, Sculpt.Part s, Sculpt.Part ball, int seed, Barks.Coat coat = null)
        {
            double x = s.Mid(0), z = s.Mid(2), r = Math.Max(s.Half(0), s.Half(2)), foot = s.Lo[1], low = ball.Lo[1], high = s.Hi[1] - foot, end = ball.Mid(1) - ball.Half(1) * .22, turn = Sculpt.Dice(seed, 3) * 6.28, lean = r * .5; var bark = s.Col;
            double mx = x + Math.Cos(turn) * lean, mz = z + Math.Sin(turn) * lean, my = (foot + end) / 2; Barks.Trunk(m, coat, C(x, foot - .03, z), C(mx, my, mz), C(x, end, z), new[] { r * .98, r * .74, r * .42 }, bark, seed);
            for (int k = 0; k < 4; k++)
            {
                double w = 2 * Math.PI * (k + .4 * Sculpt.Dice(k, seed + 7)) / 4 + seed * .7, cs = Math.Cos(w), sn = Math.Sin(w), from = Math.Max(foot + high * .45, low - ball.Half(1) * (.02 + .16 * (k & 1))), far = .52 + .1 * Sculpt.Dice(k, seed + 9);
                Barks.Bough(m, coat, C(mx + (x - mx) * .4, from, mz + (z - mz) * .4), C(x + cs * ball.Half(0) * far * .55, from + ball.Half(1) * .22, z + sn * ball.Half(2) * far * .55), C(ball.Mid(0) + cs * ball.Half(0) * far, ball.Mid(1) - ball.Half(1) * .32, ball.Mid(2) + sn * ball.Half(2) * far), r * .50, r * .22, bark, seed * 5 + k);
            }
        }

        // step U1007: the two trees that carry something. The tree house stood on a sawn-off stump and its crown hung in the air above the roof: the stump goes on through the roof, and three boughs grow round the
        // house up into the crown. The tree with the rope swing is one trunk that leans out over the water with the bough the rope hangs from.
        public static bool Bearer(string type) => type == "dec_48" || type == "dec_89" || type == "bare_89";
        public static bool Timber(string type, Sculpt.Part q) => type == "dec_48" ? q.Faces == 28 && q.Lo[1] < .05 : Bearer(type) && q.Faces >= 24 && q.Col[0] < .22 && q.Col[1] < .5 * q.Col[0];
        // step U1010: the lantern under the eaves of the tree house: how high it burns and how far before the middle; it burns in the evening like those one places oneself (Evening.Lamps)
        public const int HUT = 48; public const double HUT_Y = 1.0400, HUT_Z = .0550;
        public static void Bear(Sculpt m, string type, double[] col, Barks.Coat coat)
        {
            if (type == "dec_48")
            {
                const double Z = -.11; Barks.Trunk(m, coat, C(0, -.03, Z), C(.012, .80, Z - .02), C(0, 1.62, -.19), new[] { .125, .095, .055 }, col, 48, .9);
                foreach (int s in new[] { -1, 1 }) { Barks.Bough(m, coat, C(.02 * s, .42, Z), C(.52 * s, .66, Z - .10), C(.24 * s, 1.52, -.20 + .04 * s), .060, .028, col, 60 + s); Barks.Bough(m, coat, C(.388 * s, .93, -.165), C(.45 * s, 1.18, -.06), C(.26 * s, 1.55, .00), .028, .013, col, 63 + s); }
                Barks.Bough(m, coat, C(0, .50, Z), C(.03, .74, -.56), C(-.04, 1.50, -.42), .058, .026, col, 66); Ornaments.Put(m, Herds.WatchLamp, C(0, HUT_Y + .0570 * 1.20, HUT_Z), 1.20, .3); return;
            }
            // step U1147: the board to jump off lay half over the water on nothing: it has piles down to the bottom, and so has the stand of the paddles
            foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { .022, .178 }) m.Stick(new[] { C(.108 * s, -.80, z), C(.108 * s, -.30, z), C(.108 * s, .04, z) }, new[] { .0170, .0165, .0150 }, C(.20, .095, .035), t => .8 + .3 * t, 6); m.Stick(new[] { C(-.26, -.45, .04), C(-.26, .02, .04) }, new[] { .019, .019 }, C(.25, .10, .03), t => 1, 6);
            Barks.Trunk(m, coat, C(0, -.03, -.235), C(.012, .74, -.02), C(0, 1.31, .62), new[] { .118, .080, .030 }, col, 89, .5);
            Barks.Bough(m, coat, C(.005, .92, .10), C(.10, 1.16, .06), C(.20, 1.40, .20), .046, .020, col, 90); Barks.Bough(m, coat, C(0, .98, .15), C(-.10, 1.20, .02), C(-.14, 1.46, -.08), .044, .020, col, 91);
        }
    }
}
