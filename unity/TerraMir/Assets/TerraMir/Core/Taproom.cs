// Step U1192 (Core/Rooms, Core/HouseLife, Core/Inn): a look into the inn. Its taproom is one long room of logs: on the left the bar with its casks and the stairs to the rooms above, two tables with benches in the middle, on the
// right a hearth of fieldstones with a kettle over the fire and a settle by it. Somebody of the settlement keeps the house, others come to eat; in the evening and in the rain the travellers who are staying sit here too, and
// one of them plays the fiddle. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string HOSTEL = "bld_inn"; public const int DINERS = 3;      // how many of the settlement come to eat
        public const double YARDFAR = .62;      // what stands before the inn farther away than this stays: the long table, the lamp, the rail for horses
        internal static readonly double[] HEARTH = { .900, -.545 }, BAR = { -1.020, -.190 }, STOOL = { .460, -.455 }, SETTLE = { 1.385, .090 }, LODGECAT = { 1.250, -.330 }, DRAUGHTS = { 1.010, .250 }; internal static readonly double[] TABLES = { -.420, .440 };
        internal const double TABLEW = .050, TABLETOP = .258, BENCHOFF = .165, SEATS = .100, KEEPLANE = -1.205, ROUNDBAR = .170, FOREWAY = .400, REARWAY = -.270;      // the two ways along the room: before the tables and behind them
        // where the fire burns; it lights the room in the evening
        public static readonly double[] FIREAT = { .900, .036, -.540 };
        static Plan Taproom()
        {
            var p = new Plan { Model = HOSTEL, Tap = true, Floor = .180, U0 = -1.500, U1 = 1.500, W0 = -1.785, W1 = -.415, Door = 0 }; foreach (double u in new[] { -1.15, -.60, .60, 1.15 }) p.Windows.Add(new[] { 2, u, .290, .120, .130 }); foreach (int side in new[] { 0, 1 }) p.Windows.Add(new[] { side, -1.10, .290, .120, .130 }); p.Windows.Add(new[] { 3, 0, .290, .120, .130 });
            Lay(p); p.Logs = true; return p;
        }
    }

    public static partial class Herds
    {
        static double[] Fieldtone(int k, int seed) { double t = Sculpt.Dice(k, seed); return Lit(t < .25 ? C(.340, .280, .210) : t < .5 ? C(.250, .250, .250) : t < .75 ? C(.360, .320, .265) : C(.270, .215, .170), .78 + .40 * Sculpt.Dice(k, seed + 1)); }
        // stones in courses, each a little nearer or farther, dark mortar behind them; half(y): how far to the sides they go
        static void Fieldwall(Sculpt m, double u, double y0, double y1, double front, double deep, Func<double, double> half, int seed)
        {
            int rows = Math.Max(1, (int)Math.Round((y1 - y0) / .046)); double high = (y1 - y0) / rows; for (int r = 0; r < rows; r++)
            {
                double y = y0 + high * (r + .5), h = half(y); Beam(m, C(u, y, front - deep / 2 - .004), C(h - .006, high / 2 + (r < rows - 1 ? .001 : -.005), deep / 2 - .005), C(.150, .125, .100), seed + r, 1, .1); double at = -h; for (int k = 0; at < h - 1e-6; k++)
                {
                    double wide = .050 + .042 * Sculpt.Dice(r * 13 + k, seed + 2); if (h - at - wide < .040) wide = h - at; double near = .0040 * Sculpt.Dice(r * 17 + k, seed + 3); Beam(m, C(u + at + wide / 2, y, front - deep / 2 + near), C(wide / 2 - .0014, high / 2 - .0014, deep / 2), Fieldtone(r * 19 + k, seed + 4), seed + r * 23 + k, 1, .42); at += wide;
                }
            }
        }
        // the gallery before the inn was a plain board: with the roof off one sees it from above
        static void Porchfloor(Sculpt m, Rooms.Plan p) { const int N = 6; double from = p.B + Rooms.THICK + .012, to = p.B + Rooms.THICK + .452, half = (to - from) / N / 2; for (int k = 0; k < N; k++) { double joint = -1.0 + 2.0 * Sculpt.Dice(p.Seed + k * 3, 11); foreach (var (a, b) in new[] { (-1.496, joint), (joint, 1.496) }) Beam(m, C((a + b) / 2, -.001, from + half * (2 * k + 1)), C((b - a) / 2 - .001, .0035, half - .0012), Lit(HONEYWOOD, .78 + .26 * Sculpt.Dice(p.Seed + k, a < -1.4 ? 12 : 13)), p.Seed + 70 + k, 2, .2); } }
        static void Oillamp(Sculpt m, double[] at)
        {
            Turn(m, new[,] { { .0220, 0 }, { .0240, .0040 }, { .0110, .0090 }, { .0075, .0220 }, { .0190, .0290 }, { .0230, .0400 }, { .0170, .0500 }, { .0100, .0530 }, { .0125, .0560 }, { .0125, .0600 }, { 0, .0600 } }, 16, (k, w) => Lit(GILDING, k == 1 || k == 5 ? 1.25 : .95), at);
            Turn(m, new[,] { { .0095, .0605 }, { .0165, .0700 }, { .0175, .0800 }, { .0120, .0960 }, { .0095, .1180 }, { 0, .1180 } }, 14, (k, w) => LAMPGLASS, at);
        }

        static void Tapthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 1700; Hearthstone(m, p, seed); Barfront(m, p, seed + 200); Upstairs(m, p, seed + 300); for (int k = 0; k < Rooms.TABLES.Length; k++) Taptable(m, Rooms.TABLES[k], Rooms.TABLEW, k, seed + 400 + 60 * k);
            // the fiddler's stool, the settle with its low back, the cat's mat
            Barstool(m, Rooms.STOOL[0], Rooms.STOOL[1], seed + 515);
            double x = Rooms.SETTLE[0], z = Rooms.SETTLE[1]; const double LONG = .205; foreach (int e in new[] { -1, 1 }) { Beam(m, C(x + .008, .095, z + e * LONG), C(.052, .095, .0085), Lit(OAKEN, 1.0), seed + 520 + e, 2, .4); Beam(m, C(x - .006, .194, z + e * LONG), C(.050, .0085, .0135), Lit(OAKEN, 1.2), seed + 522 + e, 2, .5); } Beam(m, C(x, .108, z), C(.048, .0080, LONG - .006), Lit(OAKEN, 1.2), seed + 525, 2, .4); Beam(m, C(x - .036, .070, z), C(.0060, .032, LONG - .008), Lit(OAKEN, .85), seed + 526, 2, .3);
            for (int k = 0; k < 6; k++) Beam(m, C(x + .052, .165, z - LONG + .030 + .069 * k), C(.0060, .060, .0315), Lit(OAKEN, 1.0 + .2 * (k % 2)), seed + 528 + k, 3, .4); foreach (int e in new[] { -1, 1 }) Pleasures.Cushion(m, x - .002, .1160, z + e * .085, .036, .066, e < 0 ? ROOMROSE : Lit(LAGOON, 1.4), seed + 535 + e);
            Plaited(m, Rooms.LODGECAT[0], Rooms.LODGECAT[1], .82, new[] { ROOMOCHRE, SHEETED, ROOMROSE, SHEETED, Lit(LAGOON, 1.5), SHEETED, ROOMROSE }); Doormat(m, C(p.Door, .0005, p.B - .062), .105, .050, p.Seed);
            // a round table for draughts on a rug, two stools
            double dx = Rooms.DRAUGHTS[0], dz = Rooms.DRAUGHTS[1]; Plaited(m, dx, dz, 1.75, new[] { ROOMROSE, SHEETED, Lit(LAGOON, 1.5), SHEETED, ROOMOCHRE, Lit(LAGOON, 1.5), ROOMROSE }); Turn(m, new[,] { { .0480, .006 }, { .0520, .014 }, { .0200, .026 }, { .0130, .060 }, { .0210, .110 }, { .0120, .160 }, { .0300, .200 }, { .0800, .2080 }, { .0850, .2130 }, { .0850, .2200 }, { .0800, .2230 }, { 0, .2230 } }, 24, (k, w) => k > 6 ? Lit(HONEYWOOD, .9) : Lit(OAKEN, 1.1), C(dx, 0, dz)); foreach (int e in new[] { -1, 1 }) Barstool(m, dx + e * .140, dz, seed + 550 + e);
            Beam(m, C(dx, .2260, dz), C(.0450, .0030, .0450), DARKWOOD, seed + 560, 1, .3); for (int i = 0; i < 6; i++) for (int k = 0; k < 6; k++) { double u0 = dx - .0375 + .015 * i, w0 = dz - .0375 + .015 * k; int f = m.Count, first = m.Tri.Count; foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) m.Corner(C(u0 + a * .0075, .2295, w0 + b * .0075), C(0, 1, 0), (i + k) % 2 == 0 ? SHEETED : C(.250, .100, .045)); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first); if ((i + k) % 2 == 1 && (i < 2 && k != 3 || i > 3 && k != 2 || i == 2 && k == 3)) Turn(m, new[,] { { .0056, 0 }, { .0060, .0012 }, { .0060, .0036 }, { .0048, .0044 }, { 0, .0040 } }, 10, (q, w) => i < 3 ? C(.060, .040, .035) : C(.880, .800, .620), C(u0, .2296, w0)); }
            // what the travellers brought: a chest with straps, two packs
            double bx = 1.290, bz = .520; Beam(m, C(bx, .052, bz), C(.105, .044, .064), C(.300, .150, .060), seed + 540, 3, .3); Beam(m, C(bx, .104, bz), C(.108, .012, .067), C(.350, .180, .075), seed + 541, 3, .5); foreach (int e in new[] { -1, 1 }) { Beam(m, C(bx + e * .058, .066, bz), C(.0080, .0525, .0690), Lit(WROUGHT, 1.3), seed + 542, 1, .3); Beam(m, C(bx + e * .080, .006, bz), C(.012, .006, .050), DARKWOOD, seed + 543, 1); } Orb(m, C(bx, .086, bz + .0665), .0080, .0100, .0040, t => GILDING, 9, 6);
            Ornaments.Put(m, q => Knapsack(q, C(.62, .11, .075), seed + 545), C(bx - .020, .116, bz), 1, 2.8); Ornaments.Put(m, q => Knapsack(q, C(.110, .250, .300), seed + 546), C(1.125, 0, .545), 1.05, 2.5); m.Stick(new[] { C(1.420, 0, .420), C(1.430, .240, .395), C(1.434, .345, .385) }, new[] { .0062, .0070, .0075 }, Lit(OAKEN, 1.3), t => 1, 7);
        }

        // a pack that has been put down: canvas, a leather flap with two buckles, a rolled blanket tied over it
        static void Knapsack(Sculpt m, double[] wool, int seed)
        {
            Orb(m, C(0, .062, 0), .0600, .0640, .0400, y => Lit(CANVASED, .80 + .22 * (y + 1)), 18, 11); foreach (int e in new[] { -1, 1 }) Orb(m, C(e * .056, .040, .004), .0200, .0300, .0270, y => Lit(CANVASED, .90 + .2 * (y + 1)), 12, 7); Orb(m, C(0, .036, .036), .0360, .0270, .0160, y => Lit(CANVASED, .95 + .2 * (y + 1)), 12, 7);
            Plate(m, 8, 7, (s, t) => { double a = (s * 2 - 1) * (.96 - .15 * t), y = .1290 - .0780 * t * t, z = -.0150 + .0600 * Math.Sin(Math.PI / 2 * Math.Min(1, t * 1.15)); return C(.0560 * Math.Sin(a * 1.1), y - .0120 * a * a, z - .0180 * a * a); }, (s, t) => .0026, (s, t, up) => Lit(LEATHER, up < 0 ? .8 : s < .05 || s > .95 || t > .93 ? 2.3 : 1.7));
            foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(.0220 * e, .0780, .0420), C(.0220 * e, .0540, .0520), C(.0220 * e, .0320, .0530) }, Even(3, .0040), LEATHER, t => 2.4, 4); Orb(m, C(.0220 * e, .0520, .0560), .0050, .0050, .0030, y => BRASSY, 7, 4); }
            Posed(m, C(-.0800, .1440, -.0060), C(1, 0, 0), C(0, 0, 1), q => Turn(q, new[,] { { 0, .0020 }, { .0120, 0 }, { .0240, .0020 }, { .0260, .0080 }, { .0260, .0340 }, { .0260, .0350 }, { .0260, .0430 }, { .0260, .0440 }, { .0260, .1160 }, { .0260, .1170 }, { .0260, .1250 }, { .0260, .1260 }, { .0260, .1520 }, { .0240, .1580 }, { .0120, .1600 }, { 0, .1580 } }, 14, (k, w) => k is 5 or 6 or 9 or 10 ? LEATHER : k < 2 || k > 13 ? Lit(wool, .6) : wool));
        }
        static void Barstool(Sculpt m, double u, double w, int seed)
        {
            for (int k = 0; k < 3; k++) { double a = k * 2.094 + .4 + seed; m.Stick(new[] { C(u + .052 * Math.Sin(a), 0, w + .052 * Math.Cos(a)), C(u + .030 * Math.Sin(a), .108, w + .030 * Math.Cos(a)) }, new[] { .0070, .0085 }, Lit(OAKEN, 1.1), t => 1, 7); } Turn(m, new[,] { { 0, .1060 }, { .0480, .1060 }, { .0520, .1100 }, { .0520, .1180 }, { .0470, .1210 }, { 0, .1205 } }, 18, (k, q) => Lit(HONEYWOOD, .95), C(u, 0, w));
        }

        // the hearth: two piers of fieldstones and a beam over them, a mantel shelf, the breast above; logs on two irons, a kettle on its crane, tongs, a heap of wood
        static void Hearthstone(Sculpt m, Rooms.Plan p, int seed)
        {
            double u = Rooms.HEARTH[0], back = -p.B + .006, front = back + .190; // (the hearthstone: flags, two and three behind one another)
            Beam(m, C(u, .012, front - .040), C(.272, .012, .148), C(.110, .092, .075), seed, 1, .1); for (int r = 0; r < 4; r++) { double at = -.275, z0 = back + .075 * r, z1 = z0 + .075; for (int k = 0; at < .275 - 1e-6; k++) { double wide = .095 + .085 * Sculpt.Dice(r * 7 + k, seed + 5); if (.275 - at - wide < .06) wide = .275 - at; Beam(m, C(u + at + wide / 2, .015, (z0 + z1) / 2), C(wide / 2 - .0016, .015, .0375 - .0016), Fieldtone(r * 11 + k, seed + 6), seed + r * 9 + k, 1, .35); at += wide; } }
            foreach (int e in new[] { -1, 1 }) Fieldwall(m, u + e * .195, .030, .270, front, .184, y => .062, seed + 40 + e * 7); Fieldwall(m, u, .326, Rooms.TALL + .006, front - .030, .154, y => .212 - .062 * Ease(.34, .56, y), seed + 80);
            Beam(m, C(u, .290, front - .092), C(.268, .0215, .1010), Lit(OAKEN, .95), seed + 100, 3, .5); Beam(m, C(u, .3190, front - .082), C(.292, .0080, .1160), Lit(OAKEN, 1.35), seed + 101, 3, .4);
            // the dark within, lit by the embers from below
            { int f = m.Count, first = m.Tri.Count; foreach (double y in new[] { .030, .090, .150, .275 }) foreach (double x in new[] { -.140, 0, .140 }) m.Corner(C(u + x, y, back + .004), C(0, 0, 1), Mix(C(.300, .070, .020), ASHY, Ease(.030, .160, y + Math.Abs(x) * .5))); for (int i = 0; i < 3; i++) for (int k = 0; k < 2; k++) { int a = f + i * 3 + k; m.Lay(a, a + 1, a + 3); m.Lay(a + 1, a + 4, a + 3); } m.Settle(first); }
            for (int k = 0; k < 14; k++) Orb(m, C(u - .080 + .160 * Sculpt.Dice(k, seed), .034, back + .070 + .070 * Sculpt.Dice(k, seed + 1)), .0130, .0085, .0120, t => Mix(GLOWING, ASHY, .75 * Sculpt.Dice(k, seed + 2)), 8, 5); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(u + e * .066, .034, back + .046), C(u + e * .066, .042, back + .150), C(u + e * .066, .072, back + .158) }, Even(3, .0046), Lit(WROUGHT, 1.4), t => 1, 6);
            foreach (var (z, y, r) in new[] { (.066, .056, .0150), (.100, .056, .0165), (.134, .055, .0145), (.084, .082, .0135) }) { double tilt = .012 * (Sculpt.Dice((int)(z * 1000), seed) - .5); m.Stick(new[] { C(u - .096, y - tilt, back + z), C(u + .096, y + tilt, back + z) }, Even(2, r), C(.130, .070, .035), t => 1, 9); foreach (int e in new[] { -1, 1 }) Posed(m, C(u + e * .0965, y + e * tilt, back + z), C(e, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { r * .96, 0 }, { r * .5, .0012 }, { 0, .0014 } }, 10, (k, a) => k == 0 ? C(.200, .110, .050) : C(.620, .300, .090))); }
            foreach (var (x, h, r) in new[] { (-.036, .060, .014), (.004, .078, .017), (.040, .055, .013) }) m.Stick(new[] { C(u + x, .070, back + .098), C(u + x * .8, .070 + h * .5, back + .100), C(u + x * .6, .070 + h, back + .098) }, new[] { r, r * .7, .0006 }, x == .004 ? LAMPGLASS : ROOMFLAME, t => 1, 8);
            // the kettle on the crane
            double kx = u + .010, kz = back + .112; m.Stick(new[] { C(u - .128, .150, back + .120), C(u - .128, .262, back + .120), C(u - .100, .266, kz), C(kx, .262, kz) }, Even(4, .0050), Lit(WROUGHT, 1.3), t => 1, 7); m.Stick(new[] { C(u - .126, .190, back + .120), C(u - .060, .260, kz) }, Even(2, .0036), Lit(WROUGHT, 1.3), t => 1, 6); m.Stick(new[] { C(kx, .262, kz), C(kx, .236, kz) }, Even(2, .0030), Lit(WROUGHT, 1.6), t => 1, 5);
            var hoop = new double[9][]; for (int k = 0; k <= 8; k++) { double a = Math.PI * k / 8; hoop[k] = C(kx - .040 * Math.Cos(a), .196 + .040 * Math.Sin(a), kz); } m.Stick(hoop, Even(9, .0026), Lit(WROUGHT, 1.6), t => 1, 5); Turn(m, new[,] { { 0, .1400 }, { .0240, .1410 }, { .0420, .1530 }, { .0480, .1720 }, { .0440, .1900 }, { .0400, .1950 }, { .0430, .1980 }, { .0430, .2010 }, { .0370, .2010 }, { .0350, .1950 }, { 0, .1940 } }, 20, (k, a) => k > 8 ? C(.560, .270, .060) : Lit(WROUGHT, k is 6 or 7 ? 2.0 : 1.25), C(kx, 0, kz));
            foreach (var (dx, dz, c) in new[] { (-.012, .010, ROOMOCHRE), (.014, -.004, C(.180, .360, .080)), (.002, -.018, C(.620, .160, .050)) }) Orb(m, C(kx + dx, .1945, kz + dz), .0070, .0034, .0070, t => c, 8, 4);
            // on the mantel: plates, two candlesticks, a small ship; tongs and a shovel at the side; wood
            double top = .3275, mz = front - .070; foreach (int e in new[] { -1, 1 }) { Turn(m, new[,] { { .0180, 0 }, { .0190, .0030 }, { .0070, .0070 }, { .0050, .0240 }, { .0090, .0280 }, { .0090, .0330 }, { 0, .0330 } }, 12, (k, a) => GILDING, C(u + e * .235, top, mz)); m.Stick(new[] { C(u + e * .235, top + .032, mz), C(u + e * .235, top + .078, mz) }, new[] { .0062, .0058 }, SHEETED, t => 1, 9); m.Stick(new[] { C(u + e * .235, top + .078, mz), C(u + e * .235, top + .086, mz), C(u + e * .235, top + .098, mz) }, new[] { .0030, .0044, .0004 }, LAMPGLASS, t => 1, 7); }
            foreach (double x in new[] { -.155, .160 }) Posed(m, C(u + x, top + .033, front - .036), C(0, .20, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0170, 0 }, { .0230, .0010 }, { .0340, .0060 }, { .0355, .0076 }, { .0330, .0078 }, { .0230, .0036 }, { 0, .0032 } }, 18, (r, w) => r is 2 or 3 or 4 ? x < 0 ? ROOMROSE : Lit(LAGOON, 1.6) : r == 6 ? x < 0 ? GILDING : CORALINK : CHINA));
            Smallship(m, C(u, top, front - .040), seed + 120); double px = u + .285; m.Stick(new[] { C(px, .004, front - .010), C(px + .008, .235, front - .060) }, Even(2, .0036), Lit(WROUGHT, 1.7), t => 1, 6); Orb(m, C(px + .008, .240, front - .061), .0070, .0070, .0070, t => GILDING, 8, 6); Beam(m, C(px, .012, front - .010), C(.018, .012, .0030), Lit(WROUGHT, 1.7), seed + 121, 1);
            for (int row = 0; row < 3; row++) for (int k = 0; k < 4 - row; k++) { double r = .0230 + .0030 * Sculpt.Dice(row * 5 + k, seed + 130), at = 1.262 + .047 * k + .0235 * row; Cordwood(m, C(at, r + .041 * row, back + .010), C(at, r + .041 * row, back + .165 + .02 * Sculpt.Dice(k, seed + 131)), r, seed + 132 + row * 5 + k); }
        }
        // a ship a hand long on its stand: a hull, two masts, sails
        static void Smallship(Sculpt m, double[] at, int seed) => Ornaments.Put(m, q => Shipform(q, C(0, 0, 0), seed), at, 1.45, .12);
        static void Shipform(Sculpt m, double[] at, int seed)
        {
            foreach (int e in new[] { -1, 1 }) Beam(m, C(at[0] + e * .030, at[1] + .006, at[2]), C(.0040, .0060, .0120), DARKWOOD, seed + e, 1); Sail(m, 14, 8, (s, t) => { double x = s * 2 - 1, wide = .0210 * Math.Pow(Math.Max(0, 1 - x * x), .55), a = Math.PI * t; return C(at[0] + .066 * x * (1 + .10 * Math.Abs(Math.Cos(a))), at[1] + .030 + .010 * x * x - .0240 * Math.Sin(a) * Math.Pow(Math.Max(0, 1 - x * x * .8), .5), at[2] - wide * Math.Cos(a)); }, (s, t) => .0010, (s, t, up) => t is > .18 and < .30 || t is > .70 and < .82 ? SHEETED : t is < .18 or > .82 ? ROOMROSE : C(.260, .120, .050));
            Beam(m, C(at[0], at[1] + .0290, at[2]), C(.050, .0014, .0120), Lit(HONEYWOOD, 1.1), seed + 2, 2); foreach (var (x, high) in new[] { (-.022, .084), (.022, .096) }) { m.Stick(new[] { C(at[0] + x, at[1] + .028, at[2]), C(at[0] + x, at[1] + .028 + high, at[2]) }, new[] { .0022, .0012 }, DARKWOOD, t => 1, 5); double foot = at[1] + .040, h = high * .76, x0 = at[0] + x; Sail(m, 6, 6, (s, t) => C(x0 + (s * 2 - 1) * (.0200 - .0060 * t), foot + h * t, at[2] + .0040 + .0090 * Math.Sin(Math.PI * t) * (1 - Math.Pow(s * 2 - 1, 2) * .5)), (s, t) => .0008, (s, t, up) => Math.Abs(t - .5) < .05 ? C(.70, .62, .46) : SHEETED); }
        }

        // the bar: a front of panels, a thick top with mugs, bread and a bell; casks on their cradle, shelves with jugs behind it
        static void Barfront(Sculpt m, Rooms.Plan p, int seed)
        {
            double u = Rooms.BAR[0], w = Rooms.BAR[1]; const double LONG = .250, TOP = .262; Beam(m, C(u, .012, w), C(.050, .012, LONG), Lit(DARKWOOD, 1.2), seed, 2, .2); Beam(m, C(u, .130, w), C(.044, .112, LONG - .004), Lit(OAKEN, .85), seed + 1, 2, .2); Beam(m, C(u + .004, TOP - .0100, w), C(.070, .0100, LONG + .022), Lit(HONEYWOOD, .95), seed + 2, 2, .5);
            var dye = Lit(LAGOON, .8); for (int k = 0; k < 4; k++) { double z = w - LONG + LONG / 4 * (2 * k + 1); Beam(m, C(u + .0445, .128, z), C(.0030, .078, LONG / 4 - .012), dye, seed + 3 + k, 3, .3); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u + .0475, .128 + e * .084, z), C(.0040, .0070, LONG / 4 - .004), Lit(OAKEN, 1.25), seed + 8, 2, .3); Beam(m, C(u + .0475, .128, z + e * (LONG / 4 - .006)), C(.0040, .088, .0060), Lit(OAKEN, 1.25), seed + 9, 3, .3); } for (int q = 0; q < 5; q++) { double a = 2 * Math.PI * q / 5; Dab(m, C(u + .0482, .128 + .017 * Math.Cos(a), z + .017 * Math.Sin(a)), C(1, 0, 0), .0095, ROOMOCHRE); } Dab(m, C(u + .0486, .128, z), C(1, 0, 0), .0080, SHEETED); }
            m.Stick(new[] { C(u + .078, .052, w - LONG + .01), C(u + .078, .052, w + LONG - .01) }, Even(2, .0052), GILDING, t => 1, 8); foreach (double e in new[] { -.23, 0, .23 }) m.Stick(new[] { C(u + .044, .052, w + e), C(u + .078, .052, w + e) }, Even(2, .0040), GILDING, t => 1, 6);
            foreach (var (x, z, turn) in new[] { (.026, .200, .5), (.040, .140, 2.4), (.020, -.040, -1.2), (-.040, .150, .2) }) Ornaments.Put(m, q => TravelMug(q), C(u + x, TOP, w + z), 1, turn); Oillamp(m, C(u + .012, TOP, w - .205)); Ornaments.Put(m, q => Potjug(q, 3), C(u - .020, TOP, w + .060), .56);
            Beam(m, C(u + .022, TOP + .0040, w - .115), C(.030, .0040, .048), Lit(OAKEN, 1.3), seed + 12, 2, .4); Loaf(m, C(u + .020, TOP + .0080, w - .115), .038, .030, .024, C(.560, .270, .070), 3); Turn(m, new[,] { { .0170, 0 }, { .0180, .0020 }, { .0130, .0080 }, { .0110, .0180 }, { .0060, .0230 }, { .0030, .0240 }, { 0, .0260 } }, 14, (k, a) => GILDING, C(u + .046, TOP, w + .248));
            // two casks lie with their heads to the room, a tap in each, a pail below
            foreach (double z in new[] { .365, .548 }) { Posed(m, C(-1.430, .112, z), C(1, 0, 0), C(0, 1, 0), q => Garrison.Cask(q, 0, 0, 0, .080, .240, seed + 20 + z * 10)); m.Stick(new[] { C(-1.194, .062, z), C(-1.164, .062, z), C(-1.160, .048, z) }, new[] { .0062, .0056, .0050 }, GILDING, t => 1, 8); m.Stick(new[] { C(-1.172, .064, z), C(-1.172, .082, z) }, Even(2, .0040), GILDING, t => 1, 6); Orb(m, C(-1.172, .084, z), .0110, .0040, .0050, t => GILDING, 9, 5); }
            foreach (double x in new[] { -1.380, -1.240 }) { Beam(m, C(x, .014, .456), C(.016, .014, .180), Lit(OAKEN, .9), seed + 24, 2, .3); foreach (double z in new[] { .280, .456, .632 }) Beam(m, C(x, .034, z), C(.014, .022, .014), Lit(OAKEN, .8), seed + 25, 1, .8); } Ornaments.Put(m, q => TravelMug(q), C(-1.158, 0, .365), .95, 1.9);
        }

        // the stairs to the rooms above, along the back wall: they go up to the left; under them a wall of boards with a little door
        static void Upstairs(Sculpt m, Rooms.Plan p, int seed)
        {
            const int N = 9; const double FROM = -.285, TO = -.930, WIDE = .070; double z = -p.B + WIDE + .004, step = (FROM - TO) / N, rise = Rooms.TALL / (N + .3); for (int k = 0; k < N; k++)
            {
                double at = FROM - step * (k + .5), y = rise * (k + 1); Beam(m, C(at + .004, y - .0070, z + .004), C(step / 2 + .010, .0070, WIDE + .004), Lit(HONEYWOOD, .95 + .15 * Sculpt.Dice(k, seed)), seed + k, 2, .5); Beam(m, C(at + step / 2 - .004, y - rise / 2 - .005, z), C(.0045, rise / 2 - .004, WIDE - .003), Lit(OAKEN, .75), seed + 20 + k, 2, .2);
                Beam(m, C(at, (y - .014) / 2, z + WIDE - .006), C(step / 2 - .0010, (y - .014) / 2, .0050), Lit(OAKEN, .92 + .22 * Sculpt.Dice(k, seed + 1)), seed + 40 + k, 3, .3); foreach (double e in new[] { -.25, .25 }) if (y + .16 < Rooms.TALL + .10) Turn(m, new[,] { { .0060, 0 }, { .0075, .0100 }, { .0048, .0300 }, { .0078, .0800 }, { .0050, .1200 }, { .0060, .1500 } }, 8, (q, a) => SHEETED, C(at + e * step, y, z + WIDE - .004));
            }
            double slope = rise / step, lx = FROM - step * .25, hx = FROM - step * (N - 2.2); double[] Rail(double x) => C(x, rise + (FROM - step * .5 - x) * slope + .156, z + WIDE - .004); m.Stick(new[] { Rail(lx), Rail(hx) }, Even(2, .0095), Lit(OAKEN, 1.4), t => 1, 9); Turn(m, new[,] { { .0130, 0 }, { .0130, .0300 }, { .0090, .0400 }, { .0120, .1000 }, { .0090, .1700 }, { .0135, .1850 }, { .0135, .2050 }, { .0080, .2100 }, { .0140, .2220 }, { .0100, .2350 }, { 0, .2380 } }, 12, (k, a) => Lit(OAKEN, 1.35), C(FROM + .006, 0, z + WIDE - .004));
            double dx = TO + .125; Beam(m, C(dx, .150, z + WIDE + .0010), C(.078, .142, .0040), Lit(LAGOON, .75), seed + 60, 3, .4); foreach (double y in new[] { .070, .235 }) Beam(m, C(dx - .030, y, z + WIDE + .0060), C(.042, .0050, .0012), WROUGHT, seed + 61, 1); m.Stick(new[] { C(dx + .056, .140, z + WIDE + .005), C(dx + .056, .142, z + WIDE + .016), C(dx + .056, .160, z + WIDE + .016), C(dx + .056, .162, z + WIDE + .005) }, Even(4, .0030), GILDING, t => 1, 6);
        }

        // a long table with two benches; on it bowls, bread, a pie or fish, a candle
        static void Taptable(Sculpt m, double u, double w, int which, int seed)
        {
            Boardtable(m, u, Rooms.TABLETOP, w, .220, .088, 3, seed); foreach (int e in new[] { -1, 1 }) Boardbench(m, u, .117, w + e * Rooms.BENCHOFF, .205, .042, seed + 20 + e * 5); const double TOP = Rooms.TABLETOP; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 })
            {
                double x = u + s * Rooms.SEATS, z = w + e * .050; if ((s + e + which) % 2 == 0 || s < 0) { Turn(m, new[,] { { 0, 0 }, { .0130, 0 }, { .0150, .0030 }, { .0250, .0140 }, { .0260, .0160 }, { .0235, .0160 }, { .0215, .0120 }, { 0, .0115 } }, 16, (k, a) => k > 5 ? C(.580, .280, .060) : k is 3 or 4 ? Lit(HONEYWOOD, 1.3) : Lit(HONEYWOOD, .95), C(x, TOP, z)); foreach (var (a, c) in new[] { (.4, ROOMOCHRE), (2.6, C(.180, .360, .080)), (4.5, C(.640, .180, .060)) }) Orb(m, C(x + .010 * Math.Sin(a), TOP + .0125, z + .010 * Math.Cos(a)), .0048, .0024, .0048, t => c, 7, 4); m.Stick(new[] { C(x + .012, TOP + .016, z - .004), C(x + .044, TOP + .023, z - .012 * e) }, new[] { .0036, .0022 }, Lit(OAKEN, 1.7), t => 1, 5); }
                Ornaments.Put(m, q => TravelMug(q), C(x + s * .052, TOP, z + e * .006), .92, s * 1.3 + e);
            }
            Turn(m, new[,] { { .0230, 0 }, { .0240, .0030 }, { .0220, .0040 }, { .0080, .0050 }, { .0060, .0160 }, { .0095, .0190 }, { .0095, .0230 }, { 0, .0230 } }, 14, (k, a) => GILDING, C(u, TOP, w)); m.Stick(new[] { C(u, TOP + .022, w), C(u, TOP + .058, w) }, new[] { .0068, .0062 }, SHEETED, t => 1, 9); m.Stick(new[] { C(u, TOP + .058, w), C(u, TOP + .066, w), C(u, TOP + .080, w) }, new[] { .0030, .0046, .0004 }, LAMPGLASS, t => 1, 7);
            if (which == 0) { Beam(m, C(u - .045, TOP + .0040, w), C(.036, .0040, .024), Lit(OAKEN, 1.3), seed + 40, 2, .4); Loaf(m, C(u - .048, TOP + .0080, w), .030, .026, .019, C(.560, .270, .070), 3); } else Pie(m, C(u + .050, TOP + .0005, w), .036, C(.500, .060, .080));
        }

        // what hangs on the walls: over the hearth nothing but its stones; by the back window a picture of the lighthouse, garlands of hops, strings of onions; coats and a hat by the settle; a horseshoe over the door
        static void Taphangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 1900 + side * 30; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d); if (side == 3)
            {
                // bottles and plates in the corner behind the bar
                foreach (double y in new[] { .310, .440 }) { Wallbeam(m, p, 3, -1.215, y, .036, .170, .0060, .0320, Lit(OAKEN, 1.35), seed + 40, 2, .3); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 3, -1.215 + e * .135, y - .020, .020, .0060, .0160, .0180, Lit(OAKEN, 1.1), seed + 41); }
                for (int k = 0; k < 6; k++) { var at = Onwall(p, 3, -1.350 + .054 * k, .316, .036); var c = k % 3 == 0 ? C(.110, .260, .120) : k % 3 == 1 ? C(.420, .160, .050) : C(.120, .230, .330); Turn(m, new[,] { { 0, 0 }, { .0150, 0 }, { .0165, .0040 }, { .0165, .0380 }, { .0070, .0520 }, { .0064, .0700 }, { .0080, .0710 }, { .0080, .0750 }, { 0, .0750 } }, 12, (q, a) => q > 5 ? Lit(OAKEN, 1.5) : q == 3 ? Lit(c, 1.4) : c, at); }
                for (int k = 0; k < 4; k++) { int own = k; Posed(m, Onwall(p, 3, -1.340 + .083 * k, .4815, .018), C(0, .24, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0170, 0 }, { .0230, .0010 }, { .0340, .0060 }, { .0355, .0076 }, { .0330, .0078 }, { .0230, .0036 }, { 0, .0032 } }, 18, (r, a) => r is 2 or 3 or 4 ? own % 2 == 1 ? ROOMROSE : Lit(LAGOON, 1.6) : r == 6 ? GILDING : CHINA)); }
                Hungup(m, p, 3, .400, .420, .098, .076, (a, b) => { double sea = -.36 + .02 * Math.Sin(a * 14), hill = -.36 + .40 * Ease(-.1, .9, a), body = .115 - .040 * Ease(-.1, .62, b); bool tower = Math.Abs(a - .42) < body && b > hill - .1 && b < .62, lamp = Math.Abs(a - .42) < .070 && b >= .62 && b < .78, roof = b >= .78 && Math.Abs(a - .42) < .10 * (1 - (b - .78) / .14), beam = a < .36 && Math.Abs(b - .70 + (a - .36) * .10) < .05 + .10 * (.36 - a); return tower ? Math.Floor((b + 1) * 4.2) % 2 == 0 ? C(.640, .120, .080) : SHEETED : lamp ? LAMPGLASS : roof ? C(.400, .060, .050) : b < hill && a > -.2 ? C(.150, .260, .100) : b < sea ? Mix(C(.030, .130, .260), C(.090, .300, .400), Ease(-1, sea, b)) : Lit(Mix(C(.780, .400, .220), C(.130, .200, .360), Ease(-.36, .7, b)), beam ? 1.7 : 1); }, seed, .0058);
                Hopswag(m, new[] { W(-.900, .600, .016), W(-.440, .596, .016), W(.020, .600, .016), W(.330, .598, .016), W(.640, .600, .016) }, seed + 5); return;
            }
            if (side == 0)
            {
                Wallbeam(m, p, 0, .420, .430, .006, .105, .0120, .0060, Lit(OAKEN, 1.3), seed); foreach (double s in new[] { -.070, 0, .070 }) m.Stick(new[] { W(.420 + s, .430, .010), W(.420 + s, .436, .034) }, new[] { .0050, .0062 }, Lit(OAKEN, 1.5), t => 1, 7); foreach (var (s, c, l) in new[] { (-.070, C(.110, .200, .420), .215), (.070, C(.150, .280, .120), .190) }) Longcoat(m, p, 0, .420 + s, .422, l, c);
                Posed(m, W(.420, .420, .026), Plus(Inward(0), C(0, .6, 0), 1), C(0, 1, 0), q => Turn(q, new[,] { { .0480, .0020 }, { .0500, .0050 }, { .0310, .0090 }, { .0290, .0230 }, { .0220, .0330 }, { 0, .0350 } }, 20, (k, w) => k == 2 ? ROOMROSE : Lit(C(.330, .190, .090), .95)));
                Hopswag(m, new[] { W(-.600, .600, .016), W(-.200, .596, .016), W(.200, .600, .016), W(.600, .596, .016) }, seed + 5); return;
            }
            if (side == 1)
            {
                // the shelf with jugs, over the head of who keeps the bar
                foreach (double y in new[] { .310, .440 }) { Wallbeam(m, p, 1, -.300, y, .040, .135, .0060, .0360, Lit(OAKEN, 1.35), seed + 30, 2, .3); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 1, -.300 + e * .105, y - .020, .022, .0060, .0160, .0200, Lit(OAKEN, 1.1), seed + 31); } for (int k = 0; k < 4; k++) { int own = k; Ornaments.Put(m, q => Potjug(q, (own * 2 + 1) % 6), Onwall(p, 1, -.402 + .068 * k, .316, .040), .50, own * 1.1); if (k < 3) Ornaments.Put(m, q => TravelMug(q), Onwall(p, 1, -.390 + .060 * k, .446, .040), .95, 1.2 + own); } Ornaments.Put(m, q => Garrison.Cask(q, 0, 0, 0, .030, .068, seed + 35), Onwall(p, 1, -.205, .446, .040), 1);
                // strings of onions and of peppers, a round board with the sign of the house
                foreach (var (s, c, n) in new[] { (.215, C(.620, .300, .090), 7), (.285, C(.620, .070, .040), 9) }) { m.Stick(new[] { W(s, .570, .012), W(s, .340, .014) }, Even(2, .0030), STRAWGOLD, t => 1, 5); for (int k = 0; k < n; k++) foreach (int e in new[] { -1, 1 }) { double y = .545 - .190 * k / (n - 1); if (n == 7) Orb(m, W(s + e * .013, y, .020), .0150, .0135, .0150, t => Lit(c, .85 + .3 * (t + 1) / 2), 10, 7); else m.Stick(new[] { W(s + e * .004, y, .016), W(s + e * .016, y - .008, .022), W(s + e * .020, y - .024, .022) }, new[] { .0056, .0050, .0012 }, c, t => 1, 7); } }
                Posed(m, W(.470, .480, .004), Inward(1), C(0, 1, 0), q => { Turn(q, new[,] { { .0860, 0 }, { .0900, .0060 }, { .0820, .0110 }, { .0780, .0080 }, { 0, .0080 } }, 28, (k, a) => k < 3 ? Lit(OAKEN, 1.3) : CURTAINTEAL); Ornaments.Put(q, b => Signmug(b, .0118), C(0, 0, 0), .78); }); Hopswag(m, new[] { W(-.600, .600, .016), W(-.200, .596, .016), W(.180, .600, .016) }, seed + 5); return;
            }
            // over the door a horseshoe, on both sides of it lanterns
            var shoe = new double[11][]; for (int k = 0; k <= 10; k++) { double a = .5 + (2 * Math.PI - 1.0) * k / 10; shoe[k] = W(p.Door + .034 * Math.Sin(a), .545 + .038 * Math.Cos(a), .008); } m.Stick(shoe, Even(11, .0062), Lit(WROUGHT, 1.8), t => 1, 7);
            foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, 2, p.Door + e * .300, .470, .012, .0050, .0050, .0160, WROUGHT, seed + 20, 1); Turn(m, new[,] { { .0150, 0 }, { .0170, .0030 }, { .0130, .0050 }, { .0135, .0380 }, { .0180, .0400 }, { .0090, .0500 }, { 0, .0520 } }, 8, (k, a) => k == 3 ? LAMPGLASS : k == 2 ? LAMPGLASS : Lit(WROUGHT, 1.5), W(p.Door + e * .300, .412, .034)); }
        }
        static void Longcoat(Sculpt m, Rooms.Plan p, int side, double s0, double top, double length, double[] coat) => Sail(m, 14, 9, (a, t) => { double r = .020 + .026 * Math.Pow(t, .6), w = (a - .5) * 2.6; return Onwall(p, side, s0 + r * 1.25 * Math.Sin(w), top - length * t, .012 + r * .55 * Math.Cos(w) + .0025 * Math.Sin(a * 30) * t); }, (a, t) => .0012, (a, t, up) => t > .94 ? Lit(coat, .6) : Math.Abs(a - .5) < .035 ? Lit(coat, 1.8) : Lit(coat, .95 + .18 * Math.Cos(a * 30)));
        // a garland of hops from nail to nail: a stalk, leaves on both sides, a few cones
        static void Hopswag(Sculpt m, double[][] nails, int seed)
        {
            for (int n = 0; n + 1 < nails.Length; n++)
            {
                double[] a = nails[n], b = nails[n + 1]; double far = Math.Sqrt((a[0] - b[0]) * (a[0] - b[0]) + (a[2] - b[2]) * (a[2] - b[2])); double[] On(double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t - far * .14 * 4 * t * (1 - t), a[2] + (b[2] - a[2]) * t); var way = new double[9][]; for (int k = 0; k <= 8; k++) way[k] = On(k / 8.0); m.Stick(way, Even(9, .0030), C(.170, .220, .060), t => 1, 5);
                var n0 = Math.Abs(a[2] - b[2]) < .01 ? C(0, 0, 1) : C(a[0] < 0 ? 1 : -1, 0, 0); int leaves = (int)(far / .017); for (int k = 0; k <= leaves; k++) { var at = On((k + .5 * Sculpt.Dice(k, seed)) / (leaves + 1)); double low = .017 * (Sculpt.Dice(k, seed + 1) - .55), out1 = .004 + .008 * Sculpt.Dice(k, seed + 2); var q = Plus(C(at[0], at[1] + low, at[2]), n0, out1); if (k % 5 == 3) Orb(m, Plus(q, C(0, -1, 0), .010), .0072, .0105, .0072, t => C(.480, .560, .180), 8, 6); else Dab(m, q, Sculpt.Unit(Plus(n0, C(Sculpt.Dice(k, seed + 3) - .5, .35, Sculpt.Dice(k, seed + 4) - .5), .9)), .0135, Lit(C(.130, .270, .060), .75 + .7 * Sculpt.Dice(k, seed + 5))); }
            }
        }
    }

    public sealed partial class HouseLife
    {
        static readonly string[] TREATS = { "пьёт квас", "ест похлёбку", "угощается пирогом", "беседует за столом" };
        // step U1192: a traveller of the inn is here too
        public One Lodge(Inn.Guest g, bool already) => Come(new One { G = g, K = g.Col }, already);
        bool Hosts(One o) => o.G == null && !o.Child && List.Find(x => x.G == null && !x.Child) == o;
        bool Fiddles(One o) => o.G != null && List.Find(x => x.G != null) == o;
        // somebody plays the fiddle just now
        public bool Music => List.Exists(o => o.Settled && o.At.Place == "fiddle");

        void Revels(out double doorU, out double doorW)
        {
            doorU = 0; doorW = P.B - .070; Aisle = 0; void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, string place, double seat = 0, double fu = double.NaN, double fw = double.NaN, double beat = 6) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Child = false, Place = place, Beat = beat }); double lane = Rooms.KEEPLANE;
            Add("наливает квас", lane, -.110, Math.PI / 2, Figure.Stance.Stand, Figure.Hands.Work, "keeper", beat: 3.4); Add("протирает кружки", lane, -.290, Math.PI / 2, Figure.Stance.Stand, Figure.Hands.Hold, "keeper"); Add("нацеживает квас из бочки", -1.050, .370, -Math.PI / 2, Figure.Stance.Stand, Figure.Hands.Work, "keeper", beat: 3); Add("помешивает похлёбку", .885, -.300, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, "keeper", beat: 3.2);
            foreach (double u in Rooms.TABLES) foreach (int e in new[] { -1, 1 }) foreach (int s in new[] { -1, 1 }) Add(TREATS[0], u + s * Rooms.SEATS, Rooms.TABLEW + e * Rooms.BENCHOFF, e < 0 ? 0 : Math.PI, Figure.Stance.Sit, Figure.Hands.Hold, "board", .122, fw: e < 0 ? Rooms.REARWAY : Rooms.FOREWAY);
            foreach (int e in new[] { -1, 1 }) Add("греется у очага", Rooms.SETTLE[0] - .012, Rooms.SETTLE[1] + e * .085, -Math.PI / 2, Figure.Stance.Sit, Figure.Hands.Knees, "settle", .124, 1.225); foreach (int e in new[] { -1, 1 }) Add("играет в шашки", Rooms.DRAUGHTS[0] + e * .140, Rooms.DRAUGHTS[1], -e * Math.PI / 2, Figure.Stance.Sit, Figure.Hands.Hold, "draughts", .122, Rooms.DRAUGHTS[0] + e * .200, Rooms.FOREWAY); Add("смотрит в окно", 0, -.480, Math.PI, Figure.Stance.Stand, Figure.Hands.Down, "window"); Add("играет на скрипке", Rooms.STOOL[0], Rooms.STOOL[1], -.40, Figure.Stance.Sit, Figure.Hands.Hold, "fiddle", .122, fw: Rooms.STOOL[1] + .095);
            Cat = new Puss { U = Rooms.LODGECAT[0], W = Rooms.LODGECAT[1], Lift = .010, Rot = -1.1, Does = HEARTHSIDE, Coat = Math.Abs(P.Seed) % Cats.N, Name = CATS[P.Seed % CATS.Length] };
        }
        const string HEARTHSIDE = "спит у очага";
        Spot Table(One o, List<Spot> free)
        {
            bool hosts = Hosts(o), plays = Fiddles(o); free.RemoveAll(s => s.Place == "keeper" != hosts || s.Place == "fiddle" && !plays); if (plays) { if (o.At != null && o.At.Place == "fiddle" && rnd.NextDouble() < .8) return null; if (free.Find(s => s.Place == "fiddle") is Spot stool && (o.At == null || rnd.NextDouble() < .9)) return stool; } if (List.Count < 3) free.RemoveAll(s => s.Place == "draughts"); if (free.Count == 0) return null; if (!hosts && free.Find(s => s.Place == "draughts") is Spot board && List.Exists(x => x != o && x.At != null && x.At.Place == "draughts")) return board;
            if (hosts) return clock < .5 ? free.Find(s => s.U < -1) ?? free[0] : free[rnd.Next(free.Count)]; var seats = free.FindAll(s => s.Place == "board"); var at = seats.Count > 0 && rnd.NextDouble() < .8 ? seats[rnd.Next(seats.Count)] : free[rnd.Next(free.Count)];
            if (at.Place == "board") { bool hears = Music && rnd.NextDouble() < .5; int k = rnd.Next(TREATS.Length); if (k == 3 && !List.Exists(x => x != o && x.At != null && x.At.Place == "board")) k = 0; at.Does = hears ? "слушает скрипку" : TREATS[k]; at.Hands = hears ? Figure.Hands.Knees : k == 3 ? Figure.Hands.Talk : Figure.Hands.Hold; } return at;
        }
        // before the tables or behind them; round the bar's end to its other side, and across where there is room between the tables
        static readonly double[] CROSSINGS = { -.800, 0, .765 };
        void Byways(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); void Go(double x, double z) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw }; if (TerraMath.JsHypot(l[0] - x, l[1] - z) > 1e-3) o.Way.Add(new[] { x, z }); }
            bool Behind(double x, double z) => x < Rooms.BAR[0] - .05 && z < .2; bool from = Behind(fu, fw), to = Behind(u, w); if (from && to) { Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w }); return; }
            double x0 = fu, x1 = u, z0 = fw > .2 ? Rooms.FOREWAY : Rooms.REARWAY, z1 = w > .2 ? Rooms.FOREWAY : Rooms.REARWAY; if (from) { Go(Rooms.KEEPLANE, Rooms.ROUNDBAR); Go(CROSSINGS[0] - .06, Rooms.ROUNDBAR); x0 = CROSSINGS[0]; z0 = z1; Go(x0, z0); } else { if (to) { x1 = CROSSINGS[0]; z1 = z0; } Go(x0, z0); }
            if (z0 != z1) { double best = CROSSINGS.OrderBy(c => Math.Abs(c - x0) + Math.Abs(c - x1)).First(); Go(best, z0); Go(best, z1); } Go(x1, z1); if (to) { Go(CROSSINGS[0] - .06, Rooms.ROUNDBAR); Go(Rooms.KEEPLANE, Rooms.ROUNDBAR); } Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w });
        }
        string Reckoning()
        {
            var by = new List<string>(); foreach (var o in List.OrderBy(x => Hosts(x) ? 0 : x.Settled && x.At.Place == "fiddle" ? 1 : x.Settled ? 2 : 3)) if (by.Count < 2) by.Add((o.G != null ? Strangers.FEMALE[o.K % Strangers.FEMALE.Length] ? "путница" : "путник" : Folk.Name(o.K)) + " " + o.Does); int guests = List.Count(o => !Hosts(o)); return string.Join(", ", by) + (guests > 1 ? ". Гостей: " + guests : "");
        }
    }
}
