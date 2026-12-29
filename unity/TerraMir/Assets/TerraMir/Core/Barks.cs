// Step U1006: trunks. The wood of every tree was two tubes of nine flat sides, one stuck on the other with a gap between them, and three sticks. On a walk, two steps from it, it looked like sawn planks. Now it is
// one trunk that bends along the same line, as thick as before, with roots that spread over the ground and boughs that grow out of it into the crown, and it wears bark: a picture made here, of plates with furrows
// between them, laid round the trunk and along every bough. The crowns stay as they are (from close by Sprigs.Crown, step U1019). The picture is as light as the plain brown on the whole, so from afar nothing changes.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static class Barks
    {
        public const int WIDE = 128, HIGH = 256; public const float CARD = 6;      // the third number beside the place in the picture, by which Foliage.shader knows wood
        public const double ROUND = .20, LONG = .40;                               // about so much of a trunk one picture covers, across and along

        // whether a corner of this colour (linear) is wood: browns, neither leaves nor berries nor blossoms
        public static bool Wood(double r, double g, double b) => r > .10 && r < .62 && g > r * .40 && g < r * .76 && b > g * .18 && b < g * .72;

        // the tubes of the exported tree: the middle of both ends and how thick they are there
        public struct Tube { public double[] Low, High; public double Thick, Thin; public double[] Col; }
        static List<Tube> Tubes(MeshData d, bool[] wood)
        {
            var p = new List<float>(); var c = new List<float>(); for (int t = 0; t < d.idx.Length; t += 3) if (wood[t / 3]) for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { p.Add(d.pos[d.idx[t + i] * 3 + j]); c.Add(d.col[d.idx[t + i] * 3 + j]); }
            var r = new List<Tube>(); foreach (var q in Sculpt.Split(p, c))
            {
                double half = q.Mid(1); (double[], double) End(Func<double, bool> there)
                {
                    var at = q.At.Where(k => there(p[k * 3 + 1])).Select(k => (p[k * 3], p[k * 3 + 1], p[k * 3 + 2])).Distinct().ToList(); var m = new double[] { at.Average(v => v.Item1), at.Average(v => v.Item2), at.Average(v => v.Item3) };
                    return (m, at.Max(v => Math.Sqrt((v.Item1 - m[0]) * (v.Item1 - m[0]) + (v.Item2 - m[1]) * (v.Item2 - m[1]) + (v.Item3 - m[2]) * (v.Item3 - m[2]))));
                }
                var (low, thick) = End(y => y < half); var (high, thin) = End(y => y >= half); r.Add(new Tube { Low = low, High = high, Thick = thick, Thin = thin, Col = q.Col });
            }
            return r;
        }

        // the tree with this wood in place of its own; the tree itself when its wood is not made of a trunk in two pieces and boughs
        public static MeshData Wear(MeshData d, bool far)
        {
            int n = d.n; if (d.twig == null || d.twig.Length != n * 3 || d.col == null || d.col.Length != n * 3 || d.nor == null || d.nor.Length != n * 3) return d;
            var wood = new bool[d.idx.Length / 3]; for (int t = 0; t < wood.Length; t++) { wood[t] = true; for (int i = 0; i < 3; i++) { int k = d.idx[t * 3 + i]; if (d.twig[k * 3 + 2] > .5f || !Wood(d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2])) wood[t] = false; } }
            if (Array.IndexOf(wood, true) < 0) return d; var all = Tubes(d, wood); var trunk = all.Where(q => q.Thick > .05).OrderBy(q => q.Low[1]).ToList(); var boughs = all.Where(q => q.Thick <= .05).ToList(); if (trunk.Count != 2 || boughs.Count > 6) return d;

            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var uv = new List<double>(); var tri = new List<int>(); double[] foot = trunk[0].Low, fork = trunk[1].Low, top = trunk[1].High, brown = trunk[0].Col;
            double[] Line(double t) => Bend(new[] { foot[0], foot[1] - .05, foot[2] }, fork, top, t); double Thick(double t) => t < .5 ? trunk[0].Thick + (trunk[1].Thick - trunk[0].Thick) * t * 2 : trunk[1].Thick + (trunk[1].Thin - trunk[1].Thick) * (t * 2 - 1);
            double phase = Sculpt.Dice(n, 1006) * 6.28; double Spread(double t, double w) { double k = Math.Max(0, 1 - t / .22), knot = .035 * Math.Sin(w * 2 + t * 9 + phase) + .03 * Math.Sin(w * 3 - t * 13); return Thick(t) * (1 + (far ? 0 : knot) + k * k * (.25 + (far ? .35 : .95 * Math.Pow(.5 + .5 * Math.Cos(w * 5 + phase + .5 * Math.Sin(w * 2 + phase)), 1.5)))); }
            Round(pos, nor, col, uv, tri, far ? 5 : 12, far ? 6 : 15, t => Line(far ? t : Math.Pow(t, 1.25)), (t, w) => Spread(far ? t : Math.Pow(t, 1.25), w), brown, t => .74 + .34 * Math.Min(1, t * 2.2), 0);
            int one = 1; foreach (var b in boughs)
            {
                var from = Line(.44 + .03 * one); double dx = b.High[0] - from[0], dy = b.High[1] - from[1], dz = b.High[2] - from[2]; var over = new[] { from[0] + dx * .62, from[1] + dy * .36, from[2] + dz * .62 };
                double[] Way(double t) { double q = 1 - t; return new[] { q * q * from[0] + 2 * q * t * over[0] + t * t * b.High[0], q * q * from[1] + 2 * q * t * over[1] + t * t * b.High[1], q * q * from[2] + 2 * q * t * over[2] + t * t * b.High[2] }; }
                Round(pos, nor, col, uv, tri, far ? 2 : 6, far ? 4 : 8, Way, (t, w) => (b.Thick + (b.Thin - b.Thick) * t) * (1 + .75 * Math.Max(0, 1 - t / .3)), brown, t => 1.02, one++);
            }

            // what is not wood, as it was, and then the wood
            var at = new int[n]; Array.Fill(at, -1); int q0 = 0, rest = 0; for (int t = 0; t < wood.Length; t++) if (!wood[t]) { rest += 3; for (int i = 0; i < 3; i++) if (at[d.idx[t * 3 + i]] < 0) at[d.idx[t * 3 + i]] = q0++; } int m = pos.Count / 3, all1 = q0 + m;
            var r = new MeshData { name = d.name, count = d.count, n = all1, pos = new float[all1 * 3], nor = new float[all1 * 3], col = new float[all1 * 3], twig = new float[all1 * 3], idx = new int[rest + tri.Count] };
            for (int k = 0; k < n; k++) if (at[k] >= 0) for (int i = 0; i < 3; i++) { int s = k * 3 + i, w = at[k] * 3 + i; r.pos[w] = d.pos[s]; r.nor[w] = d.nor[s]; r.col[w] = d.col[s]; r.twig[w] = d.twig[s]; } int z = 0; for (int t = 0; t < wood.Length; t++) if (!wood[t]) for (int i = 0; i < 3; i++) r.idx[z++] = at[d.idx[t * 3 + i]];
            for (int k = 0; k < m * 3; k++) { r.pos[q0 * 3 + k] = (float)pos[k]; r.nor[q0 * 3 + k] = (float)nor[k]; r.col[q0 * 3 + k] = (float)col[k]; } for (int k = 0; k < m; k++) { r.twig[(q0 + k) * 3] = (float)uv[k * 2]; r.twig[(q0 + k) * 3 + 1] = (float)uv[k * 2 + 1]; r.twig[(q0 + k) * 3 + 2] = CARD; } foreach (int k in tri) r.idx[z++] = q0 + k; return r;
        }

        // step U1007: the wood of a tree beside a house or in a decoration, for a model that is drawn with the tiles of Core/Cladding: on[k] says which corner it is and where it lies on the picture of bark
        public sealed class Coat { public readonly List<int> At = new List<int>(); public readonly List<double> U = new List<double>(), V = new List<double>(); public readonly List<bool> Pale = new List<bool>(); public void Add(int at, double u, double v, bool pale = false) { At.Add(at); U.Add(u); V.Add(v); Pale.Add(pale); } public void Finer(int from, double by) { for (int k = from; k < At.Count; k++) { U[k] *= by; V[k] *= by; } } }
        public static bool Birch(double[] c) => c[0] > .6 && c[1] > .6 && c[2] > .5;
        internal static void Coated(Sculpt m, Coat coat, int rings, int sides, Func<double, double[]> line, Func<double, double, double> thick, double[] col, Func<double, double> light, int one)
        {
            int from = m.Count; var uv = new List<double>(); Round(m.Pos, m.Nor, m.Col, uv, m.Tri, rings, sides, line, thick, col, light, one); if (coat != null) for (int k = 0; k < uv.Count / 2; k++) coat.Add(from + k, uv[k * 2], uv[k * 2 + 1], Birch(col));
        }
        // a trunk along a line through these three points, with roots; how thick it is at each of them
        internal static void Trunk(Sculpt m, Coat coat, double[] foot, double[] mid, double[] top, double[] wide, double[] col, int seed, double roots = 1)
        {
            double phase = Sculpt.Dice(seed, 1007) * 6.28; double Thick(double t) => t < .5 ? wide[0] + (wide[1] - wide[0]) * t * 2 : wide[1] + (wide[2] - wide[1]) * (t * 2 - 1);
            Coated(m, coat, 11, 11, t => Bend(foot, mid, top, Math.Pow(t, 1.3)), (t0, w) =>
            {
                double t = Math.Pow(t0, 1.3), k = Math.Max(0, 1 - t / .20), knot = .04 * Math.Sin(w * 2 + t * 9 + phase) + .03 * Math.Sin(w * 3 - t * 13); return Thick(t) * (1 + knot + roots * k * k * (.22 + 1.05 * Math.Pow(.5 + .5 * Math.Cos(w * 5 + phase + .5 * Math.Sin(w * 2 + phase)), 1.5)));
            }, col, t => .74 + .30 * Math.Min(1, t * 2.4), seed);
        }
        // a bough that grows out of a trunk: from a place within it, over a second one, to its end
        internal static void Bough(Sculpt m, Coat coat, double[] from, double[] over, double[] to, double thick, double thin, double[] col, int seed) =>
            Coated(m, coat, 6, 7, t => { double q = 1 - t; var p = new double[3]; for (int i = 0; i < 3; i++) p[i] = q * q * from[i] + 2 * q * t * over[i] + t * t * to[i]; return p; }, (t, w) => (thick + (thin - thick) * t) * (1 + .6 * Math.Max(0, 1 - t / .3)), col, t => .98, seed);

        // the curve through a, b (in the middle) and c
        static double[] Bend(double[] a, double[] b, double[] c, double t) { var r = new double[3]; for (int i = 0; i < 3; i++) { double over = 2 * b[i] - .5 * (a[i] + c[i]), q = 1 - t; r[i] = q * q * a[i] + 2 * q * t * over + t * t * c[i]; } return r; }

        // a tube round a line, with a seam where the picture begins again
        static void Round(List<double> pos, List<double> nor, List<double> col, List<double> uv, List<int> tri, int rings, int sides, Func<double, double[]> line, Func<double, double, double> thick, double[] brown, Func<double, double> light, int one)
        {
            int from = pos.Count / 3, wide = sides + 1; double round = 0, along = 0; for (int k = 0; k < 8; k++) round += thick(.4, k * Math.PI / 4) / 8; int times = Math.Max(1, (int)Math.Round(2 * Math.PI * round / ROUND)); double shift = Sculpt.Dice(one, 1007); double[] side = null, last = null;
            for (int r = 0; r <= rings; r++)
            {
                double t = (double)r / rings; var o = line(t); var way = Sculpt.Unit(Sculpt.Less(line(Math.Min(1, t + .02)), line(Math.Max(0, t - .02)))); if (last != null) along += Math.Sqrt(Rounding.Dot(Sculpt.Less(o, last), Sculpt.Less(o, last))); last = o;
                side ??= Rounding.Cross(way, Math.Abs(way[2]) < .8 ? new double[] { 0, 0, 1 } : new double[] { 1, 0, 0 }); double lean = Rounding.Dot(side, way); side = Sculpt.Unit(new[] { side[0] - way[0] * lean, side[1] - way[1] * lean, side[2] - way[2] * lean }); var over = Rounding.Cross(side, way);      // it does not twist along the line
                for (int k = 0; k <= sides; k++) { double w = 2 * Math.PI * (k % sides) / sides, c = Math.Cos(w), s = Math.Sin(w), a = thick(t, w); for (int i = 0; i < 3; i++) { pos.Add(o[i] + (side[i] * c + over[i] * s) * a); nor.Add(0); col.Add(Math.Min(1, brown[i] * light(t))); } uv.Add((double)k / sides * times + shift); uv.Add(along / LONG + shift); }
            }
            for (int r = 0; r < rings; r++) for (int k = 0; k < sides; k++) { int a = from + r * wide + k; Side(a, a + wide, a + 1); Side(a + 1, a + wide, a + wide + 1); }
            void Side(int a, int b, int c)
            {
                tri.Add(a); tri.Add(b); tri.Add(c); double[] P(int k) => new[] { pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2] }; var f = Rounding.Cross(Sculpt.Less(P(b), P(a)), Sculpt.Less(P(c), P(a))); foreach (int k in new[] { a, b, c }) for (int i = 0; i < 3; i++) nor[k * 3 + i] += f[i];
            }
            for (int r = 0; r <= rings; r++) { int a = from + r * wide, b = a + sides; for (int i = 0; i < 3; i++) nor[a * 3 + i] = nor[b * 3 + i] = nor[a * 3 + i] + nor[b * 3 + i]; } for (int k = from; k < pos.Count / 3; k++) { var v = Sculpt.Unit(new[] { nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2] }); for (int i = 0; i < 3; i++) nor[k * 3 + i] = v[i]; }
        }

        // plates of bark: rows from below, 4 bytes a point, half as light as white on the whole; it goes on over its edges
        const int ACROSS = 5, ALONG = 3; static double Wrap(double d, double by) => d - by * Math.Round(d / by);
        static double High(double x, double y)
        {
            double one = 9, two = 9; int own = 0, ci = (int)Math.Floor(x * ACROSS), cj = (int)Math.Floor(y * ALONG); for (int i = -2; i <= 2; i++) for (int j = -1; j <= 1; j++)
            {
                int a = ((ci + i) % ACROSS + ACROSS) % ACROSS, b = ((cj + j) % ALONG + ALONG) % ALONG, id = a * 7 + b * 31; double dx = Wrap(x * ACROSS - (a + .5 + (b % 2) * .5 + .62 * (Sculpt.Dice(id, 1) - .5)), ACROSS), dy = Wrap(y * ALONG - (b + .5 + .7 * (Sculpt.Dice(id, 2) - .5)), ALONG), d = Math.Sqrt(dx * dx + dy * dy * 1.3);
                if (d < one) { two = one; one = d; own = id; } else if (d < two) two = d;
            }
            double edge = two - one, plate = Math.Min(1, edge / .26); plate = plate * plate * (3 - 2 * plate); return plate * (.86 + .14 * Sculpt.Dice(own, 3)) + .10 * Math.Sin((x * 14 + .22 * Math.Sin(y * 2 * Math.PI * 2) + Sculpt.Dice(own, 4)) * 2 * Math.PI) * plate;
        }
        public static byte[] Picture()
        {
            var h = new double[WIDE * HIGH]; for (int y = 0; y < HIGH; y++) for (int x = 0; x < WIDE; x++) { double u = (x + .5) / WIDE, v = (y + .5) / HIGH; h[y * WIDE + x] = High(u + .012 * Math.Sin(v * 2 * Math.PI * 3), v + .010 * Math.Sin(u * 2 * Math.PI * 4)); }
            var light = new double[h.Length]; double sum = 0; for (int y = 0; y < HIGH; y++) for (int x = 0; x < WIDE; x++) { double here = h[y * WIDE + x], left = h[y * WIDE + (x + WIDE - 1) % WIDE], right = h[y * WIDE + (x + 1) % WIDE], below = h[(y + HIGH - 1) % HIGH * WIDE + x], above = h[(y + 1) % HIGH * WIDE + x]; sum += light[y * WIDE + x] = .30 + .36 * here + .55 * (right - left) * .5 + .55 * (below - above) * .5; }
            double k = .5 / (sum / h.Length); var r = new byte[h.Length * 4]; for (int i = 0; i < h.Length; i++) { byte b = (byte)Math.Max(0, Math.Min(255, Math.Round(light[i] * k * 255))); r[i * 4] = r[i * 4 + 1] = r[i * 4 + 2] = b; r[i * 4 + 3] = 255; } return r;
        }
    }
}
