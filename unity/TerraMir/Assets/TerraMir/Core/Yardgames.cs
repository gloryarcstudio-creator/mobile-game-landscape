// The games of the yard and the jam (step U1035), in place of the page's boxes: the checkers table with an inlaid board, turned pieces and
// stools; the town of the gorodki with its frame, a rack for the bats and a painted sign, turned skittles and bound bats; the pegs with rings wound
// of rope; the copper of the jam on a hearth of field stones with a table for the jars. Everything keeps to the places of the page, where the
// games of Core/Tables, Core/Gorodki, Core/RingToss and Core/JamPot are played.
using System;

namespace TerraMir.Core
{
    // where things of these decorations are
    public static class Yardgames
    {
        public const double BOARD = .2535, CELL = .042;                  // the top of the checkers board, one of its squares
        public const double RING = .0595, ROPE = .0125, PEG = .2440;     // the rings: how wide, how thick; the pegs: how high
        public const double JAM_Y = .1860, JAM_R = .1480, MOUTH_Y = .0220, MOUTH_Z = .1360;     // the jam in its copper; the mouth of the hearth
        // whose turn it is holds the next ring before the throw: where it hangs on the decoration
        public static bool Held(RingToss.Board s) => !s.Flying && (s.Ph == "wait" || s.Ph == "throw");
        public static int Next(RingToss.Board s) => (s.N + s.Turn * 3) % 5;
    }

    static partial class Herds
    {
        static readonly double[] JAMRED = { .430, .016, .040 }, JAMFOAM = { .780, .180, .200 }, DARKSQUARE = { .150, .066, .026 }, LIGHTSQUARE = { .780, .600, .340 };
        // coral, lagoon, gold, green, rose: in the order of RingToss.RT_COL
        static double[] Ringpaint(int k) => k == 0 ? C(.800, .210, .060) : k == 1 ? C(.045, .400, .430) : k == 2 ? C(.880, .600, .130) : k == 3 ? C(.170, .420, .090) : C(.780, .230, .360);

