// Step U751: what the models made here in place of exported ones have in common (Core/Crowns, Dugouts, Antlers): their corners with light and colour, triangles that look where their light looks,
// a stick that bends and gets thinner, and the way an exported model falls into its parts.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Sculpt
    {
        public readonly List<double> Pos, Nor, Col; public readonly List<int> Tri;
        public Sculpt(List<double> pos, List<double> nor, List<double> col, List<int> tri) { Pos = pos; Nor = nor; Col = col; Tri = tri; }
        public int Count => Pos.Count / 3;

        public int Corner(double[] p, double[] n, double[] c, double light = 1)
        {
            double l = Math.Sqrt(Rounding.Dot(n, n)); if (l < 1e-12) { n = new double[] { 0, 1, 0 }; l = 1; } for (int i = 0; i < 3; i++) { Pos.Add(p[i]); Nor.Add(n[i] / l); Col.Add(Math.Max(0, Math.Min(1, c[i] * light))); } return Count - 1;
        }

        // a triangle that looks where the light of its corners looks
        public void Face(int a, int b, int c)
        {
            double[] u = Way(a, b), v = Way(a, c), g = Rounding.Cross(u, v); double dot = 0; for (int i = 0; i < 3; i++) dot += g[i] * (Nor[a * 3 + i] + Nor[b * 3 + i] + Nor[c * 3 + i]); if (Rounding.Dot(g, g) < 1e-22) return;
            Tri.Add(a); if (dot >= 0) { Tri.Add(b); Tri.Add(c); } else { Tri.Add(c); Tri.Add(b); }
        }
        double[] Way(int a, int b) => new[] { Pos[b * 3] - Pos[a * 3], Pos[b * 3 + 1] - Pos[a * 3 + 1], Pos[b * 3 + 2] - Pos[a * 3 + 2] };

        // the light of the corners from `from` on by the faces between them
        public void Light(int from, int firstTri)
        {
            var sum = new double[(Count - from) * 3]; for (int t = firstTri; t < Tri.Count; t += 3) { double[] g = Rounding.Cross(Way(Tri[t], Tri[t + 1]), Way(Tri[t], Tri[t + 2])); for (int k = 0; k < 3; k++) for (int i = 0; i < 3; i++) sum[(Tri[t + k] - from) * 3 + i] += g[i]; }
            for (int k = 0; k < sum.Length; k += 3) { double l = Math.Sqrt(sum[k] * sum[k] + sum[k + 1] * sum[k + 1] + sum[k + 2] * sum[k + 2]); if (l > 1e-12) for (int i = 0; i < 3; i++) Nor[from * 3 + k + i] = sum[k + i] / l; }
        }

        // a bent stick through these points, so thick and so light at each; its ends are closed
        public void Stick(IList<double[]> at, IList<double> wide, double[] col, Func<double, double> light, int sides = 6)
        {
            int n = at.Count; double[] side = null; int from = Count;
            for (int k = 0; k < n; k++)
            {
                var d = Unit(Less(at[Math.Min(n - 1, k + 1)], at[Math.Max(0, k - 1)])); if (side == null) side = Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); else { double q = Rounding.Dot(side, d); side = Unit(new[] { side[0] - d[0] * q, side[1] - d[1] * q, side[2] - d[2] * q }); }
                var up = Rounding.Cross(d, side); for (int s = 0; s < sides; s++) { double w = 2 * Math.PI * s / sides, c = Math.Cos(w), z = Math.Sin(w); var g = new[] { side[0] * c + up[0] * z, side[1] * c + up[1] * z, side[2] * c + up[2] * z }; Corner(new[] { at[k][0] + g[0] * wide[k], at[k][1] + g[1] * wide[k], at[k][2] + g[2] * wide[k] }, g, col, light((double)k / (n - 1))); }
                if (k > 0) for (int s = 0; s < sides; s++) { int a = from + (k - 1) * sides + s, b = from + (k - 1) * sides + (s + 1) % sides; Face(a, b, a + sides); Face(b, b + sides, a + sides); }
            }
            for (int e = 0; e < 2; e++) { int k = e == 0 ? 0 : n - 1; var d = Unit(Less(at[k], at[e == 0 ? 1 : n - 2])); int tip = Corner(new[] { at[k][0] + d[0] * wide[k] * .8, at[k][1] + d[1] * wide[k] * .8, at[k][2] + d[2] * wide[k] * .8 }, d, col, light(e)); for (int s = 0; s < sides; s++) Face(from + k * sides + s, from + k * sides + (s + 1) % sides, tip); }
            Planks.Stick(this, from, at, wide, col, sides);      // step U1023
        }

        public static double[] Less(double[] a, double[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] };
        public static double[] Unit(double[] v) { double l = Math.Sqrt(Rounding.Dot(v, v)); return l < 1e-12 ? new double[] { 0, 1, 0 } : new[] { v[0] / l, v[1] / l, v[2] / l }; }
        public static double Dice(double a, double b) { double s = Math.Sin(a * 12.9898 + b * 78.233) * 43758.5453; return s - Math.Floor(s); }

        public sealed class Part { public readonly List<int> At = new List<int>(); public readonly double[] Lo = { 1e9, 1e9, 1e9 }, Hi = { -1e9, -1e9, -1e9 }, Col = new double[3]; public double Mid(int i) => (Lo[i] + Hi[i]) / 2; public double Half(int i) => (Hi[i] - Lo[i]) / 2; public int Faces => At.Count / 3; }

        // the parts of an exported model (three corners of its own for every triangle), in the order in which they begin
        public static List<Part> Split(IReadOnlyList<float> p, IReadOnlyList<float> c)
        {
            int n = p.Count / 3; n -= n % 3; var up = new int[n]; var seen = new Dictionary<(int, int, int), int>(); for (int k = 0; k < n; k++) { var q = ((int)Math.Round(p[k * 3] * 8000.0), (int)Math.Round(p[k * 3 + 1] * 8000.0), (int)Math.Round(p[k * 3 + 2] * 8000.0)); if (seen.TryGetValue(q, out int o)) up[k] = o; else { seen[q] = k; up[k] = k; } }
            int Top(int k) { while (up[k] != k) k = up[k] = up[up[k]]; return k; } for (int t = 0; t < n; t += 3) for (int k = 1; k < 3; k++) { int a = Top(t), b = Top(t + k); if (a != b) up[Math.Max(a, b)] = Math.Min(a, b); }
            var by = new Dictionary<int, Part>(); var r = new List<Part>(); for (int k = 0; k < n; k++) { int t = Top(k); if (!by.TryGetValue(t, out var q)) { by[t] = q = new Part(); r.Add(q); } q.At.Add(k); for (int i = 0; i < 3; i++) { q.Lo[i] = Math.Min(q.Lo[i], p[k * 3 + i]); q.Hi[i] = Math.Max(q.Hi[i], p[k * 3 + i]); q.Col[i] += c[k * 3 + i]; } }
            foreach (var q in r) for (int i = 0; i < 3; i++) q.Col[i] /= q.At.Count; return r;
        }
    }
}
