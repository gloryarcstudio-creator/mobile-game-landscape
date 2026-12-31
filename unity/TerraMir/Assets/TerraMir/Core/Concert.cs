// Step U1194 (Core/Rooms, Core/HouseLife, Core/Songbook): a look into the people's hall. At the back of its long room is a stage with a painted sea behind it and a curtain before it; when that opens two of the settlement sing
// under a paper moon, dance before a fence with sunflowers, or sail a ship of boards over waves of boards, to songs of the game that another one plays on the accordion. The others sit on benches and clap; then the
// curtain closes and the next number is made ready. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string ASSEMBLY = "bld_nhall"; public const int SPECTATORS = 9;
        public const double DECK = .085, STAGEHALF = .800, STAGEFRONT = -.150, RODY = .760, POSTU = .842;      // how high the stage is, half its width, where it ends, the rod of the curtain and its posts
        internal const double STAIRW = -.290, STAIRHALF = .085, STAIREND = 1.020, FIRSTLANE = -.040, LASTLANE = .530, ASIDE = 1.110, NEXTSEAT = .220;
        internal static readonly double[] BENCHES = { -.470, .470 }, ROWS = { .140, .355 }, BAND = { -1.080, .150 }, TEATABLE = { -1.160, -.430 }, RACK = { 1.225, -.560 };
        // what the camera goes up to at a touch: the stage, the playbill, the costumes, the table with the samovar
        public static readonly double[][] STAGESIGHTS = { new[] { 0, .290, -.330 }, new[] { -1.440, .400, .390 }, new[] { RACK[0], .260, RACK[1] }, new[] { TEATABLE[0], .230, TEATABLE[1] } };
        // how high one stands there: on the stage, on the stairs at its right end, on the floor
        public static double Deckat(double u, double w) => w <= STAGEFRONT && Math.Abs(u) <= STAGEHALF ? DECK : u > STAGEHALF && u < STAIREND && Math.Abs(w - STAIRW) < STAIRHALF + .03 ? DECK * (STAIREND - u) / (STAIREND - STAGEHALF) : 0;
        static Plan Assembly()
        {
            var p = new Plan { Model = ASSEMBLY, Plays = true, Floor = .140, U0 = -1.500, U1 = 1.500, W0 = -1.750, W1 = -.350, Door = 0 }; Lay(p); p.Lime = new[] { .820, .690, .480 };
            foreach (var (side, s) in new[] { (2, -1.22), (2, -.80), (2, .80), (2, 1.22), (3, -1.00), (3, 1.00), (0, 0.0), (1, 0.0) }) p.Holes[side].Add(new[] { s - .130, s + .130, .300, .588 }); return p;
        }
        // the things of each number: the paper moon, the fence, the ship; and the waves, three rows of them
        public const int MOON = 0, FENCE = 1, SHIP = 2; public static readonly double[] ROLLS = { -.215, -.290, -.535 };      // where the rows of waves are: two before the ship, one behind it
        public const double SHIPW = -.370, PORCHFAR = .860, SQUAREFAR = .480;      // of the porch everything goes, of the square before it nothing
    }

    public static partial class Herds
    {
        static readonly double[] PLUSH = { .360, .022, .034 }, PAINTBLUE = { .060, .190, .520 }, MEADOWED = { .200, .400, .070 };
        // a board sawn out along two lines: before and behind the same, its upper edge as thick as it is
        static void Cutout(Sculpt m, double[] o, int n, double u0, double u1, Func<double, double> low, Func<double, double> top, double thick, double[] below, double[] above)
        {
            int first = m.Tri.Count; double At(int k) => u0 + (u1 - u0) * k / n; foreach (int s in new[] { 1, -1 })
            {
                int f = m.Count; for (int k = 0; k <= n; k++) { double u = At(k); m.Corner(C(o[0] + u, o[1] + low(u), o[2] + s * thick / 2), C(0, 0, s), below); m.Corner(C(o[0] + u, o[1] + Math.Max(low(u), top(u)), o[2] + s * thick / 2), C(0, 0, s), above); } for (int k = 0; k < n; k++) { int a = f + 2 * k; m.Lay(a, a + 2, a + 1); m.Lay(a + 1, a + 2, a + 3); } m.Settle(first); first = m.Tri.Count; if (thick <= 0) return;
            }
            for (int k = 0; k < n; k++) { double a = At(k), b = At(k + 1), ya = top(a), yb = top(b); var g = Sculpt.Unit(C(ya - yb, b - a, 0)); int f = m.Count; var rim = Lit(above, 1.12); foreach (var (u, y) in new[] { (a, ya), (b, yb) }) foreach (int s in new[] { 1, -1 }) m.Corner(C(o[0] + u, o[1] + y, o[2] + s * thick / 2), g, rim); m.Lay(f, f + 1, f + 2); m.Lay(f + 1, f + 3, f + 2); } m.Settle(first);
        }
        // a flat shape that bulges outward everywhere, seen from the front (and from behind)
        static void Flatshape(Sculpt m, double[] o, double[] c, bool both, params (double x, double y)[] at)
        {
            foreach (int s in both ? new[] { 1, -1 } : new[] { 1 }) { int f = m.Count, first = m.Tri.Count; foreach (var (x, y) in at) m.Corner(C(o[0] + x, o[1] + y, o[2] + (both ? s * .0012 : 0)), C(0, 0, s), c); for (int k = 1; k + 1 < at.Length; k++) m.Lay(f, f + k, f + k + 1); m.Settle(first); }
        }
        static (double, double)[] Circled(double r, int n, double squash = 1) { var a = new (double, double)[n]; for (int k = 0; k < n; k++) { double w = 2 * Math.PI * k / n; a[k] = (r * Math.Cos(w), r * Math.Sin(w) * squash); } return a; }
        // a star of five points, each a kite
        static void Fivepoints(Sculpt m, double[] o, double r, double[] c, bool both, double turn = 0) { for (int k = 0; k < 5; k++) { double w = Math.PI / 2 + turn + 2 * Math.PI * k / 5, h = Math.PI / 5; Flatshape(m, o, c, both, (0, 0), (r * .42 * Math.Cos(w - h), r * .42 * Math.Sin(w - h)), (r * Math.Cos(w), r * Math.Sin(w)), (r * .42 * Math.Cos(w + h), r * .42 * Math.Sin(w + h))); } }

        static void Concertthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 3100; Stagedeck(m, p, seed); Costumerack(m, seed + 200); Ornaments.Put(m, q => TeaTrim(q, true, false), C(Rooms.TEATABLE[0], 0, Rooms.TEATABLE[1]), 1); Carpetlane(m);
            for (int r = 0; r < 2; r++) for (int b = 0; b < 2; b++) { double u = Rooms.BENCHES[b], w = Rooms.ROWS[r]; Boardbench(m, u, .112, w, .355, .044, seed + 100 + 10 * r + 20 * b); for (int k = -1; k <= 1; k++) Pleasures.Cushion(m, u + k * Rooms.NEXTSEAT, .1115, w, .082, .044, ((k + b + r) % 3 + 3) % 3 == 0 ? Lit(PLUSH, 1.5) : ((k + b + r) % 3 + 3) % 3 == 1 ? Lit(LAGOON, 1.3) : ROOMOCHRE, seed + 110 + k + 5 * r + 10 * b); }
            // the player's stool and a sheet of music on its stand; the mat at the door
            Barstool(m, Rooms.BAND[0], Rooms.BAND[1], seed + 150); double x = Rooms.BAND[0] + .165, z = Rooms.BAND[1] + .115; Turn(m, new[,] { { .0420, 0 }, { .0430, .0050 }, { .0100, .0130 }, { .0062, .0240 }, { .0062, .1700 }, { 0, .1720 } }, 12, (k, w) => Lit(OAKEN, k < 3 ? 1.1 : 1.5), C(x, 0, z));
            Posed(m, C(x, .196, z), Sculpt.Unit(C(.60, .62, .42)), C(-.35, .60, -.35), q => { Beam(q, C(0, 0, 0), C(.0520, .0030, .0360), Lit(OAKEN, 1.4), seed + 160, 2, .4); Beam(q, C(0, .0060, -.0360), C(.0520, .0070, .0030), Lit(OAKEN, 1.4), seed + 161, 2, .4); foreach (int e in new[] { -1, 1 }) { Beam(q, C(e * .0235, .0040, .0010), C(.0225, .0012, .0310), SHEETED, seed + 162, 1, 0); for (int k = 0; k < 5; k++) Beam(q, C(e * .0235, .0053, .0230 - .0110 * k), C(.0180, .0003, .0011), DARKWOOD, seed + 163, 1, 0); } });
            Doormat(m, C(p.Door, .0005, p.B - .062), .105, .050, p.Seed);
            // little flags on a string, from the posts of the curtain to the walls
            var dyes = new[] { ROOMROSE, SHEETED, Lit(LAGOON, 1.6), ROOMOCHRE }; foreach (int e in new[] { -1, 1 })
            {
                double from = Rooms.POSTU, to = p.A - .004; const int N = 12; double[] On(double t) => C(e * (from + (to - from) * t), .738 - .140 * t - .030 * Math.Sin(Math.PI * t), Rooms.STAGEFRONT + .05 * t); var line = new double[N + 1][]; for (int k = 0; k <= N; k++) line[k] = On((double)k / N); m.Stick(line, Even(N + 1, .0016), HEMPEN, t => 1, 4);
                for (int k = 0; k < N; k++) { var a = On((k + .10) / N); var b = On((k + .90) / N); double mx = (a[0] + b[0]) / 2, my = (a[1] + b[1]) / 2; Flatshape(m, C(mx, my, (a[2] + b[2]) / 2), dyes[k % 4], true, (a[0] - mx, a[1] - my), (0, -.050), (b[0] - mx, b[1] - my)); }
            }
        }

        // from the door to the stage: a carpet knotted in a pattern of diamonds
        static void Carpetlane(Sculpt m)
        {
            const double CELL = .0125; const int NX = 13, NZ = 46; double z0 = -.055; for (int i = 0; i < NX; i++) for (int k = 0; k < NZ; k++)
            {
                int x = Math.Abs(i - NX / 2), y = Math.Abs((k + 4) % 9 - 4), rim = Math.Min(Math.Min(i, NX - 1 - i), Math.Min(k, NZ - 1 - k)); var c = rim == 0 ? LEAFGOLD : rim == 1 ? Lit(PLUSH, 1.2) : x + y == 4 ? LEAFGOLD : x + y < 2 ? Lit(PLUSH, 1.7) : x + y < 4 ? Lit(LAGOON, 1.7) : Lit(LAGOON, .85); double u = CELL * (i - NX / 2.0), w = z0 + CELL * k, l = .92 + .16 * Sculpt.Dice(i * 53 + k, 31);
                int f = m.Count, first = m.Tri.Count; foreach (var (a, b) in new[] { (0, 0), (1, 0), (1, 1), (0, 1) }) m.Corner(C(u + a * CELL, .0036, w + b * CELL), C(0, 1, 0), c, l); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first);
            }
        }

        // the stage: a deck of boards, its front with stars on painted panels, lamps in shells along its edge, two steps at the right end, two turned posts with the rod
        static void Stagedeck(Sculpt m, Rooms.Plan p, int seed)
        {
            const double H = Rooms.STAGEHALF, TOP = Rooms.DECK, F = Rooms.STAGEFRONT; double back = -p.B; const int N = 6; double half = (F - back) / N / 2; for (int k = 0; k < N; k++)
            {
                double joint = -H + 2 * H * (.22 + .56 * Sculpt.Dice(k, seed)); foreach (var (a, b) in new[] { (-H, joint), (joint, H) }) Beam(m, C((a + b) / 2, TOP - .0070, back + half * (2 * k + 1)), C((b - a) / 2 - .0008, .0070, half - .0009), Lit(HONEYWOOD, .92 + .30 * Sculpt.Dice(k * 2 + (a < joint - 1e-9 && b > joint ? 1 : 0), seed + 1)), seed + k, 2, .22);
            }
            foreach (int e in new[] { -1, 1 }) Beam(m, C(e * (H - .006), (TOP - .014) / 2, (F + back) / 2), C(.006, (TOP - .014) / 2, (F - back) / 2 - .002), Lit(OAKEN, .9), seed + 10 + e, 2, .3); Beam(m, C(0, (TOP - .014) / 2, F - .010), C(H, (TOP - .014) / 2, .0060), Lit(LAGOON, .55), seed + 12, 2, .1); Beam(m, C(0, TOP - .0060, F + .002), C(H + .004, .0068, .0080), Lit(LEAFGOLD, .80), seed + 13, 2, .5); Beam(m, C(0, .0070, F), C(H + .002, .0070, .0070), Lit(OAKEN, 1.1), seed + 14, 2, .4);
            const int P = 8; for (int k = 0; k < P; k++) { double u = -H + H / P * (2 * k + 1); Beam(m, C(u, .0425, F - .0030), C(H / P - .014, .0230, .0030), Lit(LAGOON, 1.15), seed + 20 + k, 2, .4); Fivepoints(m, C(u, .0420, F + .0008), .0190, LEAFGOLD, false); if (k > 0) Beam(m, C(u - H / P, .0420, F - .0010), C(.0052, .0290, .0052), Lit(OAKEN, 1.3), seed + 30 + k, 2, .4); }
            // the lamps: a gilded shell towards the benches, the flame's light behind it
            for (int k = 0; k < 7; k++) { double u = -.660 + .220 * k; Plate(m, 8, 4, (s, t) => { double a = Math.PI * s, r = .0260 * t; return C(u + r * Math.Cos(a), TOP + .0010 + r * Math.Sin(a), F - .0060 + .0090 * (1 - t * t)); }, (s, t) => .0010, (s, t, up) => Lit(LEAFGOLD, up > 0 ? .85 + .30 * (Math.Round(s * 8) % 2) : 1.2)); Orb(m, C(u, TOP + .0110, F - .0130), .0110, .0110, .0060, y => LAMPGLASS, 10, 6); }
            // the steps
            double w = Rooms.STAIRW; const double Q = Rooms.STAIRHALF; for (int k = 0; k < 2; k++) { double a = H + .110 * k + .001, y = TOP * (2 - k) / 3; Beam(m, C(a + .055, y - .0065, w), C(.0560, .0065, Q), Lit(HONEYWOOD, 1.05 + .1 * k), seed + 40 + k, 2, .4); foreach (int e in new[] { -1, 1 }) Beam(m, C(a + .054, (y - .013) / 2, w + e * (Q - .008)), C(.0530, (y - .013) / 2, .0060), Lit(OAKEN, 1), seed + 43 + k, 2, .3); Beam(m, C(a + .106, (y - .013) / 2, w), C(.0030, (y - .013) / 2, Q - .012), Lit(OAKEN, .85), seed + 45 + k, 2, .2); }
            foreach (int e in new[] { -1, 1 })
            {
                double u = e * Rooms.POSTU; Turn(m, new[,] { { .0270, 0 }, { .0280, .0120 }, { .0190, .0200 }, { .0190, .0300 }, { .0230, .0420 }, { .0150, .0560 }, { .0130, .1200 }, { .0165, .2100 }, { .0165, .2200 }, { .0140, .3800 }, { .0125, .6760 }, { .0190, .7060 }, { .0125, .7200 }, { .0125, .7620 }, { .0180, .7690 }, { .0235, .7860 }, { .0210, .8030 }, { .0100, .8140 }, { 0, .8180 } }, 16, (k, a) => k is 1 or 4 or 7 or 8 or 11 || k > 13 ? LEAFGOLD : Lit(PLUSH, 1.25), C(u, 0, F));
            }
            m.Stick(new[] { C(-Rooms.POSTU, Rooms.RODY, F), C(0, Rooms.RODY - .002, F), C(Rooms.POSTU, Rooms.RODY, F) }, Even(3, .0056), LEAFGOLD, t => 1, 9);
        }

        // one half of the curtain, e: on which side it hangs. It is one wide and is drawn as wide as it is just now; folds, a band of gold and a fringe
        public static void Curtainhalf(Sculpt m, int e)
        {
            const int FOLDS = 13; double[] rows = { 0, .30, .62, .872, .876, .908, .912, .948, .952, 1 }; double Down(double t) { double r = Math.Max(0, Math.Min(1, t)) * (rows.Length - 1); int k = Math.Min(rows.Length - 2, (int)r); return rows[k] + (rows[k + 1] - rows[k]) * (r - k); } double high = Rooms.RODY - Rooms.DECK - .008;
            Plate(m, FOLDS * 8, rows.Length - 1, (s, t) => { double d = Down(t), w = 2 * Math.PI * FOLDS * s; return C(e * (1 - s), Rooms.RODY - high * d, (.0125 + .0050 * d) * Math.Sin(w) + .0035 * d * Math.Sin(w * .37 + 1)); }, (s, t) => .0011, (s, t, up) => { int k = (int)Math.Round(t * (rows.Length - 1)); double shade = .74 + .40 * (.5 + .5 * Math.Sin(2 * Math.PI * FOLDS * s + (up > 0 ? 0 : Math.PI))); return k is 4 or 5 ? Lit(LEAFGOLD, shade) : k > 7 ? Lit(LEAFGOLD, shade * (Math.Round(s * FOLDS * 8) % 2 == 0 ? .72 : 1.02)) : Lit(PLUSH, shade * 1.25); });
        }

        // waves sawn out of boards and painted: they lean over; row: each a little darker and higher than the one before it
        public static void Stagewaves(Sculpt m, int row)
        {
            double high = new[] { .052, .078, .150 }[row], swell = new[] { .030, .034, .030 }[row], shift = row * .37; const double L = .146; double Crest(double u) { double t = u / L + shift; t -= Math.Floor(t); return high + swell * (t < .68 ? Ease(0, .68, t) : 1 - Ease(.68, 1, t)); } var deep = Lit(LAGOON, new[] { 1.5, 1.1, .85 }[row]); var pale = Mix(Lit(LAGOON, new[] { 2.6, 2.1, 1.7 }[row]), PAINTBLUE, .30);
            Cutout(m, C(0, 0, 0), 132, -.860, .860, u => 0, u => Crest(u) - .001, .0070, deep, pale); Cutout(m, C(0, 0, .0045), 132, -.860, .860, u => Crest(u) - .0115, u => Crest(u), .0030, SHEETED, C(.930, .940, .920)); Cutout(m, C(0, 0, .0042), 132, -.860, .860, u => Math.Max(.002, Crest(u) - .036), u => Crest(u) - .029, .0020, Mix(pale, SHEETED, .45), Mix(pale, SHEETED, .45));
        }

        // the ship: a side of boards with a gilded strake and round windows, a wheel; behind it the mast with a striped sail. It rocks about its waterline
        public static void Stageship(Sculpt m)
        {
            const double L = .345; double Rail(double u) => .148 + .075 * Math.Pow(Math.Abs(u) / L, 2.4) * (u > 0 ? 1.25 : 1); double Keel(double u) => -.030 + .120 * Math.Pow(Math.Abs(u) / L, 3); var wood = C(.300, .140, .050);
            Cutout(m, C(0, 0, 0), 44, -L, L, Keel, Rail, .0080, Lit(wood, .75), Lit(wood, 1.25)); Cutout(m, C(0, 0, .0052), 44, -L, L, u => Rail(u) - .016, u => Rail(u) + .004, .0034, LEAFGOLD, LEAFGOLD); Cutout(m, C(0, 0, .0050), 44, -L + .012, L - .012, u => Math.Max(Keel(u), Rail(u) - .064), u => Rail(u) - .054, .0024, SHEETED, SHEETED); Cutout(m, C(0, 0, .0050), 44, -L + .030, L - .030, u => Math.Max(Keel(u), Rail(u) - .082), u => Math.Max(Keel(u), Rail(u) - .068), .0024, Lit(PLUSH, 1.5), Lit(PLUSH, 1.5));
            foreach (double u in new[] { -.205, -.075, .075, .205 }) { double y = Rail(u) - .035; Flatshape(m, C(u, y, .0074), LEAFGOLD, false, Circled(.0150, 18)); Flatshape(m, C(u, y, .0082), C(.060, .260, .330), false, Circled(.0104, 16)); }
            // an anchor at the bow
            m.Stick(new[] { C(.285, .150, .0085), C(.285, .094, .0085) }, Even(2, .0030), WROUGHT, t => 1.4, 6); m.Stick(new[] { C(.262, .112, .0085), C(.270, .097, .0085), C(.285, .091, .0085), C(.300, .097, .0085), C(.308, .112, .0085) }, new[] { .0014, .0030, .0034, .0030, .0014 }, WROUGHT, t => 1.4, 6); m.Stick(new[] { C(.272, .140, .0085), C(.298, .140, .0085) }, Even(2, .0024), WROUGHT, t => 1.4, 5);
            // the wheel before the one who steers
            var hub = C(.170, .212, .030); m.Stick(new[] { C(.170, .120, .012), C(.170, .212, .020) }, Even(2, .0065), Lit(OAKEN, 1.1), t => 1, 7); var rim = new double[25][]; for (int k = 0; k <= 24; k++) { double w = 2 * Math.PI * k / 24; rim[k] = Plus(hub, C(.040 * Math.Cos(w), .040 * Math.Sin(w), 0), 1); } m.Stick(rim, Even(25, .0042), Lit(OAKEN, 1.5), t => 1, 7); for (int k = 0; k < 8; k++) { double w = Math.PI * k / 4; var d = C(Math.Cos(w), Math.Sin(w), 0); m.Stick(new[] { hub, Plus(hub, d, .044), Plus(hub, d, .058) }, new[] { .0024, .0028, .0036 }, Lit(OAKEN, 1.6), t => 1, 5); } Orb(m, hub, .0090, .0090, .0070, y => LEAFGOLD, 10, 7);
            // the mast, its yard, a sail full of wind, a pennant
            const double Z = -.118; m.Stick(new[] { C(0, 0, Z), C(0, .300, Z), C(0, .505, Z) }, new[] { .0110, .0095, .0060 }, Lit(OAKEN, 1.2), t => 1, 9); Orb(m, C(0, .508, Z), .0095, .0095, .0095, y => LEAFGOLD, 10, 7); m.Stick(new[] { C(-.215, .462, Z + .010), C(0, .466, Z + .010), C(.215, .462, Z + .010) }, new[] { .0045, .0065, .0045 }, Lit(OAKEN, 1.4), t => 1, 7);
            const int STRIPES = 7; Plate(m, STRIPES * 4, 10, (s, t) => { double x = s * 2 - 1, wide = .200 + .016 * t; return C(x * wide, .458 - .235 * t + .018 * t * x * x, Z + .014 + .050 * Math.Sin(Math.PI * Math.Min(1, t * 1.05)) * (1 - x * x * .55)); }, (s, t) => .0014, (s, t, up) => (int)Math.Min(STRIPES - 1, Math.Floor(s * STRIPES + 1e-6)) % 2 == 0 ? ROOMROSE : SHEETED);
            Cutout(m, C(0, .480, Z), 14, .004, .110, u => .004 + .10 * u + .006 * Math.Sin(u * 60), u => .034 - .14 * u + .006 * Math.Sin(u * 60), .0020, Lit(LAGOON, 1.6), Lit(LAGOON, 2.0)); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(0, .470, Z), C(e * .290, .170, Z + .060) }, Even(2, .0017), HEMPEN, t => 1, 4);
        }

        // the moon and the stars, of gilded paper on threads; it hangs from the rod's height
        public static void Papermoon(Sculpt m)
        {
            double top = Rooms.RODY - Rooms.DECK, x = .015, y = top - .118; const double R = .092, r = .078, OFF = .045; const int N = 40; var gold = C(.900, .640, .210); double span = Math.Acos((OFF * OFF + R * R - r * r) / (2 * OFF * R));
            double[] Out(double t) { double w = span + (2 * Math.PI - 2 * span) * t; return C(x + R * Math.Cos(w), y + R * Math.Sin(w), 0); } double q = Math.Asin(Math.Min(1, R * Math.Sin(span) / r)); double inner = R * Math.Cos(span) - OFF >= 0 ? q : Math.PI - q; double[] In(double t) { double w = inner + (2 * Math.PI - 2 * inner) * t; return C(x + OFF + r * Math.Cos(w), y + r * Math.Sin(w), 0); }
            foreach (int s in new[] { 1, -1 }) { int f = m.Count, first = m.Tri.Count; for (int k = 0; k <= N; k++) for (int j = 0; j < 3; j++) { double t = (double)k / N; var a = Out(t); var b = In(t); var at = Mix(a, b, j / 2.0); at[2] = s * (j == 1 ? .0120 : .0020) * Math.Sin(Math.PI * Math.Min(1, Math.Max(0, t * .98 + .01))); m.Corner(at, Sculpt.Unit(C((j - 1) * -Math.Cos(span + (2 * Math.PI - 2 * span) * t) * .5, (j - 1) * -Math.Sin(span + (2 * Math.PI - 2 * span) * t) * .5, s)), gold, j == 1 ? 1.12 : .95); } for (int k = 0; k < N; k++) for (int j = 0; j < 2; j++) { int a = f + 3 * k + j; m.Lay(a, a + 1, a + 3); m.Lay(a + 1, a + 4, a + 3); } m.Settle(first); }
            // it smiles with its eye shut
            m.Stick(new[] { C(x - .066, y + .020, .0120), C(x - .058, y + .013, .0135), C(x - .048, y + .020, .0120) }, new[] { .0010, .0018, .0010 }, DARKWOOD, t => 1, 5); m.Stick(new[] { C(x - .062, y - .032, .0110), C(x - .050, y - .040, .0125), C(x - .038, y - .038, .0100) }, new[] { .0010, .0019, .0010 }, Lit(PLUSH, 1.4), t => 1, 5); Orb(m, C(x - .066, y - .012, .0110), .0085, .0060, .0020, t => C(.900, .400, .200), 9, 5);
            m.Stick(new[] { C(x, top, 0), C(x, y + R - .002, 0) }, Even(2, .0010), HEMPEN, t => 1, 3); foreach (var (u, h, s) in new[] { (-.560, .150, .026), (-.400, .090, .034), (-.245, .175, .022), (.215, .095, .024), (.375, .160, .034), (.560, .085, .026) }) { m.Stick(new[] { C(u, top, 0), C(u, top - h + s * .9, 0) }, Even(2, .0009), HEMPEN, t => 1, 3); Fivepoints(m, C(u, top - h, 0), s, gold, true, u); }
        }

        // a fence with sunflowers behind it and a cock on it, for the dance
        public static void Stagefence(Sculpt m)
        {
            for (int k = 0; k < 19; k++) { double u = -.720 + .080 * k, h = .150 + .012 * Sculpt.Dice(k, 41); var c = Lit(SHEETED, .86 + .16 * Sculpt.Dice(k, 42)); Beam(m, C(u, h / 2, 0), C(.0220, h / 2, .0040), c, 3300 + k, 3, .3); Flatshape(m, C(u, h, 0), c, true, (-.0220, 0), (.0220, 0), (0, .0230)); } foreach (double y in new[] { .045, .115 }) Beam(m, C(0, y, -.0070), C(.745, .0085, .0035), Lit(SHEETED, .80), 3330, 2, .3);
            foreach (var (u, h, r) in new[] { (-.640, .330, .052), (-.480, .262, .044), (-.330, .345, .056), (-.150, .270, .044), (.120, .300, .050), (.300, .250, .042), (.455, .350, .056), (.620, .285, .048) })
            {
                m.Stick(new[] { C(u + .012, 0, -.022), C(u + .004, h * .55, -.024), C(u, h, -.018) }, Even(3, .0050), Lit(MEADOWED, .8), t => 1, 6); foreach (int e in new[] { -1, 1 }) Flatshape(m, C(u + .004, h * (e < 0 ? .62 : .50), -.020), Lit(MEADOWED, e < 0 ? 1.1 : .9), true, (0, 0), (e * .030, .026), (e * .062, .018), (e * .040, -.004));
                for (int k = 0; k < 16; k++) { double w = 2 * Math.PI * k / 16 + u, a = .20; Flatshape(m, C(u, h, -.012 + .0018 * (k % 2)), k % 2 == 0 ? C(.930, .600, .050) : C(.860, .470, .030), true, (r * .40 * Math.Cos(w - a), r * .40 * Math.Sin(w - a)), (r * .82 * Math.Cos(w - .15), r * .82 * Math.Sin(w - .15)), (r * 1.06 * Math.Cos(w), r * 1.06 * Math.Sin(w)), (r * .82 * Math.Cos(w + .15), r * .82 * Math.Sin(w + .15)), (r * .40 * Math.Cos(w + a), r * .40 * Math.Sin(w + a))); } Orb(m, C(u, h, -.010), r * .52, r * .52, .0090, y => C(.180, .080, .030), 14, 8);
            }
            var cock = C(-.080, .172, .001); Flatshape(m, cock, ROOMROSE, true, (-.034, .016), (-.010, 0), (.020, .004), (.034, .030), (.012, .040), (-.016, .034)); Flatshape(m, Plus(cock, C(0, 0, .0004), 1), Lit(ROOMROSE, 1.1), true, (.014, .026), (.036, .024), (.040, .054), (.030, .064), (.018, .052)); foreach (var (a, c) in new[] { (.55, LEAFGOLD), (.95, Lit(LAGOON, 1.8)), (1.35, ROOMOCHRE) }) Flatshape(m, Plus(cock, C(-.026, .022, 0), 1), c, true, (0, 0), (-.034 * Math.Cos(a) - .010, .040 * Math.Sin(a)), (-.052 * Math.Cos(a) - .004, .056 * Math.Sin(a)), (-.030 * Math.Cos(a) + .006, .052 * Math.Sin(a)));
            foreach (double q in new[] { .024, .031, .038 }) Flatshape(m, Plus(cock, C(q, .066, .0010), 1), Lit(PLUSH, 2), true, Circled(.0052, 9)); Flatshape(m, Plus(cock, C(.0400, .0520, .0010), 1), LEAFGOLD, true, (0, -.004), (.013, 0), (0, .005)); Flatshape(m, Plus(cock, C(.0320, .0560, .0026), 1), DARKWOOD, false, Circled(.0020, 7));
        }

        // a rail with costumes, hats on the shelf over it, a trunk below
        static void Costumerack(Sculpt m, int seed)
        {
            double u = Rooms.RACK[0], w = Rooms.RACK[1]; const double HALF = .188, RAIL = .350; foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(u + e * HALF, 0, w - .040), C(u + e * HALF, RAIL + .036, w) }, Even(2, .0085), Lit(OAKEN, 1.2), t => 1, 7); m.Stick(new[] { C(u + e * HALF, 0, w + .050), C(u + e * HALF, RAIL - .02, w + .004) }, Even(2, .0085), Lit(OAKEN, 1.2), t => 1, 7); } m.Stick(new[] { C(u - HALF - .012, RAIL, w), C(u + HALF + .012, RAIL, w) }, Even(2, .0064), LEAFGOLD, t => 1, 8); Beam(m, C(u, RAIL + .042, w), C(HALF + .016, .0065, .040), Lit(OAKEN, 1.35), seed, 2, .4);
            for (int k = 0; k < 6; k++) { int kind = k; Ornaments.Put(m, q => Costumed(q, kind), C(u - .155 + .062 * k, RAIL, w + .004), 1, -.62 + .10 * (Sculpt.Dice(k, seed) - .5)); }
            // a crown, a top hat with a ribbon, a pointed cap with a bell
            double y = RAIL + .0485; Turn(m, new[,] { { .0290, 0 }, { .0300, .0060 }, { .0300, .0260 }, { .0285, .0260 }, { .0280, 0 } }, 20, (k, a) => k == 1 ? Lit(LEAFGOLD, .8) : LEAFGOLD, C(u - .125, y, w)); for (int k = 0; k < 7; k++) { double a = 2 * Math.PI * k / 7; double[] Q(double b, double h) => C(u - .125 + .0296 * Math.Cos(b), y + h, w + .0296 * Math.Sin(b)); m.Stick(new[] { Q(a, .022), Q(a, .044) }, new[] { .0085, .0008 }, LEAFGOLD, t => 1, 5); Orb(m, Q(a, .046), .0036, .0036, .0036, t => k % 2 == 0 ? Lit(PLUSH, 2) : Lit(LAGOON, 2.4), 7, 5); }
            Turn(m, new[,] { { .0460, .0010 }, { .0470, .0040 }, { .0300, .0060 }, { .0290, .0070 }, { .0290, .0160 }, { .0288, .0170 }, { .0320, .0580 }, { .0300, .0610 }, { 0, .0610 } }, 22, (k, a) => k is 3 or 4 ? Lit(PLUSH, 1.8) : C(.045, .042, .050), C(u - .010, y, w)); m.Stick(new[] { C(u + .115, y, w), C(u + .118, y + .050, w), C(u + .136, y + .082, w + .006), C(u + .160, y + .078, w + .012) }, new[] { .0330, .0190, .0090, .0040 }, Lit(LAGOON, 1.8), t => 1 + .16 * Math.Sin(t * 40), 14); Orb(m, C(u + .164, y + .076, w + .013), .0080, .0080, .0080, t => LEAFGOLD, 9, 6);
            // the trunk with a mask on its lid
            double tw = w + .150, tu = u + .070; Beam(m, C(tu, .040, tw), C(.096, .040, .056), Lit(LAGOON, .75), seed + 10, 2, .3); Beam(m, C(tu, .087, tw), C(.099, .0090, .059), Lit(LAGOON, .95), seed + 11, 2, .5); foreach (int e in new[] { -1, 1 }) Beam(m, C(tu + e * .066, .049, tw), C(.0070, .0480, .0605), Lit(LEAFGOLD, .75), seed + 12, 1, .4); Orb(m, C(tu, .074, tw + .058), .0085, .0105, .0040, t => LEAFGOLD, 9, 6); Theatremask(m, C(tu - .010, .108, tw - .006), C(-.1, .94, .34), C(0, .34, -.94), .82, true);
        }
        // a costume on its hanger: how wide it is from the shoulders to the hem, and what it is painted with
        static void Costumed(Sculpt m, int kind)
        {
            m.Stick(new[] { C(0, .004, 0), C(.006, .0090, 0), C(0, -.004, 0), C(0, -.016, 0) }, Even(4, .0014), WROUGHT, t => 1.6, 4); double high = new[] { .215, .130, .205, .175, .140, .165 }[kind]; double Wide(double t) => t < .10 ? .016 + .030 * Ease(0, .10, t) : kind is 0 or 2 ? .034 + .036 * t : kind == 3 ? .036 + .018 * t : .040; var ink = C(.040, .038, .055);
            double[] Dye(double s, double t)
            {
                double x = s * 2 - 1; switch (kind)
                {
                    case 0: return t > .90 || Math.Abs(x) < .16 ? Sculpt.Dice((int)(s * 12) * 7 + (int)(t * 14), 5) < .16 ? ink : SHEETED : Lit(PLUSH, 1.7);
                    case 1: return t < .16 ? PAINTBLUE : (int)Math.Round(t * 14) % 2 == 0 ? SHEETED : PAINTBLUE;
                    case 2: return t > .92 || Math.Abs(x) < .12 ? LEAFGOLD : t < .30 && Math.Abs(x) > .5 ? SHEETED : Lit(LAGOON, 1.6);
                    case 3: return Math.Abs(x) < .10 ? SHEETED : Math.Abs(Math.Abs(x) - .25) < .10 && (int)Math.Round(t * 14) % 3 == 0 ? LEAFGOLD : ink;
                    case 4: return (int)Math.Round(t * 14) / 2 % 2 == 0 ? C(.900, .580, .040) : ink;
                    default: { int d = ((int)Math.Round(s * 12) + (int)Math.Round(t * 14)) / 3 % 2 + ((int)Math.Round(s * 12) - (int)Math.Round(t * 14) + 30) / 3 % 2; return d == 0 ? ROOMOCHRE : d == 1 ? Lit(LAGOON, 1.7) : ROOMROSE; }
                }
            }
            Plate(m, 12, 14, (s, t) => { double x = s * 2 - 1; return C(x * Wide(t), -.016 - high * t - .010 * Math.Abs(x) * (1 - t), .0100 * Math.Cos(x * 1.5) + .0045 * t * Math.Sin(x * 9 + kind)); }, (s, t) => .0070 * (1 - Math.Pow(Math.Abs(s * 2 - 1), 3)) + .0014, (s, t, up) => Lit(Dye(s, t), up == 0 ? .8 : 1));
            if (kind != 4) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(e * .036, -.030, .006), C(e * .052, -.062, .010), C(e * .056, -.104, .012), C(e * .056, -.110, .012) }, new[] { .0120, .0125, .0130, .0125 }, kind == 0 ? Lit(PLUSH, 1.5) : kind == 1 ? SHEETED : kind == 2 ? SHEETED : kind == 3 ? ink : ROOMOCHRE, t => t > .9 && kind == 0 ? 2.2 : 1, 8);
        }
        // a mask that laughs, or one that is sad; g: where it looks, up: where its forehead is
        static void Theatremask(Sculpt m, double[] at, double[] g, double[] up, double size, bool glad) => Posed(m, at, Sculpt.Unit(g), up, q =>
        {
            Orb(q, C(0, 0, 0), .0400 * size, .0160 * size, .0520 * size, y => Lit(SHEETED, .96), 20, 14); foreach (int e in new[] { -1, 1 }) { var eye = new double[5][]; for (int k = 0; k < 5; k++) { double x = (k - 2) / 2.0; eye[k] = C(size * (e * .0160 + .0085 * x), size * (.0150 - .0014 * Math.Abs(e * .016 + .0085 * x) / .02), size * (.0130 + (glad ? .0040 : -.0040) * (1 - x * x))); } q.Stick(eye, new[] { .0012 * size, .0034 * size, .0040 * size, .0034 * size, .0012 * size }, DARKWOOD, t => .7, 6); Orb(q, C(size * e * .0225, size * .0118, size * -.0060), .0075 * size, .0030 * size, .0060 * size, y => glad ? ROOMROSE : Lit(LAGOON, 2), 9, 5); }
            var lips = new double[7][]; for (int k = 0; k < 7; k++) { double x = (k - 3) / 3.0; lips[k] = C(size * .0200 * x, size * (.0136 - .0040 * x * x), size * (-.0220 + (glad ? .0100 : -.0100) * x * x)); } q.Stick(lips, new[] { .0010, .0032, .0046, .0052, .0046, .0032, .0010 }.Select(r => r * size).ToArray(), Lit(PLUSH, 1.5), t => 1, 7); q.Stick(new[] { C(0, .0150 * size, .0080 * size), C(0, .0195 * size, -.0060 * size) }, new[] { .0030 * size, .0050 * size }, Lit(SHEETED, .90), t => 1, 7);
        });

        // a flat shape on a wall, d before it
        static void Wallshape(Sculpt m, Rooms.Plan p, int side, double d, double[] c, params (double s, double y)[] at) { int f = m.Count, first = m.Tri.Count; foreach (var (s, y) in at) m.Corner(Onwall(p, side, s, y, d), Inward(side), c); for (int k = 1; k + 1 < at.Length; k++) m.Lay(f, f + k, f + k + 1); m.Settle(first); }

        static void Concerthangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 3400 + side * 40; if (side == 3) { Backcloth(m, p, seed); return; }
            if (side == 1)
            {
                // the playbill: the ship under the moon, lines for the names; and the two masks
                const double S = .400, Y = .400; Hungup(m, p, 1, S, Y, .092, .122, (a, b) => b > .62 ? Lit(PLUSH, 1.5) : C(.880, .790, .590), seed, .012); Wallshape(m, p, 1, .0066, Lit(LAGOON, 1.5), (S - .080, Y - .030), (S + .080, Y - .030), (S + .080, Y - .012), (S - .080, Y - .012)); Wallshape(m, p, 1, .0070, ROOMROSE, (S - .046, Y + .002), (S - .030, Y - .020), (S + .034, Y - .020), (S + .052, Y + .002)); Wallshape(m, p, 1, .0070, DARKWOOD, (S - .002, Y), (S + .002, Y), (S + .002, Y + .066), (S - .002, Y + .066)); Wallshape(m, p, 1, .0074, SHEETED, (S + .006, Y + .008), (S + .042, Y + .010), (S + .006, Y + .062)); Wallshape(m, p, 1, .0074, SHEETED, (S - .006, Y + .010), (S - .006, Y + .052), (S - .032, Y + .012));
                Wallshape(m, p, 1, .0074, LEAFGOLD, Circled(.0110, 14).Select(q => (S - .058 + q.Item1, Y + .050 + q.Item2)).ToArray()); for (int k = 0; k < 4; k++) { double half = .062 - .010 * (k % 2) - .012 * (k / 3); Wallshape(m, p, 1, .0068, k == 0 ? Lit(PLUSH, 1.4) : DARKWOOD, (S - half, Y - .052 - .017 * k), (S + half, Y - .052 - .017 * k), (S + half, Y - .045 - .017 * k), (S - half, Y - .045 - .017 * k)); }
                for (int k = 0; k < 5; k++) { double s = S - .056 + .028 * k; Wallshape(m, p, 1, .0070, LEAFGOLD, (s - .0085, Y + .096), (s, Y + .087), (s + .0085, Y + .096), (s, Y + .105)); }
                Theatremask(m, Onwall(p, 1, -.350, .450, .0140), C(1, 0, 0), C(0, 1, .16), 1.25, true); Theatremask(m, Onwall(p, 1, -.445, .400, .0120), C(1, 0, 0), C(0, 1, -.18), 1.25, false); return;
            }
            if (side == 0) foreach (int e in new[] { -1, 1 })
            {
                // pictures of what was played here: the moon over the sea, sunflowers
                double S = e * .395; const double Y = .440; Hungup(m, p, 0, S, Y, .092, .070, (a, b) => e < 0 ? b < -.25 ? Lit(LAGOON, 1.0) : PAINTBLUE : b < -.35 ? MEADOWED : C(.560, .740, .800), seed + 5 + e, .012); if (e < 0) { Wallshape(m, p, 0, .0066, C(.920, .780, .420), Circled(.0230, 22).Select(q => (S + .022 + q.Item1, Y + .026 + q.Item2)).ToArray()); for (int k = 0; k < 4; k++) Wallshape(m, p, 0, .0066, C(.850, .780, .520), (S + .006 + .004 * k, Y - .026 - .010 * k), (S + .038 - .004 * k, Y - .026 - .010 * k), (S + .038 - .004 * k, Y - .022 - .010 * k), (S + .006 + .004 * k, Y - .022 - .010 * k)); }
                else foreach (var (s, y, r) in new[] { (-.050, .012, .0210), (.004, .030, .0250), (.054, .006, .0200) }) { Wallshape(m, p, 0, .0064, Lit(MEADOWED, .6), (S + s - .002, Y - .058), (S + s + .002, Y - .058), (S + s + .002, Y + y), (S + s - .002, Y + y)); for (int k = 0; k < 6; k++) { double w = Math.PI * k / 3; Wallshape(m, p, 0, .0068 + .0001 * k, C(.930, .600, .050), (S + s, Y + y), (S + s + r * Math.Cos(w - .32), Y + y + r * Math.Sin(w - .32)), (S + s + r * 1.12 * Math.Cos(w), Y + y + r * 1.12 * Math.Sin(w)), (S + s + r * Math.Cos(w + .32), Y + y + r * Math.Sin(w + .32))); } Wallshape(m, p, 0, .0078, C(.180, .080, .030), Circled(r * .48, 12).Select(q => (S + s + q.Item1, Y + y + q.Item2)).ToArray()); }
            }
        }

        // the painted cloth at the back of the stage, laid of sheets one before the other: a sky with the sun and clouds, hills with a lighthouse, the sea with sails
        static void Backcloth(Sculpt m, Rooms.Plan p, int seed)
        {
            const double H = .785, LOW = Rooms.DECK, TOP = .598; double z = -p.B; double[] At(double d) => C(0, 0, z + d); Cutout(m, At(.0060), 1, -H, H, u => .250, u => TOP, 0, C(.880, .740, .520), C(.260, .520, .680)); Beam(m, C(0, TOP + .004, z + .010), C(H + .010, .0080, .0080), Lit(OAKEN, 1.3), seed, 2, .4);
            var sun = C(.330, .455, z + .0070); for (int k = 0; k < 14; k++) { double w = 2 * Math.PI * k / 14; Flatshape(m, sun, k % 2 == 0 ? C(.930, .600, .100) : C(.900, .440, .080), false, (.052 * Math.Cos(w - .17), .052 * Math.Sin(w - .17)), (.092 * Math.Cos(w), .092 * Math.Sin(w)), (.052 * Math.Cos(w + .17), .052 * Math.Sin(w + .17))); } Flatshape(m, Plus(sun, C(0, 0, .0006), 1), C(.960, .720, .200), false, Circled(.0500, 30));
            foreach (var (u, y, k, d) in new[] { (-.560, .505, 1.0, .0082), (-.080, .530, .75, .0084), (.560, .520, .90, .0082), (.250, .425, .62, .0086) }) { double Puff(double x) { double best = 0; foreach (var (cx, cy, r) in new[] { (-.062, .004, .030), (-.020, .018, .040), (.030, .012, .034), (.070, .002, .024) }) { double q = r * r - (x / k - cx) * (x / k - cx); if (q > 0) best = Math.Max(best, cy + Math.Sqrt(q)); } return best * k; } Cutout(m, C(u, y, z + d), 60, -.094 * k, .094 * k, x => 0, Puff, 0, C(.780, .830, .840), C(.930, .920, .880)); }
            double Far(double u) => .305 + .042 * Math.Sin(u * 5.2 + 1.2) + .018 * Math.Sin(u * 11 + .4); double Near(double u) => .262 + .040 * Math.Sin(u * 3.4 + 3.6) + .012 * Math.Sin(u * 9); Cutout(m, At(.0090), 70, -H, H, u => .180, Far, 0, C(.200, .420, .360), C(.280, .520, .440)); Cutout(m, At(.0100), 70, -H, H, u => .170, Near, 0, C(.120, .330, .080), C(.260, .500, .110));
            // the lighthouse on its hill
            const double X = -.460; double foot = Near(X) - .012, lz = z + .0108; for (int k = 0; k < 5; k++) { double a = .030 - .0028 * k, b = a - .0028, y0 = foot + .030 * k; Flatshape(m, C(X, y0, lz), k % 2 == 0 ? ROOMROSE : SHEETED, false, (-a, 0), (a, 0), (b, .030), (-b, .030)); } double head = foot + .150; Flatshape(m, C(X, head, lz), DARKWOOD, false, (-.024, 0), (.024, 0), (.024, .005), (-.024, .005)); Flatshape(m, C(X, head + .005, lz), LAMPGLASS, false, (-.012, 0), (.012, 0), (.012, .022), (-.012, .022)); Flatshape(m, C(X, head + .027, lz), ROOMROSE, false, (-.018, 0), (.018, 0), (0, .020));
            // firs on the hills, small houses
            foreach (double u in new[] { -.700, -.655, -.300, -.255, .120, .160, .470, .690 }) for (int k = 0; k < 3; k++) { double y = Near(u) - .006 + .016 * k, a = .017 - .004 * k; Flatshape(m, C(u, y, z + .0106 + .0002 * k), Lit(C(.050, .200, .080), 1 + .22 * k), false, (-a, 0), (a, 0), (0, .026)); } foreach (var (u, c) in new[] { (-.040, ROOMOCHRE), (.030, Lit(LAGOON, 1.8)), (.560, SHEETED) }) { double y = Near(u) - .010; Flatshape(m, C(u, y, z + .0112), c, false, (-.018, 0), (.018, 0), (.018, .022), (-.018, .022)); Flatshape(m, C(u, y + .022, z + .0113), ROOMROSE, false, (-.023, 0), (.023, 0), (0, .019)); Flatshape(m, C(u, y + .005, z + .0114), DARKWOOD, false, (-.004, 0), (.004, 0), (.004, .010), (-.004, .010)); }
            // the sea in four bands of scales
            for (int k = 0; k < 4; k++) { double y = .222 - .036 * k, l = .062 + .012 * k; int band = k; Cutout(m, At(.0118 + .0012 * k), 150, -H, H, u => LOW, u => y + .013 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(2 * ((u / l + .5 * band) - Math.Floor(u / l + .5 * band)) - 1, 2))), 0, Mix(Lit(LAGOON, 2.4 - .5 * k), PAINTBLUE, .35), Mix(Lit(LAGOON, 3.4 - .6 * k), SHEETED, .16)); }
            foreach (var (u, k, c) in new[] { (.170, 1.0, SHEETED), (-.190, .72, ROOMOCHRE), (.640, .84, ROOMROSE) }) { double y = .208; Flatshape(m, C(u, y, z + .0124), DARKWOOD, false, (-.020 * k, .008 * k), (-.012 * k, 0), (.014 * k, 0), (.024 * k, .008 * k)); Flatshape(m, C(u, y + .010 * k, z + .0125), c, false, (.002 * k, 0), (.022 * k, .002 * k), (.002 * k, .044 * k)); Flatshape(m, C(u, y + .010 * k, z + .0125), Lit(c, .88), false, (-.002 * k, .002 * k), (-.002 * k, .036 * k), (-.016 * k, .003 * k)); }
            foreach (var (u, y) in new[] { (.050, .395), (.095, .412), (-.250, .420) }) foreach (int e in new[] { -1, 1 }) Flatshape(m, C(u, y, z + .0089), DARKWOOD, false, (0, 0), (e * .010, .0070), (e * .020, .0045), (e * .010, .0040));
        }
    }
}
