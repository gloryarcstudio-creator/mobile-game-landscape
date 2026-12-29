// Step U906: windows of the round huts under the palms (the houses of the warm land). Their models have a door and ten bare walls, which nobody saw under the wide thatch while the camera hung over the
// map; on a walk one goes round them. A frame of bamboo with a cross of thin canes, a mat of canes over it that is propped open like an awning, under the front ones a box of flowers and under the
// others a shelf. In the model's own space (y up, z toward the front); where the wall stands is asked of the model itself.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class HutWindows
    {
        public const double MIDDLE = -.11, LEVEL = .49, WIDE = .062, HIGH = .082;      // the hut's middle (z); the middle of the glass, half its width and height
        public static readonly double[] WALLS = { 54, -54, 126, -126 };                // which of the ten walls (degrees from the front): the door is in the first, the next but one has a window
        static double[] C(params double[] c) => c;
        static readonly double[] CANE = { .62, .40, .16 }, DARK = { .34, .19, .075 }, MAT = { .78, .55, .23 }, LEAF = { .12, .34, .07 }, PANE = { .0152, .0762, .1384 };
        static readonly double[][] BLOOMS = { C(.86, .11, .16), C(.96, .62, .08), C(.94, .80, .74) };

        public static bool Is(string key) { if (key.StartsWith("bld_")) key = key.Substring(4); return key == "palm_small" || key == "palm_large" || key == "palm_hall"; }
        public static bool Lit(double r, double g, double b) => r == PANE[0] && g == PANE[1] && b == PANE[2];      // the glass, which shines in the evening

        // walls: the corners of the model, three a triangle that looks outward
        public static void Make(float[] walls, List<double> pos, List<double> nor, List<double> col, List<int> tri) { var m = new Sculpt(pos, nor, col, tri); for (int k = 0; k < WALLS.Length; k++) Window(m, walls, WALLS[k] * Math.PI / 180, k); }

        static void Window(Sculpt m, float[] walls, double turn, int seed)
        {
            double nx = Math.Sin(turn), nz = Math.Cos(turn), low = Out(walls, nx, nz, LEVEL - .12), top = Out(walls, nx, nz, LEVEL + .12); if (double.IsNaN(low) || double.IsNaN(top)) return;
            // a: to the side, y: up from the middle of the glass, o: out of the wall, which leans
            double[] P(double a, double y, double o) { double d = low + (top - low) * (y + .12) / .24 + o; return C(nx * d + nz * a, LEVEL + y, MIDDLE + nz * d - nx * a); } double[] way = C(nx, 0, nz);
            void Cane(double[] a, double[] b, double r, double[] c, int sides = 6) => m.Stick(new[] { a, b }, new[] { r, r }, c, t => 1, sides);

            int g = m.Corner(P(-WIDE, -HIGH, .004), way, PANE); m.Corner(P(WIDE, -HIGH, .004), way, PANE); m.Corner(P(WIDE, HIGH, .004), way, PANE); m.Corner(P(-WIDE, HIGH, .004), way, PANE); m.Face(g, g + 1, g + 2); m.Face(g, g + 2, g + 3);
            Cane(P(0, -HIGH, .008), P(0, HIGH, .008), .0045, CANE, 5); Cane(P(-WIDE, .012, .009), P(WIDE, .012, .009), .0045, CANE, 5);
            foreach (int s in new[] { -1, 1 }) { Cane(P(s * WIDE, -HIGH - .016, .009), P(s * WIDE, HIGH + .012, .009), .0115, CANE); Cane(P(-WIDE - .024, s * HIGH, .013), P(WIDE + .024, s * HIGH, .013), .0115, CANE); }

            // the mat: canes side by side from the beam outward and a little down, and what props it
            const int CANES = 8; double[] Mat(double a, double t) => P(a, HIGH + .022 - .052 * t, .012 + .125 * t);
            for (int k = 0; k < CANES; k++) { double t = (k + .5) / CANES, l = WIDE + .020 + .006 * Sculpt.Dice(seed, k); Cane(Mat(-l, t), Mat(WIDE + .020 + .006 * Sculpt.Dice(seed + 7, k), t), .0098, k % 4 == 1 ? DARK : MAT, 5); }
            foreach (int s in new[] { -1, 1 }) Cane(Mat(s * (WIDE + .004), .86), P(s * (WIDE + .004), -HIGH + .010, .018), .0045, DARK, 5);

            double sill = -HIGH - .016; if (seed > 1) { Box(m, P, -WIDE - .022, WIDE + .022, sill - .012, sill, .040, CANE); return; }
            Box(m, P, -WIDE - .020, WIDE + .020, sill - .040, sill, .056, DARK);
            for (int k = 0; k < 7; k++)
            {
                double a = (k - 3) / 3.0 * WIDE, y = sill + .012 + .014 * Sculpt.Dice(seed + 3, k), o = .020 + .024 * (k % 2) + .006 * Sculpt.Dice(seed + 5, k); var at = P(a, y, o); Fowl.Ball(m, P(a, sill + .002, .030), C(.017, .013, .017), LEAF, 5, 3);
                var c = BLOOMS[(k + seed) % 3]; Fowl.Ball(m, at, C(.0125, .010, .0125), c, 6, 3);
            }
        }

        // a board on the wall: its front, top, underside and ends
        static void Box(Sculpt m, Func<double, double, double, double[]> P, double a0, double a1, double y0, double y1, double deep, double[] c)
        {
            double[] N(double a, double y, double o) { var q = P(a, y, o); var z = P(0, 0, 0); return Sculpt.Unit(Sculpt.Less(q, z)); }
            void Side(double[] n, params double[][] at) { int f = m.Count; foreach (var q in at) m.Corner(q, n, c); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            Side(N(0, 0, 1), P(a0, y0, deep), P(a1, y0, deep), P(a1, y1, deep), P(a0, y1, deep)); Side(C(0, 1, 0), P(a0, y1, 0), P(a1, y1, 0), P(a1, y1, deep), P(a0, y1, deep)); Side(C(0, -1, 0), P(a0, y0, 0), P(a1, y0, 0), P(a1, y0, deep), P(a0, y0, deep));
            Side(N(-1, 0, 0), P(a0, y0, 0), P(a0, y1, 0), P(a0, y1, deep), P(a0, y0, deep)); Side(N(1, 0, 0), P(a1, y0, 0), P(a1, y1, 0), P(a1, y1, deep), P(a1, y0, deep));
        }

        // how far from the hut's middle its wall stands there; NaN: nothing is there
        public static double Out(float[] walls, double nx, double nz, double y) { const double FROM = .62; double d = SwallowNest.Ray(walls, nx * FROM, y, MIDDLE + nz * FROM, -nx, 0, -nz, .3); return d < 0 ? double.NaN : FROM - d; }
    }
}
