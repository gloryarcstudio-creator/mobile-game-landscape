// Step U751: antlers. On the page a deer carries crossed sticks, a moose a board with pegs. Here every stick is a beam that is thick at its root, bends a little and runs into a point, and the moose has
// palms: a hollow blade with fingers along its edge. In the same place and as large.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Antlers
    {
        public static bool Is(string type) => type == "deer_antlers" || type == "der_ant" || Palmed(type);
        static bool Palmed(string type) => type == "swim_moose_antlers" || type == "rs_elk_ant";

        public static bool Shape(string type, float[] p, IReadOnlyList<float> c, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); var parts = Sculpt.Split(p, c); if (Palmed(type)) { foreach (int side in new[] { -1, 1 }) Palm(m, side, parts[0].Col); return true; }
            // where they grow from: the lowest point over the head
            double low = 1e9; foreach (var q in parts) low = Math.Min(low, q.Lo[1]);
            foreach (var q in parts)
            {
                double[] o = new double[3], a = new double[3], b = new double[3], e = new double[3]; var own = new float[108]; if (q.Faces != 12) return false; for (int k = 0; k < 36; k++) for (int i = 0; i < 3; i++) own[k * 3 + i] = p[q.At[k] * 3 + i]; if (!Rounding.Box(own, 0, o, a, b, e)) return false;
                double[][] x = { a, b, e }; Array.Sort(x, (u, v) => Rounding.Dot(u, u).CompareTo(Rounding.Dot(v, v))); double[] l = x[2]; double thick = Math.Sqrt(Rounding.Dot(x[1], x[1])), len = Math.Sqrt(Rounding.Dot(l, l)); double At(double s) => Math.Abs(o[0] + l[0] * s) * .6 + (o[1] + l[1] * s - low) + Math.Abs(o[2] + l[2] * s) * .1; double way = At(-1) < At(1) ? 1 : -1;
                double[] bow = Rounding.Cross(l, new double[] { 0, 0, 1 }); double bl = Math.Sqrt(Rounding.Dot(bow, bow)); double lean = bl < 1e-6 ? 0 : (o[0] * bow[0] > 0 ? 1 : -1) * .16 * len / bl; var at = new List<double[]>(); var wide = new List<double>(); bool stem = At(-way) < .05 + thick * 2;
                for (int k = 0; k <= 5; k++) { double t = k / 5.0, s = way * (2 * t - 1) * (k == 0 ? 1.04 : 1.12), h = lean * (4 * t * (1 - t)); at.Add(new[] { o[0] + l[0] * s + bow[0] * h, o[1] + l[1] * s + bow[1] * h, o[2] + l[2] * s + bow[2] * h }); wide.Add(thick * (stem ? 1.35 - .5 * t : 1.05 - .75 * t * t)); }
                m.Stick(at, wide, q.Col, t => .74 + .36 * t);
            }
            return tri.Count > 0;
        }

        // one palm of the moose: the beam out of the head, the blade, six fingers
        static void Palm(Sculpt m, int side, double[] c)
        {
            double[] V(double x, double y, double z) => new[] { x * side, y, z }; m.Stick(new List<double[]> { V(.022, .112, .098), V(.05, .122, .098), V(.08, .134, .1), V(.115, .147, .101) }, new[] { .0125, .0115, .0115, .012 }, c, t => .72 + .2 * t);
            const int LONG = 7, WIDE = 6; const double THICK = .0052; int from = m.Count, first = m.Tri.Count;
            for (int face = 0; face < 2; face++)
                for (int u = 0; u <= LONG; u++)
                    for (int v = 0; v <= WIDE; v++)
                    {
                        var (q, n) = Blade((double)u / LONG, 2.0 * v / WIDE - 1); double rim = u == LONG || v == 0 || v == WIDE || u == 0 ? .35 : 1, s = face == 0 ? THICK : -THICK; m.Corner(V(q[0] + n[0] * s * rim, q[1] + n[1] * s * rim, q[2] + n[2] * s * rim), V(face == 0 ? n[0] : -n[0], face == 0 ? n[1] : -n[1], face == 0 ? n[2] : -n[2]), c, .82 + .26 * u / LONG);
                    }
            int N = (LONG + 1) * (WIDE + 1); int At(int face, int u, int v) => from + face * N + u * (WIDE + 1) + v;
            for (int face = 0; face < 2; face++) for (int u = 0; u < LONG; u++) for (int v = 0; v < WIDE; v++) { m.Face(At(face, u, v), At(face, u + 1, v), At(face, u + 1, v + 1)); m.Face(At(face, u, v), At(face, u + 1, v + 1), At(face, u, v + 1)); }
            foreach (var (u, v, len) in new[] { (.42, -1.0, .042), (.72, -.98, .052), (.96, -.72, .056), (1.0, -.16, .058), (1.0, .38, .056), (.86, .94, .054), (.5, 1.0, .046) })
            {
                var (q, _) = Blade(u, v * .9); double ox = .5 + .5 * u, oz = v; double[] d = Sculpt.Unit(new[] { ox * .55, .85, oz * .62 }); m.Stick(new List<double[]> { V(q[0], q[1], q[2]), V(q[0] + d[0] * len * .5 + .002, q[1] + d[1] * len * .42, q[2] + d[2] * len * .55), V(q[0] + d[0] * len * .85, q[1] + d[1] * len, q[2] + d[2] * len * .8) }, new[] { .0088, .0068, .0022 }, c, t => .95 + .22 * t, 5);
            }
        }

        // a point of the blade (u: out from the beam, v: from its back edge to its front edge) and the way up there
        static (double[], double[]) Blade(double u, double v)
        {
            double[] P(double a, double b) { double w = .013 + .05 * Math.Sin(Math.Min(1, a * 1.25) * Math.PI / 2) * (1 - .22 * a * a), r = 1 - .16 * b * b; return new[] { .1 + .108 * a * r, .143 + .036 * a + .03 * b * b * a + .012 * a * a, .1 + w * b }; }
            var o = P(u, v); double[] n = Rounding.Cross(Sculpt.Less(P(u, v + .01), P(u, v - .01)), Sculpt.Less(P(u + .01, v), P(u - .01, v))); if (n[1] < 0) for (int i = 0; i < 3; i++) n[i] = -n[i]; return (o, Sculpt.Unit(n));
        }
    }
}
