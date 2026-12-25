// Step U880: windows on the blank walls of the island's own houses. Their models have a window on the front and one on each side; the back is bare boards, which nobody saw while the map stood
// as it came. Now it is turned, and people walk round the houses. A window of the house itself, with its frame, sill and shutters, is set there again: it is found among the parts of the model
// (the loose pieces round a pane), and goes where a wall is flat, empty and wide enough. In the page's space: y up, z toward the front; three corners a triangle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Backs
    {
        // a window again: these corners, taken from the wall at From (x, y, z) to the wall at To and turned by Turn about the upright
        public sealed class Copy { public List<int> Corners; public double[] From, To; public double Turn; }
        // a window as it stands in a model: its corners there, the middle of the glass on the wall, the way out, how far its parts reach from there to the left, right, down and up, half the height of the glass
        public sealed class Window { public List<int> Corners = new List<int>(); public double At, Level, Deep, Nx, Nz, Left, Right, Low, High, Glass; }

        static readonly string[] OWN = { "hall", "house", "lumber", "gather", "pass_", "snow_" }, LENT = { "portbank", "teahouse", "store", "fisher" };
        static bool Among(string[] list, string model) => Array.Exists(list, k => model.StartsWith("bld_" + k));
        public static bool Is(string model) => Among(OWN, model) || Among(LENT, model);
        public static string Lender(string model) => Among(LENT, model) ? "bld_house_v1" : null;       // has no window that could stand on another wall: whose it takes

        const double AROUND = .15, OVER = .13, OUT = .17, IN = .07, FLAT = .012, STEP = .025, EDGE = .05;     // how far beside, over and before the glass a part of the window may reach, how far into the wall; how flat a wall is; from ray to ray; free at each end

        static List<double[]> Panes(float[] p, bool[] glass) { var lit = new List<float>(); for (int t = 0; t < glass.Length; t++) if (glass[t]) for (int q = 0; q < 9; q++) lit.Add(p[t * 9 + q]); return OwnHouse.Glass(lit.ToArray()); }

        // the window of a model that can stand elsewhere, or null. p: the corners; glass: of each triangle, whether it is glass
        public static Window Of(float[] p, bool[] glass)
        {
            double[] of = null; foreach (var g in Panes(p, glass)) if (g[5] < .16 && g[6] < .16 && g[5] > .06 && g[6] > .06 && (of == null || Math.Abs(g[4]) < Math.Abs(of[4]) - .3)) of = g;      // rather a side window: the one on the front has flowers
            if (of == null) return null; var w = new Window { Nx = of[3], Nz = of[4], Level = of[1], At = Along(of[0], of[2], of[3], of[4]), Glass = of[6], Deep = double.NaN };
            double near = of[0] * w.Nx + of[2] * w.Nz + .05;      // from right before the glass: a bench or an eave is farther out
            var wall = Facing(p, w.Nx, w.Nz, w.Level - of[6] - .2, w.Level + of[6] + .2); foreach (double up in new[] { of[6] + .11, -of[6] - .11, of[6] + .16, -of[6] - .16 }) { double o = Hit(wall, w.Nx, w.Nz, w.At, w.Level + up, near); if (!double.IsNaN(o) && (double.IsNaN(w.Deep) || o < w.Deep)) w.Deep = o; }
            if (double.IsNaN(w.Deep)) return null; var part = Pieces(p); var ok = new Dictionary<int, bool>();
            for (int k = 0; k < p.Length / 3; k++)
            {
                double x = p[k * 3], y = p[k * 3 + 1] - w.Level, z = p[k * 3 + 2], a = Along(x, z, w.Nx, w.Nz) - w.At, o = x * w.Nx + z * w.Nz - w.Deep; int g = part[k / 3]; bool fits = Math.Abs(a) <= of[5] + AROUND && Math.Abs(y) <= of[6] + OVER && o <= OUT && o >= -IN;
                ok[g] = fits && (!ok.TryGetValue(g, out bool was) || was);
            }
            for (int k = 0; k < p.Length / 3; k++) if (ok[part[k / 3]]) { w.Corners.Add(k); double a = Along(p[k * 3], p[k * 3 + 2], w.Nx, w.Nz) - w.At, y = p[k * 3 + 1] - w.Level; w.Left = Math.Min(w.Left, a); w.Right = Math.Max(w.Right, a); w.Low = Math.Min(w.Low, y); w.High = Math.Max(w.High, y); }
            return w.Corners.Count == 0 ? null : w;
        }

        // the places for it on a model's walls without a window; lent: it comes from another model
        public static List<Copy> Find(float[] p, bool[] glass, Window w, bool lent = false)
        {
            var made = new List<Copy>(); if (w == null) return made; var panes = Panes(p, glass); double nx = w.Nx, nz = w.Nz, wide = w.Right - w.Left, over = Math.Min(w.High, w.Glass + .04); if (lent) { double t = Turned(p); nx = Math.Sin(t); nz = Math.Cos(t); }
            for (int side = lent ? 0 : 1; side < 4; side++)
            {
                double c = Math.Cos(side * Math.PI / 2), s = Math.Sin(side * Math.PI / 2), mx = nx * c + nz * s, mz = nz * c - nx * s; if (panes.Exists(g => g[3] * mx + g[4] * mz > .9 && Math.Abs(g[1] - w.Level) < .3)) continue;
                foreach (double level in new[] { w.Level, w.Level - .04, w.Level - .08, w.Level - .12 })
                {
                    var wall = Facing(p, mx, mz, level + w.Low - .03, level + w.High + .03); double from = 0, to = 0, face = 0, begin = double.NaN, plane = 0;
                    for (double a = -1.1; a <= 1.1; a += STEP)
                    {
                        double o = Hit(wall, mx, mz, a, level); bool flat = !double.IsNaN(o); for (int r = 0; r < 5 && flat; r++) { double h = Hit(wall, mx, mz, a, level + w.Low - .015 + (over - w.Low + .015) * r / 4, o + .1); flat = !double.IsNaN(h) && Math.Abs(h - o) <= FLAT; }      // from close by: a low eave does not count, and what is over the frame may go in under it, as on the front
                        if (flat && !double.IsNaN(begin) && Math.Abs(o - plane) <= FLAT) { if (a - begin > to - from) { from = begin; to = a; face = plane; } } else if (flat) { begin = a; plane = o; } else begin = double.NaN;
                    }
                    double free = to - from; if (free < wide + 2 * EDGE) continue; int n = !lent && free >= 2 * wide + 3 * EDGE ? 2 : 1; double aside = n == 1 ? 0 : Math.Max(.23, (wide + EDGE) / 2 / free);
                    for (int k = 0; k < n; k++) { double a = from + free * (.5 + (k == 0 ? -aside : aside)) - (w.Left + w.Right) / 2; made.Add(new Copy { Corners = w.Corners, From = Point(w.At, w.Deep, w.Level, w.Nx, w.Nz), To = Point(a, face, level, mx, mz), Turn = Math.Atan2(mx, mz) - Math.Atan2(w.Nx, w.Nz) }); }
                    break;
                }
            }
            return made;
        }

        // how the walls of a model stand turned, from 0 to a quarter: as most of its upright faces do
        static double Turned(float[] p)
        {
            double c = 0, s = 0; for (int t = 0; t + 8 < p.Length; t += 9) { double ux = p[t + 3] - p[t], uy = p[t + 4] - p[t + 1], uz = p[t + 5] - p[t + 2], vx = p[t + 6] - p[t], vy = p[t + 7] - p[t + 1], vz = p[t + 8] - p[t + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, flat = Math.Sqrt(x * x + z * z); if (flat < 1e-6 || Math.Abs(y) > .1 * flat) continue; double a = 4 * Math.Atan2(x, z); c += flat * Math.Cos(a); s += flat * Math.Sin(a); }
            return Math.Atan2(s, c) / 4;
        }

        // where a corner of the window comes to stand; a direction: without the places
        public static double[] Set(Copy w, double x, double y, double z, bool way = false)
        {
            double c = Math.Cos(w.Turn), s = Math.Sin(w.Turn); if (!way) { x -= w.From[0]; y -= w.From[1]; z -= w.From[2]; }
            double u = x * c + z * s, v = z * c - x * s; return way ? new[] { u, y, v } : new[] { u + w.To[0], y + w.To[1], v + w.To[2] };
        }

        static double Along(double x, double z, double nx, double nz) => x * nz - z * nx;
        static double[] Point(double a, double o, double y, double nx, double nz) => new[] { a * nz + o * nx, y, o * nz - a * nx };
        // how far out the model reaches at a place of the wall
        static double Hit(float[] wall, double nx, double nz, double a, double y, double from = 2) { double d = SwallowNest.Ray(wall, a * nz + from * nx, y, from * nz - a * nx, -nx, 0, -nz, 1.9); return d < 0 ? double.NaN : from - d; }
        // the triangles that look that way at such a height
        static float[] Facing(float[] p, double nx, double nz, double low, double high)
        {
            var L = new List<float>();
            for (int t = 0; t + 8 < p.Length; t += 9)
            {
                if (Math.Max(p[t + 1], Math.Max(p[t + 4], p[t + 7])) < low || Math.Min(p[t + 1], Math.Min(p[t + 4], p[t + 7])) > high) continue; double ux = p[t + 3] - p[t], uy = p[t + 4] - p[t + 1], uz = p[t + 5] - p[t + 2], vx = p[t + 6] - p[t], vy = p[t + 7] - p[t + 1], vz = p[t + 8] - p[t + 2];
                if ((uy * vz - uz * vy) * nx + (ux * vy - uy * vx) * nz > 0) for (int q = 0; q < 9; q++) L.Add(p[t + q]);
            }
            return L.ToArray();
        }
        // which loose piece of the model each triangle belongs to: those that share a corner
        static int[] Pieces(float[] p)
        {
            int n = p.Length / 9; var up = new int[n]; for (int k = 0; k < n; k++) up[k] = k; int Top(int k) { while (up[k] != k) k = up[k] = up[up[k]]; return k; }
            var first = new Dictionary<(int, int, int), int>(); for (int k = 0; k < p.Length / 3; k++) { var key = ((int)Math.Round(p[k * 3] * 2000), (int)Math.Round(p[k * 3 + 1] * 2000), (int)Math.Round(p[k * 3 + 2] * 2000)); if (first.TryGetValue(key, out int o)) up[Top(k / 3)] = Top(o); else first[key] = k / 3; }
            for (int k = 0; k < n; k++) up[k] = Top(k); return up;
        }
    }
}
