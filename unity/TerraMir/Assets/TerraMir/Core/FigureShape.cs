// Step U690: the shapes of the residents and children on the U455 island. The page draws each as a capsule with a ball for a head; here the same
// height and width (so that every hat, pack and tool of the scenes still fits) is a small person: a shirt with a belt or a dress, two short legs in
// shoes, two arms, a head with eyes, a nose and a mouth, and one of seven heads of hair. Prototype coordinates: y up, the face toward +z.
// Colours are linear and are multiplied by a colour for each person (SmoothTint).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class FigureShape
    {
        public const double HIP_X = .036, HIP_Y = .098, ARM_X = .079, ARM_Y = .268, ARM = .112;   // where the legs and the arms turn, how long an arm is to the hand
        const double HEAD_Y = .38, HAIR = .0815;

        sealed class Shape
        {
            public readonly List<float> Pos = new List<float>(), Nor = new List<float>(), Col = new List<float>(); public readonly List<int> Idx = new List<int>();
            public int N => Pos.Count / 3;
            public void V(double x, double y, double z, double nx, double ny, double nz, double[] c)
            {
                double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); if (l < 1e-9) { ny = 1; l = 1; }
                Pos.Add((float)x); Pos.Add((float)y); Pos.Add((float)z); Nor.Add((float)(nx / l)); Nor.Add((float)(ny / l)); Nor.Add((float)(nz / l)); foreach (double q in c) Col.Add((float)q);
            }
            // a net of rows by segs + 1 vertices from `at`, its rows going up
            public void Net(int at, int rows, int segs)
            {
                for (int j = 0; j + 1 < rows; j++) for (int k = 0; k < segs; k++)
                    { int a = at + j * (segs + 1) + k, b = a + 1, c = a + segs + 1, d = c + 1; Idx.Add(a); Idx.Add(b); Idx.Add(d); Idx.Add(a); Idx.Add(d); Idx.Add(c); }
            }
            // a body turned about y from the bottom up: y, radius, shade; deep: how much less it measures from front to back
            public void Turned(double[][] rows, int segs, double deep = 1, double cx = 0, double cz = 0)
            {
                int at = N;
                for (int j = 0; j < rows.Length; j++)
                {
                    var p = rows[Math.Max(0, j - 1)]; var q = rows[Math.Min(rows.Length - 1, j + 1)]; double dy = q[0] - p[0], dr = q[1] - p[1], s = rows[j][2]; var c = new[] { s, s, s };
                    for (int k = 0; k <= segs; k++) { double a = 2 * Math.PI * k / segs, sn = Math.Sin(a), cs = Math.Cos(a); V(cx + rows[j][1] * sn, rows[j][0], cz + rows[j][1] * cs * deep, sn * dy, -dr, cs * dy / deep, c); }
                }
                Net(at, rows.Length, segs);
            }
            public void Ball(double cx, double cy, double cz, double rx, double ry, double rz, int segs, int rows, double[] c)
            {
                int at = N;
                for (int j = 0; j <= rows; j++)
                {
                    double t = Math.PI * j / rows, y = -Math.Cos(t), r = Math.Sin(t);
                    for (int k = 0; k <= segs; k++) { double a = 2 * Math.PI * k / segs, x = r * Math.Sin(a), z = r * Math.Cos(a); V(cx + x * rx, cy + y * ry, cz + z * rz, x / rx, y / ry, z / rz, c); }
                }
                Net(at, rows + 1, segs);
            }
            // hair over the head: from its edge up to the crown. The edge is `front` from the crown over the brow and `back` behind (radians); long: below
            // the middle it hangs straight down. bald: how far from the crown it begins
            public void Hair(double front, double back, bool hang, double bald, int segs, int rows)
            {
                int at = N;
                for (int j = 0; j <= rows; j++)
                    for (int k = 0; k <= segs; k++)
                    {
                        double a = 2 * Math.PI * k / segs, w = TerraMath.SStep(.28, .56, (1 - Math.Cos(a)) / 2), low = front + (back - front) * w, top = Math.Min(bald, low), th = low + (top - low) * j / rows, s = .8 + .2 * Math.Min(1, 2.0 * j / rows);
                        double r = HAIR * (j == 0 || bald > 0 && j == rows ? .9 : .9 + .1 * Math.Min(1, (low - top) / .25)), y = Math.Cos(th) * r, q = Math.Sin(th) * r; if (hang && th > Math.PI / 2) { y = -HAIR * (th - Math.PI / 2); q = r * (1 + .06 * (th - Math.PI / 2)); }
                        V(q * Math.Sin(a), HEAD_Y + .004 + y, q * Math.Cos(a) - .004, Math.Sin(th) * Math.Sin(a), hang && th > Math.PI / 2 ? .1 : Math.Cos(th), Math.Sin(th) * Math.Cos(a), new[] { s, s, s });
                    }
                Net(at, rows + 1, segs);
            }
            public MeshData Done(string name) => new MeshData { name = name, n = N, pos = Pos.ToArray(), nor = Nor.ToArray(), col = Col.ToArray(), idx = Idx.ToArray() };
        }

        static readonly double[] ONE = { 1, 1, 1 }, DARK = { .035, .025, .02 }, LIP = { .42, .12, .1 }, NOSE = { .93, .78, .72 }, SHOE = { .28, .2, .15 };

        // a shirt to the hips with a belt; a dress to below the knees, its waist narrow
        public static MeshData Shirt()
        {
            var s = new Shape();
            s.Turned(new[] { new[] { .082, .045, .5 }, new[] { .08, .079, .75 }, new[] { .09, .084, .95 }, new[] { .128, .081, 1 }, new[] { .13, .0835, .3 }, new[] { .15, .0835, .3 }, new[] { .152, .081, 1 }, new[] { .215, .078, 1 }, new[] { .262, .069, 1 }, new[] { .29, .05, 1 }, new[] { .308, .03, .85 }, new[] { .318, .028, .7 } }, 12, .86);
            return s.Done("figure_shirt");
        }
        public static MeshData Dress()
        {
            var s = new Shape();
            s.Turned(new[] { new[] { .044, .06, .5 }, new[] { .04, .096, .75 }, new[] { .052, .1, 1.25 }, new[] { .062, .0985, 1.25 }, new[] { .064, .098, 1 }, new[] { .12, .086, 1 }, new[] { .165, .071, 1 }, new[] { .178, .07, 1 }, new[] { .222, .076, 1 }, new[] { .264, .067, 1 }, new[] { .29, .049, 1 }, new[] { .308, .03, 1.2 }, new[] { .318, .028, 1.2 } }, 12, .88);
            return s.Done("figure_dress");
        }
        // it hangs from the hip, which is its own origin; the toe forward
        public static MeshData Leg()
        {
            var s = new Shape(); s.Turned(new[] { new[] { -.078, .023, .85 }, new[] { -.035, .026, 1 }, new[] { .0, .028, 1 }, new[] { .02, .02, 1 } }, 7); s.Ball(0, -.0815, .012, .026, .0155, .04, 7, 4, SHOE); return s.Done("figure_leg");
        }
        // it hangs from the shoulder; the hand is a shape of its own, for it has the colour of the skin
        public static MeshData Arm()
        {
            var s = new Shape(); s.Turned(new[] { new[] { -.097, .017, .72 }, new[] { -.092, .0235, .8 }, new[] { -.05, .0225, 1 }, new[] { -.01, .024, 1 }, new[] { .013, .018, 1 }, new[] { .021, .004, 1 } }, 7); return s.Done("figure_arm");
        }
        public static MeshData Hand() { var s = new Shape(); s.Ball(0, -ARM + .004, 0, .0185, .021, .0185, 6, 4, ONE); return s.Done("figure_hand"); }
        public static MeshData Head()
        {
            var s = new Shape(); s.Ball(0, HEAD_Y, 0, .075, .075, .073, 12, 9, ONE);
            for (int q = -1; q <= 1; q += 2) { s.Ball(.027 * q, .386, .0665, .0088, .0135, .0065, 6, 4, DARK); s.Ball(.074 * q, .376, -.002, .011, .017, .014, 5, 4, NOSE); }
            s.Ball(0, .369, .0735, .0095, .0085, .0095, 6, 4, NOSE); s.Ball(0, .3465, .064, .0165, .0042, .0052, 6, 3, LIP); return s.Done("figure_head");
        }

        // the heads of hair: 0 short, 1 short with a beard, 2 a bald crown with a beard, 3 long, 4 a bun, 5 plaits, 6 a kerchief
        public const int HAIRS = 7, BEARD = 1, BALD = 2, LONG = 3, BUN = 4, PLAITS = 5, KERCHIEF = 6;
        public static MeshData Hair(int kind)
        {
            var s = new Shape();
            switch (kind)
            {
                case 0: s.Hair(.86, 1.95, false, 0, 14, 6); break;
                case BEARD: s.Hair(.86, 1.95, false, 0, 14, 6); Beard(s, .034); break;
                case BALD: s.Hair(.6, 2.0, false, 1.08, 14, 4); Beard(s, .05); break;
                case LONG: s.Hair(.84, 2.55, true, 0, 14, 7); break;
                case BUN: s.Hair(.84, 2.0, false, 0, 14, 6); s.Ball(0, .437, -.06, .034, .031, .031, 8, 6, ONE); break;
                case PLAITS:
                    s.Hair(.84, 2.0, false, 0, 14, 6);
                    for (int q = -1; q <= 1; q += 2) for (int k = 0; k < 3; k++) s.Ball((.079 + .004 * k) * q, .352 - .031 * k, -.026, .017 - .0022 * k, .02, .017 - .0022 * k, 6, 4, k == 2 ? new[] { .8, .8, .8 } : ONE);
                    break;
                default: s.Hair(.92, 2.5, true, 0, 14, 7); s.Ball(0, .3, -.088, .016, .013, .012, 6, 4, ONE); for (int q = -1; q <= 1; q += 2) s.Ball(.015 * q, .275, -.09, .01, .024, .006, 6, 4, new[] { .85, .85, .85 }); break;
            }
            return s.Done("figure_hair" + kind);
        }
        // round the mouth from ear to ear, longer under the chin
        static void Beard(Shape s, double down) { s.Ball(0, .3375 - down * .35, .036, .05, .022 + down * .5, .038, 9, 5, new[] { .9, .9, .9 }); s.Ball(0, .3565, .0705, .024, .0062, .008, 7, 4, ONE); }
    }
}
