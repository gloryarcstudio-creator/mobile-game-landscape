// Step U751: burrows and dug holes. On the page a flat brown plate with a black plate on it. Here a ragged heap of thrown out earth round a hole with a worn rim: the heap is highest at the hole and
// runs out into the ground. As large as before, the hole in the same place.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Dugouts
    {
        static readonly HashSet<string> HOLES = new HashSet<string> { "brd_hole", "wtg_burrow", "dkb_burrow", "ory_burrow", "gby_burrow", "ghc_burrow", "rkb_burrow", "skr_burrow", "souslik_mound", "srk_mound" }, POOLS = new HashSet<string> { "rhn_pool", "pgf_puddle" };   // a pool of mud: shallow, wet, with a trodden rim
        public static bool Is(string type) => HOLES.Contains(type) || POOLS.Contains(type);
        const int AROUND = 30;
        // from the middle of the hole out: how far (0..1 in the hole, 1..2 from its rim to the heap's), how high, how light
        static readonly double[,] RINGS = { { .55, .10, 0 }, { .86, .22, .10 }, { 1.0, .62, .45 }, { 1.12, 1.0, 1.12 }, { 1.30, .86, 1.0 }, { 1.52, .50, .94 }, { 1.76, .20, 1.02 }, { 2.0, -.12, .9 } },
            MUD = { { .40, .30, .86 }, { .74, .34, 1.12 }, { .93, .36, .9 }, { 1.0, .60, .84 }, { 1.13, 1.0, 1.25 }, { 1.36, .80, 1.42 }, { 1.66, .36, 1.6 }, { 2.0, -.16, 1.7 } };

        public static bool Shape(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            Sculpt.Part heap = null, hole = null; bool mud = POOLS.Contains(type); var parts = Sculpt.Split(p, c); double[,] rings = mud ? MUD : RINGS; foreach (var q in parts) { bool dark = q.Col[0] + q.Col[1] + q.Col[2] < (mud ? .18 : .09); if (dark ? hole == null || q.Half(0) > hole.Half(0) : false) hole = q; else if (!dark && (heap == null || q.Half(0) > heap.Half(0))) heap = q; } if (heap == null || hole == null) return false;
            foreach (var q in parts) if (q != heap && q != hole && q.Half(0) < .3 * heap.Half(0)) rest.AddRange(q.At); var m = new Sculpt(pos, nor, col, tri); double[] black = { hole.Col[0] * .6, hole.Col[1] * .6, hole.Col[2] * .6 }; double top = Math.Max(heap.Hi[1], hole.Hi[1]), low = Math.Max(0, Math.Min(heap.Lo[1], top * .2)), seed = type.Length * 3 + type[0];
            // the hole keeps to the heap: not wider than two thirds of it
            double hx = Math.Min(hole.Half(0), heap.Half(0) * .62), hz = Math.Min(hole.Half(2), heap.Half(2) * .62), x0 = hole.Mid(0), z0 = hole.Mid(2), x1 = heap.Mid(0), z1 = heap.Mid(2); int middle = m.Corner(new[] { x0, low + (top - low) * (mud ? .3 : .08), z0 }, new double[] { 0, 1, 0 }, mud ? hole.Col : black); int from = m.Count;
            for (int r = 0; r < rings.GetLength(0); r++)
                for (int k = 0; k < AROUND; k++)
                {
                    double w = 2 * Math.PI * k / AROUND, cs = Math.Cos(w), sn = Math.Sin(w), f = rings[r, 0], t = Math.Max(0, f - 1), rag = Wave(w, seed + 2), crest = .72 + .5 * Wave(w, seed + 5), hw = f <= 1 ? f * (.94 + .1 * Wave(w, seed)) : 1;
                    // the edge of the heap that way, at least half as far again as the rim: how many holes' widths from the middle of the hole
                    double R = .86 + .2 * rag, dx = cs * hx / heap.Half(0), dz = sn * hz / heap.Half(2), fx = (x0 - x1) / heap.Half(0), fz = (z0 - z1) / heap.Half(2), qa = dx * dx + dz * dz, qb = dx * fx + dz * fz, qc = fx * fx + fz * fz - R * R, edge = Math.Max(1.5, (-qb + Math.Sqrt(Math.Max(0, qb * qb - qa * qc))) / qa), far = hw * (1 - t) + edge * t;
                    double x = x0 + cs * hx * far, z = z0 + sn * hz * far, crumb = Sculpt.Dice(k + r * 31, seed), y = low + (top - low) * rings[r, 1] * (f > 1 ? crest : 1) + (f > 1.05 && f < 1.9 ? (crumb - .5) * .16 * (top - low) : 0), e = rings[r, 2];
                    var earth = new double[3]; for (int i = 0; i < 3; i++) earth[i] = mud && f <= 1 ? hole.Col[i] * e * (1 + .25 * rag) : black[i] * Math.Max(0, 1 - e * 2) * (mud ? 0 : 1) + heap.Col[i] * e * (.84 + .34 * Sculpt.Dice(k * 3 + r, seed + 8)); m.Corner(new[] { x, y, z }, new double[] { 0, 1, 0 }, earth);
                }
            for (int k = 0; k < AROUND; k++) { m.Face(middle, from + k, from + (k + 1) % AROUND); for (int r = 1; r < rings.GetLength(0); r++) { int a = from + (r - 1) * AROUND + k, b = from + (r - 1) * AROUND + (k + 1) % AROUND; m.Face(a, b, a + AROUND); m.Face(b, b + AROUND, a + AROUND); } }
            m.Light(0, 0); return true;
        }

        static double Wave(double w, double seed) => .5 + .22 * Math.Sin(w * 2 + seed) + .16 * Math.Sin(w * 5 + seed * 1.7) + .12 * Math.Sin(w * 9 + seed * 2.3);   // 0..1
    }
}
