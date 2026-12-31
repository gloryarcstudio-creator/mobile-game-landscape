// Step U1196 (Core/Rooms, Core/Bakers): a look into the bakery. In the corner on the right a round oven of brick, limewashed, with an arch for its mouth and the fire within; before it the table where the dough is kneaded, on the left the
// shelves for the bread, under the window a counter with buns and scales. What moves is shaped by itself: the loaves, pale, golden and brown, the board they lie on, the peel, the dough. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string BAKERY = "bld_bakery"; public const int OVENMEN = 2;      // how many bake at once
        public const double BREADYARD = .08, OUTDOME = .22;      // what stands before the house farther away than this stays: the table with loaves; the dome beside the house goes, for the oven is seen from within
        // the oven: its middle, which way its mouth looks, how wide it is, how high the bread lies in it, how far its mouth and whoever stands before it are from the middle
        public static readonly double[] OVENAT = { .345, -.225 }, OVENWAY = { -.6392, .7690 }; public const double DOMER = .205, HEARTHAT = .187, MOUTHAT = .252, BEFORE = .500;
        // the table, its height; the dough on it and the board with the loaves; the shelves and their boards; the counter; the stool; the basket
        public static readonly double[] KNEADS = { -.190, -.100 }, DOUGHAT = { -.220, -.112 }, BOARDAT = { -.092, -.092 }, RACKAT = { -.511, .020 }, COUNTER = { .290, .386 }, BUNSTOOL = { .475, .100 }, BREADBASKET = { -.445, .236 }, FLOURCAT = { .508, .088, .325 }; internal static readonly double[] RACKS = { .112, .222, .332 };
        public const double KNEADTOP = .215, KNEADU = .150, KNEADW = .080, RACKW = .150, RACKU = .043, RACKSTEP = .092, COUNTERTOP = .197, BOARDLONG = .074;
        public const int RACKED = 9, BASKETED = 4, BATCH = 3;      // how many loaves lie on the shelves, in the basket, on the board
        // the oven, the table, the shelves: what can be touched
        public static readonly double[][] BREADSIGHTS = { new[] { OVENAT[0] + OVENWAY[0] * .16, .270, OVENAT[1] + OVENWAY[1] * .16 }, new[] { KNEADS[0], .235, KNEADS[1] }, new[] { RACKAT[0], .260, RACKAT[1] } };
        // the bakery as it was found, for the tests
        public const double BREADDOOR = -.15;      // the bakery's door, and the weaver's
        static Plan Ovenroom() { var p = new Plan { Model = BAKERY, Bakes = true, Floor = .100, U0 = -.800, U1 = .400, W0 = -.575, W1 = .375, Door = BREADDOOR }; p.Windows.Add(new[] { 2, .05, .360, .100, .090 }); Lay(p); return p; }
        // a point of the oven: a to its right, y up, d towards its mouth
        public static double[] Ovenpoint(double a, double y, double d) => new[] { OVENAT[0] + OVENWAY[1] * a + OVENWAY[0] * d, y, OVENAT[1] - OVENWAY[0] * a + OVENWAY[1] * d };
        // where a loaf lies in the oven, on the shelves, in the basket
        public static double[] Bakeslot(int k) => k == 0 ? Ovenpoint(.004, HEARTHAT, -.012) : Ovenpoint(k == 1 ? .037 : -.036, HEARTHAT, .068);
        public static double[] Rackslot(int k) => new[] { RACKAT[0] + .003, RACKS[k / 3] + .0065, RACKAT[1] + (k % 3 - 1) * RACKSTEP };
        public static double[] Basketslot(int k) => new[] { BREADBASKET[0] + (k == 1 ? .020 : k == 2 ? -.021 : 0), k == 3 ? .078 : .056, BREADBASKET[1] + (k == 0 ? -.020 : k < 3 ? .012 : .002) };
    }

    public static partial class Herds
    {
        static readonly double[] RAWDOUGH = { .860, .770, .580 }, GOLDCRUST = { .760, .440, .140 }, DARKCRUST = { .500, .220, .062 }, OVENBRICK = { .470, .185, .095 }, OVENWHITE = { .820, .760, .640 }, FLOORTILE = { .440, .215, .125 };
        public const int LOAVESHAPES = 3, BAKES = 3;

        // the bread: 0 a round loaf with a cross, 1 a long one with cuts along u; 0 as it goes into the oven, 1 half baked, 2 done
        public static void Breadloaf(Sculpt m, int shape, int baked)
        {
            double[] c = baked == 0 ? RAWDOUGH : baked == 1 ? GOLDCRUST : DARKCRUST, pale = baked == 0 ? Lit(RAWDOUGH, .80) : Mix(GOLDCRUST, RAWDOUGH, .55), low = Lit(c, baked == 0 ? .84 : .74); double up = baked == 0 ? .82 : 1;
            if (shape == 2) { Knotbread(m, c, baked == 0 ? pale : CHINA, up, baked > 0); return; }      // step U1224
            if (shape == 0)
            {
                Turn(m, new[,] { { 0, 0 }, { .0290, 0 }, { .0345, .0060 }, { .0350, .0130 * up }, { .0310, .0220 * up }, { .0220, .0290 * up }, { .0110, .0322 * up }, { 0, .0330 * up } }, 18, (k, w) => k < 2 ? low : Mix(c, pale, baked > 0 && k == 2 ? .40 : k > 5 ? .12 : 0), (k, w) => 1 + .018 * Math.Sin(w * 3 + k));
                foreach (double a in new[] { .4, .4 + Math.PI / 2 }) { var cut = new List<double[]>(); for (int i = -3; i <= 3; i++) { double r = .0075 * i, y = .0332 * up - 9.0 * r * r * up; cut.Add(C(r * Math.Cos(a), y, r * Math.Sin(a))); } m.Stick(cut, new[] { .0006, .0022, .0030, .0032, .0030, .0022, .0006 }, pale, t => 1, 6); }
                return;
            }
            Posed(m, C(0, .0125 * up, 0), C(1, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0400 }, { .0090, -.0392 }, { .0160, -.0345 }, { .0196, -.0240 }, { .0205, 0 }, { .0196, .0240 }, { .0160, .0345 }, { .0090, .0392 }, { 0, .0400 } }, 14, (k, a) => Mix(c, low, Ease(-.1, -.8, Math.Sin(a))), (k, a) => Math.Sin(a) < -.60 ? .60 / -Math.Sin(a) : 1, up));
            for (int k = -1; k <= 1; k++) { var cut = new List<double[]>(); for (int i = -2; i <= 2; i++) { double a = .40 * i; cut.Add(C(.0215 * k + .0035 * i, .0125 * up + .0204 * up * Math.Cos(a) * (k == 0 ? 1 : .97), .0204 * Math.Sin(a) * (k == 0 ? 1 : .97))); } m.Stick(cut, new[] { .0004, .0020, .0027, .0020, .0004 }, pale, t => 1, 6); }
        }
        // the board the loaves lie on, long along w; its top is at 0
        public static void Breadboard(Sculpt m) { Beam(m, C(0, -.0040, 0), C(.0370, .0040, Rooms.BOARDLONG), Lit(HONEYWOOD, 1.15), 11961, 2, .4); Dab(m, C(.004, .0003, -.030), C(0, 1, 0), .0220, Mix(HONEYWOOD, FLOUR, .55)); Dab(m, C(-.008, .0004, .034), C(0, 1, 0), .0190, Mix(HONEYWOOD, FLOUR, .45)); }
        // the peel: its blade round 0, its shaft back along −z
        public const double SHAFT = .470;
        public static void Bakepeel(Sculpt m)
        {
            Plate(m, 8, 10, (s, t) => { double x = s * 2 - 1, z = -.046 + .092 * t, w = .0335 * Math.Min(1, .32 + 2.4 * t) * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Max(0, t - .72) / .30, 2))); return C(x * w, -.0030, z); }, (s, t) => .0022, (s, t, up) => Lit(HONEYWOOD, up > 0 ? 1.15 + .10 * Math.Sin(s * 23) : .85));
            m.Stick(new[] { C(0, -.0030, -.020), C(0, -.0030, -.060), C(0, -.0030, -SHAFT) }, new[] { .0040, .0062, .0066 }, Lit(HONEYWOOD, 1.0), t => 1, 8);
        }
        public static void Breaddough(Sculpt m) => Turn(m, new[,] { { 0, 0 }, { .0370, 0 }, { .0420, .0060 }, { .0410, .0150 }, { .0340, .0240 }, { .0210, .0300 }, { .0080, .0318 }, { 0, .0320 } }, 20, (k, w) => Lit(RAWDOUGH, k < 2 ? .86 : 1.04), (k, w) => 1 + .05 * Math.Sin(w * 2 + k * .5) + .025 * Math.Sin(w * 5 + k));
        public static void Warmbun(Sculpt m) => Bun(m, C(0, 0, 0), .0180);

        // tiles of baked clay, row beside row
        static void Breadfloor(Sculpt m, Rooms.Plan p) { double a = p.A + .004, b = p.B + .004; Boarded(m, new List<List<double[]>> { new List<double[]> { new[] { -a, -b }, new[] { a, -b }, new[] { a, b }, new[] { -a, b } } }, 0, 1, .0760, .0014, .0760 * 1.62, 1, (row, cell, s) => { double t = Sculpt.Dice(row * 31 + cell, p.Seed); return Lit(t < .16 ? Mix(FLOORTILE, TOWERSTONE, .55) : t > .86 ? Lit(FLOORTILE, .78) : FLOORTILE, .92 + .22 * Sculpt.Dice(row * 17 + cell * 3, p.Seed + 1)); }, Lit(LIMEJOINT, .9), p.Seed); }

        // the oven in its own frame: x to its right, z to its mouth
        static void Bakeoven(Sculpt m, int seed)
        {
            const double R = Rooms.DOMER, FOOT = .162, HEARTH = Rooms.HEARTHAT, FRONT = Rooms.MOUTHAT, IN = .072, OUT = .100, SPRING = .226; var up = C(0, 1, 0); var ahead = C(0, 0, 1);
            // its foot of bricks, in it the arch for the logs
            Turn(m, new[,] { { R - .012, 0 }, { R - .012, FOOT } }, 40, (k, w) => LIMEJOINT); const int COURSES = 5, ROUND = 22; double high = FOOT / COURSES, half = Math.PI * R / ROUND;
            for (int r = 0; r < COURSES; r++) for (int k = 0; k < ROUND; k++)
                {
                    double w = 2 * Math.PI * (k + .5 * (r % 2)) / ROUND, x = (R - .010) * Math.Sin(w), z = (R - .010) * Math.Cos(w), y = high * (r + .5); if (z < -.090 || z > 0 && Math.Abs(x) < .078 && y < .110) continue; var c = BRICKWORK[(k * 7 + r * 5) % BRICKWORK.Length]; Posed(m, C(x, y, z), up, C(Math.Sin(w), 0, Math.Cos(w)), q => Beam(q, C(0, 0, 0), C(half - .0024, high / 2 - .0022, .0130), Lit(c, .80 + .30 * Sculpt.Dice(r * 23 + k, seed)), seed + r * 23 + k, 1, .35));
                }
            { int f = m.Count, first = m.Tri.Count; double z = R - .010; m.Corner(C(0, 0, z), ahead, SOOTY); for (int k = 0; k <= 12; k++) { double a = Math.PI * k / 12; m.Corner(C(-.074 * Math.Cos(a), .034 + .074 * Math.Sin(a), z - .010 * Math.Abs(Math.Cos(a))), ahead, Mix(SOOTY, C(.110, .070, .045), .4)); } for (int k = 0; k < 12; k++) m.Lay(f, f + 1 + k, f + 2 + k); m.Corner(C(-.074, 0, z - .010), ahead, SOOTY); m.Corner(C(.074, 0, z - .010), ahead, SOOTY); m.Lay(f, f + 14, f + 1); m.Lay(f, f + 13, f + 15); m.Lay(f, f + 15, f + 14); m.Settle(first); }
            for (int row = 0; row < 2; row++) for (int k = 0; k < 3 - row; k++) { double r = .0205 + .002 * Sculpt.Dice(row * 3 + k, seed + 2), x = (k - (2 - row) / 2.0) * .046; Cordwood(m, C(x, r + .038 * row, R - .100), C(x, r + .038 * row, R + .004 + .012 * Sculpt.Dice(k + row, seed + 3)), r, seed + 5 + row * 3 + k); }
            // the slab the hearth lies on, and its sill
            Turn(m, new[,] { { R, FOOT }, { R + .016, FOOT }, { R + .016, FOOT }, { R + .016, HEARTH - .003 }, { R + .016, HEARTH - .003 }, { R - .012, HEARTH - .003 }, { R - .012, HEARTH - .003 }, { 0, HEARTH - .003 } }, 40, (k, w) => k > 4 ? Lit(OVENBRICK, .35) : Lit(TOWERSTONE, k > 3 ? .92 : 1.0)); Beam(m, C(0, FOOT + .011, .205), C(OUT + .014, .0125, .0720), Lit(TOWERSTONE, 1.12), seed + 9, 2, .35);
            // the dome, limewashed, a band of teal round it. Like the house it is open for whoever looks in: towards the room only a low rim of it stands, behind the fire it rises to the flue; where it is cut one sees its bricks
            const int N = 60, M = 12; const double TOP = .246, SHELL = .021, RIM = .234; double Wide(double a, double by) => (R - by) * Math.Pow(Math.Max(0, Math.Cos(a)), .80); double Tall1(double a, double by) => HEARTH - .004 + (TOP - by) * Math.Pow(Math.Sin(a), .94); double lowest = Math.Asin(Math.Pow((RIM - HEARTH + .004) / TOP, 1 / .94));
            double Cutat(double w) { double off = Math.Abs(Stroll.Wrap(w - Math.PI)), k = Ease(1.32, .62, off); return lowest + (1.46 - lowest) * k; } bool Mouth(double w) => Math.Cos(w) > 0 && Math.Abs(R * Math.Sin(w)) < IN + .010;
            foreach (int side in new[] { 1, -1 })
            {
                double by = side > 0 ? 0 : SHELL; int f = m.Count, first = m.Tri.Count; for (int k = 0; k <= N; k++) for (int q = 0; q <= M; q++) { double w = 2 * Math.PI * k / N, a = Cutat(w) * q / M, r = Wide(a, by), y = Tall1(a, by), rise = Math.Max(0, (y - HEARTH) / TOP), near = Ease(.26, .06, TerraMath.JsHypot(r * Math.Sin(w) + .040, r * Math.Cos(w) + .060)); var n = Sculpt.Unit(C(side * Math.Sin(w), side * (.10 + 1.6 * Math.Pow(rise, 1.6)), side * Math.Cos(w))); m.Corner(C(r * Math.Sin(w), y, r * Math.Cos(w)), n, side > 0 ? Lit(OVENWHITE, .90 + .14 * rise + .030 * Math.Sin(w * 7 + q * 1.7)) : Mix(Lit(OVENBRICK, .95 - .55 * rise), Lit(GLOWING, .9), .62 * near * (1 - rise))); }
                for (int k = 0; k < N; k++) { if (Mouth(2 * Math.PI * (k + .5) / N)) continue; for (int q = 0; q < M; q++) { int a = f + k * (M + 1) + q, b = a + M + 1; m.Lay(a, b, a + 1); m.Lay(b, b + 1, a + 1); } } m.Settle(first);
            }
            for (int k = 0; k < N; k++) { double w0 = 2 * Math.PI * k / N, w1 = 2 * Math.PI * (k + 1) / N; if (Mouth((w0 + w1) / 2)) continue; int f = m.Count, first = m.Tri.Count; double lit = .95 + .30 * Sculpt.Dice(k / 2, seed + 8); foreach (double w in new[] { w0, w1 }) foreach (double by in new[] { 0, SHELL }) { double a = Cutat(w), r = Wide(a, by), v = k % 2 == 0 && w == w0 ? w + .010 : w; m.Corner(C(r * Math.Sin(v), Tall1(a, by) + (by > 0 ? 0 : .0004), r * Math.Cos(v)), C(0, 1, .15), Lit(BRICKWORK[k / 2 % BRICKWORK.Length], lit)); } m.Lay(f, f + 1, f + 2); m.Lay(f + 1, f + 3, f + 2); m.Settle(first); }
            for (int k = 0; k < 30; k++) { double w = 2 * Math.PI * k / 30, a = Math.Asin(Math.Pow((.330 - HEARTH + .004) / TOP, 1 / .94)), r = Wide(a, 0); if (Cutat(w) < a + .12) continue; Posed(m, C((r + .0016) * Math.Sin(w), .330, (r + .0016) * Math.Cos(w)), Sculpt.Unit(C(Math.Sin(w), .62, Math.Cos(w))), up, q => Turn(q, new[,] { { k % 2 == 0 ? .0110 : .0062, -.0010 }, { k % 2 == 0 ? .0094 : .0050, .0012 }, { 0, .0016 } }, k % 2 == 0 ? 4 : 8, (i, v) => k % 2 == 0 ? Lit(LAGOON, 1.35) : ROOMROSE)); }
            // the mouth: a short tunnel under an arch of bricks; within it the hearth, dark, and the glow of the fire at its back
            double[] Bow(double r, double t) { double low = SPRING - HEARTH, bend = Math.PI * r, all = 2 * low + bend, at = t * all; if (at < low) return C(-r, HEARTH + at, 0); if (at > low + bend) return C(r, HEARTH + all - at, 0); double a = (at - low) / r; return C(-r * Math.Cos(a), SPRING + r * Math.Sin(a), 0); }
            void Tunnel(double r, double[] deep, int side, Func<double, double, double[]> paint) { const int K = 22; int f = m.Count, first = m.Tri.Count; for (int i = 0; i < deep.Length; i++) for (int k = 0; k <= K; k++) { var a = Bow(r, (double)k / K); double x = a[0], y = Math.Max(0, a[1] - SPRING), l = Math.Max(1e-6, TerraMath.JsHypot(x, y)); m.Corner(C(x, a[1], deep[i]), C(side * x / l, side * y / l, 0), paint((double)k / K, deep[i])); } for (int i = 0; i + 1 < deep.Length; i++) for (int k = 0; k < K; k++) { int a = f + i * (K + 1) + k, b = a + K + 1; m.Lay(a, b, a + 1); m.Lay(b, b + 1, a + 1); } m.Settle(first); }
            double[] Glows(double z, double low) => Mix(Lit(OVENBRICK, .42), Mix(GLOWING, LAMPGLASS, .25), Ease(.16, -.10, z) * (.42 + .50 * low)); Tunnel(OUT, new[] { FRONT - .006, .164 }, 1, (t, z) => Lit(OVENWHITE, .96)); Tunnel(IN, new[] { FRONT - .004, .20, .164 }, -1, (t, z) => Glows(z - .06, Math.Abs(t * 2 - 1))); { int f = m.Count, first = m.Tri.Count; for (int k = 0; k <= 22; k++) foreach (double r in new[] { IN, OUT }) { var a = Bow(r, k / 22.0); m.Corner(C(a[0], a[1], .164), C(0, 0, -1), Lit(BRICKWORK[k / 2 % BRICKWORK.Length], 1.05)); } for (int k = 0; k < 22; k++) { int a = f + 2 * k; m.Lay(a, a + 1, a + 2); m.Lay(a + 1, a + 3, a + 2); } m.Settle(first); }
            // the hearth: square bricks, warm from the fire at its back
            for (int i = -6; i <= 6; i++) for (int k = -6; k <= 8; k++) { double x = i * .0325, z = k * .0325, far = TerraMath.JsHypot(x, z); if (far > R - .026 && (Math.Abs(x) > IN - .012 || z < 0) || z > FRONT + .004) continue; double near = Ease(.20, .03, TerraMath.JsHypot(x + .040, z + .060)); int f = m.Count, first = m.Tri.Count; var c = Mix(Lit(Mix(OVENBRICK, TOWERSTONE, .35), .74 + .22 * Sculpt.Dice(i * 17 + k, seed + 30)), Lit(GLOWING, .85), .50 * near); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Corner(C(x + a * .0156, HEARTH, z + b * .0156), up, c); m.Lay(f, f + 1, f + 2); m.Lay(f + 1, f + 3, f + 2); m.Settle(first); }
            { int f = m.Count, first = m.Tri.Count; for (int k = 0; k <= 22; k++) foreach (double r in new[] { IN, OUT }) { var a = Bow(r, k / 22.0); m.Corner(C(a[0], a[1], FRONT - .006), ahead, LIMEJOINT); } for (int k = 0; k < 22; k++) { int a = f + 2 * k; m.Lay(a, a + 1, a + 2); m.Lay(a + 1, a + 3, a + 2); } m.Settle(first); }
            void Archstone(double x, double y, double[] n, double wide, int k) => Posed(m, C(x, y, FRONT - .008), n, ahead, q => Beam(q, C(0, 0, 0), C(wide, (OUT - IN) / 2 + .0015, .0120), Lit(BRICKWORK[k % BRICKWORK.Length], .92 + .26 * Sculpt.Dice(k, seed + 12)), seed + 40 + k, 1, .4)); double mid = (IN + OUT) / 2;
            for (int k = 0; k < 11; k++) { double a = Math.PI * (k + .5) / 11; Archstone(-mid * Math.Cos(a), SPRING + mid * Math.Sin(a), C(-Math.Cos(a), Math.Sin(a), 0), Math.PI * IN / 11 / 2 + .0016, k); } foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Archstone(e * mid, HEARTH + (SPRING - HEARTH) * (k + .5) / 2, C(e, 0, 0), (SPRING - HEARTH) / 4 - .0012, 12 + k + e);
            // embers and two burning logs at the back on the left; the flue
            for (int k = 0; k < 11; k++) Orb(m, C(-.048 + .040 * Sculpt.Dice(k, seed + 20), HEARTH + .005, -.075 + .050 * Sculpt.Dice(k, seed + 21)), .0090, .0060, .0090, t => k % 3 == 0 ? ROOMFLAME : Mix(GLOWING, ASHY, .55 * Sculpt.Dice(k, seed + 22)), 7, 4); m.Stick(new[] { C(-.060, HEARTH + .014, -.080), C(-.010, HEARTH + .014, -.045) }, Even(2, .0090), C(.120, .060, .030), t => 1, 8); m.Stick(new[] { C(-.055, HEARTH + .027, -.040), C(-.022, HEARTH + .024, -.084) }, Even(2, .0080), C(.140, .070, .034), t => 1, 8);
            foreach (var (x, z, h) in new[] { (-.044, -.066, .034), (-.028, -.058, .046), (-.014, -.070, .030) }) m.Stick(new[] { C(x, HEARTH + .018, z), C(x + .003, HEARTH + .018 + h * .5, z), C(x, HEARTH + .018 + h, z) }, new[] { .0085, .0062, .0004 }, ROOMFLAME, t => 1, 8);
            Turn(m, new[,] { { .0400, .372 }, { .0560, .376 }, { .0560, .416 }, { .0480, .424 }, { .0480, .424 }, { .0460, Rooms.TALL + .002 }, { .0460, Rooms.TALL + .002 }, { .0400, Rooms.TALL + .002 }, { .0400, Rooms.TALL - .020 }, { 0, Rooms.TALL - .020 } }, 22, (k, w) => k > 7 ? SOOTY : k < 4 ? Lit(OVENWHITE, 1.08) : Lit(OVENWHITE, .92), C(0, 0, -.106));
        }

        static void Breadthings(Sculpt m, Rooms.Plan p)
        {
            int seed = p.Seed + 5100; Posed(m, C(Rooms.OVENAT[0], 0, Rooms.OVENAT[1]), C(0, 1, 0), C(Rooms.OVENWAY[0], 0, Rooms.OVENWAY[1]), q => Bakeoven(q, seed));
            // the table: a thick top of three boards white with flour, turned legs, a shelf below with a trough and bowls
            double x = Rooms.KNEADS[0], z = Rooms.KNEADS[1]; const double TOP = Rooms.KNEADTOP, HU = Rooms.KNEADU, HW = Rooms.KNEADW; for (int k = 0; k < 3; k++) Beam(m, C(x, TOP - .0090, z + (k - 1) * HW * 2 / 3), C(HU, .0090, HW / 3 - .0007), Lit(HONEYWOOD, 1.02 + .14 * Sculpt.Dice(k, seed)), seed + 50 + k, 3, .35);
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, TOP - .030, z + s * (HW - .016)), C(HU - .016, .0120, .0050), Lit(OAKEN, 1.15), seed + 54, 2, .3); Beam(m, C(x + s * (HU - .016), TOP - .030, z), C(.0050, .0120, HW - .016), Lit(OAKEN, 1.10), seed + 55, 1, .3); foreach (int e in new[] { -1, 1 }) Turn(m, new[,] { { 0, 0 }, { .0085, 0 }, { .0100, .0100 }, { .0070, .0240 }, { .0110, .0420 }, { .0115, .0900 }, { .0070, .1080 }, { .0110, .1220 }, { .0110, TOP - .018 } }, 10, (k, w) => Lit(OAKEN, 1.2), C(x + s * (HU - .016), 0, z + e * (HW - .016))); }
            Beam(m, C(x, .0520, z), C(HU - .018, .0050, HW - .018), Lit(OAKEN, 1.2), seed + 56, 3, .3); Bowlful(m, C(x - .085, .0570, z), .0400, .0340, Lit(LAGOON, 1.3), FLOUR); Bowlful(m, C(x + .002, .0570, z + .004), .0340, .0300, ROOMOCHRE, C(.560, .330, .120)); Crockpot(m, C(x + .086, .0570, z), .0300, .0520, C(.420, .170, .075), CHINA);
            foreach (var (u, w, r) in new[] { (-.232, -.100, .0300), (-.205, -.128, .0340), (-.250, -.070, .0190), (-.180, -.060, .0170), (-.150, -.118, .0150), (-.268, -.128, .0140) }) Dab(m, C(u, TOP + .0002 + r * .002, w), C(0, 1, 0), r, Mix(HONEYWOOD, FLOUR, .44)); 
            Posed(m, C(-.262, TOP + .0092, -.046), C(1, 0, .16), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0560 }, { .0042, -.0550 }, { .0048, -.0400 }, { .0032, -.0350 }, { .0032, -.0350 }, { .0088, -.0330 }, { .0092, 0 }, { .0088, .0330 }, { .0032, .0350 }, { .0032, .0350 }, { .0048, .0400 }, { .0042, .0550 }, { 0, .0560 } }, 12, (k, w) => k is > 4 and < 8 ? Lit(HONEYWOOD, 1.2) : ROOMROSE)); Bowlful(m, C(-.312, TOP, -.130), .0230, .0200, CHINA, FLOUR); foreach (var (u, w) in new[] { (-.316, -.078), (-.302, -.088), (-.309, -.070) }) Orb(m, C(u, TOP + .0068, w), .0064, .0068, .0064, t => C(.860, .720, .560), 9, 6);
            Rackboards(m, seed + 80); Bakecounter(m, seed + 120); Barstool(m, Rooms.BUNSTOOL[0], Rooms.BUNSTOOL[1], seed + 140);
            // the trough where the dough rises under its cloth; the basket the bread goes away in; sacks, one of them open; the cat's place on the one that lies
            Garrison.Cask(m, -.488, .002, -.352, .0540, .1080, seed + 150); Orb(m, C(-.488, .1060, -.352), .0500, .0230, .0500, t => Lit(SHEETED, 1.02), 16, 6);
            Ornaments.Put(m, BerryBasket, C(Rooms.BREADBASKET[0], .001, Rooms.BREADBASKET[1]), 1.02); Ornaments.Put(m, q => OpenSack(q, C(0, 0, 0)), C(-.352, .002, .358), .56); Sack(m, C(-.500, .002, .345), .0500, .1420, seed + 1, Lit(LINEN, .98)); Posed(m, C(.508, .0440, .258), C(.02, .02, 1), C(0, 1, 0), q => Sack(q, C(0, 0, 0), .0430, .1500, 0, C(.560, .420, .240)));
            Doormat(m, C(p.Door, .0005, p.B - .062), .090, .045, p.Seed);
        }
        // a bowl with something in it, a pot with a lid
        static void Bowlful(Sculpt m, double[] at, double r, double h, double[] c, double[] full) => Turn(m, new[,] { { 0, 0 }, { r * .52, 0 }, { r * .60, h * .10 }, { r * .88, h * .50 }, { r, h }, { r, h }, { r * .93, h }, { r * .86, h * .80 }, { r * .86, h * .80 }, { r * .45, h * .98 }, { 0, h * 1.06 } }, 18, (k, w) => k > 7 ? full : k is 4 or 5 or 6 ? Lit(c, 1.3) : c, at);
        static void Crockpot(Sculpt m, double[] at, double r, double h, double[] c, double[] lid) => Turn(m, new[,] { { 0, 0 }, { r * .74, 0 }, { r * .92, h * .12 }, { r, h * .42 }, { r * .90, h * .70 }, { r * .74, h * .78 }, { r * .74, h * .78 }, { r * .84, h * .80 }, { r * .84, h * .85 }, { r * .30, h * .92 }, { r * .22, h * .96 }, { r * .26, h }, { 0, h * 1.02 } }, 16, (k, w) => k > 5 ? lid : k is 2 or 3 ? c : Lit(c, .85), at);

        // the shelves for the bread at the left wall: two sides, three boards, a rail along each; on top a crock and a jug
        static void Rackboards(Sculpt m, int seed)
        {
            double u = Rooms.RACKAT[0], w = Rooms.RACKAT[1]; const double HIGH = .432, HW = Rooms.RACKW, HU = Rooms.RACKU; foreach (int e in new[] { -1, 1 }) { foreach (int s in new[] { -1, 1 }) Beam(m, C(u + s * (HU - .006), HIGH / 2, w + e * HW), C(.0060, HIGH / 2, .0070), Lit(OAKEN, 1.25), seed + 2 + e, 2, .35); for (int k = 0; k < 4; k++) Beam(m, C(u, .030 + .118 * k, w + e * HW), C(HU - .008, .0060, .0050), Lit(OAKEN, 1.05), seed + 6 + k, 1, .3); }
            for (int k = 0; k < 4; k++) { double y = k < 3 ? Rooms.RACKS[k] : HIGH + .002; Beam(m, C(u, y, w), C(HU, .0060, HW + (k == 3 ? .014 : -.006)), Lit(HONEYWOOD, 1.0 + .08 * (k % 2)), seed + 12 + k, 2, .35); if (k < 3) m.Stick(new[] { C(u + HU - .004, y + .012, w - HW), C(u + HU - .004, y + .012, w + HW) }, Even(2, .0028), Lit(OAKEN, 1.3), t => 1, 6); }
            Beam(m, C(u, .046, w), C(HU - .004, .0050, HW - .006), Lit(HONEYWOOD, .9), seed + 17, 2, .35); foreach (var (dw, r, h, c) in new[] { (-.080, .0300, .0360, C(.420, .170, .075)), (.015, .0340, .0300, LAGOON), (.095, .0270, .0420, ROOMOCHRE) }) Bowlful(m, C(u, .0510, w + dw), r, h, Lit(c, 1.15), FLOUR);
            Crockpot(m, C(u, HIGH + .008, w - .090), .0300, .0560, ROOMOCHRE, Lit(OAKEN, 1.4)); Crockpot(m, C(u, HIGH + .008, w - .010), .0260, .0480, Lit(LAGOON, 1.25), Lit(OAKEN, 1.4)); foreach (var (du, dw) in new[] { (-.012, .072), (.013, .090), (-.006, .106) }) m.Stick(new[] { C(u + du, HIGH + .008, w + dw - .004), C(u + du * 1.4, HIGH + .074, w + dw), C(u + du * 2.0, HIGH + .098, w + dw + .006) }, new[] { .0072, .0085, .0060 }, GOLDCRUST, t => 1, 9);
        }

        // the counter under the window: panels in the house's teal, on it buns under a cloth, the scales, a bell, a dish for the coins
        static void Bakecounter(Sculpt m, int seed)
        {
            double u = Rooms.COUNTER[0], w = Rooms.COUNTER[1], top = Rooms.COUNTERTOP; const double HU = .170, HW = .036; Beam(m, C(u, .090, w), C(HU - .010, .090, HW - .008), Lit(LAGOON, .85), seed, 1, .1); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) Beam(m, C(u + (k - 1.5) * .0790, .094, w + s * (HW - .0075)), C(.0340, .0660, .0035), Lit(LAGOON, 1.25), seed + 1 + k, 2, .5); Beam(m, C(u, .008, w), C(HU - .004, .008, HW - .003), Lit(OAKEN, .9), seed + 7, 1, .2); Beam(m, C(u, top - .0070, w), C(HU, .0070, HW), Lit(HONEYWOOD, 1.08), seed + 8, 3, .4);
            Ornaments.Put(m, q => Basket(q, Squared(.0500, .0300, 0, .030, .12), 3, 16, WITHY, WITHYDARK, .0034, 0, 0, 0, seed + 9), C(u + .095, top, w), 1); foreach (var (du, dw, dy) in new[] { (-.030, -.010, .010), (.002, -.012, .010), (.034, -.008, .010), (-.018, .012, .010), (.018, .012, .010), (-.006, .001, .024), (.022, .000, .023) }) Bun(m, C(u + .095 + du, top + dy, w + dw), .0165);
            // the scales: a foot, a beam, two pans on threads
            double x = u - .035; Turn(m, new[,] { { 0, 0 }, { .0190, 0 }, { .0200, .0040 }, { .0060, .0090 }, { .0040, .0560 }, { .0056, .0600 }, { 0, .0650 } }, 14, (k, a) => Lit(GILDING, k < 3 ? .9 : 1.15), C(x, top, w)); m.Stick(new[] { C(x - .040, top + .0540, w), C(x, top + .0600, w), C(x + .040, top + .0620, w) }, new[] { .0022, .0034, .0022 }, GILDING, t => 1.1, 7); foreach (int s in new[] { -1, 1 }) { double y = top + (s < 0 ? .0170 : .0250); foreach (int e in new[] { -1, 0, 1 }) m.Stick(new[] { C(x + s * .040, top + (s < 0 ? .0540 : .0620), w), C(x + s * .040 + .0145 * Math.Cos(e * 2.09), y, w + .0145 * Math.Sin(e * 2.09)) }, Even(2, .0008), Lit(GILDING, .8), t => 1, 4); Turn(m, new[,] { { 0, -.0030 }, { .0110, -.0020 }, { .0170, .0020 }, { .0162, .0026 }, { .0100, -.0004 }, { 0, -.0010 } }, 14, (k, a) => Lit(GILDING, 1.1), C(x + s * .040, y, w)); if (s < 0) Turn(m, new[,] { { 0, 0 }, { .0060, 0 }, { .0060, .0100 }, { .0026, .0110 }, { .0034, .0140 }, { 0, .0150 } }, 10, (k, a) => Lit(WROUGHT, 1.8), C(x - .040, y, w)); }
            Turn(m, new[,] { { .0150, 0 }, { .0160, .0030 }, { .0125, .0080 }, { .0080, .0125 }, { .0022, .0145 }, { .0030, .0175 }, { 0, .0185 } }, 14, (k, a) => LEAFGOLD, C(u - .130, top, w - .004));
        }

        // on the wall behind the table a shelf with crocks, moulds of copper and a sieve below it, bagels on a string, the sign of the bakers; on the left the apron, on the right herbs
        static void Breadhangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = p.Seed + 5400 + side * 30; double[] W(double s, double y, double d) => Onwall(p, side, s, y, d);
            if (side == 3)
            {
                const double S = -.215, Y = .400; Wallbeam(m, p, 3, S, Y, .036, .185, .0062, .0330, Lit(OAKEN, 1.35), seed, 3, .3); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 3, S + e * .150, Y - .022, .018, .0060, .0170, .0170, Lit(OAKEN, 1.1), seed + 1);
                for (int k = 0; k < 5; k++) Crockpot(m, W(S - .148 + .074 * k, Y + .0062, .036), .0270 - .002 * (k % 2), .0560 + .012 * (k % 3), k % 3 == 0 ? CHINA : k % 3 == 1 ? Lit(LAGOON, 1.3) : ROOMROSE, k % 2 == 0 ? Lit(OAKEN, 1.4) : CHINA);
                m.Stick(new[] { W(S - .180, .350, .012), W(S + .180, .350, .012) }, Even(2, .0030), Lit(WROUGHT, 1.7), t => 1, 6); foreach (var (s, r, c) in new[] { (-.140, .0290, C(.640, .270, .100)), (-.066, .0220, C(.640, .270, .100)), (.066, .0250, C(.640, .270, .100)) }) { m.Stick(new[] { W(S + s, .350, .014), W(S + s, .318, .010) }, Even(2, .0014), Lit(WROUGHT, 1.7), t => 1, 4); Posed(m, W(S + s, .318 - r, .004), C(0, .06, 1), C(0, 1, 0), q => Turn(q, new[,] { { r, 0 }, { r * 1.02, .0040 }, { r * .86, .0100 }, { r * .60, .0125 }, { r * .60, .0125 }, { r * .46, .0070 }, { r * .20, .0110 }, { 0, .0125 } }, 20, (k, w) => Lit(c, k is 3 or 4 ? 1.35 : 1.0), (k, w) => 1 + .05 * Math.Cos(w * 9))); }
                m.Stick(new[] { W(S, .350, .014), W(S, .322, .010) }, Even(2, .0014), Lit(WROUGHT, 1.7), t => 1, 4); Posed(m, W(S, .287, .006), C(0, .05, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0350, 0 }, { .0360, .0120 }, { .0335, .0125 }, { .0330, .0050 }, { .0330, .0050 }, { 0, .0050 } }, 22, (k, w) => k > 3 ? Lit(SHEETED, .80 + .10 * Math.Sin(w * 11)) : Lit(HONEYWOOD, 1.1)));
                for (int k = 0; k < 9; k++) { double t = (k + .5) / 9, a = t * 2 - 1; Posed(m, W(.062 + .034 * a, .505 - .060 * (1 - a * a), .012), C(Math.Cos(k * 1.9) * .5, Math.Sin(k * 1.3) * .3, 1), C(0, 1, 0), q => q.Stick(Ring(.0120, .0120, 0, 14).Select(v => C(v[0], v[2], 0)).ToList(), Even(15, .0046), Lit(GOLDCRUST, .95 + .1 * (k % 2)), v => 1, 6)); } return;
            }
            if (side == 1)
            {
                Wallbeam(m, p, 1, -.300, .455, .006, .070, .0110, .0060, Lit(OAKEN, 1.3), seed); foreach (double s in new[] { -.040, .040 }) m.Stick(new[] { W(-.300 + s, .455, .010), W(-.300 + s, .461, .030) }, new[] { .0046, .0056 }, Lit(OAKEN, 1.5), t => 1, 7);
                foreach (var (s, c, l) in new[] { (-.040, SHEETED, .150), (.040, Lit(LAGOON, 1.35), .130) }) { double at = -.300 + s; Sail(m, 10, 10, (a, t) => { double x = a * 2 - 1, wide = .006 + .028 * Math.Pow(t, .7); return W(at + x * wide, .456 - l * t, .016 + .007 * Math.Sin(x * 7 + t) * t + .004 * t); }, (a, t) => .0012, (a, t, up) => Lit(c, t > .88 && s > 0 ? 1.4 : .94 + .10 * Math.Sin(a * 12))); }
                Posed(m, W(.290, .420, .006), C(0, 1, 0), C(1, 0, 0), q => Pretzel(q, C(0, 0, .006), .0560)); return;
            }
            if (side == 0) for (int k = 0; k < 3; k++) { double s = .110 + .085 * k; m.Stick(new[] { W(s, .520, .008), W(s, .490, .014) }, Even(2, .0016), Lit(LINEN, .8), t => 1, 4); for (int q = 0; q < 9; q++) { double a = (q - 4) * .15, l = .075 + .018 * Sculpt.Dice(q + k * 9, seed); var c = k == 1 ? C(.420, .330, .560) : k == 0 ? C(.300, .400, .160) : C(.780, .600, .200); m.Stick(new[] { W(s, .492, .014), W(s + Math.Sin(a) * l * .55, .492 - l * .6, .016 + .006 * (q % 3)), W(s + Math.Sin(a) * l * 1.05, .492 - l, .014 + .008 * (q % 3)) }, new[] { .0016, .0022, .0042 }, Lit(c, .85 + .3 * Sculpt.Dice(q, seed + k)), t => 1, 5); } }
        }
    }
}
