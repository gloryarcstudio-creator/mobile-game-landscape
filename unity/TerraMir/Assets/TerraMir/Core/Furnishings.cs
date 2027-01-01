// Step U1187 (Core/Rooms, Core/Interiors): the furniture of a room: a whitewashed stove with a fire, a bed under a quilt of patches, the tea table with two stools, a painted chest, a round braided rug, a cradle's toys.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public static void Roomthings(Sculpt m, Rooms.Plan p)
        {
            if (p.Round) { Hutthings(m, p); return; } if (p.Class) { Classthings(m, p); return; } if (p.Show) { Showthings(m, p); return; } if (p.Tap) { Tapthings(m, p); return; } if (p.Rule) { Councilthings(m, p); return; } if (p.Plays) { Concertthings(m, p); return; } if (p.Bakes) { Breadthings(m, p); return; } if (p.Weaves) { Loomthings(m, p); return; } if (p.Carves) { Jointhings(m, p); return; } if (p.Horses) { Barnthings(m, p); return; } if (p.Irons) { Smiththings(m, p); return; } if (p.Boards) { Sawthings(m, p); return; } if (p.Stores) { Storethings(m, p); return; } if (p.Tills) { Bankthings(m, p); return; } Roomstove(m, p); Roombed(m, p); if (!p.Small) { Ornaments.Put(m, q => TeaTrim(q, true, p.Furn < 1), C(Rooms.TableU(p), 0, Rooms.TableW(p)), 1); if (p.Furn > 0) Teachairs(m, p); if (p.Given(0)) Ornaments.Put(m, HwBread, C(Rooms.TableU(p), Teatime.CLOTH + .0020, Rooms.TableW(p) + .0920), .78); Roomchest(m, p); if (p.Furn > 1) Paintedchest(m, p); Roomlamp(m, p); } Roomrug(m, p); if (p.Cloth > 0) Homerunner(m, p);
            if (!double.IsNaN(p.Door)) Doormat(m, C(p.Door, .0005, p.B - .062), .085, .046, p.Seed);
        }

        // the stove in its corner: a body with rounded edges on a step of bricks, a mouth with a fire in it, a niche with wood below, a row of painted tiles, a warm place to lie on above, its chimney up to where the wall ends
        static void Roomstove(Sculpt m, Rooms.Plan p)
        {
            const double W = Rooms.STOVE, D = .135, TOP = .400; double u = p.X * (p.A - W - .002), z = -p.B + D + .002, front = z + D; double[] At(double a, double y, double d) => C(u + a, y, front + d); int seed = p.Seed + 400;
            Beam(m, C(u, .018, z + .006), C(W + .008, .018, D + .008), Lit(BRICKSHIRT, .55), seed, 1, .25); Beam(m, C(u, .200, z), C(W, .164, D), STOVEWHITE, seed + 1, 1, .08); Beam(m, C(u, .372, z + .004), C(W + .010, .010, D + .010), STOVEWHITE, seed + 2, 1, .5); Beam(m, C(u + p.X * .080, (TOP + Rooms.TALL) / 2 - .012, z - D + .062), C(.062, (Rooms.TALL - TOP) / 2 + .012, .058), STOVEWHITE, seed + 3, 1, .10);
            Beam(m, C(u + p.X * .080, .540, z - D + .064), C(.070, .008, .066), STOVEWHITE, seed + 4, 1, .5);
            // the mouth: an arch of bricks round the dark, the fire and two logs in it, a plate of iron before it
            const double R = .062, FOOT = .150, RISE = .050; double[] Arc(double t, double r, double d) { double a = Math.PI * t; return At(-r * Math.Cos(a), FOOT + RISE + r * Math.Sin(a) * .85, d); } int f = m.Count; m.Corner(At(0, FOOT + .030, .0012), C(0, 0, 1), GLOWING); var rim = new List<double[]> { At(-R, FOOT, .0012) }; for (int k = 0; k <= 12; k++) rim.Add(Arc(k / 12.0, R, .0012)); rim.Add(At(R, FOOT, .0012));
            foreach (var v in rim) m.Corner(v, C(0, 0, 1), Mix(C(.340, .060, .015), ASHY, Ease(FOOT, FOOT + .09, v[1]))); for (int k = 1; k < rim.Count; k++) m.Face(f, f + k, f + k + 1); m.Face(f, f + rim.Count, f + 1);
            for (int k = 0; k < 9; k++) { double t = (k + .5) / 9; var c = Arc(t, R + .013, .004); double a = Math.PI * t; int own = k; Posed(m, c, C(-Math.Cos(a), Math.Sin(a) * .9, 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0118, .0125, .0055), Lit(BRICKSHIRT, .62 + .22 * Sculpt.Dice(own, seed)), seed + 10 + own, 1, .3)); }
            foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Beam(m, At(e * (R + .013), FOOT + .012 + .025 * k, .004), C(.0125, .0116, .0055), Lit(BRICKSHIRT, .62 + .22 * Sculpt.Dice(k + e, seed)), seed + 20 + k, 1, .3);
            Beam(m, At(0, FOOT - .008, .026), C(.098, .008, .032), Lit(WROUGHT, 1.3), seed + 24, 1, .4); for (int k = 0; k < 3; k++) { double x = -.026 + .026 * k; m.Stick(new[] { At(x, FOOT + .004, .003), At(x * .7, FOOT + .030 + .014 * (k % 2), .005), At(x * .5 + .004, FOOT + .058 + .012 * (k % 2), .003) }, new[] { .0095, .0080, .0005 }, k == 1 ? LAMPGLASS : ROOMFLAME, t => 1, 7); }
            foreach (int e in new[] { -1, 1 }) m.Stick(new[] { At(-e * .040, FOOT + .006, .010), At(e * .034, FOOT + .012, .012) }, Even(2, .0085), DARKWOOD, t => 1, 8);
            // the niche for the wood
            f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (double y in new[] { .046, .112 }) m.Corner(At(s * .072, y, .0012), C(0, 0, 1), ASHY, y < .1 ? 1.5 : .8); m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2); for (int k = 0; k < 7; k++) { int row = k < 4 ? 0 : 1; double x = (row == 0 ? -.050 + .033 * k : -.033 + .033 * (k - 4)); var o = At(x, .062 + row * .027, 0); m.Stick(new[] { Plus(o, C(0, 0, 1), -.004), Plus(o, C(0, 0, 1), .014) }, Even(2, .0150), Lit(OAKEN, .8 + .5 * Sculpt.Dice(k, seed)), t => 1, 9); Disc3(m, Plus(o, C(0, 0, 1), .0262), .0125, Lit(HONEYWOOD, 1.7)); }
            // tiles with a flower on each
            for (int k = 0; k < 6; k++) { double x = -.125 + .050 * k; var c = At(x, .322, .0012); f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(Plus(c, C(s * .0225, e * .0225, 0), 1), C(0, 0, 1), k % 2 == 0 ? Lit(LAGOON, 1.5) : CHINA); m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2); for (int q = 0; q < 4; q++) { double a = Math.PI / 4 + Math.PI * q / 2; Dab(m, Plus(c, C(Math.Cos(a) * .0085, Math.Sin(a) * .0085, .0008), 1), C(0, 0, 1), .0062, k % 2 == 0 ? CHINA : ROOMROSE); } Dab(m, Plus(c, C(0, 0, .0014), 1), C(0, 0, 1), .0042, GILDING); }
            // above: a folded rug and a pillow, a pot on the plate
            Pleasures.Cushion(m, u - p.X * Rooms.NAPE, .3835, -p.B + Rooms.STOVETOP, .038, .054, ROOMROSE, seed + 5); Beam(m, C(u + p.X * .020, .3850, -p.B + Rooms.STOVETOP), C(.100, .0035, .062), Lit(LAGOON, 1.5), seed + 6, 1, .6);
            Turn(m, new[,] { { 0, 0 }, { .0190, 0 }, { .0260, .0080 }, { .0280, .0220 }, { .0250, .0320 }, { .0270, .0340 }, { .0270, .0370 }, { .0235, .0370 }, { .0225, .0330 }, { 0, .0320 } }, 16, (k, w) => k > 7 ? C(.560, .260, .060) : Lit(WROUGHT, k is 5 or 6 ? 1.8 : 1.2), At(p.X * .066, FOOT, .034));
        }
        static void Disc3(Sculpt m, double[] at, double r, double[] c) { int f = m.Count; m.Corner(at, C(0, 0, 1), Lit(c, .8)); for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10; m.Corner(C(at[0] + r * Math.Cos(w), at[1] + r * Math.Sin(w), at[2]), C(0, 0, 1), c); } for (int k = 0; k < 10; k++) m.Face(f, f + 1 + k, f + 1 + (k + 1) % 10); }

        // the bed along the back wall, its head in the corner: turned posts, a quilt of patches that hangs over the edge, two pillows
        static void Roombed(Sculpt m, Rooms.Plan p)
        {
            double hl = Rooms.BedHalf(p), x = Rooms.BedU(p), z = -p.B + Rooms.BEDWIDE + .004, e0 = -p.X; const double W = Rooms.BEDWIDE, SEAT = Rooms.BED; int seed = p.Seed + 500;      // e0: towards the head
            foreach (int e in new[] { -1, 1 }) foreach (int s in new[] { -1, 1 }) { double high = e == e0 ? .230 : .175; Turn(m, new[,] { { .0100, 0 }, { .0120, .020 }, { .0120, SEAT }, { .0080, SEAT + .012 }, { .0120, SEAT + .030 }, { .0090, high - .022 }, { .0130, high - .010 }, { .0080, high }, { 0, high + .002 } }, 10, (k, w) => Lit(OAKEN, 1.2 + .1 * Math.Sin(w * 2)), C(x + e * hl, 0, z + s * W)); }
            foreach (int s in new[] { -1, 1 }) Beam(m, C(x, SEAT - .022, z + s * W), C(hl - .008, .020, .0070), Lit(OAKEN, 1.2), seed + s, 2); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < (e == e0 ? 4 : 2); k++) Beam(m, C(x + e * hl, SEAT + .010 + .034 * k, z), C(.0060, .0140, W - .010), Lit(HONEYWOOD, 1 + .12 * (k % 2)), seed + 4 + k + e, 2);
            Beam(m, C(x, SEAT - .004, z), C(hl - .008, .022, W - .008), SHEETED, seed + 9, 1, .5); foreach (int s in new[] { -1, 1 }) Pleasures.Cushion(m, x + e0 * (hl - .058), SEAT + .018, z + s * .046, .040, .044, SHEETED, seed + s);
            Roomquilt(m, p, 0);
        }
        // the quilt of patches on the bed; over: how high it lies over a child who sleeps there
        static void Roomquilt(Sculpt m, Rooms.Plan p, double over1)
        {
            double hl = Rooms.BedHalf(p), x = Rooms.BedU(p), z = -p.B + Rooms.BEDWIDE + .004, e0 = -p.X; const double W = Rooms.BEDWIDE, SEAT = Rooms.BED;
            double[][] dyes = { ROOMROSE, SHEETED, Lit(LAGOON, 1.6), ROOMOCHRE, C(.300, .450, .180), PETALROSE }; if (p.Given(3)) dyes = Rags(); const int NU = 24, NV = 16; var plaid = p.Cloth > 1 ? Plaid(p) : null; int folded = plaid != null ? plaid.Length : 0; double from = x - e0 * (hl - .012), to = x + e0 * (hl - .115), feet = Math.Abs(from - (x + e0 * (hl - .058 - HouseLife.LYING))) / Math.Abs(to - from);
            Sail(m, NU, NV, (s, t) =>
                {
                    double l = .003 + (W + .045) * 2 * t, over = Math.Max(0, l - 2 * W - .004), v = Math.Min(l, 2 * W + .004), puff = .0050 * Math.Abs(Math.Sin(s * NU / 3 * Math.PI) * Math.Sin(t * NV / 2 * Math.PI));
                    double high = over1 * Ease(feet - .20, feet + .06, s) * (1 + .24 * Math.Exp(-Math.Pow((s - .54) / .2, 2))) * Math.Pow(Math.Max(0, 1 - Math.Pow((v - W) / .092, 2)), .7);
                    return C(from + (to - from) * s, SEAT + .0215 + high + (s * NU < folded + .5 ? .0050 : 0) + (s * NU < folded + .5 ? 0 : puff) * (over > 0 ? 0 : 1) - over * .97 - .012 * Math.Pow(Math.Max(0, 1 - v / .02), 2), z - W + v + (over > 0 ? puff + .004 + .003 * Math.Sin(s * 30) : 0));
                },
                (s, t) => .0016, (s, t, up) => { if (s * NU < folded) return Lit(plaid[(int)(s * NU)], .93 + .14 * ((int)(t * NV) % 2)); int a = Math.Min(NU / 3 - 1, (int)(s * NU / 3)), b = Math.Min(NV / 2 - 1, (int)(t * NV / 2)); double du = Math.Abs(s * NU / 3 - Math.Round(s * NU / 3)), dv = Math.Abs(t * NV / 2 - Math.Round(t * NV / 2)); return Lit(dyes[(a * 2 + b * 3 + (a * b) % 2) % dyes.Length], du < .1 || dv < .1 ? .82 : 1); });
        }
        // step U1188: what lies over a child asleep, about the height of the bed or of the top of the stove; a child under it makes it as high as it is, so it is drawn flatter until they lie still
        public static void Roomcover(Sculpt m, Rooms.Plan p, bool bed)
        {
            if (!p.Lived) return; int from = m.Count; if (bed) { Roomquilt(m, p, .102); for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 1] -= Rooms.BED + .0215; return; }
            double u = p.X * (p.A - Rooms.STOVE - .002), z = -p.B + Rooms.STOVETOP, foot = u + p.X * .150, chest = u - p.X * (Rooms.NAPE - .062); double[] knit = Lit(LAGOON, 1.5);
            Sail(m, 24, 16, (s, t) => { double v = (t * 2 - 1) * .072, high = .118 * Ease(-.02, .10, s) * (1 + .24 * Math.Exp(-Math.Pow((s - .54) / .2, 2))) * Math.Pow(Math.Max(0, 1 - Math.Pow(v / .072, 2)), .7); return C(foot + (chest - foot) * s, .0035 + high + .0012 * Math.Sin(s * 24 + v * 60), z + v); }, (s, t) => .0014, (s, t, up) => { double w = Math.Abs(s - .84); return w < .05 ? SHEETED : w < .09 ? ROOMOCHRE : knit; });
        }

        // a painted chest at the side wall near the front, a cloth on it and a jug of meadow flowers
        static void Roomchest(Sculpt m, Rooms.Plan p)
        {
            double x = p.X * (p.A - .062), z = Rooms.ChestW(p); int seed = p.Seed + 600; var dye = Roompaint(p.Seed + 1); Beam(m, C(x, .070, z), C(.054, .056, .105), dye, seed, 3, .12); Beam(m, C(x, .137, z), C(.058, .012, .110), Lit(dye, 1.25), seed + 1, 2, .3);
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(x, .078, z + e * .072), C(.0555, .065, .0060), WROUGHT, seed + 2, 1); foreach (int s in new[] { -1, 1 }) Beam(m, C(x + s * .042, .008, z + e * .088), C(.010, .008, .012), Lit(DARKWOOD, 1.6), seed + 4, 1); } double face = x - p.X * .0548; for (int k = 0; k < 6; k++) { double a = Math.PI * k / 3; Dab(m, C(face - p.X * .0006, .074 + .017 * Math.Sin(a), z + .017 * Math.Cos(a)), C(-p.X, 0, 0), .0085, ROOMROSE); } Dab(m, C(face - p.X * .0010, .074, z), C(-p.X, 0, 0), .0075, GILDING);
            Beam(m, C(x, .1505, z), C(.040, .0016, .070), CHINA, seed + 6, 1, .4); if (p.Pot != null) { Potfilling(m, p, seed); return; } if (p.Posy != null) { Ornaments.Put(m, q => Potjug(q, 1), C(x, .1520, z + .018), .56); Obposy(m, C(x, .2660, z + .018), .046, .050, .058, p.Posy, seed + 41); return; } if (p.Given(1)) { Ornaments.Put(m, HwFlowers, C(x, .1520, z + .018), .92, -p.X * .6); return; } Ornaments.Put(m, q => Potjug(q, 1), C(x, .1520, z + .018), .52); for (int k = 0; k < 7; k++) { double a = k * 2.4, r = .010 + .0044 * k; Keepflower(m, x + r * Math.Cos(a), .262 + .020 * Sculpt.Dice(k, seed), z + .018 + r * Math.Sin(a), .0140, k % 3 == 0 ? PETALMILK : k % 3 == 1 ? PETALSUN : C(.120, .200, .720), seed + k); }
        }

        // step U1235: what is in the player's pot on the chest (the pot itself is drawn by Runtime/Potware): meadow flowers, or apples in a bowl
        static void Potfilling(Sculpt m, Rooms.Plan p, int seed)
        {
            var at = Rooms.Potplace(p); double k = Rooms.Potsize(p.Pot), high = p.Pot.H * k, mouth = (p.Pot.At(1) - Claypot.WALL) * k; if (p.Posy != null) { double r = Math.Max(.038, Math.Min(.050, mouth * 1.6)); Obposy(m, C(at[0], at[1] + high + (p.Pot.Open ? -.004 : .010), at[2]), r, r, p.Pot.Open ? .040 : .056, p.Posy, seed + 41); return; } if (!p.Pot.Open) { double r = Math.Max(.030, Math.Min(.048, mouth * 1.55)); Nosegay(m, C(at[0], at[1] + high + .012, at[2]), r, r, .050, 1, seed + 40); return; }
            double inner = (p.Pot.At(.72) - Claypot.WALL) * k, size = Math.Min(.0185, inner * .46), y = at[1] + high * .72 - size * .1; for (int q = 0; q < 4; q++) { double a = q * 2.1 + .4, far = q == 3 ? 0 : inner - size * 1.02; Apple(m, C(at[0] + far * Math.Cos(a), y + (q == 3 ? size * 1.15 : 0), at[2] + far * Math.Sin(a)), size, q % 2 == 0 ? C(.62, .045, .030) : C(.70, .36, .050), C(.86, .44, .10), seed + 50 + q); }
        }

        // an oil lamp on the chest: a brass foot, a glass that shines in the evening (SiteView.Kindle knows it by its colour, one of Quayside's lanterns)
        static readonly double[] LAMPGLASS = { .939, .624, .191 }; public const int ROOMFIRE = 0xff9a2e; static readonly double[] ROOMFLAME = { 1, .323, .0273 };
        static void Roomlamp(Sculpt m, Rooms.Plan p)
        {
            var at = Rooms.Lamp(p); if (at == null) return; Oillamp(m, C(at[0], at[1] - .080, at[2]));
        }

        // a braided rug: rounds of three colours, each a plait
        static void Roomrug(Sculpt m, Rooms.Plan p)
        {
            Plaited(m, Rooms.RugU(p), Rooms.RugW(p), p.Small ? .72 : 1, new[] { ROOMROSE, SHEETED, Lit(LAGOON, 1.5), SHEETED, ROOMOCHRE, Lit(LAGOON, 1.5), ROOMROSE });
        }
        static void Plaited(Sculpt m, double x, double z, double size, double[][] dyes)
        {
            for (int k = 0; k < 7; k++) { double r = (.014 + .0165 * k) * size; var at = new List<double[]>(); int n = 14 + 5 * k; for (int i = 0; i <= n; i++) { double a = 2 * Math.PI * (i % n) / n; at.Add(C(x + r * 1.18 * Math.Cos(a), .0045, z + r * Math.Sin(a))); } Rope(m, at, .0092 * size, dyes[k], n * .9, .78); }
        }
    }

    public static partial class Rooms
    {
        // where things stand in the room's frame, for the furniture and for whoever uses it
        public const double BEDWIDE = .098, BED = .110, NAPE = .112, STOVETOP = .198;      // half the bed's width; how high one lies
        internal static double BedHalf(Plan p) => Math.Min(.215, (2 * p.A - 2 * STOVE - .05) / 2);
        internal static double BedU(Plan p) => -p.X * (p.A - BedHalf(p) - .014);
        internal static double TableU(Plan p) => -p.X * (p.A - .400);
        internal static double TableW(Plan p) => p.B - .205;
        // where the player's pot stands, and how large it is there
        public static double[] Potplace(Plan p) => new[] { p.X * (p.A - .062), .1521, ChestW(p) + .018 };
        public static double Potsize(Claypot pot) => .88 * Math.Min(1, Math.Min(.0600 / pot.Wide, .1400 / pot.H));
        internal static double ChestW(Plan p) => Math.Abs(p.Door - p.X * (p.A - .062)) < .17 ? p.B - .260 : p.B - .150;
        public static double[] Lamp(Plan p) => p.Tills ? Herds.Banklamp(p, 1) : p.Stores ? new[] { MOUSEHOLE[0], .4200, -p.B + .0560 } : p.Boards ? new[] { .0400, .4020, -p.B + .0600 } : p.Irons ? new[] { FORGEAT[0] + .010, .275, FORGEAT[1] - .020 } : p.Horses ? new[] { BOXES[3] + .056, .440, BOXFRONT + .090 } : p.Carves ? new[] { .400, .425, -p.B + .060 } : p.Weaves ? new[] { -.130, .395, -p.B + .060 } : p.Bakes ? Ovenpoint(0, .270, .330) : p.Stars ? new[] { .060, .560, .090 } : p.Mill ? new[] { .150, MILLUP + .340, .100 } : p.Tower ? new[] { .100, LIGHTUP + .300, .030 } : p.Plays ? new[] { 0, .300, -.120 } : p.Rule ? new[] { CLERK[0] + .070, .306, CLERK[1] + .034 } : p.Tap ? new[] { FIREAT[0], .150, FIREAT[2] + .200 } : p.Show ? new[] { DESK[0] + .034, .306, DESK[1] - .070 } : p.Class ? new[] { MASTER[0] + .010, .312, MASTER[1] - .104 } : p.Round ? new[] { BOARD[0] + .060, BOARD[1] + .082, BOARD[2] + .010 } : p.Small ? null : new[] { p.X * (p.A - .062), .232, ChestW(p) - .062 };      // the flame of the lamp on the chest
        internal static double RugU(Plan p) => p.Round ? -.170 : p.Small ? 0 : p.X * (p.A - .215);
        internal static double RugW(Plan p) => p.Round ? .245 : p.Small ? p.B * .35 : p.B * .20;
    }
}
