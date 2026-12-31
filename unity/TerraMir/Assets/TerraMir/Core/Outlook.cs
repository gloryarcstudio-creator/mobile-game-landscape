// Step U1225: what is seen through the windows of a room. Until now it was the back of the house's own boards, or its dark glass. Behind the bars there is now a pane with the sky, two rows of hills and a cloud on it.
// It looks into the room, but it is lit as if it lay under the open sky: bright by day, blue at dusk, and the lamp in the room does not shine on it.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // h: the hole, along the wall from h[0] to h[1], from h[2] up to h[3]; at: a point of the wall, so far along it, so high and so far into the room; inward: where the wall looks
        static void Outlook(Sculpt m, Func<double, double, double, double[]> at, double[] h, double deep, double[] inward, int seed)
        {
            double wide = h[1] - h[0], high = h[3] - h[2], a = Sculpt.Dice(seed, 1225) * 6.283, b = Sculpt.Dice(seed, 1226) * 6.283; var lit = C(-inward[0] * .5, .87, -inward[2] * .5); double[] Tint(int hex) => Evening.Lin(hex);
            double[] skylow = Tint(0xeef6ef), skymid = Tint(0xb4dcf0), skyhigh = Tint(0x7dbde8), far = Tint(0x9cc6bd), farlow = Tint(0xb9d8c4), near = Tint(0x86b86a), nearlow = Tint(0x6fa65a), cloud = Tint(0xffffff);
            void Look(int p, int q, int r) { double[] P(int k) => new[] { m.Pos[k * 3], m.Pos[k * 3 + 1], m.Pos[k * 3 + 2] }; var o = P(p); double[] u = P(q), v = P(r); for (int i = 0; i < 3; i++) { u[i] -= o[i]; v[i] -= o[i]; } var g = Rounding.Cross(u, v); m.Tri.Add(p); if (Rounding.Dot(g, inward) >= 0) { m.Tri.Add(q); m.Tri.Add(r); } else { m.Tri.Add(r); m.Tri.Add(q); } }
            double Near(double x) => .20 + .055 * Math.Sin(x * 4.4 + a) + .03 * Math.Sin(x * 9 + b); double Far(double x) => Math.Max(Near(x) + .02, .36 + .06 * Math.Sin(x * 5.6 + b) + .025 * Math.Sin(x * 13 + a));
            const int N = 12; void Band(Func<double, double> low, Func<double, double> top, double[] c0, double[] c1)
            {
                int f = m.Count; for (int k = 0; k <= N; k++) { double x = (double)k / N; m.Corner(at(h[0] + wide * x, h[2] + high * low(x), deep), lit, c0); m.Corner(at(h[0] + wide * x, h[2] + high * top(x), deep), lit, c1); }
                for (int k = 0; k < N; k++) { int p = f + 2 * k; Look(p, p + 2, p + 1); Look(p + 1, p + 2, p + 3); }
            }
            Band(x => 0, Near, nearlow, near); Band(Near, Far, farlow, far); Band(Far, x => .66, skylow, skymid); Band(x => .66, x => 1, skymid, skyhigh);
            // a cloud: three round heaps, flat below
            double cx = .28 + .44 * Sculpt.Dice(seed, 1227), cy = .70 + .08 * Sculpt.Dice(seed, 1228), size = .16 * Math.Min(wide, high * .8); foreach (var (dx, r) in new[] { (-.95, .62), (0d, 1d), (1.0, .70) })
            {
                double s = h[0] + wide * cx + dx * size, y = h[2] + high * cy; int f = m.Count; const int R = 10; m.Corner(at(s, y, deep + .0010), lit, cloud); for (int k = 0; k <= R; k++) { double w = Math.PI * k / R; m.Corner(at(Math.Max(h[0], Math.Min(h[1], s + Math.Cos(w) * r * size)), Math.Min(h[3], y + Math.Sin(w) * r * size), deep + .0010), lit, cloud); }
                for (int k = 0; k < R; k++) Look(f, f + 1 + k, f + 2 + k);
            }
        }
    }
}
