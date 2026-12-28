// Step U1033: the chopping block, the grindstone, the telescope and the archery target. They were a drum with a bar in it, a wheel over a blue board, a black tripod and a disc in red, white and blue. Now a billet stands
// on the block and falls in two halves under the axe; the stone runs through water, turned by a treadle and its rod; the telescope is brass and enamel in a yoke on legs that fold; the target is a coil of straw on an
// easel of poles with a pennant for the wind. In the models' own space, y up; Core/Pastimes, Core/Smithy and Core/Archery keep their measures.
using System;

namespace TerraMir.Core
{
    // how the parts move
    public static class Toolyard
    {
        // ---- the block: the billet's middle at z LOG_Z, its foot at BLOCK; the axe is down at HIT of the stroke (Pastimes.Swing), a stroke takes STROKE seconds
        public const double LOG_Z = .0550, BLOCK = .1640, LOG_R = .0360, LOG_HIGH = .0860, HIT = .645, STROKE = 1 / .72;
        const double LAND = .5385;      // when a half lies on the ground
        static double Ease(double u) { u = Math.Max(0, Math.Min(1, u)); return u * u * (3 - 2 * u); }
        // the size of the whole billet at v of the stroke: put there as the axe goes up, gone when it comes down
        public static double Billet(double v) => v < HIT ? Ease(v / .12) : 0;
        // a half on its side (-1, 1): where its middle is, how far it has turned over (radians) and its size
        public static void Half(double v, int side, out double x, out double y, out double turn, out double size)
        {
            double s = (v - HIT + (v < HIT ? 1 : 0)) * STROKE, u = Math.Min(s, LAND); x = side * (.0040 + .4000 * u); y = BLOCK + LOG_HIGH / 2 + .35 * u - 1.3 * u * u; turn = -side * Math.PI / 2 * u / LAND; size = 1 - Ease((s - 1.00) / .25);
        }

        // ---- the grindstone round (0, HUB_Y, HUB_Z), its crank so long; the treadle turns round its pivot, a rod goes up from it to the crank
        public const double HUB_Y = .3300, HUB_Z = .0800, STONE = .1900, CRANK = .0400, ROD = .2600, PIVOT_Y = .0240, PIVOT_Z = -.2000, ARM = .2800, PEDAL_X = .1720, WATER = .1630;
        // the stone turned by a: how the treadle is tilted (its fore end up), where the rod's foot and its head are
        public static void Treadle(double a, out double tilt, out double fy, out double fz, out double py, out double pz)
        {
            py = HUB_Y + CRANK * Math.Sin(a); pz = HUB_Z + CRANK * Math.Cos(a); double rise = py - ROD - PIVOT_Y; tilt = Math.Asin(rise / ARM); fy = PIVOT_Y + rise; fz = PIVOT_Z + ARM * Math.Cos(tilt);
        }
        // where the blade touches the stone, and where the grinder sits
        public const double TOUCH = .44, SEAT_Z = -.2250; public static double TouchY => HUB_Y + STONE * Math.Sin(TOUCH); public static double TouchZ => HUB_Z - STONE * Math.Cos(TOUCH);

        // ---- the telescope: its hinge, the middle of the lantern's glass beside it and the lantern's size
        public const double HINGE = .3700, LAMP_X = -.2750, LAMP_Y = .1110, LAMP_Z = -.1070, LAMP = .80;
        // ---- the target: its middle, its face, how wide its rings are
        public const double BUTT_Y = .4200, FACE_Z = -.2850; public static readonly double[] RINGS = { .1780, .1350, .0880, .0450 };
    }

    public static partial class Herds
    {
        static readonly double[] GRITSTONE = { .440, .395, .320 }, STRAWGOLD = { .700, .490, .165 }, ENAMELLED = { .022, .170, .185 }, LENS = { .035, .110, .190 }, CORALINK = { .820, .270, .050 };

