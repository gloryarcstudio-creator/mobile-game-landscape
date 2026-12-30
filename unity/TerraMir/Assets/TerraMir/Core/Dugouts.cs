// Step U751: burrows and dug holes. On the page a flat brown plate with a black plate on it. Here a ragged heap of thrown out earth round a hole with a worn rim: the heap is highest at the hole and
// runs out into the ground. As large as before, the hole in the same place.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Dugouts
    {
        static readonly HashSet<string> HOLES = new HashSet<string> { "brd_hole", "wtg_burrow", "dkb_burrow", "ory_burrow", "gby_burrow", "ghc_burrow", "rkb_burrow", "skr_burrow", "souslik_mound", "srk_mound" }, POOLS = new HashSet<string> { "rhn_pool", "pgf_puddle" };   // a pool of mud: shallow, wet, with a trodden rim
        // step U757: trodden and dug up places, on the page flat plates of one colour, and the burrows of the sand martins in a steep bank, on the page a black disc on a light one
        static readonly HashSet<string> BARE = new HashSet<string> { "sparrow_patch", "boar_patch", "skr_patch", "trt_patch" }; const string BANK = "bgv_hole";
        public static bool Is(string type) => HOLES.Contains(type) || POOLS.Contains(type) || BARE.Contains(type) || type == BANK;
        // from the middle of the hole out: how far (0..1 in the hole, 1..2 from its rim to the heap's), how high, how light
        const double FLOOR = .40;      // the bottom of the hole lies above the ground, which is not quite even: at .08 grass came up through it (step U1159)
        static readonly double[,] RINGS = { { .55, .40, 0 }, { .86, .44, .10 }, { 1.0, .70, .45 }, { 1.12, 1.0, 1.12 }, { 1.30, .86, 1.0 }, { 1.52, .50, .94 }, { 1.76, .20, 1.02 }, { 2.0, -.12, .9 } },
            MUD = { { .40, .30, .86 }, { .74, .34, 1.12 }, { .93, .36, .9 }, { 1.0, .60, .84 }, { 1.13, 1.0, 1.25 }, { 1.36, .80, 1.42 }, { 1.66, .36, 1.6 }, { 2.0, -.16, 1.7 } };

        public static bool Shape(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (BARE.Contains(type)) return Bare(type, p, c, pos, nor, col, tri); if (type == BANK) return Bank(p, c, pos, nor, col, tri);
            Sculpt.Part heap = null, hole = null; bool mud = POOLS.Contains(type); var parts = Sculpt.Split(p, c); double[,] rings = mud ? MUD : RINGS; int around = mud ? 60 : 30; foreach (var q in parts) { bool dark = q.Col[0] + q.Col[1] + q.Col[2] < (mud ? .18 : .09); if (dark ? hole == null || q.Half(0) > hole.Half(0) : false) hole = q; else if (!dark && (heap == null || q.Half(0) > heap.Half(0))) heap = q; } if (heap == null || hole == null) return false;
            foreach (var q in parts) if (q != heap && q != hole && q.Half(0) < .3 * heap.Half(0)) rest.AddRange(q.At); var m = new Sculpt(pos, nor, col, tri); double[] black = { hole.Col[0] * .6, hole.Col[1] * .6, hole.Col[2] * .6 }; double top = Math.Max(heap.Hi[1], hole.Hi[1]), low = Math.Max(0, Math.Min(heap.Lo[1], top * .2)), seed = type.Length * 3 + type[0];
            // the hole keeps to the heap: not wider than two thirds of it
            double hx = Math.Min(hole.Half(0), heap.Half(0) * .62), hz = Math.Min(hole.Half(2), heap.Half(2) * .62), x0 = hole.Mid(0), z0 = hole.Mid(2), x1 = heap.Mid(0), z1 = heap.Mid(2); int middle = m.Corner(new[] { x0, low + (top - low) * (mud ? .3 : FLOOR), z0 }, new double[] { 0, 1, 0 }, mud ? hole.Col : black); int from = m.Count;
            for (int r = 0; r < rings.GetLength(0); r++)
                for (int k = 0; k < around; k++)
                {
                    double w = 2 * Math.PI * k / around, cs = Math.Cos(w), sn = Math.Sin(w), f = rings[r, 0], t = Math.Max(0, f - 1), rag = Wave(w, seed + 2), crest = .72 + .5 * Wave(w, seed + 5), hw = f <= 1 ? f * (.94 + .1 * Wave(w, seed)) : 1;
                    // the edge of the heap that way, at least half as far again as the rim: how many holes' widths from the middle of the hole
                    double R = .86 + .2 * rag + (mud && f > 1.6 ? .13 * (Sculpt.Dice(k * 7, seed + 11) - .5) * (f - 1.4) : 0), dx = cs * hx / heap.Half(0), dz = sn * hz / heap.Half(2), fx = (x0 - x1) / heap.Half(0), fz = (z0 - z1) / heap.Half(2), qa = dx * dx + dz * dz, qb = dx * fx + dz * fz, qc = fx * fx + fz * fz - R * R, edge = Math.Max(1.5, (-qb + Math.Sqrt(Math.Max(0, qb * qb - qa * qc))) / qa), far = hw * (1 - t) + edge * t;
                    double x = x0 + cs * hx * far, z = z0 + sn * hz * far, crumb = Sculpt.Dice(k + r * 31, seed), y = low + (top - low) * rings[r, 1] * (f > 1 ? crest : 1) + (f > 1.05 && f < 1.9 ? (crumb - .5) * .16 * (top - low) : 0), e = rings[r, 2];
                    var earth = new double[3]; for (int i = 0; i < 3; i++) earth[i] = mud && f <= 1 ? hole.Col[i] * e * (1 + .25 * rag) : black[i] * Math.Max(0, 1 - e * 2) * (mud ? 0 : 1) + heap.Col[i] * e * (.84 + .34 * Sculpt.Dice(k * 3 + r, seed + 8)); m.Corner(new[] { x, y, z }, new double[] { 0, 1, 0 }, earth);
                }
            for (int k = 0; k < around; k++) { m.Face(middle, from + k, from + (k + 1) % around); for (int r = 1; r < rings.GetLength(0); r++) { int a = from + (r - 1) * around + k, b = from + (r - 1) * around + (k + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); } }
            m.Light(0, 0); return true;
        }

        // a shallow ragged bowl with crumbs along its edge, lighter where it is dry
        static bool Bare(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            double[] lo = { 1e9, 1e9, 1e9 }, hi = { -1e9, -1e9, -1e9 }, sum = new double[3]; int n = p.Count / 3; for (int k = 0; k < n; k++) for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], p[k * 3 + i]); hi[i] = Math.Max(hi[i], p[k * 3 + i]); sum[i] += c[k * 3 + i] / n; } if (n == 0) return false;
            var m = new Sculpt(pos, nor, col, tri); double x0 = (lo[0] + hi[0]) / 2, z0 = (lo[2] + hi[2]) / 2, hx = (hi[0] - lo[0]) / 2, hz = (hi[2] - lo[2]) / 2, top = Math.Max(hi[1], 0), seed = type.Length * 3 + type[0]; const int N = 40; double[] far = { .34, .62, .80, .90, 1.0 }, high = { .002, .004, .011, .016, -.012 }, pale = { .84, .90, 1.02, 1.22, 1.12 };
            int middle = m.Corner(new[] { x0, top + .002, z0 }, new double[] { 0, 1, 0 }, sum, .86), from = m.Count;
            for (int r = 0; r < far.Length; r++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, rag = .80 + .22 * Wave(w, seed) + (r < 2 ? 0 : .09 * (Sculpt.Dice(k, seed + r) - .5)), crumb = r == 2 || r == 3 ? .010 * Sculpt.Dice(k * 3 + r, seed + 4) : 0; m.Corner(new[] { x0 + Math.Cos(w) * hx * far[r] * rag, top + high[r] + crumb, z0 + Math.Sin(w) * hz * far[r] * rag }, new double[] { 0, 1, 0 }, sum, pale[r] * (.9 + .2 * Sculpt.Dice(k * 5 + r, seed + 9))); }
            for (int k = 0; k < N; k++) { m.Face(middle, from + k, from + (k + 1) % N); for (int r = 1; r < far.Length; r++) { int a = from + (r - 1) * N + k, b = from + (r - 1) * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } }
            m.Light(0, 0); return true;
        }
        // z looks out of the bank: a worn lip of soil round the mouth, within it the light falls on the floor and not on the ceiling
        static bool Bank(IReadOnlyList<float> p, IReadOnlyList<float> c, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            Sculpt.Part soil = null; foreach (var q in Sculpt.Split(p, c)) if (soil == null || q.Half(0) > soil.Half(0)) soil = q; if (soil == null) return false; var m = new Sculpt(pos, nor, col, tri); const int N = 18; double h = soil.Half(0), v = soil.Half(1); double[] far = { .34, .58, .70, .82, .97, 1.14 }, high = { .003, .005, .009, .014, .009, -.014 };
            int middle = m.Corner(new[] { 0, 0, .003 }, new double[] { 0, 0, 1 }, soil.Col, .02), from = m.Count;
            for (int r = 0; r < far.Length; r++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * k / N, sn = Math.Sin(w), rag = r < 1 ? 1 : .93 + .14 * Wave(w, 4 + r * .4), light = r == 0 ? .03 + .05 * Math.Max(0, -sn) : r == 1 ? .07 + .24 * Math.Max(0, -sn) : r == 2 ? .34 + .3 * Math.Max(0, -sn) : r == 3 ? .80 : r == 4 ? .90 : .78; m.Corner(new[] { Math.Cos(w) * h * far[r] * rag, sn * v * far[r] * rag, high[r] }, new double[] { 0, 0, 1 }, soil.Col, light * (.93 + .14 * Sculpt.Dice(k * 5 + r, 3))); }
            for (int k = 0; k < N; k++) { m.Face(middle, from + k, from + (k + 1) % N); for (int r = 1; r < far.Length; r++) { int a = from + (r - 1) * N + k, b = from + (r - 1) * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } }
            m.Light(0, 0); return true;
        }

        static double Wave(double w, double seed) => .5 + .22 * Math.Sin(w * 2 + seed) + .16 * Math.Sin(w * 5 + seed * 1.7) + .12 * Math.Sin(w * 9 + seed * 2.3);   // 0..1
    }
}
