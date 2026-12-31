// Step U1198 (Core/Rooms, Core/Joiners): a look into the joiner's house. Under the window on the left the bench, at the right wall the lathe with its flywheel, in the middle the round stand on which a chair is put together and painted,
// along the back wall the finished ones on a low stage. What moves is shaped by itself: the leg on the lathe in nine stages, the parts of a chair in bare wood and in four colours, the plane, the saw, the mallet, the gouge, the brush,
// the pots of paint, the shavings. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string JOINERS = "bld_carpenter"; public const double TIMBERYARD = .12, JOINDOOR = -.25;      // what stands before the house farther away than this stays: the bench and the stool that is being made
        // how high the bench's top, the lathe's axis, the stand and the stage are; a chair: how long its legs are, where the middle of its seat is, half its thickness, how far back the back stands
        public const double BENCHY = .150, LATHEY = .205, STANDY = .052, STANDR = .082, SHOWY = .030, LEGLONG = .118, SEATY = LEGLONG + SEATHICK, SEATHICK = .007, BACKZ = -.041, LEGU = .0405, LEGW = .0365, STEPUP = .046;      // STEPUP: the stool from which a child reaches the back
        public static readonly double[] BENCHAT = { -.462, -.050 }, LATHEAT = { .447, -.065 }, STANDAT = { .060, .190 }, LEGTUB = { .255, .080 }, SHAVINGCAT = { .468, .062, .270 }, POTREST = { -.045, .002, .118 };
        public const int SHOWN = 5, TUBBED = 8, LEGSTAGES = 8; public const double SHOWW = -.288; static readonly int[] MIDDLEFIRST = { 2, 1, 3, 0, 4 };
        public static readonly double[] SLATSUP = { .036, .068, .100 };      // how high over the seat the boards of the back are
        // the bench, the lathe, the stand, the finished chairs: what can be touched
        public static readonly double[][] JOINSIGHTS = { new[] { BENCHAT[0] + .05, .210, BENCHAT[1] }, new[] { LATHEAT[0] - .03, .220, LATHEAT[1] }, new[] { STANDAT[0], .200, STANDAT[1] }, new[] { 0, .190, SHOWW } };
        // its battens and beams stand before its boards, and its windows have been put in by Core/Joinery: so it is not measured by rays
        static Plan Joinhouse() { var p = new Plan { Model = JOINERS, Carves = true, Floor = .062, U0 = -.800, U1 = .400, W0 = -.700, W1 = .100, Door = JOINDOOR }; p.Windows.Add(new[] { 2, .030, .218, .100, .100 }); p.Windows.Add(new[] { 1, -.300, .218, .120, .100 }); p.Windows.Add(new[] { 0, -.300, .218, .120, .100 }); Lay(p); return p; }
        // a point of the bench (x along it to the front, z towards whoever works there) and of the lathe (the same) in the room
        public static double[] Benchspot(double x, double y, double z) => new[] { BENCHAT[0] + z, y, BENCHAT[1] + x };
        public static double[] Lathespot(double x, double y, double z) => new[] { LATHEAT[0] - z, y, LATHEAT[1] + x };
        // where a finished chair stands, a turned leg in its tub
        public static double[] Showslot(int k) => new[] { -.280 + .140 * MIDDLEFIRST[k], SHOWY, SHOWW };
        public static double[] Tubslot(int k) { double a = k < 5 ? k * 1.2566 : .6 + (k - 5) * 2.0944, r = k < 5 ? .0230 : .0085; return new[] { LEGTUB[0] + r * Math.Cos(a), .012, LEGTUB[1] + r * Math.Sin(a) }; }
    }

    public static partial class Herds
    {
        public static readonly int[] STAINS = { 0x2f9093, 0xe3a92f, 0xd2603f, 0x6d9c48 };      // sea, honey, coral, meadow; -1: bare pine
        static double[] Stained(int k) => k < 0 ? Lit(PINEWOOD, 1.40) : Evening.Lin(STAINS[k]);
        // the outline of a turned leg: how thick it is, how high
        static readonly double[,] LEGROWS = { { 0, 0 }, { .0046, 0 }, { .0060, .0030 }, { .0066, .0160 }, { .0084, .0290 }, { .0056, .0350 }, { .0056, .0350 }, { .0090, .0430 }, { .0056, .0510 }, { .0056, .0510 }, { .0074, .0650 }, { .0094, .0830 }, { .0082, .0970 }, { .0062, .1030 }, { .0062, .1030 }, { .0086, .1090 }, { .0078, .1180 }, { 0, .1180 } };
        public static void Chairleg(Sculpt m, int stain) => Turn(m, LEGROWS, 12, (k, w) => Lit(Stained(stain), k is 5 or 6 or 8 or 9 or 13 or 14 ? .72 : k is 7 or 15 ? 1.12 : 1));
        // the same on the lathe: so many eighths of it are done, the rest is still the square stick
        public static void Legstage(Sculpt m, int stage)
        {
            double cut = Rooms.LEGLONG * stage / Rooms.LEGSTAGES; if (stage >= Rooms.LEGSTAGES) { Chairleg(m, -1); return; } var c = Stained(-1); const double SQUARE = .0098;
            if (stage > 0) { var rows = new List<double[]>(); int k = 0; for (; k < LEGROWS.GetLength(0) && LEGROWS[k, 1] < cut - 1e-6; k++) rows.Add(new[] { LEGROWS[k, 0], LEGROWS[k, 1] }); double r = LEGROWS[k - 1, 0] + (LEGROWS[k, 0] - LEGROWS[k - 1, 0]) * (cut - LEGROWS[k - 1, 1]) / Math.Max(1e-9, LEGROWS[k, 1] - LEGROWS[k - 1, 1]); rows.Add(new[] { r, cut }); var row = new double[rows.Count, 2]; for (int i = 0; i < rows.Count; i++) { row[i, 0] = rows[i][0]; row[i, 1] = rows[i][1]; } Turn(m, row, 12, (i, w) => Lit(c, 1.08)); }
            Beam(m, C(0, (cut + Rooms.LEGLONG) / 2, 0), C(SQUARE, (Rooms.LEGLONG - cut) / 2, SQUARE), Lit(c, .92), 7001 + stage, 2, .15);
        }
        // the sticks between the legs, about the chair's own middle on the floor
        public static void Chairrungs(Sculpt m, int stain)
        {
            var c = Stained(stain); double u = Rooms.LEGU, w = Rooms.LEGW; foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(e * u, .0430, -w), C(e * u, .0430, 0), C(e * u, .0430, w) }, new[] { .0032, .0044, .0032 }, c, t => .96, 7); m.Stick(new[] { C(-u, .0580 + .012 * e, e * w), C(0, .0580 + .012 * e, e * w), C(u, .0580 + .012 * e, e * w) }, new[] { .0032, .0044, .0032 }, c, t => 1, 7); }
        }
        public static void Chairseat(Sculpt m, int stain) => Beam(m, C(0, 0, 0), C(.0510, Rooms.SEATHICK, .0470), Stained(stain), 7020, stain < 0 ? 4 : 1, .45);
        // the two posts of the back from the seat up, a little backwards; one of its three boards; the flower on the topmost
        static double Backlean(double y) => -.0120 * y / .125;
        public static void Chairposts(Sculpt m, int stain) { var c = Stained(stain); foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(e * .0430, -.0060, 0), C(e * .0430, .0400, Backlean(.040)), C(e * .0430, .0850, Backlean(.085)), C(e * .0430, .1180, Backlean(.118)) }, new[] { .0062, .0070, .0064, .0050 }, c, t => 1, 9); Orb(m, C(e * .0430, .1235, Backlean(.1235)), .0074, .0080, .0074, y => Lit(c, 1.08), 10, 7); } }
        public static void Chairslat(Sculpt m, int stain) => Plate(m, 8, 2, (s, t) => { double x = -.0425 + .0850 * s; return C(x, -.0100 + .0200 * t + .0030 * Math.Sin(Math.PI * s) * (t > .5 ? 1 : 0), -.0050 * Math.Sin(Math.PI * s)); }, (s, t) => .0026, (s, t, up) => Lit(Stained(stain), up == 0 ? 1.15 : 1));
        public static void Backflower(Sculpt m)
        {
            foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Dab(m, C(e * (.0125 + .0085 * k), -.0008 + .0012 * k, .0008 + .0006 * (1 - k)), C(0, 0, 1), k == 0 ? .0042 : .0030, C(.150, .330, .070)); for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3; Dab(m, C(.0056 * Math.Cos(w), .0010 + .0056 * Math.Sin(w), .0012), C(0, 0, 1), .0036, SHEETED); } Dab(m, C(0, .0010, .0020), C(0, 0, 1), .0034, ROOMOCHRE);
        }
        // on both sides of the board, for it is painted from behind
        public static void Backflowers(Sculpt m) { Backflower(m); Posed(m, C(0, 0, -.0020), C(0, 1, 0), C(0, 0, -1), Backflower); }
        // where the flower is, seen from the root of the back
        public static double[] Flowerspot() => C(0, Rooms.SLATSUP[2], Backlean(Rooms.SLATSUP[2]) + .0002);
        public static double[] Slatspot(int k) => C(0, Rooms.SLATSUP[k], Backlean(Rooms.SLATSUP[k]) + .0010);
        public static void Paintedchair(Sculpt m, int stain)
        {
            void At(double x, double y, double z, Action<Sculpt> draw) => Ornaments.Put(m, draw, C(x, y, z), 1); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) At(a * Rooms.LEGU, 0, b * Rooms.LEGW, q => Chairleg(q, stain)); Chairrungs(m, stain); At(0, Rooms.SEATY, 0, q => Chairseat(q, stain));
            double top = Rooms.SEATY + Rooms.SEATHICK; At(0, top, Rooms.BACKZ, q => Chairposts(q, stain)); for (int k = 0; k < 3; k++) { var s = Slatspot(k); At(0, top + s[1], Rooms.BACKZ + s[2], q => Chairslat(q, stain)); } var f = Flowerspot(); At(f[0], top + f[1], Rooms.BACKZ + f[2], Backflowers);
        }
        // the rest of the board when the seat is sawn off: x along the board, from the cut on
        public static void Boardrest(Sculpt m) => Beam(m, C(-.0690, 0, 0), C(.0690, Rooms.SEATHICK, .0470), Stained(-1), 7021, 4, .30);
        // the tools as a hand holds them: the plane goes along +x (Core/Distaff), the saw's blade and the gouge along -z, the mallet's handle up, the brush along +z
        public static void Smoother(Sculpt m) => Benchplane(m);
        public static void Handsaw(Sculpt m)
        {
            const int N = 26; Plate(m, N, 2, (s, t) => { double high = .0360 - .0180 * s, tooth = (int)Math.Round(s * N) % 2 == 0 ? .0024 : 0; return C(0, .0060 - (high - tooth) * t, -.0140 - .1300 * s); }, (s, t) => .0009, (s, t, up) => Lit(TINNED, 1.05 + .2 * t));
            Plate(m, 9, 3, (s, t) => { double w = -.6 + s * 4.6, r = .0110 + .0110 * t; return C(0, -.0100 + r * Math.Sin(w), .0060 - 1.15 * r * Math.Cos(w)); }, (s, t) => .0045, (s, t, up) => Lit(DARKWOOD, 1.5));
        }
        public static void Joinmallet(Sculpt m) { m.Stick(new[] { C(0, -.0220, 0), C(0, .0100, 0), C(0, .0540, 0) }, new[] { .0052, .0060, .0050 }, HONEYWOOD, t => 1.1, 8); Beam(m, C(0, .0640, 0), C(.0150, .0160, .0270), OAKEN, 7030, 2, .35); }
        public static void Turngouge(Sculpt m) { m.Stick(new[] { C(0, 0, .0060), C(0, 0, .0400) }, new[] { .0020, .0032 }, TINNED, t => 1.3, 7); m.Stick(new[] { C(0, 0, .0380), C(0, 0, .0440), C(0, 0, .0620), C(0, 0, .0820), C(0, 0, .0920) }, new[] { .0050, .0066, .0054, .0068, .0040 }, LAGOON, t => 1.25, 9); }
        public static void Stainbrush(Sculpt m, int stain) { m.Stick(new[] { C(0, 0, -.0300), C(0, 0, .0060), C(0, 0, .0240) }, new[] { .0024, .0040, .0034 }, HONEYWOOD, t => 1.2, 7); m.Stick(new[] { C(0, 0, .0230), C(0, 0, .0300) }, Even(2, .0044), TINNED, t => 1.4, 8); m.Stick(new[] { C(0, 0, .0290), C(0, 0, .0380), C(0, 0, .0480) }, new[] { .0044, .0052, .0014 }, Stained(stain), t => t < .3 ? 1.5 : 1, 8); }
        // a pot of paint, standing on its foot, with a wire to carry it by
        public static void Stainpot(Sculpt m, int stain)
        {
            Turn(m, new[,] { { 0, 0 }, { .0130, 0 }, { .0145, .0010 }, { .0150, .0200 }, { .0162, .0212 }, { .0150, .0222 }, { .0138, .0212 }, { .0136, .0180 }, { .0136, .0180 }, { 0, .0180 } }, 16, (k, w) => k > 6 ? Stained(stain) : k is 4 or 5 && w > 1 && w < 2.1 ? Stained(stain) : Lit(TINNED, 1.25)); var wire = new double[9][]; for (int k = 0; k < 9; k++) { double a = Math.PI * k / 8; wire[k] = C(.0152 * Math.Cos(a), .0200 + .0200 * Math.Sin(a), 0); } m.Stick(wire, Even(9, .0011), WROUGHT, t => 1.8, 5); Dab(m, C(.0030, .0110, .0152), C(0, 0, 1), .0048, Stained(stain));
        }
        public static void Woodcurl(Sculpt m) => Shavingcurl(m);
        // the lathe's wheel, its axle along z; the board that is trodden, hinged at its far end; the top of the stand with old splashes of paint
        public static void Lathewheel(Sculpt m) => Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q =>
        {
            const double R = .0540; q.Stick(Ring(R, R, 0, 26), Even(27, .0062), Lit(OAKEN, 1.35), t => 1, 7); for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3; q.Stick(new[] { C(.006 * Math.Cos(w), 0, .006 * Math.Sin(w)), C(R * Math.Cos(w), 0, R * Math.Sin(w)) }, new[] { .0040, .0030 }, HONEYWOOD, t => 1.1, 6); } Orb(q, C(0, 0, 0), .0115, .0100, .0115, y => LAGOON, 12, 7); Orb(q, C(.030, .0050, 0), .0050, .0050, .0050, y => BURNISH, 8, 5);
        });
        public static void Treadle(Sculpt m) { for (int k = 0; k < 2; k++) Beam(m, C(-.0540, 0, -.0350 + .0700 * k), C(.0540, .0040, .0090), HONEYWOOD, 7040 + k, 2, .3); Beam(m, C(-.0960, .0060, 0), C(.0130, .0040, .0560), OAKEN, 7043, 2, .3); }
        public static void Standtop(Sculpt m)
        {
            double R = Rooms.STANDR; Turn(m, new[,] { { 0, -.0110 }, { R - .006, -.0110 }, { R, -.0080 }, { R, -.0030 }, { R - .004, 0 }, { R - .004, 0 }, { .050, 0 }, { 0, 0 } }, 30, (k, w) => Lit(k > 4 ? PINEWOOD : HONEYWOOD, k > 4 ? 1.1 + .12 * Sculpt.Dice((int)(w * 4.77), 7050) : 1.2));
            for (int k = 0; k < 15; k++) { double a = k * 2.4, r = .030 + .042 * Math.Sqrt(Sculpt.Dice(k, 7051)); Dab(m, C(r * Math.Cos(a), .0009, r * Math.Sin(a)), C(0, 1, 0), .0030 + .0036 * Sculpt.Dice(k, 7052), Stained(k % 4)); }
        }

        static void Jointhings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 7100; Joinbench(m, seed); Lathebed(m, seed + 60); double x = Rooms.STANDAT[0], z = Rooms.STANDAT[1];
            for (int k = 0; k < 2; k++) { double a = .785 + k * 1.571; Posed(m, C(x, .0070, z), C(0, 1, 0), C(Math.Cos(a), 0, Math.Sin(a)), q => Beam(q, C(0, 0, 0), C(.0100, .0070 - .0008 * k, .0680), OAKEN, seed + 90 + k, 2, .3)); } Turn(m, new[,] { { .0170, .0100 }, { .0190, .0160 }, { .0110, .0220 }, { .0110, .0320 }, { .0200, .0390 }, { .0200, .0420 }, { 0, .0420 } }, 14, (k, w) => Lit(OAKEN, 1.3), C(x, 0, z));
            { double su = x - .160, sw = z + .012; Beam(m, C(su, Rooms.STEPUP - .0050, sw), C(.0360, .0050, .0460), HONEYWOOD, seed + 95, 3, .3); foreach (int e in new[] { -1, 1 }) Beam(m, C(su, (Rooms.STEPUP - .0100) / 2, sw + e * .0360), C(.0300, (Rooms.STEPUP - .0100) / 2, .0045), Lit(ROOMROSE, 1.1), seed + 96 + e, 2, .3); }
            // the low stage of the finished chairs, its edge in the colour of the sea
            double w0 = Rooms.SHOWW, high = Rooms.SHOWY; for (int k = 0; k < 3; k++) Beam(m, C(0, high - .0055, w0 - .0410 + .0410 * k), C(.3560, .0055, .0200), HONEYWOOD, seed + 100 + k, 2, .2); Beam(m, C(0, (high - .0110) / 2, w0 + .0570), C(.3520, (high - .0110) / 2, .0050), Lit(LAGOON, 1.5), seed + 104, 1, .2); for (int k = 0; k < 9; k++) Dab(m, C(-.32 + .08 * k, .0095, w0 + .0624), C(0, 0, 1), .0050, k % 2 == 0 ? ROOMOCHRE : SHEETED); foreach (int e in new[] { -1, 1 }) Beam(m, C(e * .3470, (high - .0110) / 2, w0), C(.0050, (high - .0110) / 2, .0540), Lit(LAGOON, 1.5), seed + 106, 1, .2);
            Staved(m, C(Rooms.LEGTUB[0], 0, Rooms.LEGTUB[1]), .0320, .0370, .0680, OAKEN, seed + 110);
            // the cat's basket is full of shavings, and so is the tall one behind the lathe
            void Curls(double u, double y, double w, double r, int n, int from, double size) { for (int k = 0; k < n; k++) { double a = k * 2.4 + from, d = r * Math.Sqrt((k + .5) / n); Ornaments.Put(m, q => Posed(q, C(0, 0, 0), C(Math.Cos(a * 1.7), .5 * Math.Sin(k * 1.9), Math.Sin(a * 1.7)), C(.1, 1, .1), Shavingcurl), C(u + d * Math.Cos(a), y + .008 * Sculpt.Dice(k, seed + from), w + d * Math.Sin(a)), size * (.8 + .4 * Sculpt.Dice(k, seed + from + 1))); } }
            var cat = Rooms.SHAVINGCAT; Ornaments.Put(m, q => Basket(q, Bowed(.0600, .0760, 0, .054), 4, 18, C(.56, .315, .105), WITHYDARK, .0056, 0, 0, 0, seed + 111), C(cat[0], .001, cat[2]), 1); Turn(m, new[,] { { .0600, .0360 }, { .0560, .0440 }, { .0300, .0520 }, { 0, .0540 } }, 16, (k, w) => Lit(SHAVED, .8), C(cat[0], 0, cat[2])); Curls(cat[0], .0500, cat[2], .0560, 17, 3, .46);
            Ornaments.Put(m, q => Basket(q, Bowed(.0400, .0500, 0, .105), 6, 14, WITHY, WITHYDARK, .0050, 0, 0, 0, seed + 112), C(.478, .001, -.296), 1); Turn(m, new[,] { { .0440, .0800 }, { .0400, .0960 }, { 0, .1040 } }, 14, (k, w) => Lit(SHAVED, .8), C(.478, 0, -.296)); Curls(.478, .1080, -.296, .0330, 9, 5, .46);
            // on the floor by the bench and the lathe
            for (int k = 0; k < 20; k++) { bool left = k < 13; double u = left ? -.372 + .060 * Sculpt.Dice(k, seed + 113) : .392 - .055 * Sculpt.Dice(k, seed + 113), w = (left ? -.070 : -.060) + .24 * (Sculpt.Dice(k, seed + 114) - .5); Ornaments.Put(m, q => Posed(q, C(0, 0, 0), C(Math.Cos(k * 2.1), .25 * Math.Sin(k * 1.3), Math.Sin(k * 2.1)), C(.1, 1, .1), Shavingcurl), C(u, .0100, w), .26 + .16 * Sculpt.Dice(k, seed + 115)); }
            // boards lean in the corner behind the bench, square sticks for the legs stand in a box before it, a broom beside the lathe
            for (int k = 0; k < 5; k++) { double u = -.5300 + .0310 * k, tall = .400 + .110 * Sculpt.Dice(k, seed + 120); Slat(m, C(u, .001, -.276 - .006 * (k % 2)), C(u, tall, -.342), C(0, .15, 1), .0142, .0052, Lit(k % 2 == 0 ? PINEWOOD : HONEYWOOD, 1.15), seed + 121 + k); }
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(-.4700, .0350, .2850 + e * .0330), C(.0640, .0350, .0040), Lit(OAKEN, 1.3), seed + 130 + e, 2, .3); Beam(m, C(-.4700 + e * .0600, .0350, .2850), C(.0040, .0350, .0330), Lit(OAKEN, 1.2), seed + 133 + e, 2, .3); } for (int k = 0; k < 12; k++) Beam(m, C(-.5150 + .0300 * (k % 4), .0800 + .012 * Sculpt.Dice(k, seed + 135), .2650 + .0200 * (k / 4)), C(.0090, .0680, .0082), Lit(PINEWOOD, 1.2 + .2 * Sculpt.Dice(k, seed + 136)), seed + 137 + k, 1, .2);
            m.Stick(new[] { C(.5180, .0900, .1500), C(.5360, .3900, .1500) }, Even(2, .0052), HONEYWOOD, t => 1.1, 7); Posed(m, C(.5120, .0060, .1500), C(.018, .30, 0), C(0, 0, 1), q => { for (int k = 0; k < 13; k++) { double s = -1 + k / 6.0; q.Stick(new[] { C(0, .0860, s * .0100), C(-.004, .0420, s * .0240), C(-.004 + .003 * (k % 2), 0, s * .0360) }, new[] { .0036, .0048, .0026 }, STRAWGOLD, t => .8 + .3 * t, 5); } q.Stick(new[] { C(0, .0640, -.0190), C(0, .0640, .0190) }, Even(2, .0066), ROOMROSE, t => 1, 7); });
            Doormat(m, C(p.Door, .0005, p.B - .062), .085, .042, p.Seed);
        }
        // the bench along the left wall: a thick top on four legs, a vice at its front end, a shelf below with offcuts, along the wall chisels, glue, a birdhouse that waits for its paint
        static void Joinbench(Sculpt m, int seed)
        {
            double u = Rooms.BENCHAT[0], w = Rooms.BENCHAT[1], y = Rooms.BENCHY; const double HU = .0700, HW = .2050; for (int k = 0; k < 3; k++) Beam(m, C(u - .0470 + .0470 * k, y - .0100, w), C(.0231, .0100, HW), Lit(HONEYWOOD, 1.1), seed + k, 3, .2); foreach (int e in new[] { -1, 1 }) { foreach (int s in new[] { -1, 1 }) Beam(m, C(u + s * (HU - .0140), (y - .020) / 2, w + e * (HW - .0300)), C(.0110, (y - .020) / 2, .0125), Lit(OAKEN, 1.25), seed + 5 + e + 2 * s, 2, .3); Beam(m, C(u, .1100, w + e * (HW - .0300)), C(HU - .025, .0120, .0070), Lit(OAKEN, 1.1), seed + 12 + e, 2, .3); Beam(m, C(u + e * (HU - .0140), .1180, w), C(.0060, .0110, HW - .0400), Lit(OAKEN, 1.3), seed + 15 + e, 2, .3); }
            for (int k = 0; k < 3; k++) Beam(m, C(u - .0400 + .0400 * k, .0420, w), C(.0190, .0050, HW - .0200), Lit(PINEWOOD, 1.05), seed + 20 + k, 2, .3); for (int k = 0; k < 7; k++) Beam(m, C(u - .012 + .034 * (Sculpt.Dice(k, seed) - .5), .0560 + .0170 * (k / 4), w - .140 + .0800 * (k % 4) + .02 * (k / 4)), C(.0340, .0080, .0170 + .010 * Sculpt.Dice(k, seed + 1)), Lit(k % 3 == 0 ? HONEYWOOD : PINEWOOD, 1.1 + .25 * Sculpt.Dice(k, seed + 2)), seed + 25 + k, 2, .25);
            // the vice: a jaw, a screw, a bar through it; pegs before which the board lies
            Beam(m, C(u + .008, y - .0260, w + HW + .0110), C(.0440, .0250, .0090), OAKEN, seed + 40, 2, .35); m.Stick(new[] { C(u + .008, y - .0320, w + HW + .0180), C(u + .008, y - .0320, w + HW + .0460) }, Even(2, .0070), BURNISH, t => 1.1, 9); m.Stick(new[] { C(u - .0200, y - .0320, w + HW + .0400), C(u + .0360, y - .0320, w + HW + .0400) }, Even(2, .0034), HONEYWOOD, t => 1.2, 7); foreach (int e in new[] { -1, 1 }) Orb(m, C(u + .008 + e * .0290, y - .0320, w + HW + .0400), .0052, .0052, .0052, t => ROOMOCHRE, 8, 5); foreach (double d in new[] { -.1390, .1330 }) Beam(m, C(u + .0050, y + .0050, w + d), C(.0120, .0060, .0050), OAKEN, seed + 44, 1);
            for (int k = 0; k < 3; k++) { double z = w - .0400 + .0230 * k; m.Stick(new[] { C(u - .0610, y + .0062, z), C(u - .0480, y + .0062, z), C(u - .0360, y + .0050, z) }, new[] { .0044, .0060, .0044 }, k == 0 ? LAGOON : k == 1 ? BUTTERCUP : ROOMROSE, t => 1.05, 8); Beam(m, C(u - .0260, y + .0040, z), C(.0110, .0011, .0040), Lit(TINNED, 1.2), seed + 46, 1); }
            Ornaments.Put(m, q => { Turn(q, new[,] { { 0, .0005 }, { .0150, .0005 }, { .0185, .0100 }, { .0180, .0260 }, { .0195, .0300 }, { .0170, .0300 }, { .0155, .0240 }, { 0, .0235 } }, 14, (k, a) => k > 5 ? C(.62, .40, .14) : Lit(TINNED, 1.1)); q.Stick(new[] { C(.004, .0240, 0), C(.0260, .0620, .004) }, new[] { .0024, .0030 }, HONEYWOOD, t => 1.2, 6); }, C(u - .0460, y, w + .0900), .80); Ornaments.Put(m, Birdhouse, C(u - .0420, y, w + .1650), .72, 1.35); Ornaments.Put(m, q => Posed(q, C(0, .0160, 0), C(0, 0, 1), C(0, 1, 0), Joinmallet), C(u - .0480, y, w - .1500), .8, .3);
        }
        // the lathe along the right wall: two rails on splayed legs, the head with its pulley, the tail with its point, the rest for the gouge; the belt goes down to the wheel
        static void Lathebed(Sculpt m, int seed)
        {
            double u = Rooms.LATHEAT[0], w = Rooms.LATHEAT[1], y = Rooms.LATHEY; foreach (int e in new[] { -1, 1 }) Beam(m, C(u + e * .0190, .1300, w), C(.0100, .0110, .1700), Lit(HONEYWOOD, 1.1), seed + e, 2, .25); foreach (int e in new[] { -1, 1 }) { foreach (int s in new[] { -1, 1 }) Slat(m, C(u + s * .0580, 0, w + e * .1520), C(u + s * .0150, .1250, w + e * .1480), C(0, 0, e), .0115, .0100, Lit(OAKEN, 1.25), seed + 4 + e + 2 * s); Beam(m, C(u, .0420, w + e * .1520), C(.0480, .0080, .0065), Lit(OAKEN, 1.1), seed + 10 + e, 2, .3); } Beam(m, C(u + .0300, .0420, w), C(.0060, .0080, .1480), Lit(OAKEN, 1.2), seed + 13, 2, .3);
            Beam(m, C(u, (y + .1400) / 2 + .008, w - .1240), C(.0240, (y - .1400) / 2 + .008, .0110), OAKEN, seed + 14, 2, .35); Beam(m, C(u, (y + .1400) / 2 + .008, w - .0800), C(.0220, (y - .1400) / 2 + .008, .0070), OAKEN, seed + 15, 2, .35); Beam(m, C(u, .1520, w - .1020), C(.0240, .0110, .0320), Lit(OAKEN, 1.2), seed + 16, 2, .3);
            Beam(m, C(u, (y + .1400) / 2 + .008, w + .0960), C(.0220, (y - .1400) / 2 + .008, .0160), OAKEN, seed + 17, 2, .35); m.Stick(new[] { C(u, y, w + .0560), C(u, y, w + .0640), C(u, y, w + .1240) }, new[] { .0012, .0046, .0050 }, BURNISH, t => 1.2, 8); m.Stick(new[] { C(u - .0170, y, w + .1200), C(u + .0170, y, w + .1200) }, Even(2, .0030), HONEYWOOD, t => 1.2, 6); m.Stick(new[] { C(u, y, w - .1400), C(u, y, w - .0700) }, Even(2, .0056), BURNISH, t => 1.1, 8);
            Beam(m, C(u - .0270, y - .0130, w - .0050), C(.0050, .0050, .0560), Lit(OAKEN, 1.4), seed + 18, 2, .3); foreach (int e in new[] { -1, 1 }) Beam(m, C(u - .0260, .1660, w - .0050 + e * .0380), C(.0050, .0260, .0060), OAKEN, seed + 19, 1); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(u + e * .0125, y, w - .1020), C(u + e * .0540, .0760, w - .1020) }, Even(2, .0022), COWHIDE, t => 1.2, 5); Posed(m, C(u, y, w - .1020), C(0, 0, 1), null, q => Turn(q, new[,] { { .0060, -.0070 }, { .0130, -.0070 }, { .0105, 0 }, { .0130, .0070 }, { .0060, .0070 } }, 14, (k, a) => ROOMOCHRE));
        }
        // the tools on their board over the finished chairs, the lamp; beside the bench's window a rack of gouges and the drawing of a chair; over the lathe the pots of paint and a row of turned legs to choose from
        static void Joinhangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 7400 + side * 30; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d); var n = Inward(side); double[] along = side < 2 ? C(0, 0, 1) : C(1, 0, 0);
            void Hung(double s, double y, double d, double[] up, Action<Sculpt> draw, double size) => Ornaments.Put(m, q => { int from = q.Count; Posed(q, C(0, 0, 0), up, n, draw); }, W(s, y, d), size);
            if (side == 3)
            {
                const double S0 = -.330, S1 = .270, Y0 = .345, Y1 = .545; Wallpiece(m, p, 3, S0, S1, Y0, Y1, .0060, (s, y) => Lit(LAGOON, 1.25)); foreach (double y in new[] { Y0, Y1 }) Wallbeam(m, p, 3, (S0 + S1) / 2, y, .006, (S1 - S0) / 2 + .008, .0070, .0080, Lit(HONEYWOOD, 1.15), seed + 1); foreach (double s in new[] { S0, S1 }) Wallbeam(m, p, 3, s, (Y0 + Y1) / 2, .006, .0070, (Y1 - Y0) / 2, .0080, Lit(HONEYWOOD, 1.15), seed + 2);
                // two saws, a square, a mallet, a pair of compasses, a clamp
                for (int k = 0; k < 2; k++) { double y = .505 - .060 * k; Ornaments.Put(m, Handsaw, W(-.285 + .010 * k, y, .0120), 1.0 - .10 * k, -Math.PI / 2); }
                Wallbeam(m, p, 3, -.075, .455, .0105, .0055, .0520, .0030, Lit(TINNED, 1.15), seed + 5, 1); Wallbeam(m, p, 3, -.045, .404, .0115, .0360, .0085, .0042, Lit(OAKEN, 1.4), seed + 6); Hung(.035, .440, .0240, C(0, 1, 0), q => Posed(q, C(0, 0, 0), C(0, 1, 0), C(1, 0, 0), Joinmallet), 1.0); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { W(.115, .515, .0110), W(.115 + e * .012, .470, .0110), W(.115 + e * .024, .385, .0100) }, new[] { .0036, .0034, .0012 }, Lit(TINNED, 1.1), t => 1, 6); Orb(m, W(.115, .518, .0120), .0062, .0062, .0052, t => ROOMOCHRE, 10, 6);
                Wallbeam(m, p, 3, .205, .450, .0130, .0050, .0680, .0050, Lit(PINEWOOD, 1.3), seed + 8); foreach (double y in new[] { .395, .500 }) Wallbeam(m, p, 3, .222, y, .0130, .0230, .0060, .0060, ROOMROSE, seed + 9, 1); m.Stick(new[] { W(.234, .404, .0130), W(.234, .468, .0130) }, Even(2, .0030), BURNISH, t => 1.2, 6);
                Wallbeam(m, p, 3, .400, .330, .036, .036, .0055, .0340, Lit(OAKEN, 1.35), seed + 20); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 3, .400 + e * .020, .312, .016, .0050, .0150, .0150, Lit(OAKEN, 1.1), seed + 21); Oillamp(m, W(.400, .3355, .038)); return;
            }
            if (side == 1)
            {
                Wallbeam(m, p, 1, -.235, .430, .012, .0820, .0060, .0120, Lit(OAKEN, 1.35), seed); for (int k = 0; k < 5; k++) { double s = -.300 + .0325 * k; m.Stick(new[] { W(s, .492, .014), W(s, .468, .014), W(s, .438, .014) }, new[] { .0056, .0070, .0052 }, k % 3 == 0 ? LAGOON : k % 3 == 1 ? BUTTERCUP : ROOMROSE, t => 1.05, 8); Wallbeam(m, p, 1, s, .398 - .005 * (k % 2), .014, .0034 + .0008 * (k % 3), .0300, .0012, Lit(TINNED, 1.25), seed + 3, 1); }
                // the drawing: a chair in thin blue lines on cream paper
                const double S = .222, Y = .455, HS = .064, HY = .074; Wallpiece(m, p, 1, S - HS, S + HS, Y - HY, Y + HY, .0040, (s, y) => { double a = (s - S) / HS, b = (y - Y) / HY; bool line = Math.Abs(b + .02) < .05 && Math.Abs(a) < .52 || (Math.Abs(a - .46) < .055 || Math.Abs(a + .46) < .055) && b > -.78 && b < (a > 0 ? .80 : 0) || Math.Abs(b + .46) < .035 && Math.Abs(a) < .46 || a > .20 && a < .46 && (Math.Abs(b - .30) < .04 || Math.Abs(b - .62) < .04) || Math.Abs(a + .82) < .03 && Math.Abs(b) < .78 || Math.Abs(b + .90) < .025 && Math.Abs(a) < .5; return line ? C(.075, .165, .330) : Lit(PAPER, .92); }, .0030);
                foreach (double y in new[] { Y - HY, Y + HY }) Wallbeam(m, p, 1, S, y, .0060, HS + .008, .0050, .0050, Lit(OAKEN, 1.4), seed + 12); return;
            }
            if (side == 0)
            {
                Wallbeam(m, p, 0, .235, .350, .030, .0900, .0050, .0280, Lit(HONEYWOOD, 1.2), seed + 1); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 0, .235 + e * .0660, .332, .014, .0050, .0150, .0130, Lit(OAKEN, 1.1), seed + 2); for (int k = 0; k < 4; k++) { int dye = k; var at = W(.170 + .0430 * k, .355, .030); Ornaments.Put(m, q => Stainpot(q, dye), at, 1, -1.57 + .4 * Sculpt.Dice(k, seed)); }
                Wallbeam(m, p, 0, -.240, .505, .012, .0880, .0070, .0110, Lit(OAKEN, 1.35), seed + 4); for (int k = 0; k < 5; k++) { double s = -.308 + .0340 * k; int dye = k; Ornaments.Put(m, q => Chairleg(q, dye - 1), W(s, .385, .016), .98); } Wallbeam(m, p, 0, -.240, .382, .012, .0880, .0040, .0130, Lit(OAKEN, 1.35), seed + 5);
            }
        }
    }
}
