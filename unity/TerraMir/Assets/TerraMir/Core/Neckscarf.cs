// Step U1253: a scarf that the player has dyed (Core/Knotdye) round somebody's shoulders: a cloth cut to the body of the figures (Core/Townsfolk), longer behind than in front, with a knot and its two ends on the chest. The middle of the
// pattern is at the neck, so its rings go round the shoulders and its rays run down them. Only the place on the cloth is given for each corner, the picture is laid on it when it is drawn (Runtime/Scarves).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // from: how near to the middle of the cloth the neck is, to: how far it reaches behind
        public static void Neckscarf(List<double> pos, List<double> nor, List<double> uv, List<int> tri, int around = 40, int down = 9)
        {
            const double TOP = .3085, OFF = .0125, NECK = .07, EDGE = .485; var b = new Cut { Rows = SHIRT, Arms = true }; double Low(double a) { double back = Math.Max(0, -Math.Cos(a)), front = Math.Max(0, Math.Cos(a)); return .236 - .076 * back * back - .026 * Math.Pow(front, 3); } double most = b.Along(TOP) - b.Along(Low(Math.PI));
            void Corner(double[] p, double[] n, double u, double v) { pos.AddRange(p); nor.AddRange(n); uv.Add(Math.Max(.005, Math.Min(.995, u))); uv.Add(Math.Max(.005, Math.Min(.995, v))); }
            int from = pos.Count / 3, w = down + 3; for (int i = 0; i <= around; i++) for (int j = -1; j <= down + 1; j++)
            {
                double a = -Math.PI + 2 * Math.PI * i / around; a += .22 * Math.Sin(2 * a); double t = Math.Max(0, Math.Min(1, (double)j / down)), low = Low(a), y = low + (TOP - low) * (1 - Math.Pow(1 - t, 1.25)); bool rim = j < 0 || j > down; double wave = .0016 * Math.Sin(a * 9) * (1 - t); var n = b.Out(y, a); double r = NECK + (EDGE - NECK) * (b.Along(TOP) - b.Along(y)) / most;
                Corner(b.At(y, a, rim ? OFF * .45 : OFF + wave), rim ? Hemmed(b, y, a, 0, j < 0 ? -1 : 1) : n, .5 + r * Math.Sin(a), .5 - r * Math.Cos(a));
            }
            for (int i = 0; i < around; i++) for (int j = 0; j < down + 2; j++) { int e = from + i * w + j; tri.AddRange(new[] { e, e + w, e + 1, e + 1, e + w, e + w + 1 }); }
            // the knot, and the two ends under it
            const double HIGH = .2660; double face = b.At(HIGH, 0, OFF)[2]; int knot = pos.Count / 3; const int A = 12, U = 7; for (int u = 0; u <= U; u++) for (int k = 0; k <= A; k++) { double p = Math.PI * u / U, q = 2 * Math.PI * k / A, x = Math.Sin(p) * Math.Sin(q), y = Math.Cos(p), z = Math.Sin(p) * Math.Cos(q); double k1 = 1 + .10 * Math.Cos(3 * q); Corner(C(.0118 * x * k1, HIGH + .0098 * y, face + .0035 + .0092 * z), Sculpt.Unit(C(x / .0118, y / .0098, z / .0092)), .5 + .26 * x, .24 + .16 * y); } for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int e = knot + u * (A + 1) + k; tri.AddRange(new[] { e, e + A + 1, e + 1, e + 1, e + A + 1, e + A + 2 }); }
            foreach (int s in new[] { -1, 1 })
            {
                const int L = 6; const double THICK = .0011; int first = pos.Count / 3; for (int side = 0; side < 2; side++) for (int i = 0; i <= L; i++) for (int e = -1; e <= 1; e++)
                {
                    double t = (double)i / L, x = s * (.0050 + .0215 * t), y = HIGH - .0040 - .0440 * t, wide = .0062 + .0088 * t, dx = wide * e; y += e * s * .0045 * t; double z = b.At(y, Math.Asin(Math.Max(-.9, Math.Min(.9, (x + dx) / .078))), OFF)[2] + .0030 + .0030 * Math.Sin(t * 5 + s) + (e == 0 ? .0016 : 0), d = side == 0 ? 1 : -1; Corner(C(x + dx, y, z + d * THICK), Sculpt.Unit(C(.25 * e * d, .12 * d, d)), .5 + s * (.20 + .28 * t) + .07 * e, .42 - .34 * t);
                }
                int row = 3, back = first + (L + 1) * row; for (int i = 0; i < L; i++) for (int e = 0; e < 2; e++) { int a = first + i * row + e, c = a + row, f = back + i * row + e, g = f + row; tri.AddRange(new[] { a, c, a + 1, a + 1, c, c + 1, f, f + 1, g, f + 1, g + 1, g }); }
                for (int i = 0; i < L; i++) foreach (int e in new[] { 0, 2 }) { int a = first + i * row + e, c = a + row, f = back + i * row + e, g = f + row; tri.AddRange(e == 0 ? new[] { a, f, c, c, f, g } : new[] { a, c, f, c, g, f }); } for (int e = 0; e < 2; e++) { int a = first + L * row + e, f = back + L * row + e; tri.AddRange(new[] { a, f, a + 1, a + 1, f, f + 1 }); }
            }
        }
    }
}
