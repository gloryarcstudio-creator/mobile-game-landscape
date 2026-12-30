// Step U1148: the meadow's flowers from a step away. The heads of Core/Wildflowers have to be cheap, a field of them is drawn at once, and on a walk one saw it: clover was a pink crystal, a daisy's petals were sawn
// off. Right before the camera of a walk (Runtime/LawnView, within NEAR) these stand in their place: petals with a groove and a round end, clover of thirty florets, a poppy with its ruffled edge and its pod.
// As those: about one unit wide to each side, the stalk ends at 0, 0, 0, y is up.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Flowerheads
    {
        public const double NEAR = 2.6;                    // cells from the camera
        static readonly Sculpt[] heads = new Sculpt[Lawn.CORNFLOWER + 1]; static Sculpt trefoil; static readonly double[] GREEN = { .10, .34, .06 };
        static double[] C(params double[] c) => c;
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);
        static Sculpt New() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());

        public static Sculpt Head(int kind)
        {
            if (kind <= Lawn.GRASS || kind > Lawn.CORNFLOWER) return null; if (heads[kind] != null) return heads[kind]; var m = New();
            switch (kind) { case Lawn.DAISY: Daisy(m); break; case Lawn.BUTTERCUP: Buttercup(m); break; case Lawn.CLOVER: Clover(m); break; case Lawn.POPPY: Poppy(m); break; case Lawn.CORNFLOWER: Cornflower(m); break; default: Bells(m); break; }
            return heads[kind] = m;
        }
        public static Sculpt Trefoil
        {
            get
            {
                if (trefoil != null) return trefoil; var m = New(); double[] deep = C(.085, .30, .055), rim = C(.15, .41, .08), mark = C(.24, .50, .19); (double r, double wide, double y)[] at = { (.05, .0, .0), (.28, .17, .04), (.46, .30, .075), (.60, .38, .09), (.74, .41, .09), (.90, .36, .07), (.98, .20, .05) };      // each leaflet with the pale bow across it
                for (int k = 0; k < 3; k++) Leaf(m, 2 * Math.PI * k / 3, at, 5, (u, v) => Mix(Mix(deep, rim, u / 6.0), mark, Math.Max(0, 1 - Math.Abs(at[u].r - (.66 - .16 * v * v)) / .13)), (u, v) => .035 * Math.Abs(v) - .02);
                return trefoil = m;
            }
        }

        // a petal along the way w: rows of so many corners, so far out, so wide to each side, so high. paint(row, v), v: across it from -1 to 1; dent(row, v): so much higher
        static void Leaf(Sculpt m, double w, (double r, double wide, double y)[] at, int across, Func<int, double, double[]> paint, Func<int, double, double> dent)
        {
            double co = Math.Cos(w), si = Math.Sin(w); int from = m.Count, first = m.Tri.Count; for (int u = 0; u < at.Length; u++) for (int k = 0; k < across; k++)
            {
                double v = 2.0 * k / (across - 1) - 1; var (r, wide, y) = at[u]; m.Corner(C(co * r - si * v * wide, y + dent(u, v), si * r + co * v * wide), C(0, 1, 0), paint(u, v));
            }
            for (int u = 0; u + 1 < at.Length; u++) for (int k = 0; k + 1 < across; k++) { int a = from + u * across + k, c = a + across; m.Face(a, c, a + 1); m.Face(a + 1, c, c + 1); }
            Up(m, from, first);
        }
        // the light of what lies between: from its own faces and from above, so that a flower is never dark on one side
        static void Up(Sculpt m, int from, int first, double above = .8) { m.Light(from, first); for (int k = from; k < m.Count; k++) { double s = m.Nor[k * 3 + 1] < 0 ? -1 : 1, x = m.Nor[k * 3] * s, y = m.Nor[k * 3 + 1] * s + above, z = m.Nor[k * 3 + 2] * s, l = Math.Sqrt(x * x + y * y + z * z); if (l < 1e-6) { x = z = 0; y = l = 1; } m.Nor[k * 3] = x / l; m.Nor[k * 3 + 1] = y / l; m.Nor[k * 3 + 2] = z / l; } }

        // a round cushion of small grains
        static void Cushion(Sculpt m, double r, double y, double high, double[] top, double[] rim, int sides, int seed)
        {
            const int ROWS = 3; int from = m.Count, first = m.Tri.Count; for (int u = 0; u < ROWS; u++) for (int k = 0; k < sides; k++) { double t = u / (double)ROWS, w = 2 * Math.PI * (k + .5 * (u & 1)) / sides, a = t * Math.PI / 2; m.Corner(C(Math.Cos(w) * r * Math.Cos(a), y + high * Math.Sin(a), Math.Sin(w) * r * Math.Cos(a)), C(0, 1, 0), Mix(rim, top, t), .80 + .36 * Sculpt.Dice(k + u * 31, seed)); }
            for (int u = 0; u + 1 < ROWS; u++) for (int k = 0; k < sides; k++) { int a = from + u * sides + k, b = from + u * sides + (k + 1) % sides, c = a + sides, d = b + sides; if ((u & 1) == 0) { m.Face(a, b, c); m.Face(b, d, c); } else { m.Face(a, b, d); m.Face(a, d, c); } }
            int tip = m.Corner(C(0, y + high, 0), C(0, 1, 0), top); for (int k = 0; k < sides; k++) m.Face(tip, from + (ROWS - 1) * sides + k, from + (ROWS - 1) * sides + (k + 1) % sides); Up(m, from, first);
        }
        // threads with a grain at their end, round the middle
        static void Threads(Sculpt m, int many, double r0, double y0, double r1, double y1, double thick, double[] foot, double[] end, int seed)
        {
            for (int k = 0; k < many; k++)
            {
                double w = 2 * Math.PI * (k + .5 * Sculpt.Dice(k, seed)) / many, far = .84 + .3 * Sculpt.Dice(k, seed + 1), c = Math.Cos(w), s = Math.Sin(w); int from = m.Count, first = m.Tri.Count; void P(double r, double y, double side, double[] col) => m.Corner(C(c * r - s * side, y, s * r + c * side), C(0, 1, 0), col);
                P(r0, y0, 0, foot); P(r0 + (r1 - r0) * far * .82, y0 + (y1 - y0) * far * .86, -thick, end); P(r0 + (r1 - r0) * far * .82, y0 + (y1 - y0) * far * .86, thick, end); P(r0 + (r1 - r0) * far, y0 + (y1 - y0) * far, 0, end); m.Face(from, from + 1, from + 2); m.Face(from + 1, from + 3, from + 2); Up(m, from, first);
            }
        }

        static void Daisy(Sculpt m)
        {
            const int N = 15; double[] foot = C(.80, .81, .66), white = C(1, .985, .95), groove = C(.86, .86, .84); for (int k = 0; k < N; k++)
            {
                double w = 2 * Math.PI * (k + .35 * (Sculpt.Dice(k, 3) - .5)) / N, far = .93 + .12 * Sculpt.Dice(k, 8), up = (k & 1) * .035 - .05 * Sculpt.Dice(k, 5), droop = .06 * Sculpt.Dice(k, 6);
                Leaf(m, w, new[] { (.16, .050, .03), (.42 * far, .098, .11 + up), (.70 * far, .122, .11 + up - droop * .4), (.90 * far, .104, .07 + up - droop), (1.00 * far, .052, .04 + up - droop * 1.3) }, 3, (u, v) => u == 0 ? foot : v == 0 ? Mix(groove, white, u / 5.0) : white, (u, v) => v == 0 ? -.018 : 0);
            }
            Cushion(m, .27, .07, .15, C(1, .74, .12), C(.86, .44, .03), 9, 71);
        }

        static void Buttercup(Sculpt m)
        {
            double[] deep = C(.66, .40, .02), gold = C(1, .70, .05), rim = C(1, .80, .16); for (int k = 0; k < 5; k++) Leaf(m, 2 * Math.PI * (k + .08 * (Sculpt.Dice(k, 9) - .5)) / 5, new[] { (.05, .04, .0), (.34, .27, .08 + .02 * (k & 1)), (.64, .43, .22 + .02 * (k & 1)), (.84, .37, .36), (.93, .18, .42) }, 5, (u, v) => u == 0 ? deep : Mix(u == 1 ? Mix(deep, gold, .6) : gold, rim, u > 2 ? .8 : 0), (u, v) => .10 * v * v);
            Threads(m, 14, .08, .05, .34, .26, .028, C(.80, .56, .04), C(1, .82, .22), 41); Cushion(m, .15, .06, .13, C(.46, .58, .08), C(.34, .46, .05), 6, 73);
        }

        static void Clover(Sculpt m)
        {
            // florets that lie on a ball like shingles, each from its root down and outwards, its end lifted off; those at the top are short and still closed. Dark at the root and pale at the tip, so each stands out from the next
            const int N = 58; double[] pale = C(.97, .70, .80), pink = C(.90, .40, .60), dark = C(.70, .15, .39); Cushion(m, .62, .10, .82, dark, C(.55, .14, .32), 9, 75); for (int k = 0; k < N; k++)
            {
                double t = (k + .5) / N, a0 = Math.Acos(1 - 1.36 * t) - .12, w = k * 2.39996, c = Math.Cos(w), s = Math.Sin(w), size = .90 + .2 * Sculpt.Dice(k, 11), lift = .10 + .16 * t, reach = (.42 + .16 * t) * size, wide = .135 * (.8 + .4 * Math.Min(1, 2 * t)), light = .90 + .2 * Sculpt.Dice(k, 13); int from = m.Count, first = m.Tri.Count; if (a0 < 0) a0 = 0;
                void P(double along, double side, double up, double[] col) { double a = a0 + reach * along, q = Math.Sin(a), h = Math.Cos(a), r = .80 + up; m.Corner(C(c * q * r - s * side, .50 + h * r * .80, s * q * r + c * side), C(c * q, h + .3, s * q), col, light); }
                double[] body = Mix(dark, pink, .55 + .45 * t), tip = Mix(pink, pale, .35 + .65 * t); P(0, -.4 * wide, 0, dark); P(0, .4 * wide, 0, dark); P(.6, -wide, .03 + lift * .3, body); P(.55, 0, .075 + lift * .4, Mix(body, tip, .5)); P(.6, wide, .03 + lift * .3, body); P(1, -.38 * wide, .02 + lift, tip); P(1.05, .38 * wide, .02 + lift, tip);
                m.Face(from, from + 2, from + 3); m.Face(from, from + 3, from + 1); m.Face(from + 1, from + 3, from + 4); m.Face(from + 2, from + 5, from + 3); m.Face(from + 3, from + 5, from + 6); m.Face(from + 3, from + 6, from + 4); Up(m, from, first, .5);
            }
        }

        static void Poppy(Sculpt m)
        {
            double[] black = C(.045, .012, .025), red = C(.86, .055, .025), bright = C(.96, .13, .05); for (int k = 0; k < 4; k++)
            {
                double up = k % 2 * .06; int seed = k; Leaf(m, Math.PI * k / 2 + .12 * (Sculpt.Dice(k, 5) - .5), new[] { (.05, .05, up), (.32, .34, .13 + up), (.60, .54, .27 + up), (.84, .56, .40 + up), (.97, .40, .46 + up) }, 7, (u, v) => u == 0 ? black : u == 1 ? Mix(black, red, .25 + .5 * Math.Abs(v)) : Mix(red, bright, u == 4 ? .9 : (.5 + .5 * Math.Cos(v * 9)) * .6), (u, v) => .10 * v * v + (u > 1 ? .035 * (u - 1) * (Sculpt.Dice((int)Math.Round(v * 3) + 3, seed * 7 + 2) - .5) : 0));
            }
            Threads(m, 18, .10, .08, .36, .30, .026, C(.05, .03, .07), C(.04, .035, .09), 43);
            // the pod and the star on its lid
            int from = m.Count, first = m.Tri.Count; const int S = 10; double[] r = { .09, .155, .165 }, y = { .06, .16, .30 }; for (int u = 0; u < 3; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S; m.Corner(C(Math.Cos(w) * r[u], y[u], Math.Sin(w) * r[u]), C(Math.Cos(w), .3, Math.Sin(w)), C(.17, .30, .11), (k & 1) == 0 ? 1.1 : .8); } for (int u = 0; u < 2; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, a + S, b); m.Face(b, a + S, b + S); }
            int lid = m.Corner(C(0, .335, 0), C(0, 1, 0), C(.10, .09, .07)); for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S; m.Corner(C(Math.Cos(w) * .175, .305, Math.Sin(w) * .175), C(0, 1, 0), (k & 1) == 0 ? C(.08, .06, .07) : C(.30, .42, .18)); } for (int k = 0; k < S; k++) m.Face(lid, lid + 1 + k, lid + 1 + (k + 1) % S); Up(m, from, first);
        }

        static void Cornflower(Sculpt m)
        {
            double[] violet = C(.15, .05, .44), blue = C(.10, .20, .84), light = C(.20, .36, .96); for (int k = 0; k < 9; k++)
            {
                // a trumpet that ends in five teeth
                double w0 = 2 * Math.PI * (k + .3 * (Sculpt.Dice(k, 6) - .5)) / 9, far = .92 + .14 * Sculpt.Dice(k, 7), up = .05 * Sculpt.Dice(k, 8); int from = m.Count, first = m.Tri.Count; void P(double w, double r, double y, double[] c) => m.Corner(C(Math.Cos(w0 + w) * r, y, Math.Sin(w0 + w) * r), C(0, 1, 0), c);
                P(0, .10, .05, violet); P(-.13, .46, .22, blue); P(0, .48, .17, Mix(violet, blue, .6)); P(.13, .46, .22, blue); for (int q = 0; q < 9; q++) { double a = (q - 4) / 4.0; bool tooth = (q & 1) == 0; P(a * .36, (tooth ? 1 - .14 * a * a : .74 - .05 * a * a) * far, (tooth ? .36 : .28) + up + .06 * a * a, tooth ? light : blue); }
                m.Face(from, from + 1, from + 2); m.Face(from, from + 2, from + 3); int e = from + 4; for (int q = 0; q < 8; q++) m.Face(from + (q < 3 ? 1 : q < 5 ? 2 : 3), e + q, e + q + 1); m.Face(from + 1, e + 3, from + 2); m.Face(from + 2, e + 5, from + 3); Up(m, from, first);
            }
            Threads(m, 16, .04, .10, .30, .46, .030, C(.20, .05, .40), C(.36, .10, .52), 45); Cushion(m, .15, .08, .16, C(.30, .07, .46), C(.13, .05, .34), 7, 77);
        }

        static void Bells(Sculpt m)
        {
            double[] deep = C(.19, .16, .62), mid = C(.31, .29, .82), pale = C(.48, .46, .96); double[][] way = { C(0, 0, 0), C(.16, .34, .03), C(.44, .60, .03), C(.86, .70, 0), C(1.16, .62, -.02), C(1.38, .45, -.04) }; m.Stick(way, new[] { .055, .052, .048, .040, .034, .028 }, GREEN, t => 1.1, 5);
            void Bell(double[] at, double size, double lean, int seed)
            {
                const int S = 10; double[] r = { .10, .26, .34, .38, .47 }, d = { .02, .10, .34, .60, .80 }; double tilt = Math.Sin(lean), down = Math.Cos(lean); int from = m.Count, first = m.Tri.Count;
                for (int u = 0; u < 5; u++) for (int k = 0; k < S; k++) { double w = 2 * Math.PI * k / S; bool tooth = (k & 1) == 0; double q = r[u] * (u == 4 ? tooth ? 1.22 : .92 : u > 0 ? tooth ? 1.03 : .97 : 1), h = d[u] + (u == 4 && tooth ? .13 : 0); m.Corner(C(at[0] + (Math.Cos(w) * q + tilt * h) * size, at[1] - down * h * size, at[2] + Math.Sin(w) * q * size), C(Math.Cos(w), .5, Math.Sin(w)), u == 0 ? GREEN : u == 4 ? pale : Mix(deep, mid, u / 3.0), tooth ? 1.06 : .90); }
                for (int u = 0; u < 4; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } int cap = m.Corner(C(at[0], at[1] + .03 * size, at[2]), C(0, 1, 0), GREEN); for (int k = 0; k < S; k++) m.Face(cap, from + (k + 1) % S, from + k); Up(m, from, first, .55);
                // five green tongues that hold it, and the thread within
                for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * (k + .3) / 5, c = Math.Cos(w), s = Math.Sin(w); int f = m.Count, g = m.Tri.Count; void P(double q, double h, double side) => m.Corner(C(at[0] + (c * q - s * side + tilt * h) * size, at[1] - down * h * size, at[2] + (s * q + c * side) * size), C(c, .5, s), GREEN, 1.2); P(.15, .03, -.07); P(.15, .03, .07); P(.36, .30, 0); m.Face(f, f + 1, f + 2); Up(m, f, g, .5); }
                m.Stick(new[] { at, C(at[0] + tilt * .92 * size, at[1] - down * .92 * size, at[2]) }, new[] { .022 * size, .034 * size }, C(.86, .82, .52), t => 1.1, 3);
            }
            Bell(C(.40, .56, .16), .80, -.15, 1); Bell(C(.90, .68, -.14), .76, .10, 2); Bell(C(1.38, .45, -.03), .64, .35, 3);
        }
    }
}
