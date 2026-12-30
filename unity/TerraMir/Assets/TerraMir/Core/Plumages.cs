// Step U1183: the large birds of the yard, the pond and the meadow are of one skin as well (step U1180 did it for the small ones). A goose's neck was a pipe that stood in a ruff of coarse feathers, and the same
// ruff hung before the breast of the swan, the stork, the heron and the hens. Here breast, neck and head are melted into one another (Core/Birdskin), and the feathers of the coat lie on that skin: small and
// close on the breast and up the neck, where one sees no single feather any more, larger on the back.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // step U1184: what fills the hollow between the breast of a chick and its head, from z, y (thick r) to z1, y1 (r1)
        static Hide Neckless(double z, double y, double r, double z1, double y1, double r1) => new Hide(new[,] { { z, y, r, r, r }, { (z + z1) / 2, (y + y1) / 2, (r + r1) / 2, (r + r1) / 2, (r + r1) / 2 }, { z1, y1, r1, r1, r1 } });
        // rows of feathers on a skin: they follow the rows of the hide h, but lie on the skin itself, which is larger where a neck grows out of it. n of them round it, one every step along it, on the outer side of a
        // bend as on the inner. plain(u, w): how much they are of the skin's own colour, 0 to 1 (1: one feels them rather than sees them)
        static void Coated(Sculpt m, Func<double, double, double, double> skin, Hide h, double u0, double u1, double w0, double w1, double step, int n, Func<double, double, double[]> own, Func<double, double, double[]> tip, Func<double, double, double> plain, double longer = 1.9, double open = .045, int seed = 0)
        {
            double[] On(double u, double w) { u = Math.Max(0, Math.Min(h.N - 1, u)); var r = h.Row(u); var from = C(0, r[1], r[0]); return Skin(skin, from, Sculpt.Less(h.At(u, w), from)); }
            const int PARTS = 28; const double E = .0015; double dw = (w1 - w0) / n; var way = new double[PARTS + 1]; for (int k = 0; k < n; k++)
            {
                double line = w0 + (k + .5) * dw; double[] last = On(u0, line); way[0] = 0; for (int q = 1; q <= PARTS; q++) { var p = On(u0 + (u1 - u0) * q / PARTS, line); var d = Sculpt.Less(p, last); way[q] = way[q - 1] + Math.Sqrt(Rounding.Dot(d, d)); last = p; }
                double At(double s) { int q = 1; while (q < PARTS && way[q] < s) q++; return u0 + (u1 - u0) * (q - 1 + (s - way[q - 1]) / Math.Max(1e-9, way[q] - way[q - 1])) / PARTS; }
                for (double s = step * (.3 + .5 * (k % 2) + .3 * Sculpt.Dice(k, seed + 9)); s < way[PARTS]; s += step * (.88 + .24 * Sculpt.Dice((int)(s / step) + 31 * k, seed)))
                {
                    double u = At(s), w = line + .5 * dw * (Sculpt.Dice(k + 17 * (int)(s / step), seed + 3) - .5); double[] p = On(u, w), a0 = h.Row(Math.Max(0, u - .5)), a1 = h.Row(Math.Min(h.N - 1, u + .5)), at = h.Row(u), back = C(0, a0[1] - a1[1], a0[0] - a1[0]); double wide = (at[2] + (Math.Sin(w) > 0 ? at[3] : at[4])) / 2 * dw;      // (it points where the spine comes from: in a bend the rows of the hide cross)
                    var g = Sculpt.Unit(C(skin(p[0] + E, p[1], p[2]) - skin(p[0] - E, p[1], p[2]), skin(p[0], p[1] + E, p[2]) - skin(p[0], p[1] - E, p[2]), skin(p[0], p[1], p[2] + E) - skin(p[0], p[1], p[2] - E))); back = Sculpt.Unit(back); double slip = Rounding.Dot(back, g);
                    // where neck and back meet it would stand up or point into the skin: there it lies to the back or hangs down, whichever is flatter
                    if (Math.Abs(slip) > .5 && u > .45 * h.N) foreach (var turned in new[] { C(0, -.24, -.97), C(0, -.99, -.14) }) { double other = Rounding.Dot(turned, g); if (Math.Abs(other) < Math.Abs(slip)) { slip = other; back = turned; } } if (Math.Abs(slip) > .85) continue; back = Sculpt.Less(back, Lit(g, slip));
                    back = Sculpt.Unit(back); double l = step * longer * (.9 + .2 * Sculpt.Dice(k, (int)(s / step) + seed + 5)), broad = wide * .60; for (int a = 0; a < 4; a++) { var end = Plus(p, back, l); if (skin(end[0], end[1], end[2]) < .32 * l) break; l *= .72; broad *= .86; }      // over an edge of the skin it does not stand out
                    double soft = plain(u, w); var c = own(u, w); Tile(m, p, back, g, l, broad, Lit(c, 1 + .20 * soft), Mix(tip(u, w), c, soft), open * (1 - .5 * soft));
                }
            }
        }
    }
}
