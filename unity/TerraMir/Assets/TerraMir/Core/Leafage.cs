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
        [ThreadStatic] static Greenery grown;
        // step U1118: twigs: whoever shapes a tree of a scene may put its wood and its sprigs right there
        internal static Greenery Twigs => grown;
        public static bool Awake => heard != null;      // leaves are being grown for the picture
        public static void Listen(Greenery twigs = null) { heard = new List<(List<double>, int, int)>(); grown = twigs; Sods.Listen(); }
        internal static void Heard(Sculpt m, int at) => heard?.Add((m.Pos, at, 0));
        // the dark ball under the leaves, all the corners from this one on: it shows between them, and wears a picture of more leaves
        internal static void Heart(Sculpt m, int from) => heard?.Add((m.Pos, from, m.Count - from));
        const double SPAN = .42;                                          // how large that picture is
        static bool Green(List<double> c, int k) => c[k * 3 + 1] > 1.2 * c[k * 3] && c[k * 3 + 1] > 1.35 * c[k * 3 + 2];

        const double BETWEEN = .66;
        // the leaves of a crown that lie in the sun are nearly yellow
        static bool Leafy(List<double> c, int k) => c[k * 3 + 1] > 1.02 * c[k * 3] && c[k * 3 + 1] > 1.35 * c[k * 3 + 2];

        // how far to the side the leaf reaches so far along it, a share of the blade's
        static readonly double[] LOW = { .24, .86 }, HIGH = { .60, .84 };

        // the blades heard since Listen among these corners; which corners lie where on the picture of a leaf, or (Pale) on that of the leaves
        // twigs: they grow on the crowns and bushes instead of these leaves (step U1111); the corners of those that are gone stay behind
        public static Barks.Coat Refine(List<double> pos, List<double> nor, List<double> col, List<int> tri, Greenery twigs = null)
        {
            var all = heard; heard = null; grown = null; if (all == null) return null; var mine = new Dictionary<int, int>(); var coat = new Barks.Coat(); var crowns = twigs == null ? null : new Dictionary<int, int>(); int next = -1, many = 0; (int at, int many) ball = default; var balls = new List<(int at, int many)>();
            foreach (var (of, at, hearts) in all)
            {
                if (ReferenceEquals(of, pos)) { if (hearts > 0) { next = at + hearts; many = 0; ball = (at, hearts); } else if (at == next) next += 4; else next = -1; }      // the leaves of a crown come right after its heart
                if (!ReferenceEquals(of, pos) || at + Math.Max(hearts, 4) > pos.Count / 3 || !Green(col, at) && !(crowns != null && next >= 0 && Leafy(col, ball.at))) continue; if (hearts == 0) { if (crowns != null && next >= 0 && Leafy(col, ball.at)) { if (many == 0) balls.Add(ball); crowns[at] = many++; } else if (!Green(col, at)) continue; mine[at] = -1; continue; } if (!Green(col, at)) continue;
                double w = at * 2.39996, co = Math.Cos(w) / SPAN, si = Math.Sin(w) / SPAN; for (int k = at; k < at + hearts; k++) coat.Add(k, pos[k * 3] * co + pos[k * 3 + 2] * si + pos[k * 3 + 1] * .30 / SPAN, pos[k * 3 + 1] * .95 / SPAN + (pos[k * 3 + 2] * co - pos[k * 3] * si) * .45, true);
            }
            for (int t = 0; t + 5 < tri.Count; t += 3) { int k = tri[t]; if (mine.ContainsKey(k) && tri[t + 1] == k + 2 && tri[t + 2] == k + 1 && tri[t + 3] == k && tri[t + 4] == k + 1 && tri[t + 5] == k + 3) mine[k] = t; }
            if (crowns != null && crowns.Count > 0) { var own = new HashSet<int>(); foreach (var (of, at, hearts) in all) if (ReferenceEquals(of, pos)) for (int k = 0; k < Math.Max(hearts, 4); k++) own.Add(at + k); Grow(twigs, crowns, mine, own, balls, pos, nor, col, tri); }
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
            if (crowns != null && crowns.Count > 0) tri.RemoveAll(k => k < 0); return coat.At.Count == 0 ? null : coat;
        }

        // step U1111: a twig in the place of every third leaf of a crown, and the two beside it go; where one would cover a blossom or a fruit, it lies close to the crown. The ball under them is darker, for more of it is seen
        // step U1172: every leaf of a crown becomes a twig, not every third one, and it is shorter for that: they cover the ball
        const double FULL = .74, WITHIN = .86;
        const double SMALL = .082;                                       // how long the leaves of a small bush are, on the mean
        static void Grow(Greenery twigs, Dictionary<int, int> crowns, Dictionary<int, int> mine, HashSet<int> own, List<(int at, int many)> balls, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var bare = new Greenery.Bare(pos, col, k => own.Contains(k) || Green(col, k)); double[] Of(List<double> l, int k) => new[] { l[k * 3], l[k * 3 + 1], l[k * 3 + 2] };
            foreach (var (at, many) in balls) for (int k = at * 3; k < (at + many) * 3; k++) col[k] *= BETWEEN;
            // step U1172: and it draws back a little under them, but stays where it stands: a twig that lies flat went into it with both ends, and the tree at a festival ground was a heap of melons
            foreach (var (at, many) in balls)
            {
                double x = 0, z = 0, low = 1e9; for (int k = at; k < at + many; k++) { x += pos[k * 3] / many; z += pos[k * 3 + 2] / many; low = Math.Min(low, pos[k * 3 + 1]); }
                for (int k = at; k < at + many; k++) { pos[k * 3] = x + (pos[k * 3] - x) * WITHIN; pos[k * 3 + 2] = z + (pos[k * 3 + 2] - z) * WITHIN; pos[k * 3 + 1] = low + (pos[k * 3 + 1] - low) * WITHIN; }
            }
            // a crown in blossom has more of them, for those that lie close are smaller
            var under = new HashSet<int>(); var thick = new HashSet<int>(); int ball = -1; foreach (var (a, k) in crowns) { if (k == 0) ball = a; if (bare.Under(Of(pos, a), Of(pos, a + 1), Sculpt.Unit(Of(nor, a)))) { under.Add(a); thick.Add(ball); } }
            // step U1150: a bush no larger than a pumpkin had few twigs, as long as itself, and a bald ball between them: every leaf is a twig there, a shorter one
            var small = new HashSet<int>(); int leaves = 0; double all = 0; ball = -1; void Told() { if (leaves > 0 && all / leaves < SMALL) small.Add(ball); } foreach (var (a, k) in crowns) { if (k == 0) { Told(); ball = a; leaves = 0; all = 0; } var o = Sculpt.Less(Of(pos, a + 1), Of(pos, a)); all += Math.Sqrt(Rounding.Dot(o, o)); leaves++; } Told();
            foreach (var (a, k) in crowns)
            {
                if (k == 0) ball = a; int t = mine[a]; if (t < 0) continue; double[] foot = Of(pos, a), tip = Of(pos, a + 1), n = Sculpt.Unit(Of(nor, a)); bool low = small.Contains(ball); twigs.Twig(foot, tip, n, Of(col, a), under.Contains(a), low ? .62 : FULL);
                if (low && k < 6 && !under.Contains(a)) { var o = Sculpt.Less(tip, foot); double up = Rounding.Dot(o, n); for (int i = 0; i < 3; i++) tip[i] = foot[i] + 2 * n[i] * up - o[i]; twigs.Twig(foot, tip, n, Of(col, a), false, .62); }      // and those on top hold one that looks the other way, over the middle
                mine[a] = -1; for (int q = 0; q < 6; q++) tri[t + q] = -1;
            }
        }
    }
}
