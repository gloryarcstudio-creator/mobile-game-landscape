// Step U796: a coarser copy of a model for when it is small in the picture. Seen from high above, the island's houses, stones and people took a million triangles, most of them smaller than a point of the
// screen. Here the corners that fall into one small cube of space become one corner (in their middle); a triangle that has lost its width goes. What must stay apart in one cube stays apart: other
// colours, faces that look another way, other stuffs of the cladding. They only share their place, so that no gap opens between them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Coarse
    {
        public const int WORTH = 120;                                       // a model with fewer triangles stays as it is
        public static readonly double[] CELLS = { 180, 120, 80, 54, 36, 24, 16, 10, 6, 3.6 };            // so many cubes lie along the model in its copies
        public const double POINTS = 2.2, MOST = 3.4, FINE = .0072, LEAN = 1.45;      // a cube is never larger than this in the picture; on a screen with finer points (so many to the inch times FINE) it may be larger, up to MOST; a phone that is too slow takes LEAN times that
        // step U1071: how large it may be now (Runtime/IslandQuality). A telephone's points are a third as large as a monitor's: what is two of them wide there nobody sees here
        public static double Cube = POINTS;
        public static double Sized(double dpi, bool lean) => (dpi > 0 ? Math.Max(POINTS, Math.Min(MOST, dpi * FINE)) : POINTS) * (lean ? LEAN : 1);
        public const double GAIN = .75;                                     // a copy is kept when it has fewer triangles than this share of the finer one

        public sealed class Copy
        {
            public readonly List<int> From = new List<int>();               // for every corner of the copy: the corner of the model it has its texture from
            public readonly List<float> Pos = new List<float>(), Nor = new List<float>(), Col = new List<float>();
            public readonly List<List<int>> Tri = new List<List<int>>();    // as many parts as the model has
            public readonly Dictionary<int, float> Grown = new Dictionary<int, float>();      // step U1090: corners of a berry that stands for its neighbours too: so many times as large
            public int Triangles { get { int n = 0; foreach (var t in Tri) n += t.Count / 3; return n; } }
        }

        // which copy is fine enough for a model that is so many points long in the picture; -1: none, the model itself
        public static int Level(double points) { int k = -1; while (k + 1 < CELLS.Length && points < CELLS[k + 1] * Cube) k++; return k; }

        // what must not mix besides colours: the stuff of the cladding, and the place in the texture (many models have all their paints in one picture, a patch for each)
        const int MARKS = 1 << 20; public static int Mark(int stuff, double u, double v) => (stuff & 63) | ((int)Math.Floor(u * 32) & 127) << 6 | ((int)Math.Floor(v * 32) & 127) << 13;

        // step U1090: berries, dates and nuts are cards whose four corners lie in one point until the shader draws them apart (Core/Sprigs.Berry). They have no surface here and were all lost in the first copy: a
        // palm shed its dates and a bush its berries as soon as one was twenty steps away. dots: how large such a card is, 0 for every other corner. They stay, and where a cube is larger than they are every
        // second, third… stands for the ones left out and is as large as they were together
        public static int Apart(double cell, double size) => Math.Max(1, (int)Math.Round(cell / (size * 1.2)));
        // pos, nor: three numbers for each corner, col: four; stuff: corners with other numbers stay apart; col, nor and stuff may be null. cell: how large a cube is
        public static Copy Make(float[] pos, float[] nor, float[] col, int[] stuff, IReadOnlyList<int[]> tri, double cell, float[] dots = null)
        {
            int n = pos.Length / 3; double x0 = 1e30, y0 = 1e30, z0 = 1e30; for (int k = 0; k < pos.Length; k += 3) { x0 = Math.Min(x0, pos[k]); y0 = Math.Min(y0, pos[k + 1]); z0 = Math.Min(z0, pos[k + 2]); }
            x0 -= cell * .37; y0 -= cell * .37; z0 -= cell * .37; var c = new Copy(); int dot = -1, dotted = -1; var corner = new Dictionary<int, int>(); var cube = new Dictionary<long, int>(); var kind = new Dictionary<long, int>(); var of = new int[n]; var place = new int[n]; var sum = new List<double>(); var home = new List<int>(); var count = new List<int>();
            for (int k = 0; k < n; k++)
            {
                if (dots != null && dots[k] > 0) { of[k] = place[k] = -1; continue; }
                long at = TerraMath.Apart(((long)((pos[k * 3] - x0) / cell) << 40) | ((long)((pos[k * 3 + 1] - y0) / cell) << 20) | (long)((pos[k * 3 + 2] - z0) / cell));
                if (!cube.TryGetValue(at, out int q)) { cube[at] = q = sum.Count / 4; for (int i = 0; i < 4; i++) sum.Add(0); } sum[q * 4] += pos[k * 3]; sum[q * 4 + 1] += pos[k * 3 + 1]; sum[q * 4 + 2] += pos[k * 3 + 2]; sum[q * 4 + 3]++; place[k] = q;
                long own = q; own = own * 6 + (nor != null ? Side(nor, k) : 0); own = own * 125 + (col != null ? Paint(col, k) : 0); own = own * MARKS + (stuff != null ? stuff[k] & (MARKS - 1) : 0);
                if (!kind.TryGetValue(own, out int g)) { kind[own] = g = c.From.Count; c.From.Add(k); home.Add(q); count.Add(0); for (int i = 0; i < 3; i++) c.Nor.Add(0); for (int i = 0; i < 4; i++) c.Col.Add(0); }
                of[k] = g; count[g]++; if (nor != null) for (int i = 0; i < 3; i++) c.Nor[g * 3 + i] += nor[k * 3 + i]; if (col != null) for (int i = 0; i < 4; i++) c.Col[g * 4 + i] += col[k * 4 + i];
            }
            for (int g = 0; g < c.From.Count; g++)
            {
                int q = home[g] * 4; for (int i = 0; i < 3; i++) c.Pos.Add((float)(sum[q + i] / sum[q + 3])); for (int i = 0; i < 4; i++) c.Col[g * 4 + i] /= count[g];
                double a = c.Nor[g * 3], b = c.Nor[g * 3 + 1], d = c.Nor[g * 3 + 2], l = Math.Sqrt(a * a + b * b + d * d); if (l < 1e-9) { a = 0; b = 1; d = 0; l = 1; } c.Nor[g * 3] = (float)(a / l); c.Nor[g * 3 + 1] = (float)(b / l); c.Nor[g * 3 + 2] = (float)(d / l);
            }
            var had = new HashSet<(int, int, int)>(); foreach (var part in tri)
            {
                var into = new List<int>(); c.Tri.Add(into); had.Clear(); for (int t = 0; t + 2 < part.Length; t += 3)
                {
                    int i = part[t], j = part[t + 1], k = part[t + 2], a = place[i], b = place[j], d = place[k]; if (a < 0) { Dot(i, j, k); continue; } if (a == b || b == d || a == d) continue;
                    while (a > b || a > d) { int h = a; a = b; b = d; d = h; } if (!had.Add((a, b, d))) continue;       // the same way round, the least first: a sheet with two sides keeps both
                    into.Add(of[i]); into.Add(of[j]); into.Add(of[k]);
                }
            }
            return c;

            void Dot(int i, int j, int k)
            {
                int one = Math.Min(i, Math.Min(j, k)); bool first = one != dotted; if (first) { dotted = one; dot++; } int every = Apart(cell, dots[i]); if (dot % every != 0) return; if (first) corner.Clear(); var into = c.Tri[c.Tri.Count - 1];
                foreach (int v in new[] { i, j, k })
                {
                    if (!corner.TryGetValue(v, out int g))
                    {
                        corner[v] = g = c.From.Count; c.From.Add(v); if (every > 1) c.Grown[g] = (float)Math.Min(2, Math.Sqrt(every)); for (int q = 0; q < 3; q++) { c.Pos.Add(pos[v * 3 + q]); c.Nor.Add(nor != null ? nor[v * 3 + q] : q == 1 ? 1 : 0); } for (int q = 0; q < 4; q++) c.Col.Add(col != null ? col[v * 4 + q] : 0);
                    }
                    into.Add(g);
                }
            }
        }
        // where a corner looks: the axis its light leans to most, and which way
        static int Side(float[] nor, int k) { double x = nor[k * 3], y = nor[k * 3 + 1], z = nor[k * 3 + 2], a = Math.Abs(x), b = Math.Abs(y), c = Math.Abs(z); return b >= a && b >= c ? (y >= 0 ? 0 : 1) : a >= c ? (x >= 0 ? 2 : 3) : z >= 0 ? 4 : 5; }
        static int Paint(float[] col, int k) => Step(col[k * 4]) * 25 + Step(col[k * 4 + 1]) * 5 + Step(col[k * 4 + 2]);
        static int Step(double v) => Math.Max(0, Math.Min(4, (int)(Math.Sqrt(Math.Max(0, v)) * 4.999)));      // colours are linear: the eye tells dark ones apart better
    }
}
