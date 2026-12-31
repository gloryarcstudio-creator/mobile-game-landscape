// Step U1197 (Core/Rooms, Core/Loomfolk): a look into the weaver's house. On the right the loom of the yards (Core/Distaff), before it on the left the spinning wheel, at the left wall the shelf with the rolled runners, in the light of the
// window the swift from which a child winds balls. What moves is shaped by itself: the rows of the cloth, the rolls, the balls, the skein, the beater, the shuttle, the wheel. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string WEAVERY = "bld_weaver"; public const double WOOLYARD = .12, OUTLOOM = .15;      // what stands before the house farther away than this stays; the loom under the open sky goes, for it is seen within
        // the loom: its middle, its size, which way it is turned (whoever weaves looks to the right); the wheel; the shelf; the swift, the stool of whoever winds; the basket for the balls; the cat's basket; where a ball is rolled over the floor
        public const double LOOMSIZE = .62, LOOMTURN = -Math.PI / 2, WHEELSIZE = .70, WHEELTURN = .16, SWIFTR = .066, SWIFTY = .205, SHELFU = .046, SHELFW = .124;
        public static readonly double[] LOOMAT = { .262, -.170 }, WHEELAT = { -.372, -.030 }, RUGSHELF = { -.456, .205 }, SWIFTAT = { .425, .130 }, WINDAT = { .285, .150 }, CLEWBASKET = { .140, .112 }, WOOLCAT = { .436, .062, .290 }, ROLLFROM = { .215, .325 }, ROLLTO = { -.055, .318 };
        internal static readonly double[] SHELVES = { .110, .215, .320 }; public const int SHELVED = 6, BASKETS = 5, RUGROWS = 9; public const double CLEWR = .0215;
        // the loom, the wheel, the shelf: what can be touched
        public static readonly double[][] LOOMSIGHTS = { new[] { LOOMAT[0] - .02, .300, LOOMAT[1] }, new[] { WHEELAT[0] + .03, .240, WHEELAT[1] }, new[] { RUGSHELF[0], .240, RUGSHELF[1] } };
        // the house as it was found, for the tests
        static Plan Loomhouse() { var p = new Plan { Model = WEAVERY, Weaves = true, Floor = .100, U0 = -.800, U1 = .300, W0 = -.625, W1 = .225, Door = BREADDOOR }; p.Windows.Add(new[] { 2, .20, .360, .090, .090 }); Lay(p); return p; }
        // a point of the loom and of the wheel (in their own frames) in the room
        public static double[] Loomspot(double x, double y, double z) => new[] { LOOMAT[0] - z * LOOMSIZE, y * LOOMSIZE, LOOMAT[1] + x * LOOMSIZE };
        public static double[] Wheelspot(double x, double y, double z) { double c = Math.Cos(WHEELTURN), s = Math.Sin(WHEELTURN); return new[] { WHEELAT[0] + (x * c + z * s) * WHEELSIZE, y * WHEELSIZE, WHEELAT[1] + (z * c - x * s) * WHEELSIZE }; }
        // where a roll lies on the shelf, a ball in the basket
        public static double[] Rugslot(int k) => new[] { RUGSHELF[0] + (k % 2 == 0 ? .021 : -.022), SHELVES[k / 2] + .0055 + .0205, RUGSHELF[1] };
        public static double[] Clewslot(int k) => new[] { CLEWBASKET[0] + (k == 4 ? .002 : k % 2 == 0 ? .021 : -.021), k == 4 ? .078 : .054, CLEWBASKET[1] + (k == 4 ? 0 : k < 2 ? .020 : -.020) };
    }

    public static partial class Herds
    {
        // which colour of the runner each row has
        public static readonly int[] WEFT = { 0, 1, 2, 1, 0, 1, 2, 1, 0 };
        static void Dyed(Sculpt m, Action<Sculpt> draw, double[] c) { int from = m.Count; draw(m); for (int k = from * 3; k < m.Col.Count; k += 3) for (int i = 0; i < 3; i++) m.Col[k + i] *= c[i]; }
        public static void Rugrow(Sculpt m, int rug, int dye) => Dyed(m, Loomstrip, Evening.Lin(RUGS[rug][dye]));
        public static void Rugroll(Sculpt m, int rug) => Loomroll(m, rug);
        public static void Loomswing(Sculpt m) => Loombeater(m);
        public static void Loomboat(Sculpt m) => Loomshuttle(m);
        public static void Wheelspin(Sculpt m) => Spinwheel(m);
        public static void Wheelyarn(Sculpt m) => Dyed(m, Spinyarn, CARDED);
        public static void Yarnline(Sculpt m) => Spinthread(m);
        public static double[] Woolhue(int dye) => Evening.Lin(RUGS[dye][0]);
        public static void Woolclew(Sculpt m, int dye) => Clew(m, C(0, 0, 0), Rooms.CLEWR, Woolhue(dye), 700 + dye);
        // a skein laid round the swift, about its middle; the swift itself: eight arms that open like an umbrella
        public static void Skeinring(Sculpt m, int dye) { var c = Woolhue(dye); for (int k = 0; k < 7; k++) { double r = Rooms.SWIFTR + .0045 * Math.Cos(k * 2.4), y = .0110 * Math.Sin(k * 2.4); m.Stick(Ring(r, r, y, 24), Even(25, .0062), c, t => .84 + .10 * (k % 4), 5); } }
        public static void Swifttop(Sculpt m)
        {
            Turn(m, new[,] { { .0080, -.0560 }, { .0110, -.0500 }, { .0080, -.0440 }, { .0060, .0360 }, { .0110, .0420 }, { .0110, .0500 }, { .0050, .0560 }, { .0080, .0640 }, { 0, .0700 } }, 12, (k, w) => Lit(k is 4 or 5 ? ROOMROSE : HONEYWOOD, 1.05)); const int N = 8; double R = Rooms.SWIFTR - .0030;
            for (int k = 0; k < N; k++) { double a = 2 * Math.PI * k / N; double[] At(double r, double y, double b = 0) => C(r * Math.Cos(a) - b * Math.Sin(a), y, r * Math.Sin(a) + b * Math.Cos(a)); m.Stick(new[] { At(.0080, -.0480, .003), At(R, .0150, .003) }, Even(2, .0027), Lit(HONEYWOOD, 1.1), t => 1, 5); m.Stick(new[] { At(.0080, .0440, -.003), At(R, -.0150, -.003) }, Even(2, .0027), Lit(HONEYWOOD, .95), t => 1, 5); m.Stick(new[] { At(R, -.0190), At(R, .0190) }, Even(2, .0030), Lit(OAKEN, 1.3), t => 1, 5); }
        }

        static void Loomthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 6200; Ornaments.Put(m, q => LoomTrim(q, false, false), C(Rooms.LOOMAT[0], 0, Rooms.LOOMAT[1]), Rooms.LOOMSIZE, Rooms.LOOMTURN); Ornaments.Put(m, q => SpinnerTrim(q, false, false), C(Rooms.WHEELAT[0], 0, Rooms.WHEELAT[1]), Rooms.WHEELSIZE, Rooms.WHEELTURN);
            Rugrack(m, seed + 20); double x = Rooms.SWIFTAT[0], z = Rooms.SWIFTAT[1]; foreach (int k in new[] { 0, 1, 2, 3 }) { double a = Math.PI * (.25 + k / 2.0); m.Stick(new[] { C(x + .0520 * Math.Cos(a), 0, z + .0520 * Math.Sin(a)), C(x + .0360 * Math.Cos(a), .0140, z + .0360 * Math.Sin(a)), C(x, .0260, z) }, new[] { .0070, .0066, .0080 }, Lit(OAKEN, 1.2), t => 1, 7); }
            Turn(m, new[,] { { .0100, .0180 }, { .0110, .0300 }, { .0070, .0400 }, { .0110, .0620 }, { .0115, .0900 }, { .0070, .1060 }, { .0100, .1160 }, { .0060, .1240 }, { .0060, .1560 }, { 0, .1560 } }, 12, (k, w) => Lit(OAKEN, 1.25), C(x, 0, z)); Barstool(m, Rooms.WINDAT[0], Rooms.WINDAT[1], seed + 40);
            Ornaments.Put(m, q => Basket(q, Bowed(.0425, .0550, 0, .056), 5, 14, WITHY, WITHYDARK, .0046, 0, 0, 0, seed + 41), C(Rooms.CLEWBASKET[0], .001, Rooms.CLEWBASKET[1]), 1);
            // the cat's basket is full of carded wool
            Ornaments.Put(m, q => { Basket(q, Bowed(.0600, .0760, 0, .054), 4, 18, C(.56, .315, .105), WITHYDARK, .0056, 0, 0, 0, seed + 42); for (int k = 0; k < 15; k++) { double r = k < 6 ? .030 : .053, w = k * (k < 6 ? 1.047 : .698); Orb(q, C(r * Math.Cos(w), .0400 + .004 * Sculpt.Dice(k, seed), r * Math.Sin(w)), .0220, .0180, .0220, t => Lit(CARDED, .90 + .14 * Sculpt.Dice(k, seed + 1)), 9, 6); } }, C(Rooms.WOOLCAT[0], .001, Rooms.WOOLCAT[2]), 1);
            // a woven rug in the middle, the mat at the door, the lamp on its bracket is on the wall
            Runner(m, .075, .240, .165, .070, 1); Doormat(m, C(p.Door, .0005, p.B - .062), .085, .042, p.Seed);
        }
        // a runner on the floor, long along u, in the stripes of the rugs, with fringes
        static void Runner(Sculpt m, double u, double w, double hu, double hw, int rug)
        {
            const int N = 22; int[] band = { 0, 0, 1, 2, 1, 0, 1, 1, 2, 2, 1 }; for (int k = 0; k < N; k++) { double x0 = u - hu + 2 * hu * k / N, x1 = u - hu + 2 * hu * (k + 1) / N; var c = Evening.Lin(RUGS[rug][band[Math.Min(k, N - 1 - k)]]); int f = m.Count, first = m.Tri.Count; for (int r = 0; r <= 10; r++) foreach (double x in new[] { x0, x1 }) m.Corner(C(x, .0042 + .0008 * Math.Sin(r * 1.9 + k), w - hw + 2 * hw * r / 10), C(0, 1, 0), Lit(c, .88 + .16 * ((r + k) % 2))); for (int r = 0; r < 10; r++) { int a = f + r * 2; m.Lay(a, a + 1, a + 2); m.Lay(a + 1, a + 3, a + 2); } m.Settle(first); }
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(u, .0020, w + e * hw), C(hu, .0022, .0016), Lit(Evening.Lin(RUGS[rug][0]), .8), 6301 + e, 1, .1); for (int k = 0; k < 15; k++) { double z = w - hw + hw * 2 * (k + .5) / 15; m.Stick(new[] { C(u + e * hu, .0036, z), C(u + e * (hu + .012), .0026, z + .0012 * Math.Sin(k * 2.1)), C(u + e * (hu + .021), .0018, z + .0030 * Math.Sin(k * 1.7)) }, new[] { .0024, .0020, .0014 }, WASHED, t => 1, 4); } }
        }
        // the shelf for the rolled runners at the left wall; above them cones of yarn, below baskets with wool
        static void Rugrack(Sculpt m, int seed)
        {
            double u = Rooms.RUGSHELF[0], w = Rooms.RUGSHELF[1]; const double HU = Rooms.SHELFU, HW = Rooms.SHELFW, HIGH = .425; foreach (int e in new[] { -1, 1 }) { foreach (int s in new[] { -1, 1 }) Beam(m, C(u + s * (HU - .006), HIGH / 2, w + e * HW), C(.0060, HIGH / 2, .0068), Lit(OAKEN, 1.25), seed + 2 + e, 2, .35); for (int k = 0; k < 4; k++) Beam(m, C(u, .026 + .1055 * k, w + e * HW), C(HU - .008, .0060, .0048), Lit(OAKEN, 1.05), seed + 6 + k, 1, .3); }
            for (int k = 0; k < 4; k++) { double y = k < 3 ? Rooms.SHELVES[k] : HIGH + .002; Beam(m, C(u, y, w), C(HU, .0055, HW + (k == 3 ? .014 : -.006)), Lit(HONEYWOOD, 1.0 + .08 * (k % 2)), seed + 12 + k, 2, .35); if (k < 3) m.Stick(new[] { C(u + HU - .003, y + .010, w - HW), C(u + HU - .003, y + .010, w + HW) }, Even(2, .0026), Lit(OAKEN, 1.3), t => 1, 6); }
            Beam(m, C(u, .030, w), C(HU - .004, .0050, HW - .006), Lit(HONEYWOOD, .9), seed + 17, 2, .35); foreach (int e in new[] { -1, 1 }) Woolbasket(m, u, w + e * .058, .62, seed + 30 + e);
            for (int k = 0; k < 6; k++) { var c = k % 5 == 4 ? CARDED : Woolhue(k % 5); double du = k % 2 == 0 ? .016 : -.018, dw = -.112 + .042 * k; Turn(m, new[,] { { 0, 0 }, { .0170, 0 }, { .0180, .0030 }, { .0168, .0090 }, { .0174, .0100 }, { .0140, .0260 }, { .0146, .0270 }, { .0110, .0430 }, { .0060, .0500 }, { .0060, .0500 }, { .0044, .0500 }, { .0044, .0600 }, { 0, .0600 } }, 14, (r, a) => r > 8 ? Lit(HONEYWOOD, 1.2) : Lit(c, .88 + .20 * (r % 2)), C(u + du, HIGH + .0078, w + dw)); }
        }

        // on the wall behind the loom skeins of dyed wool on a rod and a finished runner; on the left a tapestry of the island; the lamp on its bracket between the wheel and the loom
        static void Loomhangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 6500 + side * 30; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d);
            if (side == 3)
            {
                Skeinrod(m, p, 3, .020, .440, .575, 9, seed); Wallbeam(m, p, 3, -.130, .300, .036, .036, .0055, .0340, Lit(OAKEN, 1.35), seed + 20); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 3, -.130 + e * .020, .282, .016, .0050, .0150, .0150, Lit(OAKEN, 1.1), seed + 21); Oillamp(m, W(-.130, .3055, .038)); return;
            }
            if (side == 1)
            {
                // the tapestry: hills, a sun, a boat on the sea, woven in cells
                double[] sky = Lit(LAGOON, 1.9), sea = Lit(LAGOON, 1.1), sun = ROOMOCHRE, sail = SHEETED, hill = C(.170, .330, .120), sand = C(.720, .540, .280); const double S = -.180, Y = .420, HS = .130, HY = .088;
                Wallpiece(m, p, 1, S - HS, S + HS, Y - HY, Y + HY, .0050, (s, y) => { double a = (s - S) / HS, b = (y - Y) / HY; if (Math.Abs(a) > .92 || Math.Abs(b) > .90) return Math.Floor((a + b) * 9) % 2 == 0 ? ROOMROSE : sail; double d = Math.Pow((a - .42) * HS, 2) + Math.Pow((b - .30) * HY, 2); if (d < .00042) return sun; if (Math.Abs(a + .40) < .20 * (1 - (b + .20) / .75) && b > -.20 && b < .55) return a + .40 > .02 ? sail : ROOMROSE; if (Math.Abs(a + .38) < .27 - .20 * (-.24 - b) && b <= -.24 && b > -.42) return OAKEN; if (b < -.62 + .10 * Math.Sin(a * 5)) return sand; if (b < -.28) return Lit(sea, .85 + .3 * (Math.Floor((a * 6 + b * 13)) % 2 == 0 ? 1 : 0)); return b < -.12 + .34 * Math.Max(0, Math.Cos((a - .55) * 2.6)) ? hill : sky; }, .0058);
                Wallbeam(m, p, 1, S, Y + HY + .006, .010, HS + .020, .0056, .0056, Lit(OAKEN, 1.4), seed); foreach (int e in new[] { -1, 1 }) Orb(m, W(S + e * (HS + .022), Y + HY + .006, .010), .0080, .0080, .0080, t => ROOMOCHRE, 10, 7); for (int k = 0; k < 21; k++) { double s = S - HS + 2 * HS * (k + .5) / 21; m.Stick(new[] { W(s, Y - HY, .0050), W(s + .001 * Math.Sin(k * 2.3), Y - HY - .020, .0060) }, new[] { .0024, .0014 }, sail, t => 1, 4); } return;
            }
            if (side == 0) Skeinrod(m, p, 0, .120, .380, .480, 5, seed);
        }
        // skeins over a rod between two hooks
        static void Skeinrod(Sculpt m, Rooms.Plan p, int side, double s0, double s1, double y, int n, int seed)
        {
            double[] W(double s, double h, double d) => Onwall(p, side, s, h, d);
            m.Stick(new[] { W(s0 - .018, y, .020), W(s1 + .018, y, .020) }, Even(2, .0046), Lit(OAKEN, 1.4), t => 1, 7); foreach (double s in new[] { s0 - .012, s1 + .012 }) m.Stick(new[] { W(s, y + .004, 0), W(s, y - .004, .020), W(s, y + .010, .028) }, Even(3, .0036), Lit(WROUGHT, 1.8), t => 1, 5);
            for (int k = 0; k < n; k++) { double s = s0 + (s1 - s0) * (k + .5) / n, long1 = .092 + .024 * Sculpt.Dice(k, seed), wide = .0120; var c = k % 5 == 4 ? CARDED : Lit(Woolhue(k % 5), .95 + .1 * Sculpt.Dice(k, seed + 1)); foreach (int e in new[] { -1, 0, 1 }) m.Stick(new[] { W(s + e * wide * .55, y + .0075, .0200), W(s + e * wide * .70, y - .010, .0265), W(s + e * wide, y - long1 * .55, .0190), W(s + e * wide * .70, y - long1, .0150), W(s + e * wide * .30, y - long1 - .010, .0125) }, new[] { .0052, .0062, .0072, .0066, .0040 }, c, t => .84 + .14 * (e + 1) + .08 * Math.Sin(t * 14), 6); Dab(m, W(s, y - .016, .0330), Inward(side), .0064, SHEETED); }
        }
    }
}