        static void Turn(Sculpt m, double[,] row, int around, Func<int, double, double[]> paint, double[] at) => Ornaments.Put(m, q => Turn(q, row, around, paint), at, 1);
        // a flat square looking up, and a flat ring
        static void Inlay(Sculpt m, double x, double y, double z, double hx, double hz, double[] c) { int f = m.Count; var up = C(0, 1, 0); m.Corner(C(x - hx, y, z - hz), up, c); m.Corner(C(x - hx, y, z + hz), up, c); m.Corner(C(x + hx, y, z + hz), up, c); m.Corner(C(x + hx, y, z - hz), up, c); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
        static void Halo(Sculpt m, double x, double y, double z, double r0, double r1, double[] c, int n = 20) { int f = m.Count; for (int k = 0; k < n; k++) { double w = 2 * Math.PI * k / n; foreach (double r in new[] { r0, r1 }) m.Corner(C(x + r * Math.Sin(w), y, z + r * Math.Cos(w)), C(0, 1, 0), c); } for (int k = 0; k < n; k++) { int a = f + k * 2, b = f + (k + 1) % n * 2; m.Face(a, a + 1, b + 1); m.Face(a, b + 1, b); } }

        // ---- the checkers table: whoever plays sits at x -.30 and .30
        internal static void CheckTrim(Sculpt m, bool pieces)
        {
            Turn(m, new[,] { { 0, .0350 }, { .0260, .0350 }, { .0330, .0480 }, { .0300, .0640 }, { .0190, .0780 }, { .0170, .1080 }, { .0250, .1360 }, { .0270, .1520 }, { .0190, .1760 }, { .0190, .1900 }, { .0420, .2140 }, { .0520, .2260 }, { 0, .2270 } }, 16, (k, w) => Lit(OAKEN, k is 3 or 4 or 8 or 9 ? 1.3 : 1.05 + .12 * Math.Sin(w * 3 + k)));
            for (int k = 0; k < 4; k++) { double a = Math.PI / 4 + k * Math.PI / 2, s = Math.Sin(a), c = Math.Cos(a); m.Stick(new[] { C(.018 * s, .0640, .018 * c), C(.052 * s, .0560, .052 * c), C(.090 * s, .0250, .090 * c), C(.116 * s, .0100, .116 * c), C(.128 * s, .0130, .128 * c) }, new[] { .0120, .0125, .0105, .0110, .0060 }, OAKEN, t => 1.15 + .1 * t, 8); }
            // the top: four boards in a darker frame, pegs in its corners, a drawer for the pieces
            for (int k = 0; k < 4; k++) Beam(m, C(-.1125 + .0750 * k, .2360, 0), C(.0372, .0100, .1490), Lit(HONEYWOOD, 1.02 + .24 * Sculpt.Dice(k, 1401)), 1402 + k, 2, .15);
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .1570, .2365, 0), C(.0085, .0135, .1650), Lit(OAKEN, .85), 1407 + s, 2, .15); Beam(m, C(0, .2365, s * .1570), C(.1490, .0135, .0085), Lit(OAKEN, .85), 1410 + s, 2, .15); foreach (int e in new[] { -1, 1 }) Turn2(m, C(s * .1570, .2502, e * .1570), .0042, SAPWOOD); }
            Beam(m, C(0, .2110, .1050), C(.0560, .0140, .0420), Lit(HONEYWOOD, .95), 1413, 2, .15); Orb(m, C(0, .2110, .1510), .0060, .0060, .0060, y => CHIMEBRASS, 9, 6);
            // the board, a hair under its pieces
            double half = Yardgames.CELL * 3, top = Yardgames.BOARD - .0006; Beam(m, C(0, .2470, 0), C(half + .0060, .0050, half + .0060), DARKSQUARE, 1414, 1, .05);
            for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) { double own = .86 + .26 * Sculpt.Dice(i * 7 + j, 1415); Inlay(m, (j - 2.5) * Yardgames.CELL, top, (i - 2.5) * Yardgames.CELL, .0203, .0203, Lit((i + j) % 2 == 1 ? DARKSQUARE : LIGHTSQUARE, (i + j) % 2 == 1 ? own * 1.35 : own)); }
            foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .3000, 0, 0), C(0, 1, 0), C(s, 0, 0), q => Threelegged(q, .1000, s < 0 ? Lit(LAGOON, 1.5) : BUTTERCUP));
            if (pieces) for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) if ((i + j) % 2 == 1 && (j < 2 || j > 3)) { bool white = j < 2; Ornaments.Put(m, q => Checker(q, white), C((j - 2.5) * Yardgames.CELL, Yardgames.BOARD, (i - 2.5) * Yardgames.CELL), 1, 0); }
        }
        // one piece on the board: turned, with a ring cut into it
        internal static void Checker(Sculpt m, bool white)
        {
            double[] c = white ? C(.900, .850, .720) : C(.230, .045, .026), cut = white ? C(.780, .520, .200) : C(.560, .210, .080);
            Turn(m, new[,] { { .0158, 0 }, { .0172, .0022 }, { .0172, .0090 }, { .0154, .0118 }, { .0118, .0118 }, { .0112, .0098 }, { .0076, .0098 }, { .0068, .0116 }, { 0, .0122 } }, 12, (k, w) => k is 5 or 6 ? cut : Lit(c, k < 2 ? .85 : 1));
        }

        // ---- the gorodki: the town at z -.28, the line at z .32, whoever throws stands at z .42
        internal static void TownTrim(Sculpt m, bool things)
        {
            for (int k = 0; k < 5; k++) Beam(m, C(0, .0020, -.3960 + .0580 * k), C(.1580, .0038, .0282), Lit(SAPWOOD, .78 + .24 * Sculpt.Dice(k, 1421)), 1422 + k, 3, .2);
            foreach (int s in new[] { -1, 1 }) { Timber(m, C(s * .1690, .0080, -.4550), C(s * .1690, .0080, -.1050), .0135, .0125, 1428 + s, null, .05, 9); Timber(m, C(-.1550, .0070, -.2800 + s * .1620), C(.1550, .0070, -.2800 + s * .1620), .0125, .0125, 1431 + s, null, .05, 9); foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0170, -.0100 }, { .0165, .0260 }, { .0100, .0290 }, { .0140, .0360 }, { .0150, .0430 }, { .0100, .0510 }, { 0, .0540 } }, 10, (k, w) => k > 2 ? s < 0 ? CORALINK : Lit(LAGOON, 1.5) : Lit(HONEYWOOD, 1.1), C(s * .1690, 0, -.2800 + e * .1620)); }
            // the line of the throw: a whitened batten with coral ends, pegged down
            Beam(m, C(0, .0050, .3200), C(.2080, .0062, .0170), WASHED, 1434, 1); foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .2290, .0055, .3200), C(.0205, .0070, .0175), CORALINK, 1435 + s, 1); Turn2(m, C(s * .1900, .0113, .3200), .0050, WROUGHT); }
            // two bats on a rack
            foreach (int s in new[] { -1, 1 }) { double z = .1500 + s * .0900; Timber(m, C(.3850, -.0100, z), C(.3850, .0560, z), .0085, .0078, 1438 + s, null, .05, 8); m.Stick(new[] { C(.3500, .0780, z), C(.3560, .0560, z), C(.3850, .0500, z), C(.4140, .0560, z), C(.4200, .0780, z) }, new[] { .0046, .0062, .0070, .0062, .0046 }, HONEYWOOD, t => 1, 7); }
            Posed(m, C(.3680, .0740, .1500), C(0, 1, 0), C(-1, 0, 0), q => Batwood(q)); Posed(m, C(.4020, .0740, .1460), C(0, 1, 0), C(1, 0, 0), q => Batwood(q));
            // the sign: three skittles painted on a board under a small roof
            Timber(m, C(.4000, -.0150, -.3780), C(.4000, .2080, -.3780), .0125, .0110, 1442, null, .05, 9); Beam(m, C(.4000, .1650, -.3620), C(.0560, .0400, .0050), WASHED, 1443, 1); foreach (int s in new[] { -1, 1 }) { Beam(m, C(.4000 + s * .0580, .1650, -.3620), C(.0040, .0440, .0070), Lit(LAGOON, 1.5), 1444 + s, 1); Beam(m, C(.4000, .1650 + s * .0420, -.3620), C(.0620, .0040, .0070), Lit(LAGOON, 1.5), 1447 + s, 1); Batten(m, C(.4000, .2290, -.3700), C(.4000 + s * .0800, .2010, -.3700), .0230, .0042, HONEYWOOD, 1450 + s); }
            for (int k = -1; k <= 1; k++) { double x = .4000 + .0320 * k; Beam(m, C(x, .1640, -.3565), C(.0066, .0260, .0010), CORALINK, 1453 + k, 1, .05); foreach (double y in new[] { .1450, .1830 }) Beam(m, C(x, y, -.3563), C(.0070, .0030, .0012), BUTTERCUP, 1456, 1, .05); }
            if (!things) return; foreach (var at in Gorodki.GOR_SK) Ornaments.Put(m, Skittlewood, C(at[0], .0375, at[1]), 1, 0); Posed(m, C(-.1000, .0210, .4200), C(0, 1, 0), C(Math.Sin(.3), 0, Math.Cos(.3)), q => Batwood(q));
        }
        // a skittle round its middle, a bat along x with the grip at .12
        internal static void Skittlewood(Sculpt m) => Turn(m, new[,] { { 0, -.0375 }, { .0165, -.0375 }, { .0190, -.0345 }, { .0190, -.0270 }, { .0186, -.0270 }, { .0178, -.0060 }, { .0178, -.0060 }, { .0178, .0060 }, { .0178, .0060 }, { .0186, .0270 }, { .0190, .0270 }, { .0190, .0345 }, { .0165, .0375 }, { .0090, .0375 }, { 0, .0375 } }, 12, (k, w) => k is 2 or 3 or 10 or 11 ? CORALINK : k is 6 or 7 ? Lit(LAGOON, 1.5) : k is 13 or 14 ? Lit(SAPWOOD, .9) : Lit(SAPWOOD, 1.02 + .08 * Math.Sin(w * 5)));
        internal static void Batwood(Sculpt m) => Posed(m, C(0, 0, 0), C(1, 0, 0), C(0, 0, 1), q =>
        {
            Turn(q, new[,] { { 0, -.1400 }, { .0170, -.1400 }, { .0196, -.1330 }, { .0200, -.0500 }, { .0200, -.0500 }, { .0194, -.0340 }, { .0194, -.0340 }, { .0168, .0300 }, { .0118, .0780 }, { .0104, .1000 }, { .0104, .1330 }, { .0138, .1390 }, { .0130, .1470 }, { 0, .1490 } }, 11, (k, w) => k is 4 or 5 ? Lit(LAGOON, 1.5) : Lit(HONEYWOOD, 1.1 + .16 * Math.Sin(w * 3 + k)));
            foreach (double y in new[] { -.1220, -.0760 }) Turn(q, new[,] { { .0195, y - .0055 }, { .0214, y - .0045 }, { .0214, y + .0045 }, { .0195, y + .0055 } }, 11, (k, w) => FORGED); var wrap = new double[33][]; for (int k = 0; k <= 32; k++) { double w = k * Math.PI / 4; wrap[k] = C(.0116 * Math.Cos(w), .0960 + .0370 * k / 32, .0116 * Math.Sin(w)); } q.Stick(wrap, Even(33, .0032), LEATHER, t => 1.3 + .3 * Math.Sin(t * 50), 4);
        });

        // ---- the ring toss: whoever throws stands at z -.42 and x -.12 or .12
        internal static void PegTrim(Sculpt m, bool rings)
        {
            for (int k = 0; k < 6; k++) Beam(m, C(0, .0190, .1500 + .0600 * k), C(.2260, .0110, .0288), Lit(HONEYWOOD, 1.0 + .3 * Sculpt.Dice(k, 1461)), 1462 + k, 3, .2); foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .1500, .0040, .3000), C(.0180, .0060, .1750), Lit(OAKEN, .9), 1469 + s, 2); Beam(m, C(s * .2320, .0205, .3000), C(.0080, .0170, .1850), Lit(LAGOON, 1.5), 1472 + s, 1); Beam(m, C(0, .0205, .3000 + s * .1870), C(.2400, .0170, .0080), Lit(LAGOON, 1.5), 1475 + s, 1); }
            for (int k = 0; k < 5; k++)
            {
                double x = RingToss.RT_PEG[k][0], z = RingToss.RT_PEG[k][1], top = Yardgames.PEG; var c = Ringpaint(k); Halo(m, x, .0306, z, .0440, .0600, c); Halo(m, x, .0306, z, .0360, .0440, WASHED);
                Turn(m, new[,] { { .0230, .0300 }, { .0230, .0360 }, { .0130, .0430 }, { .0108, .0600 }, { .0100, .1900 }, { .0140, .1960 }, { .0110, .2020 }, { .0110, .2020 }, { .0200, .2110 }, { .0230, .2240 }, { .0190, top - .0070 }, { 0, top } }, 12, (r, w) => r > 6 ? c : Lit(r < 3 ? OAKEN : SAPWOOD, r < 3 ? 1.2 : .92 + .1 * Math.Sin(w * 4)), C(x, 0, z));
            }
            // the line they stand at, a woven basket for the rings, its handles
            Beam(m, C(0, .0050, -.3600), C(.2480, .0060, .0200), WASHED, 1479, 1); for (int k = 0; k < 5; k++) Beam(m, C(-.2000 + .1000 * k, .0056, -.3600), C(.0220, .0062, .0202), k % 2 == 0 ? CORALINK : Lit(LAGOON, 1.5), 1480 + k, 1);
            Posed(m, C(.2700, 0, -.4000), C(0, 1, 0), C(0, 0, 1), q => { Basket(q, Bowed(.0560, .0740, 0, .0800, .04), 6, 17, WITHY, WITHYDARK, .0056, 0, 0, 0, 1486); foreach (int s in new[] { -1, 1 }) q.Stick(new[] { C(s * .0720, .0740, -.0200), C(s * .0840, .0980, -.0110), C(s * .0840, .0980, .0110), C(s * .0720, .0740, .0200) }, Even(4, .0038), HEMPEN, t => .9 + .1 * Math.Sin(t * 40), 5); });
            Posed(m, C(.2700, .0520, -.4000), C(.25, 1, .1), C(0, 0, 1), q => Ropering(q, 3)); if (!rings) return; Ornaments.Put(m, q => Ropering(q, 0), C(0, .0440, .3000), 1, 0); Posed(m, C(.2660, .0830, -.3960), C(-.2, 1, .25), C(0, 0, 1), q => Ropering(q, 1));
        }
        // a ring of rope round its middle, a cream strand wound with a coloured one
        internal static void Ropering(Sculpt m, int kind)
        {
            const int N = 8; var row = new double[N + 1, 2]; for (int k = 0; k <= N; k++) { double a = Math.PI - 2 * Math.PI * k / N; row[k, 0] = Yardgames.RING + Yardgames.ROPE * Math.Cos(a); row[k, 1] = -Yardgames.ROPE * Math.Sin(a); }
            var c = Ringpaint(kind % 5); Turn(m, row, 32, (k, w) => { double q = (w * 8 / (2 * Math.PI) + k / (double)N) % 1; if (q < 0) q += 1; return q < .30 ? WASHED : Lit(c, q is > .42 and < .88 ? 1.05 : .72); });
        }

        // ---- the jam: a copper on a hearth, whoever stirs stands at z -.36, the jars stand at JamPot's places on the table
        internal static void JamTrim(Sculpt m, bool jars)
        {
            // the hearth: soot in its mouth, field stones round it, a flat stone over the mouth
            bool Mouth(double w, double wide) => Math.Abs(Math.IEEERemainder(w - Math.PI / 2, 2 * Math.PI)) < wide; Turn(m, new[,] { { .1450, 0 }, { .1430, .0800 }, { .1380, .1150 }, { .0900, .1220 }, { 0, .1220 } }, 28, (k, w) => k < 2 && Mouth(w, .42) ? CHARRED : k > 2 ? CHARRED : C(.200, .180, .150));
            for (int r = 0; r < 3; r++) for (int k = 0; k < 13; k++) { double w = (k + r * .5) * 2 * Math.PI / 13, own = Sculpt.Dice(k * 3 + r, 1501); if (r < 2 && Mouth(w, .50)) continue; double rx = .0330 + .0050 * own; Posed(m, C(.1420 * Math.Cos(w), .0220 + .0390 * r, .1420 * Math.Sin(w)), C(0, 1, 0), C(Math.Cos(w), 0, Math.Sin(w)), q => Cobble(q, C(0, 0, 0), rx, .0205, .0180, Lit(FIELDSTONES[(k + r * 2) % 4], .85 + .3 * own), 1502 + k + r * 13)); }
            Beam(m, C(0, .0880, .1500), C(.0640, .0110, .0200), Lit(FIELDSTONES[2], 1.1), 1545, 1, .5); foreach (int s in new[] { -1, 1 }) { Splitlog(m, C(s * .0180, .0100, .1500), C(s * .0060, .0160, .0700), .0100, 1546 + s); }
            // the copper: a rolled rim, two ears on rivets; the jam with its foam and berries
            Turn(m, new[,] { { .0800, .1160 }, { .1180, .1230 }, { .1480, .1450 }, { .1640, .1750 }, { .1690, .1940 }, { .1745, .1965 }, { .1750, .2015 }, { .1700, .2045 }, { .1645, .2020 }, { .1610, .1940 }, { .1480, .1840 } }, 32, (k, w) => Lit(COPPER, (k is > 4 and < 9 ? 1.9 : k > 8 ? 1.5 : 1.35) * (.90 + .20 * Sculpt.Dice(Math.Round(w * 5.1), k + 1550))));
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(s * .1640, .1780, -.0340), C(s * .1850, .1900, -.0330), C(s * .2100, .2060, -.0180), C(s * .2140, .2090, 0), C(s * .2100, .2060, .0180), C(s * .1850, .1900, .0330), C(s * .1640, .1780, .0340) }, Even(7, .0056), CHIMEBRASS, t => .95, 7); foreach (int e in new[] { -1, 1 }) Orb(m, C(s * .1660, .1780, e * .0340), .0060, .0075, .0075, y => CHIMEBRASS, 8, 5); }
            Turn(m, new[,] { { .1590, Yardgames.JAM_Y }, { .1400, Yardgames.JAM_Y + .0012 }, { .1050, Yardgames.JAM_Y }, { .0500, Yardgames.JAM_Y + .0010 }, { 0, Yardgames.JAM_Y } }, 28, (k, w) => k == 0 ? Mix(JAMRED, JAMFOAM, .55 + .4 * Math.Sin(w * 5)) : k == 1 ? Mix(JAMRED, JAMFOAM, Math.Max(0, .5 * Math.Sin(w * 7 + 1))) : Lit(JAMRED, 1.0 + .25 * Math.Sin(w * 3 + k * 2)));
            for (int k = 0; k < 17; k++) { double w = k * 2.4, r = .025 + .0275 * Math.Sqrt(k); Orb(m, C(r * Math.Cos(w), Yardgames.JAM_Y + .0010, r * Math.Sin(w)), .0098, .0075, .0098, y => Lit(k % 4 == 3 ? JAMFOAM : JAMRED, 1.25 + .5 * y), 8, 5); }
            // the table: boards on turned legs, a cloth, a bowl of berries, split wood beside the hearth
            for (int k = 0; k < 3; k++) Beam(m, C(.3800, .2010, .0390 + .0610 * k), C(.1330, .0085, .0296), Lit(HONEYWOOD, 1.05 + .26 * Sculpt.Dice(k, 1561)), 1562 + k, 3, .2); Beam(m, C(.3800, .1820, .1000), C(.1140, .0110, .0740), Lit(OAKEN, 1.0), 1566, 2, .2);
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0085, 0 }, { .0120, .0060 }, { .0090, .0180 }, { .0110, .0620 }, { .0135, .0860 }, { .0095, .1000 }, { .0125, .1160 }, { .0125, .1800 } }, 9, (k, w) => Lit(OAKEN, 1.1 + .1 * Math.Sin(w * 2)), C(.3800 + s * .1080, 0, .1000 + e * .0680));
            Beam(m, C(.3800, .2098, .1000), C(.0980, .0004, .0915), WASHED, 1567, 1, .02); foreach (int s in new[] { -1, 1 }) { Beam(m, C(.3800, .1900, .1000 + s * .0925), C(.0980, .0200, .0010), WASHED, 1568, 1, .02); for (int k = 0; k < 7; k++) Beam(m, C(.2970 + .0277 * k, .1770, .1000 + s * .0930), C(.0090, .0060, .0012), k % 2 == 0 ? Lit(LAGOON, 1.5) : BUTTERCUP, 1569, 1, .02); }
            Posed(m, C(.4450, .2100, .1480), C(0, 1, 0), C(0, 0, 1), q => { Turn(q, new[,] { { .0150, 0 }, { .0180, .0030 }, { .0280, .0140 }, { .0330, .0270 }, { .0300, .0270 }, { .0200, .0200 }, { 0, .0180 } }, 14, (k, w) => Lit(HONEYWOOD, 1.2 + .1 * Math.Sin(w * 4 + k))); for (int k = 0; k < 9; k++) { double w = k * 2.4, r = k == 0 ? 0 : .0070 * Math.Sqrt(k); Orb(q, C(r * Math.Cos(w), .0290 - .0014 * k * .5, r * Math.Sin(w)), .0080, .0095, .0080, y => Lit(C(.720, .060, .055), .9 + .25 * y), 8, 5); } });
            for (int k = 0; k < 5; k++) { int row = k < 3 ? 0 : 1; double z = k < 3 ? -.0300 + .0480 * k : -.0060 + .0480 * (k - 3); Splitlog(m, C(-.2920, .0180 + .0310 * row, z + .0500), C(-.2050, .0180 + .0310 * row, z + .0540), .0215, 1571 + k); }
            if (!jars) return; for (int k = 0; k < 4; k++) { double x = k < 3 ? .31 + .08 * k : .35, z = k < 3 ? .06 : .14; Ornaments.Put(m, JamJar, C(x, .21, z), 1, 0); Ornaments.Put(m, JamCap, C(x, .21, z), 1, 0); }
        }
        // a split log that lies from a to b
        static void Splitlog(Sculpt m, double[] a, double[] b, double r, int seed) => Timber(m, a, b, r, r * .94, seed, null, .10, 7);
    }
}
