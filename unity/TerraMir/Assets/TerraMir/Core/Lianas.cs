// Step U959: the trees of the jungle. They were the meadow's tree with a wider crown; now lianas creep over the crown and hang from its rim, some with flowers, two of them slung from one side to the other, the trunk
// stands on roots like boards and carries a rosette of a plant that lives on trees. Those over a place where people walk end above their heads. All this is hung on the tree of the groves as it is, whose crown is measured
// first (Runtime/FloraView), so that birds and monkeys sit on its leaves as before.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static class Lianas
    {
        public const string TREE = "jungle"; public const int HANGING = 11, SLUNG = 2, ROOTS = 5;
        public const double HEADS = .42;                        // the lowest end of what hangs out there, in the tree's own size (the smallest is .85 of it)
        public sealed class Line { public List<double[]> At = new List<double[]>(); public bool Blooms, Slung; public int Seed; }

        static double[] C(params double[] c) => c;
        static double Dice(double a, double b) => Sculpt.Dice(a, b);
        static double[] Mix(double[] a, double[] b, double k) => C(a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k);
        static readonly double[] WOOD = C(.15, .095, .04), STEM = C(.13, .15, .035), LEAF = C(.035, .20, .03), YOUNG = C(.13, .40, .06);
        static readonly double[][] BLOOM = { C(.80, .06, .34), C(.86, .26, .04), C(.62, .12, .70) };

        // the lowest and the highest leaves over a place, false where there are none
        public static bool Leaves(MeshData tree, double x, double z, out double low, out double high)
        {
            low = 1e9; high = -1e9; var p = tree.pos; for (int t = 0; t + 2 < tree.idx.Length; t += 3)
            {
                int a = tree.idx[t] * 3, b = tree.idx[t + 1] * 3, c = tree.idx[t + 2] * 3; if (tree.twig[a + 2] < 2.5) continue; double ax = p[a] - x, az = p[a + 2] - z, bx = p[b] - x, bz = p[b + 2] - z, cx = p[c] - x, cz = p[c + 2] - z;
                double u = bx * cz - bz * cx, v = cx * az - cz * ax, w = ax * bz - az * bx, all = u + v + w; if (Math.Abs(all) < 1e-9 || u * all < 0 || v * all < 0 || w * all < 0) continue; double y = (p[a + 1] * u + p[b + 1] * v + p[c + 1] * w) / all; if (y < low) low = y; if (y > high) high = y;
            }
            return high > -1e8;
        }

        // the ways of the lianas on this tree, the same for the near mesh and the far one
        public static List<Line> Lines(MeshData tree)
        {
            var all = new List<Line>();
            double Rim(double a) { double r = .4; while (r < 1.3 && Leaves(tree, Math.Cos(a) * (r + .03), Math.Sin(a) * (r + .03), out _, out _)) r += .03; return r; }
            for (int k = 0; k < HANGING; k++)
            {
                double a = 2 * Math.PI * (k + .7 * Dice(k, 3)) / HANGING, co = Math.Cos(a), si = Math.Sin(a), rim = Rim(a); var line = new Line { Seed = k, Blooms = k % 3 == 1 }; bool over = line.Blooms; double from, y;
                if (over)      // one in flower lies on the crown first and comes over the rim
                {
                    double start = rim * (.25 + .2 * Dice(k, 5)); for (int q = 0; q < 9; q++) { double r = start + (rim - start) * q / 9, w = a + .16 * Math.Sin(q * .75 + k) * (1 - q / 9.0); if (Leaves(tree, Math.Cos(w) * r, Math.Sin(w) * r, out _, out double high)) line.At.Add(C(Math.Cos(w) * r, high + (q == 0 ? -.05 : .012), Math.Sin(w) * r)); }
                    from = rim + .035; if (!Leaves(tree, co * rim * .97, si * rim * .97, out double low, out double top)) continue; y = (low + top) / 2; line.At.Add(C(co * (rim + .03), top * .65 + low * .35, si * (rim + .03)));
                }
                else { from = rim * (k % 2 == 0 ? .93 : .50 + .3 * Dice(k, 5)); if (!Leaves(tree, co * from, si * from, out double low, out _)) continue; y = low + .05; }
                double end = HEADS + (.34 * Dice(k, 7)) * Math.Min(1, (y - HEADS) / .5), sway = .05 * (Dice(k, 9) - .5); for (int q = over ? 1 : 0; q <= 4; q++) { double t = q / 4.0, s = Math.Sin(t * 2.6 + k) * .016; line.At.Add(C(co * (from + sway * t) - si * s, y + (end - y) * t, si * (from + sway * t) + co * s)); }
                all.Add(line);
            }
            for (int k = 0; k < SLUNG; k++)      // from one place under the crown to another
            {
                double a = .9 + k * 2.6, b = a + 1.15, ra = Rim(a) * .86, rb = Rim(b) * .86; if (!Leaves(tree, Math.Cos(a) * ra, Math.Sin(a) * ra, out double la, out _) || !Leaves(tree, Math.Cos(b) * rb, Math.Sin(b) * rb, out double lb, out _)) continue;
                var line = new Line { Seed = 20 + k, Slung = true, Blooms = k == 0 }; double deep = Math.Min(la, lb) - HEADS - .03; for (int q = 0; q <= 8; q++) { double t = q / 8.0, x = Math.Cos(a) * ra * (1 - t) + Math.Cos(b) * rb * t, z = Math.Sin(a) * ra * (1 - t) + Math.Sin(b) * rb * t; line.At.Add(C(x, (la + .04) * (1 - t) + (lb + .04) * t - deep * 4 * t * (1 - t), z)); } all.Add(line);
            }
            return all;
        }

        // the tree with all of it; far: strips for the stems, fewer leaves, no rosette; more: what else grows on it (Core/WildTrees)
        public static MeshData Hung(MeshData tree, List<Line> lines, bool far, Action<Sculpt, Barks.Coat> more = null)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var m = new Sculpt(pos, nor, col, tri);
            foreach (var line in lines) Liana(m, line, far);
            var bark = new Barks.Coat(); var moss = new Barks.Coat(); Trunk(tree, out var wood); for (int k = 0; k < ROOTS; k++) Root(m, tree, wood, k, tree.twig.Contains(Barks.CARD) ? bark : null); if (!far) Rosette(m, tree); more?.Invoke(m, moss);
            int n = tree.n + m.Count; float[] Both(float[] a, List<double> b) { var r = new float[n * 3]; Array.Copy(a, r, tree.n * 3); if (b != null) for (int k = 0; k < b.Count; k++) r[tree.n * 3 + k] = (float)b[k]; return r; }
            var twig = Both(tree.twig, null); foreach (var (coat, card) in new[] { (bark, Barks.CARD), (moss, Mosses.CARD) }) for (int k = 0; k < coat.At.Count; k++) { int v = (tree.n + coat.At[k]) * 3; twig[v] = (float)coat.U[k]; twig[v + 1] = (float)coat.V[k]; twig[v + 2] = card; }      // step U1008
            var idx = new int[tree.idx.Length + tri.Count]; Array.Copy(tree.idx, idx, tree.idx.Length); for (int k = 0; k < tri.Count; k++) idx[tree.idx.Length + k] = tri[k] + tree.n;
            return new MeshData { name = tree.name, n = n, pos = Both(tree.pos, pos), nor = Both(tree.nor, nor), col = Both(tree.col, col), twig = twig, own = new float[0], idx = idx, first = new float[0] };
        }

        static void Liana(Sculpt m, Line line, bool far)
        {
            var at = line.At; int s = line.Seed; double total = 0; var run = new double[at.Count]; for (int k = 1; k < at.Count; k++) { total += Far(at[k], at[k - 1]); run[k] = total; }
            double[] On(double d, out double[] way) { int k = 1; while (k < at.Count - 1 && run[k] < d) k++; double t = (d - run[k - 1]) / Math.Max(1e-6, run[k] - run[k - 1]); way = Sculpt.Unit(Sculpt.Less(at[k], at[k - 1])); return Mix(at[k - 1], at[k], t); }
            if (!far) { var wide = new double[at.Count]; for (int k = 0; k < at.Count; k++) wide[k] = line.Slung ? .011 : line.Blooms ? .0085 - .004 * run[k] / total : .0105 - .006 * run[k] / total; m.Stick(at, wide, STEM, t => .75 + .5 * Dice(s, Math.Floor(t * 5)), 3); }
            else for (int k = 0; k + 1 < at.Count; k++)
            {
                double x = at[k][0], z = at[k][2], l = Math.Max(1e-6, Math.Sqrt(x * x + z * z)); var side = C(-z / l * .011, 0, x / l * .011); var o = C(x / l, .3, z / l); int a = m.Corner(Plus(at[k], side, -1), o, STEM, .9), b = m.Corner(Plus(at[k], side, 1), o, STEM, .9), c = m.Corner(Plus(at[k + 1], side, -1), o, STEM, .9), d = m.Corner(Plus(at[k + 1], side, 1), o, STEM, .9); Turned(m, a, b, d, o); Turned(m, a, d, c, o);
            }
            double step = far ? .125 : .064; int leaf = 0; for (double d = .04; d < total; d += step, leaf++)
            {
                var p = On(d, out var way); double x = p[0], z = p[2], l = Math.Max(1e-6, Math.Sqrt(x * x + z * z)), own = Dice(leaf, s + 31), w = Math.Atan2(z, x) + (leaf % 2 == 0 ? 1.05 : -1.05) + (own - .5) * .8, size = (far ? .092 : line.Blooms ? .078 : .064) * (.8 + .5 * own) * (1 - .3 * d / total); bool hangs = way[1] < -.55;
                var o = C(Math.Cos(w), hangs ? -.55 : .12, Math.Sin(w)); Leaf(m, p, Sculpt.Unit(o), C(x / l, 0, z / l), size, Mix(LEAF, YOUNG, Dice(leaf, s + 41) * .8), .85 + .3 * own);
            }
            if (!line.Blooms) return; var hue = BLOOM[(s / 3) % BLOOM.Length]; int bunches = line.Slung ? 4 : 5; for (int b = 0; b < bunches; b++)      // in bunches here and there, not like beads on a string
            {
                double mid = total * Math.Min(.97, (b + .25 + .6 * Dice(b, s + 5)) / bunches); int flowers = 2 + (int)(Dice(b, s + 7) * 3.99); for (int k = 0; k < flowers; k++)
                {
                    double w = 2.4 * k + b, off = k == 0 ? 0 : .042; var p = On(Math.Max(.01, Math.Min(total - .004, mid + Math.Sin(w) * off)), out var way); double l = Math.Max(1e-6, Math.Sqrt(p[0] * p[0] + p[2] * p[2])); bool lies = way[1] > -.55 && !line.Slung;
                    var side = C(-p[2] / l, 0, p[0] / l); var o = Sculpt.Unit(C(p[0] / l * (lies ? .3 : 1) + side[0] * Math.Cos(w) * .5, lies ? 1 : .4, p[2] / l * (lies ? .3 : 1) + side[2] * Math.Cos(w) * .5)); Flower(m, Plus(Plus(p, side, Math.Cos(w) * off), o, .02), o, (far ? .060 : .054) * (.8 + .4 * Dice(k, s + b)), hue, k + s, far);
                }
            }
        }

        static double Far(double[] a, double[] b) => Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[1] - b[1]) * (a[1] - b[1]) + (a[2] - b[2]) * (a[2] - b[2]));
        static double[] Plus(double[] a, double[] b, double k) => C(a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k);
        // a face that looks the way n
        internal static void Turned(Sculpt m, int a, int b, int c, double[] n)
        {
            double[] P(int k) => C(m.Pos[k * 3], m.Pos[k * 3 + 1], m.Pos[k * 3 + 2]); var g = Rounding.Cross(Sculpt.Less(P(b), P(a)), Sculpt.Less(P(c), P(a))); if (Rounding.Dot(g, n) < 0) m.Face(a, c, b); else m.Face(a, b, c);
        }

        // a pointed leaf from p along o, folded along its middle, its upper side outwards
        static void Leaf(Sculpt m, double[] p, double[] o, double[] outward, double size, double[] c, double light)
        {
            var n = Sculpt.Unit(C(outward[0], .8, outward[2])); var side = Sculpt.Unit(Rounding.Cross(o, n)); n = Sculpt.Unit(Rounding.Cross(side, o)); if (n[1] < 0) n = C(-n[0], -n[1], -n[2]); var mid = Plus(Plus(p, o, size * .42), n, size * .07); var tip = Plus(p, o, size);
            int a = m.Corner(p, n, c, light * .72), l = m.Corner(Plus(mid, side, size * .30), Sculpt.Unit(Plus(n, side, .35)), c, light), r = m.Corner(Plus(mid, side, -size * .30), Sculpt.Unit(Plus(n, side, -.35)), c, light * 1.08), t = m.Corner(tip, n, c, light * 1.2);
            Turned(m, a, l, t, n); Turned(m, a, r, t, n);
        }

        // five petals and a yellow heart
        internal static void Flower(Sculpt m, double[] p, double[] o, double size, double[] hue, int seed, bool far)
        {
            var u = Sculpt.Unit(Rounding.Cross(o, Math.Abs(o[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var v = Rounding.Cross(o, u); double[] At(double a, double r, double h) { double x = Math.Cos(a) * r, y = Math.Sin(a) * r; return C(p[0] + u[0] * x + v[0] * y + o[0] * h, p[1] + u[1] * x + v[1] * y + o[1] * h, p[2] + u[2] * x + v[2] * y + o[2] * h); }
            if (far) { int e = m.Count; for (int k = 0; k < 5; k++) m.Corner(At(2 * Math.PI * k / 5 + seed, size * .82, 0), o, hue, .85 + .3 * Dice(k, seed)); for (int k = 1; k < 4; k++) Turned(m, e, e + k, e + k + 1, o); return; }      // one spot of colour
            for (int k = 0; k < 5; k++)
            {
                double a = 2 * Math.PI * k / 5 + seed; int b = m.Corner(At(a, size * .1, 0), o, hue, .55), l = m.Corner(At(a - .45, size * .72, size * .14), o, hue, .95), r = m.Corner(At(a + .45, size * .72, size * .14), o, hue, 1.05), t = m.Corner(At(a, size, size * .06), o, hue, 1.15); Turned(m, b, l, r, o); Turned(m, l, t, r, o);
            }
            var heart = C(.92, .66, .08); int f = m.Count; for (int k = 0; k < 3; k++) m.Corner(At(k * 2.1, size * .21, size * .16), o, heart, 1); Turned(m, f, f + 1, f + 2, o);
        }

        // the middle of the trunk near the height y and how thick it is there; its colour is that of the tree's own wood
        static bool Bark(MeshData t, int v) => t.twig[v * 3 + 2] < .5 && t.col[v * 3] > t.col[v * 3 + 1] && Math.Abs(t.pos[v * 3]) < .4 && Math.Abs(t.pos[v * 3 + 2]) < .4;
        static double[] Stem(MeshData t, double y)
        {
            double x = 0, z = 0, r = 0, all = 0; for (int pass = 0; pass < 2; pass++) { double s = 0; for (int v = 0; v < t.n; v++) { if (!Bark(t, v) || t.pos[v * 3 + 1] > .62) continue; double w = Math.Exp(-Math.Pow((t.pos[v * 3 + 1] - y) / .09, 2)); if (pass == 0) { x += w * t.pos[v * 3]; z += w * t.pos[v * 3 + 2]; all += w; } else s += w * TerraMath.JsHypot(t.pos[v * 3] - x, t.pos[v * 3 + 2] - z); } if (all < 1e-9) return C(0, 0, .09); if (pass == 0) { x /= all; z /= all; } else r = s / all; } return C(x, z, r);
        }
        static void Trunk(MeshData t, out double[] wood) { var c = new double[3]; int n = 0; for (int v = 0; v < t.n; v++) if (Bark(t, v)) { n++; for (int q = 0; q < 3; q++) c[q] += t.col[v * 3 + q]; } wood = n == 0 ? WOOD : C(c[0] / n, c[1] / n, c[2] / n); }

        // a root like a board: high at the trunk, running out along the ground
        static void Root(Sculpt m, MeshData tree, double[] wood, int k, Barks.Coat bark)
        {
            double a = 2 * Math.PI * (k + .35 * Dice(k, 51)) / ROOTS, co = Math.Cos(a), si = Math.Sin(a), reach = .25 + .06 * Dice(k, 53), high = .30 + .10 * Dice(k, 55); const int N = 4; var foot = Stem(tree, .02); var top = Stem(tree, high); int first = m.Count;
            for (int q = 0; q <= N; q++)
            {
                double t = (double)q / N, r = foot[2] * .5 + (reach - foot[2] * .5) * t, h = high * Math.Pow(1 - t, 1.8) + .012, bend = .05 * t * t * (k % 2 == 0 ? 1 : -1), w = .020 * (1 - .55 * t), mx = foot[0] + (top[0] - foot[0]) * (1 - t) * .5, mz = foot[1] + (top[1] - foot[1]) * (1 - t) * .5; double[] At(double s, double y) => C(mx + co * r - si * (bend + s), y, mz + si * r + co * (bend + s)); double light = .92 + .22 * Dice(k, q);
                m.Corner(At(-w * 1.7, -.06), Sculpt.Unit(C(si, .1, -co)), wood, light * .7); m.Corner(At(-w * .6, h), Sculpt.Unit(C(si, .5, -co)), wood, light); m.Corner(At(w * .6, h), Sculpt.Unit(C(-si, .5, co)), wood, light); m.Corner(At(w * 1.7, -.06), Sculpt.Unit(C(-si, .1, co)), wood, light * .7);
            }
            if (bark != null) for (int v = first; v < m.Count; v++) bark.Add(v, TerraMath.JsHypot(m.Pos[v * 3], m.Pos[v * 3 + 2]) / Barks.ROUND + k * .37, m.Pos[v * 3 + 1] / Barks.LONG + k * .21);      // step U1008: they wear bark as the trunk does
            for (int q = 0; q < N; q++) for (int e = 0; e < 3; e++) { int b = first + q * 4 + e; var n = e == 0 ? C(si, .1, -co) : e == 1 ? C(co * .4, 1, si * .4) : C(-si, .1, co); Turned(m, b, b + 1, b + 5, n); Turned(m, b, b + 5, b + 4, n); }
        }

        // a rosette of straps with a red heart, sitting on the bark
        static void Rosette(Sculpt m, MeshData tree)
        {
            for (int s = 0; s < 2; s++)
            {
                double y = .36 + .13 * s, a = 1.1 + 2.5 * s; var stem = Stem(tree, y); var p = C(stem[0] + Math.Cos(a) * stem[2] * .95, y, stem[1] + Math.Sin(a) * stem[2] * .95); var o = Sculpt.Unit(C(Math.Cos(a), .9, Math.Sin(a))); var u = Sculpt.Unit(Rounding.Cross(o, C(0, 1, 0))); var v = Rounding.Cross(o, u);
                for (int k = 0; k < 13; k++)
                {
                    double w = 2.4 * k, inner = k / 13.0, l = .105 * (1 - .5 * inner), rise = .35 + 1.1 * inner, wide = .013; var c = inner > .6 ? C(.72, .05, .05) : Mix(C(.05, .26, .05), C(.16, .42, .08), Dice(k, s)); double[] d = Sculpt.Unit(C(u[0] * Math.Cos(w) + v[0] * Math.Sin(w) + o[0] * rise, u[1] * Math.Cos(w) + v[1] * Math.Sin(w) + o[1] * rise, u[2] * Math.Cos(w) + v[2] * Math.Sin(w) + o[2] * rise));
                    var side = Sculpt.Unit(Rounding.Cross(d, o)); var n = Sculpt.Unit(Rounding.Cross(side, d)); if (Rounding.Dot(n, o) < 0) n = C(-n[0], -n[1], -n[2]); double[] At(double t, double sd) => C(p[0] + d[0] * l * t + side[0] * sd, p[1] + d[1] * l * t - .035 * t * t * (1 - inner) + side[1] * sd, p[2] + d[2] * l * t + side[2] * sd);
                    int a0 = m.Corner(At(0, -wide * .7), n, c, .6), b0 = m.Corner(At(0, wide * .7), n, c, .6), a1 = m.Corner(At(.55, -wide), n, c, .95), b1 = m.Corner(At(.55, wide), n, c, 1.02), t1 = m.Corner(At(1, 0), n, c, 1.2); Turned(m, a0, b0, b1, n); Turned(m, a0, b1, a1, n); Turned(m, a1, b1, t1, n);
                }
            }
        }
    }
}
