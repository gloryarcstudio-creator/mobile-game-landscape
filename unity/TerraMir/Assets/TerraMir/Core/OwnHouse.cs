// What the scenes need to know of a house that the island draws with a model of its own (step U680): the page's scenes measure the page's houses
// (FrontScene.Dim), and beside these they hung in the air. All from the model's mesh round the house's origin, three vertices a triangle: the panes
// of its windows, the edge of the porch, the places under its eaves, how high its roof is, what it hides from the camera. One for each model.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class OwnHouse
    {
        public readonly float[] Walls;                 // the mesh
        public readonly double Turn;                   // how the model stands turned on its place (rotation.y)
        public readonly double[] Flue;                 // the chimney's top, or null
        public readonly List<double[]> Panes;          // the middle of each window's glass, the way out of it (x, z), half its width and height
        readonly List<double[]> nests = new List<double[]>(); int sides; double[] porch; bool looked;

        public OwnHouse(string model, float[] walls, float[] glass)
        {
            Walls = walls; Flue = Flues.Top(model); Turn = Flues.Turn(model); Panes = Glass(glass ?? new float[0]);
        }

        // the triangles that an upright ray over a point and a level ray at a height can meet: a look at every one of thousands for each of the hundreds of
        // rays took a whole frame (step U955)
        const int SIDE = 24; const double CELL = .125; List<int>[] columns, levels; static readonly List<int> NONE = new List<int>();
        static int Of(double v, double from) => (int)Math.Max(0, Math.Min(SIDE - 1, Math.Floor((v - from) / CELL)));
        List<int> Column(double x, double z) => (columns ??= Share(0, 2))[Of(x, -1.5) * SIDE + Of(z, -1.5)] ?? NONE;
        List<int> Level(double y) => (levels ??= Share(1, -1))[Of(y, 0)] ?? NONE;
        List<int>[] Share(int u, int v)
        {
            var L = new List<int>[v < 0 ? SIDE : SIDE * SIDE];
            for (int k = 0; k + 8 < Walls.Length; k += 9)
            {
                void Span(int o, double from, out int a, out int b) { float p = Walls[k + o], q = Walls[k + 3 + o], r = Walls[k + 6 + o]; a = Of(Math.Min(p, Math.Min(q, r)) - 1e-6, from); b = Of(Math.Max(p, Math.Max(q, r)) + 1e-6, from); }
                Span(u, u == 1 ? 0 : -1.5, out int a0, out int a1); int b0 = 0, b1 = 0; if (v >= 0) Span(v, -1.5, out b0, out b1);
                for (int a = a0; a <= a1; a++) for (int b = b0; b <= b1; b++) (L[v < 0 ? a : a * SIDE + b] ??= new List<int>()).Add(k);
            }
            return L;
        }

        // a point of the house's own frame (u to its right, w to its front) from its origin
        public double[] At(double u, double w) { double c = Math.Cos(Turn), s = Math.Sin(Turn); return new[] { u * c + w * s, w * c - u * s }; }
        // how high the model is over a point; −1: there is nothing
        public double Height(double x, double z) { double far = SwallowNest.Ray(Walls, x, 4, z, 0, -1, 0, 5, Column(x, z)); return far < 0 ? -1 : 4 - far; }
        // the deck or the step under somebody who stands at a point by the house, or 0
        public double Floor(double x, double z) { double far = SwallowNest.Ray(Walls, x, .35, z, 0, -1, 0, .35, Column(x, z)); return far < 0 ? 0 : .35 - far; }
        // the house itself stands between a point by it and the camera (both from its origin)
        public bool Hides(double x, double y, double z, double cx, double cy, double cz)
        {
            double dx = cx - x, dy = cy - y, dz = cz - z, l = Math.Sqrt(dx * dx + dy * dy + dz * dz); return SwallowNest.Ray(Walls, x, y, z, dx / l, dy / l, dz / l, l) >= 0;
        }

        // the edge of the porch's roof before the middle of the house: its height, how far to the front it is, half its width; null: no porch
        public double[] Porch()
        {
            if (looked) return porch; looked = true;
            for (double w = 1.05; w > .3 && porch == null; w -= .02) { var p = At(0, w); double y = Height(p[0], p[1]); if (y > .4 && y < .8) porch = new[] { y, w, 0 }; }
            for (double u = .1; porch != null && u < 1; u += .02) { bool on = true; foreach (int s in new[] { -1, 1 }) { var p = At(u * s, porch[1] - .06); if (Height(p[0], p[1]) < .4) on = false; } if (!on) break; porch[2] = u; }
            return porch;
        }

        // the places for a nest: on an upright wall with a roof close over it; the point on the wall and the way out
        public List<double[]> Nests() { while (!Searched()) { } return nests; }
        // looks for one of them in each of eight parts of the walls, a part a call, as it takes long (step U955); true: all are known
        public bool Searched()
        {
            if (sides > 7) return true;
            double aside = sides % 2 == 0 ? .22 : -.22, a = Turn + sides / 2 * Math.PI / 2, nx = Math.Sin(a), nz = Math.Cos(a), bx = nz * aside, bz = -nx * aside;
            for (double y = 1.3; y > .4; y -= .05)
            {
                double far = SwallowNest.Ray(Walls, bx + nx * 1.8, y, bz + nz * 1.8, -nx, 0, -nz, 1.6, Level(y)); if (far < .5) continue;
                double low = SwallowNest.Ray(Walls, bx + nx * 1.8, y - .07, bz + nz * 1.8, -nx, 0, -nz, 1.6, Level(y - .07)); if (Math.Abs(low - far) > .012) continue;
                double o = 1.8 - far, x = bx + nx * o, z = bz + nz * o, over = Height(x + nx * .055, z + nz * .055) - y; if (over < .05 || over > .35) continue;
                nests.Add(new[] { x, y, z, nx, nz }); break;
            }
            return ++sides > 7;
        }

        // the panes among the triangles of glass: each a thin upright slab, whose broad side is the way out
        public static List<double[]> Glass(float[] t)
        {
            var L = new List<double[]>(); int n = t.Length / 9; var of = new int[n]; for (int k = 0; k < n; k++) of[k] = k;
            bool Touch(int a, int b)
            {
                for (int p = 0; p < 3; p++) for (int q = 0; q < 3; q++) if (Math.Abs(t[a * 9 + p * 3] - t[b * 9 + q * 3]) + Math.Abs(t[a * 9 + p * 3 + 1] - t[b * 9 + q * 3 + 1]) + Math.Abs(t[a * 9 + p * 3 + 2] - t[b * 9 + q * 3 + 2]) < 1e-3) return true;
                return false;
            }
            for (int a = 0; a < n; a++) for (int b = 0; b < a; b++) if (of[a] != of[b] && Touch(a, b)) { int x = of[a], y = of[b]; for (int k = 0; k < n; k++) if (of[k] == x) of[k] = y; }
            for (int g = 0; g < n; g++)
            {
                double most = 0, nx = 0, nz = 0;
                for (int k = 0; k < n; k++)
                {
                    if (of[k] != g) continue; int i = k * 9; double ux = t[i + 3] - t[i], uy = t[i + 4] - t[i + 1], uz = t[i + 5] - t[i + 2], vx = t[i + 6] - t[i], vy = t[i + 7] - t[i + 1], vz = t[i + 8] - t[i + 2];
                    double x = uy * vz - uz * vy, z = ux * vy - uy * vx, area = Math.Sqrt(x * x + z * z); if (area > most) { most = area; nx = x / area; nz = z / area; }
                }
                if (most < 1e-6) continue;
                double a0 = 1e9, a1 = -1e9, y0 = 1e9, y1 = -1e9, o0 = 1e9, o1 = -1e9;
                for (int k = 0; k < n; k++)
                    for (int p = 0; of[k] == g && p < 3; p++)
                    {
                        double x = t[k * 9 + p * 3], y = t[k * 9 + p * 3 + 1], z = t[k * 9 + p * 3 + 2], a = x * nz - z * nx, o = x * nx + z * nz;
                        a0 = Math.Min(a0, a); a1 = Math.Max(a1, a); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); o0 = Math.Min(o0, o); o1 = Math.Max(o1, o);
                    }
                double mid = (a0 + a1) / 2, face = o1; if (o0 + o1 < 0) { nx = -nx; nz = -nz; mid = -mid; face = -o0; }   // outwards: away from the middle of the house
                L.Add(new[] { mid * nz + face * nx, (y0 + y1) / 2, face * nz - mid * nx, nx, nz, (a1 - a0) / 2, (y1 - y0) / 2 });
            }
            return L;
        }
    }
}
