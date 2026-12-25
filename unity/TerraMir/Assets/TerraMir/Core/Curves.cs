// Step U728: rounder balls, barrels and puffs. The page's round things have few faces (a head of eight sides, a sheep's wool of twenty triangles), and since the light runs softly over
// them (Core/Creases) only their outline gives them away. An edge whose two ends look different ways stands for a bow: its middle is drawn out to where the bow runs, and the triangles
// beside it are halved there. Flat faces, small things, tiled roofs and the spikes of cones stay as they are. Then corners that are alike become one, which leaves the phone fewer of them than before.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Curves
    {
        public const double LEAST = .003;              // a bow lower than this is not worth a triangle
        public const double TRUE = .766;               // the light of a corner may leave that of its face by 40 degrees: more is the tip of a cone, whose sides are straight
        public const double EVEN = .35;                // on a bow the light leans back at one end as far as it leans forward at the other; from a ridge down to the eaves it does not
        public const double LONG = .7;                 // a longer edge is a roof's or a wall's
        public const int PASSES = 3;

        // c: corner after corner, three to a triangle, s numbers each: where it is (3), its light (3), the rest (paint, stuff) is halved along;
        // tile: which of them says what a face is covered with (Core/Cladding), -1: none
        public static void Refine(List<float> c, int s, double least = LEAST, int tile = -1) { for (int k = 0; k < PASSES; k++) if (!Once(c, s, least, tile)) return; }

        static bool Once(List<float> c, int s, double least, int tile)
        {
            int n = c.Count / s / 3 * 3; float[] bow = null; var high = new double[n]; bool any = false;
            bool Still(int k) => tile >= 0 && c[k * s + tile] == Cladding.TILES;
            for (int k = 0; k < n; k++)
            {
                if (Still(k)) continue; int a = k * s, b = (k - k % 3 + (k + 1) % 3) * s; double d = c[a + 3] * c[b + 3] + c[a + 4] * c[b + 4] + c[a + 5] * c[b + 5]; if (d > .9998 || d < 0) continue;
                double x = (c[b] - c[a]) * .5, y = (c[b + 1] - c[a + 1]) * .5, z = (c[b + 2] - c[a + 2]) * .5; double l = x * x + y * y + z * z; if (l < 4 * least * least || l > LONG * LONG * .25) continue; double back = -(x * c[a + 3] + y * c[a + 4] + z * c[a + 5]), on = x * c[b + 3] + y * c[b + 4] + z * c[b + 5]; if (back * on <= 0 || Math.Min(Math.Abs(back), Math.Abs(on)) < EVEN * Math.Max(Math.Abs(back), Math.Abs(on))) continue; int t = k - k % 3; if (!True(c, s, t, a) || !True(c, s, t, b)) continue;
                double half = Math.Sqrt((1 + d) * .5), share = .5 / (half * (1 + half)), p = back * share, q = on * share;   // of a ball: its true bow
                x = p * c[a + 3] + q * c[b + 3]; y = p * c[a + 4] + q * c[b + 4]; z = p * c[a + 5] + q * c[b + 5]; high[k] = x * x + y * y + z * z; if (high[k] >= least * least) any = true; if (bow == null) bow = new float[n * 3]; bow[k * 3] = (float)x; bow[k * 3 + 1] = (float)y; bow[k * 3 + 2] = (float)z;
            }
            if (!any) return false;
            // the triangles on both sides of an edge follow the higher bow of the two, so that no gap opens
            var points = new Dictionary<(int, int, int), int>(n); var id = new int[n]; for (int k = 0; k < n; k++) { var at = Point(c, k * s); if (!points.TryGetValue(at, out id[k])) points[at] = id[k] = points.Count; }
            var edges = new Dictionary<long, int>(n); long Key(int k) { long a = id[k], b = id[k - k % 3 + (k + 1) % 3]; return TerraMath.Apart(a < b ? a << 32 | b : b << 32 | a); }
            for (int k = 0; k < n; k++) { long e = Key(k); if (!edges.TryGetValue(e, out int o) || Still(k) || !Still(o) && high[k] > high[o]) edges[e] = k; }
            var made = new List<float>(c.Count * 2); var mid = new float[3 * s]; var cut = new bool[3];
            for (int t = 0; t < n; t += 3)
            {
                int cuts = 0; for (int i = 0; i < 3; i++)
                {
                    int o = edges[Key(t + i)]; cut[i] = high[o] >= least * least; if (!cut[i]) continue; cuts++; int a = (t + i) * s, b = (t + (i + 1) % 3) * s, m = i * s; for (int q = 0; q < s; q++) mid[m + q] = (c[a + q] + c[b + q]) * .5f; for (int q = 0; q < 3; q++) mid[m + q] += bow[o * 3 + q];
                    double l = Math.Sqrt(mid[m + 3] * mid[m + 3] + mid[m + 4] * mid[m + 4] + mid[m + 5] * mid[m + 5]); if (l < 1e-6) for (int q = 3; q < 6; q++) mid[m + q] = c[a + q]; else for (int q = 3; q < 6; q++) mid[m + q] = (float)(mid[m + q] / l);
                }
                void Old(int i) { int a = (t + i % 3) * s; for (int q = 0; q < s; q++) made.Add(c[a + q]); } void New(int i) { int m = i % 3 * s; for (int q = 0; q < s; q++) made.Add(mid[m + q]); }
                if (cuts == 0) { Old(0); Old(1); Old(2); }
                else if (cuts == 1) { int i = cut[0] ? 0 : cut[1] ? 1 : 2; Old(i); New(i); Old(i + 2); New(i); Old(i + 1); Old(i + 2); }
                else if (cuts == 2) { int i = !cut[0] ? 0 : !cut[1] ? 1 : 2; Old(i + 2); New(i + 2); New(i + 1); New(i + 2); Old(i); New(i + 1); Old(i); Old(i + 1); New(i + 1); }
                else { for (int i = 0; i < 3; i++) { Old(i); New(i); New(i + 2); } New(0); New(1); New(2); }
            }
            c.Clear(); c.AddRange(made); return true;
        }

        // a whole model: its boxes with round edges (share: how round, Core/Rounding), its balls rounder, its corners joined. plain: the number of a corner that has to be 0 in a box, else it is
        // left alone (the boards laid on it would not fit any more); -1: none. into, tri: the corners and which three of them make a triangle
        // skin: how softly the parts of an animal flow together (step U747, Core/Skins), 0: not at all. Says whether they did
        public static bool Shape(List<float> c, int s, double share, int plain, List<float> into, List<int> tri, int tile = -1, double skin = 0)
        {
            int n = c.Count / s / 3 * 3; var p = new float[n * 3]; for (int k = 0; k < n; k++) for (int q = 0; q < 3; q++) p[k * 3 + q] = c[k * s + q];
            var rest = new List<float>(c.Count); double[] o = new double[3], x = new double[3], y = new double[3], z = new double[3]; var boxes = new List<double[][]>(); var paint = new List<int>();
            for (int k = 0; k < n;)
            {
                bool box = Rounding.Box(p, k, o, x, y, z) && Rounding.Least(x, y, z) >= (skin > 0 ? .0025 : Rounding.LEAST); if (box && plain >= 0) for (int q = 0; q < Rounding.CORNERS && box; q++) box = c[(k + q) * s + plain] == 0;
                if (!box) { for (int q = k * s; q < (k + 3) * s; q++) rest.Add(c[q]); k += 3; continue; }
                boxes.Add(new[] { o, x, y, z }); paint.Add(k); o = new double[3]; x = new double[3]; y = new double[3]; z = new double[3]; k += Rounding.CORNERS;
            }
            bool dome = false; if (skin > 0) for (int k = boxes.Count - 1; k >= 0; k--) if (Skins.Hump(boxes, k)) { dome = true; Skins.Dome(boxes[k], c, paint[k] * s, s, rest); boxes.RemoveAt(k); paint.RemoveAt(k); }
            if (skin > 0 && share < Rounding.LIVING) Torsos.Press(boxes); int[] legs = null; var first = new List<int>();
            if (boxes.Count > 0)
            {
                if (share >= Rounding.LIVING || skin > 0) { double low = double.MaxValue; for (int k = 1; k < n * 3; k += 3) low = Math.Min(low, p[k]); var under = Rounding.Stand(boxes, share); legs = Limbs.Find(boxes, under, low); for (int k = 0; k < legs.Length; k++) if (legs[k] == k && !under[k]) Limbs.Reach(boxes[k], rest, s); } var pos = new List<float>(); var nor = new List<float>(); var own = new List<int>();
                for (int k = 0; k < boxes.Count; k++)
                {
                    pos.Clear(); nor.Clear(); own.Clear(); var b = boxes[k]; if (legs != null && legs[k] == k) Limbs.Leg(b, pos, nor, own); else if (legs != null && legs[k] >= 0) Limbs.Band(b, boxes[legs[k]], pos, nor, own); else Rounding.Make(b[0], b[1], b[2], b[3], share, false, pos, nor, own); int at = into.Count / s; first.Add(at); foreach (int q in own) tri.Add(at + q);
                    for (int q = 0; q < pos.Count; q += 3) { into.Add(pos[q]); into.Add(pos[q + 1]); into.Add(pos[q + 2]); into.Add(nor[q]); into.Add(nor[q + 1]); into.Add(nor[q + 2]); for (int i = 6; i < s; i++) into.Add(c[paint[k] * s + i]); }
                }
            }
            first.Add(into.Count / s); if (rest.Count > 0) { Refine(rest, s, LEAST, tile); Join(rest, s, into, tri); }
            bool joined = skin > 0 && Skins.Join(into, tri, s, boxes, first, legs, share, skin); if (skin > 0 && Torsos.Shape(into, tri, s, boxes, legs, share)) joined = true; return joined || dome;
        }

        static (int, int, int) Point(List<float> c, int a) => ((int)Math.Round(c[a] * 8000.0), (int)Math.Round(c[a + 1] * 8000.0), (int)Math.Round(c[a + 2] * 8000.0));
        // whether the light at the corner a is still that of its triangle t
        static bool True(List<float> c, int s, int t, int a)
        {
            int i = t * s, j = i + s, k = j + s; double ux = c[j] - c[i], uy = c[j + 1] - c[i + 1], uz = c[j + 2] - c[i + 2], vx = c[k] - c[i], vy = c[k + 1] - c[i + 1], vz = c[k + 2] - c[i + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
            return x * c[a + 3] + y * c[a + 4] + z * c[a + 5] >= TRUE * Math.Sqrt(x * x + y * y + z * z);
        }

        // corners that are alike in everything become one; into: the corners that are left, tri: which of them each corner of a triangle is
        public static void Join(List<float> c, int s, List<float> into, List<int> tri)
        {
            int n = c.Count / s, first = into.Count / s; var seen = new Dictionary<(int, int, int, long), int>(n);
            for (int k = 0; k < n; k++)
            {
                int a = k * s; var (x, y, z) = Point(c, a); long rest = 17; for (int q = 3; q < s; q++) rest = unchecked(rest * 1000003 + (int)Math.Round(c[a + q] * 1000.0)); var at = (x, y, z, rest);
                if (!seen.TryGetValue(at, out int o)) { seen[at] = o = first + seen.Count; for (int q = 0; q < s; q++) into.Add(c[a + q]); } tri.Add(o);
            }
        }
    }
}
