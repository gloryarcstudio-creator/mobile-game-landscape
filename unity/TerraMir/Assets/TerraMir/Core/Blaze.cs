// Step U841: the fire of the pits and of the old places (the page has three cones one in another). Seven tongues lean together about a tall one, each a drop drawn out and curled,
// pale at the logs, orange above, red at the tips. It is as wide and as high as the page's (.10 and .32 above y = .04), so that its matrix (FirePits.Flame) stays as it is.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Blaze
    {
        public const double LOW = .04, HIGH = .36, WIDE = .10; const int TONGUES = 8, ROUND = 7, ROWS = 7;
        static readonly double[] HOT = { 1, .78, .30 }, WARM = { 1, .42, .06 }, TIP = { .84, .11, .02 };
        static double[] Paint(double t) { double[] a = t < .45 ? HOT : WARM, b = t < .45 ? WARM : TIP; double k = t < .45 ? t / .45 : (t - .45) / .55; var q = new double[3]; for (int i = 0; i < 3; i++) q[i] = a[i] + (b[i] - a[i]) * k; return q; }

        public static bool Make(List<double> pos, List<double> nor, List<double> col, List<int> tri) { Light(new Sculpt(pos, nor, col, tri), 0, 0, 0, 1); return true; }
        // the fire over (x, z), y is where its own nought is, size 1 as in a pit
        public static void Light(Sculpt m, double x, double y, double z, double size)
        {
            for (int q = 0; q < TONGUES; q++)
            {
                double way = q * 2.39996, far = q == 0 ? 0 : WIDE * (.52 + .26 * TerraMath.Hash(q, 3)), tall = (HIGH - LOW) * (q == 0 ? 1 : .46 + .38 * TerraMath.Hash(q, 7)), wide = WIDE * (q == 0 ? .54 : .38 + .10 * TerraMath.Hash(q, 5)), curl = q == 0 ? .5 : 1.2, co = Math.Cos(way), si = Math.Sin(way); int from = m.Count, first = m.Tri.Count;
                for (int u = 0; u <= ROWS; u++) for (int k = 0; k < ROUND; k++)
                {
                    double t = (double)u / ROWS, w = 2 * Math.PI * k / ROUND, r = wide * Math.Sin(Math.PI * Math.Pow(.16 + .84 * t, .72)) * (u == ROWS ? 0 : 1), lean = far * (1 - .55 * t) + wide * .35 * Math.Sin(t * 5) * t, turn = wide * curl * t * t;
                    m.Corner(new[] { x + size * (co * lean - si * turn + Math.Cos(w) * r), y + size * (LOW + tall * t), z + size * (si * lean + co * turn + Math.Sin(w) * r) }, new[] { Math.Cos(w), .35, Math.Sin(w) }, Paint(Math.Min(1, t * (q == 0 ? 1 : .55 + tall / (HIGH - LOW) * .6))));
                }
                for (int u = 0; u < ROWS; u++) for (int k = 0; k < ROUND; k++) { int a = from + u * ROUND + k, b = from + u * ROUND + (k + 1) % ROUND; m.Face(a, a + ROUND, b); m.Face(b, a + ROUND, b + ROUND); }
                m.Light(from, first);
            }
        }
    }
}
