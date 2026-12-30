// Step U1180: birds of one skin. A bird was a body with a ball set on it for a head, and from close by (a walk stands a step away from a sparrow, step U1178) one saw the edge all round its neck. Here the
// same rows of its body, its neck and its head (Songbirds, Farbirds) are fields melted into one another, with one net laid over them (Core/Flesh); every place of the skin is painted as the row it lies on.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a hide whose rows are found again: how far a place is from it, and which row u and which side w it belongs to
        sealed class Husk
        {
            const int STEPS = 40; readonly double[][] row = new double[STEPS + 1][]; readonly double last; readonly Backbone bone; public readonly Hide Of; public readonly Func<double, double, double[]> Paint;
            public Husk(Hide h, Func<double, double, double[]> paint, int fine = 1) { Of = h; last = h.N - 1; Paint = paint; for (int k = 0; k <= STEPS; k++) row[k] = h.Row(last * k / STEPS); bone = new Backbone(h.Row, h.N, fine); }
            public double Far(double x, double y, double z) => bone.Far(x, y, z);
            public double[] Colour(double[] p)
            {
                int k = 0; double least = 1e9; for (int i = 0; i <= STEPS; i++) { double a = p[2] - row[i][0], b = p[1] - row[i][1], d = a * a + b * b; if (d < least) { least = d; k = i; } }
                double[] m = row[Math.Max(0, k - 1)], n = row[Math.Min(STEPS, k + 1)], o = row[k]; double tz = n[0] - m[0], ty = n[1] - m[1], l = Math.Max(1e-9, Math.Sqrt(tz * tz + ty * ty)), on = ((p[2] - o[0]) * tz + (p[1] - o[1]) * ty) / l, step = l / (k == 0 || k == STEPS ? 1 : 2), up = ((p[1] - o[1]) * tz - (p[2] - o[0]) * ty) / l;
                return Paint(Math.Max(0, Math.Min(last, (k + Math.Max(-.5, Math.Min(.5, on / Math.Max(1e-9, step)))) * last / STEPS)), Math.Atan2(up / (up > 0 ? o[3] : o[4]), p[0] / o[2]));
            }
            public void Box(double[] lo, double[] hi) { foreach (var r in row) { double e = Math.Max(r[3], r[4]); lo[0] = Math.Min(lo[0], -r[2]); hi[0] = Math.Max(hi[0], r[2]); lo[1] = Math.Min(lo[1], r[1] - e); hi[1] = Math.Max(hi[1], r[1] + e); lo[2] = Math.Min(lo[2], r[0] - e); hi[2] = Math.Max(hi[2], r[0] + e); } }
            // how large its skin is, more or less
            public double Large() { double s = 0; for (int k = 1; k <= STEPS; k++) { double[] a = row[k - 1], b = row[k]; s += Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1])) * Math.PI * (a[2] + (a[3] + a[4]) / 2); } return s; }
        }

        // how much further out the skin of a head lies at this height than its own skull: so much its eyes go out as well
        static double Swollen(Func<double, double, double, double> skin, Hide skull, double y, double z) { if (skin == null) return 0; var alone = new Husk(skull, null); var side = C(1, 0, 0); var from = C(0, y, z); return Math.Max(0, Skin(skin, from, side)[0] - Skin(alone.Far, from, side)[0]); }

        const double MOSTSKIN = 1500;       // triangles
        // these, melted into one another over the length soft; the finest of them is thin thick; one without a paint only fills, and wears the colour of its neighbours
        static Func<double, double, double, double> Skinned(Sculpt m, double soft, double thin, params Husk[] of) => Skinned(m, soft, thin, MOSTSKIN, of);
        static Func<double, double, double, double> Skinned(Sculpt m, double soft, double thin, double most, params Husk[] of)
        {
            double[] lo = { 9, 9, 9 }, hi = { -9, -9, -9 }; double large = 0; foreach (var h in of) { h.Box(lo, hi); large += h.Large(); } double cell = Math.Max(.30 * thin, Math.Sqrt(2 * large / most)); for (int i = 0; i < 3; i++) { lo[i] -= 1.6 * cell + .1 * soft; hi[i] += 1.6 * cell + .1 * soft; } lo[0] = -(hi[0] = Math.Ceiling(hi[0] / cell) * cell);
            double Field(double x, double y, double z) { double d = of[0].Far(x, y, z); for (int k = 1; k < of.Length; k++) d = Melted(d, of[k].Far(x, y, z), soft); return d; }
            double[] Coat(double[] p, double[] n)
            {
                double[] c = null; double sum = 0, best = 9; foreach (var h in of) if (h.Paint != null) best = Math.Min(best, h.Far(p[0], p[1], p[2])); foreach (var h in of) { if (h.Paint == null) continue; double w = Math.Max(0, 1 - (h.Far(p[0], p[1], p[2]) - best) / (.45 * soft)); if (w <= 0) continue; w *= w; var q = h.Colour(p); sum += w; c = c == null ? Lit(q, w) : C(c[0] + q[0] * w, c[1] + q[1] * w, c[2] + q[2] * w); } return Lit(c, 1 / sum);
            }
            Flesh(m, Field, lo, hi, cell, Coat, (p, n) => .80 + .24 * Ease(-.7, .6, n[1]), null, 2); return Field;
        }
    }
}
