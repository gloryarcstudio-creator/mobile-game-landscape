// Step U1189 (Core/Rooms): the round huts under the palms from within. Ten walls of canes, a floor of boards; a bowl of clay with a fire on the left, a hammock from pole to pole at the back, a low table with
// fruit and two cushions on the right, a plaited mat for the children by the door. In the room's own frame: its middle on the floor, u to the right, y up, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const int SIDES = 10; public const double HUTR = .440, HUTWALL = .515;      // from the middle to the inner faces of the walls, and to the outer side of what stands on them
        // which way the k-th wall looks, and the pole at its beginning
        public static double Facing(int k) => (18 + 36 * k) * Math.PI / 180;
        static Plan Hut(string model, double floor)
        {
            var p = new Plan { Model = model, Floor = floor, Round = true, Cw = HutWindows.MIDDLE, A = HUTR, B = HUTR, U0 = -HUTWALL, U1 = HUTWALL, W0 = HutWindows.MIDDLE - HUTWALL, W1 = HutWindows.MIDDLE + HUTWALL, X = -1 }; foreach (char c in model) p.Seed = (p.Seed * 31 + c) % 9973; p.Lime = LIMES[0]; p.Door = HUTR * Math.Sin(Facing(0)); return p;
        }
        internal static bool Glazed(int k) => Array.Exists(HutWindows.WALLS, a => Math.Abs((a + 360) % 360 - (18 + 36 * k)) < 1);
        // where things stand: the table, the fire, the poles of the hammock
        internal static readonly double[] BOARD = { .165, .085, .050 }, FIREBOWL = { -.335, 0, .010 }, SLING = { .262, .350, -.352 }, PERCH = { .285, 0, -.170 }, DRUM = { .234, 0, .268 }; internal const double PERCHTOP = .235, PERCHES = -.53;
    }

    public static partial class Herds
    {
        static readonly double[] CANEWALL = { .620, .400, .160 }, CANESHADE = { .300, .170, .065 }, PINEGOLD = { .800, .400, .050 }, PINEGREEN = { .130, .330, .090 }, BANANA = { .880, .640, .070 }, FIRECLAY = { .520, .230, .110 };

        // the floor: boards from wall to wall, their ends lie under it
        static void Hutfloor(Sculpt m, Rooms.Plan p)
        {
            double r = Rooms.HUTR + .012; const int N = 13; double half = r / N; double Chord(double w, double r) { double most = r * 1.2; for (int k = 0; k < Rooms.SIDES; k++) { double a = Rooms.Facing(k), s = Math.Sin(a), c = Math.Cos(a); if (s > .01) most = Math.Min(most, (r - w * c) / s); } return most; }
            int f = m.Corner(C(0, -.0030, 0), C(0, 1, 0), Lit(CANEWALL, .50), .5); for (int k = 0; k <= Rooms.SIDES; k++) { double a = 36 * k * Math.PI / 180; m.Corner(C(Math.Sin(a) * r / .951, -.0030, Math.Cos(a) * r / .951), C(0, 1, 0), Lit(CANEWALL, .50), .5); } for (int k = 1; k <= Rooms.SIDES; k++) m.Face(f, f + k, f + k + 1);
            for (int k = 0; k < N; k++) { double z = -r + half * (2 * k + 1), a = Math.Min(Math.Max(Chord(z - half, r), Chord(z + half, r)), Math.Min(Chord(z - half, r + .045), Chord(z + half, r + .045)));  double joint = a * (.7 * Sculpt.Dice(p.Seed + k * 5, 3) - .35); for (int e = 0; e < 2; e++) { double from = e == 0 ? -a : joint, to = e == 0 ? joint : a; Beam(m, C((from + to) / 2, -.009, z), C((to - from) / 2 - .0008, .009, half - .0009), Lit(CANEWALL, .72 + .26 * Sculpt.Dice(p.Seed + k * 7 + e, 11)), p.Seed + k * 2 + e, 2, .25); } }
        }

        // draws at the k-th wall as if it were the back wall of a room (Onwall, side 3), its middle at s = 0
        static void Atwall(Sculpt m, int k, Action<Sculpt> draw) { double a = Rooms.Facing(k); Posed(m, C(0, 0, 0), C(0, 1, 0), C(-Math.Sin(a), 0, -Math.Cos(a)), draw); }
        public static void Hutwalls(Sculpt m, Rooms.Plan p)
        {
            var dye = Liked(p, Homestyle.Part.Panels, Roompaint(p.Seed)); var cane = Liked(p, Homestyle.Part.Walls, CANEWALL); int kind = Homestyle.Get(p.Taste, Homestyle.Part.Pattern); double l = Rooms.HUTR * Math.Tan(Math.PI / 10), tall = Rooms.TALL; for (int k = 0; k < Rooms.SIDES; k++)
            {
                int own = k; Atwall(m, k, q =>
                {
                    double[] hole = Rooms.Glazed(own) ? new[] { -HutWindows.WIDE, HutWindows.WIDE, HutWindows.LEVEL - HutWindows.HIGH - p.Floor, HutWindows.LEVEL + HutWindows.HIGH - p.Floor } : null; double Shade(double s, double y) => (.84 + .16 * Ease(0, .10, l - Math.Abs(s))) * (.82 + .18 * Ease(0, .18, y));
                    void Pieces(double s0, double s1, Action<double, double> piece) { if (hole == null || s1 <= hole[0] || s0 >= hole[1]) piece(0, tall); else { piece(0, hole[2]); piece(hole[3], tall); } }
                    foreach (var (s0, s1) in hole == null ? new[] { (-l, l) } : new[] { (-l, hole[0]), (hole[0], hole[1]), (hole[1], l) }) Pieces(s0, s1, (y0, y1) => Wallpiece(q, p, 3, s0, s1, y0, y1, 0, (s, y) => Lit(CANESHADE, Shade(s, y))));
                    // canes side by side, two strips across them, a painted band under the roof
                    const int N = 11; for (int i = 0; i < N; i++) { double s = -l + 2 * l * (i + .5) / N; int seed = own * 20 + i; Pieces(s, s, (y0, y1) => q.Stick(new[] { Onwall(p, 3, s, y0, .002), Onwall(p, 3, s, (y0 + y1) / 2, .002), Onwall(p, 3, s, y1, .002) }, Even(3, l / N * .96), Lit(cane, .82 + .30 * Sculpt.Dice(seed, 1189)), t => Shade(s, y0 + (y1 - y0) * t), 6)); }
                    foreach (double y in new[] { .105, tall - .100 }) Wallbeam(q, p, 3, 0, y, .014, l, .0085, .0045, Lit(CANESHADE, 1.5), 1189 + own, 1); if (kind > 0) Hutboard(q, p, kind, l, dye, 1223 + own); else for (int i = 0; i < 5; i++) { double s = -l + 2 * l * (i + .5) / 5, y = tall - .052, r = .017; var g = Inward(3); int f = q.Count; var c = i % 2 == 0 ? ROOMROSE : dye; foreach (var (a, b) in new[] { (-r, 0d), (0d, r * 1.2), (r, 0d), (0d, -r * 1.2) }) q.Corner(Onwall(p, 3, s + a, y + b, .0168), g, c); q.Face(f, f + 1, f + 2); q.Face(f, f + 2, f + 3); }
                    if (hole != null) Hutwindow(q, p, hole, own); Huthangings(q, p, own, dye);
                });
            }
        }
        static void Hutwindow(Sculpt q, Rooms.Plan p, double[] h, int seed)
        {
            void Reveal(double s0, double y0, double s1, double y1, double[] g, double light) { int f = q.Count; foreach (double d in new[] { 0, -.030 }) { q.Corner(Onwall(p, 3, s0, y0, d), g, CANEWALL, light); q.Corner(Onwall(p, 3, s1, y1, d), g, CANEWALL, light); } q.Face(f, f + 1, f + 2); q.Face(f + 1, f + 3, f + 2); }
            Reveal(h[0], h[2], h[1], h[2], C(0, 1, 0), 1.2); Reveal(h[0], h[3], h[1], h[3], C(0, -1, 0), .7); Reveal(h[0], h[2], h[0], h[3], C(1, 0, 0), .9); Reveal(h[1], h[2], h[1], h[3], C(-1, 0, 0), .9);
            foreach (int e in new[] { -1, 1 }) { Bamboo(q, Onwall(p, 3, e * (HutWindows.WIDE + .006), h[2] - .024, .014), Onwall(p, 3, e * (HutWindows.WIDE + .006), h[3] + .024, .014), .0085, seed * 4 + e); Bamboo(q, Onwall(p, 3, -HutWindows.WIDE - .026, (e < 0 ? h[2] : h[3]) + e * .006, .020), Onwall(p, 3, HutWindows.WIDE + .026, (e < 0 ? h[2] : h[3]) + e * .006, .020), .0085, seed * 4 + 7 + e); }
            q.Stick(new[] { Onwall(p, 3, 0, h[2], -.018), Onwall(p, 3, 0, h[3], -.018) }, Even(2, .0042), CANEWALL, t => .8, 5); Outlook(q, (a, b, d) => Onwall(p, 3, a, b, d), h, -.0270, Inward(3), p.Seed + seed * 7);      // step U1225
        }
        // what hangs on the walls, by the wall (0: the door, on: to the right)
        static void Huthangings(Sculpt q, Rooms.Plan p, int k, double[] dye)
        {
            double[] At(double s, double y, double d) => Onwall(p, 3, s, y, d);
            if (k == 0)      // the door: canes on two cross pieces, a rope for a handle
            {
                for (int i = 0; i < 6; i++) q.Stick(new[] { At(-.075 + .030 * i, .004, .018), At(-.075 + .030 * i, .470, .018) }, Even(2, .0148), Lit(CANEWALL, .95 + .35 * Sculpt.Dice(i, 1190)), t => 1, 7); foreach (double y in new[] { .10, .37 }) Wallbeam(q, p, 3, 0, y, .034, .088, .0110, .0050, Lit(CANESHADE, 1.7), 1191, 1);
                foreach (int e in new[] { -1, 1 }) Bamboo(q, At(e * .104, 0, .018), At(e * .104, .505, .018), .0120, 1192 + e); Bamboo(q, At(-.122, .490, .022), At(.122, .490, .022), .0115, 1194); q.Stick(new[] { At(.050, .270, .034), At(.054, .258, .048), At(.054, .222, .048), At(.050, .210, .034) }, Even(4, .0042), NETCORD, t => 1, 6);
            }
            else if (k == 2)      // a shelf with shells and gourds
            {
                foreach (double y in new[] { .300, .420 }) { Wallbeam(q, p, 3, 0, y, .040, .112, .0052, .034, Lit(CANEWALL, .95), 1195, 1); foreach (int e in new[] { -1, 1 }) Bamboo(q, At(e * .092, y - .004, .066), At(e * .092, y - .044, .014), .0045, 1196 + e); }
                Ornaments.Put(q, CoiledShell, At(-.062, .4252, .040), .068, .6); Ornaments.Put(q, RibbedShell, At(.012, .4252, .036), .066, 0); Ornaments.Put(q, SeaScallop, At(.074, .4252, .036), .054, 0); Ornaments.Put(q, v => Potjug(v, 2), At(-.060, .3052, .040), .40); Ornaments.Put(q, v => Potjug(v, 5), At(.004, .3052, .040), .36); Ornaments.Put(q, OpenCoconut, At(.068, .3052 + .026, .040), .58);
            }
            else if (k == 7)      // over the fire: ladles of coconut and a string of peppers
            {
                Wallbeam(q, p, 3, 0, .430, .016, .100, .0090, .0060, Lit(CANESHADE, 1.6), 1197, 1); foreach (double s in new[] { -.070, -.030 }) { q.Stick(new[] { At(s, .436, .026), At(s, .330, .028) }, new[] { .0036, .0046 }, Lit(CANEWALL, 1.1), t => 1, 6); Ornaments.Put(q, OpenCoconut, At(s, .318, .034), .40); }
                q.Stick(new[] { At(.050, .432, .026), At(.050, .300, .026) }, Even(2, .0018), NETCORD, t => 1, 4); for (int i = 0; i < 9; i++) { double y = .420 - .014 * i, w = i * 2.4; q.Stick(new[] { At(.050, y, .026), At(.050 + .016 * Math.Sin(w), y - .010, .026 + .008 * Math.Cos(w)), At(.050 + .024 * Math.Sin(w), y - .026, .028 + .010 * Math.Cos(w)) }, new[] { .0044, .0052, .0008 }, ROOMROSE, t => 1.1, 6); }
            }
            else if (k == 9)      // by the door: a straw hat and a garland
            {
                Posed(q, At(-.052, .400, .014), C(0, .25, 1), C(0, 1, 0), v => Ornaments.Put(v, StrawHat, C(0, 0, 0), .56)); q.Stick(new[] { At(.062, .452, .004), At(.062, .456, .024) }, Even(2, .0050), CANESHADE, t => 1.6, 6);
                for (int i = 0; i < 18; i++) { double w = 2 * Math.PI * i / 18; Keepflower(q, .062 + .040 * Math.Sin(w), .385 + .066 * Math.Cos(w), -p.B + .022, .0125, i % 3 == 0 ? PETALROSE : i % 3 == 1 ? PETALMILK : PETALSUN, i); }
            }
            else if (k is 4 or 5)      // over the hammock: a paddle, a fish of wood
            {
                if (k == 4) { q.Stick(new[] { At(-.090, .560, .018), At(.040, .430, .020) }, new[] { .0058, .0064 }, Lit(OAKEN, 1.5), t => 1, 7); double[] far = { .000, .018, .026, .026, .018, .004 }; for (int i = 0; i < 5; i++) { double t0 = i / 5.0, t1 = (i + 1) / 5.0; int f = q.Count; foreach (var (t, r) in new[] { (t0, far[i]), (t1, far[i + 1]) }) foreach (int e in new[] { -1, 1 }) q.Corner(At(.040 + .070 * t + e * r * .707, .430 - .070 * t + e * r * .707, .024), Inward(3), i is 1 or 2 ? dye : Lit(OAKEN, 1.6)); q.Face(f, f + 1, f + 2); q.Face(f + 1, f + 3, f + 2); } }
                else { double[] body = Lit(LAGOON, 1.6); for (int i = 0; i < 7; i++) { double x = -.054 + .018 * i, r = .030 * Math.Sin(Math.PI * (i + .8) / 8); Orb(q, At(x, .470, .016), .0125, r, .008, t => i % 2 == 0 ? body : CHINA, 10, 7); } int f = q.Count; q.Corner(At(.060, .470, .016), Inward(3), ROOMOCHRE); q.Corner(At(.092, .500, .016), Inward(3), ROOMOCHRE); q.Corner(At(.092, .440, .016), Inward(3), ROOMOCHRE); q.Face(f, f + 2, f + 1); Dab(q, At(-.046, .476, .0245), Inward(3), .0040, WROUGHT); }
            }
        }
        // what lies on a wall that is cut, and the pole between two walls, one high
        public static void Hutcap(Sculpt m) { double r = Rooms.HUTR - .004, o = Rooms.HUTWALL - .012, t = Math.Tan(Math.PI / 10); int f = m.Count; foreach (double y in new[] { .0060, -.0020 }) foreach (double d in new[] { r, o }) foreach (int e in new[] { -1, 1 }) m.Corner(C(d * t * e, y, d), y > 0 ? C(0, 1, 0) : C(0, .2, d == r ? -1 : 1), CANEWALL, y > 0 ? 1.05 : .8); m.Lay(f, f + 2, f + 1); m.Lay(f + 1, f + 2, f + 3); foreach (int d in new[] { 0, 2 }) { m.Lay(f + d, f + d + 1, f + d + 4); m.Lay(f + d + 1, f + d + 5, f + d + 4); } m.Settle(0); }
        public static void Hutpole(Sculpt m) { m.Stick(new[] { C(0, -.05, 0), C(0, .5, 0), C(0, 1, 0) }, Even(3, .0205), CANEPOLE, t => 1, 9); int f = m.Corner(C(0, 1.004, 0), C(0, 1, 0), Lit(CANESHADE, 1.2)); for (int k = 0; k <= 9; k++) m.Corner(C(.0205 * Math.Cos(2 * Math.PI * k / 9), 1, .0205 * Math.Sin(2 * Math.PI * k / 9)), C(0, 1, 0), Lit(CANEPOLE, 1.1)); for (int k = 1; k <= 9; k++) m.Face(f, f + k, f + k + 1); }

        static void Hutthings(Sculpt m, Rooms.Plan p)
        {
            var T = Rooms.BOARD; double[] F = Rooms.FIREBOWL; int seed = p.Seed + 700;
            // the bowl of clay with its fire, a pot on three knobs, wood beside it
            Turn(m, new[,] { { 0, 0 }, { .058, 0 }, { .062, .010 }, { .046, .024 }, { .070, .046 }, { .082, .074 }, { .084, .086 }, { .076, .086 }, { .066, .068 }, { .040, .056 }, { 0, .054 } }, 22, (k, w) => k > 7 ? Mix(GLOWING, ASHY, k == 8 ? .7 : .25 + .5 * Sculpt.Dice(Math.Round(w * 7), k)) : Lit(FIRECLAY, k == 6 ? 1.25 : .95), F);
            for (int k = 0; k < 3; k++) { double w = 2.1 * k + .5; Orb(m, C(F[0] + .070 * Math.Sin(w), .096, F[2] + .070 * Math.Cos(w)), .013, .014, .013, t => FIRECLAY, 9, 6); double a = w + 1.05; m.Stick(new[] { C(F[0] + .060 * Math.Sin(a), .070, F[2] + .060 * Math.Cos(a)), C(F[0] + .064 * Math.Sin(a), .094, F[2] + .064 * Math.Cos(a)), C(F[0] + .056 * Math.Sin(a), .122, F[2] + .056 * Math.Cos(a)) }, new[] { .0100, .0085, .0005 }, k == 1 ? LAMPGLASS : ROOMFLAME, t => 1, 7); }
            Turn(m, new[,] { { 0, 0 }, { .040, 0 }, { .056, .014 }, { .060, .036 }, { .052, .054 }, { .056, .058 }, { .056, .063 }, { .049, .063 }, { .047, .052 }, { 0, .050 } }, 20, (k, w) => k > 7 ? C(.660, .380, .110) : Lit(WROUGHT, k is 5 or 6 ? 1.8 : 1.2), C(F[0], .100, F[2])); for (int k = 0; k < 5; k++) Dab(m, C(F[0] + .026 * Math.Sin(k * 2.4), .1512, F[2] + .026 * Math.Cos(k * 2.4)), C(0, 1, 0), .0085, k % 2 == 0 ? ROOMROSE : PINEGREEN);
            for (int k = 0; k < 6; k++) { int row = k < 3 ? 0 : k < 5 ? 1 : 2; double x = -.345 + .030 * (row * .5 + (k < 3 ? k : k < 5 ? k - 3 : 0)); m.Stick(new[] { C(x, .015 + .026 * row, .130), C(x + .004, .015 + .026 * row, .232) }, Even(2, .0145), Lit(OAKEN, .8 + .6 * Sculpt.Dice(k, seed)), t => 1, 8); Disc3(m, C(x + .004, .015 + .026 * row, .2328), .0128, Lit(HONEYWOOD, 1.7)); }
            // the hammock: a net between two poles, a striped cloth in it, deeper under the one who lies there; a cushion at its head
            var sling = Liked(p, Homestyle.Part.Panels, Ownsling()); var other = Homestyle.Get(p.Taste, Homestyle.Part.Panels) > 0 ? Mix(sling, SHEETED, .45) : Lit(LAGOON, 1.5);
            var S = Rooms.SLING; double Low(double s) { double u = -S[0] + 2 * S[0] * s; double body = HouseLife.SLUNG - (u - HouseLife.FEET) * Math.Tan(Math.PI / 2 - HouseLife.LEANS); double k = Ease(0, .16, s) * Ease(1, .84, s); return S[1] + (Math.Min(S[1], body - .052) - S[1]) * k; }
            Sail(m, 26, 12, (s, t) => { double v = t * 2 - 1, wide = .018 + .066 * Math.Pow(Math.Sin(Math.PI * Math.Max(.02, Math.Min(.98, s))), .55); return C(-S[0] + 2 * S[0] * s, Low(s) + .038 * v * v * Math.Sin(Math.PI * s), S[2] + wide * v); }, (s, t) => .0014, (s, t, up) => ((int)Math.Floor(t * 12 + .5) % 4) switch { 0 => sling, 1 => SHEETED, 2 => other, _ => SHEETED });
            foreach (int e in new[] { -1, 1 }) { double[] knot = C(e * .270, .372, -.374); Bamboo(m, C(e * .2665, 0, -.3670), C(e * .2665, .412, -.3670), .0115, seed + e); for (int k = -2; k <= 2; k++) m.Stick(new[] { knot, C(e * S[0], S[1] + .002, S[2] + .0085 * k) }, Even(2, .0022), NETCORD, t => 1, 4); m.Stick(new[] { C(e * .275, .366, -.378), C(e * .262, .374, -.360), C(e * .285, .380, -.372) }, Even(3, .0050), NETCORD, t => .9, 5); }
            // the table: a round board on three legs, a leaf for a cloth, fruit, two halves of coconuts to drink from, a lamp
            Turn(m, new[,] { { 0, -.012 }, { .118, -.012 }, { .126, -.006 }, { .126, .000 }, { .122, .000 }, { 0, .000 } }, 26, (k, w) => Lit(CANEWALL, k > 3 ? 1.0 + .10 * Sculpt.Dice(Math.Floor(Math.Cos(w) * 5), 7) : .8), C(T[0], T[1], T[2])); for (int k = 0; k < 3; k++) { double w = 2.094 * k + .4; m.Stick(new[] { C(T[0] + .085 * Math.Sin(w), T[1] - .012, T[2] + .085 * Math.Cos(w)), C(T[0] + .100 * Math.Sin(w), 0, T[2] + .100 * Math.Cos(w)) }, new[] { .0110, .0080 }, Lit(OAKEN, 1.4), t => 1, 7); }
            double y0 = T[1] + .0008; Ornaments.Put(m, q => Turn(q, new[,] { { 0, 0 }, { .098, 0 }, { .098, .0016 }, { 0, .0020 } }, 24, (k, w) => Lit(PINEGREEN, 1.0 + .5 * (Math.Round(w * 24 / (2 * Math.PI)) % 2)), (k, w) => 1 + .10 * Math.Cos(w * 12)), C(T[0], y0, T[2]), 1);
            Pineapple(m, C(T[0] - .038, y0, T[2] - .040), 1); Bananas(m, C(T[0] + .012, y0 + .010, T[2] + .062)); PapayaHalf(m, T[0] - .066, y0 + .020, T[2] + .030, .5, 0, true, .62);
            foreach (var (x, z) in new[] { (.088, -.020), (-.004, -.092) }) Ornaments.Put(m, OpenCoconut, C(T[0] + x, y0 + .0265, T[2] + z), .56); Roomlamp(m, p);
            foreach (var s in HouseLife.HUTSEATS) Pleasures.Cushion(m, s[0], .002, s[1], .062, .058, Homestyle.Get(p.Taste, Homestyle.Part.Curtains) == 0 && s == HouseLife.HUTSEATS[0] ? ROOMROSE : Liked(p, Homestyle.Part.Curtains, Owncushion()), seed + s[0]);
            // the mat by the door with shells to play with, a basket, a drum
            Plaited(m, Rooms.RugU(p), Rooms.RugW(p), .86, Matdyes(p)); for (int k = 0; k < 4; k++) Ornaments.Put(m, k % 2 == 0 ? RibbedShell : (Action<Sculpt>)SeaScallop, C(Rooms.RugU(p) + .070 + .016 * Math.Sin(k * 1.9), .010, Rooms.RugW(p) - .055 + .040 * k * .6), .030, k * 1.3);
            Turn(m, new[,] { { 0, 0 }, { .046, 0 }, { .050, .010 }, { .042, .050 }, { .052, .110 }, { .056, .112 }, { .056, .122 }, { .050, .124 }, { 0, .124 } }, 20, (k, w) => k > 6 ? CHINA : k is 5 or 6 ? ROOMROSE : Lit((int)Math.Floor(w * 10 / Math.PI) % 2 == 0 ? OAKEN : ROOMOCHRE, 1.2), Rooms.DRUM); Perch(m, Rooms.PERCH, Rooms.PERCHES, seed + 9);
        }
        // a pineapple that stands: eyes in rows, a tuft of stiff leaves
        static void Pineapple(Sculpt m, double[] at, double size) => Ornaments.Put(m, q =>
        {
            Turn(q, new[,] { { 0, 0 }, { .020, .002 }, { .030, .016 }, { .034, .032 }, { .034, .048 }, { .030, .064 }, { .020, .076 }, { 0, .080 } }, 20, (k, w) => Lit(PINEGOLD, ((int)Math.Round(w * 10 / Math.PI) + k) % 2 == 0 ? 1.15 : .62));
            for (int k = 0; k < 14; k++) { double w = k * 2.4, r = k < 6 ? .034 : k < 11 ? .020 : .007, h = k < 6 ? .108 : k < 11 ? .124 : .138; q.Stick(new[] { C(.009 * Math.Sin(w), .074, .009 * Math.Cos(w)), C(r * .62 * Math.Sin(w), .074 + (h - .074) * .62, r * .62 * Math.Cos(w)), C(r * 1.25 * Math.Sin(w), h, r * 1.25 * Math.Cos(w)) }, new[] { .0062, .0050, .0004 }, Lit(PINEGREEN, .9 + .5 * Sculpt.Dice(k, 1198)), t => .7 + .5 * t, 5); }
        }, at, size);
        static void Bananas(Sculpt m, double[] at) { for (int k = 0; k < 4; k++) { double z = at[2] + .0135 * (k - 1.5), y = at[1] + (k % 2) * .004; var arc = new double[7][]; for (int i = 0; i < 7; i++) { double t = i / 6.0, w = (t - .5) * 1.9; arc[i] = C(at[0] + .040 * Math.Sin(w), y + .030 * (1 - Math.Cos(w)), z + .004 * (k - 1.5) * Math.Cos(w)); } m.Stick(arc, new[] { .0028, .0072, .0092, .0096, .0088, .0060, .0024 }, BANANA, t => t < .06 || t > .95 ? .35 : 1, 6); } }
    }
}
