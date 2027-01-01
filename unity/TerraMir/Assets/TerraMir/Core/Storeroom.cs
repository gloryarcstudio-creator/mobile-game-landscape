// Step U1247 (Core/Rooms, Core/Storemen): a look into the store. What lies there is what the settlement has: logs at the left wall, stones in their bin, food in crates on the shelves, boards on two bearers, chairs and rolls of cloth in
// the rack on the right; the board on the left wall shows with six bars how full the store is. By the door stand the pallet on which goods come and go and the desk with the book. Between the two racks is a mouse's hole. In the room's own
// frame: u to the right, w to the front. The goods are numbered as in Core/Supplies: wood, stone, food, boards, furniture, cloth.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string STOREHOUSE = "bld_store"; public const int GOODS = 6, WOOD = 0, STONE = 1, FOOD = 2, PLANKS = 3, FURN = 4, CLOTH = 5;
        // how many pieces of each are seen when the store is full
        public static readonly int[] STACKED = { 10, 9, 9, 10, 6, 8 };
        // the logs and boards are those of the sawmill, so much smaller; what a log lies on, a board; the heights of the shelves for food and for cloth; the pallet, the desk
        public const double STACKLOG = .58, STACKBOARD = .66, LOGBEAR = .008, BOARDBEAR = .012, PALLETY = .030, DESKY = .165; public static readonly double[] FOODY = { .158, .012, .304 }, CLOTHY = { .326, .448 }, FOODU = { -.335, -.205, -.075 }, CHAIRU = { .135, .240, .345 };
        public static readonly double[] PALLETAT = { -.050, .326 }, DESKAT = { .345, .312 }, BOOKAT = { .329, DESKY, .322 }, BINSAT = { -.315, .302 }, LOGSAT = { -.281, .075 }, BOARDSAT = { .327, .045 }, MOUSEHOLE = { .040, -.372 }, CRUMBAT = { .036, -.205 }, STORECATAT = { -.070, .458, -.324 }, SORTAT = { .075, .062 }, TALLYAT = { .195, .430 };
        const double FOODW = -.325, STACKW = -.322;
        // where the k-th piece of a kind lies: u, y of its foot (a log's and a board's middle), w; how it is turned
        public static double[] Storespot(int kind, int k)
        {
            switch (kind)
            {
                case WOOD: { int row = k < 4 ? 0 : k < 7 ? 1 : k < 9 ? 2 : 3, n = 4 - row, i = k - (row == 0 ? 0 : row == 1 ? 4 : row == 2 ? 7 : 9); double r = LOGR * STACKLOG; return new[] { LOGSAT[0] + (i - (n - 1) * .5) * 2.02 * r, LOGBEAR + r + row * 1.75 * r, LOGSAT[1] + .006 * ((k * 5) % 3 - 1) }; }
                case STONE: { int row = k / 4; if (row == 2) return new[] { BINSAT[0] + .004, .098, BINSAT[1] - .003 }; double e = k % 2 == 0 ? -1 : 1, g = k % 4 < 2 ? -1 : 1; return new[] { BINSAT[0] + e * (row == 0 ? .037 : .033), row == 0 ? .008 : .054, BINSAT[1] + g * (row == 0 ? .034 : .030) }; }
                case FOOD: return new[] { FOODU[k % 3], FOODY[k / 3], FOODW };
                case PLANKS: return new[] { BOARDSAT[0] + (k % 2 == 0 ? .031 : -.031) + .002 * ((k * 7) % 3 - 1), BOARDBEAR + .0068 + .0136 * (k / 2), BOARDSAT[1] + .005 * ((k * 5) % 3 - 1) };
                case FURN: return new[] { CHAIRU[k % 3], k < 3 ? .010 : .010 + SEATY + SEATHICK, STACKW };
                default: return new[] { .1222 + .0775 * (k % 4), CLOTHY[k / 4] + .0290, STACKW };
            }
        }
        public static double Storeyaw(int kind, int k) => kind == WOOD || kind == PLANKS ? Math.PI / 2 + .03 * ((k * 3) % 3 - 1) : kind == STONE ? k * 1.3 : kind == FOOD ? .05 * ((k * 5) % 3 - 1) : kind == FURN ? k < 3 ? 0 : .5 * k : 0;
        // who takes it or puts it there stands here: u, w, which way he looks
        public static double[] Storestand(int kind, int k) => kind == WOOD ? new[] { -.095, .075, -Math.PI / 2 } : kind == STONE ? new[] { -.145, .238, -1.209 } : kind == FOOD ? new[] { FOODU[k % 3], -.165, Math.PI } : kind == PLANKS ? new[] { .195, .045, Math.PI / 2 } : new[] { kind == FURN ? CHAIRU[k % 3] : CHAIRU[(k % 4 * 3 + 1) / 4], -.165, Math.PI };
        // logs, stones, food, boards, furniture, cloth, the board on the wall: what can be touched
        public static readonly double[][] STORESIGHTS = { new[] { LOGSAT[0] + .03, .110, LOGSAT[1] }, new[] { BINSAT[0] + .02, .080, BINSAT[1] }, new[] { -.205, .250, FOODW }, new[] { BOARDSAT[0] - .02, .060, BOARDSAT[1] }, new[] { .240, .150, STACKW }, new[] { .240, .430, STACKW }, new[] { -.380, TALLYAT[1], TALLYAT[0] } };
        static Plan Goodsroom(string model) { var p = new Plan { Model = model, Stores = true, Turn = Workplaces.Turn("store"), Floor = .160, U0 = -.548, U1 = .338, W0 = -.583, W1 = .267, Door = .100 }; p.Windows.Add(new[] { 0, -.163, .275, .105, .105 }); Lay(p); return p; }
        // what of the house's own model stands outside at the right wall, and what hangs before the door: the crates, the awning
        static bool Outstore(double foot, double left, double back, Plan p) => left > p.U1 - .09 && left < p.U1 + .25 && back < .49 && foot > .002 && foot < .40 || foot > .44 || foot > -.02 && back > p.W1 - .02 && back < p.W1 + .07 && left > -.36 && left < .16;
        public static int Stacks(int have, double part, int kind) => have <= 0 ? 0 : Math.Max(1, Math.Min(STACKED[kind], (int)Math.Round(part * STACKED[kind])));
    }

    public static partial class Herds
    {
        // ---- what is carried: about the middle of its foot, a log and a board (Core/Sawroom) about their middle
        public const int FOODKINDS = 9, STONEKINDS = 3, ROLLDYES = 4;
        static readonly double[] CREAMBOARD = { .740, .650, .470 }, CRATEHALF = { .0530, .0290, .0430 };
        static void Pellet(Sculpt m, double[] o, double r, double[] c, int around, int up) => Orb(m, o, r, r, r, h => c, around, up);
        // a crate of food: apples, loaves, cabbages; carrots, fish, pears; honey, cheese, berries
        public static void Storecrate(Sculpt m, int food)
        {
            double hx = CRATEHALF[0], hy = CRATEHALF[1], hz = CRATEHALF[2]; int seed = 15700 + food * 31; Crate(m, C(0, 0, 0), hx, hy, hz, 0, seed, true); double D(int k, int q = 0) => Sculpt.Dice(k, seed + 3 + q); double top = hy * 1.60;
            void Heap(int nx, int nz, double r, Action<int, double[]> each) { for (int k = 0; k < nx * nz; k++) { int i = k % nx, j = k / nx; each(k, C(-hx * .76 + 2 * hx * .76 * (nx == 1 ? .5 : i / (nx - 1.0)) + .002 * (D(k) - .5), top + r * .55 + .004 * D(k, 1), -hz * .72 + 2 * hz * .72 * (nz == 1 ? .5 : j / (nz - 1.0)))); } for (int k = 0; k < (nx - 1) * (nz - 1); k++) { int i = k % (nx - 1), j = k / (nx - 1); if (D(k, 2) < .25) continue; each(50 + k, C(-hx * .76 + 2 * hx * .76 * (i + .5) / (nx - 1.0), top + r * 1.62, -hz * .72 + 2 * hz * .72 * (j + .5) / (nz - 1.0))); } }
            switch (food)
            {
                case 0: Heap(4, 3, .0145, (k, o) => Apple(m, o, .0138, C(.620, .060, .030), C(.820, .360, .060), seed + k)); break;
                case 1: for (int k = 0; k < 6; k++) Loaf(m, C(k > 3 ? .0240 * (k * 2 - 9) : k % 2 == 0 ? -.0250 : .0250, top + (k > 3 ? .0250 : .0070), k > 3 ? .002 : k < 2 ? -.0185 : .0185), .0240, .0150, .0165, Lit(C(.440, .200, .065), .9 + .2 * D(k)), 3); break;
                case 2: for (int k = 0; k < 6; k++) Pellet(m, C(-.032 + .032 * (k % 3), top + .0110, k < 3 ? -.0185 : .0185), .0185, Lit(C(.270, .480, .140), .85 + .3 * D(k)), 11, 7); for (int k = 0; k < 2; k++) Pellet(m, C(-.016 + .032 * k, top + .0330, 0), .0180, Lit(C(.330, .540, .170), 1), 11, 7); break;
                case 3: for (int k = 0; k < 9; k++) { double x = -.040 + .0100 * k, y = top + .0060 + (k % 2) * .0090, lean = .25 * (D(k) - .5); var a = C(x, y, .030); var b = C(x + lean * .05, y + .002, -.020); m.Stick(new[] { b, C((a[0] + b[0]) / 2, y + .002, .005), a }, new[] { .0016, .0060, .0078 }, C(.880, .330, .030), t => .9 + .2 * t, 8); Pellet(m, C(a[0], a[1], a[2] + .001), .0076, C(.820, .280, .025), 8, 5); for (int q = 0; q < 3; q++) m.Stick(new[] { a, C(a[0] + .006 * (q - 1), a[1] + .006, a[2] + .010), C(a[0] + .012 * (q - 1), a[1] + .004 + .003 * (q % 2), a[2] + .020) }, new[] { .0022, .0026, .0008 }, C(.150, .400, .070), t => 1 + .3 * t, 5); } break;
                case 4: for (int k = 0; k < 8; k++) { double x = -.038 + .0110 * k, y = top + .0050 + (k % 2) * .0090; var c = Lit(C(.430, .540, .580), .9 + .25 * D(k)); Orb(m, C(x, y, -.002), .0062, .0088, .0290, h => h < -.2 ? C(.780, .800, .760) : c, 10, 8); Plate(m, 3, 2, (s, t) => C(x, y + (2 * t - 1) * (.0035 + .0075 * s), .0250 + .0140 * s), (s, t) => .0010, (s, t, e) => Lit(c, .8)); foreach (int e in new[] { -1, 1 }) Pellet(m, C(x + e * .0046, y + .0024, -.0230), .0016, INK1, 6, 4); } break;
                case 5: Heap(4, 3, .0145, (k, o) => { Pellet(m, o, .0138, Lit(C(.830, .600, .100), .88 + .2 * D(k, 3)), 9, 6); Orb(m, C(o[0], o[1] + .0120, o[2]), .0072, .0090, .0072, h => C(.860, .660, .140), 8, 5); m.Stick(new[] { C(o[0], o[1] + .0190, o[2]), C(o[0] + .002, o[1] + .0250, o[2]) }, Even(2, .0010), DARKWOOD, t => 1, 4); }); break;
                case 6: for (int k = 0; k < 6; k++) { var o = C(-.033 + .033 * (k % 3), hy * .80 + .010, k < 3 ? -.0190 : .0190); Turn(m, new[,] { { 0, .0 }, { .0120, .0 }, { .0146, .0050 }, { .0146, .0250 }, { .0110, .0310 }, { .0110, .0350 }, { 0, .0350 } }, 14, (q, w) => q < 2 ? Lit(C(.700, .330, .030), .7) : Lit(C(.920, .480, .050), .95 + .12 * Math.Sin(w * 2)), o); Turn(m, new[,] { { .0112, .0345 }, { .0150, .0330 }, { .0140, .0385 }, { .0100, .0415 }, { 0, .0415 } }, 14, (q, w) => Lit((int)Math.Round(w * 3) % 2 == 0 ? SHEETED : ROOMROSE, 1), o); } break;
                case 7: for (int k = 0; k < 4; k++) { var o = C(k == 3 ? 0 : k % 2 == 0 ? -.024 : .024, top - .006 + (k == 3 ? .0440 : k == 2 ? .0220 : 0), 0); double r = k == 3 ? .0190 : .0230, h = k == 3 ? .0170 : .0200; Turn(m, new[,] { { 0, 0 }, { r * .92, 0 }, { r, h * .18 }, { r, h * .82 }, { r * .92, h }, { 0, h } }, 18, (q, w) => Lit(k % 2 == 0 ? C(.900, .620, .130) : C(.760, .200, .070), q is 1 or 3 ? .88 : 1), o); } break;
                default: for (int k = 0; k < 30; k++) { int i = k % 6, j = k / 6; Pellet(m, C(-.040 + .016 * i + .004 * (D(k) - .5), top + .0050 + .0060 * D(k, 1), -.029 + .0145 * j), .0086, Lit(k % 4 == 0 ? C(.110, .080, .300) : C(.560, .030, .070), .85 + .4 * D(k, 2)), 7, 5); } foreach (int e in new[] { -1, 1 }) Plate(m, 4, 3, (s, t) => C(e * (.020 + .016 * s), top + .0170 - .004 * s, (2 * t - 1) * .0070 * Math.Sin(Math.PI * (.15 + .8 * s))), (s, t) => .0008, (s, t, up) => LEAFGREEN); break;
            }
        }
        public static void Storestone(Sculpt m, int look) => Cobble(m, C(0, .0250, 0), look == 1 ? .0370 : .0340, look == 2 ? .0270 : .0250, .0310, look == 0 ? C(.430, .420, .400) : look == 1 ? C(.370, .360, .350) : C(.490, .460, .410), 15760 + look);
        // a chair as the joiner makes them (Core/Joinroom), in one piece
        public static void Storechair(Sculpt m, int stain)
        {
            foreach (int e in new[] { -1, 1 }) foreach (int g in new[] { -1, 1 }) Posed(m, C(e * Rooms.LEGU, 0, g * Rooms.LEGW), C(0, 1, 0), C(0, 0, 1), q => Chairleg(q, stain)); Chairrungs(m, stain); Posed(m, C(0, Rooms.SEATY, 0), C(0, 1, 0), C(0, 0, 1), q => Chairseat(q, stain));
            var root = C(0, Rooms.SEATY + Rooms.SEATHICK, Rooms.BACKZ); Posed(m, root, C(0, 1, 0), C(0, 0, 1), q => Chairposts(q, stain)); foreach (double y in Rooms.SLATSUP) Posed(m, C(0, root[1] + y, root[2] + Backlean(y)), C(0, 1, 0), C(0, 0, 1), q => Chairslat(q, stain)); var f = Flowerspot(); Posed(m, C(0, root[1] + f[1], root[2] + f[2]), C(0, 1, 0), C(0, 0, 1), Backflowers);
        }
        // a stool that stands on a chair's seat
        public static void Storestool(Sculpt m) => Ornaments.Put(m, q => Threelegged(q, .100, TEALCLOTH), C(0, 0, 0), .74);
        static double[][] Rolldye(int k) => k == 0 ? new[] { C(.060, .300, .300), SHEETED } : k == 1 ? new[] { C(.640, .150, .080), C(.900, .700, .360) } : k == 2 ? new[] { C(.780, .480, .090), C(.460, .140, .050) } : new[] { C(.330, .280, .520), SHEETED };
        public static void Storeroll(Sculpt m, int dye) { var c = Rolldye(dye); ClothRoll(m, C(0, 0, -.0510), C(0, 0, .0510), .0285, c[0], c[1]); Sail(m, 4, 6, (s, t) => C(.0285 + .0012, .0060 - .0300 * t, -.0500 + .1000 * s), (s, t) => .0009, (s, t, up) => t > .82 ? c[1] : Lit(c[0], 1.05)); }

        // ---- what moves
        static readonly double[] MOUSEFUR = { .330, .250, .190 }, INK1 = { .018, .016, .020 };
        // the mouse, its nose to +z: round ears, a long tail
        public static void Storemouse(Sculpt m)
        {
            Orb(m, C(0, .0100, -.0040), .0095, .0100, .0150, h => h < -.35 ? C(.700, .620, .520) : Lit(MOUSEFUR, 1 + .12 * h), 14, 10); Orb(m, C(0, .0125, .0110), .0070, .0070, .0095, h => h < -.4 ? C(.700, .620, .520) : Lit(MOUSEFUR, 1.06), 12, 9); Pellet(m, C(0, .0120, .0208), .0019, C(.760, .300, .260), 7, 5);
            foreach (int e in new[] { -1, 1 }) { Posed(m, C(e * .0058, .0205, .0070), Sculpt.Unit(C(e * .35, .15, 1)), C(0, 1, 0), q => { Turn(q, new[,] { { 0, -.0010 }, { .0062, -.0010 }, { .0066, .0004 }, { .0052, .0012 }, { 0, .0006 } }, 12, (k, w) => k < 3 ? MOUSEFUR : C(.800, .470, .400)); }); Pellet(m, C(e * .0048, .0150, .0165), .0016, INK1, 7, 5); foreach (int g in new[] { -1, 1 }) Orb(m, C(e * .0058, .0018, g > 0 ? .0055 : -.0110), .0024, .0018, .0040, h => C(.800, .520, .440), 7, 5); }
            var tail = new double[12][]; var thin = new double[12]; for (int k = 0; k < 12; k++) { double t = k / 11.0; tail[k] = C(.0065 * Math.Sin(t * 5.2) * t, .0022 + .0056 * Math.Pow(1 - t, 3) + .0030 * t * t * t, -.0160 - .0400 * t); thin[k] = .0019 - .0013 * t; } m.Stick(tail, thin, C(.720, .440, .360), t => 1, 6);
        }
        public static void Storecrumb(Sculpt m) => Cheese(m, C(-.0080, 0, 0), .2, .95, .0200, .0100, C(.930, .640, .120), 15781);
        // the slate on which he counts: held by its lower edge, its face to +z
        public static void Storeslate(Sculpt m) { Beam(m, C(0, .0400, 0), C(.0330, .0430, .0040), HONEYWOOD, 15782, 1, .4); Beam(m, C(0, .0400, .0026), C(.0275, .0375, .0026), C(.050, .085, .070), 15783, 1, 0); for (int k = 0; k < 4; k++) Beam(m, C(-.0060 + .0030 * (k % 2), .0630 - .0150 * k, .0056), C(.0150 - .0030 * (k % 2), .0016, .0004), SIGNCREAM, 15784, 1, 0); }
        // a goose quill, its point at the origin, upright
        public static void Storequill(Sculpt m) { m.Stick(new[] { C(0, 0, 0), C(.0010, .0300, 0), C(.0040, .0620, 0) }, new[] { .0007, .0014, .0010 }, SHEETED, t => .95, 5); Plate(m, 10, 4, (s, t) => { double y = .0240 + .0480 * s, w = .0078 * Math.Sin(Math.PI * Math.Min(1, .10 + .9 * s)); return C(.0006 + .0040 * s * s + (2 * t - 1) * w, y + .0040 * Math.Abs(2 * t - 1), .0006 * Math.Cos(6 * t)); }, (s, t) => .0006, (s, t, up) => Lit(SHEETED, .92 + .10 * t)); }
        public static void Storeapple(Sculpt m, bool red) => Apple(m, C(0, .0135, 0), .0135, red ? C(.620, .060, .030) : C(.330, .500, .060), red ? C(.820, .360, .060) : C(.620, .700, .140), red ? 15785 : 15786);
        // a stroke of chalk on the board, one long in x, from 0
        public static void Storebar(Sculpt m) => Beam(m, C(.5, 0, 0), C(.5, .0085, .0006), C(1.20, 1.14, .96), 15787, 1, 0);

        // ---- what stands still
        static void Storethings(Sculpt m, Rooms.Plan p)
        {
            double a = p.A, b = p.B; int seed = 15800; var post = Lit(HONEYWOOD, .86); void Board(double u0, double u1, double y, double w0, double w1, double tint) { for (int k = 0; k < 2; k++) Beam(m, C((u0 + u1) / 2, y - .0050, w0 + (w1 - w0) * (k + .5) / 2), C((u1 - u0) / 2, .0050, (w1 - w0) / 4 - .0008), Lit(HONEYWOOD, tint + .08 * k), seed++, 2, .25); }
            // the rack for food: three shelves and a board on top, bays by posts; the rack for cloth, the chairs under it
            foreach (double u in new[] { -a + .008, -.270, -.140, -.0060 }) foreach (double w in new[] { -b + .010, -.2740 }) Beam(m, C(u, .2300, w), C(.0070, .2300, .0070), post, seed++, 1, .3); foreach (double y in new[] { Rooms.FOODY[1], Rooms.FOODY[0], Rooms.FOODY[2], .4540 }) Board(-a + .002, .0010, y, -b + .003, -.2680, y > .44 ? 1.06 : .96);
            foreach (double u in new[] { .0840, a - .008 }) foreach (double w in new[] { -b + .010, -.2660 }) Beam(m, C(u, .2450, w), C(.0070, .2450, .0070), post, seed++, 1, .3); Board(.0770, a - .002, .0100, -b + .003, -.2590, .92); foreach (double y in Rooms.CLOTHY) { Board(.0770, a - .002, y, -b + .003, -.2590, 1); Beam(m, C((.0770 + a) / 2, y + .0060, -.2590), C((a - .0770) / 2, .0060, .0030), post, seed++, 2, .3); }
            // plaques over the bays, as on the sawmill's bins
            // bearers and stakes for the logs, bearers for the boards
            foreach (int e in new[] { -1, 1 }) { double w = Rooms.LOGSAT[1] + e * .080; Beam(m, C(Rooms.LOGSAT[0], .0035, w), C(.1180, .0045, .0110), Lit(OAKEN, .9), seed++, 1, .4); m.Stick(new[] { C(-.1560, 0, w), C(-.1540, .0800, w), C(-.1500, .1500, w) }, new[] { .0085, .0080, .0070 }, post, t => 1 - .1 * t, 8); double w2 = Rooms.BOARDSAT[1] + e * .100; Beam(m, C(Rooms.BOARDSAT[0], .0055, w2), C(.0680, .0060, .0100), Lit(OAKEN, .95), seed++, 1, .4); }
            // the bin for stones: three boards high at the wall, one at the front
            { double u = Rooms.BINSAT[0], w = Rooms.BINSAT[1]; foreach (int e in new[] { -1, 1 }) { for (int k = 0; k < 2; k++) Beam(m, C(u, .0190 + .0330 * k, w + e * .0720), C(.0820, .0155, .0050), Lit(PINEWOOD, .88 + .1 * k), seed++, 2, .4); Beam(m, C(u + .0790, .0190, w + e * .0), C(.0050, .0155, .0720), Lit(PINEWOOD, 1), seed++, 2, .4); foreach (int g in new[] { -1, 1 }) Beam(m, C(u + g * .0790, .0380, w + e * .0720), C(.0070, .0380, .0070), OAKEN, seed++, 1, .3); } }
            Pallet1(m, C(Rooms.PALLETAT[0], 0, Rooms.PALLETAT[1])); Storedesk(m);
            // the baskets in which the child sorts the apples
            foreach (var (u, w, c) in new[] { (Rooms.SORTAT[0] - .0750, Rooms.SORTAT[1], HEMPEN), (Rooms.SORTAT[0] - .0560, Rooms.SORTAT[1] + .0560, C(.560, .130, .070)), (Rooms.SORTAT[0] - .0560, Rooms.SORTAT[1] - .0560, C(.130, .360, .090)) }) { Turn(m, new[,] { { 0, .0012 }, { .0200, .0012 }, { .0240, .0100 }, { .0270, .0180 }, { .0280, .0190 }, { .0262, .0200 }, { .0238, .0180 }, { .0190, .0070 }, { 0, .0060 } }, 18, (k, v) => k is 3 or 4 or 5 ? c : Lit(HEMPEN, .74 + .30 * (((int)Math.Round(v * 18 / (2 * Math.PI)) + k) % 2)), C(u, 0, w)); }
            // a sack of flour beside the desk, an empty crate under it, a broom in the corner
            Ornaments.Put(m, Mealsack, C(a - .050, 0, .225), .78);
        }
        // the pallet: three bearers, five boards
        static void Pallet1(Sculpt m, double[] o) { for (int k = -1; k <= 1; k++) Beam(m, C(o[0], .0110, o[2] + .0380 * k), C(.0580, .0110, .0070), Lit(OAKEN, .9), 15901 + k, 2, .4); for (int k = -2; k <= 2; k++) Beam(m, C(o[0] + .0240 * k, .0260, o[2]), C(.0105, .0038, .0480), Lit(PINEWOOD, .84 + .07 * (k + 2)), 15905 + k, 1, .4); }
        // the desk: a sloping top with the open book, the ink, an abacus with beads, a small lamp
        static void Storedesk(Sculpt m)
        {
            double u = Rooms.DESKAT[0], w = Rooms.DESKAT[1], y = Rooms.DESKY; foreach (int e in new[] { -1, 1 }) foreach (int g in new[] { -1, 1 }) Beam(m, C(u + e * .0360, y / 2 - .0060, w + g * .0480), C(.0065, y / 2 - .0060, .0065), Lit(OAKEN, 1), 15910 + e + 3 * g, 1, .3); foreach (int g in new[] { -1, 1 }) Beam(m, C(u, y - .0260, w + g * .0480), C(.0360, .0140, .0045), Lit(HONEYWOOD, .9), 15916 + g, 2, .3); Beam(m, C(u + .0380, y * .5, w), C(.0040, y * .42, .0450), Lit(HONEYWOOD, .84), 15919, 2, .3);
            Beam(m, C(u, y - .0060, w), C(.0480, .0060, .0620), Lit(HONEYWOOD, 1.12), 15920, 2, .4); Ornaments.Put(m, Homebook, C(Rooms.BOOKAT[0], Rooms.BOOKAT[1], Rooms.BOOKAT[2]), .80, Math.PI / 2);
            // the abacus: a frame and six wires
            { double x = u + .0330, from = w - .0420, to = w + .0100; Beam(m, C(x, y + .0450, from), C(.0035, .0450, .0035), OAKEN, 15922, 1, .3); Beam(m, C(x, y + .0450, to + .0300), C(.0035, .0450, .0035), OAKEN, 15923, 1, .3); foreach (double h in new[] { .0030, .0880 }) Beam(m, C(x, y + h, (from + to + .0300) / 2), C(.0042, .0035, (to + .0300 - from) / 2 + .0060), OAKEN, 15924, 2, .3); for (int k = 0; k < 5; k++) { double h = y + .0170 + .0150 * k; m.Stick(new[] { C(x, h, from), C(x, h, to + .0300) }, Even(2, .0008), BURNISH, t => 1, 4); int left = (k * 3 + 2) % 7; for (int q = 0; q < 7; q++) Orb(m, C(x, h, from + .0090 + .0072 * q + (q >= left ? .0190 : 0)), .0058, .0058, .0034, t => Lit(q is 2 or 4 ? C(.110, .060, .035) : C(.720, .330, .100), 1), 8, 5); } }
            Turn(m, new[,] { { 0, 0 }, { .0090, 0 }, { .0100, .0030 }, { .0080, .0110 }, { .0050, .0130 }, { .0056, .0150 }, { .0036, .0146 }, { 0, .0120 } }, 12, (k, v) => k > 5 ? INK1 : TEALCLOTH, C(u - .0300, y, w - .0460)); Ornaments.Put(m, q => Oillamp(q, C(0, 0, 0)), C(u + .0180, y, w - .0480), .62);
        }

        // the walls: upright boards, limewashed, a rail at half height; under it they are darker
        static void Storewall(Sculpt m, Rooms.Plan p, int side)
        {
            double half = side < 2 ? p.B : p.A, tall = Rooms.TALL; int seed = 15950 + side * 41; double Shade(double s, double y) => (.80 + .20 * Ease(0, .10, half - Math.Abs(s))) * (.84 + .16 * Ease(0, .16, y)); Roundholes(p, side, 0, tall, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, -.0030, (s, y) => Lit(CREAMBOARD, .45), .2));
            Roundholes(p, side, 0, tall, (s0, s1, y0, y1) => { int n = Math.Max(1, (int)Math.Round((s1 - s0) / .066)); double wide = (s1 - s0) / n / 2; for (int k = 0; k < n; k++) { double s = s0 + wide * (2 * k + 1); int own = seed + (int)Math.Round(s * 60); Wallbeam(m, p, side, s, (y0 + y1) / 2, .001, wide - .0011, (y1 - y0) / 2, .0045, Lit(CREAMBOARD, (.90 + .18 * Sculpt.Dice(own, 2)) * Shade(s, .3)), own, 1, .5); } });
            foreach (var h in p.Holes[side]) Roomwindow(m, p, side, h, TEALCLOTH, seed); if (side == 2) Roomdoor(m, p, TEALCLOTH);
            Wallbeam(m, p, side, 0, .0140, .0070, half, .0140, .0060, Lit(HONEYWOOD, .72), seed + 31, 2, .4); Wallbeam(m, p, side, 0, tall - .0160, .0080, half, .0160, .0080, Lit(HONEYWOOD, .84), seed + 32, 2, .4); if (side == 1) Wallbeam(m, p, side, 0, .2600, .0070, half, .0090, .0050, Lit(HONEYWOOD, .84), seed + 33, 2, .4);
            if (side == 3)
            {
                // over the food: plaits of onions and garlic, a bunch of herbs; between the racks the hole of the mouse with a board round it, over it the bracket of the lantern
                for (int k = 0; k < 3; k++) { double s = -.345 + .092 * k; bool pale = k % 2 == 1; m.Stick(new[] { Onwall(p, 3, s, .612, .006), Onwall(p, 3, s, .600, .022) }, Even(2, .0030), WROUGHT, t => 1.5, 5); m.Stick(new[] { Onwall(p, 3, s, .604, .020), Onwall(p, 3, s + .003, .560, .018), Onwall(p, 3, s, .498, .018) }, Even(3, .0036), HEMPEN, t => .9, 6); for (int q = 0; q < 9; q++) { double h = .582 - .0100 * q, e = (q % 3 - 1) * .0095; Orb(m, Onwall(p, 3, s + e, h, .024 + (q % 3 == 1 ? .007 : 0)), .0096, .0088, .0096, t => pale ? Lit(SHEETED, .92 + .12 * t) : Lit(C(.700, .340, .110), .9 + .2 * t), 9, 6); } }
                double c = Rooms.MOUSEHOLE[0]; Plate(m, 12, 2, (s, t) => { double g = Math.PI * s, r = t * .0165; return Onwall(p, 3, c - r * Math.Cos(g), .0010 + r * 1.35 * Math.Sin(g) + .0005, .0152); }, (s, t) => .0006, (s, t, up) => C(.020, .014, .010)); m.Stick(Arch(p, c), Even(9, .0036), HONEYWOOD, t => 1.1, 6);
                m.Stick(new[] { Onwall(p, 3, c, .5350, .004), Onwall(p, 3, c, .5450, .030), Onwall(p, 3, c, .5300, .056) }, Even(3, .0034), WROUGHT, t => 1.5, 6); var at = Storelamp(p); m.Stick(new[] { C(at[0], at[1] + .0480, at[2]), C(at[0], .5300, at[2]) }, Even(2, .0016), WROUGHT, t => 1.6, 5); Ornaments.Put(m, q => Forgedlantern(q, true), C(at[0], at[1] + .0480, at[2]), 1);
            }
            if (side == 1)
            {
                // the board: a frame, six rows, before each the sign of what it stands for; the bars are drawn by the view (Storebar)
                double s0 = Rooms.TALLYAT[0], y0 = Rooms.TALLYAT[1]; Wallbeam(m, p, 1, s0, y0, .0120, .1550, .1180, .0050, Lit(OAKEN, 1.1), seed + 35, 2, .4); Wallbeam(m, p, 1, s0, y0, .0150, .1450, .1080, .0040, C(.050, .085, .070), seed + 36, 1, 0); for (int k = 0; k < Rooms.GOODS; k++) { int kind = k; Posed(m, Onwall(p, 1, s0 + .1200, Tallyrow(k), .0192), C(1, 0, 0), C(0, -1, 0), q => Ornaments.Put(q, e => Storesign(e, kind), C(0, 0, 0), 1.25)); Wallbeam(m, p, 1, s0 - .0200, Tallyrow(k) - .0140, .0192, .1120, .0008, .0004, C(.300, .340, .300), seed + 37, 1, 0); }
                // a coil of rope and a boat hook beside it
                m.Stick(new[] { Onwall(p, 1, -.070, .470, .002), Onwall(p, 1, -.070, .476, .030) }, Even(2, .0042), OAKEN, t => 1, 6); for (int k = 0; k < 3; k++) { int lay = k; var ring = new double[25][]; for (int q = 0; q < 25; q++) { double w = 2 * Math.PI * q / 24; ring[q] = Onwall(p, 1, -.070 + (.0270 + .002 * lay) * Math.Sin(w), .436 - .0015 * lay + .0400 * Math.Cos(w), .010 + .0070 * lay); } m.Stick(ring, Even(25, .0042), HEMPEN, t => .86 + .2 * ((int)(t * 60) % 2), 6); }
            }
        }
        static double[][] Arch(Rooms.Plan p, double c) { var L = new double[9][]; for (int k = 0; k < 9; k++) { double g = Math.PI * k / 8; L[k] = Onwall(p, 3, c - .0190 * Math.Cos(g), .0010 + .0250 * Math.Sin(g), .0160); } return L; }
        public static double Tallyrow(int k) => Rooms.TALLYAT[1] + .0850 - .0340 * k;
        // where a row's bar begins (the view draws it to the back, its length is how full the store is), and how long it is when all is full
        public const double BARLONG = .2180; public static double[] Barfoot(Rooms.Plan p, int k) => Onwall(p, 1, Rooms.TALLYAT[0] + .0900, Tallyrow(k), .0196);
        static double[] Storelamp(Rooms.Plan p) => new[] { Rooms.MOUSEHOLE[0], .4560, -p.B + .0560 };
        // the signs of the six goods: seen from above in x (to the right) and z (down), .012 each way
        static void Storesign(Sculpt q, int kind)
        {
            switch (kind)
            {
                case Rooms.WOOD: Emblem(q, 0, C(.480, .250, .090), Rounded(0, 0, .0115, .0115, 14)); Emblem(q, .0003, C(.880, .660, .360), Rounded(0, 0, .0090, .0090, 14)); Emblem(q, .0006, C(.640, .400, .170), Rounded(0, 0, .0045, .0045, 10)); break;
                case Rooms.STONE: Emblem(q, 0, C(.560, .560, .540), -.0115, .0085, -.0100, -.0020, -.0030, -.0095, .0060, -.0080, .0115, .0010, .0100, .0085); Emblem(q, .0003, C(.760, .760, .730), -.0070, .0005, -.0025, -.0070, .0045, -.0060, .0020, .0005); break;
                case Rooms.FOOD: Emblem(q, 0, C(.800, .120, .060), Rounded(-.0038, .0020, .0072, .0088, 12)); Emblem(q, .0002, C(.800, .120, .060), Rounded(.0038, .0020, .0072, .0088, 12)); Emblem(q, .0004, C(.300, .520, .120), .0005, -.0060, .0035, -.0120, .0095, -.0115, .0060, -.0070); break;
                case Rooms.PLANKS: for (int k = 0; k < 3; k++) Emblem(q, .0002 * k, Lit(C(.860, .620, .300), .8 + .14 * k), -.0115 + .002 * (k % 2), -.0085 + .0062 * k, .0105 + .001 * (k % 2), -.0085 + .0062 * k, .0105 + .001 * (k % 2), -.0038 + .0062 * k, -.0115 + .002 * (k % 2), -.0038 + .0062 * k); break;
                case Rooms.FURN: Emblem(q, 0, C(.930, .620, .200), -.0085, -.0115, -.0055, -.0115, -.0055, .0110, -.0085, .0110); Emblem(q, .0002, C(.930, .620, .200), .0060, .0010, .0090, .0010, .0090, .0110, .0060, .0110); Emblem(q, .0004, C(.980, .720, .300), -.0085, -.0005, .0095, -.0005, .0095, .0030, -.0085, .0030); break;
                default: Emblem(q, 0, C(.100, .520, .520), -.0110, -.0070, .0060, -.0070, .0060, .0080, -.0110, .0080); Emblem(q, .0003, C(.960, .900, .740), -.0110, -.0020, .0060, -.0020, .0060, .0010, -.0110, .0010); Emblem(q, .0005, C(.060, .360, .370), Rounded(.0070, .0005, .0042, .0075, 12)); break;
            }
        }
    }
}
