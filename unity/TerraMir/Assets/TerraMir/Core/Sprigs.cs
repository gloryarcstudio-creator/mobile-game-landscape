// Step U1018: leaves and berries of the bushes. A leaf of the bushes was a folded piece of paper and a berry a ball of a few faces: on a walk one stood before red nuts on green origami. Now the leaves are sprigs, cards with a
// picture of nine leaves on their twig (it lies above the blossom and the leaf of Core/Corollas, in the same picture), and a berry is one card that turns to the camera and on which Shaders/Foliage draws a round shining ball.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Sprigs
    {
        // the third number beside the place in the picture: a sprig is a card of Core/Corollas; a berry's is BERRY, or LONG for one longer than wide, and its size, which is below 1
        public const float BERRY = 9, LONG = 10; public const double TALL = 1.6;
        const double INSET = .012;
        // where a card's corner lies in the picture: across from -1 to 1, along from where it is broken off 0 to its last leaf's tip 1
        public static void Place(double x, double t, out double u, out double v) { u = INSET + t * (1 - 2 * INSET); v = .75 + x * (.25 - INSET); }

        // the berries of a bush: which corners, which corner of the card each is, and the number
        public sealed class Fruit
        {
            public readonly List<int> At = new List<int>(); public readonly List<float> Card = new List<float>();
            // into the places beside the picture, three numbers a corner
            public void Into(float[] twig) { for (int k = 0; k < At.Count; k++) for (int q = 0; q < 3; q++) twig[At[k] * 3 + q] = Card[k * 3 + q]; }
        }

        // all four corners lie in the middle of the berry: the shader draws them apart. o: which side of the bush it is on
        internal static void Berry(Sculpt m, Fruit fruit, double[] at, double r, bool tall, double[] o, double[] c)
        {
            int a = m.Count; for (int k = 0; k < 4; k++) { fruit.At.Add(m.Corner(at, o, c, 1)); fruit.Card.Add(k == 1 || k == 2 ? 1 : -1); fruit.Card.Add(k < 2 ? -1 : 1); fruit.Card.Add((tall ? LONG : BERRY) + (float)r); }
            foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) m.Tri.Add(a + k);      // Sculpt.Face leaves out what has no surface
        }

        // a sprig from p along o, bent over a little, its upper side towards `face`. half: how wide it is to each side; root, c: its colour there and at its end; bend: how far it hangs over, of its length
        internal static void Sprig(Sculpt m, Barks.Coat cards, double[] p, double[] o, double[] face, double length, double half, double[] root, double[] c, double light = 1, double bend = .16)
        {
            var side = Sculpt.Unit(Rounding.Cross(o, face)); var n = Sculpt.Unit(Rounding.Cross(side, o)); if (Rounding.Dot(n, face) < 0) n = new[] { -n[0], -n[1], -n[2] }; int first = m.Count;
            for (int k = 0; k < 3; k++) for (int e = -1; e <= 1; e += 2)
            {
                double t = k * .5, h = length * bend * (t - t * t * 1.6), fold = -half * .22; var at = new double[3]; var nor = new double[3]; for (int q = 0; q < 3; q++) { at[q] = p[q] + o[q] * length * t + side[q] * half * e + n[q] * (h + fold); nor[q] = n[q] + side[q] * e * .35 + o[q] * .7 * (t - .3); }
                double w = Math.Min(1, .25 + t); Place(e, t, out double u, out double v); cards.Add(m.Corner(at, Sculpt.Unit(nor), new[] { root[0] + (c[0] - root[0]) * w, root[1] + (c[1] - root[1]) * w, root[2] + (c[2] - root[2]) * w }, light), u, v);
            }
            for (int k = 0; k < 2; k++) { int b = first + k * 2; Lianas.Turned(m, b, b + 1, b + 3, n); Lianas.Turned(m, b, b + 3, b + 2, n); }
        }

        // which corners are the round body of a bush or of a crown; the rest are berries, wood and the paper tufts that stood out of it
        internal static bool[] Body(MeshData bush) => Body(bush, Parts(bush));
        static int[] Parts(MeshData bush)
        {
            var up = new int[bush.n]; var at = new Dictionary<(int, int, int), int>(); for (int v = 0; v < bush.n; v++) { var key = (Step(bush.pos[v * 3]), Step(bush.pos[v * 3 + 1]), Step(bush.pos[v * 3 + 2])); if (at.TryGetValue(key, out int one)) up[v] = one; else at[key] = up[v] = v; }
            int Root(int v) { while (up[v] != v) v = up[v] = up[up[v]]; return v; } static int Step(float x) => (int)Math.Round(x * 1e4);
            for (int t = 0; t + 2 < bush.idx.Length; t += 3) for (int q = 1; q < 3; q++) up[Root(bush.idx[t + q])] = Root(bush.idx[t]);
            for (int v = 0; v < bush.n; v++) up[v] = Root(v); return up;
        }
        static bool[] Body(MeshData bush, int[] part) { var many = new int[bush.n]; foreach (int v in part) many[v]++; var body = new bool[bush.n]; for (int v = 0; v < bush.n; v++) body[v] = many[part[v]] >= 50 && Canopy(bush, v); return body; }
        static bool Canopy(MeshData d, int v) => d.twig[v * 3 + 2] > 2.5f && d.twig[v * 3 + 2] < 3.5f;

        // Step U1019: the crown of a tree with a sprig in place of every paper tuft that stood out of it, on the bark of the crown where the tuft was, in the colour the crown has there. The crown itself stays as it is
        public static MeshData Crown(MeshData d)
        {
            if (d.twig == null || d.twig.Length != d.n * 3) return d; var part = Parts(d); var body = Body(d, part); if (Array.IndexOf(body, true) < 0) return d; var tufts = new SortedDictionary<int, List<int>>(); for (int v = 0; v < d.n; v++) if (!body[v] && Canopy(d, v)) { if (!tufts.TryGetValue(part[v], out var of)) tufts[part[v]] = of = new List<int>(); of.Add(v); } if (tufts.Count == 0) return d;
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); var cards = new Barks.Coat(); double[] At(float[] a, int v) => new double[] { a[v * 3], a[v * 3 + 1], a[v * 3 + 2] }; int one = 0;
            foreach (var of in tufts.Values)
            {
                var mid = new double[3]; foreach (int v in of) for (int q = 0; q < 3; q++) mid[q] += d.pos[v * 3 + q] / of.Count; int on = -1; double least = 1e9; for (int v = 0; v < d.n; v++) { if (!body[v]) continue; var g = Sculpt.Less(At(d.pos, v), mid); double far = Rounding.Dot(g, g); if (far < least) { least = far; on = v; } }
                var n = Sculpt.Unit(At(d.nor, on)); var u = Sculpt.Unit(Rounding.Cross(n, Math.Abs(n[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var w = Rounding.Cross(n, u); double turn = 2 * Math.PI * Sculpt.Dice(one, 1021), a = Math.Cos(turn), b = Math.Sin(turn), tone = Sculpt.Dice(one, 1022), size = (of.Count > 6 ? .235 : .185) * (.85 + .3 * Sculpt.Dice(one++, 1023));
                var o = new double[3]; var p = new double[3]; for (int q = 0; q < 3; q++) { o[q] = n[q] * .45 + u[q] * a + w[q] * b + (q == 1 ? .12 : 0); } o = Sculpt.Unit(o); double deep = Rounding.Dot(Sculpt.Less(mid, At(d.pos, on)), n); for (int q = 0; q < 3; q++) p[q] = mid[q] - n[q] * (deep + .012) - o[q] * size * .30;
                var c = At(d.col, on); double light = .90 + .26 * tone; Sprig(m, cards, p, o, n, size, size * .44, new[] { c[0] * .7, c[1] * .7, c[2] * .7 }, new[] { c[0] * light + .02 * tone, c[1] * light, c[2] * light * .9 }, 1.1);
            }
            var now = new int[d.n]; int kept = 0; for (int v = 0; v < d.n; v++) now[v] = body[v] || !Canopy(d, v) ? kept++ : -1; int all = kept + m.Count; var r = new MeshData { name = d.name, count = d.count, n = all, pos = new float[all * 3], nor = new float[all * 3], col = new float[all * 3], twig = new float[all * 3] }; var idx = new List<int>();
            for (int v = 0; v < d.n; v++) if (now[v] >= 0) for (int q = 0; q < 3; q++) { int s = v * 3 + q, t = now[v] * 3 + q; r.pos[t] = d.pos[s]; r.nor[t] = d.nor[s]; r.col[t] = d.col[s]; r.twig[t] = d.twig[s]; }
            for (int t = 0; t + 2 < d.idx.Length; t += 3) if (now[d.idx[t]] >= 0) for (int q = 0; q < 3; q++) idx.Add(now[d.idx[t + q]]);
            for (int k = 0; k < m.Count * 3; k++) { r.pos[kept * 3 + k] = (float)pos[k]; r.nor[kept * 3 + k] = (float)nor[k]; r.col[kept * 3 + k] = (float)col[k]; } for (int k = 0; k < cards.At.Count; k++) { int t = (kept + cards.At[k]) * 3; r.twig[t] = (float)cards.U[k]; r.twig[t + 1] = (float)cards.V[k]; r.twig[t + 2] = Corollas.CARD; } foreach (int k in tri) idx.Add(kept + k);
            r.idx = idx.ToArray(); return r;
        }

        // the picture: twice as long as wide, so along from 0 to 4 and across from -1 to 1. Each leaf: where on the twig it grows, which way, how long it is. The later ones lie over the earlier
        static readonly (double at, double turn, double length)[] LEAVES = { (.42, .95, 1.02), (.66, -.98, 1.05), (1.10, .86, 1.16), (1.40, -.88, 1.16), (1.86, .76, 1.14), (2.14, -.76, 1.10), (2.52, .58, 1.00), (2.74, -.56, .96), (2.92, .02, 1.02) };
        static double Twig(double x) => .05 * Math.Sin(x * 1.9);      // it is not quite straight
        internal static bool Shade(double x, double t, out double light)
        {
            light = 0; double along = t * 4, d = along - 0, off = x - Twig(along); bool there = d > .02 && d < 3.1 && Math.Abs(off) < .045 - .008 * d; if (there) light = .34 + .10 * (off > 0 ? 1 : 0);
            for (int k = 0; k < LEAVES.Length; k++)
            {
                var (at, turn, length) = LEAVES[k]; double c = Math.Cos(turn), s = Math.Sin(turn), dx = along - at, dy = x - Twig(at), on = dx * c + dy * s, by = dy * c - dx * s, scale = length / 1.94; if (!Corollas.Blade(by / scale, on / scale - .97, out double l, out _)) continue;
                double grown = Math.Max(0, Math.Min(1, on / length)); there = true; light = l * (.70 + .34 * Math.Sqrt(grown)) * (k % 2 == 0 ? 1.06 : .94) + .05 * (k / 8.0);      // dark where they grow out of one another
            }
            return there;
        }
    }
}
