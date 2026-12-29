// Step U750: boulders and crags. In the exported models a stone is a stack of three rings with seven corners and a lid, so from above every heap of stones is a heap of heptagons. Here each stone
// of such a model becomes a hewn block with worn edges in the same place and of the same size: what lies inside a dozen planes, their edges rounded (the higher POWER, the sharper). It is darker
// near the ground and where it touches its neighbour, lighter along its edges. What nobody sees (its bottom, what is inside another stone) is left out.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Boulders
    {
        const int FACES = 13;
        const double POWER = 13;
        public sealed class Shape { public readonly List<double> Pos = new List<double>(), Nor = new List<double>(), Shade = new List<double>(); public readonly List<int> Tri = new List<int>(), Of = new List<int>(); }
        sealed class Stone { public double[] Mid, Half, Lo, Hi; public double[][] Face; public double[] Far; public int First; }

        public static bool Is(string key) => key == "cragA" || key == "cragB" || key == "cragC" || key == "rockGroup" || key == "bluff";

        // pos, tri: the exported model; first of every stone in it: Shape.Of says from which corner of pos a new corner comes (for its colour)
        // fine: how often the ball of a big stone is cut (2: 320 triangles, 1: 80)
        public static Shape Make(IList<double> pos, IList<int> tri, int seed, int fine = 2)
        {
            var stones = Split(pos, tri); double most = 0; foreach (var s in stones) most = Math.Max(most, s.Half[0] * s.Half[1] * s.Half[2]); var r = new Shape();
            for (int k = 0; k < stones.Count; k++) Hew(stones[k], seed * 31 + k * 7);
            for (int k = 0; k < stones.Count; k++)
            {
                var s = stones[k]; Ball(s.Half[0] * s.Half[1] * s.Half[2] > .3 * most ? fine : 1, out var dirs, out var faces); int from = r.Pos.Count / 3; var hidden = new bool[dirs.Count]; double height = 2 * s.Half[1];
                for (int v = 0; v < dirs.Count; v++)
                {
                    var d = dirs[v]; double f = Level(s, d, out var g, out double edge); var p = new double[3]; double len = 0; for (int i = 0; i < 3; i++) { p[i] = s.Mid[i] + d[i] / f * s.Half[i]; g[i] /= s.Half[i]; len += g[i] * g[i]; } len = Math.Sqrt(len);
                    double shade = .66 + .34 * Step(.02, .62, (p[1] - s.Mid[1] + s.Half[1]) / height) + .13 * edge;
                    foreach (var o in stones) if (o != s) { double at = Inside(o, p); hidden[v] |= at < .96; shade *= .6 + .4 * Step(.95, 1.4, at); }
                    for (int i = 0; i < 3; i++) { r.Pos.Add(p[i]); r.Nor.Add(g[i] / len); } r.Shade.Add(Math.Max(.34, Math.Min(1.12, shade))); r.Of.Add(s.First);
                }
                for (int t = 0; t < faces.Count; t += 3)
                {
                    int a = faces[t], b = faces[t + 1], c = faces[t + 2]; if (hidden[a] && hidden[b] && hidden[c] || Math.Max(Up(r, from + a), Math.Max(Up(r, from + b), Up(r, from + c))) < -.55) continue;
                    r.Tri.Add(from + a); r.Tri.Add(from + b); r.Tri.Add(from + c);
                }
            }
            return r;
        }

        static double Up(Shape r, int v) => r.Nor[v * 3 + 1];
        static double Step(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }

        // its planes, spread over the ball and shifted a little, one of them its slightly leaning top; then it is stretched to the size of the exported stone
        static void Hew(Stone s, int seed)
        {
            s.Face = new double[FACES][]; s.Far = new double[FACES]; double turn = TerraMath.Hash(seed, 3) * 6.283;
            for (int k = 0; k < FACES; k++)
            {
                double y = 1 - (2 * k + 1.0) / FACES, w = turn + k * 2.39996, q = Math.Sqrt(1 - y * y); var n = new[] { q * Math.Cos(w), y, q * Math.Sin(w) };
                if (k == 0) { n[0] *= .35; n[2] *= .35; } else for (int i = 0; i < 3; i++) n[i] += (TerraMath.Hash(seed + k * 5, 11 + i) - .5) * .5;
                double l = Math.Sqrt(Rounding.Dot(n, n)); for (int i = 0; i < 3; i++) n[i] /= l; s.Face[k] = n; s.Far[k] = k == 0 ? .8 : .78 + .22 * TerraMath.Hash(seed + k * 3, 29);
            }
            double[] lo = { 9, 9, 9 }, hi = { -9, -9, -9 }; Ball(2, out var dirs, out _);
            foreach (var d in dirs) { double f = Level(s, d, out _, out _); for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], d[i] / f); hi[i] = Math.Max(hi[i], d[i] / f); } }
            for (int i = 0; i < 3; i++) { s.Half[i] = (s.Hi[i] - s.Lo[i]) / (hi[i] - lo[i]); s.Mid[i] = s.Lo[i] - lo[i] * s.Half[i]; }
        }

        // 1 on the stone's surface, less inside; g: the way out; edge: 0 in the middle of a face, 1 on an edge
        static double Level(Stone s, double[] d, out double[] g, out double edge)
        {
            double sum = 0, top = 0; g = new double[3];
            for (int k = 0; k < FACES; k++) { double a = Rounding.Dot(d, s.Face[k]) / s.Far[k]; if (a <= 0) continue; double q = Math.Pow(a, POWER - 1); sum += q * a; top = Math.Max(top, q * a); for (int i = 0; i < 3; i++) g[i] += q * s.Face[k][i] / s.Far[k]; }
            edge = Math.Max(0, Math.Min(1, (1 - top / sum) / .5)); return Math.Pow(sum, 1 / POWER);
        }

        static double Inside(Stone s, double[] p) { var d = new double[3]; for (int i = 0; i < 3; i++) d[i] = (p[i] - s.Mid[i]) / s.Half[i]; return Rounding.Dot(d, d) > 4 ? 2 : Level(s, d, out _, out _); }

        static List<Stone> Split(IList<double> pos, IList<int> tri)
        {
            int n = pos.Count / 3; var up = new int[n]; var seen = new Dictionary<(long, long, long), int>(); for (int k = 0; k < n; k++) { var q = ((long)Math.Round(pos[k * 3] * 5000), (long)Math.Round(pos[k * 3 + 1] * 5000), (long)Math.Round(pos[k * 3 + 2] * 5000)); if (seen.TryGetValue(q, out int o)) up[k] = o; else { seen[q] = k; up[k] = k; } }
            int Top(int k) { while (up[k] != k) k = up[k] = up[up[k]]; return k; }
            for (int t = 0; t < tri.Count; t += 3) { int a = Top(tri[t]); up[Top(tri[t + 1])] = a; a = Top(a); up[Top(tri[t + 2])] = a; }
            var by = new Dictionary<int, Stone>(); var r = new List<Stone>();
            foreach (int v in tri)
            {
                int k = Top(v); if (!by.TryGetValue(k, out var s)) { by[k] = s = new Stone { Mid = new double[3], Half = new double[3], Lo = new double[] { 1e9, 1e9, 1e9 }, Hi = new double[] { -1e9, -1e9, -1e9 }, First = v }; r.Add(s); }
                for (int i = 0; i < 3; i++) { s.Lo[i] = Math.Min(s.Lo[i], pos[v * 3 + i]); s.Hi[i] = Math.Max(s.Hi[i], pos[v * 3 + i]); }
            }
            return r;
        }

        // a ball of triangles: an icosahedron cut `times` times; its triangles look out (cross of their sides)
        static readonly List<double[]>[] DIRS = new List<double[]>[4]; static readonly List<int>[] TRIS = new List<int>[4];
        internal static void Ball(int times, out List<double[]> dirs, out List<int> tri)
        {
            lock (DIRS) if (DIRS[times] != null) { dirs = DIRS[times]; tri = TRIS[times]; return; }      // models are made by several threads at once
            double g = (1 + Math.Sqrt(5)) / 2; var d = new List<double[]>(); foreach (var p in new[] { new[] { -1, g, 0 }, new[] { 1, g, 0 }, new[] { -1, -g, 0 }, new[] { 1, -g, 0 }, new[] { 0, -1, g }, new[] { 0, 1, g }, new[] { 0, -1, -g }, new[] { 0, 1, -g }, new[] { g, 0, -1 }, new[] { g, 0, 1 }, new[] { -g, 0, -1 }, new[] { -g, 0, 1 } }) d.Add(Unit(p));
            var t = new List<int> { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
            for (int k = 0; k < times; k++)
            {
                var half = new Dictionary<(int, int), int>(); var n = new List<int>();
                int Mid(int a, int b) { var q = a < b ? (a, b) : (b, a); if (!half.TryGetValue(q, out int m)) { half[q] = m = d.Count; d.Add(Unit(new[] { d[a][0] + d[b][0], d[a][1] + d[b][1], d[a][2] + d[b][2] })); } return m; }
                for (int q = 0; q < t.Count; q += 3) { int a = t[q], b = t[q + 1], c = t[q + 2], ab = Mid(a, b), bc = Mid(b, c), ca = Mid(c, a); n.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca }); }
                t = n;
            }
            lock (DIRS) { DIRS[times] = dirs = d; TRIS[times] = tri = t; }
        }

        static double[] Unit(double[] p) { double l = Math.Sqrt(Rounding.Dot(p, p)); return new[] { p[0] / l, p[1] / l, p[2] / l }; }
    }
}
