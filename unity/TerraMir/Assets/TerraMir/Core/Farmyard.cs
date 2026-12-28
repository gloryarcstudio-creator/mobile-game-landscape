// The yard of the animals and the water mill (step U1037), in place of the page's boxes: the rabbits' hutch on legs under a shingled roof, with a window of wire, a ramp to its
// door and a fence of poles round the pen; the goat's peg with an iron ring, a hollowed log of water and hay inside the round it walks; the log mill on a footing of stones with a lit
// window, sacks and a tub of grain, its wheel of two rims with sixteen paddles. Everything keeps to the places of the page, where Core/Pens and Core/Waterwheel work.
using System;

namespace TerraMir.Core
{
    // where things of these decorations are
    public static class Farmyard
    {
        public const double PANE_X = .1250, PANE_Y = .2350, PANE_Z = .4060, PANE = .78;      // the mill's window, how large it is against that of the bath house
        public const double DOOR_X = -.2000, DOOR_Z = -.0920, FENCE = .4300;                 // the hutch's door; the fence round the pen
        public const double TROUGH_Z = -.1700, INNER = .2650;                                 // the water of the goat, and how far from the peg things may stand: it walks at .38
    }

    static partial class Herds
    {
        static readonly double[] GRAIN = { .780, .520, .160 }, MILLSTONE = { .400, .385, .350 }, WETOAK = { .185, .105, .045 }, MOSSY = { .125, .165, .050 };