        // a piece of a round log standing on its cut end round its own middle, from one angle to another; less than a whole one shows the split wood
        static void Splitlog(Sculpt m, double r, double high, double a0, double a1, int seed)
        {
            bool whole = a1 - a0 > 6.28; int n = Math.Max(4, (int)Math.Round((a1 - a0) * 2.3)); double h = high / 2; double[] P(double w, double k, double y) => C(r * k * Math.Cos(w), y, r * k * Math.Sin(w)); double W(int k) => a0 + (a1 - a0) * k / n;
            void Four(double[] a, double[] b, double[] c, double[] d, double[] look, double[] ca, double[] cb) { int f = m.Count; m.Corner(a, look, ca); m.Corner(b, look, cb); m.Corner(c, look, cb); m.Corner(d, look, ca); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            for (int k = 0; k < n; k++)
            {
                double w = (W(k) + W(k + 1)) / 2, bulge = 1 + .05 * (Sculpt.Dice(k, seed) - .5); var bark = Lit(BARKED, .75 + .75 * Sculpt.Dice(k, seed + 1)); Four(P(W(k), 1, -h), P(W(k + 1), 1, -h), P(W(k + 1), bulge, h), P(W(k), bulge, h), C(Math.Cos(w), 0, Math.Sin(w)), bark, Lit(bark, 1.25));
                foreach (int s in new[] { -1, 1 }) { double[] ring = { 0, .30, .55, .90, 1.0 }; double[][] paint = { HEARTWOOD, Lit(SAPWOOD, .80), SAPWOOD, Lit(SAPWOOD, 1.10), BARKED }; for (int q = 0; q < 4; q++) Four(P(W(k), ring[q], s * h), P(W(k), ring[q + 1], s * h), P(W(k + 1), ring[q + 1], s * h), P(W(k + 1), ring[q], s * h), C(0, s, 0), paint[q], paint[q + 1]); }
            }
            if (whole) return; foreach (int e in new[] { -1, 1 }) { double w = e < 0 ? a0 : a1; var look = C(-e * Math.Sin(w), 0, e * Math.Cos(w)); double[] cut = { 0, .34, .68, 1 }; for (int q = 0; q < 3; q++) Four(P(w, cut[q], -h), P(w, cut[q + 1], -h), P(w, cut[q + 1], h), P(w, cut[q], h), look, Lit(Mix(HEARTWOOD, SAPWOOD, cut[q]), 1.0 + .25 * Sculpt.Dice(q, seed + 3)), Lit(Mix(HEARTWOOD, SAPWOOD, cut[q + 1]), 1.0 + .25 * Sculpt.Dice(q, seed + 4))); }
        }
        // a stump: roots, ridges of bark, the rings of its years on top
        static void Blockstump(Sculpt m, double r, double high, int seed)
        {
            double[] wide = { 1.34, 1.19, 1.08, 1.02, 1.00, .985, .935, .935, .74, .73, .50, .49, .22, 0 }, up = { -.02, .07, .27, .60, .92, .975, 1, 1, 1.004, 1.004, 1.005, 1.005, 1.004, 1.002 }; var row = new double[wide.Length, 2]; for (int k = 0; k < wide.Length; k++) { row[k, 0] = r * wide[k]; row[k, 1] = high * up[k]; } const int N = 24;
            Turn(m, row, N, (k, w) => { int q = (int)Math.Round(w / (2 * Math.PI) * N) % N; return k < 6 ? Lit(BARKED, (q % 2 == 0 ? .70 : 1.30) + .40 * Sculpt.Dice(q, seed + k / 2)) : k == 6 ? Lit(BARKED, 1.5) : k == 13 ? HEARTWOOD : k is 9 or 11 ? Lit(SAPWOOD, .74) : Lit(SAPWOOD, .94 + .16 * Sculpt.Dice(q / 3, seed + k)); },
                (k, w) => { int q = (int)Math.Round(w / (2 * Math.PI) * N) % N; return k < 6 ? 1 + .050 * (Sculpt.Dice(q, seed + 9) - .4) + (k < 2 ? .16 * Math.Max(0, Math.Sin(w * 5 + seed)) : 0) : 1; });
        }

        // ---- the chopping block: the billet's place in front of the middle, whoever chops stands behind it at z -.31
        internal static void ChopTrim(Sculpt m, bool shown)
        {
            Blockstump(m, .1300, Toolyard.BLOCK, 901); for (int k = 0; k < 5; k++) { double w = 1.2 + k * 2.1, r = .030 + .060 * Sculpt.Dice(k, 902); Beam(m, C(r * Math.Cos(w), Toolyard.BLOCK + .0008, .0300 + r * Math.Sin(w) * .8), C(.0016, .0012, .0190 + .0120 * Sculpt.Dice(k, 903)), OAKEN, 903 + k, 1); }
            // chips on the ground
            for (int k = 0; k < 11; k++) { double w = k * 2.4 + .4, r = .175 + .100 * Sculpt.Dice(k, 905), x = r * Math.Cos(w), z = r * Math.Sin(w); if (z < -.14 && Math.Abs(x) < .12) continue; Posed(m, C(x, .0040, z), C(.5 * (Sculpt.Dice(k, 906) - .5), 1, .5 * (Sculpt.Dice(k, 907) - .5)), C(Math.Cos(k * 1.7), 0, Math.Sin(k * 1.7)), q => Beam(q, C(0, 0, 0), C(.0062, .0020, .0130), Lit(SAPWOOD, .85 + .35 * Sculpt.Dice(k, 908)), 909 + k, 1, .5)); }
            // firewood in a heap beside the one who chops, two pieces that have been split
            double[][] heap = { new[] { .1600, .0310 }, new[] { .2240, .0310 }, new[] { .2880, .0310 }, new[] { .1920, .0860 }, new[] { .2560, .0860 }, new[] { .2240, .1410 } }; for (int k = 0; k < heap.Length; k++) { double off = .020 * (Sculpt.Dice(k, 911) - .5), r = .0300 + .0030 * Sculpt.Dice(k, 912); if (k is 1 or 4) Posed(m, C(heap[k][0], heap[k][1] - .004, -.2450 + off), C(0, 0, 1), C(.3, k == 1 ? 1 : .8, 0), q => Splitlog(q, .0440, .2000, .7, .7 + 1.9, 913 + k)); else Timber(m, C(heap[k][0], heap[k][1], -.3450 + off), C(heap[k][0], heap[k][1], -.1450 + off), r, r * .94, 915 + k, null, .06, 10); }
            Posed(m, C(-.2350, .0170, .1150), C(.45, 0, 1), C(1, .25, -.45), q => Splitlog(q, Toolyard.LOG_R, .1000, -Math.PI / 2, Math.PI / 2, 921)); Posed(m, C(-.1950, .0170, .2250), C(1, 0, -.35), C(.35, -.3, 1), q => Splitlog(q, Toolyard.LOG_R, .1000, -Math.PI / 2, Math.PI / 2, 923));
            if (shown) Posed(m, C(STUCK[0], STUCK[1], STUCK[2]), C(0, -Math.Cos(STUCK[3]), -Math.Sin(STUCK[3])), C(0, -Math.Sin(STUCK[3]), Math.Cos(STUCK[3])), Chopaxe);
        }
        public static readonly double[] STUCK = { .0200, .3540, -.1860, .53 };      // the axe left in the block: the end of its handle, and how it is turned about x
        // the axe: its handle from 0 along z, its edge up at z .3 (the page's own lies so)
        internal static void Chopaxe(Sculpt m) => Posed(m, C(0, 0, 0), C(0, -1, 0), C(0, 0, 1), SplittingAxe);
        internal static void Choplog(Sculpt m) => Splitlog(m, Toolyard.LOG_R, Toolyard.LOG_HIGH, 0, 2 * Math.PI, 931);
        // the half on the side of +x
        internal static void Chophalf(Sculpt m) => Splitlog(m, Toolyard.LOG_R, Toolyard.LOG_HIGH, -Math.PI / 2, Math.PI / 2, 931);

        // ---- the grindstone: posts, a trough of water, a stool, the block with what is still blunt
        internal static void GrindTrim(Sculpt m, bool shown)
        {
            const double Z = Toolyard.HUB_Z; foreach (int s in new[] { -1, 1 })
            {
                Beam(m, C(s * .1200, .0140, Z), C(.0180, .0140, .1550), OAKEN, 941 + s, 2); Beam(m, C(s * .1200, .2050, Z), C(.0135, .1780, .0190), HONEYWOOD, 943 + s, 2); foreach (int e in new[] { -1, 1 }) Batten(m, C(s * .1200, .0240, Z + e * .1250), C(s * .1200, .1900, Z + e * .0140), .0090, .0085, HONEYWOOD, 945 + s + e);
                m.Stick(new[] { C(s * .1200, .3150, Z - .0205), C(s * .1200, .3420, Z - .0205), C(s * .1200, .3900, Z - .0120), C(s * .1200, .3900, Z + .0120), C(s * .1200, .3420, Z + .0205), C(s * .1200, .3150, Z + .0205) }, Even(6, .0045), WROUGHT, t => 1.5, 6); Turn2(m, C(s * .1200, .3835, Z), .0080, HEARTWOOD);
            }
            foreach (int e in new[] { -1, 1 }) Beam(m, C(0, .0640, Z + e * .0750), C(.1060, .0110, .0120), OAKEN, 951 + e, 2);
            // the trough
            Beam(m, C(0, .0830, Z), C(.0620, .0075, .1250), OAKEN, 953, 2); foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .0695, .1300, Z), C(.0078, .0560, .1360), HONEYWOOD, 955 + s, 3); Beam(m, C(0, .1270, Z + s * .1260), C(.0620, .0500, .0078), HONEYWOOD, 957 + s, 3); foreach (int e in new[] { -1, 1 }) Beam(m, C(s * .0785, .1300, Z + e * .0980), C(.0016, .0570, .0080), Lit(WROUGHT, 1.4), 959, 1); }
            Rippling(m, C(0, Toolyard.WATER, Z), .0620, .1190, RAINWATER, .0060);
            // the stool, the peg on which the treadle turns
            Posed(m, C(0, 0, Toolyard.SEAT_Z - .0150), C(0, 1, 0), C(0, 0, 1), q => Threelegged(q, .1700, Lit(LAGOON, 1.5))); foreach (double x in new[] { .1050, .2050 }) Beam(m, C(x, .0180, Toolyard.PIVOT_Z), C(.0100, .0180, .0160), OAKEN, 961 + (int)(x * 100), 1);
            // a stump with two knives and a whetstone on it, a jug of water beside
            Posed(m, C(-.2450, 0, -.0950), C(0, 1, 0), C(0, 0, 1), q => { Blockstump(q, .0600, .1050, 963); Posed(q, C(-.0100, .1085, -.0120), C(0, 1, 0), C(1, 0, .35), Tableknife); Posed(q, C(.0060, .1085, .0210), C(0, 1, 0), C(-1, 0, .15), Tableknife); Beam(q, C(.0320, .1110, -.0060), C(.0070, .0050, .0190), Lit(GRITSTONE, .8), 965, 1); });
            if (!shown) return; double a = .9; Posed(m, C(0, Toolyard.HUB_Y, Z), C(0, Math.Cos(a), -Math.Sin(a)), C(0, Math.Sin(a), Math.Cos(a)), Grindwheel); Toolyard.Treadle(a, out double tilt, out double fy, out double fz, out double py, out double pz); Posed(m, C(Toolyard.PEDAL_X, Toolyard.PIVOT_Y, Toolyard.PIVOT_Z), C(0, Math.Cos(tilt), -Math.Sin(tilt)), C(0, Math.Sin(tilt), Math.Cos(tilt)), Grindtreadle); Posed(m, C(Toolyard.PEDAL_X, fy, fz), C(0, py - fy, pz - fz), C(0, 0, 1), Grindrod);
        }
        // a level water round o with rings that run out from its middle
        static void Rippling(Sculpt m, double[] o, double hx, double hz, double[] c, double wave)
        {
            int f = m.Count; const int I = 6, J = 10; for (int j = 0; j <= J; j++) for (int i = 0; i <= I; i++) { double x = -hx + 2 * hx * i / I, z = -hz + 2 * hz * j / J, r = Math.Sqrt(x * x + z * z), g = Math.Sin(r * 170); m.Corner(C(o[0] + x, o[1] + wave * .15 * g, o[2] + z), C(.14 * Math.Cos(r * 170) * x / (r + .01), 1, .14 * Math.Cos(r * 170) * z / (r + .01)), Lit(c, 1.05 + .45 * Math.Max(0, g))); }
            for (int j = 0; j < J; j++) for (int i = 0; i < I; i++) { int a = f + j * (I + 1) + i; m.Face(a, a + 1, a + I + 2); m.Face(a, a + I + 2, a + I + 1); }
        }
        // a knife lying on its side along z
        static void Tableknife(Sculpt m)
        {
            m.Stick(new[] { C(0, .0030, -.0420), C(0, .0030, -.0300), C(0, .0030, 0) }, new[] { .0042, .0050, .0040 }, DARKWOOD, t => 1.4, 7); Plate(m, 4, 2, (s, t) => C(-.0050 + .0110 * t * (1 - s * s * .8), .0028, .0020 + .0520 * s), (s, t) => .0010, (s, t, up) => t > .7 ? KEEN : BURNISH);
        }
        // the stone round x: rough faces, a wet rim worn hollow, wooden cheeks, the iron axle and its crank (at angle 0 along z)
        internal static void Grindwheel(Sculpt m)
        {
            double R = Toolyard.STONE; double[,] row = { { .0440, .0010 }, { .1000, .0014 }, { .1500, .0006 }, { R - .0060, 0 }, { R - .0012, .0040 }, { R, .0120 }, { R - .0016, .0270 }, { R, .0420 }, { R - .0012, .0500 }, { R - .0060, .0540 }, { .1500, .0534 }, { .1000, .0526 }, { .0440, .0530 } }; const int N = 34;
            Posed(m, C(-.0270, 0, 0), C(1, 0, 0), C(0, 1, 0), q => Turn(q, row, N, (k, w) => { double own = Sculpt.Dice(Math.Round(w / (2 * Math.PI) * N) % N, 971 + k); return k is > 3 and < 9 ? Lit(Mix(GRITSTONE, FIELDSTONE, .5), .58 + .14 * own) : k is 3 or 9 ? Lit(GRITSTONE, .72 + .14 * own) : Lit(GRITSTONE, .86 + .34 * own); }));
            foreach (int s in new[] { -1, 1 }) { Posed(m, C(s * .0250, 0, 0), C(s, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0480, 0 }, { .0480, .0080 }, { .0440, .0110 }, { .0180, .0120 }, { .0170, .0180 }, { .0090, .0190 } }, 16, (k, w) => k > 3 ? Lit(WROUGHT, 1.5) : Lit(HONEYWOOD, .80 + .40 * Sculpt.Dice(Math.Round(w * 1.3), 973)))); for (int k = 0; k < 4; k++) { double w = k * Math.PI / 2 + .4; Turn2Ring(m, C(s * .0365, .0310 * Math.Cos(w), .0310 * Math.Sin(w)), .0030, .0016); } }
            m.Stick(new[] { C(-.1500, 0, 0), C(-.1480, 0, 0), C(.1600, 0, 0), C(.1620, 0, 0) }, new[] { .0060, .0085, .0085, .0060 }, WROUGHT, t => 1.6, 10); m.Stick(new[] { C(.1560, 0, -.0080), C(.1560, 0, 0), C(.1560, 0, Toolyard.CRANK), C(.1560, 0, Toolyard.CRANK + .0070) }, new[] { .0060, .0088, .0070, .0050 }, FORGED, t => 1.5, 8); m.Stick(new[] { C(.1500, 0, Toolyard.CRANK), C(.1850, 0, Toolyard.CRANK) }, Even(2, .0052), WROUGHT, t => 1.8, 8);
        }
        // the treadle from its pivot along z, with a board for the foot on the side of the stool
        internal static void Grindtreadle(Sculpt m)
        {
            Beam(m, C(0, 0, .1420), C(.0120, .0060, .1550), HONEYWOOD, 981, 2); Beam(m, C(-.0720, .0095, .0900), C(.0860, .0045, .0300), HONEYWOOD, 983, 3); foreach (double z in new[] { .0720, .1080 }) Beam(m, C(-.0720, .0150, z), C(.0560, .0018, .0030), OAKEN, 985, 1); m.Stick(new[] { C(-.0750, 0, 0), C(.0410, 0, 0) }, Even(2, .0050), WROUGHT, t => 1.6, 7);
        }
        // the rod between them, from 0 up
        internal static void Grindrod(Sculpt m) { m.Stick(new[] { C(0, .0040, 0), C(0, Toolyard.ROD - .0040, 0) }, Even(2, .0040), WROUGHT, t => 1.7, 7); foreach (double y in new[] { 0, Toolyard.ROD }) { var ring = new double[9][]; for (int k = 0; k <= 8; k++) { double w = Math.PI * k / 4; ring[k] = C(0, y + .0085 * Math.Cos(w), .0085 * Math.Sin(w)); } m.Stick(ring, Even(9, .0030), WROUGHT, t => 1.6, 5); } }

        // ---- the telescope's legs, a tray between them, a box with a lantern and rolled charts
        internal static void ScopeTrim(Sculpt m, bool shown)
        {
            for (int k = 0; k < 3; k++)
            {
                double w = Math.PI / 2 + k * 2 * Math.PI / 3, co = Math.Cos(w), si = Math.Sin(w); double[] head = C(.0300 * co, .3220, .0300 * si), foot = C(.1650 * co, .0030, .1650 * si), way = Sculpt.Less(foot, head), side = C(-si, 0, co); double[] At(double t, double off) => Plus(Plus(head, way, t), side, off);
                foreach (int s in new[] { -1, 1 }) Batten(m, At(0, s * .0165), At(.60, s * .0125), .0062, .0062, HONEYWOOD, 991 + k * 3 + s); Batten(m, At(.44, 0), At(.955, 0), .0072, .0072, Lit(HONEYWOOD, 1.1), 997 + k); m.Stick(new[] { At(.55, -.0230), At(.55, .0230) }, Even(2, .0052), CHIMEBRASS, t => 1, 8); m.Stick(new[] { At(.02, -.0260), At(.02, .0260) }, Even(2, .0062), CHIMEBRASS, t => 1, 8); m.Stick(new[] { At(.90, 0), At(.955, 0), At(1.0, 0) }, new[] { .0112, .0108, .0030 }, CHIMEBRASS, t => .95, 9);
                m.Stick(new[] { C(.0350 * co, .1700, .0350 * si), At(.52, 0) }, Even(2, .0032), CHIMEBRASS, t => .9, 6);
            }
            Turn(m, new[,] { { 0, .1630 }, { .0420, .1630 }, { .0480, .1660 }, { .0490, .1740 }, { .0460, .1740 }, { .0440, .1690 }, { 0, .1685 } }, 20, (k, w) => k > 3 ? Lit(HONEYWOOD, 1.05) : Lit(CHIMEBRASS, .9)); Turn(m, new[,] { { 0, .1690 }, { .0120, .1690 }, { .0125, .1850 }, { .0100, .1870 }, { .0100, .1980 }, { .0070, .1990 }, { 0, .1970 } }, 12, (k, w) => k > 4 ? LENS : Lit(CHIMEBRASS, k < 3 ? .7 : 1.1));
            Turn(m, new[,] { { 0, .3080 }, { .0300, .3080 }, { .0420, .3140 }, { .0430, .3300 }, { .0400, .3340 }, { .0180, .3360 }, { .0140, .3400 }, { 0, .3400 } }, 18, (k, w) => Lit(CHIMEBRASS, k is 1 or 2 ? .75 : 1));
            // the box: planks, a lantern, charts of the sky rolled up
            double X = Toolyard.LAMP_X + .0250, Z = Toolyard.LAMP_Z - .0080; foreach (double y in new[] { .0220, .0590 }) foreach (int s in new[] { -1, 1 }) { Beam(m, C(X, y, Z + s * .0480), C(.0680, .0165, .0050), HONEYWOOD, 1001 + (int)(y * 100) + s, 2); Beam(m, C(X + s * .0630, y, Z), C(.0050, .0165, .0430), HONEYWOOD, 1005 + (int)(y * 100) + s, 2); } for (int k = 0; k < 3; k++) Beam(m, C(X, .0800, Z - .0350 + .0350 * k), C(.0720, .0045, .0165), Lit(HONEYWOOD, 1.1), 1009 + k, 1);
            Ornaments.Put(m, WatchLamp, C(Toolyard.LAMP_X, Toolyard.LAMP_Y + .0560 * Toolyard.LAMP, Toolyard.LAMP_Z), Toolyard.LAMP, .4); foreach (int k in new[] { 0, 1, 2 }) Posed(m, C(X + .0260 + (k == 2 ? .0120 : k * .0240), .0950 + (k == 2 ? .0190 : 0), Z), C(.06 * (k - 1), 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { 0, -.0560 }, { .0060, -.0580 }, { .0104, -.0600 }, { .0104, -.0100 }, { .0108, -.0098 }, { .0108, .0098 }, { .0104, .0100 }, { .0104, .0600 }, { .0060, .0580 }, { 0, .0560 } }, 11, (r, w) => r is 4 or 5 ? (k == 1 ? BUTTERCUP : Lit(LAGOON, 1.4)) : r is 0 or 9 ? Lit(WASHED, .45) : Lit(WASHED, .92 + .08 * Math.Sin(w * 2))); });
            if (!shown) return; Posed(m, C(0, Toolyard.HINGE, 0), C(0, 1, 0), C(0, 0, 1), Scopeyoke); Posed(m, C(0, Toolyard.HINGE, 0), C(0, Math.Cos(.5), -Math.Sin(.5)), C(0, Math.Sin(.5), Math.Cos(.5)), Spyglass);
        }
        // the fork that holds the tube, round its hinge
        internal static void Scopeyoke(Sculpt m)
        {
            m.Stick(new[] { C(-.0540, .0130, 0), C(-.0540, -.0020, 0), C(-.0500, -.0260, 0), C(-.0280, -.0480, 0), C(0, -.0550, 0), C(.0280, -.0480, 0), C(.0500, -.0260, 0), C(.0540, -.0020, 0), C(.0540, .0130, 0) }, new[] { .0085, .0100, .0078, .0078, .0095, .0078, .0078, .0100, .0085 }, CHIMEBRASS, t => .9 + .2 * Math.Sin(t * 12), 9); Turn(m, new[,] { { .0170, -.0620 }, { .0180, -.0560 }, { .0130, -.0500 }, { 0, -.0480 } }, 14, (k, w) => Lit(CHIMEBRASS, .8)); foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .0600, 0, 0), C(s, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0120, 0 }, { .0125, .0060 }, { .0100, .0080 }, { 0, .0085 } }, 10, (k, w) => Lit(CHIMEBRASS, .9 + .4 * Sculpt.Dice(Math.Round(w * 1.6), 5))));
        }
        // the tube along z round its hinge: eyepiece, two draws of brass, an enamelled barrel, the glass deep in its bell; a little finder on top
        internal static void Spyglass(Sculpt m)
        {
            double[,] row = { { 0, .0030 }, { .0085, .0030 }, { .0160, 0 }, { .0190, .0030 }, { .0165, .0150 }, { .0120, .0230 }, { .0120, .0330 }, { .0150, .0340 }, { .0150, .0600 }, { .0200, .0610 }, { .0205, .0700 }, { .0200, .0790 }, { .0240, .0800 }, { .0240, .1560 }, { .0300, .1570 }, { .0305, .1640 }, { .0300, .1710 }, { .0330, .1720 }, { .0330, .1720 }, { .0330, .3230 }, { .0330, .3230 }, { .0385, .3240 }, { .0390, .3320 }, { .0385, .3400 }, { .0395, .3410 }, { .0395, .4480 }, { .0460, .4500 }, { .0480, .4620 }, { .0470, .4740 }, { .0440, .4760 }, { .0420, .4720 }, { .0410, .4560 }, { .0405, .4560 }, { .0300, .4590 }, { .0150, .4605 }, { 0, .4610 } };
            Posed(m, C(0, 0, -.1750), C(0, 0, 1), C(0, 1, 0), q => Turn(q, row, 20, (k, w) => k < 2 ? LENS : k < 5 ? Lit(DARKWOOD, 1.3) : k is 18 or 19 ? Lit(ENAMELLED, 1.0 + .25 * Math.Cos(w)) : k is 24 or 25 ? Lit(ENAMELLED, 1.15 + .25 * Math.Cos(w)) : k > 31 ? Lit(LENS, k == 34 ? 1.9 + 1.6 * Math.Max(0, Math.Cos(w - .8)) : 1 + .8 * Math.Max(0, Math.Cos(w - .8))) : k is 30 or 31 ? Lit(DARKWOOD, .6) : Lit(CHIMEBRASS, k is 10 or 15 or 22 or 27 ? 1.18 : k is 13 or 8 ? 1.0 : .86)));
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .0300, 0, 0), C(s * .0560, 0, 0) }, Even(2, .0080), CHIMEBRASS, t => .9, 9); m.Stick(new[] { C(.0150, -.0060, -.1050), C(.0300, -.0120, -.1050), C(.0330, -.0130, -.1050) }, new[] { .0040, .0080, .0060 }, CHIMEBRASS, t => 1, 8);
            foreach (double z in new[] { -.0480, .0640 }) m.Stick(new[] { C(0, .0290, z), C(0, .0540, z) }, Even(2, .0036), CHIMEBRASS, t => .85, 6); Posed(m, C(0, .0560, -.0800), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, .0020 }, { .0060, 0 }, { .0070, .0020 }, { .0060, .0140 }, { .0080, .0160 }, { .0080, .1300 }, { .0100, .1320 }, { .0105, .1640 }, { .0090, .1660 }, { .0085, .1600 }, { 0, .1610 } }, 10, (k, w) => k is 0 or > 8 ? LENS : k is 4 or 5 ? Lit(ENAMELLED, 1.2) : CHIMEBRASS));
        }

        // ---- the archery target: a coil of straw on three poles, a painted cloth, a pennant; the line to shoot from, a post with a quiver
        internal static void ButtsTrim(Sculpt m, bool shown)
        {
            double[] g = Toolyard.RINGS; double[][] inks = { WASHED, Lit(LAGOON, 1.55), CORALINK, Lit(BUTTERCUP, 1.08) }; var row = new double[27, 2]; int n = 0; void Row(double r, double y) { row[n, 0] = r; row[n++, 1] = y; } const int N = 36; Row(0, .0040); Row(.1000, .0020); Row(.1900, 0); for (int k = 0; k < 4; k++) { Row(.2060, .0070 + .0215 * k); Row(.2125, .0175 + .0215 * k); } Row(.2060, .0905); Row(.1960, .0950); Row(.1880, .0930); Row(g[0], .0930); for (int k = 0; k < 4; k++) { Row(g[k], .0950 - .0002 * k); Row((g[k] + (k < 3 ? g[k + 1] : 0)) / 2, .0962); if (k < 3) Row(g[k + 1], .0950 - .0002 * k); } Row(0, .0950);
            Posed(m, C(0, Toolyard.BUTT_Y, Toolyard.FACE_Z - .0950), C(0, 0, 1), C(0, 1, 0), q => Turn(q, row, N, (k, w) => { int e = (int)Math.Round(w / (2 * Math.PI) * N) % N; double own = Sculpt.Dice(e, 1011 + k); return k < 15 ? Lit(STRAWGOLD, (k is 3 or 5 or 7 or 9 or 11 ? .55 : .85) + .45 * own) : Lit(inks[Math.Min(3, (k - 15) / 3)], .92 + .12 * own); }));
            for (int k = 0; k < 8; k++) { double w = k * Math.PI / 4 + .2, co = Math.Cos(w), si = Math.Sin(w); var at = new[] { new[] { .1890, .0980 }, new[] { .2090, .0940 }, new[] { .2160, .0480 }, new[] { .2090, .0010 }, new[] { .1880, -.0030 } }; var way = new double[5][]; for (int e = 0; e < 5; e++) way[e] = C(at[e][0] * co, Toolyard.BUTT_Y + at[e][0] * si, Toolyard.FACE_Z - .0950 + at[e][1]); m.Stick(way, Even(5, .0032), WITHYDARK, t => 1.3, 5); }
            for (int k = 0; k < 16; k++) { double w = k * .3927 + .3 * Sculpt.Dice(k, 1013), r = .2080, z = Toolyard.FACE_Z - .0800 + .0650 * Sculpt.Dice(k, 1014); m.Stick(new[] { C(r * Math.Cos(w), Toolyard.BUTT_Y + r * Math.Sin(w), z), C((r + .0200) * Math.Cos(w + .05), Toolyard.BUTT_Y + (r + .0200) * Math.Sin(w + .05), z + .0060 * (Sculpt.Dice(k, 1015) - .5)) }, new[] { .0018, .0006 }, STRAWGOLD, t => 1.2, 3); }
            // three poles lashed together, the bar the straw stands on
            foreach (int s in new[] { -1, 1 }) Timber(m, C(s * .2050, -.0100, -.3550), C(s * .0240, .7400, -.4180), .0150, .0115, 1021 + s, null, .06, 9); Timber(m, C(0, -.0100, -.4950), C(0, .7300, -.4330), .0145, .0115, 1023, null, .06, 9); m.Stick(new[] { C(-.1950, .2000, -.3480), C(-.1930, .2000, -.3480), C(.1930, .2000, -.3480), C(.1950, .2000, -.3480) }, new[] { .0080, .0110, .0110, .0080 }, HONEYWOOD, t => .95, 9);
            foreach (int s in new[] { -1, 1 }) { var at = new double[13][]; for (int k = 0; k <= 12; k++) { double w = k * Math.PI / 3; at[k] = C(s * .1560 + .0170 * Math.Cos(w), .1960 + .0080 * k / 12.0, -.3620 + .0250 * Math.Sin(w)); } m.Stick(at, Even(13, .0030), HEMPEN, t => .9, 5); } { var at = new double[19][]; for (int k = 0; k <= 18; k++) { double w = k * Math.PI / 3; at[k] = C(.0460 * Math.Cos(w), .6780 + .0150 * k / 18.0, -.4230 + .0250 * Math.Sin(w)); } m.Stick(at, Even(19, .0034), HEMPEN, t => .9, 5); }
            // the pennant (it waves: Dooryard.Sway)
            m.Stick(new[] { C(0, .7100, -.4250), C(0, .9000, -.4250) }, Even(2, .0042), HONEYWOOD, t => 1, 7); Orb(m, C(0, .9040, -.4250), .0080, .0080, .0080, y => BUTTERCUP, 8, 5); Sail(m, 8, 3, (s, t) => C(.0040 + PENNANT * s, .8860 - .0320 * (1 - s) + (t - .5) * .0620 * (1 - s) + .0040 * Math.Sin(s * 6), -.4250 + .0070 * Math.Sin(s * 5)), (s, t) => .0008, (s, t, up) => s is > .30 and < .55 ? BUTTERCUP : Lit(LAGOON, 1.5));
            // the line, whitened, between two pegs
            Beam(m, C(0, .0060, .3400), C(.2480, .0062, .0120), Lit(WASHED, .96), 1031, 2); foreach (int s in new[] { -1, 1 }) Posed(m, C(s * .2620, 0, .3400), C(0, 1, 0), C(0, 0, 1), q => Turn(q, new[,] { { .0110, -.0100 }, { .0105, .0350 }, { .0105, .0350 }, { .0125, .0360 }, { .0120, .0460 }, { .0060, .0510 }, { 0, .0520 } }, 9, (k, w) => k < 2 ? Lit(HONEYWOOD, .95) : Lit(LAGOON, 1.5)));
            // the post with its quiver
            Timber(m, C(.3600, -.0100, .4300), C(.3600, .4050, .4300), .0135, .0115, 1033, null, .05, 9); m.Stick(new[] { C(.3600, .3780, .4300), C(.3850, .3830, .4250), C(.4000, .3920, .4230) }, new[] { .0055, .0050, .0044 }, HONEYWOOD, t => 1, 6); m.Stick(new[] { C(.3780, .1450, .4180), C(.3860, .2900, .4180), C(.3930, .3860, .4230), C(.4120, .3000, .4180), C(.4230, .2000, .4180) }, Even(5, .0034), LEATHER, t => 1.4, 5);
            Posed(m, C(.3980, .1000, .4150), C(.02, 1, -.02), C(0, 0, 1), q => { Turn(q, new[,] { { 0, .0020 }, { .0200, 0 }, { .0240, .0050 }, { .0250, .0300 }, { .0262, .0310 }, { .0268, .0420 }, { .0258, .0430 }, { .0285, .1600 }, { .0300, .1610 }, { .0305, .1820 }, { .0290, .1840 }, { .0300, .1980 }, { .0275, .1990 }, { .0260, .1800 }, { 0, .1300 } }, 16, (k, w) => k is 4 or 5 or 8 or 9 ? Lit(LAGOON, 1.45) : k > 12 ? Lit(LEATHER, .45) : Lit(LEATHER, 1.35 + .25 * Math.Sin(w * 2))); for (int k = 0; k < 4; k++) { double w = k * 1.57 + .5; Posed(q, C(.0130 * Math.Cos(w), .1450 + .0080 * k, .0130 * Math.Sin(w)), C(1, 0, .3 * k), C(-.05 * Math.Cos(w), -1, -.05 * Math.Sin(w)), Fletched); } });
            if (!shown) return; double[] About(double[] p) { double c = Math.Cos(.12), s = Math.Sin(.12), x = p[0] * c - p[1] * s, y = p[0] * s + p[1] * c; c = Math.Cos(1.3); s = Math.Sin(1.3); return C(x * c + p[2] * s, y, -x * s + p[2] * c); }
            Posed(m, C(.3000, .2100, .4700), About(C(0, 1, 0)), About(C(0, 0, 1)), q => { Yewbow(q); q.Stick(new[] { C(0, -.1294, .0536), C(0, .1294, .0536) }, Even(2, .0013), WASHED, t => 1, 4); }); Posed(m, C(.0500, .4700, -.2000), C(0, 1, 0), C(0, 0, -1), Fletched);
        }
        const double PENNANT = .1350;
        // the bow: its tips at y ±.129 where the string is tied (z .054), its grip at z .14
        internal static void Yewbow(Sculpt m)
        {
            double[] y = { .1390, .1340, .1294, .1120, .0850, .0500, .0220 }, z = { .0660, .0575, .0536, .0660, .0990, .1290, .1395 }, r = { .0022, .0034, .0044, .0054, .0062, .0068, .0072 }; var at = new double[15][]; var wide = new double[15]; for (int k = 0; k < 7; k++) { at[k] = C(0, -y[k], z[k]); at[14 - k] = C(0, y[k], z[k]); wide[k] = wide[14 - k] = r[k]; } at[7] = C(0, 0, .1410); wide[7] = .0076;
            m.Stick(at, wide, PINEWOOD, t => Math.Abs(t - .5) > .46 ? .45 : .92 + .20 * Math.Abs(Math.Sin(t * 9)), 8); m.Stick(new[] { C(0, -.0240, .1390), C(0, -.0225, .1392), C(0, 0, .1408), C(0, .0225, .1392), C(0, .0240, .1390) }, new[] { .0070, .0098, .0104, .0098, .0070 }, LEATHER, t => 1.5 + .25 * Math.Sin(t * 60), 9); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(0, s * .0270, .1384), C(0, s * .0320, .1370) }, Even(2, .0088), LAGOON, t => 1.5, 8);
        }
        // an arrow along z: its point at z .157, three feathers behind
        internal static void Fletched(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, -.1310), C(0, 0, -.1300), C(0, 0, .1280) }, new[] { .0020, .0032, .0029 }, PINEWOOD, t => 1.05, 6); m.Stick(new[] { C(0, 0, .1240), C(0, 0, .1330), C(0, 0, .1570) }, new[] { .0036, .0062, .0008 }, BURNISH, t => .9 + .4 * t, 6); m.Stick(new[] { C(0, 0, -.0780), C(0, 0, -.0740) }, Even(2, .0040), LAGOON, t => 1.4, 6);
            for (int k = 0; k < 3; k++) { double w = Math.PI / 2 + k * 2 * Math.PI / 3; Sail(m, 4, 2, (s, t) => { double r = .0030 + t * .0110 * Math.Min(1, (1 - s) * 2.2) * (.75 + .25 * s); return C(r * Math.Cos(w), r * Math.Sin(w), -.1270 + .0470 * s - .0060 * t * (1 - s)); }, (s, t) => .0006, (s, t, up) => Lit(k == 0 ? BUTTERCUP : LAGOON, (k == 0 ? 1 : 1.5) * (.85 + .2 * t))); }
        }
    }
}
