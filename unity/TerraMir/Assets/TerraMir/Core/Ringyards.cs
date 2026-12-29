// Step U1069: the yard for ring tossing. The two smooth planks beside the sand are low fences of rounded pales between turned posts now, the pegs stand on turned feet painted in rings instead of brown heaps,
// and a rope pegged into the sand shows where to throw from.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Sailcream() => C(.84, .78, .62);

        // a low fence along z: q is the plank that lay there
        internal static void Paling(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z0 = q.Lo[2], z1 = q.Hi[2], low = q.Lo[1], top = q.Hi[1]; int out_ = x < 0 ? -1 : 1; const int POSTS = 4; double span = (z1 - z0 - .05) / (POSTS - 1); int seed = out_ * 11 + 40;
            for (int k = 0; k < POSTS; k++)
            {
                double z = z0 + .025 + k * span; Turn(m, new[,] { { .026, low - .012 }, { .026, top - .018 }, { .019, top - .010 }, { .019, top + .002 }, { .029, top + .008 }, { .029, top + .016 }, { .016, top + .022 }, { .025, top + .036 }, { .020, top + .050 }, { 0, top + .058 } }, 8, (u, w) => u < 4 ? Lit(HONEYWOOD, .92 + .10 * Sculpt.Dice(k, u + seed)) : u < 7 ? Sailcream() : LEAFGOLD, C(x, 0, z));
                if (k + 1 == POSTS) break;
                foreach (double y in new[] { low + .030, top - .034 }) Beam(m, C(x + out_ * .010, y, z + span / 2), C(.0065, .0095, span / 2 - .018), Lit(HONEYWOOD, 1.04), seed + k * 5 + (int)(y * 90));
                const int PALES = 7; double wide = (span - .056) / PALES; for (int i = 0; i < PALES; i++) Pale(z + .028 + wide * (i + .5), wide * .43, .004 + .010 * Math.Sin(Math.PI * (i + .5) / PALES) + .003 * (Sculpt.Dice(seed + k, i) - .5), i % 2 == 0 ? LAGOON : Sailcream(), .92 + .12 * Sculpt.Dice(seed + i, k));
            }
            // one board with a round head; more: how much higher than the plank was
            void Pale(double z, double half, double more, double[] c, double light)
            {
                const int N = 6; double y0 = low + .004, neck = top + more - half * .8; var line = new double[N + 3][]; line[0] = C(half, y0, 0); for (int i = 0; i <= N; i++) { double w = Math.PI * i / N; line[i + 1] = C(half * Math.Cos(w), neck + half * 1.05 * Math.Sin(w), 0); } line[N + 2] = C(-half, y0, 0);
                double In(int side) => x - out_ * .0015 + side * .0055; foreach (int side in new[] { -1, 1 })
                {
                    int f = m.Count; foreach (var p in line) { double e = .80 + .24 * Math.Min(1, (p[1] - y0) / .06); m.Corner(C(In(side), p[1], z + p[0]), C(side, 0, 0), c, light * e); } for (int i = 1; i + 1 < line.Length; i++) { if (side > 0) m.Face(f, f + i + 1, f + i); else m.Face(f, f + i, f + i + 1); }
                }
                for (int i = 0; i + 1 < line.Length; i++)
                {
                    double[] a = line[i], b = line[i + 1]; var n = Sculpt.Unit(C(0, a[0] - b[0], b[1] - a[1])); int f = m.Count; m.Corner(C(In(-1), a[1], z + a[0]), n, c, light * 1.10); m.Corner(C(In(1), a[1], z + a[0]), n, c, light * 1.10); m.Corner(C(In(-1), b[1], z + b[0]), n, c, light * 1.10); m.Corner(C(In(1), b[1], z + b[0]), n, c, light * 1.10); m.Face(f, f + 2, f + 1); m.Face(f + 1, f + 2, f + 3);
                }
            }
        }

        // the foot of a peg: a turned plate with painted rings, and a collar the peg is set in
        internal static void Ringfoot(Sculpt m, double x, double z)
        {
            var row = new[,] { { .100, .070 }, { .108, .080 }, { .108, .096 }, { .101, .104 }, { .086, .107 }, { .0855, .1072 }, { .066, .112 }, { .0655, .1122 }, { .050, .117 }, { .044, .124 }, { .036, .142 }, { .031, .164 }, { .038, .172 }, { .040, .182 }, { .034, .192 }, { .025, .196 } };
            Turn(m, row, 20, (k, w) => k < 5 ? Lit(HONEYWOOD, .90 + .05 * k) : k < 7 ? LAGOON : k < 9 ? Sailcream() : k < 12 ? Lit(HONEYWOOD, 1.06) : LEAFGOLD, C(x, 0, z));
        }

        // where one throws from: a rope over the sand between two wooden pegs
        internal static void Throwline(Sculpt m, double x0, double x1, double y, double z)
        {
            var line = new double[9][]; for (int i = 0; i < 9; i++) { double u = i / 8.0; line[i] = C(x0 + (x1 - x0) * u, y + .016 + .003 * Math.Sin(u * 17), z + .006 * Math.Sin(u * 9 + 1)); } Rope(m, line, .0100, C(.62, .11, .05), 22);
            foreach (double x in new[] { x0, x1 }) { Turn(m, new[,] { { .015, y - .010 }, { .014, y + .044 }, { .019, y + .048 }, { .019, y + .058 }, { .010, y + .066 }, { 0, y + .068 } }, 9, (k, w) => k < 2 ? Lit(HONEYWOOD, 1) : LAGOON, C(x, 0, z)); }
        }
    }
}
