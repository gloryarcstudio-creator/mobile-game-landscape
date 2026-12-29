// Step U1124: a dog's ears and tail. The ears stood off to the sides like two sticks and the tail was a bunch of flat flakes, like a feather. Now an ear is a soft flap that rises a little out of the head and folds down
// along the cheek, and the tail is a plume of the horses' tresses (Core/Manes), fuller below than above.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // a hanging ear for each side: along these points (for the right side), so wide to the front and to the back at each, so thick; `inner`: the skin on the side of the head
        static void Flaps(Sculpt m, double[][] at, double[] half, double thick, double[] c, double[] inner)
        {
            const int AROUND = 10; int n = at.Length, rows = (n - 1) * 2 + 1; foreach (int s in new[] { -1, 1 })
            {
                double[] Line(double t)      // through the points, without a kink
                {
                    int k = Math.Max(0, Math.Min(n - 2, (int)Math.Floor(t))); double q = t - k; double[] a = at[Math.Max(0, k - 1)], b = at[k], d = at[k + 1], e = at[Math.Min(n - 1, k + 2)]; var p = new double[3];
                    for (int i = 0; i < 3; i++) p[i] = .5 * (2 * b[i] + (d[i] - a[i]) * q + (2 * a[i] - 5 * b[i] + 4 * d[i] - e[i]) * q * q + (3 * b[i] - a[i] - 3 * d[i] + e[i]) * q * q * q); p[0] *= s; return p;
                }
                double Wide(double t) { int k = Math.Max(0, Math.Min(n - 2, (int)Math.Floor(t))); return half[k] + (half[k + 1] - half[k]) * Ease(0, 1, t - k); }
                int from = m.Count, first = m.Tri.Count; for (int r = 0; r < rows; r++)
                {
                    double t = r * .5; double[] p = Line(t), d = Sculpt.Unit(Sculpt.Less(Line(Math.Min(n - 1, t + .1)), Line(Math.Max(0, t - .1)))), side = C(0, .10, 1); double on = Rounding.Dot(side, d); side = Sculpt.Unit(C(side[0] - d[0] * on, side[1] - d[1] * on, side[2] - d[2] * on)); var g = Rounding.Cross(side, d); if (g[0] * s + g[1] < 0) g = C(-g[0], -g[1], -g[2]);
                    double w = Wide(t); for (int k = 0; k < AROUND; k++)
                    {
                        double a = 2 * Math.PI * k / AROUND, co = Math.Cos(a), si = Math.Sin(a), up = thick * si - w * .22 * co * co; m.Corner(C(p[0] + side[0] * w * co + g[0] * up, p[1] + side[1] * w * co + g[1] * up, p[2] + side[2] * w * co + g[2] * up), C(side[0] * co * .5 + g[0] * si, side[1] * co * .5 + g[1] * si, side[2] * co * .5 + g[2] * si), si < -.3 ? inner : c, si < -.3 ? .9 : 1.12 - .20 * co * co - .10 * t / n);
                    }
                    if (r > 0) for (int k = 0; k < AROUND; k++) { int a = from + (r - 1) * AROUND + k, b = from + (r - 1) * AROUND + (k + 1) % AROUND; m.Lay(a, b, a + AROUND); m.Lay(b, b + AROUND, a + AROUND); }
                }
                var end = Line(n - 1); var way = Sculpt.Unit(Sculpt.Less(end, Line(n - 1.2))); int tip = m.Corner(C(end[0] + way[0] * thick, end[1] + way[1] * thick, end[2] + way[2] * thick), way, c, .9); for (int k = 0; k < AROUND; k++) m.Lay(from + (rows - 1) * AROUND + k, from + (rows - 1) * AROUND + (k + 1) % AROUND, tip); m.Settle(first);
            }
        }

        // a tail that is held along -z and rises towards its tip: a full brush, thickest behind its middle, with strands that lie on it and run out at the end; full: how far the hair stands off, a: its colour, b: that of the tip
        static void Flagtail(Sculpt m, double length, double rise, double thick, double full, double[] a, double[] b, int seed)
        {
            double Y(double t) => rise * t * t; double Z(double t) => .010 - (length + .010) * t; double Fat(double t) => thick * .86 + full * .80 * Math.Pow(Math.Sin(Math.PI * Math.Pow(Math.Max(0, Math.Min(1, t)), 1.35)), .9) - thick * .62 * Ease(.72, 1, t);
            const int ROWS = 9; var row = new double[ROWS, 5]; for (int k = 0; k < ROWS; k++) { double t = 1 - k / (ROWS - 1.0), r = Fat(t); row[k, 0] = Z(t); row[k, 1] = Y(t); row[k, 2] = r * .92; row[k, 3] = r; row[k, 4] = r * 1.22; }
            double[] Tone(double t) => Mix(a, b, Ease(.55, .72, t)); new Hide(row).Draw(m, 12, 2, (u, w) => Lit(Tone(1 - u / (ROWS - 1.0)), .90 + .10 * Math.Sin(w)));
            for (int layer = 0; layer < 2; layer++) for (int k = 0; k < 8; k++)
            {
                double own = Sculpt.Dice(k, seed + layer), w = 2 * Math.PI * (k + .5 * layer) / 8 + .4 * (own - .5), co = Math.Cos(w), si = Math.Sin(w), start = layer == 0 ? .44 + .12 * own : .10 + .14 * own, end = layer == 0 ? 1.08 + .10 * own : .74 + .14 * own, twist = .5 * (Sculpt.Dice(k, seed + 20) - .5); double low = si < 0 ? 1 + .22 * si * si : 1;
                double[] Out(double t) => C(Math.Cos(w + twist * t), Math.Sin(w + twist * t), 0);
                Tress(m, t => { double v = start + (end - start) * t, f = Fat(v) * low * (layer == 0 ? 1 - .80 * Ease(.55, 1, t) : 1) + thick * .10 * Math.Sin(Math.PI * t) + (layer == 1 ? thick * .16 * t : 0); var g = Out(t); return C(g[0] * f * .92, Y(v) + g[1] * f, Z(v)); }, Out, thick * .72, thick * .26, Tone((start + end) / 2), .82 + .32 * Sculpt.Dice(k, seed + 10 + layer), 4);
            }
        }
    }
}
