// Step U1013: the down of the dandelions (Core/Dandelions). On a walk its clocks (Core/Blooms) were cages of white wire, and the parachutes on the wind hard white stars. Now both are small pictures that face the
// camera: a clock is a ball of many parachutes, each a ring of fine hairs on its beam, those behind seen between those before; one on the wind has its beam and its seed below. The left half of the
// picture is the clock, the right half the parachute. Red is how light a place is, alpha what there is.
using System;

namespace TerraMir.Core
{
    public static class Downs
    {
        public const int SIDE = 256;                                // of each half
        public const double ROUND = .90;                            // the clock's radius in its half, whose own is 1
        public const double CLOCK = Blooms.R * 1.12 / ROUND, SEED = .022;      // half the side of the square each is drawn on
        public const double UP = .008;                              // the middle of the parachute's square over the place of its seed
        public static bool Is(string mesh) => mesh == Blooms.CLOCK || mesh == Blooms.SEED;

        const int SEEDS = 150, HAIRS = 14;
        static double[] picture;                                    // light and alpha of every point, while it is painted

        // a thin line that covers what is behind it as far as it is there
        static void Line(int half, double x0, double y0, double x1, double y1, double thick, double light, double there)
        {
            double k = SIDE / 2.0, ax = (x0 + 1) * k, ay = (y0 + 1) * k, bx = (x1 + 1) * k - ax, by = (y1 + 1) * k - ay, l2 = Math.Max(1e-9, bx * bx + by * by), r = thick * k;
            for (int j = (int)Math.Max(1, Math.Min(ay, ay + by) - r - 1); j <= Math.Min(SIDE - 2, Math.Max(ay, ay + by) + r + 1); j++) for (int i = (int)Math.Max(1, Math.Min(ax, ax + bx) - r - 1); i <= Math.Min(SIDE - 2, Math.Max(ax, ax + bx) + r + 1); i++)
            {
                double px = i + .5 - ax, py = j + .5 - ay, t = Math.Max(0, Math.Min(1, (px * bx + py * by) / l2)), d = Math.Sqrt((px - t * bx) * (px - t * bx) + (py - t * by) * (py - t * by)), a = there * Math.Max(0, Math.Min(1, r + .5 - d)); if (a <= 0) continue;
                int at = (j * SIDE * 2 + half * SIDE + i) * 2; double was = picture[at + 1], now = was + a * (1 - was); picture[at] += (light - picture[at]) * a / now; picture[at + 1] = now;
            }
        }
        static void Spot(int half, double x, double y, double r, double light, double there) => Line(half, x, y, x, y, r, light, there);

        // rows from below upwards, 4 bytes a point
        public static byte[] Picture()
        {
            picture = new double[SIDE * SIDE * 4]; Clock(); Parachute(); var px = new byte[SIDE * SIDE * 8];
            for (int k = 0; k < SIDE * SIDE * 2; k++) { double a = picture[k * 2 + 1]; px[k * 4] = px[k * 4 + 1] = px[k * 4 + 2] = (byte)Math.Round(255 * (a > 0 ? Math.Max(0, Math.Min(1, picture[k * 2])) : .9)); px[k * 4 + 3] = (byte)Math.Round(255 * Math.Min(1, a)); }
            picture = null; return px;
        }

        static void Clock()
        {
            var seeds = new double[SEEDS][]; for (int k = 0; k < SEEDS; k++) { double y = 1 - 2 * (k + .5) / SEEDS, r = Math.Sqrt(1 - y * y), a = k * 2.399963; seeds[k] = new[] { r * Math.Cos(a), y, r * Math.Sin(a), k }; }
            Array.Sort(seeds, (p, q) => p[2].CompareTo(q[2])); bool heart = false;      // from behind to the front
            foreach (var d in seeds)
            {
                double near = d[2] * .5 + .5, light = .74 + .26 * near, far = ROUND * (.74 + .08 * Sculpt.Dice((int)d[3], 1301));
                if (!heart && d[2] > 0) { heart = true; Spot(0, 0, -.02, .15, .46, .95); Spot(0, -.02, .02, .10, .56, .9); }
                Line(0, d[0] * .13, d[1] * .13, d[0] * far, d[1] * far, .004, .62 + .2 * near, .20 + .35 * near);      // its beam
                double[] u = Math.Abs(d[1]) < .9 ? new[] { -d[2], 0, d[0] } : new[] { 0, d[2], -d[1] }; double l = Math.Sqrt(u[0] * u[0] + u[1] * u[1] + u[2] * u[2]); for (int q = 0; q < 3; q++) u[q] /= l; double vx = d[1] * u[2] - d[2] * u[1], vy = d[2] * u[0] - d[0] * u[2];
                for (int h = 0; h < HAIRS; h++)
                {
                    double a = 2 * Math.PI * (h + Sculpt.Dice((int)d[3], h + 1310) * .5) / HAIRS + d[3], size = ROUND * .235 * (.85 + .15 * Sculpt.Dice((int)d[3], h + 1330)), x = Math.Cos(a) * size, y = Math.Sin(a) * size, tip = far + ROUND * .10;
                    Line(0, d[0] * far, d[1] * far, d[0] * tip + u[0] * x + vx * y, d[1] * tip + u[1] * x + vy * y, .0042, light, .16 + .40 * near);
                }
                Spot(0, d[0] * far, d[1] * far, .012, light, .3 + .5 * near);
            }
        }

        // seen from the side: its hairs rise and spread like a shuttlecock, more of them before and behind
        static void Parachute()
        {
            const double KNOT = .10; Line(1, 0, -.72, 0, KNOT, .012, .72, .9);
            for (int k = 0; k < 4; k++) Spot(1, 0, -.90 + .05 * k, .026 + .012 * Math.Sin(k * 1.05), .34 + .03 * k, .95);      // the seed
            for (int h = 0; h < 30; h++)
            {
                double a = 2 * Math.PI * (h + .5 * Sculpt.Dice(h, 1350)) / 30, x = Math.Cos(a) * .86, y = KNOT + .46 + .20 * Math.Sin(a) + .10 * Sculpt.Dice(h, 1360), near = .5 - .5 * Math.Sin(a), mx = x * .55, my = KNOT + (y - KNOT) * .42;      // bent outwards
                Line(1, 0, KNOT, mx, my, .009, .86 + .14 * near, .42 + .34 * near); Line(1, mx, my, x, y, .008, .90 + .10 * near, .36 + .34 * near);
            }
            Spot(1, 0, KNOT, .035, .95, .9);
        }
    }
}
