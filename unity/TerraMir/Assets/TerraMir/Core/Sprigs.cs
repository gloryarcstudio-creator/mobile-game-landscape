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

        // a sprig from p along o, bent over a little, its upper side towards `face`. half: how wide it is to each side; steps: in how many pieces it bends; root, c: its colour there and at its end; bend: how far it hangs over, of its length
        internal static void Sprig(Sculpt m, Barks.Coat cards, double[] p, double[] o, double[] face, double length, double half, double[] root, double[] c, double light = 1, double bend = .16, int steps = 2)
        {
            var side = Sculpt.Unit(Rounding.Cross(o, face)); var n = Sculpt.Unit(Rounding.Cross(side, o)); if (Rounding.Dot(n, face) < 0) n = new[] { -n[0], -n[1], -n[2] }; int first = m.Count;
            for (int k = 0; k <= steps; k++) for (int e = -1; e <= 1; e += 2)
            {
                double t = (double)k / steps, h = length * bend * (t - t * t * 1.6), fold = -half * .22; var at = new double[3]; var nor = new double[3]; for (int q = 0; q < 3; q++) { at[q] = p[q] + o[q] * length * t + side[q] * half * e + n[q] * (h + fold); nor[q] = n[q] + side[q] * e * .35 + o[q] * .7 * (t - .3); }
                double w = Math.Min(1, .25 + t); Place(e, t, out double u, out double v); cards.Add(m.Corner(at, Sculpt.Unit(nor), new[] { root[0] + (c[0] - root[0]) * w, root[1] + (c[1] - root[1]) * w, root[2] + (c[2] - root[2]) * w }, light), u, v);
            }
            for (int k = 0; k < steps; k++) { int b = first + k * 2; Lianas.Turned(m, b, b + 1, b + 3, n); Lianas.Turned(m, b, b + 3, b + 2, n); }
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
        public static MeshData Crown(MeshData d, bool far = false)
        {
            if (d.twig == null || d.twig.Length != d.n * 3) return d; var part = Parts(d); var body = Body(d, part); if (Array.IndexOf(body, true) < 0) return d; var tufts = new SortedDictionary<int, List<int>>(); for (int v = 0; v < d.n; v++) if (!body[v] && Canopy(d, v)) { if (!tufts.TryGetValue(part[v], out var of)) tufts[part[v]] = of = new List<int>(); of.Add(v); } if (tufts.Count == 0) return d;
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri); var cards = new Barks.Coat(); 
            Thicken(d, body, m, cards, far);
            var now = new int[d.n]; int kept = 0; for (int v = 0; v < d.n; v++) now[v] = body[v] || !Canopy(d, v) ? kept++ : -1; int all = kept + m.Count; var r = new MeshData { name = d.name, count = d.count, n = all, pos = new float[all * 3], nor = new float[all * 3], col = new float[all * 3], twig = new float[all * 3] }; var idx = new List<int>();
            for (int v = 0; v < d.n; v++) if (now[v] >= 0) for (int q = 0; q < 3; q++) { int s = v * 3 + q, t = now[v] * 3 + q; r.pos[t] = d.pos[s]; r.nor[t] = d.nor[s]; r.col[t] = d.col[s] * (body[v] ? BETWEEN : 1); r.twig[t] = d.twig[s]; }
            for (int t = 0; t + 2 < d.idx.Length; t += 3) if (now[d.idx[t]] >= 0) for (int q = 0; q < 3; q++) idx.Add(now[d.idx[t + q]]);
            for (int k = 0; k < m.Count * 3; k++) { r.pos[kept * 3 + k] = (float)pos[k]; r.nor[kept * 3 + k] = (float)nor[k]; r.col[kept * 3 + k] = (float)col[k]; } for (int k = 0; k < cards.At.Count; k++) { int t = (kept + cards.At[k]) * 3; r.twig[t] = (float)cards.U[k]; r.twig[t + 1] = (float)cards.V[k]; r.twig[t + 2] = Corollas.CARD; } foreach (int k in tri) idx.Add(kept + k);
            r.idx = idx.ToArray(); return r;
        }

        // Step U1109: there were a hundred tufts on a crown, and between them lay the bare ball. Sprigs grow all over it now, each at its distance from the others, hanging outwards and down as boughs do, those that lie in the light
        // paler and yellower; none before what else is on the crown, its fruit. The mesh for afar has fewer and larger ones, each of one piece
        public const float BETWEEN = .84f;      // how dark the crown is between them
        public const double APART = .128, FRUIT = .12, FAR = 1.6; const int TRIES = 2600; const double AREA = 6.5;      // a crown wider than that has its sprigs further apart, or it had more faces than with its tufts
        static void Thicken(MeshData d, bool[] body, Sculpt m, Barks.Coat cards, bool far)
        {
            double[] At(float[] a, int v) => new double[] { a[v * 3], a[v * 3 + 1], a[v * 3 + 2] }; var skin = new List<int>(); var upTo = new List<double>(); double all = 0, low = 1e9; var mid = new double[3]; int many = 0;
            for (int v = 0; v < d.n; v++) if (body[v]) { many++; for (int q = 0; q < 3; q++) mid[q] += d.pos[v * 3 + q]; low = Math.Min(low, d.pos[v * 3 + 1]); } for (int q = 0; q < 3; q++) mid[q] /= many;
            for (int t = 0; t + 2 < d.idx.Length; t += 3) if (body[d.idx[t]]) { var g = Rounding.Cross(Sculpt.Less(At(d.pos, d.idx[t + 1]), At(d.pos, d.idx[t])), Sculpt.Less(At(d.pos, d.idx[t + 2]), At(d.pos, d.idx[t]))); all += Math.Sqrt(Rounding.Dot(g, g)) / 2; skin.Add(t); upTo.Add(all); }
            // what stands where, by cells as wide as the distance
            var stand = new Dictionary<(int, int, int), List<double[]>>(); double apart = APART * Math.Max(1, Math.Sqrt(all / AREA)) * (far ? FAR : 1); int Cell(double x) => (int)Math.Floor(x / apart);
            void Stand(double[] p, double far) { var key = (Cell(p[0]), Cell(p[1]), Cell(p[2])); if (!stand.TryGetValue(key, out var l)) stand[key] = l = new List<double[]>(); l.Add(new[] { p[0], p[1], p[2], far * far }); }
            bool Near(double[] p)
            {
                int a = Cell(p[0]), b = Cell(p[1]), c = Cell(p[2]); for (int i = a - 1; i <= a + 1; i++) for (int j = b - 1; j <= b + 1; j++) for (int k = c - 1; k <= c + 1; k++) if (stand.TryGetValue((i, j, k), out var l)) foreach (var q in l) { double x = p[0] - q[0], y = p[1] - q[1], z = p[2] - q[2]; if (x * x + y * y + z * z < q[3]) return true; }
                return false;
            }
            for (int v = 0; v < d.n; v++) if (!Canopy(d, v) && d.pos[v * 3 + 1] > low + .1) Stand(At(d.pos, v), FRUIT);
            for (int k = 0; k < TRIES; k++)
            {
                int at = upTo.BinarySearch((k * .6180339887 + .31) % 1 * all); if (at < 0) at = Math.Min(~at, skin.Count - 1); int a = d.idx[skin[at]], b = d.idx[skin[at] + 1], c = d.idx[skin[at] + 2]; double s = Math.Sqrt(Sculpt.Dice(k, 1109)), i = 1 - s, j = s * (1 - Sculpt.Dice(k, 1110)), e = 1 - i - j;
                double[] Of(float[] x) => new[] { x[a * 3] * i + x[b * 3] * j + x[c * 3] * e, x[a * 3 + 1] * i + x[b * 3 + 1] * j + x[c * 3 + 1] * e, x[a * 3 + 2] * i + x[b * 3 + 2] * j + x[c * 3 + 2] * e }; var p = Of(d.pos); if (Near(p)) continue; Stand(p, apart);
                var n = Sculpt.Unit(Of(d.nor)); var hang = new[] { p[0] - mid[0], -.35, p[2] - mid[2] }; double off = Rounding.Dot(hang, n); for (int q = 0; q < 3; q++) hang[q] -= n[q] * off; hang = Rounding.Dot(hang, hang) < 1e-6 ? new[] { 1.0, 0, 0 } : Sculpt.Unit(hang); var side = Rounding.Cross(n, hang);
                double turn = (Sculpt.Dice(k, 1111) - .5) * 2.3, x1 = Math.Cos(turn), y1 = Math.Sin(turn), tone = Sculpt.Dice(k, 1112), size = (far ? .290 : .195) * (.80 + .40 * Sculpt.Dice(k, 1113)); var o = new double[3]; for (int q = 0; q < 3; q++) o[q] = n[q] * (.50 + .20 * tone) + hang[q] * x1 + side[q] * y1; o = Sculpt.Unit(o);
                for (int q = 0; q < 3; q++) p[q] -= n[q] * .004 + o[q] * size * .16; var h = Of(d.col); double light = .78 + .38 * tone; Sprig(m, cards, p, o, n, size, size * .46, new[] { h[0] * .55, h[1] * .58, h[2] * .62 }, new[] { h[0] * light + .03 * tone, h[1] * light, h[2] * light * .9 }, 1.1, .16, far ? 1 : 2);
            }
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
