// Step U1248 (Core/Rooms, Core/Bankers): a look into the port bank. Behind the counter with its brass bars stands the safe with the settlement's coins: the more there are, the fuller its shelves. At the press on the right a mark is
// made; how far it is shows the piece itself and the dial on the left wall. What is ready lies in the tray on the counter, what the settlement has hangs on the velvet by the safe. At the left the residents' own boxes, at the right a
// bench and a clay pig. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string BANKHOUSE = "bld_portbank"; public const int CELLROWS = 5, CELLCOLS = 5, PEGS = 12, PAIRS = 16, BAGS = 3, TRAYED = 2, MARKSTEPS = 3;
        // the counter: how high, its middle and its half depth, where it ends
        public const double TILLY = .170, TILLW = .045, TILLHALF = .040, TILLEND = .130;
        // the safe: its middle, half its width, its back and front, how high; the heights of its shelves; half a leaf's width is that of the opening
        public const double SAFEU = -.135, SAFEHALF = .135, SAFEBACK = -.420, SAFEFRONT = -.270, SAFETOP = .360, LEAFWIDE = .121, LEAFHIGH = .296, LEAFY = .034; public static readonly double[] SAFEY = { .040, .150, .256 };
        // the press: its table, how high the table is, how high the die; how far the screw comes down, how far its arm turns for that
        public static readonly double[] PRESSAT = { .345, -.165 }; public const double PRESSY = .100, DIEY = .1180, SCREWUP = .1580, SCREWFALL = .0340, SCREWTURN = 2.4, ARMLONG = .066;
        public static readonly double[] SCALESAT = { -.035, TILLY, .045 }, TRAYAT = { .088, TILLY, .044 }, VELVETAT = { .205, .425 }, DIALAT = { -.205, .470 }, PIGAT = { .392, .045 }, LEDGERAT = { -.345, TILLY, .034 }, POUCHAT = { -.235, TILLY, .050 }, DISCAT = { .235, .215 }, SETTLEAT = { .392, .325 }, BANKCATAT = { -.205, .366, -.348 };
        public const double PIGY = .0700, PIGSLOT = .0455, CELLU = .052, CELLWIDE = .0540, CELLHIGH = .0600, CELLMID = .255, CELLFOOT = .075, SETTLEY = .112, SCALEUP = .0820, SCALEARM = .0400, SCALELOW = .0520, MARKR = .0165;
        // the k-th pair of stacks in the safe, two shelves of eight; the bags on the lowest: first the one that always lies there, then the one that is counted, then a visitor's
        public static double[] Pairspot(int k) => new[] { SAFEU + (k % 8 - 3.5) * .0285, SAFEY[1 + k / 8], -.3600 };
        public static double[] Bagspot(int slot) => new[] { SAFEU + (slot == 0 ? -.074 : slot == 1 ? 0 : .074), SAFEY[0], -.3350 };
        // a mark: in the tray, on the velvet, on the press
        public static double[] Trayspot(int k) => new[] { TRAYAT[0] + (k == 0 ? -.0195 : .0195), TRAYAT[1] + .0085, TRAYAT[2] - .0040 };
        public static double[] Pegspot(Plan p, int k) => new[] { VELVETAT[0] + (k % 4 - 1.5) * .0580, VELVETAT[1] + .0640 - .0680 * (k / 4), -p.B + .0260 };
        public static double[] Cellspot(Plan p, int cell) => new[] { -p.A + CELLU, CELLFOOT + CELLHIGH * (cell / CELLCOLS), CELLMID + (2 - cell % CELLCOLS) * CELLWIDE };
        // which boxes are opened: those before whoever stands there (the view draws them)
        public static bool Cellopens(int cell) => cell / CELLCOLS >= 2 && cell % CELLCOLS < 3;
        // how many pairs of stacks are seen for so many coins: the first of them show at once, a full safe is about eight thousand
        public static int Hoard(int coins) => coins <= 0 ? 0 : Math.Max(1, Math.Min(PAIRS, (int)Math.Round(PAIRS * Math.Log(1 + coins / 40.0) / Math.Log(1 + 8000 / 40.0))));
        // the safe, the press, the tray, the velvet, the boxes, the pig, the dial: what can be touched
        public static readonly double[][] BANKSIGHTS = { new[] { SAFEU, .200, -.290 }, new[] { PRESSAT[0], .190, PRESSAT[1] }, new[] { TRAYAT[0], TILLY + .010, TRAYAT[2] }, new[] { VELVETAT[0], VELVETAT[1], -.400 }, new[] { -.390, .200, CELLMID }, new[] { PIGAT[0], .095, PIGAT[1] }, new[] { -.395, DIALAT[1], DIALAT[0] } };
        static Plan Tillroom(string model) { var p = new Plan { Model = model, Tills = true, Turn = Workplaces.Turn("portbank"), Floor = .120, U0 = -.605, U1 = .363, W0 = -.623, W1 = .307, Door = -.1115 }; Lay(p); return p; }
        // what of the house's own model stands before the front wall or hangs over it: the barrels, the crane with its rope and crate
        static bool Outbank(double foot, double left, double back, double top, Plan p) => back > p.W1 - .04 && top > .24 || foot > .44;
    }

    public static partial class Herds
    {
        public const int KEEPS = 5, BANKDISCS = 4; static readonly double[] IRONTEAL = { .020, .092, .110 }, COINGOLD = { .900, .580, .100 }, SAFEVELVET = { .300, .030, .045 }, SEALRED = { .700, .060, .045 }, SEALBLUE = { .050, .210, .420 }, PLASTER = { .930, .790, .520 }, GLAZEPINK = { .880, .420, .360 };

        // an anchor seen from over it: x to the right, z down, s high
        static void Anchored(Sculpt q, double y, double s, double[] c)
        {
            void P(double lift, params double[] xz) { for (int k = 0; k < xz.Length; k++) xz[k] *= s; Emblem(q, y + lift, c, xz); } P(0, -.055, -.30, .055, -.30, .055, .46, -.055, .46); P(.0001, -.24, -.22, .24, -.22, .24, -.13, -.24, -.13); double A(int k) => Math.PI * (.08 + .84 * k / 6.0);
            for (int k = 0; k < 6; k++) { double a = A(k), b = A(k + 1), r0 = .33, r1 = .44, z = .02; P(.0002 + .00002 * k, r1 * Math.Cos(a), z + r1 * Math.Sin(a), r1 * Math.Cos(b), z + r1 * Math.Sin(b), r0 * Math.Cos(b), z + r0 * Math.Sin(b), r0 * Math.Cos(a), z + r0 * Math.Sin(a)); } foreach (int e in new[] { -1, 1 }) P(.0004, e * .48, -.04, e * .47, .20, e * .26, .12);
            for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4, b = Math.PI * (k + 1) / 4; P(.0005, .12 * Math.Cos(a), -.40 + .12 * Math.Sin(a), .12 * Math.Cos(b), -.40 + .12 * Math.Sin(b), .065 * Math.Cos(b), -.40 + .065 * Math.Sin(b), .065 * Math.Cos(a), -.40 + .065 * Math.Sin(a)); }
        }

        // ---- what moves
        // a mark as it is made: the blank, the anchor struck into it, the enamel; 3 = ready, with its ribbon. Its middle at the origin, its face to +z
        public static void Bankmark(Sculpt m, int step)
        {
            double r = Rooms.MARKR; if (step >= 3) foreach (int e in new[] { -1, 1 }) Posed(m, C(0, 0, -.0012), C(0, 0, 1), C(0, -1, 0), q => Plate(q, 6, 3, (s, t) => { double x0 = .0010 + .0045 * s, x1 = .0110 + .0055 * s, z = .0060 + .0265 * s; return C(e * (x0 + (x1 - x0) * t), .0012 * Math.Sin(s * 5), z + .0035 * s * Math.Abs(2 * t - 1)); }, (s, t) => .0006, (s, t, up) => Lit(SEALBLUE, t > .3 && t < .7 ? 1.5 : 1)));
            Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, -1, 0), q =>
            {
                var rim = step == 0 ? C(.720, .400, .170) : COINGOLD; int petals = step >= 3 ? 14 : 0; Turn(q, new[,] { { 0, -.0022 }, { r * .96, -.0022 }, { r, -.0012 }, { r, .0012 }, { r * .95, .0024 }, { r * .84, .0024 }, { r * .81, .0014 }, { 0, .0014 } }, 28, (k, w) => k >= 6 ? step >= 2 ? SEALRED : Lit(rim, .86) : Lit(rim, k == 4 || k == 5 ? 1.14 : .96 + (petals > 0 ? .10 * Math.Sin(w * petals) : 0)));
                if (step >= 1) Anchored(q, .0019, r * 1.34, step >= 2 ? Lit(COINGOLD, 1.12) : Lit(COINGOLD, 1.10));
            });
        }
        // a coin, flat on the ground; two stacks of eleven, one behind the other
        public static void Bankcoin(Sculpt m) { double r = .0085; Turn(m, new[,] { { 0, 0 }, { r * .95, 0 }, { r, .0007 }, { r, .0029 }, { r * .94, .0036 }, { r * .76, .0036 }, { r * .72, .0031 }, { 0, .0031 } }, 16, (k, w) => Lit(COINGOLD, k == 4 || k == 5 ? 1.16 : k >= 6 ? .92 : 1)); var star = new double[10]; for (int k = 0; k < 5; k++) { double a = -Math.PI / 2 + 2 * Math.PI * k / 5; star[k * 2] = .0042 * Math.Cos(a); star[k * 2 + 1] = .0042 * Math.Sin(a); } Emblem(m, .0034, Lit(COINGOLD, 1.25), star); }
        public static void Bankpair(Sculpt m)
        {
            const int N = 11; foreach (int e in new[] { -1, 1 }) { int n = e < 0 ? N : N - 2; var rows = new double[n * 3 + 2, 2]; double r = .0118, t = .0053; rows[0, 0] = 0; rows[0, 1] = 0; for (int k = 0; k < n; k++) { rows[1 + k * 3, 0] = r * .93; rows[1 + k * 3, 1] = t * k; rows[2 + k * 3, 0] = r; rows[2 + k * 3, 1] = t * (k + .28); rows[3 + k * 3, 0] = r; rows[3 + k * 3, 1] = t * (k + .78); } rows[n * 3 + 1, 0] = 0; rows[n * 3 + 1, 1] = t * (n - .05); Turn(m, rows, 14, (k, w) => k > n * 3 - 1 ? Lit(COINGOLD, 1.10) : Lit(COINGOLD, k % 3 == 1 ? .62 : 1.02 + .06 * Math.Sin(w + k)), C(0, 0, e * .0160)); }
        }
        // a bag of coins, tied; its foot at the origin
        public static void Bankbag(Sculpt m, int dye)
        {
            var c = dye == 0 ? C(.640, .480, .260) : dye == 1 ? C(.560, .360, .150) : C(.050, .250, .260); Turn(m, new[,] { { 0, 0 }, { .0150, 0 }, { .0205, .0050 }, { .0225, .0150 }, { .0205, .0260 }, { .0130, .0345 }, { .0075, .0385 }, { .0075, .0405 }, { .0135, .0480 }, { .0110, .0490 }, { .0050, .0430 }, { 0, .0425 } }, 20, (k, w) => Lit(c, k > 9 ? .55 : .90 + .14 * Math.Sin(w * 7 + k)), (k, w) => 1 + (k > 4 ? .10 : .025) * Math.Sin(w * 7));
            Turn(m, new[,] { { .0070, .0372 }, { .0092, .0380 }, { .0096, .0395 }, { .0092, .0410 }, { .0070, .0418 } }, 14, (k, w) => dye == 2 ? COINGOLD : SEALRED); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(e * .0010, .0395, .0092), C(e * .0070, .0340, .0150), C(e * .0060, .0260, .0195) }, Even(3, .0011), dye == 2 ? COINGOLD : SEALRED, t => 1, 5); Posed(m, C(0, .0165, .0224), C(0, .12, 1), C(0, -1, 0), q => Anchored(q, .0006, .0150, dye == 2 ? COINGOLD : IRONTEAL));
        }
        // the screw of the press with its arm: its point at the origin, the arm along x
        public static void Bankscrew(Sculpt m)
        {
            Turn(m, new[,] { { 0, 0 }, { .0125, 0 }, { .0130, .0020 }, { .0130, .0100 }, { .0085, .0130 }, { .0080, .0150 } }, 18, (k, w) => Lit(WROUGHT, 2.2)); var rows = new double[24, 2]; for (int k = 0; k < 24; k++) { rows[k, 0] = k % 2 == 0 ? .0066 : .0082; rows[k, 1] = .0150 + .0042 * k; } Turn(m, rows, 14, (k, w) => Lit(WROUGHT, k % 2 == 0 ? 1.5 : 3.0)); double y = .1180; Turn(m, new[,] { { 0, y - .0080 }, { .0120, y - .0080 }, { .0135, y - .0030 }, { .0135, y + .0060 }, { .0090, y + .0110 }, { .0050, y + .0130 }, { .0060, y + .0190 }, { 0, y + .0220 } }, 16, (k, w) => Lit(CHIMEBRASS, k > 4 ? 1.2 : 1)); double l = Rooms.ARMLONG;
            m.Stick(new[] { C(-l, y, 0), C(-l * .4, y, 0), C(l * .4, y, 0), C(l, y, 0) }, new[] { .0042, .0056, .0056, .0042 }, WROUGHT, t => 2.0, 8); foreach (int e in new[] { -1, 1 }) Orb(m, C(e * l, y, 0), .0125, .0125, .0125, h => Lit(CHIMEBRASS, .96 + .16 * h), 14, 10);
        }
        // the beam of the scales, turning round the origin, and a pan: it hangs from the origin
        public static void Bankbeam(Sculpt m) { double l = Rooms.SCALEARM; m.Stick(new[] { C(-l, -.0010, 0), C(-l * .5, .0035, 0), C(0, .0050, 0), C(l * .5, .0035, 0), C(l, -.0010, 0) }, new[] { .0018, .0026, .0036, .0026, .0018 }, CHIMEBRASS, t => 1.05, 7); foreach (int e in new[] { -1, 1 }) Orb(m, C(e * l, -.0010, 0), .0032, .0032, .0032, h => Lit(CHIMEBRASS, 1.2), 8, 6); m.Stick(new[] { C(0, .0040, .0030), C(0, -.0240, .0034) }, new[] { .0014, .0006 }, WROUGHT, t => 2, 5); Orb(m, C(0, .0060, 0), .0052, .0052, .0052, h => Lit(CHIMEBRASS, 1.15), 10, 7); }
        public static void Bankpan(Sculpt m) { double y = -Rooms.SCALELOW, r = .0195; for (int k = 0; k < 3; k++) { double a = Math.PI * (.5 + 2.0 * k / 3); m.Stick(new[] { C(0, 0, 0), C(r * .96 * Math.Cos(a), y + .0050, r * .96 * Math.Sin(a)) }, Even(2, .0006), CHIMEBRASS, t => 1.2, 4); } Turn(m, new[,] { { 0, y }, { r * .60, y + .0005 }, { r * .92, y + .0030 }, { r, y + .0060 }, { r * .95, y + .0062 }, { r * .86, y + .0038 }, { r * .55, y + .0017 }, { 0, y + .0013 } }, 22, (k, w) => Lit(CHIMEBRASS, k > 4 ? .82 : 1.05)); }
        // a leaf of the safe's door, hinged at the origin and closing to +x (side 1) or −x (−1), its front to +z
        public static void Bankleaf(Sculpt m, int side)
        {
            double w = Rooms.LEAFWIDE, h = Rooms.LEAFHIGH, c = side * w / 2; Beam(m, C(c, h / 2, 0), C(w / 2 - .0006, h / 2, .0060), Lit(IRONTEAL, 1.5), 16101 + side, 1, .15); Beam(m, C(c, h / 2, .0064), C(w / 2 - .0130, h / 2 - .0140, .0022), Lit(LAGOON, 1.0), 16103 + side, 1, .15);
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(c, h / 2 + e * (h / 2 - .0150), .0084), C(w / 2 - .0120, .0017, .0014), LEAFGOLD, 16105, 1, .1); Beam(m, C(c + e * (w / 2 - .0140), h / 2, .0084), C(.0017, h / 2 - .0150, .0014), LEAFGOLD, 16106, 1, .1); foreach (int g in new[] { -1, 1 }) Orb(m, C(c + e * (w / 2 - .0060), h / 2 + g * (h / 2 - .0065), .0064), .0036, .0036, .0026, t => Lit(LEAFGOLD, 1.15), 8, 5); }
            foreach (double y in new[] { .050, h - .050 }) m.Stick(new[] { C(0, y - .0150, .0020), C(0, y + .0150, .0020) }, Even(2, .0050), LEAFGOLD, t => .85, 9);
            // the wheel on the right leaf, the keyhole on the left; within, the bolts
            double ex = side * (w - .0330); if (side < 0) { var ring = new double[21][]; for (int k = 0; k < 21; k++) { double a = 2 * Math.PI * k / 20; ring[k] = C(ex + .0200 * Math.Cos(a), h * .52 + .0200 * Math.Sin(a), .0190); } m.Stick(ring, Even(21, .0026), LEAFGOLD, t => 1.1, 7); for (int k = 0; k < 6; k++) { double a = Math.PI * k / 3; m.Stick(new[] { C(ex, h * .52, .0190), C(ex + .0265 * Math.Cos(a), h * .52 + .0265 * Math.Sin(a), .0190) }, Even(2, .0018), LEAFGOLD, t => 1, 6); Orb(m, C(ex + .0270 * Math.Cos(a), h * .52 + .0270 * Math.Sin(a), .0190), .0032, .0032, .0032, t => Lit(LEAFGOLD, 1.2), 8, 6); } Orb(m, C(ex, h * .52, .0150), .0070, .0070, .0090, t => Lit(LEAFGOLD, 1.05), 12, 8); }
            else { Posed(m, C(ex, h * .52, .0086), C(0, 0, 1), C(0, -1, 0), q => { Turn(q, new[,] { { 0, -.0010 }, { .0130, -.0010 }, { .0140, .0008 }, { .0120, .0022 }, { 0, .0022 } }, 18, (k, a) => LEAFGOLD); Emblem(q, .0026, INK1, Rounded(0, -.0020, .0026, .0026, 10)); Emblem(q, .0027, INK1, -.0012, -.0010, .0012, -.0010, .0022, .0062, -.0022, .0062); }); }
            Beam(m, C(c, h / 2, -.0066), C(w / 2 - .0110, h / 2 - .0120, .0012), Lit(SIGNCREAM, .80), 16107 + side, 1, .1); foreach (double y in new[] { .070, h * .5, h - .070 }) { m.Stick(new[] { C(side * .020, y, -.0110), C(side * (w - .0010), y, -.0110) }, Even(2, .0036), CHIMEBRASS, t => 1.1, 8); foreach (double x in new[] { .034, .082 }) Beam(m, C(side * x, y, -.0105), C(.0055, .0070, .0034), Lit(IRONTEAL, 1.8), 16109, 1, .1); } m.Stick(new[] { C(side * .058, .056, -.0118), C(side * .058, h - .056, -.0118) }, Even(2, .0026), CHIMEBRASS, t => .95, 7);
        }
        // a resident's own box: its front at x = 0, its tray behind it to −x
        static void Cellfront(Sculpt m, int seed) { double a = Rooms.CELLWIDE / 2 - .0020, b = Rooms.CELLHIGH / 2 - .0020; Beam(m, C(.0010, 0, 0), C(.0040, b, a), Lit(HONEYWOOD, .96 + .20 * Sculpt.Dice(seed, 7)), seed, 2, .3); Beam(m, C(.0052, .0110, 0), C(.0008, .0052, .0120), Lit(CHIMEBRASS, 1.05), seed, 1, .1); Beam(m, C(.0060, .0110, 0), C(.0004, .0034, .0100), SIGNCREAM, seed, 1, 0); Orb(m, C(.0085, -.0070, 0), .0046, .0046, .0046, t => Lit(CHIMEBRASS, 1.1), 9, 6); }
        public static void Bankbox(Sculpt m) { Cellfront(m, 16120); double a = Rooms.CELLWIDE / 2 - .0060, b = Rooms.CELLHIGH / 2 - .0080, l = .0420; Beam(m, C(-.0030 - l / 2, -b, 0), C(l / 2, .0018, a), Lit(HONEYWOOD, .80), 16121, 2, .2); foreach (int e in new[] { -1, 1 }) Beam(m, C(-.0030 - l / 2, -b + .0120, e * a), C(l / 2, .0120, .0016), Lit(HONEYWOOD, .88), 16122, 2, .2); Beam(m, C(-.0030 - l, -b + .0120, 0), C(.0016, .0120, a), Lit(HONEYWOOD, .84), 16123, 2, .2); Beam(m, C(-.0030 - l / 2, -b + .0026, 0), C(l / 2 - .0020, .0010, a - .0020), SAFEVELVET, 16124, 1, 0); }
        // where a box opens: dark behind its front
        static void Cellhole(Sculpt m) { double a = Rooms.CELLWIDE / 2 - .0020, b = Rooms.CELLHIGH / 2 - .0020; Beam(m, C(-.0036, 0, 0), C(.0007, b, a), C(.016, .010, .008), 16125, 1, 0); }
        // a weight of the scales, its foot at the origin
        public static void Bankweight(Sculpt m, int k) { double r = .0052 + .0012 * k, h = .0085 + .0022 * k; Turn(m, new[,] { { 0, 0 }, { r * .92, 0 }, { r, h * .10 }, { r, h * .82 }, { r * .88, h }, { r * .35, h }, { r * .30, h * 1.25 }, { r * .52, h * 1.45 }, { r * .40, h * 1.62 }, { 0, h * 1.66 } }, 14, (q, w) => Lit(CHIMEBRASS, q > 3 ? 1.18 : 1)); }
        // the hand of the dial, seen from +z, pointing up
        public static void Bankhand(Sculpt m) { Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, -1, 0), q => { Emblem(q, 0, SEALRED, -.0026, .0120, .0026, .0120, .0015, -.0480, 0, -.0530, -.0015, -.0480); }); Orb(m, C(0, 0, .0008), .0052, .0052, .0028, t => Lit(LEAFGOLD, 1.1), 12, 6); }
        // the clay pig, its nose to +z, its foot at the origin
        public static void Bankpig(Sculpt m)
        {
            var pink = GLAZEPINK; Orb(m, C(0, .0225, 0), .0185, .0170, .0235, h => Lit(pink, .92 + .14 * h), 20, 14); Orb(m, C(0, .0265, .0175), .0125, .0120, .0120, h => Lit(pink, 1 + .10 * h), 16, 11); Posed(m, C(0, .0250, .0285), C(0, 0, 1), C(0, -1, 0), q => { Turn(q, new[,] { { 0, -.0040 }, { .0062, -.0040 }, { .0068, .0006 }, { .0058, .0020 }, { 0, .0020 } }, 14, (k, w) => Lit(pink, k > 2 ? 1.18 : .9)); foreach (int e in new[] { -1, 1 }) Emblem(q, .0023, C(.420, .120, .100), Rounded(e * .0022, 0, .0011, .0016, 8)); });
            foreach (int e in new[] { -1, 1 }) { Orb(m, C(e * .0066, .0305, .0265), .0016, .0020, .0014, h => INK1, 7, 5); Plate(m, 4, 4, (s, t) => C(e * (.0060 + .0055 * s + .0030 * (t - .5)), .0350 + .0075 * s * (1 - .4 * t), .0170 + .0080 * (t - .5) * (1 - s * .8) + .0030 * s), (s, t) => .0012, (s, t, up) => Lit(pink, .86)); foreach (int g in new[] { -1, 1 }) Turn(m, new[,] { { 0, 0 }, { .0046, 0 }, { .0050, .0030 }, { .0056, .0110 }, { 0, .0120 } }, 10, (k, w) => Lit(pink, k < 2 ? .62 : .88), C(e * .0100, 0, g > 0 ? .0110 : -.0120)); }
            var curl = new double[14][]; for (int k = 0; k < 14; k++) { double a = k * .62; curl[k] = C(.0032 * Math.Sin(a), .0265 + .0032 * Math.Cos(a), -.0222 - .0007 * k); } m.Stick(curl, Even(14, .0013), pink, t => .9, 5); Beam(m, C(0, .0394, .0010), C(.0012, .0004, .0066), C(.060, .018, .016), 16130, 1, 0);
            for (int k = 0; k < 7; k++) { double a = 2 * Math.PI * k / 7; foreach (int e in new[] { -1, 1 }) { double z = -.0035 + .0052 * Math.Cos(a), y = .0235 + .0052 * Math.Sin(a), x = .0185 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(z / .0235, 2) - Math.Pow((y - .0225) / .0170, 2))); Orb(m, C(e * x, y, z), .0012, .0024, .0024, h => SIGNCREAM, 7, 4); if (k == 0) Orb(m, C(e * .0184, .0235, -.0035), .0014, .0024, .0024, h => COINGOLD, 7, 4); } }
        }
        // a wooden coin to play with, flat on the ground
        public static void Bankdisc(Sculpt m, int dye) { double r = .0155; var c = dye == 0 ? C(.840, .560, .130) : dye == 1 ? C(.060, .360, .370) : dye == 2 ? C(.720, .150, .080) : C(.840, .740, .520); Turn(m, new[,] { { 0, 0 }, { r * .94, 0 }, { r, .0012 }, { r, .0066 }, { r * .94, .0078 }, { r * .70, .0078 }, { r * .67, .0072 }, { 0, .0072 } }, 20, (k, w) => k >= 6 ? Lit(HONEYWOOD, 1.5) : Lit(c, k > 3 ? 1.1 : 1)); Emblem(m, .0075, c, Rounded(0, 0, .0050, .0050, 12)); }
        // what a resident puts into the box: a letter, a shell, a ring in its case, a key, a small picture; its foot at the origin
        public static void Bankkeep(Sculpt m, int kind)
        {
            switch (kind)
            {
                case 0: Beam(m, C(0, .0020, 0), C(.0140, .0018, .0095), SIGNCREAM, 16140, 1, .1); Plate(m, 4, 2, (s, t) => C(-.0135 + .0270 * s, .0040, -.0088 + .0095 * (1 - Math.Abs(2 * s - 1)) * t), (s, t) => .0003, (s, t, up) => Lit(SIGNCREAM, .84)); Orb(m, C(0, .0042, .0012), .0034, .0012, .0034, h => SEALRED, 10, 5); break;
                case 1:      // a scallop: seven ribs out of the hinge
                    Plate(m, 28, 5, (s, t) => { double a = Math.PI * (.08 + .84 * s), rib = Math.Cos(s * 14 * Math.PI), r = .0165 * (1 - .05 * rib); return C(r * t * Math.Cos(a), .0016 + .0060 * Math.Sin(Math.PI * Math.Min(1, t * .88)) - .0008 * t * rib, -.0080 + r * t * Math.Sin(a)); }, (s, t) => .0006, (s, t, up) => Mix(C(.960, .880, .760), C(.900, .560, .420), (.5 + .5 * Math.Cos(s * 14 * Math.PI)) * (.35 + .65 * t))); Beam(m, C(0, .0024, -.0080), C(.0052, .0014, .0020), C(.930, .760, .620), 16139, 1, .1); break;
                case 2: Beam(m, C(0, .0045, 0), C(.0100, .0045, .0085), C(.060, .100, .260), 16141, 1, .1); Plate(m, 2, 2, (s, t) => C(-.0100 + .0200 * s, .0092 + .0150 * t, -.0086 - .0040 * t), (s, t) => .0014, (s, t, up) => C(.080, .140, .330)); { var ring = new double[13][]; for (int k = 0; k < 13; k++) { double a = Math.PI * k / 6; ring[k] = C(.0046 * Math.Cos(a), .0125 + .0046 * Math.Sin(a), 0); } m.Stick(ring, Even(13, .0009), COINGOLD, t => 1.2, 6); Orb(m, C(0, .0182, 0), .0022, .0022, .0022, h => C(.300, .780, .820), 6, 4); } break;
                case 3: m.Stick(new[] { C(-.0050, .0022, 0), C(.0160, .0022, 0) }, Even(2, .0016), CHIMEBRASS, t => 1.1, 7); { var ring = new double[13][]; for (int k = 0; k < 13; k++) { double a = Math.PI * k / 6; ring[k] = C(-.0100 + .0056 * Math.Cos(a), .0022, .0056 * Math.Sin(a)); } m.Stick(ring, Even(13, .0016), CHIMEBRASS, t => 1.15, 6); } foreach (double x in new[] { .0100, .0145 }) Beam(m, C(x, .0022, .0036), C(.0012, .0011, .0034), CHIMEBRASS, 16142, 1, .1); break;
                default: Beam(m, C(0, .0018, 0), C(.0125, .0018, .0100), LEAFGOLD, 16143, 1, .1); Beam(m, C(0, .0036, 0), C(.0100, .0004, .0076), C(.360, .620, .760), 16144, 1, 0); Posed(m, C(0, .0040, 0), C(0, 1, 0), C(0, 0, 1), q => { Emblem(q, .0002, C(.080, .360, .300), -.0095, .0020, .0095, .0020, .0095, .0072, -.0095, .0072); Emblem(q, .0004, SIGNCREAM, -.0010, .0010, -.0010, -.0060, .0050, .0010); Emblem(q, .0005, C(.420, .200, .080), -.0050, .0018, .0060, .0018, .0040, .0044, -.0030, .0044); }); break;
            }
        }
        // the brush for the finished mark, its hair at the origin, the handle up; the receipt
        public static void Bankbrush(Sculpt m) { Turn(m, new[,] { { 0, 0 }, { .0055, .0010 }, { .0062, .0060 }, { .0046, .0120 } }, 10, (k, w) => Lit(C(.780, .640, .400), .9 + .1 * Math.Sin(w * 5))); Turn(m, new[,] { { .0048, .0118 }, { .0052, .0130 }, { .0052, .0170 }, { .0034, .0190 }, { .0030, .0300 }, { .0040, .0420 }, { .0026, .0500 }, { 0, .0510 } }, 12, (k, w) => k < 3 ? CHIMEBRASS : TEALCLOTH); }
        public static void Banknote(Sculpt m) { Plate(m, 5, 3, (s, t) => C(-.0110 + .0220 * t, .0010 * Math.Sin(s * 4), -.0150 + .0300 * s), (s, t) => .0004, (s, t, up) => SIGNCREAM); for (int k = 0; k < 4; k++) Beam(m, C(-.0010 * (k % 2), .0014, -.0090 + .0048 * k), C(.0076 - .0010 * (k % 2), .0002, .0006), INK1, 16150, 1, 0); Orb(m, C(.0050, .0014, .0105), .0030, .0008, .0030, h => SEALRED, 9, 4); }

        // ---- what stands still
        static void Bankthings(Sculpt m, Rooms.Plan p) { Tillcounter(m, p); Ironsafe(m); Coinpress(m); Ownboxes(m, p); Bankcorner(m, p); }

        // the counter: a wooden body, teal panels with gilt frames; on it the bars with the opening, the scales' column, the bell, the book, the lamp with its green shade, the tray
        static void Tillcounter(Sculpt m, Rooms.Plan p)
        {
            double u0 = -p.A + .003, u1 = Rooms.TILLEND, mid = (u0 + u1) / 2, half = (u1 - u0) / 2, w = Rooms.TILLW, h = Rooms.TILLHALF, y = Rooms.TILLY; Beam(m, C(mid + .003, y - .0065, w), C(half + .003, .0065, h + .0040), Lit(HONEYWOOD, 1.18), 16160, 2, .35); Beam(m, C(mid, .0110, w + .0010), C(half, .0110, h - .0050), Lit(OAKEN, .9), 16161, 2, .3); Beam(m, C(mid - .002, (y + .008) / 2, w), C(half - .002, (y - .034) / 2, h - .0100), Lit(HONEYWOOD, .74), 16162, 2, .3);
            void Panel(double[] o, double wide, double tall, bool end) { double[] B(double s, double t, double d) => end ? C(o[0] + d, o[1] + t, o[2] - s) : C(o[0] + s, o[1] + t, o[2] + d); double[] S(double s, double t, double d) => end ? C(d, t, s) : C(s, t, d); Beam(m, B(0, 0, 0), S(wide, tall, .0030), Lit(LAGOON, .92), 16163, 1, .15); foreach (int e in new[] { -1, 1 }) { Beam(m, B(0, e * (tall - .0030), .0030), S(wide, .0018, .0014), LEAFGOLD, 16164, 1, .1); Beam(m, B(e * (wide - .0030), 0, .0030), S(.0018, tall, .0014), LEAFGOLD, 16165, 1, .1); } Posed(m, B(0, 0, .0030), end ? C(1, 0, 0) : C(0, 0, 1), C(0, -1, 0), q => Anchored(q, .0004, .0520, Lit(LEAFGOLD, 1.05))); }
            int n = 6; double each = (u1 - u0 - .008) / n; for (int k = 0; k < n; k++) Panel(C(u0 + .004 + each * (k + .5), .0885, w + h - .0090), each / 2 - .0065, .0560, false); Panel(C(u1 - .0030, .0885, w), h - .0150, .0560, true);
            // the bars
            double z = w + .0230, top = y + .1280, open = y + .0820; double from = u0 + .012, to = -.1120, left = Rooms.POUCHAT[0] - .0550, right = Rooms.POUCHAT[0] + .0550; foreach (double at in new[] { from, to }) { m.Stick(new[] { C(at, y, z), C(at, top + .0060, z) }, Even(2, .0046), CHIMEBRASS, t => 1, 9); Orb(m, C(at, top + .0120, z), .0078, .0078, .0078, t => Lit(CHIMEBRASS, 1.15), 12, 8); }
            m.Stick(new[] { C(from, top, z), C(to, top, z) }, Even(2, .0036), CHIMEBRASS, t => 1.05, 8); m.Stick(new[] { C(from, y + .0060, z), C(left, y + .0060, z) }, Even(2, .0030), CHIMEBRASS, t => 1, 7); m.Stick(new[] { C(right, y + .0060, z), C(to, y + .0060, z) }, Even(2, .0030), CHIMEBRASS, t => 1, 7); int bars = 13; for (int k = 1; k < bars; k++) { double at = from + (to - from) * k / bars, d = Math.Abs(at - Rooms.POUCHAT[0]) / .0550, foot = d < 1 ? open - .0250 + .0250 * Math.Sqrt(1 - d * d) : y + .0060; m.Stick(new[] { C(at, foot, z), C(at, top, z) }, Even(2, .0021), CHIMEBRASS, t => 1.08, 6); }
            var arch = new double[15][]; for (int k = 0; k < 15; k++) { double a = Math.PI * k / 14; arch[k] = k == 0 ? C(right, y, z) : k == 14 ? C(left, y, z) : C(Rooms.POUCHAT[0] + .0550 * Math.Cos(Math.PI * (k - 1) / 12), open - .0250 + .0250 * Math.Sin(Math.PI * (k - 1) / 12), z); } m.Stick(arch, Even(15, .0036), CHIMEBRASS, t => 1.1, 7);
            // the scales' foot and column, the bell, the book, the tray
            var s0 = Rooms.SCALESAT; Turn(m, new[,] { { 0, 0 }, { .0210, 0 }, { .0220, .0030 }, { .0190, .0060 }, { .0080, .0090 }, { .0050, .0140 }, { .0036, .0400 }, { .0044, .0440 }, { .0030, .0480 }, { .0030, Rooms.SCALEUP }, { .0050, Rooms.SCALEUP + .0030 }, { 0, Rooms.SCALEUP + .0060 } }, 18, (k, a) => Lit(CHIMEBRASS, k < 3 ? .86 : 1.04), C(s0[0], s0[1], s0[2] - .0060));
            Turn(m, new[,] { { 0, 0 }, { .0130, 0 }, { .0135, .0026 }, { .0105, .0040 }, { .0105, .0070 }, { .0092, .0120 }, { .0052, .0155 }, { .0018, .0165 }, { .0022, .0190 }, { 0, .0205 } }, 18, (k, a) => k < 3 ? Lit(OAKEN, 1.1) : Lit(COINGOLD, 1.05), C(-.1020, y, w + .0270)); Ornaments.Put(m, Homebook, C(Rooms.LEDGERAT[0], Rooms.LEDGERAT[1], Rooms.LEDGERAT[2]), .72); Turn(m, new[,] { { 0, 0 }, { .0090, 0 }, { .0100, .0030 }, { .0080, .0110 }, { .0050, .0130 }, { .0056, .0150 }, { .0036, .0146 }, { 0, .0120 } }, 12, (k, v) => k > 5 ? INK1 : TEALCLOTH, C(-.3000, y, .0530));
            { double lu = u0 + .0240, lw = w - .0060; Turn(m, new[,] { { 0, 0 }, { .0160, 0 }, { .0170, .0030 }, { .0120, .0060 }, { .0050, .0090 }, { .0036, .0200 }, { .0036, .0620 }, { 0, .0640 } }, 16, (k, a) => Lit(CHIMEBRASS, 1), C(lu, y, lw)); Plate(m, 10, 2, (s, t) => C(lu + .0300 * (2 * t - 1), y + .0560 + .0170 * Math.Sin(Math.PI * s), lw - .0190 * Math.Cos(Math.PI * s)), (s, t) => .0011, (s, t, up) => up > 0 ? C(.030, .330, .230) : LAMPGLASS); m.Stick(new[] { C(lu - .0200, y + .0600, lw), C(lu + .0200, y + .0600, lw) }, Even(2, .0048), LAMPGLASS, t => 1, 8); m.Stick(new[] { C(lu, y + .0600, lw), C(lu, y + .0760, lw) }, Even(2, .0016), CHIMEBRASS, t => 1, 6); }
            var tr = Rooms.TRAYAT; Beam(m, C(tr[0], y + .0025, tr[2]), C(.0410, .0025, .0270), Lit(OAKEN, 1.1), 16170, 2, .2); Beam(m, C(tr[0], y + .0050, tr[2]), C(.0370, .0014, .0230), SAFEVELVET, 16171, 1, 0); foreach (int e in new[] { -1, 1 }) { Beam(m, C(tr[0], y + .0055, tr[2] + e * .0250), C(.0410, .0035, .0022), Lit(HONEYWOOD, 1.1), 16172, 2, .2); Beam(m, C(tr[0] + e * .0390, y + .0055, tr[2]), C(.0022, .0035, .0250), Lit(HONEYWOOD, 1.1), 16173, 2, .2); }
        }

        // the safe without its leaves: teal iron with gilt edges, red velvet within, a shelf of marks of age over it
        static void Ironsafe(Sculpt m)
        {
            double u = Rooms.SAFEU, a = Rooms.SAFEHALF, z0 = Rooms.SAFEBACK, z1 = Rooms.SAFEFRONT, mid = (z0 + z1) / 2, deep = (z1 - z0) / 2, t = .0065, y0 = .022, y1 = Rooms.SAFETOP; var iron = Lit(IRONTEAL, 1.5); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u + e * (a - t), (y0 + y1) / 2, mid), C(t, (y1 - y0) / 2, deep), iron, 16180 + e, 1, .15); Beam(m, C(u + e * (a - 2 * t - .0010), (y0 + y1) / 2, mid - .004), C(.0012, (y1 - y0) / 2 - .010, deep - .008), SAFEVELVET, 16182, 1, 0); }
            Beam(m, C(u, y1 - .0100, mid), C(a + .0050, .0100, deep + .0040), iron, 16183, 1, .15); Beam(m, C(u, y1 + .0020, mid), C(a - .0060, .0030, deep - .0040), Lit(IRONTEAL, 1.9), 16184, 1, .15); Beam(m, C(u, y0 + .0060, mid), C(a + .0030, .0080, deep + .0020), iron, 16185, 1, .15); Beam(m, C(u, (y0 + y1) / 2, z0 + .0050), C(a - .0070, (y1 - y0) / 2 - .008, .0040), SAFEVELVET, 16186, 1, 0);
            for (int k = 0; k < 3; k++) { double y = Rooms.SAFEY[k]; Beam(m, C(u, y - .0030, mid - .0060), C(a - .0125, .0030, deep - .0110), k == 0 ? SAFEVELVET : Lit(IRONTEAL, 1.8), 16187 + k, 1, .1); if (k > 0) Beam(m, C(u, y - .0030, z1 - .0180), C(a - .0125, .0036, .0018), LEAFGOLD, 16190, 1, .1); }
            foreach (double y in new[] { y1 - .0190, y0 + .0150 }) Beam(m, C(u, y, z1 + .0030), C(a + .0030, .0016, .0016), LEAFGOLD, 16191, 1, .1); foreach (int e in new[] { -1, 1 }) foreach (int g in new[] { -1, 1 }) Orb(m, C(u + e * (a - .0180), .0110, mid + g * (deep - .0200)), .0125, .0110, .0125, h => Lit(LEAFGOLD, .9 + .2 * h), 12, 8);
        }

        // the press on its table: two columns, the head through which the screw goes, the die; a bowl of blanks, the brush's stand
        static void Coinpress(Sculpt m)
        {
            double u = Rooms.PRESSAT[0], w = Rooms.PRESSAT[1], y = Rooms.PRESSY; Beam(m, C(u + .0080, y - .0070, w), C(.0620, .0070, .0920), Lit(HONEYWOOD, 1.0), 16200, 1, .4); foreach (int e in new[] { -1, 1 }) foreach (int g in new[] { -1, 1 }) Beam(m, C(u + .0080 + e * .0510, (y - .012) / 2, w + g * .0800), C(.0075, (y - .012) / 2, .0075), Lit(OAKEN, 1), 16201, 1, .3); Beam(m, C(u + .0080, .0280, w), C(.0500, .0050, .0780), Lit(OAKEN, 1.1), 16202, 1, .3);
            Turn(m, new[,] { { 0, 0 }, { .0520, 0 }, { .0530, .0030 }, { .0500, .0070 }, { .0280, .0100 }, { .0270, .0135 }, { .0230, .0150 }, { 0, .0150 } }, 26, (k, a) => Lit(WROUGHT, k > 4 ? 2.6 : 1.8), C(u, y, w)); foreach (int e in new[] { -1, 1 }) { double z = w + e * .0420; Turn(m, new[,] { { 0, 0 }, { .0105, 0 }, { .0105, .0040 }, { .0070, .0070 }, { .0062, .0600 }, { .0066, .1250 }, { .0095, .1290 }, { .0095, .1340 }, { 0, .1340 } }, 14, (k, a) => Lit(IRONTEAL, 2.0), C(u, y + .0040, z)); Orb(m, C(u, y + .1610, z), .0066, .0080, .0066, h => Lit(LEAFGOLD, 1.1), 10, 8); }
            Beam(m, C(u, y + .1440, w), C(.0140, .0110, .0540), Lit(IRONTEAL, 2.0), 16203, 1, .15); Posed(m, C(u - .0142, y + .1440, w), C(-1, 0, 0), C(0, -1, 0), q => Anchored(q, .0004, .0180, LEAFGOLD)); Posed(m, C(u + .0142, y + .1440, w), C(1, 0, 0), C(0, -1, 0), q => Anchored(q, .0004, .0180, LEAFGOLD)); Turn(m, new[,] { { .0090, 0 }, { .0130, 0 }, { .0130, .0050 }, { .0090, .0050 } }, 16, (k, a) => LEAFGOLD, C(u, y + .1550, w));
            Turn(m, new[,] { { 0, 0 }, { .0120, 0 }, { .0190, .0060 }, { .0230, .0120 }, { .0215, .0125 }, { .0170, .0070 }, { 0, .0040 } }, 18, (k, a) => k > 4 ? SIGNCREAM : TEALCLOTH, C(u + .0330, y, w - .0640)); for (int k = 0; k < 6; k++) { double a = k * 2.4, r = k == 0 ? 0 : .0085; Posed(m, C(u + .0330 + r * Math.Cos(a), y + .0100 + .0016 * k, w - .0640 + r * Math.Sin(a)), C(.25 * Math.Cos(a * 1.7), 1, .25 * Math.Sin(a * 1.7)), null, q => Turn(q, new[,] { { 0, 0 }, { .0098, 0 }, { .0100, .0010 }, { .0098, .0022 }, { 0, .0022 } }, 14, (i, v) => C(.720, .400, .170))); }
            Turn(m, new[,] { { 0, 0 }, { .0120, 0 }, { .0125, .0200 }, { .0105, .0200 }, { .0100, .0040 }, { 0, .0040 } }, 14, (k, a) => Lit(HONEYWOOD, k > 2 ? .5 : 1.2), C(u + .0380, y, w + .0620));
        }

        // the residents' boxes at the left wall, all shut; the view draws the one that is open
        static void Ownboxes(Sculpt m, Rooms.Plan p)
        {
            double half = Rooms.CELLCOLS * Rooms.CELLWIDE / 2 + .0070, y0 = Rooms.CELLFOOT - Rooms.CELLHIGH / 2, y1 = y0 + Rooms.CELLROWS * Rooms.CELLHIGH, deep = (Rooms.CELLU - .0040) / 2, w = Rooms.CELLMID; Beam(m, C(-p.A + deep, (y0 + y1) / 2, w), C(deep, (y1 - y0) / 2 + .0040, half), Lit(OAKEN, .95), 16210, 1, .3); Beam(m, C(-p.A + deep + .0030, y0 / 2, w), C(deep + .0010, y0 / 2, half + .0030), Lit(OAKEN, 1.15), 16211, 2, .3); Beam(m, C(-p.A + deep + .0050, y1 + .0110, w), C(deep + .0060, .0080, half + .0070), Lit(HONEYWOOD, 1.05), 16212, 2, .3); Beam(m, C(-p.A + deep + .0030, y1 + .0220, w), C(deep + .0020, .0040, half + .0020), Lit(HONEYWOOD, 1.25), 16213, 1, .1);
            for (int k = 0; k < Rooms.CELLROWS * Rooms.CELLCOLS; k++) { var at = Rooms.Cellspot(p, k); int seed = 16220 + k; Ornaments.Put(m, q => { if (Rooms.Cellopens(seed - 16220)) Cellhole(q); else Cellfront(q, seed); }, C(at[0], at[1], at[2]), 1); }
            // on top: a globe and two books
            Earthglobe(m, C(-p.A + .0340, y1 + .0260, w + .0750), .0300, 16250); for (int k = 0; k < 3; k++) Beam(m, C(-p.A + .0300, y1 + .0330 + .0150 * k, w - .0700 + .0050 * (k % 2)), C(.0190 - .0015 * k, .0070, .0280 - .0020 * k), k == 0 ? SEALRED : k == 1 ? LAGOON : Lit(HONEYWOOD, 1), 16251 + k, 1, .2);
        }

        // what else there is: the cabinet under the velvet, bags beside the safe, the bench with its cushion, the stand of the pig, a flower, the runner before the counter
        static void Bankcorner(Sculpt m, Rooms.Plan p)
        {
            double b = -p.B, cu = .2050; Beam(m, C(cu, .0560, b + .0400), C(.0950, .0560, .0360), Lit(HONEYWOOD, .84), 16260, 2, .3); Beam(m, C(cu, .1170, b + .0410), C(.1000, .0060, .0400), Lit(HONEYWOOD, 1.15), 16261, 2, .3); for (int k = 0; k < 2; k++) for (int q = 0; q < 3; q++) { double x = cu + (q - 1) * .0620, y = .0300 + .0500 * k; Beam(m, C(x, y, b + .0770), C(.0285, .0215, .0026), Lit(LAGOON, .94), 16262 + q, 1, .2); Orb(m, C(x, y, b + .0820), .0046, .0046, .0046, t => Lit(CHIMEBRASS, 1.1), 9, 6); } Flowerpot(m, C(cu + .0700, .1230, b + .0400), .0200, 16270); for (int k = 0; k < 2; k++) Beam(m, C(cu - .0550 + .004 * k, .1290 + .0120 * k, b + .0420), C(.0260, .0060, .0190), k == 0 ? SEALRED : TEALCLOTH, 16271 + k, 1, .2);
            Ornaments.Put(m, q => Bankbag(q, 0), C(.0430, 0, b + .0400), 1.5, .3); Ornaments.Put(m, q => Bankbag(q, 1), C(.0720, 0, b + .0840), 1.25, -.4);
            double bu = Rooms.SETTLEAT[0], bw = Rooms.SETTLEAT[1], y1 = Rooms.SETTLEY; for (int k = 0; k < 2; k++) Beam(m, C(bu - .0160 + .0320 * k, y1 - .0110, bw), C(.0150, .0055, .0860), Lit(HONEYWOOD, 1.0 + .1 * k), 16280 + k, 1, .4); foreach (int e in new[] { -1, 1 }) Beam(m, C(bu, (y1 - .0160) / 2, bw + e * .0680), C(.0260, (y1 - .0160) / 2, .0075), Lit(OAKEN, 1.1), 16283, 1, .3); Beam(m, C(bu, y1 - .0005, bw), C(.0280, .0050, .0780), LAGOON, 16284, 1, .2); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(bu - .0280, y1, bw + e * .0780), C(bu + .0280, y1, bw + e * .0780) }, Even(2, .0024), LEAFGOLD, t => 1, 6);
            var g = Rooms.PIGAT; Turn(m, new[,] { { 0, 0 }, { .0260, 0 }, { .0270, .0040 }, { .0120, .0090 }, { .0080, .0200 }, { .0110, .0380 }, { .0075, .0520 }, { .0260, .0610 }, { .0300, .0640 }, { .0300, .0690 }, { 0, Rooms.PIGY } }, 20, (k, a) => Lit(HONEYWOOD, k > 7 ? 1.25 : .95), C(g[0], 0, g[1])); Flowerpot(m, C(p.A - .0680, 0, .1550), .0240, 16290);
            // the runner: teal with two gilt lines and an anchor
            double ru = p.Door, rw = .2450, hu = .1500, hw = .0950; Beam(m, C(ru, .0012, rw), C(hu, .0012, hw), Lit(LAGOON, .80), 16291, 1, 0); foreach (int e in new[] { -1, 1 }) { Beam(m, C(ru, .0026, rw + e * (hw - .0120)), C(hu - .0100, .0004, .0022), LEAFGOLD, 16292, 1, 0); Beam(m, C(ru + e * (hu - .0120), .0026, rw), C(.0022, .0004, hw - .0100), LEAFGOLD, 16293, 1, 0); for (int k = 0; k < 15; k++) m.Stick(new[] { C(ru + e * hu, .0014, rw - hw + .0060 + k * .0127), C(ru + e * (hu + .0090), .0010, rw - hw + .0060 + k * .0127) }, Even(2, .0010), SIGNCREAM, t => 1, 4); } Posed(m, C(ru, .0024, rw), C(0, 1, 0), C(0, 0, 1), q => Anchored(q, .0004, .0900, SIGNCREAM));
        }

        // the walls: teal panels below with a gilt rail, above them striped plaster, a wooden cornice. Behind the counter the dial and the shelf of books, by the safe the velvet, over the safe the anchor and a lamp on each side
        static void Bankwall(Sculpt m, Rooms.Plan p, int side)
        {
            double half = side < 2 ? p.B : p.A, tall = Rooms.TALL, low = .1700; int seed = 16300 + side * 43; double Shade(double s) => .82 + .18 * Ease(0, .10, half - Math.Abs(s)); Roundholes(p, side, 0, tall, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, -.0030, (s, y) => Lit(PLASTER, .45), .2));
            int n = Math.Max(1, (int)Math.Round(2 * half / .0520)); double wide = half / n; for (int k = 0; k < n; k++) { double s = -half + wide * (2 * k + 1); Wallpiece(m, p, side, s - wide, s + wide, low, tall, .0040, (q, y) => Lit(k % 2 == 0 ? PLASTER : Mix(PLASTER, C(.900, .560, .200), .42), Shade(q) * (.94 + .10 * Ease(low, low + .12, y))), .06); }
            int panels = Math.Max(2, (int)Math.Round(2 * half / .1100)); double pw = half / panels; Wallbeam(m, p, side, 0, low / 2, .0020, half, low / 2, .0040, Lit(LAGOON, .62), seed, 2, .15); for (int k = 0; k < panels; k++) { double s = -half + pw * (2 * k + 1); Wallbeam(m, p, side, s, low / 2 + .0060, .0062, pw - .0100, low / 2 - .0260, .0024, Lit(LAGOON, .86 * Shade(s)), seed + k, 1, .15); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, side, s, low / 2 + .0060 + e * (low / 2 - .0260), .0080, pw - .0100, .0012, .0010, LEAFGOLD, seed + 20, 1, .1); }
            Wallbeam(m, p, side, 0, .0120, .0080, half, .0120, .0060, Lit(HONEYWOOD, .78), seed + 31, 2, .3); Wallbeam(m, p, side, 0, low, .0090, half, .0070, .0070, Lit(HONEYWOOD, 1.05), seed + 32, 2, .3); Wallbeam(m, p, side, 0, low + .0090, .0090, half, .0018, .0050, LEAFGOLD, seed + 33, 1, .1); Wallbeam(m, p, side, 0, tall - .0160, .0090, half, .0160, .0090, Lit(HONEYWOOD, .95), seed + 34, 2, .3); Wallbeam(m, p, side, 0, tall - .0360, .0080, half, .0030, .0060, LEAFGOLD, seed + 35, 1, .1);
            if (side == 2) Roomdoor(m, p, TEALCLOTH);
            if (side == 3)
            {
                // the velvet with its hooks; over the safe a round shield with the anchor, a lamp at each side of it
                double bu = Rooms.VELVETAT[0], by = Rooms.VELVETAT[1]; Wallbeam(m, p, 3, bu, by, .0110, .1310, .1160, .0050, Lit(HONEYWOOD, 1.0), seed + 36, 2, .3); Wallbeam(m, p, 3, bu, by, .0150, .1200, .1050, .0030, SAFEVELVET, seed + 37, 1, 0); foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, 3, bu, by + e * .1060, .0170, .1210, .0020, .0020, LEAFGOLD, seed + 38, 1, .1); Wallbeam(m, p, 3, bu + e * .1210, by, .0170, .0020, .1060, .0020, LEAFGOLD, seed + 39, 1, .1); } for (int k = 0; k < Rooms.PEGS; k++) { var at = Rooms.Pegspot(p, k); m.Stick(new[] { C(at[0], at[1] + .0090, -p.B + .0170), C(at[0], at[1] + .0100, at[2] - .0030) }, Even(2, .0013), LEAFGOLD, t => 1, 5); }
                double su = Rooms.SAFEU; Posed(m, Onwall(p, 3, su, .5200, .0040), C(0, 0, 1), C(0, -1, 0), q => { Turn(q, new[,] { { 0, 0 }, { .0620, 0 }, { .0640, .0040 }, { .0600, .0090 }, { .0540, .0090 }, { .0520, .0050 }, { 0, .0050 } }, 32, (k, a) => k >= 6 ? Lit(LAGOON, .95) : Lit(LEAFGOLD, k > 3 ? 1.12 : 1)); Anchored(q, .0056, .0860, Lit(LEAFGOLD, 1.1)); });
                foreach (int e in new[] { -1, 1 }) { double s = su + e * .1700, y = .4700; var at = Banklamp(p, e); Posed(m, Onwall(p, 3, s, y, .0040), C(0, 0, 1), C(0, -1, 0), q => Turn(q, new[,] { { 0, 0 }, { .0150, 0 }, { .0160, .0030 }, { .0100, .0060 }, { 0, .0060 } }, 16, (k, a) => CHIMEBRASS)); m.Stick(new[] { Onwall(p, 3, s, y, .006), Onwall(p, 3, s, y - .0180, .030), C(at[0], at[1] - .0040, at[2]) }, new[] { .0036, .0032, .0036 }, CHIMEBRASS, t => 1.05, 8); Ornaments.Put(m, q => Oillamp(q, C(0, 0, 0)), C(at[0], at[1] - .0060, at[2]), .58); }
            }
            if (side == 1)
            {
                // the dial: thirty minutes round it, a red seal at the top
                double s0 = Rooms.DIALAT[0], y0 = Rooms.DIALAT[1]; Posed(m, Onwall(p, 1, s0, y0, .0040), C(1, 0, 0), C(0, -1, 0), q =>
                {
                    Turn(q, new[,] { { 0, 0 }, { .0740, 0 }, { .0770, .0050 }, { .0740, .0120 }, { .0670, .0130 }, { .0650, .0080 }, { 0, .0080 } }, 36, (k, a) => k >= 6 ? SIGNCREAM : k > 3 ? LEAFGOLD : Lit(HONEYWOOD, .95)); for (int k = 0; k < 30; k++) { double a = 2 * Math.PI * k / 30, sn = Math.Sin(a), cs = -Math.Cos(a), r0 = k % 5 == 0 ? .0500 : .0550, r1 = .0610, h = k % 5 == 0 ? .0018 : .0009; Emblem(q, .0084, k % 5 == 0 ? IRONTEAL : Lit(OAKEN, .8), r0 * sn - h * cs, r0 * cs + h * sn, r1 * sn - h * cs, r1 * cs + h * sn, r1 * sn + h * cs, r1 * cs - h * sn, r0 * sn + h * cs, r0 * cs - h * sn); }
                    Emblem(q, .0086, SEALRED, Rounded(0, -.0420, .0085, .0085, 16)); Ornaments.Put(q, e => Anchored(e, 0, .0115, COINGOLD), C(0, .0088, -.0420), 1);
                });
                // the shelf under it: two boards of books
                foreach (double y in new[] { .2450, .3420 }) { Wallbeam(m, p, 1, s0, y, .0290, .1650, .0045, .0270, Lit(HONEYWOOD, 1.02), seed + 40, 2, .3); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 1, s0 + e * .1400, y - .0150, .0190, .0040, .0120, .0170, Lit(OAKEN, 1.2), seed + 41, 1, .3); } var dye = new[] { SEALRED, TEALCLOTH, C(.500, .250, .070), LAGOON, C(.640, .440, .130), C(.160, .110, .250) }; for (int row = 0; row < 2; row++) { double s = s0 - .1550, y = row == 0 ? .2495 : .3465; for (int k = 0; s < s0 + .1420; k++) { double t = .0070 + .0045 * Sculpt.Dice(k + row * 31, 16390), h = .0270 + .0095 * Sculpt.Dice(k + row * 31, 16391); if (row == 1 && k is 6 or 7 or 8) { s += 2 * t; continue; } var c = dye[(k * 5 + row * 2 + k / 4) % dye.Length]; Wallbeam(m, p, 1, s + t, y + h, .0260, t - .0006, h, .0200, c, 16400 + k + 40 * row, 1, .2); foreach (double g in new[] { .45, 1.55 }) Wallbeam(m, p, 1, s + t, y + h * g, .0464, t - .0012, .0014, .0006, LEAFGOLD, 16480, 1, 0); s += 2 * t; } }
            }
        }
        public static double[] Banklamp(Rooms.Plan p, int side) => new[] { Rooms.SAFEU + side * .1700, .4600, -p.B + .0520 };
    }
}
