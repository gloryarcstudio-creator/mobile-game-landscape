// Step U1191 (Core/Rooms, Core/HouseLife, Core/Journal): a look into the cabinet of finds. Five glass cases, one for each collection of the journal, show just those pieces that were found (Core/Keepsakes); where one is
// missing lies a card with a question mark, and a collection that is complete wears a ribbon. A keeper writes them into a book, those who have nothing else to do come to look. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string MUSEUM = "bld_museum"; public const int GUESTS = 5;
        // the middle of each case, all of them look to the front: three at the back wall, two in the middle of the room with a way between them
        internal static readonly double[][] CASES = { new[] { -.430, -.315 }, new[] { 0, -.315 }, new[] { .430, -.315 }, new[] { -.255, .030 }, new[] { .255, .030 } };
        internal const double CASEHALF = .160, CASEDEEP = .070, CASEHIGH = .205, CASERISE = .062;      // half its length and depth; how high its front edge is, and how much higher the back one
        internal static readonly double[] DESK = { -.446, .215 }, BENCH = { .608, .215 }, FOSSIL = { .572, -.075 }; internal const double FRONTWAY = .325, BACKWAY = -.090;
        static Plan Showroom() { var p = new Plan { Model = MUSEUM, Show = true, Floor = .182, U0 = -.700, U1 = .700, W0 = -.660, W1 = .216, Door = 0, Finds = new[] { 15, 15, 15, 15, 15 } }; Lay(p); p.Lime = new[] { .190, .400, .385 }; return p; }
        // the middle of a case where its pieces lie, for the finger and for the camera
        public static double[] Case(int set) => new[] { CASES[set][0], CASEHIGH + CASERISE, CASES[set][1] };
    }

    public static partial class Herds
    {
        static double[] Velvet(int set) => set == 0 ? C(.300, .030, .045) : set == 1 ? C(.045, .090, .260) : set == 2 ? C(.030, .200, .230) : set == 3 ? C(.300, .200, .050) : C(.130, .050, .210);

        // tiles of two kinds of marble, and a runner from the door to the cases at the back
        static void Showfloor(Sculpt m, Rooms.Plan p)
        {
            double a = p.A + .004, b = p.B + .004; int nu = 12, nw = 7, f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(C(a * s, -.010, b * e), C(0, 1, 0), DARKWOOD, .8); m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2);
            Planks.White(() => { for (int i = 0; i < nu; i++) for (int k = 0; k < nw; k++) { double tone = .92 + .14 * Sculpt.Dice(i * 7 + k, p.Seed); Beam(m, C(-a + a * (2 * i + 1) / nu, -.007, -b + b * (2 * k + 1) / nw), C(a / nu - .0011, .007, b / nw - .0011), Lit((i + k) % 2 == 0 ? C(.700, .640, .520) : C(.330, .200, .150), tone), p.Seed + i * 9 + k, 1, .12); } });
        }

        static void Showthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 1200; for (int k = 0; k < Rooms.CASES.Length; k++) Vitrine(m, k, p.Finds != null && k < p.Finds.Length ? p.Finds[k] : 0, seed + 40 * k);
            // the runner: dark red with a gold edge
            foreach (var (z, half) in new[] { (.150, .235) }) { Beam(m, C(0, .0016, z), C(.066, .0016, half), C(.330, .040, .045), seed + 300, 1, .2); foreach (int e in new[] { -1, 1 }) Beam(m, C(e * .058, .0024, z), C(.0026, .0014, half - .008), LEAFGOLD, seed + 301, 1, .2); }
            Clerksdesk(m, Rooms.DESK[0], Rooms.DESK[1], seed + 310); Roomlamp(m, p);
            // a large ammonite on a pedestal; a bench; a palm in a pot
            double x = Rooms.FOSSIL[0], w = Rooms.FOSSIL[1]; Beam(m, C(x, .012, w), C(.074, .012, .074), Lit(MARBLE, .95), seed + 320, 1, .3); Beam(m, C(x, .078, w), C(.058, .056, .058), MARBLE, seed + 321, 1, .15); Beam(m, C(x, .143, w), C(.068, .010, .068), Lit(MARBLE, 1.06), seed + 322, 1, .4); Ornaments.Put(m, q => { Ammonite(q, C(0, .086, 0), .098, C(.420, .250, .120)); foreach (int e in new[] { -1, 1 }) q.Stick(new[] { C(e * .046, 0, .014), C(e * .042, .030, .012) }, new[] { .0070, .0050 }, GILDING, t => 1, 7); }, C(x, .153, w), 1, -.75);
            double bu = Rooms.BENCH[0], bw = Rooms.BENCH[1]; foreach (int e in new[] { -1, 1 }) Beam(m, C(bu, .052, bw + e * .088), C(.030, .052, .010), Lit(OAKEN, 1.05), seed + 330 + e, 1, .3); Beam(m, C(bu, .109, bw), C(.038, .006, .116), Lit(OAKEN, 1.25), seed + 333, 2, .4); Pleasures.Cushion(m, bu, .114, bw - .052, .034, .044, Velvet(0), seed + 334); Pleasures.Cushion(m, bu, .114, bw + .052, .034, .044, Velvet(0), seed + 335);
            Pottedpalm(m, C(-.590, 0, -.075), seed + 340, -p.A);
        }

        // a case on turned legs: its top slopes to those who look at it, on velvet lie four pieces or the cards of those that are missing, a brass frame holds the glass
        static void Vitrine(Sculpt m, int set, int found, int seed)
        {
            double u = Rooms.CASES[set][0], w = Rooms.CASES[set][1]; const double H = Rooms.CASEHALF, D = Rooms.CASEDEEP, TOP = Rooms.CASEHIGH, UP = Rooms.CASERISE, FOOT = .168; var wood = Lit(OAKEN, 1.20);
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { .0070, 0 }, { .0120, .0080 }, { .0085, .0260 }, { .0120, .0900 }, { .0085, .1240 }, { .0130, .1400 }, { .0130, FOOT } }, 9, (k, a) => wood, C(u + s * (H - .020), 0, w + e * (D - .018)));
            Beam(m, C(u, FOOT + .006, w), C(H, .0060, D), Lit(wood, 1.12), seed, 2, .4); Beam(m, C(u, (FOOT + TOP) / 2 + .006, w + D - .006), C(H - .004, (TOP - FOOT) / 2 - .004, .0055), wood, seed + 1, 2, .2); Beam(m, C(u, (FOOT + TOP + UP) / 2 + .006, w - D + .006), C(H - .004, (TOP + UP - FOOT) / 2 - .004, .0055), Lit(wood, .9), seed + 2, 2, .2);
            foreach (int s in new[] { -1, 1 }) { int f = m.Count, first = m.Tri.Count; var n = C(s, 0, 0); foreach (var (z, y) in new[] { (D, FOOT + .010), (D, TOP), (-D, TOP + UP), (-D, FOOT + .010) }) m.Corner(C(u + s * (H - .001), y, w + z), n, wood, .95); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first); }
            // the velvet, darker at its edge; e: how far to the back, 0 … 1
            var up = Sculpt.Unit(C(0, 2 * D, UP)); double[] On(double s, double e, double d) => C(u + s + up[0] * d, TOP + UP * e + up[1] * d, w + D - 2 * D * e + up[2] * d); const int NS = 12, NE = 5; var dye = Velvet(set); int g = m.Count, tri = m.Tri.Count;
            for (int i = 0; i <= NS; i++) for (int k = 0; k <= NE; k++) { double s = -H + 2 * H * i / NS, e = (double)k / NE, edge = Math.Min(Math.Min(e, 1 - e) * 2 * D, H - Math.Abs(s)); m.Corner(On(s * (1 - .004 / H), .02 + .96 * e, 0), up, dye, .72 + .36 * Ease(0, .022, edge)); } for (int i = 0; i < NS; i++) for (int k = 0; k < NE; k++) { int a = g + i * (NE + 1) + k, b = a + NE + 1; m.Lay(a, b, a + 1); m.Lay(b, b + 1, a + 1); } m.Settle(tri);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { On(s * (H - .003), 0, .001), On(s * (H - .003), 1, .001) }, Even(2, .0046), Lit(wood, 1.15), t => 1, 6); foreach (double e in new[] { .01, .99 }) m.Stick(new[] { On(-H, e, .001), On(H, e, .001) }, Even(2, .0046), Lit(wood, 1.15), t => 1, 6);
            // the frame of the glass
            const double GLASS = .076; double[] At(int s, double e) => On(s * (H - .004), e, 0); double[] High(int s, double e) { var q = At(s, e); return C(q[0], TOP + UP * .55 + GLASS + (e > .5 ? .012 : 0), q[2]); } foreach (int s in new[] { -1, 1 }) { foreach (double e in new[] { .03, .97 }) m.Stick(new[] { At(s, e), High(s, e) }, Even(2, .0019), GILDING, t => 1.1, 5); m.Stick(new[] { High(s, .03), High(s, .97) }, Even(2, .0019), GILDING, t => 1.1, 5); }
            foreach (double e in new[] { .03, .97 }) m.Stick(new[] { High(-1, e), High(1, e) }, Even(2, .0019), GILDING, t => 1.1, 5);
            // the pieces lean back a little, before each a card with its name
            for (int k = 0; k < 4; k++)
            {
                double s = -.1155 + .077 * k; int own = k; if ((found >> k & 1) != 0) Posed(m, On(s, .46, .0010), C(0, Math.Cos(.62), -Math.Sin(.62)), C(0, Math.Sin(.62), Math.Cos(.62)), q => Ornaments.Put(q, r => KEEPSAKES[set][own](r), C(0, 0, 0), .062));
                else Posed(m, On(s, .52, .0012), up, C(0, 0, 1), q => { Beam(q, C(0, 0, 0), C(.0200, .0012, .0270), Lit(CHINA, .95), seed + 10 + own, 1, .2); q.Stick(new[] { C(-.0085, .0020, -.0110), C(-.0050, .0020, -.0165), C(.0040, .0020, -.0165), C(.0085, .0020, -.0110), C(.0060, .0020, -.0040), C(0, .0020, .0010), C(0, .0020, .0070) }, Even(7, .0022), C(.300, .200, .110), t => 1, 5); Orb(q, C(0, .0020, .0145), .0026, .0020, .0026, t => C(.300, .200, .110), 8, 5); });
                Posed(m, On(s, .12, .0012), up, C(0, 0, 1), q => { Beam(q, C(0, 0, 0), C(.0210, .0010, .0074), CHINA, seed + 20 + own, 1, .2); foreach (double z in new[] { -.0024, .0024 }) q.Stick(new[] { C(-.0150, .0016, z), C(z < 0 ? .0150 : .0080, .0016, z) }, Even(2, .0008), C(.200, .120, .060), t => 1, 3); });
            }
            // a medal with the collection's sign, and the ribbon of a complete one
            double front = w + D + .0005; var plate = C(u, (FOOT + TOP) / 2 + .006, front); if (found == 15) Prizeribbon(m, C(u, plate[1] + .004, front + .002), seed + 30); else Posed(m, plate, C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0130, 0 }, { .0130, .0030 }, { .0105, .0036 }, { 0, .0030 } }, 18, (k, a) => k < 2 ? GILDING : dye));
        }

        // a rosette of folded ribbon with two ends
        static void Prizeribbon(Sculpt m, double[] at, int seed)
        {
            foreach (int e in new[] { -1, 1 }) Posed(m, C(at[0] + e * .0070, at[1] - .008, at[2]), C(0, 0, 1), C(-e * .30, 1, 0), q => Beam(q, C(0, .0006, -.0170), C(.0058, .0008, .0180), Lit(ROOMROSE, .85), seed + e, 1, .1));
            Posed(m, at, C(0, 0, 1), C(0, 1, 0), q => { const int N = 24; int f = q.Count, first = q.Tri.Count; int mid = q.Corner(C(0, .0050, 0), C(0, 1, 0), ROOMROSE, 1.1); for (int k = 0; k < N; k++) { double a = 2 * Math.PI * k / N, r = k % 2 == 0 ? .0195 : .0165; q.Corner(C(r * Math.Sin(a), k % 2 == 0 ? .0026 : .0046, r * Math.Cos(a)), Sculpt.Unit(C(Math.Sin(a) * .4, 1, Math.Cos(a) * .4)), ROOMROSE, k % 2 == 0 ? 1.15 : .75); } for (int k = 0; k < N; k++) q.Lay(mid, f + 1 + k, f + 1 + (k + 1) % N); q.Settle(first); Turn(q, new[,] { { .0100, .0040 }, { .0100, .0066 }, { .0080, .0074 }, { 0, .0066 } }, 16, (k, a) => LEAFGOLD); });
        }

        // the keeper's desk with the book of finds, a magnifying glass, and a chair behind it
        static void Clerksdesk(Sculpt m, double u, double w, int seed)
        {
            const double TOP = .226, HALF = .098; Beam(m, C(u, .206, w), C(.060, .0160, HALF - .012), Lit(OAKEN, 1.05), seed, 2, .3); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u, .100, w + e * (HALF - .034)), C(.052, .100, .020), Lit(OAKEN, 1.0), seed + 1 + e, 2, .2); foreach (double y in new[] { .050, .110, .168 }) { Beam(m, C(u - .0535, y, w + e * (HALF - .034)), C(.0024, .0240, .0165), Lit(HONEYWOOD, .85), seed + 4, 1, .3); Orb(m, C(u - .0580, y, w + e * (HALF - .034)), .0034, .0034, .0034, t => GILDING, 8, 5); } }
            Beam(m, C(u, TOP - .0055, w), C(.074, .0055, HALF), Lit(HONEYWOOD, .95), seed + 5, 2, .4); double c = u - .148; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(c + s * .036, 0, w + e * .036), C(c + s * .034, .114, w + e * .034) }, new[] { .0070, .0080 }, Lit(OAKEN, 1.1), t => 1, 7); Beam(m, C(c, .1170, w), C(.042, .0060, .044), Velvet(0), seed + 6, 1, .6); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(c - .038, .118, w + e * .036), C(c - .046, .250, w + e * .034) }, new[] { .0070, .0055 }, Lit(OAKEN, 1.1), t => 1, 7); foreach (double y in new[] { .185, .232 }) Beam(m, C(c - .042 - (y - .19) * .06, y, w), C(.0036, .0140, .034), Lit(OAKEN, 1.2), seed + 7, 2, .4);
            // the open book: two leaves that arch a little, lines, drawings of finds
            foreach (int e in new[] { -1, 1 }) { int f = m.Count, first = m.Tri.Count; for (int i = 0; i <= 4; i++) foreach (double x in new[] { -.030, .030 }) { double s = i / 4.0; m.Corner(C(u - .016 + x, TOP + .0040 + .0070 * Math.Sin(Math.PI * Math.Min(1, .15 + s * .85)), w + .012 + e * .046 * s), Sculpt.Unit(C(0, 1, e * (s - .4) * .4)), SHEETED, i == 0 ? .72 : 1.05); } for (int i = 0; i < 4; i++) { int a = f + i * 2; m.Lay(a, a + 1, a + 2); m.Lay(a + 1, a + 3, a + 2); } m.Settle(first); for (int k = 0; k < 5; k++) m.Stick(new[] { C(u - .038 + .011 * k, TOP + .0118, w + .012 + e * .014), C(u - .038 + .011 * k, TOP + .0098, w + .012 + e * (e > 0 && k > 2 ? .024 : .038)) }, Even(2, .0008), C(.10, .14, .40), t => 1, 3); }
            Beam(m, C(u - .016, TOP + .0014, w + .012), C(.0330, .0016, .0490), Velvet(1), seed + 8, 1, .3); var lens = new double[13][]; for (int k = 0; k <= 12; k++) lens[k] = C(u + .046 + .014 * Math.Sin(Math.PI * k / 6), TOP + .0030, w + .058 + .014 * Math.Cos(Math.PI * k / 6)); m.Stick(lens, Even(13, .0018), GILDING, t => 1.1, 6); m.Stick(new[] { C(u + .036, TOP + .0030, w + .047), C(u + .016, TOP + .0036, w + .072 - .046) }, new[] { .0022, .0032 }, DARKWOOD, t => 1, 6);
            m.Stick(new[] { C(u + .040, TOP + .012, w - .018), C(u + .046, TOP + .048, w - .026) }, new[] { .0010, .0036 }, SHEETED, t => 1, 5); Turn(m, new[,] { { 0, 0 }, { .0110, 0 }, { .0120, .0060 }, { .0070, .0130 }, { .0074, .0150 }, { 0, .0120 } }, 12, (k, a) => C(.030, .070, .110), C(u + .040, TOP, w - .018));
        }

        // a palm in a glazed pot: leaves that bow outwards, each a row of narrow blades
        static void Pottedpalm(Sculpt m, double[] at, int seed, double wall)
        {
            double Off(double x) => x < wall + .030 ? wall + .030 - .026 * (1 - Math.Exp((x - wall - .030) / .026)) : x;      // at the wall the leaves bend aside
            Turn(m, new[,] { { 0, 0 }, { .036, 0 }, { .040, .006 }, { .050, .050 }, { .053, .076 }, { .058, .080 }, { .058, .088 }, { .050, .090 }, { .047, .080 }, { 0, .078 } }, 22, (k, a) => k == 5 || k == 6 ? LEAFGOLD : k > 7 ? C(.060, .032, .016) : Lit(LAGOON, .9), at);
            m.Stick(new[] { C(at[0], .076, at[2]), C(at[0] + .004, .150, at[2]), C(at[0], .220, at[2] + .003) }, new[] { .0120, .0090, .0080 }, C(.260, .150, .060), t => 1, 8);
            for (int k = 0; k < 9; k++)
            {
                double a = k * 2.4 + seed, far = .080 + .030 * Sculpt.Dice(k, seed), high = .060 + .110 * Sculpt.Dice(k, seed + 1), sx = Math.Sin(a), sz = Math.Cos(a); double[] On(double t) => C(Off(at[0] + sx * far * t), .216 + high * Math.Sin(t * 2.3), at[2] + sz * far * t); var way = new double[7][]; for (int i = 0; i <= 6; i++) way[i] = On(i / 6.0); m.Stick(way, new[] { .0040, .0034, .0030, .0026, .0022, .0016, .0008 }, C(.110, .260, .050), t => 1, 5);
                for (int i = 1; i <= 9; i++) foreach (int e in new[] { -1, 1 }) { double t = .16 + .088 * i, l = .044 * Math.Sin(Math.PI * Math.Min(1, .22 + t * .74)); var p = On(t); var tip = C(Off(p[0] + (sx * .55 + sz * e * .85) * l), p[1] - l * .42, p[2] + (sz * .55 - sx * e * .85) * l); foreach (int face in new[] { -1, 1 }) { int f = m.Count, first = m.Tri.Count; var n = C(0, face, 0); var c = C(.055, .230 + .070 * Sculpt.Dice(k, i), .045); m.Corner(p, n, c, face > 0 ? .8 : .5); m.Corner(C((p[0] + tip[0]) / 2 + sx * .0055, (p[1] + tip[1]) / 2 + .004, (p[2] + tip[2]) / 2 + sz * .0055), n, c, face > 0 ? 1.15 : .6); m.Corner(tip, n, c, face > 0 ? 1.0 : .6); m.Corner(C((p[0] + tip[0]) / 2 - sx * .0055, (p[1] + tip[1]) / 2 + .004, (p[2] + tip[2]) / 2 - sz * .0055), n, c, face > 0 ? 1.0 : .55); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first); } }
            }
        }

        // a picture in a gilded frame
        static void Hungup(Sculpt m, Rooms.Plan p, int side, double s0, double y0, double hs, double hy, Func<double, double, double[]> paint, int seed, double cell = .0085)
        {
            Wallpiece(m, p, side, s0 - hs, s0 + hs, y0 - hy, y0 + hy, .0050, (s, y) => paint((s - s0) / hs, (y - y0) / hy), cell); foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, side, s0, y0 + e * (hy + .006), .007, hs + .013, .0070, .0070, Lit(LEAFGOLD, .95), seed + e, 1, .6); Wallbeam(m, p, side, s0 + e * (hs + .006), y0, .007, .0070, hy + .001, .0070, Lit(LEAFGOLD, .95), seed + 3 + e, 1, .6); }
        }

        static void Showhangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 1500 + side * 40; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d); var paper = C(.860, .790, .620);
            if (side == 3)
            {
                // pressed ferns, the map of the islands, butterflies
                Hungup(m, p, 3, -.430, .455, .105, .085, (a, b) => paper, seed, .05); foreach (int e in new[] { -1, 1 }) Ornaments.Put(m, q => Fernleaf(q, C(0, 0, 0), 1, .400, e < 0 ? C(.120, .230, .060) : C(.240, .200, .050)), Plus(W(-.430, .455 - .030, .0040), C(-.082, e * .036 + .006, 0), 1), .40); m.Stick(new[] { W(-.475, .388, .0065), W(-.395, .388, .0065) }, Even(2, .0010), DARKWOOD, t => 1, 3);
                Wallmap(m, p, 0, .455, .150, .092, seed + 8);
                Hungup(m, p, 3, .430, .455, .105, .085, (a, b) => paper, seed + 10, .05); var dyes = new[] { C(.040, .200, .560), C(.780, .300, .040), C(.820, .640, .100), C(.560, .080, .090), C(.100, .400, .360), C(.700, .680, .600) }; for (int k = 0; k < 6; k++)
                {
                    double s = .430 - .066 + .066 * (k % 3), y = .455 + (k < 3 ? .038 : -.040); var c = dyes[k]; foreach (int e in new[] { -1, 1 }) foreach (var (r, a0, a1) in new[] { (.0290, .15, 1.15), (.0210, -.95, .12) }) { int f = m.Count, first = m.Tri.Count; m.Corner(W(s + e * .0015, y, .0085), Inward(3), Lit(c, .7)); for (int i = 0; i <= 5; i++) { double a = a0 + (a1 - a0) * i / 5, q = r * (.86 + .14 * Math.Sin(Math.PI * i / 5)); m.Corner(W(s + e * q * Math.Cos(a), y + q * Math.Sin(a), .0120), Inward(3), i is 0 or 5 ? Lit(c, .55) : c, 1.05); } for (int i = 0; i < 5; i++) m.Lay(f, f + 1 + i, f + 2 + i); m.Settle(first); Dab(m, W(s + e * r * .58 * Math.Cos((a0 + a1) / 2), y + r * .58 * Math.Sin((a0 + a1) / 2), .0118), Inward(3), r * .16, SHEETED); }
                    m.Stick(new[] { W(s, y - .016, .0090), W(s, y, .0100), W(s, y + .014, .0095) }, new[] { .0016, .0026, .0018 }, C(.070, .040, .030), t => 1, 6); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { W(s, y + .014, .0095), W(s + e * .0080, y + .026, .0100) }, Even(2, .0007), C(.070, .040, .030), t => 1, 3);
                }
                return;
            }
            if (side == 1)
            {
                // a clock with a pendulum, a ship on the sea, a shelf with old jars
                const double AT = .045; Wallbeam(m, p, 1, AT, .420, .017, .034, .098, .0170, Lit(OAKEN, 1.1), seed, 2, .3); Wallbeam(m, p, 1, AT, .524, .019, .042, .0080, .0200, Lit(OAKEN, 1.35), seed + 1, 2, .4); Wallbeam(m, p, 1, AT, .316, .018, .038, .0070, .0180, Lit(OAKEN, 1.35), seed + 2, 2, .4); Wallbeam(m, p, 1, AT, .382, .0350, .022, .046, .0012, Lit(DARKWOOD, .6), seed + 3, 1, .1);
                Posed(m, W(AT, .478, .0345), Inward(1), C(0, 1, 0), q => { Turn(q, new[,] { { .0270, 0 }, { .0270, .0040 }, { .0235, .0050 }, { .0230, .0030 }, { 0, .0030 } }, 24, (k, a) => k < 3 ? GILDING : CHINA); for (int k = 0; k < 12; k++) { double a = Math.PI * k / 6; q.Stick(new[] { C(.0180 * Math.Sin(a), .0036, .0180 * Math.Cos(a)), C(.0210 * Math.Sin(a), .0036, .0210 * Math.Cos(a)) }, Even(2, .0010), DARKWOOD, t => 1, 3); } q.Stick(new[] { C(0, .0042, 0), C(-.0090, .0042, .0060) }, Even(2, .0013), DARKWOOD, t => 1, 4); q.Stick(new[] { C(0, .0046, 0), C(.0060, .0046, .0150) }, Even(2, .0010), DARKWOOD, t => 1, 4); });
                m.Stick(new[] { W(AT, .432, .0385), W(AT + .004, .356, .0385) }, Even(2, .0014), GILDING, t => 1, 4); Posed(m, W(AT + .004, .352, .0385), Inward(1), C(0, 1, 0), q => Turn(q, new[,] { { .0115, 0 }, { .0100, .0024 }, { 0, .0034 } }, 14, (k, a) => LEAFGOLD));
                Hungup(m, p, 1, .240, .430, .100, .075, (a, b) => { double x = -a, sea = -.30 + .03 * Math.Sin(x * 9); if (b < sea) return Mix(C(.050, .230, .300), C(.200, .480, .480), Ease(-1, sea, b) * (.7 + .3 * Math.Sin(x * 23 + b * 40))); bool hull = b < -.12 && Math.Abs(x + .05) < .34 + (b + .30) * .7, mast = Math.Abs(x + .05) < .016 && b < .72, sail = b > -.04 && b < .66 && x > -.02 && x < .40 * (1 - (b + .04) / .75), jib = b > -.02 && b < .50 && x < -.09 && x > -.09 - .30 * (1 - (b + .02) / .55); return hull ? C(.300, .100, .050) : sail || jib ? C(.900, .840, .700) : mast ? DARKWOOD : Mix(C(.920, .640, .380), C(.300, .520, .640), Ease(-.3, 1, b)); }, seed + 10, .0060);
                Wallbeam(m, p, 1, -.215, .400, .034, .110, .0056, .0340, Lit(OAKEN, 1.3), seed + 20); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 1, -.215 + e * .080, .382, .016, .0050, .0150, .0160, Lit(OAKEN, 1.1), seed + 21); for (int k = 0; k < 4; k++) { int own = k; var at = W(-.215 - .078 + .052 * k, .4056, .034); Ornaments.Put(m, q => Potjug(q, (own * 2 + 1) % 6), at, .46, own * .8); } return;
            }
            if (side == 0) { Hungup(m, p, 0, -.080, .460, .120, .075, (a, b) => { double hill = -.10 + .30 * Math.Sin(a * 2.6 + .8) + .10 * Math.Sin(a * 7), near = -.52 + .14 * Math.Sin(a * 3.4 - .6); return b < near ? C(.120, .300, .070) : b < hill ? Mix(C(.200, .400, .180), C(.420, .520, .420), Ease(near, hill, b)) : Math.Sqrt((a - .5) * (a - .5) * 2.4 + (b - .5) * (b - .5)) < .20 ? C(.980, .860, .520) : Mix(C(.940, .760, .560), C(.340, .600, .720), Ease(-.2, 1, b)); }, seed + 10, .0085); return; }
            foreach (int e in new[] { -1, 1 }) Hungup(m, p, 2, e * .400, .450, .060, .080, (a, b) => { double face = Math.Sqrt(a * a * 2.2 + (b - .22) * (b - .22) * 2.6), coat = b < -.18 && Math.Abs(a) < .74 - (b + 1) * .20 ? 1 : 0; bool hair = face < .60 && b > .36 + .12 * Math.Cos(a * 5); return hair ? e > 0 ? C(.560, .540, .500) : C(.230, .110, .040) : face < .54 ? C(.780, .480, .300) : coat > 0 ? e > 0 ? C(.060, .180, .200) : C(.340, .060, .070) : Lit(C(.180, .130, .070), 1.1 + .4 * b); }, seed + 10 + 10 * e, .0070);
        }
    }

    public sealed partial class HouseLife
    {
        static readonly string[][] FOUNDPIECES = { new[] { "медную монету", "серебряную монету", "монету с короной", "золотую монету" }, new[] { "осколок кувшина", "расписную плитку", "глиняную птичку", "целую чашу" }, new[] { "ребристую ракушку", "витую ракушку", "морской гребешок", "жемчужину" }, new[] { "перо сойки", "перо совы", "перо цапли", "пустое гнездо" }, new[] { "кварц", "агат", "янтарь", "аметист" } };

        // the first grown-up is the keeper; the others go from case to case
        void Exhibits(out double doorU, out double doorW)
        {
            doorU = 0; doorW = Rooms.FRONTWAY; Aisle = 0; void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, string place, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = true, double beat = 6) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Child = child, Place = place, Beat = beat });
            for (int k = 0; k < Rooms.CASES.Length; k++) { double u = Rooms.CASES[k][0], w = Rooms.CASES[k][1] + Rooms.CASEDEEP + .085; foreach (int e in new[] { -1, 1 }) Add("читает таблички", u + e * .076, w, Math.PI - e * .22, Figure.Stance.Stand, k % 2 == 0 ? Figure.Hands.Down : Figure.Hands.Hold, "case" + k); }
            Add("любуется каменной раковиной", .505, .070, Math.PI - .45, Figure.Stance.Stand, Figure.Hands.Down, "fossil"); foreach (int e in new[] { -1, 1 }) Add("отдыхает на скамье", Rooms.BENCH[0], Rooms.BENCH[1] + e * .052, -Math.PI / 2, Figure.Stance.Sit, Figure.Hands.Knees, "bench", .121, .515, Rooms.BENCH[1] + e * .052);
            double d = Rooms.DESK[0] - .148; Add("записывает в книгу находок", d, Rooms.DESK[1], Math.PI / 2, Figure.Stance.Sit, Figure.Hands.Hold, "keeper", .123, d, Rooms.FRONTWAY, false, 5); Add("протирает стекло витрины", -.215, -.150, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, "keeper", child: false, beat: 4); Add("рассказывает о находках", .215, -.150, -.30, Figure.Stance.Stand, Figure.Hands.Talk, "keeper", child: false);
        }
        bool Keeps(One o) => !o.Child && List.Find(x => !x.Child) == o;
        Spot Visit(One o, List<Spot> free)
        {
            bool keeps = Keeps(o); free.RemoveAll(s => s.Place == "keeper" != keeps || keeps && Night && s.Hands == Figure.Hands.Talk); if (free.Count == 0 || keeps && Night && o.At != null && o.At.Stance == Figure.Stance.Sit && rnd.NextDouble() < .85) return null; if (keeps && (Night || clock < .5 || rnd.NextDouble() < .55) && free.Find(s => s.Stance == Figure.Stance.Sit) is Spot desk) return desk; var at = free[rnd.Next(free.Count)];
            if (at.Place.StartsWith("case", StringComparison.Ordinal)) { int set = at.Place[4] - '0', mask = P.Finds != null && set < P.Finds.Length ? P.Finds[set] : 0; var have = new List<string>(); for (int k = 0; k < 4; k++) if ((mask >> k & 1) != 0) have.Add(FOUNDPIECES[set][k]); at.Does = have.Count == 0 ? "читает таблички" : "рассматривает " + have[rnd.Next(have.Count)]; } return at;
        }
        // along the front wall or behind the cases in the middle; from the one way to the other by the runner between them
        void Aisles(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W, from = fw > 0 ? Rooms.FRONTWAY : Rooms.BACKWAY, to = w > 0 ? Rooms.FRONTWAY : Rooms.BACKWAY; o.Way.Clear(); void Go(double x, double z) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw }; if (TerraMath.JsHypot(l[0] - x, l[1] - z) > 1e-3) o.Way.Add(new[] { x, z }); }
            Go(fu, from); if (from != to) { Go(0, from); Go(0, to); } Go(u, to); Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w });
        }
        string Catalogue()
        {
            var by = new List<string>(); foreach (var o in List.OrderBy(x => Keeps(x) ? 0 : x.Settled ? 1 : 2)) if (by.Count < 2) by.Add((o.Child ? Doings.NameOf(o.H) : Folk.Name(o.K)) + " " + o.Does); int n = 0; if (P.Finds != null) foreach (int f in P.Finds) for (int k = 0; k < 4; k++) n += f >> k & 1; return string.Join(", ", by) + ". Находок " + n + " из 20";
        }
    }
}
