// Step U991: those who are at the settlement but are none of its residents: the travellers at the inn (Core/Inn), the accordion player at the people's hall (Core/NHall), the rowers (Core/Rowing). On the page
// they are a capsule or a barrel with a ball for a head and boards for arms. Here they are people like the residents (Runtime/Figures): who they look like, where their hands are, and the things they have:
// a felt hat, a pack with a rolled blanket, a mug, a fiddle with its bow, an accordion.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Strangers
    {
        // the travellers, one for each of Inn.COL: man, man, woman, woman, man, woman; who wears the felt hat
        public static readonly bool[] FELT = { true, true, false, false, true, true };
        static readonly (int hair, int tint, int skin, int garb)[] GUESTS = { (0, 0x6b4a34, 0xf0c9a0, 1), (FigureShape.BEARD, 0x4a2e1c, 0xe3b184, 3), (FigureShape.BUN, 0xa8481f, 0xf6d6b4, 5), (FigureShape.KERCHIEF, 0xf4ecdc, 0xf0c9a0, FigureShape.SARAFAN), (FigureShape.BEARD, 0xc9c6c0, 0xf0c9a0, 0), (FigureShape.PLAITS, 0xd8ae5c, 0xf6d6b4, 4) };
        public static readonly bool[] FEMALE = { false, false, true, true, false, true };
        public static Figure.Look Guest(int k) { var g = GUESTS[k % GUESTS.Length]; return Figure.Dressed(g.hair, g.tint, g.skin, g.garb, k * 2 + 1); }
        // clothes a little brighter than the page's, which were nearly grey
        public static readonly int[] CLOTH = { 0x5f7f9c, 0xa8683a, 0x5a8a56, 0xb84a42, 0x7d68a8, 0x3f74a0 };

        public static readonly Figure.Look Player = Figure.Dressed(FigureShape.CAP, 0x2f3d57, 0xf0c9a0, FigureShape.BRACES, 0); public const int PLAYER_CLOTH = 0xd2503a;
        static readonly (int hair, int tint, int garb, int cloth)[] ROWERS = { (FigureShape.HAT, 0xe0c070, 1, 0xe6b83c), (FigureShape.CAP, 0x2f3d57, 3, 0x4f86c4), (FigureShape.KERCHIEF, 0xc9483a, 5, 0xe9dfc8) };
        public static Figure.Look Rower(int k) { var r = ROWERS[k]; return Figure.Dressed(r.hair, r.tint, 0xf0c9a0, r.garb, k + 3); }
        public static int RowerCloth(int k) => ROWERS[k].cloth;

        // ---- places on the one who has them, from the feet, they look along z
        // the pack on the back; once its owner sits (sy: 0..1) it stands on the ground behind the bench, `down` below the feet of who sits
        public static double[] Pack(double sy, double down) { double k = sy * sy * (3 - 2 * sy); return new[] { .02 * k, -(down + PACK_FOOT) * k, -.115 * k }; }
        public const double PACK_FOOT = .135;

        // a mug: on the table, and now and then at the lips
        public static readonly Grips.At TABLE = new Grips.At(-.055, .236, .180), LIPS = new Grips.At(-.028, .312, .108), REST = new Grips.At(.060, .232, .165);
        public static Grips.At Mug(double t, double own, out double tilt)
        {
            double q = (t + own * 3.7) % 9, k = Ease(5.6, 6.4, q) * (1 - Ease(7.8, 8.6, q)); tilt = -1.05 * Ease(6.2, 6.7, q) * (1 - Ease(7.5, 7.9, q)); return new Grips.At(TABLE.X + (LIPS.X - TABLE.X) * k, TABLE.Y + (LIPS.Y - TABLE.Y) * k, TABLE.Z + (LIPS.Z - TABLE.Z) * k);
        }

        // the fiddle: where it lies at the chin, where its neck points; the left hand at its neck; the bow over the strings and the right hand at its frog
        public static readonly double[] CHIN = { .026, .300, .066 }, NECK = Unit(.52, .10, .85), BOW = Unit(.80, .22, -.52); public const double STRINGS = .070, FRET = .108, BRIDGE = .020;
        public static Grips.At Fingers => new Grips.At(CHIN[0] + NECK[0] * FRET, CHIN[1] + NECK[1] * FRET - .006, CHIN[2] + NECK[2] * FRET);
        public static Grips.At Frog(double t) { double u = .098 + .042 * Math.Sin(t * 5.2) + .010 * Math.Sin(t * 2.1); return new Grips.At(CHIN[0] + NECK[0] * STRINGS - BOW[0] * u, CHIN[1] + NECK[1] * STRINGS + BRIDGE - BOW[1] * u, CHIN[2] + NECK[2] * STRINGS - BOW[2] * u); }

        // the accordion before the chest; wide: how far its bellows are open (NHall.Bellows); its ends and a hand at each
        public const double SEAT = -.022, FOLDS = .050, END = .016; public static readonly double[] CHEST = { 0, .168, .132 };
        public static double EndX(double wide) => FOLDS * wide + END;
        public static Grips.At Squeezes(double wide, int side) => new Grips.At(side * (EndX(wide) + END + .004), CHEST[1] + .006, CHEST[2] + .004);

        // a rower: how large, where on the thwart (it looks to the stern: the boat's −z), how high the oars turn on the gunwale, where the hand is on an oar
        public const double ROWER = .78, THWART = .160, AFT = -.030, LOCK = .182, GRIP = -.112;

        static double Ease(double a, double b, double x) { x = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return x * x * (3 - 2 * x); }
        static double[] Unit(double x, double y, double z) { double l = Math.Sqrt(x * x + y * y + z * z); return new[] { x / l, y / l, z / l }; }
        public static readonly string[] MADE = { "own_trv_hat", "own_trv_pack", "own_trv_mug", "own_trv_fiddle", "own_trv_bow", "own_acc_bel", "own_acc_end" };
    }

    public static partial class Herds
    {
        static readonly double[] FELTED = { .155, .095, .055 }, CANVASED = { .330, .350, .160 }, VARNISH = { .430, .140, .035 }, EBONY = { .022, .016, .014 }, LACQUER = { .520, .040, .030 };

        static void TravelHat(Sculpt m)
        {
// a soft crown with the crease a hand makes in it
            const double Y = .4280, R = .0790; int from = m.Count, first = m.Tri.Count; double Glow(double w) => 1 + .45 * Math.Pow(Math.Max(0, Math.Cos(w - .8)), 8);
            Turn(m, new[,] { { R * .90, Y + .0040 }, { R * 1.05, Y - .0010 }, { .1020, Y - .0010 }, { .1150, Y + .0030 }, { .1190, Y + .0090 }, { .1150, Y + .0110 }, { .1020, Y + .0060 }, { R * 1.06, Y + .0060 }, { R * 1.01, Y + .0100 }, { .0770, Y + .0330 }, { .0745, Y + .0500 }, { .0690, Y + .0610 }, { .0560, Y + .0690 }, { .0420, Y + .0720 }, { .0280, Y + .0730 }, { .0140, Y + .0730 }, { 0, Y + .0730 } }, 28, (k, w) => Lit(FELTED, (k == 4 ? 1.7 : k < 3 ? .7 : 1) * Glow(w)));
            for (int k = from; k < m.Count; k++) { double y = m.Pos[k * 3 + 1] - Y, x = m.Pos[k * 3], z = m.Pos[k * 3 + 2]; if (y > .040) m.Pos[k * 3 + 1] -= .0170 * Math.Exp(-x * x / .00042) * Math.Min(1, (y - .040) / .025) * (1 + 3 * Math.Max(0, z)); } m.Light(from, first);
            Turn(m, new[,] { { R * .99, Y + .0070 }, { R * 1.035, Y + .0080 }, { R * 1.03, Y + .0230 }, { R * .97, Y + .0240 } }, 28, (k, w) => Lit(C(.52, .20, .055), Glow(w)));
            Posed(m, C(.0780, .4480, .0080), C(.25, 1, -.45), C(1, 0, 0), q => Plate(q, 3, 8, (s, t) => C((s - .5) * .0190 * Math.Sin(Math.PI * Math.Min(1, .12 + t * .92)), .0720 * t, -.0120 * t * t), (s, t) => .0009, (s, t, up) => Lit(C(.86, .82, .70), (t > .72 ? .45 : 1) * (Math.Abs(s - .5) < .2 ? .75 : 1))));
        }
        // a canvas pack with a leather flap, a rolled blanket over it, straps round the shoulders. Its foot is Strangers.PACK_FOOT over the feet
        static void TravelPack(Sculpt m)
        {
            const double Y = Strangers.PACK_FOOT; Orb(m, C(0, Y + .0720, -.1080), .0640, .0740, .0400, y => Lit(CANVASED, .85 + .22 * (y + 1)), 16, 10); Orb(m, C(0, Y + .0340, -.1420), .0400, .0310, .0180, y => Lit(CANVASED, .95 + .2 * (y + 1)), 12, 7);
            Plate(m, 8, 7, (s, t) => { double a = (s * 2 - 1) * (.96 - .15 * t), y = Y + .1440 - .0820 * t * t, z = -.0900 - .0610 * Math.Sin(Math.PI / 2 * Math.Min(1, t * 1.15)); return C(.0600 * Math.Sin(a * 1.1), y - .0120 * a * a, z + .0200 * a * a); }, (s, t) => .0026, (s, t, up) => Lit(LEATHER, up < 0 ? .8 : s < .05 || s > .95 || t > .93 ? 2.3 : 1.7));
            foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(.0230 * e, Y + .0800, -.1500), C(.0230 * e, Y + .0560, -.1600), C(.0230 * e, Y + .0360, -.1620) }, Even(3, .0042), LEATHER, t => 2.4, 4); Orb(m, C(.0230 * e, Y + .0530, -.1640), .0050, .0050, .0030, y => BRASSY, 7, 4); m.Stick(new[] { C(.0420 * e, Y + .1300, -.0860), C(.0500 * e, Y + .1660, -.0300), C(.0530 * e, Y + .1500, .0420), C(.0600 * e, Y + .0980, .0640), C(.0740 * e, Y + .0520, .0300), C(.0560 * e, Y + .0300, -.0800) }, Even(6, .0062), LEATHER, t => 1.8, 5); }
            Posed(m, C(-.0860, Y + .1580, -.1040), C(1, 0, 0), C(0, 0, 1), q => { double[] wool = C(.62, .11, .075), pale = C(.86, .76, .54); Turn(q, new[,] { { 0, .0020 }, { .0120, 0 }, { .0240, .0020 }, { .0270, .0080 }, { .0270, .0280 }, { .0270, .0300 }, { .0270, .0400 }, { .0270, .0420 }, { .0275, .1300 }, { .0270, .1320 }, { .0270, .1420 }, { .0270, .1440 }, { .0270, .1640 }, { .0240, .1700 }, { .0120, .1720 }, { 0, .1700 } }, 14, (k, w) => k < 2 || k > 13 ? Lit(wool, .6) : k > 4 && k < 7 || k > 8 && k < 11 ? pale : wool); foreach (double y in new[] { .0520, .1200 }) Turn(q, new[,] { { .0272, y }, { .0294, y + .0030 }, { .0294, y + .0080 }, { .0272, y + .0110 } }, 12, (k, w) => Lit(LEATHER, 1.6)); });
        }
        static void TravelMug(Sculpt m)
        {
            Turn(m, new[,] { { 0, 0 }, { .0190, 0 }, { .0205, .0030 }, { .0190, .0200 }, { .0195, .0400 }, { .0195, .0400 }, { .0165, .0400 }, { .0160, .0330 }, { 0, .0330 } }, 14, (k, w) => k > 6 ? C(.90, .82, .60) : Lit(C(.46, .25, .095), k == 1 || k == 5 ? 1.3 : .92 + .16 * Sculpt.Dice((int)Math.Round(w * 2.2), 10021))); foreach (double y in new[] { .0080, .0300 }) Turn(m, new[,] { { .0190, y }, { .0212, y + .0010 }, { .0212, y + .0040 }, { .0190, y + .0050 } }, 14, (k, w) => Lit(WROUGHT, 1.8));
            m.Stick(new[] { C(-.0180, .0340, 0), C(-.0330, .0330, 0), C(-.0340, .0120, 0), C(-.0180, .0080, 0) }, Even(4, .0040), C(.46, .25, .095), t => 1.1, 6);
        }

        // a fiddle: its tail at the origin, the neck along z, the strings up
        static void TravelFiddle(Sculpt m)
        {
            double Side(double z) { double t = z / .0880; return .0275 * Math.Sqrt(Math.Max(0, Math.Sin(Math.PI * Math.Min(1, .04 + t * .92)))) * (1 - .30 * Math.Exp(-Math.Pow((t - .56) / .10, 2))) * (1.08 - .22 * Math.Max(0, t - .5) * 2); }
            foreach (int e in new[] { -1, 1 }) Plate(m, 8, 16, (s, t) => C((s * 2 - 1) * Side(.0880 * t), e * (.0060 + .0030 * (1 - Math.Pow(s * 2 - 1, 2))), .0880 * t), (s, t) => .0008, (s, t, up) => Lit(VARNISH, (e > 0 ? 1.35 : .9) * (Math.Abs(s * 2 - 1) > .8 ? .62 : 1.0 + .12 * Math.Sin(s * 40))));
            for (int e = -1; e < 2; e += 2) { var rib = new List<double[]>(); for (int k = 0; k <= 16; k++) rib.Add(C(e * Side(.0880 * k / 16) * .97, 0, .0880 * k / 16)); m.Stick(rib, Even(17, .0064), VARNISH, t => .72, 6); m.Stick(new[] { C(.0120 * e, .0098, .0320), C(.0100 * e, .0100, .0420), C(.0130 * e, .0098, .0520) }, Even(3, .0012), EBONY, t => 1, 4); }
            m.Stick(new[] { C(0, .0090, .0600), C(0, .0110, .1000), C(0, .0100, .1420) }, new[] { .0056, .0046, .0042 }, EBONY, t => 1.3, 6); m.Stick(new[] { C(0, .0030, .0840), C(0, .0050, .1000), C(0, .0070, .1420) }, new[] { .0070, .0052, .0050 }, VARNISH, t => 1, 7); m.Stick(new[] { C(0, .0070, .1420), C(0, .0040, .1570), C(0, .0090, .1650), C(0, .0130, .1600), C(0, .0100, .1550) }, new[] { .0058, .0052, .0046, .0038, .0022 }, VARNISH, t => .95, 7);
            for (int k = 0; k < 4; k++) { double x = (k - 1.5) * .0024; m.Stick(new[] { C(x * 1.2, .0105, .0080), C(x * 1.5, .0190, .0420), C(x, .0145, .1420) }, Even(3, .0005), C(.86, .86, .84), t => 1, 3); int s = k % 2 * 2 - 1; m.Stick(new[] { C(0, .0070, .1470 + .0030 * k), C(.0130 * s, .0075, .1470 + .0030 * k) }, new[] { .0014, .0026 }, EBONY, t => 1.6, 5); }
            Beam(m, C(0, .0140, .0420), C(.0090, .0045, .0010), C(.72, .50, .24), 10031, 1); Beam(m, C(0, .0100, .0130), C(.0050, .0012, .0110), EBONY, 10033, 1); Orb(m, C(-.0150, .0105, .0080), .0100, .0030, .0080, y => EBONY, 8, 5);
        }
        // its bow: the frog at the origin, the tip along z, the hair under the stick
        static void TravelBow(Sculpt m)
        {
            m.Stick(new[] { C(0, .0060, -.0080), C(0, .0052, .0600), C(0, .0046, .1300), C(0, .0066, .1900), C(0, .0010, .1970) }, new[] { .0030, .0026, .0022, .0020, .0016 }, C(.36, .115, .035), t => 1.1, 6); Plate(m, 2, 6, (s, t) => C((s - .5) * .0050, -.0004, .0060 + .1880 * t), (s, t) => .0004, (s, t, up) => C(.92, .89, .80)); Beam(m, C(0, .0024, .0080), C(.0026, .0034, .0080), EBONY, 10037, 1); Orb(m, C(0, .0060, -.0090), .0034, .0034, .0030, y => BRASSY, 6, 4);
        }

        // the long table before the inn: the mugs with a handle and a head of foam, a clay jug, a loaf, a plate with cheese (on the page a pipe for each, a cone, a ball and a disc)
        internal static bool InnTable(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Lo[1], z = q.Mid(2); if (z < .8 || z > 1.2 || y > .36) return false;
            if (q.Faces == 24 && Math.Abs(q.Half(1) - .035) < .004) { Sized(m, C(x, y, z), 1.25, x * 7 + 1.2, 0, TravelMug); return true; }
            if (q.Faces == 80 && Math.Abs(q.Half(0) - .055) < .006) { Wares.Loaf(m, q); return true; }
            if (q.Faces == 32 && Math.Abs(q.Half(1) - .060) < .006) { Sized(m, C(x, y, z), 1, 2.2, 0, Jug); return true; }
            if (q.Faces == 40 && q.Half(1) < .008) { Sized(m, C(x, y, z), 1, .5, 0, CheesePlate); return true; }
            return false;
        }
        static void Jug(Sculpt m)
        {
            double[] clay = C(.56, .235, .085), glaze = C(.86, .74, .50), blue = C(.07, .20, .42);
            Turn(m, new[,] { { 0, 0 }, { .0300, 0 }, { .0330, .0040 }, { .0430, .0260 }, { .0465, .0440 }, { .0462, .0500 }, { .0458, .0540 }, { .0420, .0700 }, { .0310, .0890 }, { .0260, .1000 }, { .0270, .1120 }, { .0315, .1220 }, { .0285, .1225 }, { .0230, .1120 }, { 0, .1080 } }, 20, (k, w) => k >= 13 ? C(.20, .055, .03) : k < 4 ? clay : k == 5 || k == 6 ? blue : glaze, (k, w) => k > 9 && k < 13 ? 1 + .34 * Math.Pow(Math.Max(0, Math.Cos(w)), 6) : 1);
            m.Stick(new[] { C(-.0270, .1140, 0), C(-.0520, .1120, 0), C(-.0640, .0880, 0), C(-.0560, .0600, 0), C(-.0430, .0520, 0) }, new[] { .0060, .0064, .0062, .0058, .0050 }, glaze, t => 1, 7); for (int k = 0; k < 9; k++) { double a = 2 * Math.PI * k / 9; Orb(m, C(Math.Cos(a) * .0415, .0720, Math.Sin(a) * .0415), .0038, .0038, .0038, h => blue, 6, 4); }
        }
        static void CheesePlate(Sculpt m)
        {
            double[] white = C(.90, .88, .82), rind = C(.80, .30, .05), cheese = C(.95, .69, .20); Turn(m, new[,] { { 0, .0010 }, { .0420, .0010 }, { .0560, .0050 }, { .0700, .0110 }, { .0700, .0130 }, { .0560, .0080 }, { .0420, .0050 }, { 0, .0050 } }, 24, (k, w) => k == 3 || k == 4 ? C(.09, .24, .46) : white);
            // a wedge of cheese with its rind, a slice cut off, an apple
            foreach (var (from, wide, r, y, off) in new[] { (.2, 1.05, .0440, .0230, .0), (1.42, .22, .0440, .0200, .0060) })
            {
                double[] At(double a, double d, double h) => C(-.0140 + Math.Cos(a) * (d + off), .0050 + h, -.0060 + Math.Sin(a) * (d + off)); void Four(double[] a, double[] b, double[] c, double[] d, double[] col, double light) { var n = Sculpt.Unit(Rounding.Cross(Sculpt.Less(c, a), Sculpt.Less(b, a))); int f = m.Corner(a, n, col, light); m.Corner(b, n, col, light); m.Corner(c, n, col, light); m.Corner(d, n, col, light); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
                Four(At(from, 0, 0), At(from, r, 0), At(from, r, y), At(from, 0, y), cheese, .92); Four(At(from + wide, r, 0), At(from + wide, 0, 0), At(from + wide, 0, y), At(from + wide, r, y), cheese, .92);
                for (int k = 0; k < 6; k++) { double a = from + wide * k / 6, b = from + wide * (k + 1) / 6; Four(At(a, r, 0), At(b, r, 0), At(b, r, y), At(a, r, y), rind, 1); Four(At(a, 0, y), At(a, r, y), At(b, r, y), At(b, 0, y), cheese, 1.08); }
            }
            Orb(m, C(-.0280, .0230, -.0320), .0170, .0165, .0170, y => Mix(C(.70, .06, .035), C(.86, .42, .08), Math.Max(0, y) * .7), 12, 8); m.Stick(new[] { C(-.0280, .0370, -.0320), C(-.0260, .0460, -.0310) }, new[] { .0012, .0014 }, C(.16, .08, .03), t => .8, 4);
        }

        // the bellows of an accordion, Strangers.FOLDS to each side: eight folds, red over dark, brass at the corners
        static void AccordionBellows(Sculpt m)
        {
            const int N = 16; const double L = Strangers.FOLDS; double[] At(int k, int c) { double s = k % 2 == 0 ? 1 : .84; return C(-L + 2 * L * k / N, (c == 0 || c == 1 ? .0500 : -.0500) * s, (c == 1 || c == 2 ? .0310 : -.0310) * s); }
            for (int k = 0; k < N; k++) for (int c = 0; c < 4; c++)
            {
                double[] a = At(k, c), b = At(k + 1, c), d = At(k + 1, (c + 1) % 4), e = At(k, (c + 1) % 4); var n = Sculpt.Unit(Rounding.Cross(Sculpt.Less(d, a), Sculpt.Less(b, a))); var mid = C(0, (a[1] + e[1]) / 2, (a[2] + e[2]) / 2); if (Rounding.Dot(n, mid) < 0) n = C(-n[0], -n[1], -n[2]);
                double[] Paint(int q) => q % 2 == 0 ? C(.74, .100, .060) : C(.200, .022, .020); int f = m.Corner(a, n, Paint(k), 1); m.Corner(b, n, Paint(k + 1), 1); m.Corner(d, n, Paint(k + 1), 1); m.Corner(e, n, Paint(k), 1); var g = Rounding.Cross(Sculpt.Less(b, a), Sculpt.Less(d, a)); if (Rounding.Dot(g, n) > 0) { m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } else { m.Face(f, f + 2, f + 1); m.Face(f, f + 3, f + 2); }
                if (k % 2 == 0 && k > 0) Orb(m, At(k, c), .0024, .0032, .0032, y => BRASSY, 5, 3);
            }
        }
        // one of its ends: a lacquered box with a brass edge, a flower on each face, buttons along its rim
        static void AccordionEnd(Sculpt m)
        {
            const double E = Strangers.END; Beam(m, C(0, 0, 0), C(E, .0600, .0370), LACQUER, 10041, 1, .22); foreach (int e in new[] { -1, 1 }) { foreach (double y in new[] { -.0560, .0560 }) Beam(m, C(0, y, .0372 * e), C(E * .92, .0022, .0010), BRASSY, 10043, 1); Posy(m, C(0, 0, .0380 * e), C(0, 0, e), .0130, C(.94, .88, .70), BRASSY, 6); foreach (double y in new[] { -.0300, .0300 }) Starlet(m, C(0, y, .0380 * e), C(0, 0, e), .0090, GOLDEN); }
            for (int k = 0; k < 7; k++) foreach (int e in new[] { -1, 1 }) Orb(m, C((E + .0010) * e, -.0390 + .0130 * k, .0180), .0030, .0044, .0044, y => C(.94, .92, .86), 7, 4); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C((E + .0010) * e, .0460, -.0080), C((E + .0120) * e, .0200, -.0080), C((E + .0120) * e, -.0200, -.0080), C((E + .0010) * e, -.0460, -.0080) }, Even(4, .0050), LEATHER, t => 1.7, 5);
        }
    }
}
