// Step U1193 (Core/Rooms, Core/HouseLife): a look into the hall. In the middle of its room stands a model of the player's own island, sawn from layers of wood: its shores and terraces as they are now, a small house where
// each building stands, cotton wool over the lands nobody has been to. Beside it the desk with the chronicle, the tall case of the tower's clock with its pendulum, the chest with the coins that wait, the board with the
// wish that is open; a clerk keeps the chronicle, and whoever wished for something comes to tell of it. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string COUNCIL = "bld_hall"; public const int CALLERS = 4;
        internal static readonly double[] MODEL = { .060, .030 }, CLERK = { -.360, -.190 }, TOWERCLOCK = { .420, -.338 }, COFFER = { .460, -.060 }, WAITING = { -.472, .140 }, SCROLLS = { 0, -.348 }; internal const double MODELHALF = .165, MODELTOP = .150, DIALUP = .452, HANGS = .372, WISHES = .118;
        internal const double LEFTLANE = -.180, RIGHTLANE = .312, FORELANE = .287, BACKLANE = -.226;      // the way round the model
        // what the camera goes up to at a touch: the model, the chronicle, the clock, the chest, the board
        public static readonly double[][] SIGHTS = { new[] { MODEL[0], .175, MODEL[1] }, new[] { CLERK[0], .240, CLERK[1] }, new[] { TOWERCLOCK[0], .400, TOWERCLOCK[1] }, new[] { COFFER[0], .090, COFFER[1] }, new[] { .500, .425, WISHES } };
        // where the pendulum and the hands of the clock turn
        public static double[] Pendulum() => new[] { TOWERCLOCK[0], HANGS, TOWERCLOCK[1] + .026 }; public static double[] Dial() => new[] { TOWERCLOCK[0], DIALUP, TOWERCLOCK[1] + .0560 };
        static Plan Council()
        {
            var p = new Plan { Model = COUNCIL, Rule = true, Floor = .145, Turn = Workplaces.Turn("hall"), U0 = -.580, U1 = .530, W0 = -.550, W1 = .300, Door = .005 }; Lay(p); p.Lime = new[] { .820, .700, .470 };
            // the windows as they were found on the model; the walls within end a little under their tops
            foreach (var (side, s) in new[] { (2, -.336), (2, .361), (3, .242), (3, -.242), (1, -.184), (1, .184) }) p.Holes[side].Add(new[] { s - .084, s + .084, .361, .588 }); foreach (var L in p.Holes) L.Sort((a, b) => a[0].CompareTo(b[0])); return p;
        }

        // the settlement as the model shows it: taken when the roof comes off
        public sealed class Relief
        {
            public const int N = 48; public readonly int I0, J0; public readonly int[] Level = new int[N * N], Tint = new int[N * N], Grows = new int[N * N]; public readonly bool[] Dark = new bool[N * N]; public readonly List<int[]> Houses = new List<int[]>();      // Grows: 1 a tree, 2 a stone; Dark: nobody has been there; a house: its cell, how many cells wide it is, its roof
            Relief(int i, int j) { I0 = i; J0 = j; }
            public static Relief Take(LandShape land, Lands lands, List<Building> list, int i, int j)
            {
                var r = new Relief(Math.Max(0, Math.Min(land.W - N, i + 1 - N / 2)), Math.Max(0, Math.Min(land.H - N, j + 1 - N / 2)));
                for (int b = 0; b < N; b++) for (int a = 0; a < N; a++)
                {
                    int c = land.Idx(a + r.I0, b + r.J0), q = b * N + a, o = land.Obj[c]; r.Level[q] = land.Heights[c]; r.Tint[q] = ChartArt.Plain(land, c); r.Dark[q] = r.Level[q] >= 2 && lands != null && lands.Hidden(c);
                    r.Grows[q] = land.Bld[c] != 0 ? 0 : o == Flora.T_TREE || o == Flora.T_ORCHARD || o == Flora.T_FRUIT ? 1 : o == Flora.T_BOULDER ? 2 : 0;
                }
                foreach (var b in list)
                {
                    int a = b.I - r.I0, e = b.J - r.J0; if (!b.Done || b.Ruin || a < 0 || e < 0 || a > N - 2 || e > N - 2 || r.Dark[e * N + a]) continue;
                    r.Houses.Add(new[] { a, e, b.T == "inn" || b.T == "school" || b.T == "nhall" || b.T == "boats" || b.T == "shipyard" ? 4 : 2, b.T == "hall" ? 2 : b.T == "house" ? (b.I * 7 + b.J * 3) % 2 : 3 });
                }
                return r;
            }
        }
    }

    public static partial class Herds
    {
        static readonly double[] TEALCLOTH = { .030, .190, .200 }, COTTON = { .860, .880, .900 };

        // a carpet knotted knot by knot, each of one colour: a field with lozenges, a chequered border between two lines of gold
        static void Patterned(Sculpt m, double u, double w, double half, double y)
        {
            const int N = 25; double knot = half / (N + .5); double[] Dye(int a, int b)
            {
                a = Math.Abs(a); b = Math.Abs(b); int edge = N - Math.Max(a, b); if (edge == 0 || edge == 5) return LEAFGOLD; if (edge < 5) return (a / 2 + b / 2) % 2 == 0 ? SHEETED : ROOMROSE; int k = (a + 5) % 10 - 5, l = (b + 5) % 10 - 5, d = Math.Abs(k) + Math.Abs(l); return d < 2 ? LEAFGOLD : d == 3 ? Lit(TEALCLOTH, 2.6) : d == 5 && Math.Abs(k) == 5 | Math.Abs(l) == 5 ? ROOMROSE : TEALCLOTH;
            }
            for (int a = -N; a <= N; a++) for (int b = -N; b <= N; b++) { int f = m.Count; double x = u + a * knot, z = w + b * knot, r = knot / 2, k = .90 + .18 * Sculpt.Dice(a * 61 + b, 5); var c = Dye(a, b); m.Corner(C(x - r, y, z - r), C(0, 1, 0), c, k); m.Corner(C(x - r, y, z + r), C(0, 1, 0), c, k); m.Corner(C(x + r, y, z + r), C(0, 1, 0), c, k); m.Corner(C(x + r, y, z - r), C(0, 1, 0), c, k); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            Beam(m, C(u, y / 2 - .0004, w), C(half, y / 2, half), Lit(LEAFGOLD, .7), 5, 1, .1);
        }

        static void Councilthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 2100; double[] D = Rooms.CLERK, B = Rooms.WAITING, S = Rooms.SCROLLS; Patterned(m, Rooms.MODEL[0], Rooms.MODEL[1], .262, .0034); Islandmodel(m, p.Land, seed);
            // the clerk sits with the back to the wall
            Posed(m, C(D[0], 0, D[1]), C(0, 1, 0), C(-1, 0, 0), q => Clerksdesk(q, 0, 0, seed + 60)); Roomlamp(m, p); Townclock(m, seed + 100); Coffer(m, p.Coins, seed + 140);
            // where one waits
            foreach (int e in new[] { -1, 1 }) Beam(m, C(B[0], .052, B[1] + e * .084), C(.030, .052, .010), Lit(OAKEN, 1.05), seed + 200 + e, 1, .3); Beam(m, C(B[0], .109, B[1]), C(.037, .006, .108), Lit(OAKEN, 1.25), seed + 203, 2, .4); foreach (int e in new[] { -1, 1 }) Pleasures.Cushion(m, B[0], .114, B[1] + e * .050, .033, .042, Lit(TEALCLOTH, 1.5), seed + 205 + e);
            // pigeonholes with rolled charts, on them a globe and a ship
            const double HALF = .124, HIGH = .172, DEEP = .031; Beam(m, C(S[0], HIGH / 2, S[1] - DEEP + .004), C(HALF - .004, HIGH / 2 - .002, .0030), Lit(DARKWOOD, .7), seed + 210, 1, .1); foreach (double y in new[] { .014, .092, HIGH }) Beam(m, C(S[0], y, S[1]), C(HALF + (y == HIGH ? .008 : 0), .0060, DEEP + (y == HIGH ? .006 : 0)), Lit(OAKEN, y == HIGH ? 1.35 : 1.1), seed + 211 + (int)(y * 100), 2, .4);
            for (int k = 0; k <= 4; k++) Beam(m, C(S[0] - HALF + .006 + (HALF - .006) * k / 2, HIGH / 2, S[1]), C(.0050, HIGH / 2 - .004, DEEP - .001), Lit(OAKEN, 1.15), seed + 220 + k, 2, .2);
            for (int k = 0; k < 8; k++) for (int r = 0; r < 3; r++) if (Sculpt.Dice(k * 3 + r, seed + 5) < .86)
            {
                double u = S[0] - HALF + .006 + (HALF - .006) * (k % 4 + .5) / 2 + (r == 2 ? 0 : r == 0 ? -.0130 : .0130), y = (k < 4 ? .031 : .109) + (r == 2 ? .021 : 0), front = S[1] + DEEP + .002 + .012 * Sculpt.Dice(k, seed + 6 + r); var paper = Lit(SHEETED, .80 + .24 * Sculpt.Dice(k * 5 + r, seed + 7));
                Posed(m, C(u, y, S[1] - .020), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0106, 0 }, { .0106, front - S[1] + .020 }, { .0082, front - S[1] + .020 }, { .0076, front - S[1] + .012 }, { 0, front - S[1] + .012 } }, 12, (g, a) => g < 2 ? paper : Lit(paper, .55))); if ((k + r) % 3 == 0) Posed(m, C(u, y, front - .014), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0110, 0 }, { .0113, .0030 }, { .0110, .0060 } }, 12, (g, a) => (k + r) % 2 == 0 ? ROOMROSE : Lit(TEALCLOTH, 2)));
            }
            Earthglobe(m, C(S[0] + .062, HIGH + .006, S[1]), .036, seed + 240); Smallship(m, C(S[0] - .052, HIGH + .006, S[1]), seed + 245); Townflag(m, C(-.474, 0, -.343), seed + 250);
        }

        // the table, a tray of blue sea and the land in it, layer over layer
        static void Islandmodel(Sculpt m, Rooms.Relief land, int seed)
        {
            double u = Rooms.MODEL[0], w = Rooms.MODEL[1]; const double H = Rooms.MODELHALF, TOP = Rooms.MODELTOP, SEA = TOP + .0040, FRAME = .0125; var wood = Lit(OAKEN, 1.25);
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Turn(m, new[,] { { .0085, 0 }, { .0150, .0090 }, { .0100, .0300 }, { .0140, .0700 }, { .0095, .1040 }, { .0160, .1180 }, { .0160, TOP - .010 } }, 10, (k, t) => wood, C(u + a * (H - .024), 0, w + b * (H - .024)));
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(u, TOP - .020, w + e * (H - .024)), C(H - .036, .0120, .0060), Lit(wood, .85), seed + e, 2, .3); Beam(m, C(u + e * (H - .024), TOP - .020, w), C(.0060, .0120, H - .036), Lit(wood, .85), seed + 3 + e, 2, .3); }
            Beam(m, C(u, TOP - .0020, w), C(H, .0055, H), wood, seed + 6, 2, .4); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u, TOP + .0090, w + e * (H - FRAME / 2)), C(H, .0070, FRAME / 2), Lit(wood, 1.15), seed + 7 + e, 2, .4); Beam(m, C(u + e * (H - FRAME / 2), TOP + .0090, w), C(FRAME / 2, .0070, H - FRAME - .0005), Lit(wood, 1.15), seed + 10 + e, 2, .4); foreach (int b in new[] { -1, 1 }) Beam(m, C(u + e * (H - .010), TOP + .0125, w + b * (H - .010)), C(.0110, .0050, .0110), GILDING, seed + 12, 1, .4); }
            const int N = Rooms.Relief.N; double cell = 2 * (H - FRAME) / N, x0 = u - H + FRAME, z0 = w - H + FRAME; double[] Dye(int hex, double k) => C(Math.Pow((hex >> 16 & 255) / 255.0, 2.2) * k, Math.Pow((hex >> 8 & 255) / 255.0, 2.2) * k, Math.Pow((hex & 255) / 255.0, 2.2) * k); const double LAYER = .0050;
            if (land == null) { Beam(m, C(u, SEA - .002, w), C(H - FRAME, .002, H - FRAME), LAGOON, seed + 15, 1, .1); return; }
            int At(int a, int b) => Math.Max(0, Math.Min(N - 1, b)) * N + Math.Max(0, Math.Min(N - 1, a)); int Level(int a, int b) { int q = At(a, b); return land.Dark[q] ? 1 : land.Level[q]; }
            // the sea: a net of the cells' own blues; what is dry lies on it
            { int f = m.Count, first = m.Tri.Count; for (int b = 0; b <= N; b++) for (int a = 0; a <= N; a++) { double r = 0, g = 0, l = 0; int n = 0; for (int q = -1; q <= 0; q++) for (int t = -1; t <= 0; t++) { int k = At(a + t, b + q); int hex = land.Level[k] >= 2 ? 0x74c5d6 : land.Tint[k]; r += hex >> 16 & 255; g += hex >> 8 & 255; l += hex & 255; n++; } m.Corner(C(x0 + a * cell, SEA + .0004 * Math.Sin(a * 1.7 + b * .6), z0 + b * cell), C(0, 1, 0), Dye((int)(r / n) << 16 | (int)(g / n) << 8 | (int)(l / n), .92 + .10 * Math.Sin(a * 1.1 + b * 1.9))); } for (int b = 0; b < N; b++) for (int a = 0; a < N; a++) { int k = f + b * (N + 1) + a; m.Lay(k, k + N + 1, k + 1); m.Lay(k + 1, k + N + 1, k + N + 2); } m.Settle(first); }
            // each layer: between four cells' middles its outline cuts off the corners that lie lower; its edge is bare wood
            for (int L = 2; L <= 9; L++) for (int b = -1; b < N; b++) for (int a = -1; a < N; a++)
            {
                int[] A = { a, a, a + 1, a + 1 }, Bz = { b, b + 1, b + 1, b }; int inn = 0, over = 0; var on = new bool[4]; for (int k = 0; k < 4; k++) { int v = Level(A[k], Bz[k]); on[k] = v >= L; if (on[k]) inn++; if (v > L) over++; } if (inn == 0 || over == 4) continue; double y = SEA + .0014 + LAYER * (L - 2), low = L == 2 ? SEA - .001 : y - LAYER;
                double[] Spot(double c, double d, double h) => C(x0 + Math.Max(0, Math.Min(N, c + .5)) * cell, h, z0 + Math.Max(0, Math.Min(N, d + .5)) * cell); var pts = new List<double[]>(); var tone = new List<double[]>(); var cut = new List<bool>();
                for (int k = 0; k < 4; k++) { int n = (k + 1) % 4; if (on[k]) { pts.Add(Spot(A[k], Bz[k], y)); tone.Add(Dye(land.Tint[At(A[k], Bz[k])], .94 + .10 * Sculpt.Dice(At(A[k], Bz[k]), 9))); cut.Add(false); } if (on[k] != on[n]) { int own = on[k] ? k : n; pts.Add(Spot((A[k] + A[n]) / 2.0, (Bz[k] + Bz[n]) / 2.0, y)); tone.Add(Dye(land.Tint[At(A[own], Bz[own])], .88)); cut.Add(true); } }
                int f = m.Count, first = m.Tri.Count; for (int k = 0; k < pts.Count; k++) m.Corner(pts[k], C(0, 1, 0), tone[k]); for (int k = 1; k + 1 < pts.Count; k++) m.Lay(f, f + k, f + k + 1); m.Settle(first);
                for (int k = 0; k < pts.Count; k++)
                {
                    int n = (k + 1) % pts.Count; if (!cut[k] || !cut[n]) continue; var q = pts[k]; var r = pts[n]; if (Math.Abs(q[0] - r[0]) + Math.Abs(q[2] - r[2]) < 1e-7) continue; double nx = r[2] - q[2], nz = q[0] - r[0]; double mx = (q[0] + r[0]) / 2, mz = (q[2] + r[2]) / 2, cx = pts.Average(v => v[0]), cz = pts.Average(v => v[2]); if (nx * (mx - cx) + nz * (mz - cz) < 0) { nx = -nx; nz = -nz; }
                    var face = Sculpt.Unit(C(nx, 0, nz)); var ply = Lit(L % 2 == 0 ? C(.560, .370, .190) : C(.430, .260, .120), 1); int e = m.Count, from = m.Tri.Count; m.Corner(q, face, ply); m.Corner(r, face, ply); m.Corner(C(r[0], low, r[2]), face, ply, .7); m.Corner(C(q[0], low, q[2]), face, ply, .7); m.Lay(e, e + 1, e + 2); m.Lay(e, e + 2, e + 3); m.Settle(from);
                }
            }
            double High(int a, int b) => SEA + .0014 + LAYER * Math.Max(0, Level(a, b) - 2);
            // sponge for the trees, pebbles, cotton wool over what is not known yet
            for (int b = 0; b < N; b++) for (int a = 0; a < N; a++)
            {
                int q = b * N + a; double x = x0 + (a + .5) * cell, z = z0 + (b + .5) * cell, luck = Sculpt.Dice(q, 21); if (land.Dark[q]) { if ((a + b * 2) % 4 == 0) Orb(m, C(x, SEA + .003, z), .0105 + .004 * luck, .0075 + .003 * luck, .0100 + .003 * luck, t => Lit(COTTON, .86 + .16 * t), 9, 5); continue; }
                if (land.Level[q] < 2) continue; if (land.Grows[q] == 1) Orb(m, C(x, High(a, b) + .0036, z), .0030 + .0010 * luck, .0042 + .0014 * luck, .0030 + .0010 * luck, t => Lit(C(.060, .200, .040), .75 + .5 * (t + 1) / 2 + .3 * luck), 6, 4); else if (land.Grows[q] == 2) Orb(m, C(x, High(a, b) + .0010, z), .0024, .0018, .0024, t => C(.330, .310, .280), 6, 4);
            }
            int[] ROOFS = { 0xd65a3c, 0x2b8a8f, 0xf2b632, 0xd98d3a }; foreach (var h in land.Houses)
            {
                double half = h[2] * cell * .34, x = x0 + (h[0] + h[2] / 2.0) * cell, z = z0 + (h[1] + h[2] / 2.0) * cell, y = High(h[0], h[1]), high = .0052 + (h[2] > 2 ? .0018 : 0), over = half + .0012; if (x + over > u + H - FRAME || z + over > w + H - FRAME) continue; Beam(m, C(x, y + high / 2, z), C(half, high / 2, half * .82), h[3] == 2 ? C(.880, .620, .160) : SHEETED, seed + h[0], 1, .1);
                var roof = Dye(ROOFS[h[3]], 1); double e0 = y + high - .0006, e1 = y + high + half * .80, d = half * .82 + .0014; foreach (int s in new[] { -1, 1 }) { int f = m.Count, first = m.Tri.Count; var n = Sculpt.Unit(C(0, d, s * (e1 - e0))); foreach (var c in new[] { C(x - over, e0, z + s * d), C(x + over, e0, z + s * d), C(x + over, e1, z), C(x - over, e1, z) }) m.Corner(c, n, roof); m.Lay(f, f + 1, f + 2); m.Lay(f, f + 2, f + 3); m.Settle(first); }
                foreach (int s in new[] { -1, 1 }) { int f = m.Count, first = m.Tri.Count; foreach (var c in new[] { C(x + s * half, e0, z + d), C(x + s * half, e0, z - d), C(x + s * half, e1 - .0003, z) }) m.Corner(c, C(s, 0, 0), SHEETED, .9); m.Lay(f, f + 1, f + 2); m.Settle(first); }
                if (h[3] == 2) { m.Stick(new[] { C(x, e1 - .002, z), C(x, e1 + .0230, z) }, Even(2, .0008), GILDING, t => 1.1, 5); Sail(m, 5, 3, (s, t) => C(x + .0160 * s, e1 + .0225 - .0090 * t, z + .0016 * Math.Sin(s * 5)), (s, t) => .0003, (s, t, k) => Math.Abs(t - .5) < .2 ? LEAFGOLD : ROOMROSE); }      // a flag where one stands oneself
            }
            Ornaments.Put(m, q => Shipform(q, C(0, 0, 0), seed + 40), C(x0 + cell * 3.5, SEA - .001, z0 + cell * (N - 4)), .26, .6);
        }

        // the clock of the tower: its weights hang down into the room, in a tall case that stands open
        static void Townclock(Sculpt m, int seed)
        {
            double u = Rooms.TOWERCLOCK[0], w = Rooms.TOWERCLOCK[1]; var wood = Lit(OAKEN, 1.15); Beam(m, C(u, .034, w), C(.070, .034, .044), wood, seed, 2, .4); Beam(m, C(u, .034, w + .0430), C(.052, .021, .0022), Lit(wood, 1.35), seed + 1, 2, .6); Beam(m, C(u, .073, w), C(.074, .0055, .047), Lit(wood, 1.3), seed + 2, 2, .5);
            Beam(m, C(u, .225, w - .034), C(.056, .150, .0060), Lit(DARKWOOD, .75), seed + 3, 2, .1); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u + e * .0560, .225, w - .001), C(.0070, .150, .036), wood, seed + 4 + e, 2, .3); Turn(m, new[,] { { .0100, 0 }, { .0100, .0100 }, { .0066, .0160 }, { .0072, .1300 }, { .0060, .2640 }, { .0100, .2720 }, { .0100, .2900 } }, 10, (k, t) => k is 1 or 2 or 4 or 5 ? GILDING : Lit(wood, 1.3), C(u + e * .0560, .080, w + .036)); }
            Beam(m, C(u, .378, w), C(.076, .0070, .049), Lit(wood, 1.3), seed + 7, 2, .5); Beam(m, C(u, .450, w - .001), C(.069, .066, .043), wood, seed + 8, 2, .3); Beam(m, C(u, .5210, w), C(.077, .0065, .049), Lit(wood, 1.3), seed + 9, 2, .5);
            foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(u + e * .070, .530, w + .040), C(u + e * .044, .556, w + .040), C(u + e * .016, .548, w + .040), C(u + e * .010, .560, w + .040) }, new[] { .0070, .0090, .0070, .0040 }, Lit(wood, 1.3), t => 1, 8); Orb(m, C(u + e * .068, .5360, w + .038), .0074, .0090, .0074, t => GILDING, 12, 8); } Orb(m, C(u, .5480, w + .040), .0090, .0150, .0090, t => LEAFGOLD, 12, 9);
            // the dial, with an hour on every second stroke in gold
            Posed(m, C(u, Rooms.DIALUP, w + .0440), C(0, 0, 1), C(0, 1, 0), q =>
            {
                Turn(q, new[,] { { .0600, 0 }, { .0600, .0060 }, { .0545, .0085 }, { .0530, .0050 }, { 0, .0050 } }, 32, (k, a) => k < 3 ? GILDING : CHINA); for (int k = 0; k < 12; k++) { double a = Math.PI * k / 6; bool main = k % 3 == 0; q.Stick(new[] { C(.0400 * Math.Sin(a), .0056, .0400 * Math.Cos(a)), C(.0490 * Math.Sin(a), .0056, .0490 * Math.Cos(a)) }, Even(2, main ? .0026 : .0014), main ? Lit(TEALCLOTH, .9) : DARKWOOD, t => 1, 5); }
                Turn(q, new[,] { { .0225, .0052 }, { .0225, .0060 }, { 0, .0060 } }, 24, (k, a) => Lit(TEALCLOTH, 2.4)); for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4; q.Stick(new[] { C(0, .0062, 0), C(.0190 * Math.Sin(a), .0062, .0190 * Math.Cos(a)) }, new[] { .0030, .0004 }, LEAFGOLD, t => 1, 4); }
            });
            // three weights on their chains, behind the pendulum
            for (int k = 0; k < 3; k++) { double x = u - .026 + .026 * k, y = .118 + .050 * k; m.Stick(new[] { C(x, y + .060, w - .008), C(x, .372, w - .008) }, Even(2, .0013), GILDING, t => .9, 4); Turn(m, new[,] { { 0, 0 }, { .0085, .0010 }, { .0098, .0040 }, { .0098, .0500 }, { .0085, .0540 }, { .0030, .0560 }, { 0, .0620 } }, 14, (r, a) => r is 2 or 3 ? Lit(GILDING, 1.2) : GILDING, C(x, y, w - .008)); }
        }
        // step U1193: what moves in it: the pendulum from where it hangs, a hand upwards from the middle of the dial
        public static void Clockbob(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, 0), C(0, -.190, 0) }, Even(2, .0019), Lit(GILDING, 1.1), t => 1, 5); Posed(m, C(0, -.205, 0), C(0, 0, 1), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0030 }, { .0190, -.0014 }, { .0210, .0010 }, { .0160, .0034 }, { .0060, .0048 }, { 0, .0050 } }, 22, (k, a) => k is 3 ? Lit(LEAFGOLD, 1.3) : LEAFGOLD));
        }
        public static void Clockhand(Sculpt m) { m.Stick(new[] { C(0, -.0080, 0), C(0, .0240, 0), C(0, .0320, 0), C(0, .0430, 0) }, new[] { .0020, .0016, .0032, .0004 }, C(.040, .035, .045), t => 1, 5); }

        // a chest bound with iron, open; the coins in it are those that wait for the player
        static void Coffer(Sculpt m, int coins, int seed)
        {
            double u = Rooms.COFFER[0], w = Rooms.COFFER[1]; const double HU = .036, HW = .068, HIGH = .064; var wood = Lit(OAKEN, 1.35); Beam(m, C(u, .0040, w), C(HU + .004, .0040, HW + .004), DARKWOOD, seed, 1, .3); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u + e * (HU - .004), .036, w), C(.0040, .0290, HW), wood, seed + e, 3, .3); Beam(m, C(u, .036, w + e * (HW - .004)), C(HU - .008, .0290, .0040), wood, seed + 3 + e, 3, .3); }
            Beam(m, C(u, .012, w), C(HU - .008, .002, HW - .008), Lit(DARKWOOD, .5), seed + 6, 1, 0.1); foreach (double s in new[] { -.046, 0, .046 }) { Beam(m, C(u - HU - .0008, .037, w + s), C(.0016, .0290, .0065), Lit(WROUGHT, 1.7), seed + 7, 1, .3); foreach (double y in new[] { .018, .056 }) Orb(m, C(u - HU - .0024, y, w + s), .0020, .0020, .0020, t => Lit(WROUGHT, 2.6), 6, 4); } foreach (int e in new[] { -1, 1 }) Beam(m, C(u, HIGH + .0012, w + e * (HW - .004)), C(HU, .0018, .0052), Lit(WROUGHT, 1.7), seed + 8, 1, .3);
            Beam(m, C(u - HU - .0030, .050, w), C(.0020, .0110, .0100), GILDING, seed + 9, 1, .4); Orb(m, C(u - HU - .0052, .0480, w), .0012, .0030, .0016, t => DARKWOOD, 6, 5);
            // the lid leans against the wall: a vault of boards with three bands
            Sail(m, 10, 6, (s, t) => { double a = Math.PI * t; return C(u + HU + .004 - .0240 * Math.Sin(a), HIGH + .004 + .074 * t, w + HW * (2 * s - 1)); }, (s, t) => .0024, (s, t, k) => Math.Min(Math.Abs(s - .5), Math.Min(Math.Abs(s - .16), Math.Abs(s - .84))) < .055 ? Lit(WROUGHT, 1.7) : Lit(wood, .92 + .12 * Sculpt.Dice((int)(t * 5), seed)));
            // the coins: a heap that grows with them
            int n = coins <= 0 ? 0 : Math.Min(46, 6 + coins / 6); double fill = .016 + .030 * Math.Min(1, n / 40.0); if (n > 0) Sail(m, 9, 9, (s, t) => { double a = 2 * s - 1, b = 2 * t - 1; return C(u + (HU - .0085) * a, fill + .012 * (1 - a * a) * (1 - b * b) * Math.Min(1, n / 26.0), w + (HW - .0085) * b); }, (s, t) => .001, (s, t, k) => Lit(LEAFGOLD, .55 + .35 * Sculpt.Dice((int)(s * 9) * 11 + (int)(t * 9), seed + 11)));
            for (int k = 0; k < n; k++) { double a = 2 * Sculpt.Dice(k, seed + 12) - 1, b = 2 * Sculpt.Dice(k, seed + 13) - 1, y = fill + .012 * (1 - a * a) * (1 - b * b) * Math.Min(1, n / 26.0) + .0020; Posed(m, C(u + (HU - .017) * a, y, w + (HW - .017) * b), Sculpt.Unit(C(.5 * a + .3 * (Sculpt.Dice(k, seed + 14) - .5), 1, .4 * b + .3 * (Sculpt.Dice(k, seed + 15) - .5))), C(0, 0, 1), q => Turn(q, new[,] { { .0076, 0 }, { .0078, .0012 }, { .0062, .0018 }, { .0058, .0012 }, { 0, .0014 } }, 12, (r, t) => r == 2 ? Lit(LEAFGOLD, 1.35) : LEAFGOLD)); }
        }

        // the settlement's flag on its staff: a teal field, a golden sun over waves
        static void Townflag(Sculpt m, double[] at, int seed)
        {
            Turn(m, new[,] { { 0, 0 }, { .0360, 0 }, { .0380, .0060 }, { .0260, .0140 }, { .0120, .0200 }, { .0110, .0340 }, { 0, .0340 } }, 18, (k, a) => k == 2 ? GILDING : Lit(OAKEN, 1.2), at); m.Stick(new[] { C(at[0], .030, at[2]), C(at[0], .500, at[2]) }, new[] { .0052, .0044 }, Lit(OAKEN, 1.6), t => 1, 8); Turn(m, new[,] { { .0060, 0 }, { .0085, .0040 }, { .0040, .0090 }, { .0090, .0200 }, { 0, .0360 } }, 12, (k, a) => LEAFGOLD, C(at[0], .496, at[2]));
            Sail(m, 44, 60, (s, t) => { double fold = .013 * Math.Sin(s * 13 + t * .8) * (.35 + .65 * t); return C(at[0] + .004 + fold + .006 * t, .488 - .012 * s - .250 * t - .030 * s * t, at[2] + .004 + .092 * s * (1 - .30 * t)); }, (s, t) => .0012, (s, t, k) =>
            {
                if (t > .955 || s > .95 || t < .025) return LEAFGOLD; double a = s - .5, b = t - .40, r = Math.Sqrt(a * a * .20 + b * b * 1.0), ray = Math.Atan2(b, a * .45), wave = .70 + .035 * Math.Sin(s * 19); return r < .085 || r < .15 && Math.Cos(ray * 10) > .25 ? LEAFGOLD : t > wave && t < wave + .055 || t > wave + .11 && t < wave + .165 ? SHEETED : Lit(TEALCLOTH, 1.5);
            });
        }

        static void Councilhangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 2400 + side * 40; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d); if (side == 3)
            {
                // the arms of the settlement: a tower with its light over the waves, on a shield
                Posed(m, W(0, .452, .006), Inward(3), C(0, 1, 0), q =>
                {
                    double Half(double y) => y > 0 ? .0760 : .0760 * Math.Sqrt(Math.Max(0, 1 - y * y / (.098 * .098))); const int NY = 66, NX = 54; int f = q.Count, first = q.Tri.Count; double[] Dye(double x, double y)
                    {
                        double edge = Math.Min(Half(y) - Math.Abs(x), .070 - y); if (edge < .0075) return LEAFGOLD; double wave = -.038 + .004 * Math.Sin(x * 150); if (y < wave) return Math.Floor((y - wave) / .011) % 2 == 0 ? Lit(TEALCLOTH, 3.2) : SHEETED; double t = .017 - .006 * (y + .038) / .070; if (Math.Abs(x) < t && y < .032) return Math.Floor((y + .06) / .0165) % 2 == 0 ? ROOMROSE : SHEETED; if (Math.Abs(x) < .0095 && y < .047) return LAMPGLASS; if (y >= .047 && y < .060 && Math.Abs(x) < .013 * (1 - (y - .047) / .013)) return ROOMROSE;
                        double beam = Math.Abs(y - .040) - .010 - .16 * (Math.Abs(x) - .010); return beam < 0 && Math.Abs(x) > .012 ? C(.900, .700, .280) : Lit(TEALCLOTH, 1.25);
                    }
                    for (int i = 0; i <= NY; i++) for (int k = 0; k <= NX; k++) { double y = -.096 + .166 * i / NY, x = Half(y) * (2.0 * k / NX - 1); q.Corner(C(x, .0090 + .0060 * (1 - x * x / (.076 * .076)), y), Sculpt.Unit(C(x * 1.6, 1, 0)), Dye(x, y)); } for (int i = 0; i < NY; i++) for (int k = 0; k < NX; k++) { int a = f + i * (NX + 1) + k, b = a + NX + 1; q.Lay(a, b, a + 1); q.Lay(b, b + 1, a + 1); } q.Settle(first);
                    var rim = new List<double[]>(); for (int i = 0; i <= NY; i++) { double y = -.096 + .166 * i / NY; rim.Add(C(Half(y), .0095, y)); } rim.Add(C(0, .0095, .0715)); for (int i = NY; i >= 0; i--) { double y = -.096 + .166 * i / NY; rim.Add(C(-Half(y), .0095, y)); } rim.Add(rim[0]); q.Stick(rim.ToArray(), Even(rim.Count, .0044), Lit(LEAFGOLD, .85), t => 1, 6);
                });
                return;
            }
            if (side == 0)
            {
                // the board: whoever wishes for something pins it up here
                double at = Rooms.WISHES; const double Y = .428, HS = .104, HY = .080; Wallpiece(m, p, 0, at - HS, at + HS, Y - HY, Y + HY, .0060, (s, y) => Lit(C(.420, .255, .120), .80 + .34 * Sculpt.Dice((int)(s * 400) * 7 + (int)(y * 400), seed)), .0060); foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, 0, at, Y + e * (HY + .006), .008, HS + .013, .0070, .0080, Lit(OAKEN, 1.4), seed + e, 2, .5); Wallbeam(m, p, 0, at + e * (HS + .006), Y, .008, .0070, HY + .001, .0080, Lit(OAKEN, 1.4), seed + 3 + e, 2, .5); }
                var pins = new[] { ROOMROSE, LEAFGOLD, Lit(TEALCLOTH, 3) }; foreach (var (s, y, hs, hy, tilt) in new[] { (-.066, .034, .026, .034, .06), (.002, .040, .030, .027, -.05), (.068, .030, .025, .036, .04), (-.060, -.044, .030, .024, -.08), (.010, -.034, .026, .034, .05), (.072, -.046, .024, .024, -.04) })
                {
                    int k = (int)(s * 100 + y * 1000 + 50); Posed(m, W(at + s, Y + y, .0072), Inward(0), Sculpt.Unit(C(0, 1, tilt)), q => { Beam(q, C(0, 0, 0), C(hs, .0008, hy), Lit(CHINA, .92 + .08 * Sculpt.Dice(k, seed)), seed + k, 1, .15); for (int r = 0; r < 4; r++) { double z = hy * (.42 - .36 * r), l = hs * (r == 3 ? .30 : .72); q.Stick(new[] { C(-hs * .72, .0014, z), C(-hs * .72 + l * 2, .0014, z) }, Even(2, .0009), C(.150, .110, .150), t => 1, 3); } Orb(q, C(0, .0034, hy * .80), .0036, .0036, .0036, t => pins[((k % 3) + 3) % 3], 9, 6); });
                }
                return;
            }
            if (side == 1)
            {
                // a barometer between the windows
                Posed(m, W(0, .478, .004), Inward(1), C(0, 1, 0), q => { Turn(q, new[,] { { .0430, 0 }, { .0460, .0060 }, { .0400, .0110 }, { .0360, .0120 }, { .0350, .0090 }, { 0, .0090 } }, 26, (k, a) => k < 2 ? Lit(OAKEN, 1.4) : k < 4 ? GILDING : CHINA); for (int k = -3; k <= 3; k++) { double a = k * .62; q.Stick(new[] { C(.0250 * Math.Sin(a), .0096, .0250 * Math.Cos(a)), C(.0310 * Math.Sin(a), .0096, .0310 * Math.Cos(a)) }, Even(2, .0011), DARKWOOD, t => 1, 4); } q.Stick(new[] { C(-.0060, .0102, -.0090), C(.0150, .0102, .0220) }, new[] { .0014, .0006 }, ROOMROSE, t => 1, 4); Orb(q, C(0, .0104, 0), .0026, .0014, .0026, t => GILDING, 9, 5); });
                Wallbeam(m, p, 1, 0, .378, .006, .0140, .0520, .0060, Lit(OAKEN, 1.4), seed + 10, 2, .5); Wallbeam(m, p, 1, 0, .378, .0118, .0070, .0420, .0010, CHINA, seed + 11, 1, .2); m.Stick(new[] { W(0, .344, .0145), W(0, .392, .0145) }, Even(2, .0016), ROOMROSE, t => 1, 5); Orb(m, W(0, .342, .0145), .0040, .0040, .0040, t => ROOMROSE, 9, 6); return;
            }
            // by the door: keys on their hooks, a lantern
            Wallbeam(m, p, 2, .188, .420, .006, .0420, .0120, .0060, Lit(OAKEN, 1.3), seed + 20); for (int k = 0; k < 4; k++) { double s = .188 - .030 + .020 * k; m.Stick(new[] { W(s, .420, .010), W(s, .416, .017) }, Even(2, .0018), GILDING, t => 1, 5); var ring = new double[9][]; for (int r = 0; r <= 8; r++) ring[r] = W(s + .0052 * Math.Sin(Math.PI * r / 4), .4080 + .0052 * Math.Cos(Math.PI * r / 4), .0150); m.Stick(ring, Even(9, .0012), Lit(GILDING, .9), t => 1, 5); m.Stick(new[] { W(s, .4030, .0150), W(s, .3800 - .004 * (k % 2), .0150) }, Even(2, .0014), Lit(GILDING, .9), t => 1, 5); Wallbeam(m, p, 2, s + .0030, .3850 - .004 * (k % 2), .0150, .0030, .0022, .0010, Lit(GILDING, .9), seed + 22, 1); }
            Wallbeam(m, p, 2, -.178, .470, .012, .0050, .0050, .0160, WROUGHT, seed + 24, 1); Turn(m, new[,] { { .0150, 0 }, { .0170, .0030 }, { .0130, .0050 }, { .0135, .0380 }, { .0180, .0400 }, { .0090, .0500 }, { 0, .0520 } }, 8, (k, a) => k == 3 ? LAMPGLASS : k == 2 ? LAMPGLASS : Lit(WROUGHT, 1.5), W(-.178, .412, .034));
        }
    }

    public sealed partial class HouseLife
    {
        // the resident whose wish is open (Core/Wishes); -1: there is none
        public int Asker = -1; bool Clerk(One o) => !o.Child && o.K != Asker && List.Find(x => !x.Child && x.K != Asker) == o;

        void Audience(out double doorU, out double doorW)
        {
            doorU = .005; doorW = P.B - .066; Aisle = Rooms.FORELANE; void Add(string does, double u, double w, double rot, Figure.Stance st, Figure.Hands h, string place, double seat = 0, double fu = double.NaN, double fw = double.NaN, bool child = false, bool grown = true, double beat = 6) => Spots.Add(new Spot { Does = does, U = u, W = w, Rot = rot, Stance = st, Hands = h, Seat = seat, FromU = double.IsNaN(fu) ? u : fu, FromW = double.IsNaN(fw) ? w : fw, Child = child, Grown = grown, Place = place, Beat = beat });
            double x = Rooms.MODEL[0], z = Rooms.MODEL[1], by = Rooms.MODELHALF + .062; double[] D = Rooms.CLERK, B = Rooms.WAITING; const double Q = Math.PI / 2;
            Add("пишет летопись", D[0], D[1] - .148, 0, Figure.Stance.Sit, Figure.Hands.Hold, "clerk", .123, -.222, -.300, beat: 5); Add("смазывает башенные часы", Rooms.TOWERCLOCK[0] - .010, Rooms.TOWERCLOCK[1] + .118, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, "clerk", beat: 3.4); Add("пересчитывает монеты в кассе", Rooms.COFFER[0] - .088, Rooms.COFFER[1], Q, Figure.Stance.Stand, Figure.Hands.Work, "clerk", beat: 3);
            Add("рассказывает о своей просьбе", D[0] + .010, D[1] + .142, Math.PI, Figure.Stance.Stand, Figure.Hands.Talk, "ask");
            foreach (int e in new[] { -1, 1 }) Add("рассматривает макет острова", x + e * .082, z + by, Math.PI - e * .20, Figure.Stance.Stand, e < 0 ? Figure.Hands.Down : Figure.Hands.Hold, "model", child: true); Add("ищет на макете свой дом", x - by, z + .040, Q, Figure.Stance.Stand, Figure.Hands.Down, "model", child: true); Add("показывает на макете, где строить дальше", x + by, z - .020, -Q, Figure.Stance.Stand, Figure.Hands.Work, "model", beat: 2.2);
            Add("читает просьбы на доске", .404, Rooms.WISHES, Q, Figure.Stance.Stand, Figure.Hands.Down, "board"); foreach (int e in new[] { -1, 1 }) Add("ждёт своей очереди", B[0] + .004, B[1] + e * .050, Q, Figure.Stance.Sit, Figure.Hands.Knees, "bench", .121, -.386, B[1] + e * .050, child: true);
            Add("крутит глобус", Rooms.SCROLLS[0] + .060, -.246, Math.PI, Figure.Stance.Stand, Figure.Hands.Work, "globe", child: true, grown: false, beat: 4); Add("смотрит, как качается маятник", Rooms.TOWERCLOCK[0] - .040, -.215, Math.PI - .26, Figure.Stance.Stand, Figure.Hands.Down, "clock", child: true, grown: false);
        }
        Spot Call(One o, List<Spot> free)
        {
            bool keeps = Clerk(o), asks = !o.Child && o.K == Asker; free.RemoveAll(s => s.Place == "clerk" != keeps || s.Place == "ask" && !asks || s.Place == "clock" && List.Exists(x => x.At != null && x.At.Place == "clerk" && x.At.U > .3 && x.At.W < -.1)); if (free.Count == 0) return null;
            if (keeps) { if (o.At != null && o.At.Stance == Figure.Stance.Sit && (Night || rnd.NextDouble() < .6)) return null; if ((Night || clock < .5 || rnd.NextDouble() < .6) && free.Find(s => s.Stance == Figure.Stance.Sit) is Spot desk) return desk; if (List.Exists(x => x.At != null && x.At.Place == "clock")) free.RemoveAll(s => s.U > .3 && s.W < -.1); return free.Count > 0 ? free[rnd.Next(free.Count)] : null; }
            if (asks) { if (o.At != null && o.At.Place == "ask" && rnd.NextDouble() < .8) return null; if (free.Find(s => s.Place == "ask") is Spot desk && (o.At == null || rnd.NextDouble() < .8)) return desk; } var model = free.FindAll(s => s.Place == "model"); return model.Count > 0 && rnd.NextDouble() < .5 ? model[rnd.Next(model.Count)] : free[rnd.Next(free.Count)];
        }
        // round the model, the shorter way: from the nearest point of the lane to the one nearest to the place
        void Around(One o, double u, double w)
        {
            double fu = o.Off != null ? o.Off.FromU : o.U, fw = o.Off != null ? o.Off.FromW : o.W; o.Way.Clear(); void Go(double x, double z) { var l = o.Way.Count > 0 ? o.Way[o.Way.Count - 1] : new[] { fu, fw }; if (TerraMath.JsHypot(l[0] - x, l[1] - z) > 1e-3) o.Way.Add(new[] { x, z }); }
            const double L = Rooms.LEFTLANE, R = Rooms.RIGHTLANE, F = Rooms.FORELANE, B = Rooms.BACKLANE; double wide = R - L, deep = F - B, all = 2 * (wide + deep); double[] Of(double t) { t = (t % all + all) % all; return t < wide ? new[] { L + t, F } : t < wide + deep ? new[] { R, F - (t - wide) } : t < 2 * wide + deep ? new[] { R - (t - wide - deep), B } : new[] { L, B + (t - 2 * wide - deep) }; }
            double Near(double x, double z)
            {
                double cx = Math.Max(L, Math.Min(R, x)), cz = Math.Max(B, Math.Min(F, z)), f = Math.Abs(F - z) + Math.Abs(cx - x), r = Math.Abs(R - x) + Math.Abs(cz - z), b = Math.Abs(B - z) + Math.Abs(cx - x), l = Math.Abs(L - x) + Math.Abs(cz - z), min = Math.Min(Math.Min(f, r), Math.Min(b, l)); return min == f ? cx - L : min == r ? wide + F - cz : min == b ? wide + deep + R - cx : 2 * wide + deep + cz - B;
            }
            double from = Near(fu, fw), to = Near(u, w), turn = ((to - from) % all + all) % all; double[] corners = { 0, wide, wide + deep, 2 * wide + deep }; Go(Of(from)[0], Of(from)[1]);
            if (turn <= all / 2) { foreach (double c in corners.Select(c => ((c - from) % all + all) % all).Where(c => c > 1e-6 && c < turn - 1e-6).OrderBy(c => c)) { var q = Of(from + c); Go(q[0], q[1]); } } else { double back = all - turn; foreach (double c in corners.Select(c => ((from - c) % all + all) % all).Where(c => c > 1e-6 && c < back - 1e-6).OrderBy(c => c)) { var q = Of(from - c); Go(q[0], q[1]); } }
            Go(Of(to)[0], Of(to)[1]); Go(u, w); if (o.Way.Count == 0) o.Way.Add(new[] { u, w });
        }
        string Minutes()
        {
            var by = new List<string>(); foreach (var o in List.OrderBy(x => x.Settled && x.At.Place == "ask" ? 0 : Clerk(x) ? 1 : x.Settled ? 2 : 3)) if (by.Count < 2) by.Add((o.Child ? Doings.NameOf(o.H) : Folk.Name(o.K)) + " " + o.Does); return string.Join(", ", by) + (List.Count > 2 ? ". В\u00a0зале:\u00a0" + List.Count : "");
        }
    }
}
