// Step U799: an anthill of fir needles in place of a brown cone, the armadillo's fresh hole with the earth it threw out, the mouth of the ground squirrels' burrow with a worn rim. On the page the holes were flat
// black plates on the ground. As large as before, everything in its place, so that the ants still run up the slope of the hill.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Heaps
    {
        static readonly Dictionary<string, double[]> RIM = new Dictionary<string, double[]> { ["arm_hole"] = new[] { .30, .185, .092 }, ["xrs_hole"] = new[] { .56, .35, .135 }, [TURF] = new[] { .24, .15, .07 } };      // the earth round a hole
        const string HILL = "ah_mound", TURF = "pfn_hole", PIT = "kb_pit"; public static bool Is(string type) => type == HILL || type == PIT || RIM.ContainsKey(type);

        public static bool Shape(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); var parts = Sculpt.Split(p, c); Sculpt.Part big = null, dark = null; foreach (var q in parts) { if (big == null || q.Half(0) > big.Half(0)) big = q; if (dark == null || q.Col[0] + q.Col[1] < dark.Col[0] + dark.Col[1]) dark = q; } if (big == null) return false;
            if (type == HILL) { Hill(m, big.Half(0), big.Hi[1] - big.Lo[1], big.Lo[1]); return true; }
            if (type == PIT) { foreach (var q in parts) Hearth(m, q); return true; }
            var earth = RIM[type]; double r = big.Half(0), high = r * .17; Mouth(m, big.Mid(0), big.Mid(2), r, big.Half(2), big.Hi[1], high, dark.Col, earth, type.Length + type[0]);
            if (type == TURF) { for (int k = 0; k < 15; k++) { double w = 2 * Math.PI * (k + .7 * Sculpt.Dice(k, 31)) / 15, f = r * (1.16 + .34 * Sculpt.Dice(k, 32)); Courtyard.Tuft(m, Math.Cos(w) * f, 0, Math.Sin(w) * f, r * (.55 + .4 * Sculpt.Dice(k, 33)), 5, GRASS[k % 2], k); } return true; }      // the puffins dig in the turf: the soil shows at the mouth, grass hangs over it
            foreach (var q in parts) if (q != big) Thrown(m, q.Mid(0) + .22 * r, q.Mid(2), q.Half(0), q.Lo[1], r * .30, earth, 5); return true;
        }

        static readonly double[][] GRASS = { new[] { .13, .235, .035 }, new[] { .19, .29, .05 } };
        // the hearth of the fishermen: round stones, sticks burnt at one end, ash with coals in it
        static void Hearth(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 20) { Fittings.Pebble(m, new[] { q.Mid(0), q.Mid(1), q.Mid(2) }, .033, q.Col, q.Mid(0) * 41 + q.Mid(2) * 23); return; }
            if (q.Faces != 12) { Thrown(m, q.Mid(0), q.Mid(2), q.Half(0), 0, .016, q.Col, 9); return; }
            double lx = q.Half(0) - .012, lz = q.Half(2) - .012; if (lz < .02) lz = 0; double way = q.Mid(1) > .032 ? -1 : 1; Ornaments.Log(m, new[] { -lx, q.Mid(1), -lz * way }, new[] { lx, q.Mid(1) + .008, lz * way }, .0135, q.Mid(1) * 90);
        }

        const int AROUND = 24; static double Wave(double w, double seed) => .5 + .22 * Math.Sin(w * 2 + seed) + .16 * Math.Sin(w * 5 + seed * 1.7) + .12 * Math.Sin(w * 9 + seed * 2.3);
        // how far from the middle, how high, how light it is
        static readonly double[,] RINGS = { { .50, .05, .0 }, { .78, .16, .12 }, { .93, .55, .55 }, { 1.05, 1.0, 1.16 }, { 1.20, .72, 1.0 }, { 1.42, -.12, .90 } };
        static void Mouth(Sculpt m, double x, double z, double hx, double hz, double y, double high, double[] dark, double[] earth, double seed)
        {
            var black = new[] { dark[0] * .5, dark[1] * .5, dark[2] * .5 }; int from = m.Count + 1, first = m.Tri.Count, middle = m.Corner(new[] { x, y, z }, new double[] { 0, 1, 0 }, black);
            for (int r = 0; r < RINGS.GetLength(0); r++) for (int k = 0; k < AROUND; k++)
            {
                double w = 2 * Math.PI * k / AROUND, f = RINGS[r, 0] * (r == 0 ? 1 : .95 + .12 * Wave(w, seed)), light = RINGS[r, 2] * (.84 + .32 * Sculpt.Dice(k * 3 + r, seed)); var c = new double[3]; for (int i = 0; i < 3; i++) c[i] = black[i] * Math.Max(0, 1 - 2 * RINGS[r, 2]) + earth[i] * light;
                m.Corner(new[] { x + Math.Cos(w) * hx * f, y + high * RINGS[r, 1] * (r < 3 ? 1 : .55 + .8 * Wave(w, seed + 3)) + (r == 4 ? high * .3 * (Sculpt.Dice(k, seed + 7) - .5) : 0), z + Math.Sin(w) * hz * f }, new double[] { 0, 1, 0 }, c);
            }
            Knit(m, middle, from, RINGS.GetLength(0), AROUND); m.Light(middle, first);
        }
        static void Knit(Sculpt m, int middle, int from, int rings, int around)
        {
            for (int k = 0; k < around; k++) { int n = (k + 1) % around; m.Face(middle, from + k, from + n); for (int r = 1; r < rings; r++) { int a = from + (r - 1) * around + k, b = from + (r - 1) * around + n; m.Face(a, b, a + around); m.Face(b, b + around, a + around); } }
        }

        // earth thrown out of the hole: a low heap with clods on it
        static void Thrown(Sculpt m, double x, double z, double r, double y, double high, double[] earth, double seed)
        {
            double[] far = { .34, .64, .86, 1.04 }, up = { .92, .62, .26, -.12 }; int from = m.Count + 1, first = m.Tri.Count, middle = m.Corner(new[] { x, y + high, z }, new double[] { 0, 1, 0 }, earth, 1.1);
            for (int q = 0; q < far.Length; q++) for (int k = 0; k < AROUND; k++) { double w = 2 * Math.PI * k / AROUND, f = far[q] * (.86 + .24 * Wave(w, seed)); m.Corner(new[] { x + Math.Cos(w) * r * f, y + high * (up[q] + (q < 3 ? .26 * (Sculpt.Dice(k + q * 29, seed) - .5) : 0)), z + Math.Sin(w) * r * f }, new double[] { 0, 1, 0 }, earth, .82 + .36 * Sculpt.Dice(k * 5 + q, seed + 2)); }
            Knit(m, middle, from, far.Length, AROUND); m.Light(middle, first);
            for (int k = 0; k < 9; k++) { double w = k * 2.4, f = .25 + .75 * Sculpt.Dice(k, seed + 4), s = r * (.06 + .06 * Sculpt.Dice(k, seed + 5)); Clod(m, new[] { x + Math.Cos(w) * r * f, y + high * Math.Max(0, 1 - f) + s * .4, z + Math.Sin(w) * r * f }, s, earth, .78 + .4 * Sculpt.Dice(k, seed + 6), k); }
        }
        static void Clod(Sculpt m, double[] at, double s, double[] c, double light, int seed)
        {
            int from = m.Count, first = m.Tri.Count; const int N = 6; m.Corner(new[] { at[0], at[1] + s * .8, at[2] }, new double[] { 0, 1, 0 }, c, light * 1.1); for (int r = 0; r < 2; r++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * (k + r * .5) / N, f = s * (r == 0 ? .75 : 1) * (.8 + .4 * Sculpt.Dice(k + r * 7, seed)); m.Corner(new[] { at[0] + Math.Cos(w) * f, at[1] + s * (r == 0 ? .5 : -.3), at[2] + Math.Sin(w) * f }, new[] { Math.Cos(w), .4, Math.Sin(w) }, c, light); }
            Knit(m, from, from + 1, 2, N); m.Light(from, first);
        }

        // the anthill: a cone of soil under fir needles that lie this way and that, with a few openings the ants use, and twigs round its foot
        public const int NEEDLES = 420;
        static readonly double[][] STRAW = { new[] { .47, .30, .115 }, new[] { .36, .205, .075 }, new[] { .25, .135, .052 }, new[] { .56, .40, .18 }, new[] { .155, .20, .062 } }; static readonly double[] SOIL = { .20, .112, .047 }, HOLE = { .022, .012, .006 }, TWIG = { .17, .10, .05 };
        // how high the hill is so far from its middle (0..1): the cone the ants run on, as on the page, rounded at the top, and round it a low foot of fallen needles
        const double CONE = .8333;
        public static double Slope(double f) { if (f >= 1) return 0; double cone = 1 - f / CONE, foot = .15 * (1 - f), d = cone - foot; return .5 * (cone + foot + Math.Sqrt(d * d + .0012)) - .09 * Math.Max(0, 1 - f / .17) * Math.Max(0, 1 - f / .17); }
        static double[] On(double r, double high, double y, double w, double f, double over) { double x = Math.Cos(w), z = Math.Sin(w), l = Math.Sqrt(high * high + r * r * CONE * CONE); return new[] { x * r * f + x * high / l * over, y + high * Slope(f) + r * CONE / l * over, z * r * f + z * high / l * over }; }
        static void Hill(Sculpt m, double r, double high, double y)
        {
            double[] far = { .08, .17, .32, .50, .68, .80, .90, 1.0, 1.07 }; int from = m.Count + 1, first = m.Tri.Count, middle = m.Corner(new[] { 0, y + high * Slope(0), 0 }, new double[] { 0, 1, 0 }, SOIL, 1.1);
            for (int q = 0; q < far.Length; q++) for (int k = 0; k < AROUND; k++) { double w = 2 * Math.PI * k / AROUND, f = far[q] * (q > 5 ? .95 + .10 * Wave(w, 4) : 1); m.Corner(q == far.Length - 1 ? new[] { Math.Cos(w) * r * f, y - .03, Math.Sin(w) * r * f } : On(r, high, y, w, f, -.005 + .008 * (Sculpt.Dice(k + q * 31, 2) - .5)), new double[] { 0, 1, 0 }, SOIL, .72 + .5 * Sculpt.Dice(k * 3 + q, 6)); }
            Knit(m, middle, from, far.Length, AROUND); m.Light(middle, first); double tall = high / Math.Sqrt(high * high + r * r * CONE * CONE), wide = r * CONE / Math.Sqrt(high * high + r * r * CONE * CONE);
            for (int k = 0; k < NEEDLES; k++)
            {
                double f = Math.Sqrt((k + .5) / NEEDLES) * 1.04, w = k * 2.39996, lie = Sculpt.Dice(k, 11) * Math.PI, len = r * (.10 + .13 * Sculpt.Dice(k, 12)), thick = r * .0085 * (.8 + .5 * Sculpt.Dice(k, 13)), over = .004 + .007 * Sculpt.Dice(k, 14); double[] g = { Math.Cos(w) * tall, wide, Math.Sin(w) * tall }, side = { -Math.Sin(w), 0, Math.Cos(w) }, down = Rounding.Cross(side, g);
                var mid = f < 1 ? On(r, high, y, w, f, over) : new[] { Math.Cos(w) * r * f, y + .006, Math.Sin(w) * r * f }; var t = new double[3]; for (int i = 0; i < 3; i++) t[i] = side[i] * Math.Cos(lie) + down[i] * Math.Sin(lie) + g[i] * .22 * (Sculpt.Dice(k, 15) - .5); t = Sculpt.Unit(t); var b = Sculpt.Unit(Rounding.Cross(t, g));
                int straw = k % 13 == 0 ? 4 : (int)(Sculpt.Dice(k, 16) * 3.99); double light = .72 + .5 * Sculpt.Dice(k, 17); int at = m.Count; for (int e = -1; e <= 1; e += 2) for (int s = -1; s <= 1; s += 2) m.Corner(new[] { mid[0] + t[0] * len * .5 * e + b[0] * thick * s, mid[1] + t[1] * len * .5 * e + b[1] * thick * s, mid[2] + t[2] * len * .5 * e + b[2] * thick * s }, new[] { g[0] + b[0] * s * .5, g[1] + b[1] * s * .5, g[2] + b[2] * s * .5 }, STRAW[straw], light); m.Face(at, at + 1, at + 2); m.Face(at + 1, at + 3, at + 2);
            }
            double[,] doors = { { .42, .6, .050 }, { .58, 2.5, .042 }, { .30, 4.1, .038 }, { .70, 5.2, .046 } }; for (int d = 0; d < doors.GetLength(0); d++)
            {
                double f = doors[d, 0], w = doors[d, 1], s = doors[d, 2] * r / .36; double[] g = { Math.Cos(w) * tall, wide, Math.Sin(w) * tall }, side = { -Math.Sin(w), 0, Math.Cos(w) }, up = Rounding.Cross(g, side), mid = On(r, high, y, w, f, .016); int centre = m.Corner(mid, g, HOLE); for (int q = 0; q < 2; q++) for (int k = 0; k < 9; k++) { double v = 2 * Math.PI * k / 9, h = s * (q == 0 ? .62 : 1) * (.8 + .4 * Sculpt.Dice(k, d)), o = q == 0 ? 0 : -.012; m.Corner(new[] { mid[0] + (side[0] * Math.Cos(v) + up[0] * Math.Sin(v)) * h + g[0] * o, mid[1] + (side[1] * Math.Cos(v) + up[1] * Math.Sin(v)) * h + g[1] * o, mid[2] + (side[2] * Math.Cos(v) + up[2] * Math.Sin(v)) * h + g[2] * o }, g, q == 0 ? HOLE : SOIL); } Knit(m, centre, centre + 1, 2, 9);
            }
            for (int k = 0; k < 7; k++) { double w = k * .93 + .3, f = .80 + .22 * Sculpt.Dice(k, 21), a = w + 1.2 + Sculpt.Dice(k, 22), len = r * (.22 + .16 * Sculpt.Dice(k, 23)); var mid = f < 1 ? On(r, high, y, w, f, .014) : new[] { Math.Cos(w) * r * f, y + .012, Math.Sin(w) * r * f }; double[] d = { Math.Cos(a) * len * .5, 0, Math.Sin(a) * len * .5 }; m.Stick(new[] { new[] { mid[0] - d[0], mid[1] + .004, mid[2] - d[2] }, new[] { mid[0], mid[1] + .010, mid[2] + .006 }, new[] { mid[0] + d[0], mid[1] + .002, mid[2] + d[2] } }, new[] { .007, .008, .005 }, TWIG, t => .8 + .4 * Sculpt.Dice(k, 24), 5); }
        }
    }
}
