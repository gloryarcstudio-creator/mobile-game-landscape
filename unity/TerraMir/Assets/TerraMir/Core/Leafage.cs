// Step U1021: the leaves of the trees, tubs and boxes that belong to a building or a decoration. Crowns.Blade makes a leaf of two triangles, and close by a tree house wore a heap of sharp green diamonds. Here every
// green one of them gets the outline of a leaf, bent along its middle, with its veins on it (the tile LEAF of VillageCladding.png). They keep their places, their size and their colour; feathers, straw and
// tails, which are made of the same blade, stay as they are. Whoever shapes a model listens for its blades first and refines them afterwards.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Leafage
    {
        [ThreadStatic] static List<(List<double> pos, int at, int hearts)> heard;
        public static void Listen() => heard = new List<(List<double>, int, int)>();
        internal static void Heard(Sculpt m, int at) => heard?.Add((m.Pos, at, 0));
        // the dark ball under the leaves, all the corners from this one on: it shows between them, and wears a picture of more leaves
        internal static void Heart(Sculpt m, int from) => heard?.Add((m.Pos, from, m.Count - from));
        const double SPAN = .42;                                          // how large that picture is
        static bool Green(List<double> c, int k) => c[k * 3 + 1] > 1.2 * c[k * 3] && c[k * 3 + 1] > 1.35 * c[k * 3 + 2];

        // how far to the side the leaf reaches so far along it, a share of the blade's
        static readonly double[] LOW = { .24, .86 }, HIGH = { .60, .84 };

        // the blades heard since Listen among these corners; which corners lie where on the picture of a leaf, or (Pale) on that of the leaves
        public static Barks.Coat Refine(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var all = heard; heard = null; if (all == null) return null; var mine = new Dictionary<int, int>(); var coat = new Barks.Coat();
            foreach (var (of, at, hearts) in all)
            {
                if (!ReferenceEquals(of, pos) || at + Math.Max(hearts, 4) > pos.Count / 3 || !Green(col, at)) continue; if (hearts == 0) { mine[at] = -1; continue; }
                double w = at * 2.39996, co = Math.Cos(w) / SPAN, si = Math.Sin(w) / SPAN; for (int k = at; k < at + hearts; k++) coat.Add(k, pos[k * 3] * co + pos[k * 3 + 2] * si + pos[k * 3 + 1] * .30 / SPAN, pos[k * 3 + 1] * .95 / SPAN + (pos[k * 3 + 2] * co - pos[k * 3] * si) * .45, true);
            }
            for (int t = 0; t + 5 < tri.Count; t += 3) { int k = tri[t]; if (mine.ContainsKey(k) && tri[t + 1] == k + 2 && tri[t + 2] == k + 1 && tri[t + 3] == k && tri[t + 4] == k + 1 && tri[t + 5] == k + 3) mine[k] = t; }
            foreach (var (a, t) in mine)
            {
                if (t < 0) continue; int e = a + 1, l = a + 2, r = a + 3; double[] At(int k) => new[] { pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2] }; double[] foot = At(a), tip = At(e), left = At(l), right = At(r), along = Sculpt.Less(tip, foot), side = Sculpt.Less(left, right); for (int i = 0; i < 3; i++) side[i] *= .5;
                var up = Sculpt.Unit(Rounding.Cross(side, along)); if (up[0] * nor[a * 3] + up[1] * nor[a * 3 + 1] + up[2] * nor[a * 3 + 2] < 0) for (int i = 0; i < 3; i++) up[i] = -up[i]; double size = Math.Sqrt(Rounding.Dot(along, along));
                // over its foot and its tip the leaf bends like a bow, its sides hang below its middle
                double[] On(double v, double s, double low) { var p = new double[3]; for (int i = 0; i < 3; i++) p[i] = foot[i] + along[i] * v + side[i] * s + up[i] * size * (.34 * v * (1 - v) - low); return p; }
                void Put(int k, double[] p) { for (int i = 0; i < 3; i++) pos[k * 3 + i] = p[i]; }
                int More(double[] p, int n, double light) { int k = pos.Count / 3; pos.AddRange(p); for (int i = 0; i < 3; i++) nor.Add(nor[n * 3 + i]); for (int i = 0; i < 3; i++) col.Add(col[n * 3 + i] * light); return k; }
                Put(l, On(LOW[0], LOW[1], .07)); Put(r, On(LOW[0], -LOW[1], .07)); int mid = More(On(.45, 0, 0), a, 1.18), l2 = More(On(HIGH[0], HIGH[1], .09), l, 1.03), r2 = More(On(HIGH[0], -HIGH[1], .09), r, 1.03);
                tri[t] = a; tri[t + 1] = l; tri[t + 2] = mid; tri[t + 3] = a; tri[t + 4] = mid; tri[t + 5] = r; foreach (int k in new[] { l, l2, mid, l2, e, mid, r, mid, r2, r2, mid, e }) tri.Add(k);
                coat.Add(a, .5, .02); coat.Add(e, .5, .98); coat.Add(mid, .5, .45); coat.Add(l, .5 - .48 * LOW[1], LOW[0]); coat.Add(r, .5 + .48 * LOW[1], LOW[0]); coat.Add(l2, .5 - .48 * HIGH[1], HIGH[0]); coat.Add(r2, .5 + .48 * HIGH[1], HIGH[0]);
            }
            return coat.At.Count == 0 ? null : coat;
        }
    }
}