        // ---- the hutch: the rabbits go in and out at (-.20, -.02)
        internal static void HutchTrim(Sculpt m)
        {
            const double X0 = -.3450, X1 = -.0550, Z0 = -.3100, Z1 = -.0900, XM = (X0 + X1) / 2, ZM = (Z0 + Z1) / 2; Beam(m, C(XM, .0600, ZM), C(.1450, .0070, .1120), OAKEN, 1801, 4, .3); Beam(m, C(XM, .1420, ZM - .0060), C(.1330, .0740, .0960), C(.150, .085, .035), 1802, 1, .05);
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Beam(m, C(XM + s * .1420, e > 0 ? .1130 : .1300, ZM + e * .1080), C(.0100, e > 0 ? .1130 : .1300, .0100), Lit(HONEYWOOD, .9), 1803 + s + 3 * e, 2);
            for (int k = 0; k < 3; k++)
            {
                double y = .0900 + .0500 * k; foreach (int s in new[] { -1, 1 }) Beam(m, C(XM + s * .1410, y, ZM), C(.0060, .0240, .0990), Lit(HONEYWOOD, .86 + .28 * Sculpt.Dice(k, 1811 + s)), 1812 + k + 4 * s, 2, .2);
                Beam(m, C(XM, y + .0050, Z0), C(.1330, .0240, .0060), Lit(HONEYWOOD, .86 + .28 * Sculpt.Dice(k, 1821)), 1822 + k, 2, .2); if (k < 2) { Beam(m, C(-.2980, y, Z1), C(.0350, .0240, .0060), Lit(HONEYWOOD, 1.0 + .2 * k), 1826 + k, 2, .2); Beam(m, C(-.1470, y, Z1), C(.0080, .0240, .0060), Lit(HONEYWOOD, 1.1), 1828 + k, 2, .2); } else Beam(m, C(-.2350, y + .0060, Z1), C(.0980, .0200, .0060), Lit(HONEYWOOD, 1.1), 1830, 2, .2);
            }
            // the door with a round top, its ramp, a carrot over it
            Beam(m, C(Farmyard.DOOR_X - .0080, .1130, Z1 - .0010), C(.0540, .0460, .0030), CHARRED, 1831, 1, .05); var arch = new double[11][]; for (int k = 0; k <= 10; k++) { double w = Math.PI * k / 10, x = Farmyard.DOOR_X - .0080 - .0520 * Math.Cos(w); arch[k] = k == 0 || k == 10 ? C(x, .0700, Z1 + .0060) : C(x, .1080 + .0480 * Math.Sin(w), Z1 + .0060); } m.Stick(arch, Even(11, .0062), WASHED, t => 1, 6);
            Posed(m, C(Farmyard.DOOR_X - .0080, .0340, Z1 + .0420), Sculpt.Unit(C(0, .0860, .0660)), C(0, -.0660, .0860), q => { Beam(q, C(0, 0, 0), C(.0400, .0040, .0560), Lit(HONEYWOOD, 1.1), 1833, 3, .3); for (int k = 0; k < 4; k++) Beam(q, C(0, .0050, -.0400 + .0250 * k), C(.0370, .0025, .0035), OAKEN, 1834 + k, 1); });
            Posed(m, C(-.1800, .1960, Z1 + .0110), C(0, 0, 1), C(-1, 0, .02), q => Ornaments.Put(q, HeldCarrot, C(0, 0, 0), 1.05));
            // the window: straw behind crossed wires in a painted frame
            double wx = -.1010, wy = .1260, hx = .0360, hy = .0560; Beam(m, C(wx, wy, Z1 - .0040), C(hx, hy, .0030), C(.260, .165, .060), 1841, 1, .05); for (int k = 0; k < 16; k++) { double x = wx - .0320 + .0043 * k, high = .0400 + .0380 * Sculpt.Dice(k, 1842); m.Stick(new[] { C(x, wy - hy, Z1 + .0010), C(x + .0100 * (Sculpt.Dice(k, 1843) - .5), wy - hy + high, Z1 + .0015) }, new[] { .0022, .0012 }, STRAWGOLD, t => .9 + .3 * Sculpt.Dice(k, 1844), 4); }
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 5; k++) { double u = -1 + .5 * k, a = Math.Max(-1, u - .5), b = Math.Min(1, u + .5); m.Stick(new[] { C(wx + hx * a, wy + s * hy * (a - u) * 2, Z1 + .0045), C(wx + hx * b, wy + s * hy * (b - u) * 2, Z1 + .0045) }, Even(2, .0011), TINNED, t => 1.1, 4); }
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(wx + s * (hx + .0040), wy, Z1 + .0050), C(.0055, hy + .0090, .0055), Lit(LAGOON, 1.5), 1846 + s, 1); Beam(m, C(wx, wy + s * (hy + .0040), Z1 + .0050), C(hx, .0055, .0055), Lit(LAGOON, 1.5), 1849 + s, 1); }
            // one slope of shingles, down to the front
            double[] low = C(0, .2280, -.0480), run = Sculpt.Less(C(0, .2780, -.3420), low); double len = Math.Sqrt(run[1] * run[1] + run[2] * run[2]); run = Sculpt.Unit(run); var up = C(0, -run[2], run[1]); double[] On(double x, double t, double h) => C(x, low[1] + run[1] * len * t + up[1] * h, low[2] + run[2] * len * t + up[2] * h);
            Posed(m, On(XM, .5, -.0060), up, run, q => Beam(q, C(0, 0, 0), C(.1680, .0055, len / 2), Lit(HONEYWOOD, .85), 1852, 3)); Shakes(m, On, XM - .1730, XM + .1730, 5, 7, k => Lit(LAGOON, 1.05 + .50 * Sculpt.Dice(k, 1853))); foreach (int s in new[] { -1, 1 }) Posed(m, On(XM + s * .1750, .5, .0010), up, run, q => Beam(q, C(0, 0, 0), C(.0045, .0120, len / 2 + .0050), CHINA, 1855 + s, 1));

            // the pen: posts with cut tops, two rows of poles that lie on them, crooked as they grew
            const double F = Farmyard.FENCE; for (int k = 0; k < 8; k++) { double w = k * Math.PI / 4, x = Math.Round(Math.Cos(w)) * F, z = Math.Round(Math.Sin(w)) * F; Timber(m, C(x, -.0200, z), C(x + .0030 * Math.Sin(k * 2.1), .1620 + .0120 * Sculpt.Dice(k, 1861), z), .0155, .0135, 1862 + k, null, .07, 9); }
            for (int side = 0; side < 4; side++) for (int r = 0; r < 2; r++)
                {
                    double y = .0660 + .0600 * r, o = F + .0170 * (r == 0 ? 1 : -1) * (side % 2 == 0 ? 1 : -1), bow = .0060 * (Sculpt.Dice(side, r + 1871) - .5); double[] P(double u, double h) => side == 0 ? C(u, h, o) : side == 1 ? C(o, h, u) : side == 2 ? C(u, h, -o) : C(-o, h, u);
                    Timber(m, P(-.4640, y - .0040 + bow), P(.4640, y + .0050 - bow), .0088, .0068, 1872 + side * 4 + r, null, .07, 7); foreach (double at in new[] { -F, 0, F }) { var q = P(at, y); m.Stick(Lashing(C(side % 2 == 0 ? at : q[0] - (o - F) * Math.Sign(q[0]) * .5, y, side % 2 == 0 ? q[2] - (o - F) * Math.Sign(q[2]) * .5 : at), .0215), Even(9, .0036), HEMPEN, t => .8 + .4 * Math.Abs(Math.Sin(t * 25)), 4); }
                }
            // what there is to eat: a cabbage, carrots, a bowl of water in the corner
            Fittings.Cabbage(m, .3560, 0, -.3560, 1.3, 1.05); foreach (int k in new[] { 0, 1, 2 }) Posed(m, C(.3850 - .0220 * (k % 2), .0110, -.2750 + .0420 * k), C(0, 1, 0), C(Math.Sin(.6 + 1.1 * k), 0, Math.Cos(.6 + 1.1 * k)), q => Ornaments.Put(q, HeldCarrot, C(0, 0, -.0200), 1));
            Turn(m, new[,] { { .0240, 0 }, { .0330, .0030 }, { .0360, .0160 }, { .0330, .0190 }, { .0290, .0150 } }, 18, (k, w) => Lit(C(.560, .230, .090), k > 2 ? 1.25 : 1), C(.3780, 0, .3780)); Ornaments.Put(m, q => Pool(q, .0305, .0140, RAINWATER), C(.3780, 0, .3780), 1);
        }

        static double[][] Lashing(double[] o, double r) { var ring = new double[9][]; for (int k = 0; k <= 8; k++) { double w = Math.PI * k / 4; ring[k] = C(o[0] + r * Math.Cos(w), o[1], o[2] + r * Math.Sin(w)); } return ring; }

        // ---- the goat: it walks at .38 from its peg, the rope is tied .13 up
        internal static void GoatTrim(Sculpt m)
        {
            Timber(m, C(0, -.0200, 0), C(.0020, .1480, 0), .0190, .0165, 1901, null, .06, 11); Turn(m, new[,] { { .0170, .1180 }, { .0200, .1190 }, { .0200, .1270 }, { .0170, .1280 } }, 14, (k, w) => Lit(WROUGHT, 1.5)); m.Stick(Ringed(C(0, .1310, 0), .0225), Even(13, .0026), WROUGHT, t => 1.7, 5); for (int k = 0; k < 5; k++) { double w = k * 1.2566 + .4; Cobble(m, C(.0290 * Math.Cos(w), .0040, .0290 * Math.Sin(w)), .0150, .0110, .0140, Lit(FIELDSTONES[k % 4], 1.1), 1902 + k); }
            // a hollowed log on two bearers, full of water
            const double Z = Farmyard.TROUGH_Z, R = .0420, HALF = .1180, Y = .0540; foreach (int s in new[] { -1, 1 }) Timber(m, C(s * .0780, .0100, Z - .0520), C(s * .0780, .0100, Z + .0520), .0110, .0100, 1911 + s, null, .06, 8);
            Plate(m, 8, 10, (s, t) => { double w = Math.PI * (t - .5) * 1.02, r = R * (1 + .025 * Math.Sin(s * 9)); return C(-HALF + 2 * HALF * s, Y - r * Math.Cos(w), Z + r * Math.Sin(w)); }, (s, t) => .0060, (s, t, u) => u > 0 ? Lit(HONEYWOOD, .95 + .2 * Sculpt.Dice(Math.Floor(t * 9), 1914)) : u < 0 ? Lit(OAKEN, .75 + .5 * Sculpt.Dice(Math.Floor(t * 9), 1915)) : SAPWOOD);
            foreach (int s in new[] { -1, 1 }) Plate(m, 8, 3, (a, t) => { double w = Math.PI * (a - .5) * 1.0; return C(s * (HALF - .0070), Y - .0010 - R * Math.Cos(w) * t, Z + R * Math.Sin(w)); }, (a, t) => .0055, (a, t, u) => Lit(SAPWOOD, .9 + .2 * t));
            { double hz = R * .955, y = Y - .0120; int f = m.Count; const int N = 6; for (int k = 0; k <= N; k++) foreach (int s in new[] { -1, 1 }) m.Corner(C(-HALF + .0130 + (2 * HALF - .0260) * k / N, y, Z + s * hz), C(0, 1, 0), Lit(RAINWATER, 1.1 + .35 * Math.Sin(k * 2.3 + s))); for (int k = 0; k < N; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
            // hay on the other side, a pail beside it
            Ornaments.Put(m, q => HayHeap(q, C(0, 0, 0), .1800, .1600, .1500, .04, 150, 1921), C(.0900, -.0040, .0980), .5); Posed(m, C(-.1420, 0, .0920), C(0, 1, 0), C(1, 0, .4), q => { Pail(q, .0290, .0370, .0580, TINNED, .0350, .0880, 1931); Pool(q, .0345, .0480, RAINWATER); });
        }

        // ---- the mill: the wheel's axle comes out of its wall at y .08, the outer end lies on the trestle at z .80, whoever looks on stands at (.38, .30)
        internal static void MillTrim(Sculpt m, bool wheel)
        {
            const double X = .2280, Z0 = .0000, Z1 = .3400, ZM = .1700, R = .0310; Walled(m, C(-.2700, -.0200, -.0420), C(.2700, .0560, .3820), 1, .0850, FIELDSTONES, 1941, .0070); Beam(m, C(0, .2050, ZM), C(X - .0040, .1500, .1660), DARKWOOD, 1942, 1, .05);
            for (int k = 0; k < 5; k++)
            {
                double y = .0830 + .0580 * k; Walllog(m, C(-X - .0400, y, Z0), C(X + .0400, y, Z0), R, 1943 + k); Walllog(m, C(-X - .0400, y, Z1), C(X + .0400, y, Z1), R, 1950 + k);
                Walllog(m, C(-X, y + .0290, Z0 - .0400), C(-X, y + .0290, Z1 + .0400), R, 1957 + k); if (k > 3) Walllog(m, C(X, y + .0290, Z0 - .0400), C(X, y + .0290, Z1 + .0400), R, 1964); else { Walllog(m, C(X, y + .0290, Z0 - .0400), C(X, y + .0290, .0620), R, 1965 + k); Walllog(m, C(X, y + .0290, .2180), C(X, y + .0290, Z1 + .0400), R, 1970 + k); }
            }
            // the gables of boards, the door to the side with its step
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Beam(m, C(s * (X + .0020), .3700 + .0330 * k, ZM), C(.0090, .0162, .1850 * (1 - (k + .35) / 4.4)), Lit(HONEYWOOD, .95 + .25 * Sculpt.Dice(k, 1975 + s)), 1976 + k + 5 * s, 2, .2);
            for (int k = -1; k <= 1; k++) Beam(m, C(.2410, .1830, .1400 + k * .0460), C(.0080, .1190, .0225), Lit(LAGOON, 1.30 + .12 * (k + 1)), 1985 + k, 2, .2); foreach (int s in new[] { -1, 1 }) Beam(m, C(.2500, .1860, .1400 + s * .0770), C(.0190, .1260, .0080), Lit(HONEYWOOD, 1.25), 1988 + s, 2); Beam(m, C(.2530, .3200, .1400), C(.0220, .0100, .0920), Lit(HONEYWOOD, 1.25), 1990, 2);
            foreach (double y in new[] { .1150, .2550 }) Beam(m, C(.2500, y, .1220), C(.0016, .0060, .0480), Lit(WROUGHT, 1.5), 1991, 1); m.Stick(new[] { C(.2490, .2060, .1900), C(.2640, .2000, .1900), C(.2640, .1720, .1900), C(.2490, .1660, .1900) }, Even(4, .0042), SAPWOOD, t => 1, 7); Beam(m, C(.3000, .0160, .1400), C(.0420, .0170, .0800), Lit(FIELDSTONES[1], 1.15), 1992, 1, .6);
            // the window to the water: Runtime/StageView lights it in the evening
            double px = Farmyard.PANE_X, py = Farmyard.PANE_Y; Beam(m, C(px, py, .3930), C(.0430, .0330, .0110), ENAMELLED, 1993, 1, .05); foreach (int s in new[] { -1, 1 }) { Beam(m, C(px, py + s * .0360, .4000), C(.0520, .0060, .0110), CHINA, 1994 + s, 1); Beam(m, C(px + s * .0470, py, .4000), C(.0060, .0310, .0110), CHINA, 1997 + s, 1); Beam(m, C(px + s * .0760, py, .3980), C(.0210, .0400, .0050), Lit(LAGOON, 1.5), 2001 + s, 2); } Beam(m, C(px, py, .4075), C(.0420, .0026, .0022), CHINA, 2004, 1); Beam(m, C(px, py, .4077), C(.0026, .0310, .0022), CHINA, 2005, 1);
            Beam(m, C(px, py - .0500, .4120), C(.0560, .0050, .0220), HONEYWOOD, 2006, 2);
            // the roof of shingles, its ridge and gable boards
            foreach (int e in new[] { -1, 1 })
            {
                double[] low = C(0, .3560, ZM + e * .2350), run = Sculpt.Less(C(0, .5200, ZM), low); double len = Math.Sqrt(run[1] * run[1] + run[2] * run[2]); run = Sculpt.Unit(run); var up = C(0, Math.Abs(run[2]), -run[1] * Math.Sign(run[2])); double[] On(double x, double t, double h) => C(x, low[1] + run[1] * len * t + up[1] * h, low[2] + run[2] * len * t + up[2] * h);
                Posed(m, On(0, .5, -.0065), up, run, q => Beam(q, C(0, 0, 0), C(.2820, .0060, len / 2), Lit(HONEYWOOD, .85), 2011 + e, 4)); Shakes(m, On, -.2900, .2900, 6, 11, k => Lit(CORALINK, .62 + .34 * Sculpt.Dice(k, 2014 + e))); foreach (int s in new[] { -1, 1 }) Posed(m, On(s * .2920, .5, .0010), up, run, q => Beam(q, C(0, 0, 0), C(.0055, .0140, len / 2 + .0060), CHINA, 2017 + s, 1));
            }
            m.Stick(new[] { C(-.3080, .5260, ZM), C(0, .5270, ZM), C(.3080, .5260, ZM) }, Even(3, .0115), HONEYWOOD, t => 1.1, 8);
            // where the axle turns: a block on the wall, a trestle of two legs in the water with an iron strap
            Beam(m, C(0, .0800, .3900), C(.0480, .0440, .0180), OAKEN, 2021, 2); Posed(m, C(0, .0800, .4080), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0320, 0 }, { .0320, .0100 }, { .0230, .0130 } }, 16, (k, w) => Lit(WROUGHT, 1.5))); foreach (int s in new[] { -1, 1 }) Timber(m, C(s * .1250, -.5700, .8050), C(s * .0300, .1000, .8000), .0230, .0190, 2023 + s, null, .06, 9); Beam(m, C(0, .0420, .8000), C(.0620, .0150, .0260), OAKEN, 2026, 2); Beam(m, C(0, -.1900, .8020), C(.0980, .0130, .0160), OAKEN, 2027, 2); m.Stick(new[] { C(-.0300, .0560, .8000), C(-.0290, .0880, .8000), C(0, .1080, .8000), C(.0290, .0880, .8000), C(.0300, .0560, .8000) }, Even(5, .0060), WROUGHT, t => 1.5, 6);
            // flour in sacks, a tub of grain with its scoop, a worn stone against the wall
            Sack(m, C(-.3520, -.0060, .0750), .0620, .1750, 1.4, Mix(BURLAP, CHINA, .62)); Sack(m, C(-.3560, -.0060, -.0620), .0570, .1550, 3.9, Mix(BURLAP, CHINA, .45)); Posed(m, C(-.3480, .0500, .1900), Sculpt.Unit(C(-1, .25, .5)), C(0, 1, 0), q => Sack(q, C(0, -.0800, 0), .0460, .1300, 2.2, Mix(BURLAP, CHINA, .70)));
            Staved(m, C(.3350, 0, -.0350), .0440, .0540, .0850, HONEYWOOD, 2031); Turn(m, new[,] { { .0500, .0700 }, { .0350, .0850 }, { .0170, .0960 }, { 0, .0990 } }, 16, (k, w) => Lit(GRAIN, .85 + .35 * Sculpt.Dice(Math.Round(w * 5), k + 2032)), C(.3350, 0, -.0350)); Posed(m, C(.3420, .0900, -.0260), Sculpt.Unit(C(.35, 1, .45)), C(0, 0, 1), q => { q.Stick(new[] { C(0, 0, 0), C(0, .0750, 0) }, Even(2, .0050), HONEYWOOD, t => 1.1, 7); Beam(q, C(0, -.0080, 0), C(.0190, .0210, .0040), SAPWOOD, 2033, 1); });
            Posed(m, C(-.1550, .0640, .4080), Sculpt.Unit(C(0, .34, 1)), C(0, 1, 0), q => Turn(q, new[,] { { .0160, 0 }, { .0680, 0 }, { .0700, .0040 }, { .0700, .0200 }, { .0680, .0230 }, { .0180, .0230 }, { .0160, .0210 }, { .0160, 0 } }, 28, (k, w) => Lit(MILLSTONE, k is 4 or 5 ? .95 + .30 * Math.Pow(Math.Abs(Math.Sin(w * 4)), .5) : k == 6 || k == 7 ? .45 : .85)));
            if (wheel) Ornaments.Put(m, Millwheel, C(0, Waterwheel.HUB_Y, Waterwheel.HUB_Z), 1);
        }
        // the wheel round its axle, which runs along z
        internal static void Millwheel(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 })
            {
                Posed(m, C(0, 0, s * .0720), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .3480, -.0120 }, { .3980, -.0120 }, { .3980, -.0120 }, { .3980, .0120 }, { .3980, .0120 }, { .3480, .0120 }, { .3480, .0120 }, { .3480, -.0120 } }, 40, (k, w) => { double seg = w * 10 / (2 * Math.PI) + (s > 0 ? .5 : 0), edge = Math.Abs(seg - Math.Round(seg)); return Lit(Mix(OAKEN, MOSSY, k is 2 or 3 ? .35 : .08), (edge < .06 ? .55 : 1) * (.85 + .35 * Sculpt.Dice(Math.Floor(seg), 2041 + s))); }));
                for (int k = 0; k < 8; k++) { double w = k * Math.PI / 4 + .1; Posed(m, C(.2010 * Math.Cos(w), .2010 * Math.Sin(w), s * .0720), C(Math.Cos(w), Math.Sin(w), 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0115, .1530, .0080), Lit(OAKEN, 1.05 + .3 * Sculpt.Dice(k, 2043 + s)), 2044 + k + 9 * s, 2)); }
                for (int k = 0; k < 10; k++) { double w = (k + (s > 0 ? .5 : 0)) * Math.PI / 5; foreach (double r in new[] { .3620, .3840 }) Posed(m, C(r * Math.Cos(w + .045), r * Math.Sin(w + .045), s * .0838), C(0, 0, s), C(0, 1, 0), q => Turn(q, new[,] { { .0050, 0 }, { .0044, .0024 }, { 0, .0032 } }, 6, (i, a) => Lit(WROUGHT, 1.7))); }
            }
            for (int k = 0; k < 16; k++) { double w = k * Math.PI / 8 + .1, lean = .20; Posed(m, C(.3960 * Math.Cos(w), .3960 * Math.Sin(w), 0), C(Math.Cos(w + lean), Math.Sin(w + lean), 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0070, .0560, .0840), Lit(Mix(WETOAK, MOSSY, .45 * Sculpt.Dice(k, 2061)), 1.25 + .5 * Sculpt.Dice(k, 2062)), 2063 + k, 3)); }
            Posed(m, C(0, 0, -.1000), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0190, 0 }, { .0480, 0 }, { .0520, .0050 }, { .0520, .0180 }, { .0550, .0200 }, { .0550, .0340 }, { .0520, .0360 }, { .0520, .1640 }, { .0550, .1660 }, { .0550, .1800 }, { .0520, .1820 }, { .0520, .1950 }, { .0480, .2000 }, { .0190, .2000 } }, 18, (k, w) => k is 4 or 5 or 8 or 9 ? Lit(WROUGHT, 1.5) : Lit(OAKEN, .95 + .2 * Sculpt.Dice(Math.Round(w * 2.5), 2081)))); Posed(m, C(0, 0, -.2300), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0200, 0 }, { .0200, .4300 }, { 0, .4300 } }, 12, (k, w) => Lit(WROUGHT, 1.3)));
        }
    }
}
