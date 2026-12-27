// Step U960: the bush with berries. Each berry was a little double pyramid of one red, and from afar a bush had none at all, so that one did not see which of them were worth a walk. The bush of the groves keeps its shape:
// round berries hang on it in bunches where the old ones were, and one spot for each bunch from afar. The other lands have bushes of their own (Core/LandBushes).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class BerryBush
    {
        public const string FULL = "bush", BARE = "bushEmpty"; public const int BUNCHES = 20;
        const double APART = .085, SIZE = .0235, MIDDLE = .24;                       // between two bunches; a berry; how high the heart of a bush is
        static readonly double[] RED = Evening.Lin(0xd8271f), DARK = Evening.Lin(0x9c1420), LIGHT = Evening.Lin(0xf0563a);

        static bool Berry(MeshData t, int v) => t.twig[v * 3 + 2] < .5f && t.col[v * 3] > .6f && t.col[v * 3 + 1] < .3f;
        static double[] At(float[] p, int v) => new double[] { p[v * 3], p[v * 3 + 1], p[v * 3 + 2] };

        // the ways from the heart of the bush to its berries, those too near to another left out
        public static List<double[]> Ways(MeshData full)
        {
            var ways = new List<double[]>(); var spots = new List<double[]>(); for (int t = 0; t + 2 < full.idx.Length && ways.Count < BUNCHES; t += 3)
            {
                if (!Berry(full, full.idx[t]) || !Berry(full, full.idx[t + 1]) || !Berry(full, full.idx[t + 2])) continue; var p = At(full.pos, full.idx[t]); if (spots.Exists(o => Math.Sqrt((o[0] - p[0]) * (o[0] - p[0]) + (o[1] - p[1]) * (o[1] - p[1]) + (o[2] - p[2]) * (o[2] - p[2])) < APART)) continue;
                spots.Add(p); ways.Add(Sculpt.Unit(new[] { p[0], p[1] - MIDDLE, p[2] }));
            }
            return ways;
        }

        // where a way from the heart leaves the bush
        static double Skin(MeshData t, double[] d)
        {
            double best = 0; for (int k = 0; k + 2 < t.idx.Length; k += 3)
            {
                double[] a = At(t.pos, t.idx[k]), e = Sculpt.Less(At(t.pos, t.idx[k + 1]), a), f = Sculpt.Less(At(t.pos, t.idx[k + 2]), a), p = Rounding.Cross(d, f); double det = Rounding.Dot(e, p); if (Math.Abs(det) < 1e-12) continue; var s = new[] { -a[0], MIDDLE - a[1], -a[2] };
                double u = Rounding.Dot(s, p) / det; if (u < 0 || u > 1) continue; var q = Rounding.Cross(s, e); double v = Rounding.Dot(d, q) / det; if (v < 0 || u + v > 1) continue; best = Math.Max(best, Rounding.Dot(f, q) / det);
            }
            return best;
        }

        // bush: one of the groves' (its own berries are left out); ways: null for a bush that has been picked
        public static MeshData Make(MeshData bush, List<double[]> ways, bool far)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); var twig = new List<float>(); var now = new int[bush.n];
            for (int v = 0; v < bush.n; v++)
            {
                if (Berry(bush, v)) { now[v] = -1; continue; } var c = new double[] { bush.col[v * 3], bush.col[v * 3 + 1], bush.col[v * 3 + 2] };
                now[v] = m.Corner(At(bush.pos, v), At(bush.nor, v), c); for (int q = 0; q < 3; q++) twig.Add(bush.twig[v * 3 + q]);
            }
            for (int t = 0; t + 2 < bush.idx.Length; t += 3) { int a = now[bush.idx[t]], b = now[bush.idx[t + 1]], c = now[bush.idx[t + 2]]; if (a >= 0 && b >= 0 && c >= 0) m.Face(a, b, c); }
            if (ways != null) for (int k = 0; k < ways.Count; k++) Bunch(m, bush, ways[k], k, far);
            int all = m.Count; while (twig.Count < all * 3) twig.Add(0); return new MeshData { name = bush.name, n = all, pos = Floats(pos), nor = Floats(nor), col = Floats(col), twig = twig.ToArray(), own = new float[0], idx = tri.ToArray(), first = new float[0] };
        }
        static float[] Floats(List<double> a) { var r = new float[a.Count]; for (int k = 0; k < r.Length; k++) r[k] = (float)a[k]; return r; }

        static void Bunch(Sculpt m, MeshData bush, double[] d, int k, bool far)
        {
            double r = Skin(bush, d); if (r <= 0) return; var mid = new[] { d[0] * r, MIDDLE + d[1] * r, d[2] * r }; if (mid[1] < .09) return; var skin = Mixed(RED, DARK, Sculpt.Dice(k, 3) * .8);
            if (far) { Ball(m, new[] { mid[0] + d[0] * .008, mid[1] + d[1] * .008, mid[2] + d[2] * .008 }, SIZE * 1.75, skin, d, 4, 1); return; }
            var u = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var v = Rounding.Cross(d, u); int many = 3 + (Sculpt.Dice(k, 7) > .6 ? 1 : 0); for (int q = 0; q < many; q++)
            {
                double a = 2 * Math.PI * q / many + k, off = SIZE * 1.12, s = SIZE * (.86 + .3 * Sculpt.Dice(k, q + 11)), x = Math.Cos(a) * off, y = Math.Sin(a) * off, o = SIZE * (.35 + .4 * Sculpt.Dice(q, k)); Ball(m, new[] { mid[0] + u[0] * x + v[0] * y + d[0] * o, mid[1] + u[1] * x + v[1] * y + d[1] * o, mid[2] + u[2] * x + v[2] * y + d[2] * o }, s, Mixed(skin, LIGHT, Sculpt.Dice(q, k + 5) * .5), d, 6, 2);
            }
        }
        static double[] Mixed(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };

        // a ball of a few faces, lighter on the side that looks outwards and up
        static void Ball(Sculpt m, double[] at, double r, double[] c, double[] way, int sides, int rings)
        {
            int Point(double x, double y, double z) => m.Corner(new[] { at[0] + x * r, at[1] + y * r, at[2] + z * r }, new[] { x, y, z }, c, .78 + .16 * Math.Max(0, y) + .14 * Math.Max(0, x * way[0] + y * way[1] + z * way[2]));
            int top = Point(0, 1, 0), first = m.Count; for (int q = 1; q <= rings; q++) { double v = Math.PI * q / (rings + 1), wide = Math.Sin(v), y = Math.Cos(v); for (int i = 0; i < sides; i++) { double a = 2 * Math.PI * (i + .5 * q) / sides; Point(Math.Cos(a) * wide, y, Math.Sin(a) * wide); } }
            int low = Point(0, -1, 0); for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides; m.Face(top, first + n, first + i); for (int q = 0; q + 1 < rings; q++) { int a = first + q * sides + i, b = first + q * sides + n, e = a + sides, f = b + sides; m.Face(a, b, e); m.Face(b, f, e); } int last = first + (rings - 1) * sides; m.Face(low, last + i, last + n);
            }
        }
    }
}
