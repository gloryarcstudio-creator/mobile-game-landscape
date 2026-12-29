// Step U1094: what hangs on the line behind the house (Core/Laundry). The page hangs five flat boards on a bar between two posts, a white, a blue and a red one side by side: seen from a walk past them they were signs
// without a word. Here a rope sags between two forked poles, and on it, each held by two pegs, are a sheet, a shirt, a pair of trousers, a child's dress and a towel, in folds.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public static readonly string[] WASHING = { "own_ld_sheet", "own_ld_shirt", "own_ld_trousers", "own_ld_dress", "own_ld_towel" };
        public const double ROPE_END = .3800, ROPE_Y = .4900, ROPE_SAG = .0180;
        // how high the rope is at a place between the poles
        public static double Rope(double x) { double u = Math.Min(1, Math.Abs(x) / ROPE_END); return ROPE_Y - ROPE_SAG * (1 - u * u); }

        static void Washline(Sculpt m)
        {
            double[] wood = C(.34, .205, .100), pale = C(.60, .42, .24), cord = C(.80, .74, .60);
            foreach (int s in new[] { -1, 1 })
            {
                double x = s * ROPE_END, lean = s * .0100; m.Stick(new[] { C(x + lean * .4, -.0400, 0), C(x + lean, .1500, .0016 * s), C(x + lean * .6, .3300, -.0012), C(x, .4640, 0) }, new[] { .0165, .0148, .0136, .0128 }, wood, t => .84 + .32 * t, 8);
                foreach (int q in new[] { -1, 1 }) m.Stick(new[] { C(x, .4560, 0), C(x + .0010, .4800, .0130 * q), C(x + .0016 * s, .5120, .0235 * q) }, new[] { .0098, .0086, .0070 }, wood, t => .95 + .35 * t, 7);      // the fork the rope lies in
                m.Stick(new[] { C(x + s * .0010, .0900, .0080 * s), C(x + s * .0110, .1040, .0250 * s), C(x + s * .0150, .1300, .0340 * s) }, new[] { .0056, .0046, .0036 }, wood, t => 1.05, 5);      // what is left of a branch
                m.Stick(new[] { C(x, .3400, 0), C(x + s * .1100, -.0200, 0) }, Even(2, .0078), wood, t => .8 + .3 * t, 6); for (int k = 0; k < 5; k++) { double a = k * 1.32 + s; Orb(m, C(x + .0270 * Math.Cos(a), .0030, .0270 * Math.Sin(a)), .0120 + .0030 * (k % 3), .0088, .0112, y => Lit(C(.42, .40, .37), .8 + .3 * y + .05 * (k % 2)), 7, 5); }
                m.Stick(new[] { C(x - .0135, ROPE_Y - .0135, 0), C(x, ROPE_Y - .0120, .0128), C(x + .0135, ROPE_Y - .0135, 0), C(x, ROPE_Y - .0150, -.0128), C(x - .0135, ROPE_Y - .0135, 0) }, Even(5, .0034), cord, t => 1, 5); m.Stick(new[] { C(x + .0100 * s, ROPE_Y - .0150, .0060), C(x + .0160 * s, ROPE_Y - .0420, .0085), C(x + .0135 * s, ROPE_Y - .0640, .0080) }, new[] { .0030, .0027, .0034 }, cord, t => .95, 5);      // its knot
            }
            const int N = 14; var way = new double[N + 1][]; for (int k = 0; k <= N; k++) { double x = -ROPE_END + 2 * ROPE_END * k / N; way[k] = C(x, Rope(x), 0); } m.Stick(way, Even(N + 1, .0034), cord, t => 1 + .06 * Math.Sin(t * 60), 6);
            foreach (double x in new[] { -.3680, .3640, .1010 }) Peg(m, x, Rope(x), pale);      // pegs that hold nothing
        }

        // a clothes peg astride the rope, at a height of the rope
        static void Peg(Sculpt m, double x, double y, double[] c)
        {
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(x, y + .0125, .0018 * s), C(x, y - .0010, .0046 * s), C(x, y - .0180, .0032 * s) }, new[] { .0026, .0030, .0024 }, c, t => 1.05 - .15 * t, 5); m.Stick(new[] { C(x - .0036, y + .0030, .0054), C(x + .0036, y + .0030, .0054) }, Even(2, .0013), C(.42, .43, .46), t => 1, 4);
        }

        // a garment laid double: its half width and how full it is at a part of its length, in folds that grow downwards; at: where a place of it is; paint: by the height and the side
        static void Garment(Sculpt m, int nu, int nv, Func<double, double> wide, double top, double low, Func<double, double> full, Func<double, double, double> fold, Func<double, double, int, double[]> paint, Func<double[], double[]> at = null)
        {
            foreach (int side in new[] { -1, 1 })
            {
                int from = m.Count, tri = m.Tri.Count;
                for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
                {
                    double u = 2.0 * i / nu - 1, t = (double)j / nv, y = top + (low - top) * t; var p = C(u * wide(t), y, side * full(t) * Math.Sqrt(Math.Max(0, 1 - u * u)) + fold(u, t)); if (at != null) p = at(p); var c = paint(u, t, side); m.Corner(p, C(0, 0, side), c, .90 + .14 * Math.Cos(u * 7 + t * 2 + side));
                }
                for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = from + j * (nu + 1) + i, b = a + 1, c = a + nu + 1, d = c + 1; m.Face(a, b, c); m.Face(b, d, c); }
                m.Light(from, tri);
            }
        }
        // turned about a point in the plane of the line, for a sleeve
        static Func<double[], double[]> Hung(double x, double y, double turn) { double c = Math.Cos(turn), s = Math.Sin(turn); return p => C(x + p[0] * c - p[1] * s, y + p[0] * s + p[1] * c, p[2]); }
        static double Folds(double u, double t, double deep, double many, double from) => deep * (.18 + .82 * t) * (Math.Sin(u * many + from) + .35 * Math.Sin(u * many * 2.3 + from * 2 + t * 3));

        // each hangs from 0, where the rope is, and swings about it
        static void HungSheet(Sculpt m)
        {
            double[] linen = C(.88, .84, .74), green = C(.17, .42, .24); double[] P(double t) => t > .79 && t < .86 || t > .89 && t < .91 ? green : linen; double Sag(double u, double t) => -.0060 * (1 - u * u) * (1 - t);
            Plate(m, 16, 20, (s, t) => { double u = s * 2 - 1; return C(u * .0930, .0035 - .1880 * t + Sag(u, t), .0040 * (1 - t) + Folds(u, t, .0060, 7.5, .4)); }, (s, t) => .0010, (s, t, up) => Lit(P(t), 1 + .05 * Math.Sin(s * 19)));
            Plate(m, 14, 7, (s, t) => { double u = s * 2 - 1; return C(u * .0905, .0035 - .0920 * t + Sag(u, t), -.0040 - .0030 * t + Folds(u, t * .5, .0060, 7.5, .4)); }, (s, t) => .0010, (s, t, up) => Lit(t > .70 && t < .80 ? green : linen, .94));
            foreach (int s in new[] { -1, 1 }) Peg(m, .0780 * s, .0020, C(.60, .42, .24)); for (int k = 0; k < 24; k++) { double u = -1 + 2 * (k + .5) / 24, z = Folds(u, 1, .0060, 7.5, .4); m.Stick(new[] { C(u * .0930, -.1840, z), C(u * .0930 + .0008, -.1930, z + .0006) }, new[] { .0012, .0009 }, linen, t => .95, 3); }
        }
        static void HungShirt(Sculpt m)
        {
            double[] ochre = C(.80, .47, .10), red = C(.60, .085, .050), light = C(.93, .86, .66); double[] P(double u, double t, int side) => t > .93 || side > 0 && u > .02 && u < .34 && t < .42 ? red : ochre;
            Garment(m, 14, 12, t => .0370 + .0050 * t + .0060 * Math.Sin(Math.PI * Math.Min(1, t * 1.4)), .0010, -.1290, t => .0060 + .0090 * t, (u, t) => Folds(u, t, .0030, 6, 1.1), P); double k3 = .0016;
            foreach (int s in new[] { -1, 1 })
            {
                Garment(m, 8, 9, t => .0150 - .0030 * t, 0, -.0900, t => .0060 + .0030 * t, (u, t) => .0030 * Math.Sin(t * 5 + s) + Folds(u, t, .0016, 4, s), (u, t, side) => t > .90 ? red : ochre, Hung(s * .0340, -.0100, s * .34));
                Peg(m, s * .0300, .0010, C(.60, .42, .24));
            }
            m.Stick(new[] { C(-.0170, .0020, .0060), C(0, -.0060, .0105), C(.0170, .0020, .0060) }, Even(3, .0044), red, t => 1, 6); for (int k = 0; k < 4; k++) Orb(m, C(.0068, -.0150 - .0120 * k, .0130 + k3 * k), .0022, .0022, .0014, y => light, 6, 4);
        }
        static void HungTrousers(Sculpt m)
        {
            double[] teal = C(.075, .30, .31), dark = C(.050, .215, .225), patch = C(.70, .50, .22);
            Garment(m, 14, 5, t => .0385 + .0040 * t, .0010, -.0470, t => .0070 + .0040 * t, (u, t) => Folds(u, t, .0016, 5, .3), (u, t, side) => t < .16 ? dark : teal);
            foreach (int s in new[] { -1, 1 })
            {
                Garment(m, 9, 11, t => .0205 - .0015 * t, .0060, -.0980, t => .0110 - .0010 * t, (u, t) => Folds(u, t, .0022, 4, s * 1.4) + .0040 * s * t, (u, t, side) => t > .92 ? dark : teal, Hung(s * .0208, -.0440, s * .045)); Peg(m, s * .0320, .0010, C(.60, .42, .24));
            }
            Plate(m, 4, 4, (s, t) => C(.0130 + .0180 * s, -.0890 - .0180 * t, .0135 + .0020 * Math.Sin(s * 3)), (s, t) => .0008, (s, t, up) => patch); for (int k = 0; k < 4; k++) { double x = k < 2 ? .0130 + .0180 * k : .0130 + .0180 * (3 - k), y = k == 0 || k == 3 ? -.0890 : -.1070; Orb(m, C(x, y, .0148), .0011, .0011, .0008, q => C(.93, .86, .66), 5, 3); }
        }
        static void HungDress(Sculpt m)
        {
            double[] rose = C(.78, .32, .34), cream = C(.93, .87, .74), deep = C(.60, .17, .20);
            Garment(m, 10, 4, t => .0235 + .0010 * t, .0010, -.0400, t => .0055 + .0025 * t, (u, t) => 0, (u, t, side) => rose); m.Stick(Ring(.0250, .0085, -.0400, 14), Even(15, .0030), cream, t => 1, 5);
            Garment(m, 24, 8, t => .0240 + .0270 * Math.Sqrt(t), -.0390, -.1080, t => .0080 + .0100 * t, (u, t) => Folds(u, t, .0048, 13, .8), (u, t, side) => t > .90 ? cream : t > .76 && t < .82 ? deep : rose);
            foreach (int s in new[] { -1, 1 }) { Garment(m, 6, 4, t => .0105 + .0010 * t, .0010, -.0230, t => .0060, (u, t) => 0, (u, t, side) => t > .80 ? cream : rose, Hung(s * .0215, -.0060, s * .62)); Peg(m, s * .0190, .0010, C(.60, .42, .24)); }
            for (int k = 0; k < 9; k++) { double u = -.72 + .18 * k, t = k % 2 == 0 ? .30 : .54, x = u * (.0240 + .0270 * Math.Sqrt(t)); Orb(m, C(x, -.0390 - .0690 * t, (.0080 + .0100 * t) * Math.Sqrt(1 - u * u) + Folds(u, t, .0048, 13, .8) + .0004), .0026, .0026, .0010, y => cream, 6, 4); }
        }
        static void HungTowel(Sculpt m)
        {
            double[] linen = C(.90, .86, .76), brick = C(.62, .150, .075), ochre = C(.80, .52, .16); double Z(double u, double t) => .0036 + Folds(u, t, .0034, 5.5, 2.2);
            Plate(m, 16, 22, (s, t) => { double u = s * 2 - 1; return C(u * .0500, .0030 - .1560 * t, Z(u, t)); }, (s, t) => .0011, (s, t, up) => t > .70 && t < .735 || t > .90 && t < .935 ? brick : linen); Plate(m, 12, 8, (s, t) => { double u = s * 2 - 1; return C(u * .0490, .0030 - .0700 * t, -.0036 - .0030 * t + Folds(u, t * .4, .0034, 5.5, 2.2)); }, (s, t) => .0011, (s, t, up) => t > .74 && t < .82 ? brick : Lit(linen, .95));
            for (int k = 0; k < 6; k++) { double u = -.80 + .32 * k, x = u * .0500, y = -.1560 * .8165 + .0030; foreach (int f in new[] { -1, 1 }) for (int q = 0; q < 2; q++) { double t = .8165, z = Z(u, t) + f * .0014, r = q == 0 ? .0072 : .0034; int a = m.Count; foreach (var p in new[] { C(x - r * .8, y, z + f * .0003 * q), C(x, y - r, z + f * .0003 * q), C(x + r * .8, y, z + f * .0003 * q), C(x, y + r, z + f * .0003 * q) }) m.Corner(p, C(0, 0, f), q == 0 ? brick : ochre, 1); m.Face(a, a + 1, a + 2); m.Face(a, a + 2, a + 3); } }      // the row of diamonds every mother sews
            foreach (int s in new[] { -1, 1 }) Peg(m, .0410 * s, .0020, C(.60, .42, .24)); for (int k = 0; k < 14; k++) { double u = -1 + 2 * (k + .5) / 14, z = Z(u, 1); m.Stick(new[] { C(u * .0500, -.1520, z), C(u * .0500 - .0010, -.1640, z + .0008) }, new[] { .0013, .0009 }, k % 3 == 1 ? brick : linen, t => .95, 3); }
        }
    }
}
