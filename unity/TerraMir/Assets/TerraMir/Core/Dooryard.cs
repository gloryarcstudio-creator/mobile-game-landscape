// Step U1026: four things of the yard that were boxes and boards. On the washing line flat rectangles were stuck to one string: now two ropes sag between the posts and a shirt, a sheet, socks, trousers,
// a towel and a dress hang on them by their pegs in soft folds and stir in the wind, the washing basket beside them. The bunting has pennants with a cream hem, posts with rings and ribbons. The
// kennel gets an arched door with a cushion behind it, a board with a bone, bargeboards, a proper bowl; the bird table a rim, seeds and two balls of suet. In the models' own space, y up.
// Core/Ornaments calls them and takes the page's parts away (`Goes`); `Dooryard.Sway` tells the wind (Shaders/Cladding) how far each corner goes.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Dooryard
    {
        public const double POST = .3850, LINE = .5900, SAG = .0320, APART = .0880;        // the washing: how far out its posts stand, how high the ropes hang there and how much less in the middle, how far they are from each other
        public const double MAST = .4000, STRING = .6880, DROOP = .0840;                   // the bunting in the same way
        public static double Rope(double x) => LINE - SAG * (1 - x * x / (POST * POST));
        public static double Bunting(double x) => STRING - DROOP * (1 - x * x / (MAST * MAST));

        // how far the wind moves a corner of a decoration, 1: as far as the edge of a flag; what hangs is still where it hangs
        public static double Sway(string type, double x, double y, double z)
        {
            if (type == "dec_34") { double under = Rope(x) - .0100 - y; return under > 0 && y > .20 && Math.Abs(x) < .3560 && Math.Abs(z) < .1500 ? Math.Min(1, under / .26) * .85 : 0; }
            if (type == "dec_36") { double at = Math.Abs(x), under = at < .3780 ? Bunting(x) - .0060 - y : z > .0190 ? STRING - .0100 - y : 0; return under > 0 && y > .40 ? Math.Min(1, under / .13) * .60 : 0; }
            if (type.EndsWith("_80")) return x > .0060 && y > .7800 && z < -.4000 ? Math.Min(1, x / .1350) * .55 : 0;      // step U1033: the pennant over the target
            if (type.EndsWith("_64")) return Math.Abs(x - .1700) < .0300 && y > .2600 && y < .5480 ? (.5480 - y) / .2900 * .22 : 0;      // step U1032: the sail under the chimes
            return 0;
        }
    }

    public static partial class Herds
    {
        static readonly double[] WASHED = { .900, .870, .780 }, BRICKSHIRT = { .720, .170, .080 }, JEANS = { .110, .220, .440 }, BUTTERCUP = { .880, .600, .130 }, ROSELINEN = { .760, .330, .340 };

        // a piece of cloth from the line down: xc its middle, half how wide it is from there at a height (0 above, 1 at the hem), high how long it is; the folds deepen toward the hem
        static void Linen(Sculpt m, double xc, double z, double high, Func<double, double> half, double folds, double deep, double own, Func<double, double, double[]> paint, int nu = 12, int nv = 8, Func<double, double> aside = null, double from = 0)
        {
            double Fold(double s, double t) => Math.Sin(2 * Math.PI * folds * s + own) * (.20 + .80 * t); Plate(m, nu, nv, (s, t) => { double x = xc + (aside == null ? 0 : aside(t)) + (2 * s - 1) * half(t); return C(x, Dooryard.Rope(xc + (2 * s - 1) * half(0)) * (1 - t) + Dooryard.Rope(xc) * t - .0020 - from - high * t, z + Fold(s, t) * deep); },
                (s, t) => .0021, (s, t, up) => Lit(paint(s, t), up == 0 ? .92 : .93 + .16 * Fold(s, t) * -up));
        }
        // the pegs that hold it
        static void Pegs(Sculpt m, double z, params double[] at) { foreach (double x in at) foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(x, Dooryard.Rope(x) + .0100, z + s * .0022), C(x, Dooryard.Rope(x) - .0150, z + s * .0058) }, new[] { .0036, .0030 }, C(.700, .470, .220), t => 1, 5); }

        internal static void Washing(Sculpt m)
        {
            const double P = Dooryard.POST, Z = Dooryard.APART; foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(s * P, 0, 0), C(s * P, .3200, 0), C(s * P, .6380, 0) }, new[] { .0205, .0180, .0160 }, HONEYWOOD, t => .84 + .18 * t, 9); Orb(m, C(s * P, .6460, 0), .0220, .0200, .0220, y => Lit(LAGOON, 1.1 + .3 * y), 10, 7); m.Stick(new[] { C(s * P, Dooryard.LINE - .0050, -.1120), C(s * P, Dooryard.LINE - .0050, .1120) }, Even(2, .0125), HONEYWOOD, t => 1, 8);
                foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(s * P, .4950, 0), C(s * P, Dooryard.LINE - .0120, e * .0740) }, Even(2, .0076), HONEYWOOD, t => .9, 6); Cobble(m, C(s * (P + e * .0260), .0060, e * .0220), .0300, .0170, .0270, C(.40, .37, .32), s * 3 + e); }
            }
            foreach (int e in new[] { -1, 1 }) { var way = new List<double[]>(); for (int k = 0; k <= 20; k++) { double x = P * (k / 10.0 - 1); way.Add(C(x, Dooryard.Rope(x), e * Z)); } Rope(m, way, .0034, HEMPEN, 34); foreach (int s in new[] { -1, 1 }) Orb(m, C(s * P, Dooryard.LINE, e * Z), .0170, .0085, .0120, y => HEMPEN, 9, 5); }
            // before: a shirt, a sheet with a hem of waves, two socks
            const double SHIRT = -.2150; Linen(m, SHIRT, Z, .1650, t => .0500 + .0050 * t, 1.5, .0070, .4, (s, t) => t < .10 && Math.Abs(s - .5) < .16 ? Lit(BRICKSHIRT, .55) : Math.Abs(s - .5) < .05 ? Mix(BRICKSHIRT, WASHED, .75) : t > .93 ? Lit(BRICKSHIRT, .82) : BRICKSHIRT);
            foreach (int e in new[] { -1, 1 }) Plate(m, 4, 5, (s, t) => { double a = .0460 + .0560 * t, w = (.5 - s) * (.0500 - .0100 * t); return C(SHIRT + e * (a - .0060 + .62 * w), Dooryard.Rope(SHIRT) - .0170 - .0780 * t + .60 * w, Z + .0050 * Math.Sin(3 * s + 2 * t)); }, (s, t) => .0021, (s, t, up) => t > .82 ? Mix(BRICKSHIRT, WASHED, .80) : Lit(BRICKSHIRT, .90 + .12 * s)); for (int k = 0; k < 4; k++) foreach (int e in new[] { -1, 1 }) Orb(m, C(SHIRT, Dooryard.Rope(SHIRT) - .0360 - .0300 * k, Z + e * .0050 + .0030), .0040, .0040, .0030, y => LAGOON, 6, 4); Pegs(m, Z, SHIRT - .0430, SHIRT + .0430);
            Linen(m, .0250, Z, .2480, t => .1120, 3.4, .0130, 1.1, (s, t) => t > .80 && t < .88 || t > .92 && t < .97 ? Mix(LAGOON, WASHED, .25) : WASHED, 26, 12); Pegs(m, Z, -.0800, .0250, .1300);
            foreach (double x in new[] { .2120, .2700 }) { Linen(m, x, Z, .0980, t => t < .70 ? .0150 : .0150 + .0110 * Math.Sin((t - .70) / .30 * 2.6), .5, .0030, x * 30, (s, t) => t < .14 || t > .40 && t < .52 ? WASHED : BUTTERCUP, 5, 14, t => t < .66 ? 0 : .0130 * Math.Min(1, (t - .66) / .2)); Pegs(m, Z, x); }
            // behind: trousers, a striped towel, a child's dress, a kerchief
            const double TROUSERS = -.2350; Linen(m, TROUSERS, -Z, .0560, t => .0540, .8, .0040, 2.2, (s, t) => t < .30 ? Lit(JEANS, .72) : JEANS, 10, 4); foreach (int e in new[] { -1, 1 }) Linen(m, TROUSERS + e * .0275, -Z, .1560, t => .0262 - .0030 * t, 1, .0060, e + 2.4, (s, t) => t > .92 ? Mix(JEANS, WASHED, .5) : Math.Abs(s - .5) < .1 ? Lit(JEANS, 1.18) : JEANS, 6, 7, t => e * .0050 * t, .0520); Pegs(m, -Z, TROUSERS - .0460, TROUSERS + .0460);
            Linen(m, -.0750, -Z, .1720, t => .0560, 1.6, .0080, .2, (s, t) => (int)(t * 8.99) % 3 == 1 ? ROSELINEN : WASHED, 12, 18); Pegs(m, -Z, -.1220, -.0280);
            const double DRESS = .0960; Linen(m, DRESS, -Z, .1980, t => t < .34 ? .0400 - .0100 * t / .34 : .0300 + .0480 * Math.Pow((t - .34) / .66, .8), 2.5, .0110, .9, (s, t) => t < .08 && Math.Abs(s - .5) < .22 ? Lit(BUTTERCUP, .55) : t > .32 && t < .40 ? LAGOON : t > .90 ? WASHED : BUTTERCUP, 16, 12); Pegs(m, -Z, DRESS - .0320, DRESS + .0320);
            Linen(m, .2650, -Z, .1080, t => .0580 * (1 - t) + .0030, .9, .0050, 1.7, (s, t) => Math.Abs(s - .5) > .36 - .1 * t ? WASHED : Mix(LAGOON, WASHED, .12), 10, 6); Pegs(m, -Z, .2150, .3150);
            // the basket with what is not hung yet
            Posed(m, C(.1500, 0, .2100), C(0, 1, 0), C(.2, 0, 1), q => { Basket(q, Bowed(.0720, .0900, 0, .0720, .04), 5, 17, WITHY, WITHYDARK, .0060, 0, 0, 0, 3401); Rumple(q, C(-.0200, .0560, .0120), .0600, .0290, .0520, WASHED, 91); Rumple(q, C(.0360, .0580, -.0220), .0400, .0270, .0360, ROSELINEN, 92); foreach (int s in new[] { -1, 1 }) Rope(q, new List<double[]> { C(s * .0880, .0620, -.0220), C(s * .1020, .0880, -.0120), C(s * .1050, .0950, 0), C(s * .1020, .0880, .0120), C(s * .0880, .0620, .0220) }, .0042, WITHYDARK, 6); });
        }

        internal static void Pennants(Sculpt m)
        {
            const double P = Dooryard.MAST; double[][] paint = { BRICKSHIRT, BUTTERCUP, LAGOON, ROSELINEN, JEANS }; foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(s * P, 0, 0), C(s * P, .3600, 0), C(s * P, .7180, 0) }, new[] { .0200, .0178, .0160 }, C(.840, .790, .690), t => .94 + .06 * t, 10); foreach (double y in new[] { .1500, .2100, .5600, .6200 }) m.Stick(new[] { C(s * P, y, 0), C(s * P, y + .0260, 0) }, Even(2, .0206), LAGOON, t => 1.2, 10); Orb(m, C(s * P, .7360, 0), .0250, .0250, .0250, y => Lit(GILDING, .92 + .2 * y), 12, 8);
                for (int k = 0; k < 4; k++) { double w = k * 1.571 + .5; Cobble(m, C(s * P + .0310 * Math.Cos(w), .0060, .0310 * Math.Sin(w)), .0230, .0150, .0210, C(.40, .37, .32), k + s); }
                // a bow with two ends
                foreach (int e in new[] { -1, 1 }) { Posed(m, C(s * P + e * .0200, .6920, .0230), C(e, .45, 0), C(0, 0, 1), q => Orb(q, C(0, 0, 0), .0110, .0210, .0070, y => Lit(BRICKSHIRT, 1.05 + .1 * y), 10, 6)); double lean = e * .0240; Plate(m, 2, 6, (u, t) => C(s * P + lean * t + (u - .5) * .0170, .6860 - .1150 * t, .0240 + .0070 * Math.Sin(t * 5 + e)), (u, t) => .0016, (u, t, up) => Lit(BRICKSHIRT, .95 + .15 * Math.Sin(t * 5 + e))); }
                Orb(m, C(s * P, .6920, .0250), .0085, .0085, .0070, y => BRICKSHIRT, 8, 5);
            }
            var way = new List<double[]>(); for (int k = 0; k <= 24; k++) { double x = P * (k / 12.0 - 1); way.Add(C(x, Dooryard.Bunting(x), 0)); } Rope(m, way, .0036, HEMPEN, 38); const int N = 9; for (int n = 0; n < N; n++)
            {
                // a cream one and a smaller coloured one on both its sides, so that its hem has clean edges
                double xc = (n - (N - 1) / 2.0) * .0830; var c = paint[n % paint.Length]; void Flag(double wide, double from, double to, double thick, double[] own) => Plate(m, 5, 4, (s, t) => { double x = xc + (2 * s - 1) * (wide * (1 - t) + .0012), down = from + (to - from) * t; return C(x, Dooryard.Bunting(x) * (1 - t) + Dooryard.Bunting(xc) * t - .0020 - down, .0050 * Math.Sin((x - xc) * 60 + n) * down / .1); }, (s, t) => thick, (s, t, up) => Lit(own, 1 + .08 * Math.Sin(s * 5 + n) * up));
                Flag(.0370, 0, .1040, .0016, WASHED); Flag(.0250, .0100, .0800, .0026, c);
                foreach (double e in new[] { -.0300, .0300 }) Orb(m, C(xc + e, Dooryard.Bunting(xc + e), 0), .0060, .0060, .0060, y => WASHED, 7, 4);
            }
        }

        // the kennel, its front toward +z: walls to y .29, the gable to .43, the roof's ridge at .461
        internal static void KennelTrim(Sculpt m)
        {
            const double W = .0680, SPRING = .1420, TOP = .2100, F = .2020; double Wide(double y) => y < SPRING ? W : W * Math.Sqrt(Math.Max(0, 1 - Math.Pow((y - SPRING) / (TOP - SPRING), 2)));
            Plate(m, 2, 16, (s, t) => { double y = .0300 + (TOP - .0300) * (1 - Math.Pow(1 - t, 1.7)); return C((2 * s - 1) * Wide(y), y, F); }, (s, t) => .0010, (s, t, up) => C(.030, .016, .009)); var arch = new List<double[]> { C(-W - .0040, .0300, F + .0010) }; for (int k = 0; k <= 12; k++) { double w = Math.PI * (1 - k / 12.0); arch.Add(C((W + .0040) * Math.Cos(w), SPRING + (TOP - SPRING + .0040) * Math.Sin(w), F + .0010)); } arch.Add(C(W + .0040, .0300, F + .0010));
            m.Stick(arch, Even(arch.Count, .0100), WASHED, t => .96, 7); Rumple(m, C(0, .0360, F - .0080), .0560, .0260, .0300, LAGOON, 95); foreach (int e in new[] { -1, 1 }) Orb(m, C(e * .0500, .0440, F + .0140), .0085, .0085, .0085, y => BUTTERCUP, 8, 5);
            // a board with a bone over the door, a round window under the ridge
            Beam(m, C(0, .2580, F + .0030), C(.0720, .0190, .0050), LAGOON, 97, 2, .5); Bone(m, C(0, .2580, F + .0110), C(1, 0, 0), .0880, .0060); m.Stick(Ringed(C(0, .3520, .1920), .0240, 18), Even(19, .0055), WASHED, t => 1, 6); Posed(m, C(0, .3520, .1905), C(0, 0, 1), null, q => Turn(q, new[,] { { .0230, 0 }, { .0230, .0010 }, { 0, .0012 } }, 18, (k, w) => C(.030, .016, .009)));
            // bargeboards on both gables, the ridge; its red is the roof's own, so that it is painted with it
            foreach (int e in new[] { -1, 1 }) foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(0, .4680, e * .2380), C(s * .1050, .3760, e * .2380), C(s * .2060, .2860, e * .2380) }, new[] { .0085, .0085, .0085 }, WASHED, t => 1, 6); m.Stick(new[] { C(0, .4650, -.2440), C(0, .4650, .2440) }, Even(2, .0135), C(.580, .090, .050), t => 1, 8); foreach (int e in new[] { -1, 1 }) Orb(m, C(0, .4680, e * .2480), .0170, .0170, .0130, y => GILDING, 10, 6);
            // the bowl, and a bone that was not finished
            Posed(m, C(.2000, 0, .3200), C(0, 1, 0), null, q => { Turn(q, new[,] { { 0, .0020 }, { .0560, .0020 }, { .0600, .0060 }, { .0560, .0240 }, { .0560, .0240 }, { .0530, .0330 }, { .0530, .0330 }, { .0520, .0420 }, { .0490, .0440 }, { .0460, .0400 }, { .0430, .0280 }, { 0, .0260 } }, 22, (k, w) => k == 4 || k == 5 ? WASHED : k > 9 ? C(.200, .095, .040) : JEANS); for (int k = 0; k < 16; k++) { double w = k * 2.39996, r = .0330 * Math.Sqrt((k + .5) / 16); Orb(q, C(r * Math.Cos(w), .0320 + .0040 * (1 - r / .0330), r * Math.Sin(w)), .0085, .0065, .0085, y => Lit(C(.420, .210, .085), .8 + .4 * Sculpt.Dice(k, 7)), 6, 4); } });
            Bone(m, C(-.1600, .0090, .3050), C(1, 0, .55), .0900, .0080);
        }
        static double[][] Ringed(double[] o, double r, int n) { var at = new double[n + 1][]; for (int k = 0; k <= n; k++) { double w = 2 * Math.PI * (k % n) / n; at[k] = C(o[0] + r * Math.Cos(w), o[1] + r * Math.Sin(w), o[2]); } return at; }
        static void Bone(Sculpt m, double[] o, double[] along, double length, double r)
        {
            along = Sculpt.Unit(along); double l = length / 2 - r; var side = Math.Abs(along[1]) < .5 && Math.Abs(along[2]) < .1 ? C(0, 1, 0) : Sculpt.Unit(C(-along[2], 0, along[0])); m.Stick(new[] { Plus(o, along, -l), Plus(o, along, l) }, Even(2, r), WASHED, t => 1.05, 7);
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Orb(m, Plus(Plus(o, along, s * l), side, e * r * 1.05), r * 1.35, r * 1.35, r * 1.35, y => Lit(WASHED, 1.05), 8, 6);
        }

        // the bird table: the board .15 by .19 at y .623, the roof from .743 on
        internal static void FeederTrim(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .1500, .6300, 0), C(.0060, .0150, .1960), HONEYWOOD, 111 + s, 2, .4); Beam(m, C(0, .6300, s * .1900), C(.1500, .0150, .0060), HONEYWOOD, 113 + s, 2, .4); m.Stick(new[] { C(0, .4900, 0), C(s * .0980, .5960, 0) }, Even(2, .0085), HONEYWOOD, t => .85, 6); m.Stick(new[] { C(0, .4900, 0), C(0, .5960, s * .1200) }, Even(2, .0085), HONEYWOOD, t => .85, 6); }
            Turn(m, new[,] { { .1130, .6225 }, { .0980, .6300 }, { .0600, .6400 }, { .0200, .6450 }, { 0, .6460 } }, 22, (k, w) => Lit(C(.560, .360, .110), .84 + .30 * Sculpt.Dice(k * 7, Math.Round(w * 3.5))), (k, w) => 1 + .06 * Math.Sin(w * 3 + 1), 1.32);
            for (int k = 0; k < 44; k++) { double w = k * 2.39996, r = Math.Sqrt((k + .5) / 44), y = .6460 - .0200 * r * r; bool dark = k % 3 == 0; double turn = k * 1.7; Posed(m, C(.1020 * r * Math.Cos(w), y, .1360 * r * Math.Sin(w)), C(Math.Cos(turn), .25, Math.Sin(turn)), null, q => Orb(q, C(0, 0, 0), .0042, .0086, .0036, v => dark ? C(.060, .045, .040) : k % 3 == 1 ? C(.800, .560, .200) : C(.720, .660, .520), 6, 4)); }
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(0, .8600, s * .1550), C(s * .02, .8000, s * .1680), C(s * .02, .7520, s * .1700) }, Even(3, .0018), HEMPEN, t => 1, 4); Orb(m, C(s * .02, .7300, s * .1700), .0230, .0250, .0230, y => Mix(C(.700, .560, .340), C(.300, .190, .090), Sculpt.Dice(Math.Round(y * 6), s) * .6), 11, 8); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(0, .8640, s * .1520), C(e * .1840, .7440, s * .1520) }, Even(2, .0070), WASHED, t => 1, 6); }
            m.Stick(new[] { C(0, .8600, -.1580), C(0, .8600, .1580) }, Even(2, .0105), C(.580, .090, .050), t => 1, 8);
        }
    }
}
