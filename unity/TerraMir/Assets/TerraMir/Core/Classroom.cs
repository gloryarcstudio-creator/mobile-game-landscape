// Step U1190 (Core/Rooms, Core/HouseLife): a look into the school. Its hall is one long room: the class with the blackboard on its left, two rows of desks with a way between them, a tiled stove at the back, a corner to read
// and to build with bricks on the right. The children who are at a lesson (Core/School) sit here, one of them stands at the blackboard, a grown-up who has nothing else to do teaches. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string SCHOOL = "bld_school"; public const int PUPILS = 12;
        // what stands before the school farther to the left than this stays (the bench); the porch, the bell and the birch go while the roof is off
        public const double YARD = -.70;
        internal static readonly double[] DESKU = { -1.02, -.60, -.18 }, DESKW = { -.37, .37 }, STOVED = { .800, -.600 }, RUGGED = { 1.080, .360 }, BRICKS = { 1.330, .420 }, MASTER = { -1.330, -.500 }, BOOKS = { 1.500, 0 };
        internal const double BENCHED = .115, PAIR = .082;      // how far behind the middle of a desk its bench stands; how far to a side each of the two sits
        static Plan Hall()
        {
            var p = new Plan { Model = SCHOOL, Class = true, Floor = .155, U0 = -1.650, U1 = 1.650, W0 = -1.800, W1 = -.200, Door = 0 }; foreach (double u in new[] { -1.30, -.78, .78, 1.30 }) p.Windows.Add(new[] { 2, u, .437, .130, .150 }); foreach (double u in new[] { -1.20, -.40, .40, 1.20 }) p.Windows.Add(new[] { 3, u, .437, .130, .150 });
            foreach (double w in new[] { -1.35, -.65 }) p.Windows.Add(new[] { 0, w, .437, .130, .150 }); Lay(p); p.Lime = LIMES[1]; return p;
        }
    }

    public static partial class Herds
    {
        static readonly double[] SLATED = { .022, .070, .055 }, CHALKED = { .860, .860, .800 }, DESKWOOD = { .560, .330, .130 };
        static readonly double[][] COVERS = { new[] { .560, .090, .070 }, new[] { .050, .260, .300 }, new[] { .760, .460, .070 }, new[] { .120, .300, .120 }, new[] { .130, .160, .420 }, new[] { .420, .160, .300 } };

        static void Classthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 900; int k = 0; foreach (double u in Rooms.DESKU) foreach (double w in Rooms.DESKW) Schooldesk(m, u, w, seed + 20 * k++); Tiledstove(m, p, Rooms.STOVED[0], Rooms.STOVED[1], seed + 200); Mastertable(m, seed + 230); Roomlamp(m, p); Abacus(m, C(-1.44, 0, .540), .45, seed + 260); Bookcase(m, p, seed + 280);
            Plaited(m, Rooms.RUGGED[0], Rooms.RUGGED[1], 2.05, new[] { ROOMROSE, SHEETED, Lit(LAGOON, 1.5), SHEETED, ROOMOCHRE, Lit(LAGOON, 1.5), ROOMROSE }); foreach (var (x, z, dye) in new[] { (.960, .300, ROOMOCHRE), (1.060, .520, Lit(LAGOON, 1.5)) }) Pleasures.Cushion(m, x, .008, z, .062, .058, dye, seed + x);
            // bricks: a tower, a gate, some that lie about
            double bx = Rooms.BRICKS[0], bz = Rooms.BRICKS[1]; double[][] dyes = { ROOMROSE, LAGOON, ROOMOCHRE, C(.200, .420, .130) }; void Brick(double x, double y, double z, double hx, double hy, double hz, int q) => Beam(m, C(bx + x, .008 + y, bz + z), C(hx, hy, hz), dyes[q % 4], seed + 300 + q, 1, .5);
            Brick(0, .018, 0, .018, .018, .018, 0); Brick(.004, .054, -.002, .018, .018, .018, 1); Brick(-.003, .090, .002, .018, .018, .018, 2); Brick(.002, .120, 0, .012, .012, .012, 3); Brick(-.060, .024, .060, .012, .024, .012, 5); Brick(.010, .024, .066, .012, .024, .012, 6); Brick(-.025, .058, .063, .050, .010, .013, 4); Brick(.075, .012, .030, .024, .012, .012, 7); Brick(-.085, .012, -.020, .012, .012, .024, 9);
            // a mat before the door, a watering can by the window
            Doormat(m, C(p.Door, .0005, p.B - .062), .105, .050, p.Seed); Turn(m, new[,] { { 0, 0 }, { .026, 0 }, { .028, .006 }, { .024, .046 }, { .020, .050 }, { .016, .049 }, { 0, .044 } }, 16, (q, w) => q > 4 ? Lit(LAGOON, .5) : LAGOON, C(1.500, 0, -.640)); m.Stick(new[] { C(1.478, .014, -.640), C(1.452, .040, -.640), C(1.440, .056, -.640) }, new[] { .0060, .0040, .0036 }, LAGOON, t => 1, 7); m.Stick(new[] { C(1.522, .012, -.640), C(1.546, .032, -.640), C(1.522, .056, -.640), C(1.500, .066, -.640), C(1.486, .050, -.640) }, Even(5, .0030), Lit(LAGOON, .8), t => 1, 6);
        }

        // a desk for two with its bench: its top slopes to those who sit at it (at +u), below a shelf for the satchels; copybooks, a book, an inkwell with a pen
        static void Schooldesk(Sculpt m, double u, double w, int seed)
        {
            const double HALF = .168, NEAR = .180, FAR = .200; double tone = .92 + .16 * Sculpt.Dice(seed, 1); var wood = Lit(DESKWOOD, tone); foreach (int e in new[] { -1, 1 })
            {
                double z = w + e * (HALF - .018); Beam(m, C(u, .092, z), C(.018, .092, .0080), Lit(wood, .82), seed + e, 1, .3); Beam(m, C(u, .008, z), C(.058, .008, .0100), Lit(wood, .74), seed + 3 + e, 1, .4); Beam(m, C(u + .078, .009, z), C(.110, .006, .0085), Lit(wood, .70), seed + 5 + e, 1, .3);
                Beam(m, C(u + Rooms.BENCHED, .060, z), C(.024, .048, .0080), Lit(wood, .82), seed + 7 + e, 1, .3); m.Stick(new[] { C(u + Rooms.BENCHED + .034, .104, z), C(u + Rooms.BENCHED + .044, .180, z), C(u + Rooms.BENCHED + .050, .226, z) }, new[] { .0080, .0075, .0060 }, Lit(wood, .82), t => 1, 6);
            }
            double Top(double x) => NEAR + (FAR - NEAR) * (.062 - x) / .124; var up = Sculpt.Unit(C(FAR - NEAR, .124, 0)); Posed(m, C(u, Top(0) + .002, w), up, C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0660, .0070, HALF), Lit(wood, 1.12), seed + 11, 2, .3));      // (its own x runs along -u)
            Beam(m, C(u - .072, FAR + .0035, w), C(.0130, .0060, HALF), Lit(wood, 1.05), seed + 12, 2, .3); Beam(m, C(u - .012, .128, w), C(.040, .0050, HALF - .022), Lit(wood, .70), seed + 13, 2, .2); Beam(m, C(u - .054, .112, w), C(.0040, .040, HALF - .022), Lit(wood, .78), seed + 14, 2, .2);
            Beam(m, C(u + Rooms.BENCHED, .1130, w), C(.0340, .0060, HALF), Lit(wood, 1.05), seed + 15, 2, .3); foreach (double h in new[] { .172, .212 }) Beam(m, C(u + Rooms.BENCHED + .0385 + (h - .172) * .17, h, w), C(.0045, .0125, HALF), Lit(wood, 1.05), seed + 16, 2, .3);
            Turn(m, new[,] { { 0, 0 }, { .0085, 0 }, { .0095, .0050 }, { .0070, .0110 }, { .0074, .0130 }, { .0048, .0130 }, { 0, .0100 } }, 12, (k, a) => k > 4 ? C(.02, .03, .10) : CHINA, C(u - .072, FAR + .0090, w)); m.Stick(new[] { C(u - .071, FAR + .0160, w), C(u - .082, FAR + .0520, w + .012) }, new[] { .0014, .0024 }, ROOMROSE, t => 1, 5);
            foreach (int e in new[] { -1, 1 })
            {
                double z = w + e * Rooms.PAIR, turn = .16 * (Sculpt.Dice(seed + e, 21) - .5); double[] On(double x, double s, double high) { double c = Math.Cos(turn), n = Math.Sin(turn), a = x * c - s * n, b = x * n + s * c; return Plus(C(u + .012 + a, Top(.012 + a) + .0095, z + b), up, high); }
                foreach (int s in new[] { -1, 1 }) { int f = m.Count; foreach (double x in new[] { -.032, .032 }) foreach (double y in new[] { 0.0, .025, .050 }) m.Corner(On(x, s * y, .0008 + .0030 * Math.Sin(Math.PI * Math.Min(1, y / .040)) * (y < .049 ? 1 : 0)), up, SHEETED, y == 0 ? .80 : 1.06); for (int i = 0; i < 2; i++) { int a = f + i, b = f + 3 + i; if (s > 0) { m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); } else { m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } } }
                for (int k = 0; k < 5; k++) for (int s = -1; s <= 1; s += 2) { if (s > 0 && k > 1 + (int)(3 * Sculpt.Dice(seed + e, 22))) continue; double x = -.023 + .011 * k; m.Stick(new[] { On(x, s * .009, .0040), On(x, s * (.030 + .010 * Sculpt.Dice(seed + k, 23 + s)), .0044) }, Even(2, .0008), C(.10, .14, .40), t => 1, 3); }
                if (Sculpt.Dice(seed + e, 24) < .6) { var c = COVERS[(seed / 20 + e + 2) % COVERS.Length]; double bz = z + e * .060; Beam(m, C(u - .034, Top(-.034) + .0150, bz), C(.0200, .0052, .0145), c, seed + 25 + e, 1, .3); Beam(m, C(u - .0325, Top(-.034) + .0150, bz), C(.0195, .0036, .0150), CHINA, seed + 27 + e, 1, .1); }
                var bag = COVERS[(seed / 20 * 2 + e + 3) % COVERS.Length]; if (Sculpt.Dice(seed + e, 28) < .7) { Beam(m, C(u - .012, .1490, z), C(.0300, .0170, .0420), Lit(bag, .8), seed + 29 + e, 1, .7); Beam(m, C(u + .0195, .1540, z), C(.0030, .0105, .0380), Lit(bag, 1.1), seed + 31 + e, 1, .5); }
            }
        }

        // the teacher's table: a cloth, a globe, a heap of copybooks, a bell, a vase; its chair stands at the wall
        static void Mastertable(Sculpt m, int seed)
        {
            double u = Rooms.MASTER[0], w = Rooms.MASTER[1]; const double TOP = .232; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0090, 0 }, { .0130, .0100 }, { .0100, .0300 }, { .0125, .1200 }, { .0100, .1500 }, { .0140, .1720 }, { .0140, .2220 } }, 9, (k, a) => Lit(OAKEN, 1.1), C(u + s * .058, 0, w + e * .128));
            Beam(m, C(u, .206, w), C(.062, .0180, .134), Lit(OAKEN, 1.05), seed, 2, .3); Beam(m, C(u, TOP - .0060, w), C(.078, .0060, .154), Lit(HONEYWOOD, .95), seed + 1, 2, .4); foreach (double x in new[] { -.045, .045 }) Beam(m, C(u - .0635, .206, w + x), C(.0025, .0130, .0360), Lit(HONEYWOOD, .8), seed + 2, 2, .3);
            // the chair
            double c = u - .150; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(c + s * .040, 0, w + e * .040), C(c + s * .036, .114, w + e * .036) }, new[] { .0075, .0085 }, Lit(OAKEN, 1.1), t => 1, 7); Beam(m, C(c, .1170, w), C(.046, .0060, .046), Lit(HONEYWOOD, .9), seed + 3, 2, .5); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(c - .040, .118, w + e * .038), C(c - .050, .260, w + e * .036) }, new[] { .0080, .0060 }, Lit(OAKEN, 1.1), t => 1, 7); foreach (double y in new[] { .190, .240 }) Beam(m, C(c - .046 - (y - .19) * .07, y, w), C(.0040, .0140, .036), Lit(HONEYWOOD, .9), seed + 4, 2, .4);
            Earthglobe(m, C(u + .020, TOP, w + .104), .036, seed + 5); for (int k = 0; k < 6; k++) Beam(m, C(u + .006 + .004 * (Sculpt.Dice(k, seed) - .5), TOP + .0030 + .0056 * k, w - .010 + .006 * (Sculpt.Dice(k, seed + 1) - .5)), C(.0290, .0026, .0220), COVERS[k * 2 % COVERS.Length], seed + 6 + k, 1, .2); Beam(m, C(u - .048, TOP + .0012, w + .004), C(.0230, .0012, .0320), SHEETED, seed + 13, 1, .1); m.Stick(new[] { C(u - .044, TOP + .0050, w + .030), C(u - .056, TOP + .0050, w + .002) }, new[] { .0022, .0012 }, ROOMROSE, t => 1, 5);
            Turn(m, new[,] { { .0170, 0 }, { .0180, .0020 }, { .0130, .0080 }, { .0110, .0180 }, { .0060, .0230 }, { .0030, .0240 }, { .0040, .0400 }, { .0055, .0440 }, { 0, .0480 } }, 14, (k, a) => k > 4 ? Lit(OAKEN, 1.4) : GILDING, C(u - .040, TOP, w + .066));
        }
        // a globe on its foot, tilted as the earth is: seas and lands
        static void Earthglobe(Sculpt m, double[] at, double r, int seed)
        {
            Turn(m, new[,] { { 0, 0 }, { r * .80, 0 }, { r * .84, r * .10 }, { r * .30, r * .22 }, { r * .16, r * .44 }, { 0, r * .46 } }, 16, (k, a) => Lit(OAKEN, 1.2), at); var mid = C(at[0], at[1] + r * 1.62, at[2]); var axis = Sculpt.Unit(C(0, 1, .42)); var side = C(1, 0, 0); var third = Rounding.Cross(axis, side);
            double Land(double x, double y, double z) => Math.Sin(x * 3.1 + 1.2) * Math.Cos(y * 2.7 - .4) + .7 * Math.Sin(z * 4.3 + x * 2.0) + .35 * Math.Sin(y * 7 + z * 5); const int A = 28, B = 18; int f = m.Count; for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { double b = Math.PI * j / B, a = 2 * Math.PI * i / A, s = Math.Sin(b); var n = Plus(Plus(Lit(axis, Math.Cos(b)), side, s * Math.Cos(a)), third, s * Math.Sin(a)); double l = Land(n[0], n[1], n[2]); m.Corner(Plus(mid, n, r), n, Math.Abs(Math.Cos(b)) > .93 ? CHINA : l > .45 ? l > 1.0 ? C(.72, .52, .20) : C(.22, .46, .12) : Mix(C(.050, .240, .480), C(.110, .400, .560), Ease(-.2, .45, l))); }
            for (int j = 0; j < B; j++) for (int i = 0; i < A; i++) { int a = f + j * (A + 1) + i, b = a + A + 1; m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); }
            var arc = new double[11][]; for (int k = 0; k <= 10; k++) { double b = Math.PI * k / 10; arc[k] = Plus(Plus(mid, axis, r * 1.13 * Math.Cos(b)), third, r * 1.13 * Math.Sin(b)); } m.Stick(arc, Even(11, r * .055), GILDING, t => 1, 6); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { Plus(mid, axis, e * r * .98), Plus(mid, axis, e * r * 1.18) }, Even(2, r * .045), GILDING, t => 1, 6); m.Stick(new[] { C(at[0], at[1] + r * .40, at[2]), Plus(Plus(mid, axis, -r * .80), third, r * .80) }, Even(2, r * .08), GILDING, t => 1, 6);
        }

        // a standing frame with beads on eight wires
        static void Abacus(Sculpt m, double[] at, double turn, int seed) => Posed(m, at, C(0, 1, 0), C(Math.Cos(turn), 0, -Math.Sin(turn)), q =>
        {
            foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * .120, .185, 0), C(.0090, .185, .0090), Lit(HONEYWOOD, .95), seed + s, 1, .3); Beam(q, C(s * .120, .008, 0), C(.0120, .0080, .0560), Lit(HONEYWOOD, .8), seed + 3 + s, 1, .3); } foreach (double y in new[] { .070, .360 }) Beam(q, C(0, y, 0), C(.1120, .0090, .0075), Lit(HONEYWOOD, .95), seed + 5, 2, .3);
            for (int k = 0; k < 8; k++) { double y = .100 + .0325 * k; q.Stick(new[] { C(-.112, y, 0), C(.112, y, 0) }, Even(2, .0016), WROUGHT, t => 2, 4); int left = 2 + (int)(7 * Sculpt.Dice(k, seed)); for (int i = 0; i < 10; i++) { double x = i < left ? -.103 + .0145 * i : .103 - .0145 * (9 - i); Orb(q, C(x, y, 0), .0068, .0125, .0125, t => i is 4 or 5 ? DARKWOOD : k % 4 == 0 ? ROOMROSE : k % 4 == 1 ? ROOMOCHRE : k % 4 == 2 ? LAGOON : C(.200, .420, .130), 9, 6); } }
        });

        // shelves at the right wall between its windows, full of books, a model of a ship and a jar on them
        static void Bookcase(Sculpt m, Rooms.Plan p, int seed)
        {
            double back = p.A - .006, u = back - .042, w = Rooms.BOOKS[1]; const double H = .500, HALF = .190; foreach (int e in new[] { -1, 1 }) Beam(m, C(u, H / 2, w + e * HALF), C(.0440, H / 2, .0070), Lit(OAKEN, 1.1), seed + e, 1, .2); Beam(m, C(back - .003, H / 2, w), C(.0030, H / 2, HALF), Lit(OAKEN, .7), seed + 2, 1, .1); double[] shelves = { .030, .185, .335, H }; foreach (double y in shelves) Beam(m, C(u, y, w), C(.0450, .0060, HALF + (y == H ? .012 : -.006)), Lit(OAKEN, y == H ? 1.25 : 1.1), seed + 3, 2, .3);
            for (int r = 0; r < 3; r++) { double z = w - HALF + .012; int k = 0; while (z < w + HALF - .030) { double thick = .0055 + .0060 * Sculpt.Dice(k, seed + 10 + r), high = .040 + .020 * Sculpt.Dice(k, seed + 20 + r), y = shelves[r] + .006; if (Sculpt.Dice(k, seed + 30 + r) < .10) { z += .030; k++; continue; } bool leans = Sculpt.Dice(k, seed + 40 + r) < .10; var c = COVERS[(int)(COVERS.Length * Sculpt.Dice(k, seed + 50 + r)) % COVERS.Length]; double own = z + thick + (leans ? .010 : 0); Posed(m, C(u - .006, y, own), Sculpt.Unit(C(0, 1, leans ? -.30 : 0)), C(1, 0, 0), q => { Beam(q, C(0, high, 0), C(thick - .0006, high, .0290), Lit(c, .85 + .3 * Sculpt.Dice(k, seed + 60 + r)), seed + 70 + k, 1, .25); Beam(q, C(0, high * 1.60, -.0292), C(thick - .0002, .0030, .0006), GILDING, seed + 71, 1, 0); }); z += 2 * thick + (leans ? .022 : .0006); k++; } }
            Earthglobe(m, C(u, H + .006, w - .120), .040, seed + 80); Ornaments.Put(m, q => Potjug(q, 1), C(u - .024, H + .006, w + .130), .56); for (int k = 0; k < 6; k++) { double a = k * 2.4, r = .010 + .0050 * k; Keepflower(m, u - .034 + .6 * r * Math.Cos(a), H + .130 + .022 * Sculpt.Dice(k, seed), w + .130 + r * Math.Sin(a), .0150, k % 2 == 0 ? PETALSUN : PETALMILK, seed + k); } for (int k = 0; k < 3; k++) Beam(m, C(u, H + .0125 + .013 * k, w + .010 + .004 * k), C(.0310 - .003 * k, .0062, .0440 - .004 * k), COVERS[(k * 2 + 1) % COVERS.Length], seed + 90 + k, 1, .2);
        }

        // a round stove of white and blue tiles up to where the walls end, an iron door with the fire behind it
        static void Tiledstove(Sculpt m, Rooms.Plan p, double x, double z, int seed)
        {
            const double R = .112; var foot = C(x, 0, z); Turn(m, new[,] { { 0, 0 }, { R + .020, 0 }, { R + .020, .022 }, { R + .006, .030 }, { R, .034 } }, 28, (k, w) => k < 3 ? Lit(BRICKSHIRT, .55) : STOVEWHITE, foot); const int N = 12, ROWS = 7; double high = (Rooms.TALL - .050 - .034) / ROWS;
            for (int r = 0; r < ROWS; r++) for (int k = 0; k < N; k++)
            {
                double a = 2 * Math.PI * (k + .5 * (r % 2)) / N, y = .034 + high * (r + .5); if (r is 0 or 1 && Math.Abs(Stroll.Wrap(a)) < .30) continue; int own = k + r * N; bool blue = (k + r) % 3 == 0; var n = C(Math.Sin(a), 0, Math.Cos(a)); Posed(m, C(x + n[0] * (R - .004), y, z + n[2] * (R - .004)), n, C(0, 1, 0), q =>
                {
                    Beam(q, C(0, 0, 0), C(Math.Sin(Math.PI / N) * R - .0009, .0060, high / 2 - .0009), blue ? Lit(LAGOON, 1.35) : STOVEWHITE, seed + own, 1, .12); var c = blue ? CHINA : Lit(LAGOON, 1.1); for (int i = 0; i < 4; i++) { double w = Math.PI / 4 + Math.PI * i / 2; Dab(q, C(.0100 * Math.Cos(w), .0064, .0100 * Math.Sin(w)), C(0, 1, 0), .0062, c); } Dab(q, C(0, .0066, 0), C(0, 1, 0), .0042, ROOMOCHRE);
                });
            }
            Turn(m, new[,] { { R - .012, .030 }, { R - .012, Rooms.TALL - .055 }, { R + .012, Rooms.TALL - .048 }, { R + .016, Rooms.TALL - .030 }, { R + .006, Rooms.TALL - .020 }, { R - .004, Rooms.TALL - .012 }, { 0, Rooms.TALL - .010 } }, 28, (k, w) => k < 1 ? Lit(STOVEWHITE, .55) : STOVEWHITE, foot);
            Beam(m, C(x, .112, z + R - .006), C(.040, .052, .0080), Lit(WROUGHT, 1.3), seed + 90, 1, .4); int f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(C(x + s * .026, .118 + e * .026, z + R + .0024), C(0, 0, 1), e < 0 ? GLOWING : Mix(C(.340, .060, .015), ASHY, .4)); m.Face(f, f + 2, f + 1); m.Face(f + 1, f + 2, f + 3);
            for (int k = -1; k <= 1; k++) { m.Stick(new[] { C(x + .013 * k, .094, z + R + .0030), C(x + .010 * k + .002, .108 + .006 * (k & 1), z + R + .0036), C(x + .008 * k, .124 + .008 * (k & 1), z + R + .0030) }, new[] { .0060, .0050, .0004 }, k == 0 ? LAMPGLASS : ROOMFLAME, t => 1, 6); m.Stick(new[] { C(x + .014 * k, .090, z + R + .0055), C(x + .014 * k, .146, z + R + .0055) }, Even(2, .0018), WROUGHT, t => 1.4, 4); } Beam(m, C(x, .012, z + R + .050), C(.070, .0030, .046), Lit(WROUGHT, 1.2), seed + 92, 1, .3);
            for (int k = 0; k < 5; k++) { double w = x + R + .070 + .030 * (k % 3) - (k > 2 ? -.015 : 0), h = .0155 + (k > 2 ? .027 : 0); m.Stick(new[] { C(w, h, z - .050), C(w + .003, h, z + .060) }, Even(2, .0145), Lit(OAKEN, .8 + .6 * Sculpt.Dice(k, seed)), t => 1, 8); Disc3(m, C(w + .003, h, z + .0606), .0128, Lit(HONEYWOOD, 1.7)); }
        }

        // what hangs on the walls of the class: the blackboard with the letters above it, a map of the islands, the children's pictures, hooks with coats and caps by the door
        static void Classhangings(Sculpt m, Rooms.Plan p, int side, double[] dye)
        {
            int seed = p.Seed + 700 + side; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d);
            if (side == 1)
            {
                Wallbeam(m, p, side, 0, .385, .006, .430, .140, .0050, SLATED, seed, 1, .05); foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, side, e * .437, .385, .008, .0090, .156, .0090, Lit(OAKEN, 1.2), seed + e, 2, .3); Wallbeam(m, p, side, 0, .385 + e * .148, .008, .446, .0090, .0090, Lit(OAKEN, 1.2), seed + 3 + e, 2, .3); } Wallbeam(m, p, side, 0, .229, .020, .430, .0045, .0170, Lit(OAKEN, 1.3), seed + 6, 2, .3);
                foreach (var (s, c) in new[] { (.10, CHALKED), (.13, CHALKED), (-.18, ROOMOCHRE), (.21, ROOMROSE) }) m.Stick(new[] { W(s, .2365, .020), W(s + .020, .2365, .024) }, Even(2, .0036), c, t => 1, 6); Wallbeam(m, p, side, -.300, .2420, .022, .0260, .0080, .0120, ROOMTEAL, seed + 7, 1, .5);
                // chalk: s runs to the front, that is to the left for whoever looks at the board; X: from its left edge to the right
                double[] P(double x, double y) => W(-x, .385 + y, .0125); void Chalk(double[] c, params double[][] at) => m.Stick(at, Even(at.Length, .0041), c, t => 1.05, 4); void Line(double x, double y, string s) { foreach (char ch in s) { foreach (var stroke in Script(ch)) { var at = new double[stroke.Length / 2][]; for (int k = 0; k < at.Length; k++) at[k] = P(x + stroke[2 * k] * .0104, y + stroke[2 * k + 1] * .0104); Chalk(CHALKED, at); } x += .055; } }
                if ((p.Taste & 7) is int topic && topic > 0 && topic < 4) Boardpicture(topic, P, Chalk, Line); else
                {
                Line(-.400, .058, "ТЕРРА"); Line(-.400, -.018, "2+3=5"); Line(-.400, -.094, "7-4="); Chalk(CHALKED, P(-.120, .118), P(-.121, 0), P(-.120, -.118));
                // a house, the sun, a boat on the waves
                Chalk(CHALKED, P(-.070, -.080), P(-.070, -.015), P(.030, -.015), P(.030, -.080), P(-.070, -.080)); Chalk(ROOMROSE, P(-.085, -.018), P(-.020, .045), P(.045, -.018)); Chalk(CHALKED, P(-.030, -.080), P(-.030, -.045), P(-.008, -.045), P(-.008, -.080)); var sun = new double[13][]; for (int k = 0; k <= 12; k++) { double a = Math.PI * k / 6; sun[k] = P(.110 + .022 * Math.Cos(a), .070 + .022 * Math.Sin(a)); } Chalk(ROOMOCHRE, sun); for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4 + .2; Chalk(ROOMOCHRE, P(.110 + .031 * Math.Cos(a), .070 + .031 * Math.Sin(a)), P(.110 + .044 * Math.Cos(a), .070 + .044 * Math.Sin(a))); }
                Chalk(CHALKED, P(.190, -.030), P(.210, -.060), P(.290, -.060), P(.315, -.030), P(.190, -.030)); Chalk(CHALKED, P(.250, -.030), P(.250, .060)); Chalk(CHALKED, P(.256, .055), P(.300, -.015), P(.256, -.015)); for (int r = 0; r < 2; r++) { var wave = new double[17][]; for (int k = 0; k <= 16; k++) wave[k] = P(.120 + .014 * k, -.075 - .018 * r + .005 * Math.Sin(k * 1.6 + r)); Chalk(Lit(LAGOON, 2.2), wave); }
                }
                for (int k = 0; k < 12; k++) { double s = .418 - .076 * k; int f = m.Count; var c = k % 3 == 0 ? Lit(ROOMROSE, 1.2) : k % 3 == 1 ? CHINA : Lit(LAGOON, 1.7); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Corner(W(s + a * .030, .578 + b * .026, .0030), Inward(side), c); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); foreach (var stroke in Script("АБВГДЕЖЗИКЛМ"[k])) { var at = new double[stroke.Length / 2][]; for (int i = 0; i < at.Length; i++) at[i] = W(s - (stroke[2 * i] - 1.9) * .0088, .578 + (stroke[2 * i + 1] - 2.5) * .0074, .0042); m.Stick(at, Even(at.Length, .0036), k % 3 == 1 ? DARKWOOD : CHINA, t => 1, 4); } }
                return;
            }
            if (side == 3) { Wallmap(m, p, -.800, .420, .200, .120, seed); foreach (double e in new[] { -.030, .150 }) Childsheet(m, W(e, .440, .0022), Inward(side), .046, .034, seed + (int)(e * 100)); return; }
            if (side == 0) { foreach (double e in new[] { -.130, .130 }) Childsheet(m, W(e, .575, .0022), Inward(side), .040, .026, seed + (int)(e * 90)); return; }
            // hooks by the door: coats, caps and a scarf
            Wallbeam(m, p, side, .400, .455, .006, .150, .0130, .0060, Lit(OAKEN, 1.2), seed, 2, .4); for (int k = 0; k < 5; k++) { double s = .280 + .060 * k; m.Stick(new[] { W(s, .455, .012), W(s, .447, .028), W(s, .455, .034) }, Even(3, .0028), GILDING, t => 1, 6); var c = COVERS[(k * 2 + 1) % COVERS.Length]; if (k == 4) { Turn(m, new[,] { { .0300, 0 }, { .0310, .0040 }, { .0240, .0060 }, { .0220, .0180 }, { .0120, .0260 }, { 0, .0270 } }, 14, (i, a) => i < 3 ? Lit(c, .8) : c, W(s, .436, .036)); continue; } Sail(m, 10, 8, (a, t) => { double wide = .011 + .019 * Ease(0, .35, t) + .004 * t, v = a * 2 - 1; return W(s + wide * v, .450 - (.115 + .02 * (k % 2)) * t, .018 + .010 * (1 - v * v) * Ease(0, .4, t) + .003 * Math.Sin(a * 14 + k)); }, (a, t) => .0016, (a, t, up) => t > .90 ? Lit(c, 1.35) : Math.Abs(a - .5) < .05 ? Lit(c, .7) : c); }
            foreach (double e in new[] { -.330, -.460 }) Childsheet(m, W(e, .430, .0022), Inward(side), .040, .034, seed + (int)(e * 100));
        }
        // letters and digits in a box of 4 by 5, as strokes
        static double[][] Script(char c) => c switch
        {
            'А' => new[] { new double[] { 0, 0, 2, 5, 4, 0 }, new double[] { .8, 2, 3.2, 2 } }, 'Б' => new[] { new double[] { 3.6, 5, 0, 5, 0, 0, 2.6, 0, 3.6, .8, 3.6, 2, 2.6, 2.8, 0, 2.8 } }, 'В' => new[] { new double[] { 0, 0, 0, 5, 2.4, 5, 3.2, 4.3, 3.2, 3.4, 2.4, 2.7, 0, 2.7 }, new double[] { 2.4, 2.7, 3.6, 2, 3.6, .8, 2.6, 0, 0, 0 } }, 'Г' => new[] { new double[] { 0, 0, 0, 5, 3.4, 5 } },
            'Д' => new[] { new double[] { 0, -.8, 0, 0, 4, 0, 4, -.8 }, new double[] { .6, 0, 1.4, 5, 3.4, 5, 3.4, 0 } }, 'Е' => new[] { new double[] { 3.4, 5, 0, 5, 0, 0, 3.4, 0 }, new double[] { 0, 2.6, 2.8, 2.6 } }, 'Ж' => new[] { new double[] { 2, 0, 2, 5 }, new double[] { 0, 0, 2, 2.6, 0, 5 }, new double[] { 4, 0, 2, 2.6, 4, 5 } }, 'З' => new[] { new double[] { .2, 4.3, 1.2, 5, 2.6, 5, 3.4, 4.2, 3.2, 3.2, 2, 2.7, 3.4, 2.1, 3.6, .9, 2.6, 0, 1.2, 0, .1, .8 } },
            'И' => new[] { new double[] { 0, 5, 0, 0, 3.6, 5, 3.6, 0 } }, 'К' => new[] { new double[] { 0, 0, 0, 5 }, new double[] { 3.4, 5, 0, 2.5, 3.6, 0 } }, 'Л' => new[] { new double[] { 0, 0, 1.4, 5, 3.6, 5, 3.6, 0 } }, 'М' => new[] { new double[] { 0, 0, .4, 5, 2, 2, 3.6, 5, 4, 0 } }, 'Т' => new[] { new double[] { 0, 5, 4, 5 }, new double[] { 2, 5, 2, 0 } }, 'Р' => new[] { new double[] { 0, 0, 0, 5, 2.6, 5, 3.5, 4.2, 3.5, 3.2, 2.6, 2.4, 0, 2.4 } },
            'Н' => new[] { new double[] { 0, 0, 0, 5 }, new double[] { 3.6, 0, 3.6, 5 }, new double[] { 0, 2.6, 3.6, 2.6 } }, 'О' => new[] { new double[] { 1.2, 0, 2.6, 0, 3.7, 1.3, 3.7, 3.7, 2.6, 5, 1.2, 5, .1, 3.7, .1, 1.3, 1.2, 0 } }, 'Ы' => new[] { new double[] { 0, 5, 0, 0, 1.6, 0, 2.4, .7, 2.4, 1.8, 1.6, 2.6, 0, 2.6 }, new double[] { 3.8, 0, 3.8, 5 } },
            '2' => new[] { new double[] { .2, 4, 1.2, 5, 2.6, 5, 3.4, 4, 3, 2.8, .2, 0, 3.6, 0 } }, '3' => new[] { new double[] { .2, 5, 3.2, 5, 1.6, 3, 3, 2.6, 3.5, 1.4, 2.6, 0, 1, 0, .1, .8 } }, '4' => new[] { new double[] { 2.8, 0, 2.8, 5, 0, 1.6, 3.8, 1.6 } }, '5' => new[] { new double[] { 3.4, 5, .6, 5, .4, 2.8, 2.2, 3.1, 3.5, 2.2, 3.5, 1, 2.4, 0, 1, 0, .1, .7 } }, '7' => new[] { new double[] { .2, 5, 3.6, 5, 1.4, 0 } },
            '+' => new[] { new double[] { .6, 2.5, 3.4, 2.5 }, new double[] { 2, 1.1, 2, 3.9 } }, '-' => new[] { new double[] { .6, 2.5, 3.4, 2.5 } }, '=' => new[] { new double[] { .6, 3.2, 3.4, 3.2 }, new double[] { .6, 1.8, 3.4, 1.8 } }, _ => new double[0][]
        };
        // a child's picture on a sheet with a coloured edge: a house, the sun, a tree or a boat in thick paint
        static void Childsheet(Sculpt m, double[] at, double[] n, double wide, double high, int seed) => Posed(m, at, n, C(0, 1, 0), q =>
        {
            void Box(double x0, double y0, double x1, double y1, double lift, double[] c) { int f = q.Count; foreach (double x in new[] { x0, x1 }) foreach (double y in new[] { y0, y1 }) q.Corner(C(x, lift, -y), C(0, 1, 0), c); q.Face(f, f + 2, f + 1); q.Face(f + 1, f + 2, f + 3); }
            int kind = (int)(3 * Sculpt.Dice(seed, 5)); Box(-wide, -high, wide, high, 0, COVERS[(seed & 1023) % COVERS.Length]); Box(-wide * .90, -high * .88, wide * .90, high * .88, .0006, kind == 2 ? C(.42, .66, .78) : C(.62, .78, .84)); Box(-wide * .90, -high * .88, wide * .90, -high * .35, .0010, kind == 2 ? C(.10, .34, .52) : C(.30, .52, .16)); Dab(q, C(wide * .60, .0014, -high * .55), C(0, 1, 0), high * .22, PETALSUN);
            if (kind == 2) { Box(-wide * .45, -high * .42, wide * .25, -high * .22, .0016, ROOMROSE); Box(-wide * .14, -high * .22, -wide * .08, high * .50, .0016, DARKWOOD); int f = q.Count; q.Corner(C(-wide * .06, .0018, -high * .48), C(0, 1, 0), CHINA); q.Corner(C(-wide * .06, .0018, high * .12), C(0, 1, 0), CHINA); q.Corner(C(wide * .22, .0018, high * .12), C(0, 1, 0), CHINA); q.Face(f, f + 1, f + 2); }
            else { Box(-wide * .55, -high * .40, -wide * .02, high * .10, .0016, kind == 0 ? ROOMOCHRE : CHINA); int f = q.Count; q.Corner(C(-wide * .66, .0018, -high * .08), C(0, 1, 0), ROOMROSE); q.Corner(C(wide * .09, .0018, -high * .08), C(0, 1, 0), ROOMROSE); q.Corner(C(-wide * .28, .0018, -high * .52), C(0, 1, 0), ROOMROSE); q.Face(f, f + 1, f + 2); Box(wide * .34, -high * .45, wide * .42, high * .05, .0016, DARKWOOD); Dab(q, C(wide * .38, .0018, -high * .16), C(0, 1, 0), high * .30, C(.12, .36, .10)); }
        });
        // a map of the islands on a roll: the sea, lands with a yellow shore, a compass
        static void Wallmap(Sculpt m, Rooms.Plan p, double s0, double y0, double hs, double hy, int seed)
        {
            double Land(double a, double b) { double r = 1e9; foreach (var (x, y, w, h) in new[] { (-.35, .05, .34, .42), (.10, -.30, .30, .26), (.52, .30, .26, .30), (-.62, -.55, .18, .18), (.62, -.50, .16, .20) }) r = Math.Min(r, Math.Sqrt((a - x) * (a - x) / (w * w) + (b - y) * (b - y) / (h * h)) + .10 * Math.Sin(a * 17 + b * 11) + .07 * Math.Sin(b * 23 - a * 9)); return r; }
            Wallpiece(m, p, 3, s0 - hs, s0 + hs, y0 - hy, y0 + hy, .0040, (s, y) => { double a = (s - s0) / hs, b = (y - y0) / hy, l = Land(a, b); return Math.Max(Math.Abs(a), Math.Abs(b) * .98) > .95 ? C(.78, .66, .42) : l < .70 ? Mix(C(.24, .46, .15), C(.46, .56, .22), Ease(.2, .7, l)) : l < 1.0 ? C(.82, .66, .32) : Mix(C(.36, .66, .70), C(.14, .42, .56), Ease(1.0, 1.5, l)); }, .0085);
            foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { Onwall(p, 3, s0 - hs - .016, y0 + e * hy, .007), Onwall(p, 3, s0 + hs + .016, y0 + e * hy, .007) }, Even(2, .0070), Lit(OAKEN, 1.2), t => 1, 8); foreach (int q in new[] { -1, 1 }) Orb(m, Onwall(p, 3, s0 + q * (hs + .018), y0 + e * hy, .007), .0095, .0095, .0095, t => GILDING, 9, 6); } var c = new[] { s0 + hs * .02, y0 + hy * .60 }; for (int k = 0; k < 4; k++) { double a = Math.PI * k / 2, r = .026; int f = m.Count; foreach (var (x, y) in new[] { (Math.Sin(a) * r, Math.Cos(a) * r), (Math.Sin(a + .8) * r * .24, Math.Cos(a + .8) * r * .24), (Math.Sin(a - .8) * r * .24, Math.Cos(a - .8) * r * .24) }) m.Corner(Onwall(p, 3, c[0] + x, c[1] + y, .0052), Inward(3), k == 0 ? ROOMROSE : DARKWOOD); m.Face(f, f + 2, f + 1); }
        }
    }

    public sealed partial class HouseLife
    {
        // a lesson: Spots[0] is the teacher's at the blackboard. Whoever goes to a desk walks along the way between the rows and in behind the bench
        void Lessons(out double doorU, out double doorW)
        {
            doorU = .080; doorW = P.B - .075; Aisle = 0; const double HALF = Math.PI / 2;
            void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = true, string place = "", double beat = 7) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Child = child, Grown = !child, Place = place, Beat = beat });
            var T = Rooms.MASTER; Add("объясняет урок", -1.350, .270, HALF, Figure.Stance.Stand, Figure.Hands.Talk, child: false, place: "board"); Add("проверяет тетради", T[0] - .150, T[1], HALF, Figure.Stance.Sit, Figure.Hands.Hold, .123, T[0] - .150, T[1] + .230, false, "table"); Add("смотрит, как пишут", -.385, -.030, Math.PI, Figure.Stance.Stand, Figure.Hands.Down, child: false); Add("показывает острова на карте", -.795, -.640, .5, Figure.Stance.Stand, Figure.Hands.Talk, child: false);
            string[] busy = { "пишет в тетради", "решает примеры", "учит буквы", "рисует карту острова", "читает рассказ", "слушает урок" }; int n = 0; foreach (double e in new[] { 1.0, -1.0 }) foreach (double u in Rooms.DESKU) foreach (double w in Rooms.DESKW) { Add(busy[(n * 5 + n / 6) % busy.Length], u + Rooms.BENCHED, w + e * Rooms.PAIR, -HALF, Figure.Stance.Sit, n % 6 == 5 ? Figure.Hands.Knees : Figure.Hands.Hold, .119, u + .225, w + e * Rooms.PAIR, place: "desk", beat: 5); n++; }
            Add("рисует мелом на доске", -1.480, -.200, -HALF, Figure.Stance.Stand, Figure.Hands.Up, beat: 5); Add("щёлкает на счётах", -1.335, .490, Math.Atan2(-.90, .43), Figure.Stance.Stand, Figure.Hands.Work, 0, -1.220, .400, beat: 3); Add("листает книжку", .960, .300, .6, Figure.Stance.Ground, Figure.Hands.Hold, .014, .960, .130); Add("рассматривает картинки", 1.060, .520, 2.7, Figure.Stance.Ground, Figure.Hands.Hold, .014, .850, .520);
            Add("строит башню из кубиков", 1.330, .290, 0, Figure.Stance.Ground, Figure.Hands.Hold, 0, 1.330, .150, beat: 4); Add("разглядывает глобус", 1.340, -.070, HALF, Figure.Stance.Stand, Figure.Hands.Down); Add("поливает цветы", 1.200, -.600, Math.PI, Figure.Stance.Stand, Figure.Hands.Hold); Add("греется у печки", Rooms.STOVED[0], Rooms.STOVED[1] + .210, Math.PI, Figure.Stance.Stand, Figure.Hands.Hold);
        }
        // most sit at their desks; as the roof comes off the lesson has begun. In the evening the teacher looks through the copybooks
        Spot Seat(One o, List<Spot> free)
        {
            if (!o.Child) { if (Night) return free.Find(s => s.Place == "table"); return clock < .5 || rnd.NextDouble() < .45 ? free.Find(s => s.Place == "board") ?? free[rnd.Next(free.Count)] : free[rnd.Next(free.Count)]; }
            var desks = free.FindAll(s => s.Place == "desk"); if (desks.Count > 0 && (clock < .5 || rnd.NextDouble() < .72)) return clock < .5 ? desks[0] : desks[rnd.Next(desks.Count)]; free.RemoveAll(s => s.Place == "desk"); return free.Count > 0 ? free[rnd.Next(free.Count)] : desks.Count > 0 ? desks[0] : null;
        }
        // while the teacher explains, one after another puts up a hand
        void Attend(One o)
        {
            if (Ordered > 0 && !o.Child && o.At.Place == "board" && o.Does == Orders.TOPICS[0]) o.Does = Orders.TOPICS[Math.Min(Ordered, 3)];      // step U1224
            if (o.At.Place != "desk" || !List.Exists(x => !x.Child && x.Settled && x.At.Place == "board")) return; var all = List.FindAll(x => x.Child && x.Settled && x.At.Place == "desk"); int turn = (int)Math.Floor(clock / 5); if (clock % 5 < 3.6 && all[turn * 5 % all.Count] == o) { o.Hands = Figure.Hands.Up; o.Does = "тянет руку"; }
        }
        // what the card says of a class: the teacher, one of the children, and how many there are
        string Register()
        {
            var by = new List<string>(); foreach (var o in List) if (!o.Child) by.Add(Folk.Name(o.K) + " " + o.Does); var kids = List.FindAll(o => o.Child && o.Comes <= 0); if (by.Count + kids.Count == 0) return "Дети идут на урок"; kids = kids.OrderBy(o => o.At == null || !o.Settled ? 2 : o.At.Place != "desk" || o.Hands == Figure.Hands.Up ? 0 : 1).ToList(); int told = kids.Count > 2 ? 1 : kids.Count, n = kids.Count; for (int k = 0; k < told; k++) by.Add(Doings.NameOf(kids[k].H) + " " + kids[k].Does);
            return string.Join(", ", by) + (n > told ? ". В классе " + n + (n % 100 is > 10 and < 20 || n % 10 is 0 or > 4 ? " детей" : n % 10 == 1 ? " ребёнок" : " ребёнка") : "");
        }
    }
}
