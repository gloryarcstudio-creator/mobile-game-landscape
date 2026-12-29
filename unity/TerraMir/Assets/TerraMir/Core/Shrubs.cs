// Step U774: the four low plants of the islands' slopes and gardens. The exported ones were a stone's shape painted green with a few cones or boxes on it, and at the beginning of the game two dozen of
// them lie around the first house like mossy boulders. Here they are plants: lavender with a sheaf of narrow leaves and flowering stalks, sage of soft grey leaves, bougainvillea with its bright bracts,
// hibiscus with open flowers. Each stands on the ground at the middle, is as large as the old one, and is drawn as the trees are (Shaders/Foliage, both sides of a leaf).
// Step U1015: the leaves and the blossoms of the last two are cards with the pictures of Core/Corollas; the red stars of the hibiscus on dark green looked like Christmas: they are rose, coral and peach.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Shrubs
    {
        public static readonly string[] Kinds = { "lavender", "sageGarden", "bougainvillea", "hibiscus" };
        static double[] C(params double[] c) => c;
        static double Dice(double a, double b) => Sculpt.Dice(a, b);
        static double[] Mixed(double[] a, double[] b, double k) => C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);

        // twig: for every corner its place in the picture and which picture it is, 0 for none
        public static bool Make(string kind, List<double> pos, List<double> nor, List<double> col, List<int> tri, List<float> twig = null)
        {
            var m = new Sculpt(pos, nor, col, tri); var cards = new Barks.Coat();
            if (kind == "lavender") Lavender(m); else if (kind == "sageGarden") Sage(m, cards); else if (kind == "bougainvillea") Bougainvillea(m, cards); else if (kind == "hibiscus") Hibiscus(m, cards); else return false;
            if (twig != null) { var of = new float[m.Count * 3]; for (int k = 0; k < cards.At.Count; k++) { int v = cards.At[k] * 3; of[v] = (float)cards.U[k]; of[v + 1] = (float)cards.V[k]; of[v + 2] = Corollas.CARD; } twig.AddRange(of); }
            return true;
        }

        // a plant that would stand in the mountain brook (its samples [x, y, z]) is left out
        public static bool InBrook(string kind, double x, double z, double size, List<double[]> brook)
        {
            if (brook == null || (kind != "palmFan" && kind != "coastFan453" && Array.IndexOf(Kinds, kind) < 0)) return false; double r = .16 + (kind == "palmFan" || kind == "coastFan453" ? .08 : .28) * size;
            foreach (var p in brook) if ((p[0] - x) * (p[0] - x) + (p[2] - z) * (p[2] - z) < r * r) return true; return false;
        }

        // a narrow leaf or a stalk that bends over: from its foot along d, `drop` of its length lower at the end; lit from above
        static double[] Strap(Sculpt m, double[] foot, double[] d, double length, double wide, double drop, double[] c, double[] tip, double light)
        {
            var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .97 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(side, d); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]); var n = Sculpt.Unit(C(up[0] * .5 + d[0] * .3, up[1] * .5 + .6, up[2] * .5 + d[2] * .3));
            double[] At(double u, double w) => C(foot[0] + d[0] * length * u + side[0] * w, foot[1] + d[1] * length * u - drop * length * u * u, foot[2] + d[2] * length * u + side[2] * w);
            int a = m.Corner(At(0, wide * .6), n, c, light * .62), b = m.Corner(At(0, -wide * .6), n, c, light * .62), e = m.Corner(At(.55, wide), n, Mixed(c, tip, .5), light * .92), f = m.Corner(At(.55, -wide), n, Mixed(c, tip, .5), light * .92), t = m.Corner(At(1, 0), n, tip, light * 1.08);
            m.Face(a, b, e); m.Face(b, f, e); m.Face(e, f, t); return At(1, 0);
        }

        // a mound of leaves over a dark heart; sprigs: step U1019, narrow ones (Core/Sprigs) in place of single leaves
        static void Mound(Sculpt m, double[] mid, double[] half, int leaves, double leaf, double[] c, double[] tip, int seed, double open = .5, Barks.Coat cards = null, bool sprigs = false)
        {
            const int AROUND = 8, UP = 3; int from = m.Count;
            for (int u = 0; u <= UP; u++) for (int k = 0; k < AROUND; k++) { double a = Math.PI * (.06 + .62 * u / UP), w = 2 * Math.PI * (k + .5 * u) / AROUND, r = .78 + .1 * Dice(k + seed, u); var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(mid[0] + d[0] * half[0] * r, mid[1] + d[1] * half[1] * r, mid[2] + d[2] * half[2] * r), d, c, .42 + .14 * d[1]); }
            for (int u = 0; u < UP; u++) for (int k = 0; k < AROUND; k++) { int a = from + u * AROUND + k, b = from + u * AROUND + (k + 1) % AROUND; m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); } for (int k = 1; k + 1 < AROUND; k++) m.Face(from, from + k, from + k + 1);
            for (int k = 0; k < leaves; k++)
            {
                double y = 1 - 1.42 * (k + .5) / leaves, w = k * 2.39996 + seed, s = Math.Sqrt(1 - y * y); var d = C(s * Math.Cos(w), y, s * Math.Sin(w)); double r = .80 + .22 * Dice(k, seed), turn = Dice(k + 5, seed) * 6.283;
                var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .95 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(side, d); if (up[1] < 0) up = C(-up[0], -up[1], -up[2]); var t = new double[3]; for (int i = 0; i < 3; i++) t[i] = side[i] * Math.Cos(turn) * .8 + up[i] * (.35 + .5 * Math.Sin(turn)) + d[i] * open;
                var foot = C(mid[0] + d[0] * half[0] * r, mid[1] + d[1] * half[1] * r, mid[2] + d[2] * half[2] * r); double size = leaf * (.8 + .45 * Dice(k, seed + 4)), light = (.76 + .34 * (y + 1) / 2) * (.86 + .28 * Dice(k + 3, seed + 1)); var tone = Mixed(c, tip, Math.Max(0, Math.Min(1, .15 + .55 * (y + .4) + .4 * (Dice(k, seed + 8) - .5))));
                if (cards == null) Crowns.Blade(m, foot, Sculpt.Unit(t), d, size, tone, light); else if (sprigs) Sprigs.Sprig(m, cards, foot, Sculpt.Unit(t), d, size * 1.65, size * .50, Mixed(c, tone, .5), tone, light * 1.1); else Corollas.Leaf(m, cards, foot, Sculpt.Unit(t), d, size * 1.1, tone, light, false);
            }
        }

        // an open flower that looks along d
        public static void Bloom(Sculpt m, double[] at, double[] d, double size, int petals, double[] c, double[] throat, double cup, double turn)
        {
            var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .95 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(d, side); double[] Out(double w, double far, double high) => C(at[0] + (side[0] * Math.Cos(w) + up[0] * Math.Sin(w)) * far + d[0] * high, at[1] + (side[1] * Math.Cos(w) + up[1] * Math.Sin(w)) * far + d[1] * high, at[2] + (side[2] * Math.Cos(w) + up[2] * Math.Sin(w)) * far + d[2] * high);
            for (int k = 0; k < petals; k++)
            {
                double w = turn + 2 * Math.PI * k / petals, half = 2.6 / petals; var g = Sculpt.Unit(C(d[0] * 1.2 + side[0] * -Math.Cos(w) * cup, d[1] * 1.2 + side[1] * -Math.Cos(w) * cup + .4, d[2] * 1.2 + side[2] * -Math.Cos(w) * cup)); double light = .92 + .12 * (k & 1);
                // step U1039: a petal with round shoulders in place of a kite, and a heart in the middle
                double near = Math.Min(.62, half * .88), far = Math.Min(.50, half * .70); int a = m.Corner(at, g, throat, light * .8), l = m.Corner(Out(w - near, size * .52, size * cup * .30), g, c, light * .92), r = m.Corner(Out(w + near, size * .52, size * cup * .30), g, c, light * .92), tl = m.Corner(Out(w - far, size * .88, size * cup * .66), g, c, light * 1.04), tr = m.Corner(Out(w + far, size * .88, size * cup * .66), g, c, light * 1.04), end = m.Corner(Out(w, size, size * cup * .74), g, c, light * 1.12);
                m.Face(a, l, r); m.Face(l, tl, r); m.Face(r, tl, tr); m.Face(tl, end, tr);
            }
            int top = m.Corner(Out(0, 0, size * (.20 + .14 * cup)), d, throat, 1.15); const int ROUND = 5; for (int k = 0; k < ROUND; k++) { double w = turn + 2 * Math.PI * k / ROUND; m.Corner(Out(w, size * .24, size * (.05 + .10 * cup)), Sculpt.Unit(C(d[0] + side[0] * Math.Cos(w) + up[0] * Math.Sin(w), d[1] + side[1] * Math.Cos(w) + up[1] * Math.Sin(w), d[2] + side[2] * Math.Cos(w) + up[2] * Math.Sin(w))), throat, .82); } for (int k = 0; k < ROUND; k++) m.Face(top, top + 1 + k, top + 1 + (k + 1) % ROUND);
        }

        // an ear of small flowers around a stalk's end. Step U1096: on a walk it was a purple rod with facets; here are rings of buds, each a keel with a light tip, a gap over the lowest ring, and now and then a bud that is open
        static void Ear(Sculpt m, double[] foot, double[] d, double length, double wide, double[] c, double[] top, double turn)
        {
            double[] U = { 0, .21, .345, .475, .60, .72, .835 }, R = { .84, 1.02, 1.05, .99, .89, .74, .52 }; const int N = 5; const double HALF = .60; var side = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .95 ? C(0, 1, 0) : C(1, 0, 0))); var up = Rounding.Cross(d, side);
            double[] Way(double w, double lift) => C(side[0] * Math.Cos(w) + up[0] * Math.Sin(w) + d[0] * lift, side[1] * Math.Cos(w) + up[1] * Math.Sin(w) + d[1] * lift + .25, side[2] * Math.Cos(w) + up[2] * Math.Sin(w) + d[2] * lift);
            double[] At(double u, double r, double w) => C(foot[0] + d[0] * length * u + (side[0] * Math.Cos(w) + up[0] * Math.Sin(w)) * wide * r, foot[1] + d[1] * length * u + (side[1] * Math.Cos(w) + up[1] * Math.Sin(w)) * wide * r, foot[2] + d[2] * length * u + (side[2] * Math.Cos(w) + up[2] * Math.Sin(w)) * wide * r);
            int core = m.Count; for (int k = 0; k < 3; k++) { double w = turn + 2 * Math.PI * k / 3; m.Corner(At(-.02, .34, w), Way(w, 0), c, .55); m.Corner(At(.94, .20, w), Way(w, 0), c, .70); } for (int k = 0; k < 3; k++) { int a = core + k * 2, b = core + (k + 1) % 3 * 2; m.Face(a, b, a + 1); m.Face(b, b + 1, a + 1); }
            for (int r = 0; r < U.Length; r++) for (int k = 0; k < N; k++)
                {
                    double w = turn + 2 * Math.PI * (k + .5 * (r & 1)) / N + .25 * (Dice(k + r * 7, turn) - .5), u = U[r] + .018 * (Dice(k, r + turn) - .5), tone = .90 + .22 * Dice(k + 3, r * 5 + turn);
                    int a = m.Corner(At(u - .012, .34, w - HALF), Way(w - HALF, .1), c, .66), b = m.Corner(At(u - .012, .34, w + HALF), Way(w + HALF, .1), c, .66), mid = m.Corner(At(u + .055, R[r], w), Way(w, -.15), Mixed(c, top, .30 + .45 * u), tone * .96), tip = m.Corner(At(u + .165, R[r] * .74, w), Way(w, .55), Mixed(c, top, .60 + .40 * u), tone * 1.18);
                    m.Face(a, b, mid); m.Face(a, mid, tip); m.Face(mid, b, tip); if (Dice(k * 3 + 1, r * 11 + turn) < .72 || r == U.Length - 1) continue;
                    double[] lip = C(Math.Min(1, top[0] * 1.35 + .08), Math.Min(1, top[1] * 1.45 + .06), Math.Min(1, top[2] * 1.12 + .04)); int l = m.Corner(At(u + .115, R[r] * 1.12, w - .36), Way(w, .1), lip, 1), q = m.Corner(At(u + .115, R[r] * 1.12, w + .36), Way(w, .1), lip, 1), low = m.Corner(At(u + .020, R[r] * 1.26, w), Way(w, -.1), lip, .92), high = m.Corner(At(u + .150, R[r] * 1.02, w), Way(w, .3), lip, .86); m.Face(l, low, q); m.Face(l, q, high);
                }
            int end = m.Corner(At(1.06, 0, 0), d, top, 1.2); for (int k = 0; k < 3; k++) { double w = turn + 2 * Math.PI * k / 3; m.Corner(At(.90, .30, w), Way(w, .3), c, .95); } for (int k = 0; k < 3; k++) m.Face(end, end + 1 + k, end + 1 + (k + 1) % 3);
        }

        static void Lavender(Sculpt m)
        {
            double[] leaf = { .14, .28, .10 }, pale = { .40, .58, .27 }, stalk = { .17, .30, .10 }, bud = { .17, .075, .42 }, open = { .42, .25, .80 };
            for (int k = 0; k < 44; k++) { double w = k * 2.39996, u = Math.Sqrt((k + .5) / 44), e = (78 - 58 * u) * Math.PI / 180, r = .03 + .10 * u; Strap(m, C(Math.Cos(w) * r, .0, Math.Sin(w) * r), C(Math.Cos(w) * Math.Cos(e), Math.Sin(e), Math.Sin(w) * Math.Cos(e)), .24 + .09 * Dice(k, 2), .016, .10 + .22 * u, leaf, pale, .84 + .34 * Dice(k, 3)); }
            for (int k = 0; k < 24; k++)
            {
                double w = k * 2.39996 + .7, u = Math.Sqrt((k + .5) / 24), e = (86 - 40 * u) * Math.PI / 180, r = .02 + .07 * u, l = (.35 + .10 * Dice(k, 6)) * (1 - .10 * u); var d = C(Math.Cos(w) * Math.Cos(e), Math.Sin(e), Math.Sin(w) * Math.Cos(e));
                var end = Strap(m, C(Math.Cos(w) * r, .02, Math.Sin(w) * r), d, l, .0055, .03, stalk, stalk, 1); double up = .25; var way = Sculpt.Unit(C(d[0], d[1] + up, d[2])); Ear(m, C(end[0] - way[0] * .012, end[1] - way[1] * .012, end[2] - way[2] * .012), way, .115 + .035 * Dice(k, 8), .0195, bud, open, k);
            }
        }

        static void Sage(Sculpt m, Barks.Coat cards)
        {
            double[] leaf = { .20, .38, .13 }, pale = { .52, .70, .34 }, bud = { .24, .18, .58 }, open = { .48, .44, .86 };
            for (int q = 0; q < 4; q++) { double w = q * 1.9 + .4, r = q == 0 ? 0 : .155, s = q == 0 ? 1.12 : .80 + .1 * Dice(q, 3); Mound(m, C(Math.Cos(w) * r, .085 * s, Math.Sin(w) * r), C(.185 * s, .205 * s, .185 * s), q == 0 ? 44 : 30, .095, leaf, pale, q * 5 + 2, .75, cards, true); }
            for (int k = 0; k < 6; k++) { double w = k * 2.39996, r = .06 + .13 * k / 6; var d = Sculpt.Unit(C(Math.Cos(w) * .35, 1, Math.Sin(w) * .35)); Ear(m, C(Math.Cos(w) * r, .24 - .1 * r, Math.Sin(w) * r), d, .17 + .04 * Dice(k, 4), .017, bud, open, k); }
        }

        static void Bougainvillea(Sculpt m, Barks.Coat cards)
        {
            double[] leaf = { .10, .33, .05 }, fresh = { .32, .60, .10 }, bract = { .78, .06, .34 }, light = { .92, .22, .52 };
            for (int q = 0; q < 4; q++)
            {
                double w = q * 2.1 + .9, r = q == 0 ? 0 : .17, s = q == 0 ? 1.15 : .82; var mid = C(Math.Cos(w) * r, .13 * s, Math.Sin(w) * r); var half = C(.20 * s, .25 * s, .20 * s); Mound(m, mid, half, q == 0 ? 36 : 24, .085, leaf, fresh, q * 7 + 1, .5, cards);
                for (int k = 0; k < 11; k++) { double y = 1 - .95 * (k + .4) / 11, a = k * 2.39996 + q, n = Math.Sqrt(1 - y * y); var d = C(n * Math.Cos(a), y, n * Math.Sin(a)); Corollas.Flower(m, cards, C(mid[0] + d[0] * half[0] * 1.04, mid[1] + d[1] * half[1] * 1.04, mid[2] + d[2] * half[2] * 1.04), d, .050 + .014 * Dice(k, q), Mixed(bract, light, Dice(k, q + 3)), a * 3, false, .42); }
            }
        }

        static void Hibiscus(Sculpt m, Barks.Coat cards)
        {
            double[] leaf = { .07, .30, .05 }, fresh = { .24, .55, .09 }, gold = { .98, .74, .12 }; double[][] hue = { C(.90, .17, .30), C(.95, .30, .13), C(.97, .58, .40) };
            for (int q = 0; q < 3; q++) { double w = q * 2.09 + .3, r = .12, s = .86 + .2 * Dice(q, 5); var mid = C(Math.Cos(w) * r, .11 * s, Math.Sin(w) * r); var half = C(.185 * s, .20 * s, .185 * s); Mound(m, mid, half, 34, .105, leaf, fresh, q * 3 + 4, .5, cards);
                for (int k = 0; k < 4; k++) { double y = .95 - .24 * k, a = w + (k - 1.5) * 1.15, n = Math.Sqrt(1 - y * y); var d = Sculpt.Unit(C(n * Math.Cos(a), y, n * Math.Sin(a))); double size = .078 + .014 * Dice(k, q); var at = C(mid[0] + d[0] * half[0] * 1.05, mid[1] + d[1] * half[1] * 1.05, mid[2] + d[2] * half[2] * 1.05); Corollas.Flower(m, cards, at, d, size, hue[q], a, false, .30); Strap(m, at, d, size * .95, .0055, 0, gold, gold, 1.1); } }
        }
    }
}
