// Step U1136: the small cloud that passes over the valley with its shower (Core/PassingShower). As a heap of soft puffs it was a grey smudge over the houses; here is its shape: rounded heads that grow out of one
// another, smaller ones on them, and a flat underside. The heads are melted into one skin (a net laid over the field of distances), so that nothing of one shows through another. Shaders/Cloudlet paints it,
// Runtime/WeatherView draws it, in the island's own world (ArtRevision 455 and later).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Cloudlet
    {
        public const double WIDE = 1.55, DEEP = 1.15, FLOOR = -.30;       // half its length (along x, the way it goes), half its breadth, its underside
        const double CELL = .105, MELT = .11, KEEL = .16;
        static readonly double[][] HEADS =                                 // x, y, z, how large
        {
            new[] { 0, .10, 0, .62 }, new[] { -.60, .02, .10, .50 }, new[] { .66, .03, -.06, .49 }, new[] { .22, .40, .06, .47 }, new[] { -.30, .33, -.10, .42 }, new[] { 1.08, -.08, .08, .33 }, new[] { -1.04, -.09, -.06, .35 },
            new[] { .12, .0, .56, .43 }, new[] { -.16, .0, -.54, .42 }, new[] { .56, -.04, .46, .34 }, new[] { -.58, -.03, -.44, .33 }, new[] { -.46, -.05, .52, .33 }, new[] { .52, -.05, -.48, .33 },
        };
        static double[][] all;
        static double[][] All()
        {
            if (all != null) return all; var l = new List<double[]>(HEADS);
            for (int k = 0; k < HEADS.Length; k++) for (int q = 0; q < 5; q++)
            {
                double up = .05 + .85 * TerraMath.Hash(k * 7 + q, 11), a = (q + TerraMath.Hash(k, q + 3)) * 1.2566, flat = Math.Sqrt(1 - up * up), r = HEADS[k][3], far = r * .84;
                l.Add(new[] { HEADS[k][0] + Math.Cos(a) * flat * far, HEADS[k][1] + up * far, HEADS[k][2] + Math.Sin(a) * flat * far, r * (.30 + .16 * TerraMath.Hash(k + 5, q)) });
            }
            return all = l.ToArray();
        }

        static double Melt(double a, double b, double k) { double h = Math.Max(k - Math.Abs(a - b), 0) / k; return Math.Min(a, b) - h * h * k * .25; }
        // how far a point is from the cloud's skin, less than 0 inside
        public static double Field(double x, double y, double z)
        {
            double d = 9; foreach (var h in All()) { double u = x - h[0], v = y - h[1], w = z - h[2]; d = Melt(d, Math.Sqrt(u * u + v * v + w * w) - h[3], MELT); }
            return -Melt(-d, y - FLOOR, KEEL);
        }

        // open: how much of the sky each point sees, 0 deep between two heads. The skin: a point in every cell that it goes through, in the middle of where it cuts the cell's edges, and two triangles over every edge that it cuts
        public static void Shape(List<double> pos, List<double> nor, List<int> tri, List<double> open)
        {
            int nx = (int)Math.Ceiling(3.3 / CELL), ny = (int)Math.Ceiling(1.7 / CELL), nz = (int)Math.Ceiling(2.6 / CELL); double x0 = -nx * CELL / 2, y0 = FLOOR - CELL * 1.6, z0 = -nz * CELL / 2;
            var f = new double[(nx + 1) * (ny + 1) * (nz + 1)]; var own = new int[f.Length]; int At(int i, int j, int k) => (k * (ny + 1) + j) * (nx + 1) + i;
            for (int k = 0; k <= nz; k++) for (int j = 0; j <= ny; j++) for (int i = 0; i <= nx; i++) { f[At(i, j, k)] = Field(x0 + i * CELL, y0 + j * CELL, z0 + k * CELL); own[At(i, j, k)] = -1; }
            for (int k = 0; k < nz; k++) for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++)
            {
                double sx = 0, sy = 0, sz = 0; int n = 0;
                for (int a = 0; a < 8; a++) for (int axis = 0; axis < 3; axis++)
                {
                    int b = a | 1 << axis; if (b == a) continue; double p = f[At(i + (a & 1), j + (a >> 1 & 1), k + (a >> 2))], q = f[At(i + (b & 1), j + (b >> 1 & 1), k + (b >> 2))]; if (p < 0 == q < 0) continue;
                    double t = p / (p - q); n++; sx += (a & 1) + (axis == 0 ? t : 0); sy += (a >> 1 & 1) + (axis == 1 ? t : 0); sz += (a >> 2) + (axis == 2 ? t : 0);
                }
                if (n == 0) continue; double x = x0 + (i + sx / n) * CELL, y = y0 + (j + sy / n) * CELL, z = z0 + (k + sz / n) * CELL; own[At(i, j, k)] = pos.Count / 3; pos.Add(x); pos.Add(y); pos.Add(z);
                const double E = .012; double gx = Field(x + E, y, z) - Field(x - E, y, z), gy = Field(x, y + E, z) - Field(x, y - E, z), gz = Field(x, y, z + E) - Field(x, y, z - E), l = Math.Sqrt(gx * gx + gy * gy + gz * gz); if (l < 1e-9) { gy = l = 1; } gx /= l; gy /= l; gz /= l; nor.Add(gx); nor.Add(gy); nor.Add(gz); open.Add(.5 * TerraMath.Clamp(Field(x + gx * .13, y + gy * .13, z + gz * .13) / .13, 0, 1) + .5 * TerraMath.Clamp(Field(x + gx * .34, y + gy * .34, z + gz * .34) / .34, 0, 1));
            }
            void Four(int a, int b, int c, int d, bool turned) { if (a < 0 || b < 0 || c < 0 || d < 0) return; if (turned) { tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(a); tri.Add(d); tri.Add(c); } else { tri.Add(a); tri.Add(b); tri.Add(c); tri.Add(a); tri.Add(c); tri.Add(d); } }
            for (int k = 1; k < nz; k++) for (int j = 1; j < ny; j++) for (int i = 1; i < nx; i++)
            {
                bool inside = f[At(i, j, k)] < 0;
                if (inside != f[At(i + 1, j, k)] < 0) Four(own[At(i, j - 1, k - 1)], own[At(i, j, k - 1)], own[At(i, j, k)], own[At(i, j - 1, k)], !inside);
                if (inside != f[At(i, j + 1, k)] < 0) Four(own[At(i - 1, j, k - 1)], own[At(i - 1, j, k)], own[At(i, j, k)], own[At(i, j, k - 1)], !inside);
                if (inside != f[At(i, j, k + 1)] < 0) Four(own[At(i - 1, j - 1, k)], own[At(i, j - 1, k)], own[At(i, j, k)], own[At(i - 1, j, k)], !inside);
            }
        }
    }
}
