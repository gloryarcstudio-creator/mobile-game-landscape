// Step U1002: not every tree of the jungle is the same one. All of them were one mesh with the same lianas in the same places, and a whole wood of them looked like a wallpaper. Four looks of that one tree now, by the cell
// it stands on: with lianas in flower as before; an old one with curtains of pale moss and rosettes of plants with bright hearts on its crown; one in full coral blossom, one in lilac. The crown under all that is the same, so
// that birds and monkeys sit on it as before. Besides every tree has a shade of its own (Shaders/Foliage, _Shades).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class WildTrees
    {
        public const int LOOKS = 4, LIANAS = 0, MOSS = 1, CORAL = 2, LILAC = 3; public const int BUNCHES = 40, STRANDS = 22, ROSETTES = 6;
        static readonly double[][] PETAL = { null, null, Evening.Lin(0xf4654a), Evening.Lin(0xb98af0) }, PALE = { null, null, Evening.Lin(0xffa07a), Evening.Lin(0xdcc4ff) }; static readonly double[] MOSSY = Evening.Lin(0xa9bd8c), SAGE = Evening.Lin(0x7f9a68), STRAP = Evening.Lin(0x5f9e3c), DARK = Evening.Lin(0x2f6a2c); static readonly double[][] HEART = { Evening.Lin(0xffa62b), Evening.Lin(0xff7fae), Evening.Lin(0xffd24a) };

        // the look of the tree on this cell. gold: it stands among the golden trees, whose blossoms need a plain crown
        public static int Look(int i, int j, bool gold = false)
        {
            if (gold) return LIANAS; double k = TerraMath.Hash(i * 1.9 + 11, j * 2.7 + 5); return k < .42 ? LIANAS : k < .68 ? MOSS : k < .85 ? CORAL : LILAC;
        }
        // the name under which it is drawn
        public static string Key(int look) => look == LIANAS ? Lianas.TREE : Lianas.TREE + look;

        // the middle of the crown: where the leaves are on the average
        static double[] Middle(MeshData tree) { var c = new double[3]; int n = 0; for (int v = 0; v < tree.n; v++) if (tree.twig[v * 3 + 2] > 2.5) { n++; for (int q = 0; q < 3; q++) c[q] += tree.pos[v * 3 + q]; } for (int q = 0; q < 3; q++) c[q] /= Math.Max(1, n); return c; }
        // where a way from the middle leaves the crown; null where there are no leaves
        static double[] Skin(MeshData tree, double[] from, double[] d)
        {
            double best = 0; var p = tree.pos; for (int k = 0; k + 2 < tree.idx.Length; k += 3)
            {
                int ia = tree.idx[k], ib = tree.idx[k + 1] * 3, ic = tree.idx[k + 2] * 3; if (tree.twig[ia * 3 + 2] < 2.5) continue; ia *= 3; double ax = p[ia], ay = p[ia + 1], az = p[ia + 2], ex = p[ib] - ax, ey = p[ib + 1] - ay, ez = p[ib + 2] - az, fx = p[ic] - ax, fy = p[ic + 1] - ay, fz = p[ic + 2] - az;
                double hx = d[1] * fz - d[2] * fy, hy = d[2] * fx - d[0] * fz, hz = d[0] * fy - d[1] * fx, det = ex * hx + ey * hy + ez * hz; if (Math.Abs(det) < 1e-12) continue; double sx = from[0] - ax, sy = from[1] - ay, sz = from[2] - az, u = (sx * hx + sy * hy + sz * hz) / det; if (u < 0 || u > 1) continue;
                double qx = sy * ez - sz * ey, qy = sz * ex - sx * ez, qz = sx * ey - sy * ex, v = (d[0] * qx + d[1] * qy + d[2] * qz) / det; if (v < 0 || u + v > 1) continue; best = Math.Max(best, (fx * qx + fy * qy + fz * qz) / det);
            }
            return best <= 0 ? null : new[] { from[0] + d[0] * best, from[1] + d[1] * best, from[2] + d[2] * best };
        }

        public sealed class Dress { public int Look; public List<Lianas.Line> Lines; public List<(double[] At, double[] Out)> Spots = new List<(double[], double[])>(); }
        // what hangs on this look and where, the same for the near mesh and the far one
        public static Dress Of(MeshData tree, int look)
        {
            var all = Lianas.Lines(tree); var r = new Dress { Look = look, Lines = all }; if (look == LIANAS) return r; var mid = Middle(tree); r.Lines = look == MOSS ? all.FindAll(l => l.Slung || !l.Blooms && l.Seed % 2 == 0) : all.FindAll(l => !l.Blooms && l.Seed % 3 != 0);
            foreach (var l in r.Lines) l.Blooms = false; int many = look == MOSS ? ROSETTES : BUNCHES; for (int k = 0; k < many; k++)
            {
                double up = look == MOSS ? .92 - .62 * (k + .5) / many : 1 - 1.12 * (k + .5) / many, w = 2.39996 * k + look + .5 * (Sculpt.Dice(k, look + 3) - .5), wide = Math.Sqrt(1 - up * up); var d = new[] { Math.Cos(w) * wide, up, Math.Sin(w) * wide }; if (Skin(tree, mid, d) is double[] at) r.Spots.Add((at, Sculpt.Unit(new[] { d[0], d[1] + .35, d[2] })));
            }
            return r;
        }

        // the tree with all of it
        public static MeshData Make(MeshData tree, Dress dress, bool far) => Lianas.Hung(tree, dress.Lines, far, (m, moss, cards) =>
        {
            if (dress.Look == MOSS) { Moss(m, tree, far, moss); int s = 0; foreach (var (at, o) in dress.Spots) Rosette(m, at, o, s++, far); } else if (dress.Look != LIANAS) { int s = 0; foreach (var (at, o) in dress.Spots) Bunch(m, cards, at, o, dress.Look, s++, far); }
        });

        // blossoms side by side over a bough: round, paler in the middle; from afar one spot of petals
        static void Bunch(Sculpt m, Barks.Coat cards, double[] at, double[] o, int look, int seed, bool far)
        {
            var u = Sculpt.Unit(Rounding.Cross(o, Math.Abs(o[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var v = Rounding.Cross(o, u); double wide = .105 * (.75 + .5 * Sculpt.Dice(seed, look + 7)); int flowers = far ? 5 : 7;
            for (int k = 0; k < flowers; k++)
            {
                double w = 2.39996 * k + seed, r = k == 0 ? 0 : wide * Math.Sqrt((double)k / flowers), x = Math.Cos(w) * r, y = Math.Sin(w) * r, h = .030 - 1.6 * r * r + .012 * Sculpt.Dice(k, seed); var p = new[] { at[0] + u[0] * x + v[0] * y + o[0] * h, at[1] + u[1] * x + v[1] * y + o[1] * h, at[2] + u[2] * x + v[2] * y + o[2] * h };
                var turned = Sculpt.Unit(new[] { o[0] + (u[0] * x + v[0] * y) * 3.5, o[1] + (u[1] * x + v[1] * y) * 3.5, o[2] + (u[2] * x + v[2] * y) * 3.5 }); double tone = Sculpt.Dice(k, seed + 17); var hue = new double[3]; for (int q = 0; q < 3; q++) hue[q] = PETAL[look][q] + (PALE[look][q] - PETAL[look][q]) * tone * .8;
                Corollas.Flower(m, cards, p, turned, (far ? .064 : .056) * (.85 + .3 * tone), hue, k + seed, far);
            }
        }

        // curtains of moss under the rim of the crown: each beard two bent cards with the picture of Core/Mosses, one across the other (strips of geometry until step U1008)
        static void Moss(Sculpt m, MeshData tree, bool far, Barks.Coat moss)
        {
            for (int k = 0; k < STRANDS; k++)
            {
                double a = 2 * Math.PI * (k + .6 * Sculpt.Dice(k, 71)) / STRANDS, co = Math.Cos(a), si = Math.Sin(a), rim = .4; while (rim < 1.3 && Lianas.Leaves(tree, co * (rim + .03), si * (rim + .03), out _, out _)) rim += .03; rim *= .93 - .22 * Sculpt.Dice(k, 72); if (!Lianas.Leaves(tree, co * rim, si * rim, out double low, out _)) continue;
                double from = low + .10, end = Lianas.HEADS + (from - Lianas.HEADS) * (.04 + .42 * Sculpt.Dice(k, 73)); const int N = 3; var tint = new double[3]; for (int q = 0; q < 3; q++) tint[q] = SAGE[q] + (MOSSY[q] - SAGE[q]) * Sculpt.Dice(k, 79);
                for (int h = 0; h < 2; h++)
                {
                    double turn = a + Math.PI / 2 + (h == 0 ? .30 : 1.25) * (Sculpt.Dice(k, 74) > .5 ? 1 : -1), dx = Math.Cos(turn), dz = Math.Sin(turn), half = (.120 + .050 * Sculpt.Dice(k, h + 76)) * (h == 0 ? 1 : .8), flip = Sculpt.Dice(k, h + 81) > .5 ? 1 : 0; int was = -1; var o = new[] { co, .35, si };
                    for (int q = 0; q <= N; q++)
                    {
                        double t = (double)q / N, sway = .035 * Math.Sin(t * 2.6 + k), y = from + (end - from) * t * (h == 0 ? 1 : .86); int l = m.Corner(new[] { co * (rim + sway) - dx * half, y, si * (rim + sway) - dz * half }, o, tint, .56 + .50 * t), r = m.Corner(new[] { co * (rim + sway) + dx * half, y, si * (rim + sway) + dz * half }, o, tint, .56 + .50 * t);
                        moss.Add(l, flip, t); moss.Add(r, 1 - flip, t); if (was >= 0) { Lianas.Turned(m, was, was + 1, r, o); Lianas.Turned(m, was, r, l, o); } was = l;
                    }
                }
            }
        }

        // a plant that lives on trees: straps all round, the inner ones bright
        static void Rosette(Sculpt m, double[] at, double[] o, int seed, bool far)
        {
            var u = Sculpt.Unit(Rounding.Cross(o, Math.Abs(o[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var v = Rounding.Cross(o, u); int straps = far ? 9 : 17; double size = .20 * (.8 + .4 * Sculpt.Dice(seed, 81)); for (int k = 0; k < straps; k++)
            {
                double inner = (double)k / straps, w = 2.39996 * k + seed, l = size * (1 - .45 * inner), rise = .25 + 1.3 * inner, half = size * (far ? .15 : .105); bool bright = inner > .55; var c = bright ? HEART[seed % HEART.Length] : Sculpt.Dice(k, seed) > .5 ? STRAP : DARK; double[] d = Sculpt.Unit(new[] { u[0] * Math.Cos(w) + v[0] * Math.Sin(w) + o[0] * rise, u[1] * Math.Cos(w) + v[1] * Math.Sin(w) + o[1] * rise, u[2] * Math.Cos(w) + v[2] * Math.Sin(w) + o[2] * rise });
                var side = Sculpt.Unit(Rounding.Cross(d, o)); var n = Sculpt.Unit(Rounding.Cross(side, d)); if (Rounding.Dot(n, o) < 0) n = new[] { -n[0], -n[1], -n[2] }; double[] At(double t, double s) => new[] { at[0] + d[0] * l * t + side[0] * s, at[1] + d[1] * l * t - .30 * size * t * t * (1 - inner) + side[1] * s, at[2] + d[2] * l * t + side[2] * s };
                int a = m.Corner(At(0, 0), n, c, .55), b = m.Corner(At(.55, -half), n, c, .92), e = m.Corner(At(.55, half), n, c, 1.02), t1 = m.Corner(At(1, 0), n, c, 1.2); Lianas.Turned(m, a, e, b, n); Lianas.Turned(m, b, e, t1, n);
            }
        }
    }
}
