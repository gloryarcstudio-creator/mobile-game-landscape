// Step U1270: what stands on the shelves of Core/Curios and had no small model of its own: a bowl of berries of each kind, a jar of each jam; and the wood of the shelves themselves.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // gives what was drawn since from this colour
        static void Cudye(Sculpt m, int from, double[] c) { for (int k = from; k < m.Count; k++) for (int q = 0; q < 3; q++) m.Col[k * 3 + q] *= c[q]; }

        // ---- a bowl of fired clay, heaped with berries
        static readonly double[][] CUBERRY = { new[] { .72, .035, .024 }, new[] { .98, .36, .018 }, new[] { .58, .016, .045 }, new[] { .070, .095, .330 }, new[] { .62, .17, .022 } };
        internal static void Cubowl(Sculpt m, int kind)
        {
            double[] clay = C(.56, .235, .115), slip = C(.86, .76, .58), band = kind == 3 ? C(.70, .26, .05) : C(.045, .290, .270); Turn(m, new[,] { { 0, 0 }, { .0460, 0 }, { .0480, .0040 }, { .0440, .0090 }, { .0620, .0190 }, { .0820, .0340 }, { .0930, .0500 }, { .0970, .0620 }, { .0985, .0660 }, { .0960, .0685 }, { .0925, .0660 }, { .0860, .0500 }, { .0650, .0300 }, { 0, .0240 } }, 44, (k, w) => k < 4 ? Lit(clay, .8) : k is 6 or 7 ? Lit(band, 1 + .10 * Math.Cos(w * 11)) : k is > 7 and < 11 ? slip : Lit(clay, k > 10 ? .7 : 1));
            double[] c = CUBERRY[kind]; double Die(int k, int s) => Sculpt.Dice(k, 12700 + kind * 10 + s); if (kind == 4)
            {
                // three pods of cocoa across each other, one of them open: white pulp round dark beans
                void Pod(double[] at, double[] along, double[] up, double size, double[] dye) { int from = m.Count; Posed(m, at, along, up, q => { int f = q.Count; Pickpod(q); for (int k = f; k < q.Count; k++) for (int i = 0; i < 3; i++) q.Pos[k * 3 + i] *= size; }); Cudye(m, from, dye); }
                Pod(C(-.014, .082, -.020), C(1, .10, .25), C(0, 1, 0), .0300, c); Pod(C(.022, .084, .018), C(-.72, .12, 1), C(0, 1, 0), .0280, C(.74, .34, .03)); Pod(C(-.005, .118, .002), C(.9, -.05, -.62), C(0, 1, 0), .0290, C(.42, .070, .025)); return;
            }
            double r = kind == 0 ? .0135 : kind == 1 ? .0112 : kind == 2 ? .0098 : .0140, tall = kind == 1 ? 1.22 : kind == 2 ? 1.55 : 1; int n = 0; for (int ring = 0; ring < 7; ring++)
            {
                double wide = .0735 * (1 - ring / 6.6), y = .0560 + .0520 * Math.Sin(Math.PI / 2 * Math.Min(1, ring / 5.6)); int many = Math.Max(1, (int)(2 * Math.PI * wide / (r * 1.95))); for (int k = 0; k < many; k++, n++)
                {
                    double w = 2 * Math.PI * (k + .5 * (ring % 2) + .3 * (Die(n, 1) - .5)) / many, x = wide * Math.Cos(w), z = wide * Math.Sin(w), tone = .82 + .34 * Die(n, 2), h = y + .005 * (Die(n, 3) - .5); double[] dye = Lit(c, tone), lie = Sculpt.Unit(C(Die(n, 4) - .5, .35 + .6 * Die(n, 5), Die(n, 6) - .5)); Posed(m, C(x, h, z), lie, C(0, 0, 1), q =>
                    {
                        Orb(q, C(0, 0, 0), r, r * tall, r, v => Lit(dye, .78 + .26 * v), 10, 7); if (kind == 3) Turn(q, new[,] { { 0, .96 * r }, { .34 * r, .96 * r }, { .44 * r, 1.06 * r }, { .26 * r, 1.02 * r }, { 0, .99 * r } }, 8, (a, b) => C(.030, .036, .100)); else Orb(q, C(0, r * tall * .985, 0), r * .17, r * .09, r * .17, v => C(.16, .11, .07), 5, 3);
                    });
                    if (kind != 3) Orb(m, C(x - r * .34, h + r * .66 * Math.Min(tall, 1.1), z + r * .62), r * .17, r * .13, r * .09, v => C(2.0, 1.9, 1.9), 6, 4);
                }
            }
            // two leaves of its bush beside the heap
            double[] leaf = kind == 1 ? C(.23, .33, .20) : C(.10, .29, .045); foreach (int s in new[] { -1, 1 })
            {
                var from = C(.046 * s, .084, .050); var way = Sculpt.Unit(C(s * .95, .42, .50)); var side = Sculpt.Unit(C(-way[2], 0, way[0])); double l = kind == 1 ? .058 : .052, wd = kind == 1 ? .0070 : .0160; int N = 7; var top = new int[N, 3]; var low = new int[N, 3]; for (int i = 0; i < N; i++) for (int j = 0; j < 3; j++) { double t = i / (N - 1.0), wide = wd * Math.Sin(Math.PI * Math.Pow(t, .8)) + .0004, x = (j - 1) * wide, y = .012 * Math.Sin(Math.PI * t) + .35 * Math.Abs(x); var p = C(from[0] + way[0] * l * t + side[0] * x, from[1] + way[1] * l * t + y, from[2] + way[2] * l * t + side[2] * x); var nn = Sculpt.Unit(C(way[0] * -.3 + side[0] * (1 - j) * .3, 1, way[2] * -.3 + side[2] * (1 - j) * .3)); top[i, j] = m.Corner(p, nn, Lit(leaf, j == 1 ? 1.25 : .92 + .2 * t)); low[i, j] = m.Corner(C(p[0], p[1] - .0006, p[2]), C(-nn[0], -nn[1], -nn[2]), Lit(leaf, .62)); }
                for (int i = 0; i + 1 < N; i++) for (int j = 0; j < 2; j++) { m.Face(top[i, j], top[i, j + 1], top[i + 1, j]); m.Face(top[i, j + 1], top[i + 1, j + 1], top[i + 1, j]); m.Face(low[i, j], low[i + 1, j], low[i, j + 1]); m.Face(low[i, j + 1], low[i + 1, j], low[i + 1, j + 1]); }
            }
        }

        // ---- a jar of jam with its cloth, ribbon and paper (Core/Jamware), its glass and what is in it in one
        internal static void Cujar(Sculpt m, int kind, double[] honey = null)
        {
            double[] jam = honey ?? Jamming.Of(kind, .55), pale = C(.80, .88, .88); int cloth = kind switch { 0 => 0, 1 => 2, 2 => 3, _ => 1 }; Turn(m, new[,] { { 0, 0 }, { .0360, 0 }, { .0425, .0050 }, { .0450, .0160 }, { .0452, .0400 }, { .0450, .0700 }, { .0446, .0760 }, { .0430, .0830 }, { .0385, .0910 }, { .0375, .0980 }, { 0, .0990 } }, 40, (k, w) =>
            {
                double left = Math.Pow(Math.Max(0, Math.Cos(w - 2.25)), 26), right = Math.Pow(Math.Max(0, Math.Cos(w - .55)), 10); var c = k > 6 ? Mix(pale, jam, .22) : Lit(jam, (k < 2 ? .6 : .95) + .55 * right); return k is > 1 and < 9 ? Plus(c, C(.85, .88, .88), left) : c;
            });
            Jamcloth(m, cloth); int from = m.Count; Jamribbon(m); Cudye(m, from, Jamming.Ribbon(cloth)); Jamlabel(m);
        }
    }

    // the wood of the shelves, seamless in both directions
    public static class Curiowood
    {
        // n × n points, four bytes each; boards: how many planks lie one over the other in it
        public static byte[] Boards(int n, int boards)
        {
            var px = new byte[n * n * 4]; double Noise(double x, double y, int wide, int high, int seed) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double a = x - i, b = y - j; a = a * a * (3 - 2 * a); b = b * b * (3 - 2 * b); double At(int p, int q) => Sculpt.Dice((p % wide + wide) % wide + seed * 131, (q % high + high) % high + seed * 17); return (At(i, j) * (1 - a) + At(i + 1, j) * a) * (1 - b) + (At(i, j + 1) * (1 - a) + At(i + 1, j + 1) * a) * b; }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                double u = x / (double)n, v = y / (double)n; int board = (int)(v * boards); double at = v * boards - board, bend = Noise(u * 3, v * 5, 3, 5, 1) * .030 + Noise(u * 7, v * 9, 7, 9, 2) * .010, w = v + bend; double line = Noise(u * 2, w * 40, 2, 40, 3 + board), fine = Noise(u * 9, w * 150, 9, 150, 11), pore = Noise(u * 22, v * 128, 22, 128, 23); double ring = .5 + .5 * Math.Sin((w * 34 + 3 * Noise(u * 2, v * 4, 2, 4, 31)) * 2 * Math.PI * .5);
                double lit = 1 + .09 * (Sculpt.Dice(board, 77) - .5) * 2 - .16 * line * ring - .12 * fine * fine - (pore > .86 ? .12 * (pore - .86) / .14 : 0), seam = Math.Min(at, 1 - at) * n / boards; if (boards > 1) lit *= seam < 1 ? .48 : seam < 2.2 ? .80 : at < .5 && seam < 4 ? 1.08 : 1; int o = (y * n + x) * 4; px[o] = Byte(0xcb * lit); px[o + 1] = Byte(0x98 * lit * (.985 + .015 * ring)); px[o + 2] = Byte(0x62 * lit * (.95 + .05 * ring)); px[o + 3] = 255;
            }
            return px;
        }
        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, (int)(v + .5)));
    }
}
