// Step U752: the bed of the fiery brook (Core/FieryBrook). On the page each stretch of it is a dark board with a red board on it, so the brook is a stair of boards. Here it is one tongue of lava laid on
// the slope along the same way: it bends smoothly, is now wider, now narrower, bulges in the middle and ends in a round front. The shader (Shaders/Lava) draws the crust and the glow between its plates.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class LavaBed
    {
        public const int ACROSS = 9;                // corners in a row
        const double STEP = .07;

        // pts: the walk [x, z]; ground: the height there; pos: corners in the world (warped), uv: across (-1..1), along in metres; two numbers a corner
        public static void Make(IReadOnlyList<double[]> pts, Func<double, double, double> ground, List<double> pos, List<double> uv, List<int> tri, double broad = 1)
        {
            if (pts.Count < 3) return; var way = new List<double[]>();
            for (int q = 0; q + 1 < pts.Count; q++) { double[] a = pts[Math.Max(0, q - 1)], b = pts[q], c = pts[q + 1], d = pts[Math.Min(pts.Count - 1, q + 2)]; for (int k = 0; k < 3; k++) { double t = k / 3.0; way.Add(new[] { Bend(a[0], b[0], c[0], d[0], t), Bend(a[1], b[1], c[1], d[1], t) }); } } way.Add(pts[pts.Count - 1]);
            // the little turns of the walk are taken out twice, then even steps
            for (int n = 0; n < 6; n++) { var w = new List<double[]>(way); for (int k = 1; k + 1 < way.Count; k++) w[k] = new[] { (way[k - 1][0] + 2 * way[k][0] + way[k + 1][0]) / 4, (way[k - 1][1] + 2 * way[k][1] + way[k + 1][1]) / 4 }; way = w; }
            var at = new List<double[]> { way[0] }; double left = STEP; for (int k = 1; k < way.Count; k++) { double[] a = way[k - 1], b = way[k]; double l = Math.Sqrt(Sq(b[0] - a[0]) + Sq(b[1] - a[1])), s = 0; while (l - s >= left) { s += left; at.Add(new[] { a[0] + (b[0] - a[0]) * s / l, a[1] + (b[1] - a[1]) * s / l }); left = STEP; } left -= l - s; }
            int rows = at.Count; double length = (rows - 1) * STEP; if (rows < 4) return;
            for (int k = 0; k < rows; k++)
            {
                double[] a = at[Math.Max(0, k - 1)], b = at[Math.Min(rows - 1, k + 1)]; double dx = b[0] - a[0], dz = b[1] - a[1], l = Math.Max(1e-9, Math.Sqrt(dx * dx + dz * dz)), s = k * STEP, rest = length - s, sx = -dz / l, sz = dx / l;
                double wide = (.19 - .05 * s / length) * (1 + .22 * Math.Sin(s * 3.1 + 1) + .14 * Math.Sin(s * 7.3)); wide *= Math.Sqrt(Math.Max(0, Math.Min(1, rest / .22))) * (rest < .75 ? 1 + .45 * Math.Sin(Math.PI * Math.Min(1, rest / .75)) : 1) * (broad > 1 ? Math.Sqrt(Math.Min(1, .02 + s / .34)) : s < .3 ? .8 + s * .667 : 1) * broad;
                for (int e = 0; e < ACROSS; e++) { double u = 2.0 * e / (ACROSS - 1) - 1, x = at[k][0] + sx * wide * u, z = at[k][1] + sz * wide * u; pos.Add(x + TerraMath.Wdx(x, z)); pos.Add(Drawn(ground, x, z) + .022 + .05 * (1 - u * u) * Math.Min(1, wide / .1)); pos.Add(z + TerraMath.Wdz(x, z)); uv.Add(u); uv.Add(s); }
                if (k > 0) for (int e = 0; e + 1 < ACROSS; e++) { int q = (k - 1) * ACROSS + e; tri.Add(q); tri.Add(q + 1); tri.Add(q + ACROSS); tri.Add(q + 1); tri.Add(q + ACROSS + 1); tri.Add(q + ACROSS); }
            }
        }

        // step U972: a flat lake round a place of the world, r wide: the ground round it cuts its shore. uv: metres from its middle
        public static void Pool(double x, double y, double z, double r, List<double> pos, List<double> uv, List<int> tri)
        {
            const int ROUND = 32, RINGS = 4; pos.Add(x); pos.Add(y); pos.Add(z); uv.Add(0); uv.Add(0);
            for (int k = 1; k <= RINGS; k++) for (int e = 0; e < ROUND; e++) { double a = e * 2 * Math.PI / ROUND, far = r * k / RINGS, dx = Math.Cos(a) * far, dz = Math.Sin(a) * far; pos.Add(x + dx); pos.Add(y); pos.Add(z + dz); uv.Add(dx); uv.Add(dz); }
            for (int e = 0; e < ROUND; e++) { int f = (e + 1) % ROUND; tri.Add(0); tri.Add(1 + f); tri.Add(1 + e); for (int k = 0; k + 1 < RINGS; k++) { int q = 1 + k * ROUND; tri.Add(q + e); tri.Add(q + f); tri.Add(q + ROUND + e); tri.Add(q + f); tri.Add(q + ROUND + f); tri.Add(q + ROUND + e); } }
        }

        // the height of the land as it is drawn: flat faces between its corners, S to a cell; the higher of the two ways to cut a square
        public static double Drawn(Func<double, double, double> ground, double x, double z)
        {
            const double S = LandSurface.S; double a = Math.Floor(x * S), b = Math.Floor(z * S), u = x * S - a, v = z * S - b, p = ground(a / S, b / S), q = ground((a + 1) / S, b / S), r = ground(a / S, (b + 1) / S), t = ground((a + 1) / S, (b + 1) / S);
            return Math.Max(u + v < 1 ? p + (q - p) * u + (r - p) * v : t + (r - t) * (1 - u) + (q - t) * (1 - v), u > v ? p + (q - p) * u + (t - q) * v : p + (r - p) * v + (t - r) * u);
        }

        static double Sq(double a) => a * a;
        static double Bend(double a, double b, double c, double d, double t) => .5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
    }
}
