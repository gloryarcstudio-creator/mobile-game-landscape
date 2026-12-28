// Step U1034: the bath house, the jetty, the racks with skis and with stilts. They were a brown box under a lid, eight boards on black bars and coloured laths that stood in the air. Now the bath house is laid of round
// logs that cross at the corners, under a roof of boards with a horse's head on its ridge, with a window that shines in the evening; the jetty has round piles, a rope and a lantern over the water; the skis have
// tips that curl and lean on their rack. In the models' own space, y up; Core/Banya, Core/Folk and Core/SkiRack keep their places.
using System;

namespace TerraMir.Core
{
    // where they shine in the evening
    public static class Bathhouse
    {
        public const double PANE_X = -.1500, PANE_Y = .2900, PANE_Z = .2912, PANE_W = .0520, PANE_H = .0390;      // the middle of the window's glass and its half measures
        public const double PILE_X = .2050, PILE_Z = .9500, PILE_Y = .2800, LAMP = 1.05; public static double LAMP_Y => PILE_Y + (Herds.HANGS - .0560) * LAMP;      // the pile with the lantern and the middle of its glass
    }

    public static partial class Herds
    {
        // a round log between two cut ends, plainer than Roundlog: many of them make a wall
        static void Walllog(Sculpt m, double[] a, double[] b, double r, int seed)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); double[] ring = { 0, .50, .92, .92, 1, 1, .92, .92, .50, 0 }, at = { 0, 0, 0, 0, .0045, l - .0045, l, l, l, l }; var row = new double[10, 2]; for (int k = 0; k < 10; k++) { row[k, 0] = ring[k] * r; row[k, 1] = at[k]; }
            double own = .90 + .20 * Sculpt.Dice(seed, 7); Posed(m, a, d, C(0, 1, 0), q => Turn(q, row, 9, (k, w) => { int e = Math.Min(k, 9 - k); return e == 0 ? HEARTWOOD : e == 1 ? Lit(SAPWOOD, .80) : e == 2 ? SAPWOOD : Lit(HONEYWOOD, own * (.76 + .36 * Sculpt.Dice(Math.Round(w * 1.4324), seed))); }));
        }
        // a bunch of birch twigs for the bath: its handle from 0 along z, the leaves beyond
        static void Birchbroom(Sculpt m, int seed)
        {
            m.Stick(new[] { C(0, 0, 0), C(0, 0, .0040), C(0, 0, .0550), C(0, 0, .0700) }, new[] { .0060, .0085, .0095, .0060 }, BARKED, t => 1.5 + .5 * t, 8); foreach (double z in new[] { .0140, .0440 }) m.Stick(new[] { C(0, 0, z), C(0, 0, z + .0060) }, Even(2, .0104), HEMPEN, t => 1, 8);
            for (int k = 0; k < 22; k++) { double w = k * 2.39996, own = Sculpt.Dice(k, seed), wide = .010 + .030 * own, from = .0520 + .0500 * Sculpt.Dice(k, seed + 1), l = .0480 + .0160 * own; double[] way = Sculpt.Unit(C(Math.Cos(w) * wide * 11, Math.Sin(w) * wide * 11, 1)), side = Sculpt.Unit(Rounding.Cross(way, C(Math.Cos(w), Math.Sin(w), .2))), root = C(Math.Cos(w) * wide * .5, Math.Sin(w) * wide * .5, from), up = Rounding.Cross(side, way); var c = Mix(C(.130, .310, .050), C(.260, .440, .080), Sculpt.Dice(k, seed + 2)); Sail(m, 4, 2, (s, t) => { double half = .0150 * Math.Sin(Math.PI * Math.Pow(s, .7)) * (2 * t - 1); return Plus(Plus(Plus(root, way, l * s), side, half), up, -.0050 * s * s - Math.Abs(half) * .35); }, (s, t) => .0005, (s, t, u) => Lit(c, .80 + .35 * s)); }
        }

        // ---- the bath house: the door at x .13, the chimney at (-.19, .77, -.1) (Core/Banya's steam and smoke)
        internal static void BanyaTrim(Sculpt m)
        {
            Walled(m, C(-.3350, -.0200, -.2850), C(.3350, .0660, .2850), 1, .0950, FIELDSTONES, 1101, .0080); Beam(m, C(0, .2450, 0), C(.2820, .1850, .2320), DARKWOOD, 1102, 1, .05); const double R = .0365, X = .3000, Z = .2500, OUT = .0450;
            for (int k = 0; k < 5; k++)
            {
                double y = .1000 + .0660 * k; Walllog(m, C(-X - OUT, y, -Z), C(X + OUT, y, -Z), R, 1110 + k); if (k == 4) Walllog(m, C(-X - OUT, y, Z), C(X + OUT, y, Z), R, 1120); else { Walllog(m, C(-X - OUT, y, Z), C(.0420, y, Z), R, 1121 + k); Walllog(m, C(.2180, y, Z), C(X + OUT, y, Z), R, 1125 + k); }
                foreach (int s in new[] { -1, 1 }) Walllog(m, C(s * X, y + .0330, -Z - OUT), C(s * X, y + .0330, Z + OUT), R, 1130 + k * 2 + s);
            }
            // the door: three boards, two iron straps, a wooden handle, a horseshoe over it
            for (int k = -1; k <= 1; k++) Beam(m, C(.1300 + k * .0530, .2000, .2560), C(.0260, .1300, .0080), Lit(HONEYWOOD, .70 + .08 * (k + 1)), 1141 + k, 2); foreach (int s in new[] { -1, 1 }) Beam(m, C(.1300 + s * .0860, .2020, .2680), C(.0085, .1350, .0200), Lit(HONEYWOOD, 1.25), 1144 + s, 2); Beam(m, C(.1300, .3430, .2700), C(.1010, .0110, .0220), Lit(HONEYWOOD, 1.25), 1146, 2); Beam(m, C(.1300, .0690, .2720), C(.0800, .0070, .0220), OAKEN, 1147, 2);
            foreach (double y in new[] { .1200, .2800 }) Beam(m, C(.0960, y, .2652), C(.0460, .0062, .0014), Lit(WROUGHT, 1.6), 1148, 1); m.Stick(new[] { C(.1830, .2260, .2640), C(.1830, .2180, .2790), C(.1830, .1820, .2790), C(.1830, .1740, .2640) }, Even(4, .0050), SAPWOOD, t => 1, 7); Posed(m, C(.1300, .3780, .2880), C(0, 0, 1), C(-1, 0, 0), q => Horseshoe(q, Lit(TINNED, 1.25)));
            // the window between its shutters
            double px = Bathhouse.PANE_X, py = Bathhouse.PANE_Y; Beam(m, C(px, py, .2790), C(.0540, .0410, .0110), ENAMELLED, 1151, 1, .05); foreach (int s in new[] { -1, 1 }) { Beam(m, C(px, py + s * .0450, .2860), C(.0640, .0070, .0110), Lit(WASHED, .92), 1152 + s, 1); Beam(m, C(px + s * .0580, py, .2860), C(.0070, .0390, .0110), Lit(WASHED, .92), 1155 + s, 1); Beam(m, C(px + s * .0950, py, .2880), C(.0270, .0500, .0050), Lit(LAGOON, 1.5), 1158 + s, 2); foreach (int e in new[] { -1, 1 }) Beam(m, C(px + s * .0950, py + e * .0320, .2940), C(.0230, .0050, .0022), BUTTERCUP, 1160, 1); }
            Beam(m, C(px, py, .2930), C(.0520, .0032, .0024), Lit(WASHED, .92), 1161, 1); Beam(m, C(px, py, .2932), C(.0032, .0390, .0024), Lit(WASHED, .92), 1162, 1);
            // the gables
            foreach (int s in new[] { -1, 1 }) for (int k = -4; k <= 4; k++) { double z = k * .0590, high = .2700 * (1 - Math.Abs(z) / .3000); Beam(m, C(s * .2960, .4300 + high / 2, z), C(.0065, high / 2, .0286), Lit(HONEYWOOD, .84 + .24 * Sculpt.Dice(k + 5, 1163 + s)), 1164 + k + s * 9, 2); }
            // the roof: two layers of boards on each side, painted edges, the ridge with a horse's head
            const double EAVE_Z = .3400, LOW = .4180, TOP = .7050; double run = Math.Sqrt(EAVE_Z * EAVE_Z + (TOP - LOW) * (TOP - LOW)); foreach (int s in new[] { -1, 1 })
            {
                double[] way = C(0, (LOW - TOP) / run, s * EAVE_Z / run), up = C(0, EAVE_Z / run, s * (TOP - LOW) / run), mid = C(0, (LOW + TOP) / 2, s * EAVE_Z / 2); void Board(double x, double half, double lift, double longer, double[] c, int seed) => Posed(m, Plus(Plus(C(x, mid[1], mid[2]), up, lift), way, longer / 2), up, way, q => Beam(q, C(0, 0, 0), C(half, .0055, (run + longer) / 2), c, seed, 2));
                for (int k = 0; k < 8; k++) Board(-.3185 + .0910 * k, .0440, 0, 0, Lit(OAKEN, .95 + .35 * Sculpt.Dice(k, 1171 + s)), 1172 + k + s * 20); for (int k = 0; k < 7; k++) Board(-.2730 + .0910 * k, .0300, .0110, .0120, Lit(OAKEN, 1.15 + .35 * Sculpt.Dice(k, 1173 + s)), 1192 + k + s * 20);
                foreach (int e in new[] { -1, 1 }) { Posed(m, Plus(C(e * .3720, mid[1], mid[2]), up, -.0060), up, way, q => Beam(q, C(0, 0, 0), C(.0060, .0190, run / 2 + .0040), Lit(LAGOON, 1.5), 1214, 1)); for (int k = 0; k < 6; k++) { double t = (k + .7) / 6.4; Posed(m, Plus(Plus(C(e * .3790, TOP, 0), way, run * t), up, -.0060), C(e, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0062, 0 }, { .0055, .0022 }, { 0, .0026 } }, 7, (r, w) => BUTTERCUP)); } }
            }
            m.Stick(new[] { C(-.4000, .7180, 0), C(-.3960, .7180, 0), C(.3700, .7180, 0), C(.4020, .7300, 0), C(.4180, .7620, 0), C(.4290, .7900, 0), C(.4500, .7910, 0), C(.4730, .7740, 0), C(.4800, .7690, 0) }, new[] { .0150, .0210, .0210, .0225, .0190, .0170, .0160, .0110, .0080 }, HONEYWOOD, t => 1.05, 9); foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.4280, .8000, s * .0080), C(.4300, .8200, s * .0100) }, new[] { .0055, .0012 }, HONEYWOOD, t => .9, 5); Turn2(m, C(.4460, .8000, s * .0110), .0030, DARKWOOD); foreach (double x in new[] { -.3, 0, .3 }) m.Stick(new[] { C(x, .7280, s * .0100), C(x, .6940, s * .0420) }, Even(2, .0050), OAKEN, t => 1.1, 5); }
            foreach (int e in new[] { -1, 1 }) Posed(m, C(e * .3800, .6900, 0), C(e, 0, 0), C(0, 1, 0), q => { Turn(q, new[,] { { .0300, 0 }, { .0285, .0060 }, { .0170, .0070 }, { .0165, .0085 }, { 0, .0095 } }, 14, (k, w) => k < 2 ? Lit(WASHED, .95) : BUTTERCUP); });
            // the chimney
            Walled(m, C(-.2400, .5000, -.1500), C(-.1400, .7480, -.0500), 5, .0520, BRICKWORK, 1221); Beam(m, C(-.1900, .7560, -.1000), C(.0600, .0090, .0600), Lit(FIELDSTONE, 1.1), 1222, 1); Beam(m, C(-.1900, .7660, -.1000), C(.0290, .0012, .0290), CHARRED, 1223, 1);
            // a bench by the wall: a bucket with a ladle, a towel, a broom; a tub with another one; the step
            Beam(m, C(-.1000, .1220, .3750), C(.1600, .0120, .0440), HONEYWOOD, 1231, 3); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(-.1000 + s * .1220, .1120, .3750 + e * .0230), C(-.1000 + s * .1380, 0, .3750 + e * .0380) }, new[] { .0095, .0078 }, HONEYWOOD, t => .85, 7);
            Posed(m, C(-.1950, .1340, .3730), C(0, 1, 0), C(0, 0, 1), q => { Staved(q, C(0, 0, 0), .0270, .0330, .0500, HONEYWOOD, 1233); Pool(q, .0290, .0400, RAINWATER); q.Stick(new[] { C(.0060, .0380, .0040), C(.0230, .0700, .0120), C(.0400, .0960, .0200) }, new[] { .0062, .0036, .0040 }, SAPWOOD, t => 1, 6); }); for (int k = 0; k < 3; k++) Beam(m, C(-.0850 + .0020 * k, .1385 + .0085 * k, .3750), C(.0330, .0042, .0260), k == 1 ? Lit(LAGOON, 1.6) : WASHED, 1235 + k, 1, .6); Posed(m, C(-.0300, .1440, .3600), C(0, 1, 0), C(.9, 0, .45), q => Birchbroom(q, 1238));
            Posed(m, C(.2950, 0, .3750), C(0, 1, 0), C(0, 0, 1), q => { Staved(q, C(0, 0, 0), .0400, .0480, .0880, HONEYWOOD, 1241); Pool(q, .0430, .0720, RAINWATER); Posed(q, C(.0300, .1500, .0060), C(1, .3, 0), C(-.24, -1, 0), p => Birchbroom(p, 1243)); }); Cobble(m, C(.1300, .0040, .3650), .0820, .0200, .0480, Lit(FIELDSTONES[0], 1.12), 1244);
        }
        // the glass of the window when it is lit, round its middle
        internal static void Bathpane(Sculpt m) { int f = m.Count; double w = Bathhouse.PANE_W, h = Bathhouse.PANE_H; var one = C(1, 1, 1); m.Corner(C(-w, -h, 0), C(0, 0, 1), one); m.Corner(C(w, -h, 0), C(0, 0, 1), one); m.Corner(C(w, h, 0), C(0, 0, 1), one); m.Corner(C(-w, h, 0), C(0, 0, 1), one); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }

        // ---- the jetty along z: its boards' top at y .052, whoever fishes sits at z .66
        internal static void JettyTrim(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) Timber(m, C(s * .1500, -.0050, -.2750), C(s * .1500, -.0050, 1.0100), .0215, .0195, 1249 + s, null, .04, 9);
            for (int k = 0; k < 8; k++) { double own = Sculpt.Dice(k, 1251), turn = .035 * (own - .5); Posed(m, C(.0100 * (Sculpt.Dice(k, 1252) - .5), .0345 + .0030 * (own - .5), -.2000 + .1550 * k), C(.012 * (own - .5), 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q => { Beam(q, C(0, 0, 0), C(.2120, .0170, .0705), Lit(HONEYWOOD, 1.02 + .34 * Sculpt.Dice(k, 1253)), 1254 + k, 3); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Turn2(q, C(s * .1500, .0176, e * .0350), .0048, WROUGHT); }); }
            foreach (int s in new[] { -1, 1 }) { double x = s < 0 ? -.1950 : Bathhouse.PILE_X; Timber(m, C(s * .1950, -.5200, .5000), C(s * .1950, s < 0 ? .1050 : .0900, .5000), .0270, .0245, 1262 + s, null, .06, 10); Timber(m, C(x, -.5500, Bathhouse.PILE_Z), C(x, s < 0 ? .1300 : Bathhouse.PILE_Y, Bathhouse.PILE_Z), .0280, .0225, 1265 + s, null, .06, 10); foreach (double z in new[] { .5000, Bathhouse.PILE_Z }) { double cx = z > .6 ? x : s * .1950; var at = new double[19][]; for (int k = 0; k <= 18; k++) { double w = k * Math.PI / 4; at[k] = C(cx + .0310 * Math.Cos(w), .0580 + .0170 * k / 18.0, z + .0310 * Math.Sin(w)); } m.Stick(at, Even(19, .0044), HEMPEN, t => .85 + .15 * Math.Sin(t * 70), 5); } }
            Ornaments.Put(m, WatchLamp, C(Bathhouse.PILE_X, Bathhouse.PILE_Y + HANGS * Bathhouse.LAMP, Bathhouse.PILE_Z), Bathhouse.LAMP, .4);
            // a pail, a rope laid in rings, a line from pile to pile
            Posed(m, C(.1350, .0520, -.0750), C(0, 1, 0), C(.3, 0, 1), q => { Pail(q, .0340, .0440, .0680, TINNED, .0440, .1160, 1271); Pool(q, .0405, .0540, RAINWATER); }); var coil = new double[46][]; for (int k = 0; k < 46; k++) { double w = k * Math.PI / 6, r = .0620 - .0100 * (k / 12) * .8 - .0008 * (k % 12); coil[k] = C(-.1250 + r * Math.Cos(w), .0580 + .0075 * (k / 12.0) * .8, .0900 + r * Math.Sin(w)); } m.Stick(coil, Even(46, .0062), HEMPEN, t => .85 + .15 * Math.Sin(t * 160), 5);
            var line = new double[9][]; for (int k = 0; k <= 8; k++) { double t = k / 8.0; line[k] = C(-.2230, .0900 - .0550 * 4 * t * (1 - t), .5000 + .4500 * t); } m.Stick(line, Even(9, .0040), HEMPEN, t => .95, 5);
        }

        // the rod of whoever fishes there, where the page's stands to its hands: joints like a cane, a wrapped grip, rings for the line; the line a unit long; the float
        public static readonly double[] ROD_TIP = { .0500, .6690, .6400 };
        internal static void Fishrod(Sculpt m)
        {
            double[] butt = C(.0500, .1800, .0670), tip = ROD_TIP, way = Sculpt.Less(tip, butt); const int N = 15; var line = new double[N][]; var fat = new double[N]; for (int k = 0; k < N; k++) { double t = k / (N - 1.0); line[k] = Plus(Plus(butt, way, t), C(0, 1, 0), .030 * 4 * t * (1 - t)); fat[k] = .0088 * (1 - t) + .0022; } m.Stick(line, fat, Lit(PINEWOOD, 1.05), t => .9 + .15 * t, 7);
            for (int k = 1; k < N - 1; k += 2) { var at = line[k]; double t = k / (N - 1.0), r = fat[k] * 1.28; m.Stick(new[] { Plus(at, way, -.0060), Plus(at, way, .0060) }, Even(2, r), Lit(HONEYWOOD, .8), x => 1, 7); if (k > 3) m.Stick(Bowed2(Plus(at, C(0, -1, .8), .0070), .0050), Even(9, .0011), WROUGHT, x => 1.4, 4); }
            var wrap = new double[41][]; var along = Sculpt.Unit(way); double[] side = C(1, 0, 0), over = Rounding.Cross(along, side); for (int k = 0; k <= 40; k++) { double w = k * Math.PI / 4, t = .020 + .19 * k / 40; var o = Plus(Plus(butt, way, t), C(0, 1, 0), .030 * 4 * t * (1 - t)); wrap[k] = Plus(Plus(o, side, .0092 * Math.Cos(w)), over, .0092 * Math.Sin(w)); } m.Stick(wrap, Even(41, .0024), CORALINK, t => .9 + .15 * Math.Sin(t * 60), 4);
        }
        internal static void Fishline(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, 1, 0) }, Even(2, .0016), WASHED, t => 1.1, 4);
        internal static void Fishfloat(Sculpt m) => Turn(m, new[,] { { 0, -.0260 }, { .0040, -.0240 }, { .0160, -.0060 }, { .0180, .0040 }, { .0180, .0040 }, { .0140, .0160 }, { .0040, .0230 }, { .0032, .0360 }, { 0, .0370 } }, 12, (k, w) => k > 3 && k < 6 ? CORALINK : WASHED);

        // ---- the racks: posts at ±x, a bar at so high, a rail with pegs below; on both what leans stands with its foot at z .13
        static void Leaning(Sculpt m, double x, double bar, int seed)
        {
            foreach (int s in new[] { -1, 1 }) { Timber(m, C(s * x, -.0200, 0), C(s * x, bar + .0550, 0), .0225, .0195, seed + s, null, .06, 10); m.Stick(new[] { C(s * x, .0140, -.0950), C(s * x, .0140, .1500) }, Even(2, .0140), HONEYWOOD, t => .8, 8); m.Stick(new[] { C(s * x, .0180, -.0850), C(s * x, .1300, -.0100) }, Even(2, .0085), HONEYWOOD, t => .85, 7); }
            m.Stick(new[] { C(-x - .0400, bar, .0240), C(-x - .0370, bar, .0240), C(x + .0370, bar, .0240), C(x + .0400, bar, .0240) }, new[] { .0100, .0135, .0135, .0100 }, HONEYWOOD, t => 1, 9); foreach (int s in new[] { -1, 1 }) { var at = new double[13][]; for (int k = 0; k <= 12; k++) { double w = k * Math.PI / 3; at[k] = C(s * x + .0260 * Math.Cos(w), bar - .0080 + .0160 * k / 12.0, .0110 + .0330 * Math.Sin(w)); } m.Stick(at, Even(13, .0034), HEMPEN, t => .9, 5); }
            Beam(m, C(0, .0190, .1520), C(x + .0150, .0110, .0090), HONEYWOOD, seed + 3, 2); Beam(m, C(0, .0190, .1050), C(x + .0150, .0110, .0090), HONEYWOOD, seed + 4, 2);
        }
        // a ski that stands on its heel at (x, 0, .13) and leans on the bar: a groove, a painted band, the binding, the tip curled forward
        static void Skiboard(Sculpt m, double x, double bar, double high, double[] c, int side)
        {
            double back = (.1300 - .0400) / bar; double[] At(double s) { double y = .0100 + high * s, z = .1300 - back * y, curl = Math.Max(0, (s - .88) / .12); return C(x, y - .0100 * curl * curl, z + .0420 * curl * curl); } double Wide(double s) => .0160 * (1 - .10 * Math.Sin(Math.PI * s)) * (s > .90 ? Math.Sqrt(Math.Max(.02, 1 - Math.Pow((s - .90) / .10, 2))) : 1);
            Plate(m, 18, 4, (s, t) => Plus(At(s), C(1, 0, 0), Wide(s) * (2 * t - 1)), (s, t) => .0028, (s, t, up) => { var own = s is > .30 and < .36 or > .64 and < .70 or > .86 ? WASHED : c; return Lit(own, t is > .3 and < .7 && s < .86 ? .72 : 1); }); var boot = At(.42); Beam(m, C(x, boot[1], boot[2] + .0070), C(.0125, .0220, .0050), LEATHER, 1281, 1); m.Stick(new[] { C(x - .0155, boot[1] + .0060, boot[2] + .0020), C(x, boot[1] + .0060, boot[2] + .0200), C(x + .0155, boot[1] + .0060, boot[2] + .0020) }, Even(3, .0034), LEATHER, t => 1.5, 5);
        }
        internal static void SkiTrim(Sculpt m)
        {
            const double BAR = .4700; Leaning(m, .2300, BAR, 1283); double[][] ink = { C(.620, .075, .050), C(.045, .270, .600), BUTTERCUP }; for (int k = 0; k < 3; k++) foreach (int s in new[] { -1, 1 }) Skiboard(m, -.1300 + .1300 * k + s * .0205, BAR, .6500, ink[k], s);
            // the sticks at both ends, with rings of leather straps, and a knitted cap somebody forgot
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { double x = s * (.1870 + .0160 * k), a = .02 * (k * 2 - 1); double[] foot = C(x, .0100, .1300), top = C(x + a, .5700, .0180), way = Sculpt.Less(top, foot); m.Stick(new[] { foot, Plus(foot, way, .04), Plus(foot, way, .9), top }, new[] { .0014, .0046, .0050, .0062 }, PINEWOOD, t => .95 + .2 * t, 7); m.Stick(Bowed2(Plus(foot, way, .10), .0175), Even(9, .0022), LEATHER, t => 1.3, 4); m.Stick(new[] { Plus(foot, way, .96), Plus(Plus(foot, way, .92), C(0, 0, 1), .0220), Plus(Plus(foot, way, .85), C(0, 0, 1), .0240), Plus(foot, way, .90) }, Even(4, .0020), LEATHER, t => 1.5, 4); }
            Posed(m, C(-.2300, BAR + .0400, 0), C(.10, 1, .06), C(0, 0, 1), q => { Turn(q, new[,] { { .0340, 0 }, { .0370, .0040 }, { .0370, .0160 }, { .0330, .0190 }, { .0320, .0300 }, { .0270, .0450 }, { .0160, .0570 }, { 0, .0610 } }, 16, (k, w) => k < 3 ? Lit(WASHED, .92 + .10 * Math.Sin(w * 8)) : k == 4 ? BUTTERCUP : Lit(LAGOON, 1.5 + .18 * Math.Sin(w * 8))); Orb(q, C(0, .0680, 0), .0130, .0120, .0130, y => Lit(WASHED, .9 + .1 * y), 9, 6); });
        }
        // one stilt l long from its lower end up: two painted bands, a plain grip
        static void Stiltpole(Sculpt m, double l, double[] c) => Turn(m, new[,] { { 0, 0 }, { .0085, 0 }, { .0100, .0040 }, { .0098, l * .30 }, { .0098, l * .30 }, { .0098, l * .36 }, { .0098, l * .36 }, { .0096, l * .64 }, { .0096, l * .64 }, { .0096, l * .70 }, { .0096, l * .70 }, { .0092, l * .84 }, { .0104, l * .86 }, { .0100, l * .97 }, { .0060, l }, { 0, l } }, 10, (r, w) => r is 4 or 5 or 8 or 9 ? WASHED : r > 11 ? Lit(HONEYWOOD, 1.25) : c);
        internal static void Stiltpole(Sculpt m, int kind) => Stiltpole(m, Stiltwalk.LONG, kind == 0 ? CORALINK : kind == 1 ? Lit(LAGOON, 1.6) : BUTTERCUP);
        // the step of a stilt at the origin, towards +x
        internal static void Stiltstep(Sculpt m) { Beam(m, C(.0150, -.0060, 0), C(.0260, .0060, .0150), HONEYWOOD, 1306, 1); m.Stick(new[] { C(.0050, -.0420, 0), C(.0340, -.0110, 0) }, Even(2, .0058), HONEYWOOD, t => .85, 7); }
        // the stilts: two pairs with steps, a board that shows how to stand on them
        internal static void StiltTrim(Sculpt m)
        {
            const double BAR = .4000; Leaning(m, .1900, BAR, 1291); for (int k = 0; k < 4; k++)
            {
                double x = (k < 2 ? -.1200 : .0500) + .0700 * (k % 2); double[] foot = C(x, .0080, .1300), top = C(x, .5150, .0100), way = Sculpt.Less(top, foot), c = k < 2 ? CORALINK : Lit(LAGOON, 1.6); double[] face = Sculpt.Unit(C(0, .23, 1)); Posed(m, foot, way, C(0, 0, 1), q => { double l = Math.Sqrt(Rounding.Dot(way, way)); Stiltpole(q, l, c); });
                var step = Plus(foot, way, .24); Posed(m, step, way, C(0, 0, 1), q => { Beam(q, C(0, 0, .0230), C(.0165, .0080, .0170), HONEYWOOD, 1293 + k, 2); Beam(q, C(0, -.0170, .0150), C(.0070, .0110, .0070), HONEYWOOD, 1297 + k, 1); q.Stick(new[] { C(-.0150, .0070, .0330), C(-.0110, .0260, .0270), C(.0110, .0260, .0270), C(.0150, .0070, .0330) }, Even(4, .0030), LEATHER, t => 1.5, 5); });
            }
            Beam(m, C(0, .2900, -.0060), C(.0800, .0480, .0060), Lit(WASHED, .95), 1301, 2); foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(s * .0600, .3380, -.0040), C(s * .0600, BAR, .0200) }, Even(2, .0022), HEMPEN, t => 1, 4); foreach (double z in new[] { .0012, -.0132 }) { Beam(m, C(s * .0170, .2820, z), C(.0030, .0330, .0010), CORALINK, 1303, 1); Beam(m, C(s * .0170 + s * .0060, .2720, z), C(.0060, .0032, .0010), CORALINK, 1304, 1); } } foreach (double z in new[] { .0012, -.0132 }) Beam(m, C(0, .3180, z), C(.0100, .0080, .0010), CORALINK, 1305, 1);
        }
    }
}
