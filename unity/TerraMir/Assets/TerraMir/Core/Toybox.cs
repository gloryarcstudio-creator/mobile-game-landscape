// Step U1241: the pictures of «Занятия» (Core/Freetime): what the player can do with own hands, each as a small scene on a round stand like a toy from a box. They are put together of the game's own models (the ferry, the foal, the
// balloon, the flowers of the own bed) on a lawn, on water, on boards or on a piece of night, and drawn once by Runtime/Pictures.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public static readonly string[] TOYS = { "fly", "sail", "fish", "kite", "clay", "bed", "tube", "stars", "horse", "log", "rooms", "style", "bake", "harp", "tale", "rings", "grove", "vat", "market", "boat", "regatta", "freesail", "ship", "wall", "berries", "jam", "hay", "geode", "fire", "honey", "cat", "dog", "beacon", "seek", "paint", "sand", "garland", "skim" };      // in the order of Freetime.What
        static double[] Toyhex(int c) => Evening.Lin(c);

        // another model of the game set into the scene: turned, leant, in its own colours or dyed
        static void Toy(Sculpt m, string name, double[] at, double size, double yaw = 0, double lean = 0, double roll = 0, double[] dye = null)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Shape(name, p, n, c, t); int from = m.Count; double cy = Math.Cos(yaw), sy = Math.Sin(yaw), cl = Math.Cos(lean), sl = Math.Sin(lean), cr = Math.Cos(roll), sr = Math.Sin(roll);
            void Turned(List<double> q, int k, double by, double[] o, List<double> to) { double x = q[k] * cr - q[k + 1] * sr, y = q[k] * sr + q[k + 1] * cr, z = q[k + 2], y1 = y * cl - z * sl, z1 = y * sl + z * cl; to.Add((x * cy + z1 * sy) * by + o[0]); to.Add(y1 * by + o[1]); to.Add((-x * sy + z1 * cy) * by + o[2]); }
            var none = C(0, 0, 0); for (int k = 0; k < p.Count; k += 3) { Turned(p, k, size, at, m.Pos); Turned(n, k, 1, none, m.Nor); for (int i = 0; i < 3; i++) m.Col.Add(c[k + i] * (dye == null ? 1 : dye[i])); } foreach (int k in t) m.Tri.Add(from + k);
        }

        // ---- the stands: half a unit wide, what stands on them stands at 0

        // step U1256: the player's boat from the side, the sun on its sail
        // step U1258: the sea chart, unrolled, with the boat upon it
        static void Toyfreesail(Sculpt m)
        {
            Toyplanks(m, 17); double Lift(double x) { double a = Math.Abs(x); return .016 + (a > .285 ? .045 * (1 - Math.Cos(Math.Min(Math.PI * .9, (a - .285) * 24))) : 0); } var sea = C(.60, .80, .77); var paper = C(.95, .88, .72); var ink = C(.42, .31, .20); var green = C(.60, .74, .44); double Isle(double x, double z, double a, double b, double r, double q) => Math.Sqrt((x - a) * (x - a) + (z - b) * (z - b) * q * q) + .020 * Math.Sin(3 * Math.Atan2(z - b, x - a) + a * 40) - r;
            double[] Paint(double u, double v) { double x = .36 * (2 * u - 1), z = .25 * (2 * v - 1), rim = Math.Min(.345 - Math.Abs(x), .235 - Math.Abs(z)); if (rim < 0) return paper; if (rim < .008) return ink; double d = Math.Min(Isle(x, z, -.18, -.06, .085, 1), Math.Min(Isle(x, z, .12, .09, .070, .8), Isle(x, z, .20, -.11, .055, 1.1))); if (d < -.006) return green; if (d < .004) return ink; if (Math.Abs(d - .018) < .003) return C(.36, .60, .60); double way = z - .055 * Math.Sin(x * 11) - .02, dash = (x + 1) * 26; return Math.Abs(way) < .006 && dash - Math.Floor(dash) < .55 && x > -.10 ? C(.75, .30, .17) : x < .30 + .03 * Math.Sin(z * 40) ? sea : paper; }
            Trinkets.Sheet(m, 72, 50, (u, v) => C(.36 * (2 * u - 1), Lift(.36 * (2 * u - 1)) + .004 * Math.Sin(v * 7 + u * 5), .25 * (2 * v - 1)), Paint, .9, 2); double[] On(double[] p, double turn = 0) { double x = p[0], y = p[1], z = p[2]; if (turn != 0) { double c = Math.Cos(turn), s = Math.Sin(turn); (x, z) = (x * c + z * s, -x * s + z * c); z += Skiffs.FERRYMAST - .008; } const double SIZE = .245, YAW = -Math.PI / 2 + .55; return C(-.035 + (x * Math.Cos(YAW) + z * Math.Sin(YAW)) * SIZE, .020 + y * SIZE, .030 + (-x * Math.Sin(YAW) + z * Math.Cos(YAW)) * SIZE); }
            double yaw = -Math.PI / 2 + .55; Toy(m, "own_boat_hull0", On(C(0, 0, 0)), .245, yaw); Toy(m, "own_boat_boom", On(C(0, 0, Skiffs.FERRYMAST - .008)), .245, yaw - .24); Trinkets.Sheet(m, 40, 44, (u, v) => On(Skiffs.Sailat(u, v), -.24), (u, v) => Ownboat.Dye(1, 4, u * Ownboat.Chord(v), v * Ownboat.HIGH), .9, 2); Trinkets.Sheet(m, 5, 8, (u, v) => On(Skiffs.Jibat(u, v)), (u, v) => Ownboat.Dye(1, 4, .20, .20), .9, 2); Trinkets.Sheet(m, 6, 2, (u, v) => On(Skiffs.Pennantat(u, v)), (u, v) => Ownboat.Dye(1, 4, .003, .30), .9, 2);
        }
        // step U1257: two boats and a gate
        static void Toyregatta(Sculpt m)
        {
            Toysea(m, 11); void Ship(double x0, double z0, double size, double yaw, double boom, int hue, int motif, string hull)
            {
                double[] On(double[] p, double turn = 0) { double x = p[0], y = p[1], z = p[2]; if (turn != 0) { double c = Math.Cos(turn), s = Math.Sin(turn); (x, z) = (x * c + z * s, -x * s + z * c); z += Skiffs.FERRYMAST - .008; } return C(x0 + (x * Math.Cos(yaw) + z * Math.Sin(yaw)) * size, y * size - .010, z0 + (-x * Math.Sin(yaw) + z * Math.Cos(yaw)) * size); }
                Toy(m, hull, On(C(0, 0, 0)), size, yaw); Toy(m, "own_boat_boom", On(C(0, 0, Skiffs.FERRYMAST - .008)), size, yaw + boom); Trinkets.Sheet(m, 40, 44, (u, v) => On(Skiffs.Sailat(u, v), boom), (u, v) => Ownboat.Dye(hue, motif, u * Ownboat.Chord(v), v * Ownboat.HIGH), .9, 2); Trinkets.Sheet(m, 5, 8, (u, v) => On(Skiffs.Jibat(u, v)), (u, v) => Ownboat.Dye(hue, motif, .20, .20), .9, 2); Trinkets.Sheet(m, 6, 2, (u, v) => On(Skiffs.Pennantat(u, v)), (u, v) => Ownboat.Dye(hue, motif, .003, .30), .9, 2);
            }
            double yaw = -Math.PI / 2 + .42; Ship(-.085, .150, .315, yaw, -.24, 0, 0, "own_boat_hull0"); Ship(.175, -.165, .275, yaw + .10, -.30, 5, 4, "own_boat_hull3"); Toy(m, "own_rg_left", C(-.275, 0, .245), .32, yaw); Toy(m, "own_rg_right", C(-.300, 0, -.155), .32, yaw);
        }
        static void Toyboat(Sculpt m)
        {
            Toysea(m, 6); const double S = .455, yaw = -Math.PI / 2 + .34; double[] On(double[] p, double turn = 0) { double x = p[0], y = p[1], z = p[2]; if (turn != 0) { double c = Math.Cos(turn), s = Math.Sin(turn); (x, z) = (x * c + z * s, -x * s + z * c); z += Skiffs.FERRYMAST - .008; } return C((x * Math.Cos(yaw) + z * Math.Sin(yaw)) * S, y * S - .014, (-x * Math.Sin(yaw) + z * Math.Cos(yaw)) * S); }
            const double boom = -.22; Toy(m, "own_boat_hull2", On(C(0, 0, 0)), S, yaw); Toy(m, "own_boat_boom", On(C(0, 0, Skiffs.FERRYMAST - .008)), S, yaw + boom); double[] Dye(double x, double v) => Ownboat.Dye(1, 0, x, v);
            Trinkets.Sheet(m, 64, 72, (u, v) => On(Skiffs.Sailat(u, v), boom), (u, v) => Dye(u * Ownboat.Chord(v), v * Ownboat.HIGH), .9, 2); Trinkets.Sheet(m, 6, 10, (u, v) => On(Skiffs.Jibat(u, v)), (u, v) => Ownboat.Dye(1, 0, .20, .20), .9, 2); Trinkets.Sheet(m, 7, 2, (u, v) => On(Skiffs.Pennantat(u, v)), (u, v) => Ownboat.Dye(1, 0, .003, .30), .9, 2);
        }
        static void Toylawn(Sculpt m, int seed)
        {
            double[] earth = C(.30, .165, .070), deep = C(.17, .090, .040), grass = C(.190, .420, .065), pale = C(.300, .540, .095); double Edge(double w) => 1 + .020 * Math.Sin(w * 5 + seed) + .014 * Math.Sin(w * 11 + seed * 2);
            Turn(m, new[,] { { 0, -.130 }, { .360, -.130 }, { .430, -.105 }, { .465, -.050 }, { .485, -.030 }, { .500, -.012 }, { .488, .004 }, { .440, .010 }, { .250, .008 }, { 0, .006 } }, 30, (k, w) => k < 2 ? deep : k < 4 ? Mix(earth, deep, .5 + .5 * Math.Sin(w * 7 + k)) : k == 4 ? Lit(grass, .72) : Mix(grass, pale, k == 9 ? .6 : .25 + .25 * Math.Sin(w * 3 + k * 2 + seed)), (k, w) => k < 2 ? 1 : Edge(w));
            for (int k = 0; k < 15; k++) { double a = k * 2.39996 + seed, r = .30 + .16 * Sculpt.Dice(k, seed + 41); for (int q = -1; q <= 1; q++) Crowns.Blade(m, C(r * Math.Cos(a) + q * .009, .004, r * Math.Sin(a)), Sculpt.Unit(C(q * .35, 1, .1 * q)), C(Math.Cos(a), .3, Math.Sin(a)), .050 + .016 * Sculpt.Dice(k * 3 + q, seed + 42), Mix(grass, pale, .5), 1); }
            for (int k = 0; k < 5; k++) { double a = k * 1.9 + seed * .7 + .4, r = .36 + .07 * Sculpt.Dice(k, seed + 44); Toydaisy(m, r * Math.Cos(a), r * Math.Sin(a), k % 3 == 0 ? C(.93, .62, .09) : k % 3 == 1 ? C(.92, .90, .84) : C(.86, .24, .26)); }
        }
        static void Toydaisy(Sculpt m, double x, double z, double[] c) { m.Stick(new[] { C(x, -.002, z), C(x, .034, z) }, Even(2, .0042), C(.14, .33, .05), t => 1, 5); Shrubs.Bloom(m, C(x, .036, z), C(.05, 1, .35), .026, 6, c, C(.95, .62, .08), .25, x * 31); }

        static void Toysea(Sculpt m, int seed)
        {
            double[] deep = C(.010, .125, .215), mid = C(.020, .270, .360), pale = C(.085, .500, .520), foam = C(.86, .94, .93); double Swell(double w) => .007 * Math.Sin(w * 3 + seed) + .004 * Math.Sin(w * 7 + seed);
            Turn(m, new[,] { { 0, -.130 }, { .370, -.130 }, { .440, -.100 }, { .478, -.045 }, { .492, -.010 }, { .484, .006 }, { .466, .010 }, { .430, .006 }, { .300, .004 }, { .150, .006 }, { 0, .004 } }, 32, (k, w) => k < 2 ? deep : k < 4 ? Mix(deep, mid, .4 + .3 * Math.Sin(w * 5)) : k == 4 || k == 5 ? foam : k == 6 ? Mix(foam, pale, .55) : Mix(mid, pale, k == 7 ? .8 : .35 + .25 * Math.Sin(w * 4 + k * 3)), (k, w) => k < 3 || k > 8 ? 1 : 1 + Swell(w) * 2);
            for (int k = 0; k < 7; k++) { double a = k * 2.39996 + seed, r = .22 + .18 * Sculpt.Dice(k, seed + 51), x = r * Math.Cos(a), z = r * Math.Sin(a), l = .030 + .020 * Sculpt.Dice(k, seed + 52); m.Stick(new[] { C(x - l, .005, z + .006), C(x - l * .4, .010, z - .003), C(x + l * .4, .010, z - .003), C(x + l, .005, z + .006) }, new[] { .0010, .0042, .0042, .0010 }, foam, t => 1, 5); }
        }
        static void Toyplanks(Sculpt m, int seed)
        {
            double[] wood = C(.52, .315, .130); Turn(m, new[,] { { 0, -.100 }, { .440, -.100 }, { .470, -.085 }, { .480, -.050 }, { .480, -.014 }, { .472, -.004 }, { 0, -.004 } }, 36, (k, w) => Lit(OAKEN, k < 2 ? .6 : .95 + .12 * Math.Sin(w * 9)));
            for (int k = -4; k <= 4; k++) { double x = k * .102, half = Math.Sqrt(Math.Max(0, .462 * .462 - Math.Pow(Math.Abs(x) + .049, 2))); if (half > .05) Beam(m, C(x, 0, 0), C(.0485, .006, half), Lit(wood, .92 + .20 * Sculpt.Dice(k + 9, seed)), seed + k, 3, .25); }
        }
        static void Toynight(Sculpt m)
        {
            double[] deep = C(.014, .022, .085), blue = C(.035, .065, .230); Turn(m, new[,] { { 0, -.130 }, { .360, -.130 }, { .440, -.095 }, { .470, -.060 } }, 36, (k, w) => deep); Turn(m, new[,] { { .470, -.060 }, { .492, -.040 }, { .494, -.016 }, { .474, .002 }, { .460, .000 } }, 36, (k, w) => GOLDEN);
            Turn(m, new[,] { { .460, .000 }, { .380, .012 }, { .240, .028 }, { .100, .036 }, { 0, .038 } }, 36, (k, w) => Mix(deep, blue, k * .25)); for (int k = 0; k < 17; k++) { double a = k * 2.39996, r = .42 * Math.Sqrt((k + .5) / 17); Orb(m, C(r * Math.Cos(a), .037 - .16 * r * r, r * Math.Sin(a)), .007 + .004 * (k % 3), .005, .007 + .004 * (k % 3), y => C(1, .90, .58), 6, 4); }
        }

        // ---- what stands on them

        static void Toytree(Sculpt m, double x, double z, double h, int seed)
        {
            m.Stick(new[] { C(x, -.004, z), C(x + .004, h * .30, z), C(x, h * .55, z) }, new[] { h * .060, h * .042, h * .030 }, C(.26, .13, .055), t => .8 + .4 * t, 7); double[] low = C(.100, .290, .045), top = C(.330, .570, .100);
            foreach (var (dx, y, dz, r) in new[] { (0.0, .66, 0.0, .30), (-.17, .54, .05, .21), (.17, .56, -.04, .22), (.03, .84, .02, .20), (.02, .52, .17, .18) }) Orb(m, C(x + dx * h, y * h, z + dz * h), r * h, r * h * .88, r * h, v => Mix(low, top, Math.Max(0, Math.Min(1, .5 + .5 * v))), 11, 8);
        }
        static void Toycloud(Sculpt m, double[] at, double size) { double[] white = C(.94, .96, .98), under = C(.62, .73, .84); foreach (var (x, y, z, r) in new[] { (0.0, .02, 0.0, .11), (-.12, -.01, .01, .080), (.12, -.01, 0, .085), (.04, .00, .06, .080) }) Orb(m, C(at[0] + x * size, at[1] + y * size, at[2] + z * size), r * size * 1.15, r * size * .84, r * size, v => Mix(under, white, Math.Max(0, Math.Min(1, .55 + .7 * v))), 11, 8); }
        static void Toystar(Sculpt m, double[] at, double r, double tilt)
        {
            var gold = C(.98, .70, .14); int[] front = new int[10]; double[] P(double a, double d) => C(at[0] + d * Math.Sin(a + tilt), at[1] + d * Math.Cos(a + tilt), at[2]); foreach (int side in new[] { 1, -1 }) for (int k = 0; k < 10; k++)
            {
                double a = Math.PI * k / 5, b = Math.PI * (k + 1) / 5, da = k % 2 == 0 ? r : r * .48, db = k % 2 == 0 ? r * .48 : r; double[] u = P(a, da), v = P(b, db), mid = C(at[0], at[1], at[2] + side * r * .30); var n = Rounding.Cross(Sculpt.Less(v, u), Sculpt.Less(mid, u)); if (n[2] * side < 0) n = C(-n[0], -n[1], -n[2]); int f = m.Corner(u, n, gold, 1); m.Corner(v, n, gold, 1); m.Corner(mid, n, gold, 1.15); m.Face(f, f + 1, f + 2);
            }
        }

        static void Toyfly(Sculpt m)
        {
            Toylawn(m, 3); Toytree(m, -.300, -.120, .30, 1); Toytree(m, .310, -.160, .24, 2); const double S = .270; var at = C(0, .125, .030); double[] red = Toyhex(0xe2513f), cream = Toyhex(0xfdf1d6); Toy(m, "own_air_a0", at, S, .2, 0, 0, red); Toy(m, "own_air_b0", at, S, .2, 0, 0, cream); Toy(m, "own_air_trim", at, S, .2); Toy(m, "own_air_car", at, S, .2); Toycloud(m, C(-.370, .560, -.060), 1.0); Toycloud(m, C(.400, .860, -.100), .85);
        }
        static void Toysail(Sculpt m)
        {
            Toysea(m, 1); const double S = .435, yaw = .75; double[] On(double x, double y, double z) => C((x * Math.Cos(yaw) + z * Math.Sin(yaw)) * S, y * S - .012, (-x * Math.Sin(yaw) + z * Math.Cos(yaw)) * S); Toy(m, "own_ferry_hull", On(0, 0, 0), S, yaw); Toy(m, "own_ferry_sail", On(0, 0, Skiffs.FERRYMAST - .008), S, yaw - .42); Toy(m, "own_ferry_man", On(Skiffs.FERRYMANS[0], Skiffs.FERRYMANS[1], Skiffs.FERRYMANS[2]), S, yaw);
            Toy(m, "own_buoy_red", C(-.330, .010, .190), .44, .3, .06); foreach (var (x, z, a) in new[] { (.10, .36, .9), (-.28, -.20, .9), (.34, -.05, .6) }) m.Stick(new[] { C(x - .05, .008, z + .03), C(x, .013, z), C(x + .05, .008, z - .03) }, new[] { .002, .006, .002 }, C(.88, .95, .94), t => 1, 5);
        }
        static void Toyfish(Sculpt m)
        {
            Toysea(m, 4); Toy(m, "reed", C(-.300, -.010, -.190), .98, .6); Toy(m, "lily", C(.285, .008, -.170), .55, 1.1); Toy(m, "own_fsh_3", C(.035, .400, .060), 3.05, 1.20, -.62); foreach (var (x, z, h, r) in new[] { (-.16, .10, .15, .020), (-.06, .16, .21, .015), (-.21, .03, .25, .013), (-.10, -.01, .11, .018), (.01, .08, .12, .012), (-.19, .15, .07, .016) }) Orb(m, C(x, h, z), r * .85, r * 1.25, r * .85, v => C(.72, .93, .97), 8, 6);
            foreach (double r in new[] { .075, .125 }) Ornaments.Put(m, q => q.Stick(Ring(r, r * .86, 0, 20), Even(21, .0062), C(.86, .95, .95), t => 1, 5), C(-.115, .010, .085), 1); Turn(m, new[,] { { 0, -.03 }, { .026, -.016 }, { .034, .010 }, { .034, .012 }, { .022, .046 }, { .006, .060 }, { .006, .110 }, { 0, .112 } }, 12, (k, w) => k < 3 ? C(.92, .90, .84) : k < 6 ? C(.80, .07, .05) : C(.30, .17, .07), C(.250, .012, .250));
        }
        static void Toykite(Sculpt m)
        {
            Toylawn(m, 6); Toytree(m, .330, -.170, .25, 5); const int ACROSS = 72, DOWN = 90; var at = C(-.045, .655, 0); const double S = 1.42; double tilt = .36, ct = Math.Cos(tilt), st = Math.Sin(tilt), lean = -.18, cl = Math.Cos(lean), sl = Math.Sin(lean);
            double[] On(double x, double y, double z) { double y1 = y * cl - z * sl, z1 = y * sl + z * cl, x1 = x * ct - y1 * st, y2 = x * st + y1 * ct; return C(at[0] + x1 * S, at[1] + y2 * S, at[2] + z1 * S); } double[] Dir(double x, double y, double z) { var a = On(x, y, z); return C(a[0] - at[0], a[1] - at[1], a[2] - at[2]); }
            foreach (int side in new[] { 1, -1 })
            {
                int from = m.Count; for (int j = 0; j <= DOWN; j++) for (int i = 0; i <= ACROSS; i++)
                {
                    double y = Kitecraft.FOOT + (Kitecraft.TOP - Kitecraft.FOOT) * j / DOWN, w = Kitecraft.Wide(y), x = w * (2.0 * i / ACROSS - 1), e = .012, b = Kitecraft.Bow(x, y), dx = (Kitecraft.Bow(x + e, y) - Kitecraft.Bow(x - e, y)) / (2 * e); var c = Kitecraft.Spot(1, 2, x * .999, y); var lin = C(Math.Pow(c[0], 2.2), Math.Pow(c[1], 2.2), Math.Pow(c[2], 2.2)); if (side < 0) lin = Lit(lin, .75); var n = Dir(-dx * side, .06 * side, side); m.Corner(On(x, y, b + .002 * side), n, lin);
                }
                for (int j = 0; j < DOWN; j++) for (int i = 0; i < ACROSS; i++) { int a = from + j * (ACROSS + 1) + i; m.Face(a, a + 1, a + ACROSS + 1); m.Face(a + 1, a + ACROSS + 2, a + ACROSS + 1); }
            }
            var foot = On(0, Kitecraft.FOOT, 0); double[] Tail(double t) => C(foot[0] + .30 * t + .055 * Math.Sin(t * 7.2), foot[1] - .020 - .070 * Math.Sin(t * Math.PI) + .050 * t, foot[2] + .05 * Math.Sin(t * 5) + .10 * t); var tail = new List<double[]>(); for (int k = 0; k <= 16; k++) tail.Add(k == 0 ? foot : Tail(k / 16.0)); m.Stick(tail, Even(17, .0050), C(.92, .86, .74), t => 1, 5);
            var dyes = new[] { Toyhex(0xdf4f38), Toyhex(0x38ada2), Toyhex(0xf6b93b), Toyhex(0x8661cc) }; for (int k = 0; k < 4; k++) { var q = Tail(.24 + k * .245); foreach (int e in new[] { -1, 1 }) Orb(m, C(q[0] + e * .026, q[1] + .010 * e, q[2]), .027, .017, .010, v => dyes[k], 8, 6); }
            var knot = On(-.004, -.150, .010); m.Stick(new[] { knot, C(-.040, .330, .170), C(-.110, .170, .240), C(-.170, .060, .280) }, Even(4, .0036), C(.95, .93, .88), t => 1, 4); Toy(m, "own_kt_reel", C(-.170, .030, .285), 1.9, .7);
        }
        static void Toyclay(Sculpt m)
        {
            Toyplanks(m, 2); var stone = C(.46, .44, .41); var clay = C(.50, .200, .085); Turn(m, new[,] { { 0, .006 }, { .150, .006 }, { .170, .020 }, { .070, .050 }, { .050, .130 }, { .075, .150 } }, 24, (k, w) => Lit(OAKEN, 1.1)); Turn(m, new[,] { { .0, .150 }, { .255, .150 }, { .268, .160 }, { .268, .186 }, { .258, .195 }, { 0, .195 } }, 36, (k, w) => Lit(stone, k < 2 ? .7 : 1)); foreach (double r in new[] { .195, .235 }) m.Stick(Ring(r, r, .1955, 30), Even(31, .0022), Lit(stone, .7), t => 1, 4);
            double[] glaze = Toyhex(0x2f9aa0), pale = Toyhex(0xf4e6c8), body = clay; double[][] rows = { new[] { 0, .196 }, new[] { .088, .196 }, new[] { .100, .206 }, new[] { .134, .262 }, new[] { .158, .330 }, new[] { .166, .360 }, new[] { .166, .362 }, new[] { .164, .430 }, new[] { .163, .432 }, new[] { .140, .500 }, new[] { .102, .545 }, new[] { .086, .575 }, new[] { .090, .600 }, new[] { .112, .628 }, new[] { .118, .636 }, new[] { .110, .640 }, new[] { .094, .630 }, new[] { .076, .590 }, new[] { .070, .560 }, new[] { 0, .470 } };
            var rim = new double[rows.Length, 2]; for (int k = 0; k < rows.Length; k++) { rim[k, 0] = rows[k][0]; rim[k, 1] = rows[k][1]; } Turn(m, rim, 40, (k, w) => k < 3 ? body : k < 6 ? glaze : k < 8 ? pale : k < 15 ? glaze : Lit(body, .55));
            for (int k = 0; k < 12; k++) { double a = 2 * Math.PI * k / 12; var o = C(Math.Cos(a) * .1655, .396, Math.Sin(a) * .1655); Posed(m, o, C(Math.Cos(a), 0, Math.Sin(a)), C(0, 1, 0), q => { Orb(q, C(0, 0, 0), .019, .005, .026, v => k % 2 == 0 ? Toyhex(0xd9573f) : Toyhex(0xe8a33a), 9, 5); }); }
            Turn(m, new[,] { { 0, .006 }, { .050, .006 }, { .062, .022 }, { .070, .090 }, { .074, .092 }, { .066, .092 }, { .056, .030 }, { 0, .026 } }, 18, (k, w) => k < 2 ? body : k < 5 ? Toyhex(0xe8b04a) : Lit(body, .6), C(.325, 0, .190)); Orb(m, C(-.330, .048, .170), .072, .048, .064, v => Lit(clay, .85 + .2 * v), 12, 8); Orb(m, C(-.275, .030, .265), .040, .030, .038, v => Lit(clay, .9 + .2 * v), 10, 7);
        }
        static void Toybed(Sculpt m)
        {
            Toylawn(m, 9); double[] soil = C(.115, .058, .028); Turn(m, new[,] { { .345, .002 }, { .330, .034 }, { .290, .050 }, { .150, .056 }, { 0, .058 } }, 28, (k, w) => Lit(soil, .85 + .35 * Sculpt.Dice((int)(w * 9) + k * 31, 77)), (k, w) => 1 + .03 * Math.Sin(w * 6), .74);
            for (int k = 0; k < 17; k++) { double a = 2 * Math.PI * (k + .5) / 17; Orb(m, C(.352 * Math.Cos(a), .018, .262 * Math.Sin(a)), .036, .027, .030, v => Lit(C(.56, .53, .47), .85 + .20 * Sculpt.Dice(k, 78) + .1 * v), 8, 6); }
            string[] what = { "own_ob_23", "own_ob_13", "own_ob_03", "own_ob_23", "own_ob_13", "own_ob_03", "own_ob_13", "own_ob_23" }; int at = 0; foreach (var (x, z) in new[] { (-.215, -.085), (-.070, -.120), (.080, -.115), (.215, -.070), (-.150, .055), (0.0, .060), (.145, .065), (-.005, -.030) }) { Toy(m, what[at], C(x, .050, z), 1.28, at * 1.3); at++; } Toy(m, "lv_can", C(.300, .006, .300), 1.15, -.8);
        }
        static void Toytube(Sculpt m)
        {
            Toylawn(m, 12); var head = C(0, .560, 0); for (int k = 0; k < 3; k++) { double a = k * 2.0944 + .5; m.Stick(new[] { head, C(.245 * Math.Cos(a), .004, .245 * Math.Sin(a)) }, new[] { .017, .013 }, HEARTWOOD, t => 1, 7); var mid = C(.128 * Math.Cos(a), .265, .128 * Math.Sin(a)); double b = a + 2.0944; m.Stick(new[] { mid, C(.128 * Math.Cos(b), .265, .128 * Math.Sin(b)) }, Even(2, .0060), GOLDEN, t => 1, 5); } Orb(m, C(0, .575, 0), .036, .030, .036, v => GOLDEN, 12, 8);
            Toy(m, "or_tel", C(0, .600, 0), 2.35, .95, -.20); Toy(m, "own_trv_pack", C(-.300, .005, .200), .95, -.5); var pole = C(-.255, 0, -.240); m.Stick(new[] { pole, C(-.255, .900, -.240) }, Even(2, .0090), HEARTWOOD, t => 1, 6); Plate(m, 6, 3, (s, t) => C(-.247 + .210 * s, .885 - .135 * t + .010 * Math.Sin(s * 5), -.240 + .022 * Math.Sin(s * 6)), (s, t) => .003, (s, t, e) => s < .5 ? Toyhex(0x2f9aa0) : Toyhex(0xfbe9c6));
        }
        static void Toystars(Sculpt m)
        {
            Toynight(m); var at = C(-.055, .400, .020); double[] a = C(.84, .60, .30), b = C(.60, .36, .16), c = C(.93, .78, .50); m.Stick(new[] { C(-.055, .030, .020), C(-.055, .200, .020) }, new[] { .024, .012 }, GOLDEN, t => 1, 8); Posed(m, at, C(.34, 1, .22), null, q =>
            {
                Orb(q, C(0, 0, 0), .205, .190, .205, v => { double k = Math.Sin(v * 11); return k > .35 ? c : k < -.45 ? b : a; }, 26, 22);
                foreach (var (r0, r1, tone) in new[] { (.262, .322, C(.90, .74, .48)), (.330, .395, C(.66, .46, .25)) }) Turn(q, new[,] { { r0, -.004 }, { r1, -.004 }, { r1, .004 }, { r0, .004 }, { r0, -.004 } }, 44, (k, w) => tone);
            });
            Toystar(m, C(.270, .745, -.060), .088, .20); Toystar(m, C(-.360, .760, -.040), .066, -.25); Toystar(m, C(.385, .480, -.080), .048, .1);
            var pale = C(.96, .90, .70); var moon = new List<double[]>(); var wide = new List<double>(); for (int k = 0; k <= 12; k++) { double w = -2.05 + 4.1 * k / 12; moon.Add(C(.030 - .120 * Math.Cos(w), .860 + .120 * Math.Sin(w), 0)); wide.Add(.003 + .030 * Math.Pow(Math.Cos(w * .74), 1.2)); } m.Stick(moon, wide, pale, t => 1, 9);
        }
        static void Toyhorse(Sculpt m)
        {
            Toylawn(m, 15); foreach (double x in new[] { -.33, -.11, .11, .33 }) Beam(m, C(x, .130, -.300), C(.017, .150, .017), HONEYWOOD, 5, 2); foreach (double y in new[] { .110, .215 }) Beam(m, C(0, y, -.278), C(.375, .019, .010), HONEYWOOD, 7, 2);
            const double yaw = .85, S = .80; Toy(m, "own_brn_foal", C(-.020, .006, -.020), S, yaw); var neck = FOALHEAD; double cy = Math.Cos(yaw), sy = Math.Sin(yaw); Toy(m, "own_brn_foalhead", C(-.020 + (neck[0] * cy + neck[2] * sy) * S, .006 + neck[1] * S, -.020 + (-neck[0] * sy + neck[2] * cy) * S), S, yaw + .15, -.10); Toy(m, "rs_bsk_apples", C(.330, .050, .220), 1.05, .4); Toy(m, "hedgehog_apple", C(.140, .024, .340), 1.15, .4);
        }
        static void Toylog(Sculpt m)
        {
            Toyplanks(m, 5); double[] skin = C(.27, .100, .040), page = C(.90, .83, .66), ink = C(.20, .13, .09); Ornaments.Put(m, q =>
            {
                Beam(q, C(0, .014, 0), C(.395, .010, .272), skin, 3, 1, .5); foreach (int s in new[] { -1, 1 }) { Plate(q, 10, 2, (u, v) => C(s * (.006 + .368 * u), .044 + .030 * Math.Sin(Math.PI * Math.Pow(u, .55)) - .006 * u, -.250 + .500 * v), (u, v) => .010, (u, v, e) => e == 0 ? Lit(page, .86) : page); for (int k = 0; k < 6; k++) { double z = -.190 + .076 * k, r = s > 0 && k < 3 ? .17 : .30 - .05 * (k % 3); double[] On(double u) => C(s * (.006 + .368 * u), .0562 + .030 * Math.Sin(Math.PI * Math.Pow(u, .55)) - .006 * u, z); if (s < 0) q.Stick(new[] { On(.16), On(.35), On(.55), On(.55 + r) }, Even(4, .0044), ink, t => 1, 4); } }
                Beam(q, C(.030, .070, .245), C(.012, .004, .075), C(.70, .09, .07), 4, 1, .3);
            }, C(0, .006, .030), 1, -.30);
            var sea = C(.02, .30, .38); Ornaments.Put(m, q => { foreach (int k in new[] { 0, 1, 2 }) q.Stick(new[] { C(-.13, .078 + k * .002, -.055 + k * .060), C(-.06, .092, -.060 + k * .060), C(0, .078, -.055 + k * .060), C(.07, .092, -.060 + k * .060), C(.14, .078, -.055 + k * .060) }, new[] { .004, .010, .010, .010, .004 }, Mix(sea, C(.10, .55, .55), k * .4), t => 1, 6); }, C(.180, .006, .090), 1, -.30);
            Toy(m, "own_ferry_hull", C(.185, .092, .055), .205, 1.15); Toy(m, "own_ferry_sail", C(.185 + .392 * .205 * Math.Sin(1.15), .092, .055 + .392 * .205 * Math.Cos(1.15)), .205, 1.15 - .4); Toy(m, "own_stl_lamp", C(.060, .270, -.335), 3.0, .4); m.Stick(new[] { C(-.160, .012, .400), C(.020, .018, .425) }, new[] { .011, .011 }, Toyhex(0xe0a030), t => 1, 7); m.Stick(new[] { C(.020, .018, .425), C(.052, .019, .429) }, new[] { .011, .001 }, C(.80, .60, .38), t => 1, 7);
        }
        static void Toyrooms(Sculpt m)
        {
            Toylawn(m, 18); double[] wall = Toyhex(0xfaeccb), roof = Toyhex(0x2f9aa0), warm = C(1.0, .72, .24), frame = HONEYWOOD; Ornaments.Put(m, q =>
            {
                const double HX = .235, HZ = .185, H = .270; foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * HX, H / 2, 0), C(.014, H / 2, HZ), wall, 3, 1, .2); foreach (int e in new[] { -1, 1 }) Beam(q, C(s * HX, H / 2 + .004, e * HZ), C(.021, H / 2, .021), frame, 4, 2, .3); } Beam(q, C(0, H / 2, -HZ), C(HX, H / 2, .012), wall, 5, 1, .2); Beam(q, C(0, .012, 0), C(HX, .012, HZ), HEARTWOOD, 6, 2, .2);
                Beam(q, C(-.150, H / 2, HZ), C(.085, H / 2, .012), wall, 7, 1, .2); Beam(q, C(.165, H / 2, HZ), C(.070, H / 2, .012), wall, 8, 1, .2); Beam(q, C(.015, H - .030, HZ), C(.085, .030, .012), wall, 9, 1, .2); Beam(q, C(.015, .120, -.050), C(.220, .110, .006), warm, 9, 1, .1);      // the door stands open, and behind it there is light
                Posed(q, C(-.064, .012, HZ + .010), C(0, 1, 0), C(-.80, 0, .60), d => Beam(d, C(0, .108, .070), C(.008, .106, .070), C(.55, .110, .055), 11, 2, .3)); foreach (double x in new[] { -.155, .165 }) { Beam(q, C(x, .155, HZ + .014), C(.046, .050, .006), frame, 12, 1, .3); Beam(q, C(x, .155, HZ + .019), C(.036, .040, .004), warm, 13, 1, .1); Beam(q, C(x, .155, HZ + .024), C(.004, .040, .003), frame, 14, 1, .2); Beam(q, C(x, .092, HZ + .028), C(.048, .014, .016), C(.36, .17, .07), 15, 1, .3); for (int k = -1; k <= 1; k++) Orb(q, C(x + k * .030, .116, HZ + .030), .018, .016, .016, v => k == 0 ? C(.93, .85, .25) : C(.86, .17, .22), 8, 6); }
                for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 5; k++) { double f0 = k / 5.0, f1 = (k + 1) / 5.0, z0 = .250 * f0, z1 = .250 * f1 + .012, y0 = .465 - .215 * f0 + .012, y1 = .465 - .215 * f1; var dir = C(0, y1 - y0, s * (z1 - z0)); double len = Math.Sqrt(dir[1] * dir[1] + dir[2] * dir[2]) / 2; var up = C(0, (z1 - z0), s * (y0 - y1)); Posed(q, C(0, (y0 + y1) / 2, s * (z0 + z1) / 2), up, dir, g => Beam(g, C(0, 0, 0), C(.285, .009, len), Lit(roof, .92 + .07 * (k % 2) + .05 * k / 5), 20 + k, 1, .4)); }
                Beam(q, C(0, .476, 0), C(.290, .013, .013), Lit(roof, 1.25), 31, 1, .4); foreach (int s in new[] { -1, 1 }) Toygable(q, s * HX, H - .004, .452, HZ, s, wall); Beam(q, C(.130, .470, -.090), C(.030, .085, .030), C(.47, .155, .085), 33, 2, .3); Beam(q, C(.130, .560, -.090), C(.038, .012, .038), C(.66, .62, .55), 34, 1, .3); Beam(q, C(.015, .006, HZ + .060), C(.085, .008, .042), C(.55, .52, .46), 35, 1, .4);
            }, C(0, .004, -.030), 1.28, .42); foreach (var (x, y, r) in new[] { (.250, .800, .030), (.285, .865, .042), (.270, .945, .052) }) Orb(m, C(x, y, -.165), r, r * .9, r, v => Mix(C(.72, .79, .84), C(.97, .98, .98), .5 + .5 * v), 10, 8);
        }
        // the end of the house under the roof, closed on both sides
        static void Toygable(Sculpt m, double x, double low, double top, double hz, int side, double[] c) { foreach (int e in new[] { 1, -1 }) { double at = x + e * .012; var n = C(e, 0, 0); int f = m.Corner(C(at, low, -hz), n, c, 1); m.Corner(C(at, low, hz), n, c, 1); m.Corner(C(at, top, 0), n, c, 1); m.Face(f, f + 1, f + 2); } foreach (int s in new[] { -1, 1 }) { var n = C(0, hz, s * (top - low)); int f = m.Corner(C(x - .012, low, s * hz), n, c, .9); m.Corner(C(x + .012, low, s * hz), n, c, .9); m.Corner(C(x + .012, top, 0), n, c, .9); m.Corner(C(x - .012, top, 0), n, c, .9); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } { var n = C(0, -1, 0); int f = m.Corner(C(x - .012, low, -hz), n, c, .7); m.Corner(C(x + .012, low, -hz), n, c, .7); m.Corner(C(x + .012, low, hz), n, c, .7); m.Corner(C(x - .012, low, hz), n, c, .7); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } }
        // step U1242: a loaf with its pattern on a cloth, a rolling pin, a bowl of berries and a jug of milk
        static void Toybake(Sculpt m)
        {
            Toyplanks(m, 3); Toy(m, "own_bk_cloth", C(-.030, .006, -.020), 4.7); Toy(m, "own_bk_loaf_0", C(-.030, .014, -.020), 4.5, .1); double[] wood = C(.600, .330, .130), grip = C(.680, .160, .110);
            Ornaments.Put(m, q => { Enamelled(q, C(0, 0, 0), .0300, .0355, .0290, .0900, C(.95, .94, .89), .82); q.Stick(new[] { C(-.0240, .0830, 0), C(-.0320, .0885, 0), C(-.0390, .0915, 0) }, new[] { .0070, .0060, .0030 }, ENAMEL, t => 1, 8); var ear = new List<double[]>(); for (int k = 0; k <= 10; k++) { double a = -1.25 + 2.5 * k / 10; ear.Add(C(.0290 + .0145 * Math.Cos(a), .0520 + .0270 * Math.Sin(a), 0)); } q.Stick(ear, Even(11, .0044), COBALT, t => 1.2, 8); foreach (int s in new[] { -1, 1 }) Posy(q, C(.0200 * s, .0400, .0310), C(.55 * s, 0, .84), .0088, COBALT, BRASSY); }, C(.255, .004, -.275), 4.0, .35);
            Posed(m, C(.085, .040, .345), C(1, 0, -.22), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.225 }, { .018, -.222 }, { .021, -.165 }, { .013, -.145 }, { .013, -.145 }, { .038, -.138 }, { .040, 0 }, { .038, .138 }, { .013, .145 }, { .013, .145 }, { .021, .165 }, { .018, .222 }, { 0, .225 } }, 18, (k, w) => k is > 4 and < 8 ? Lit(wood, 1 + .08 * Math.Sin(w * 5)) : grip));
            Ornaments.Put(m, q => { Turn(q, new[,] { { 0, .006 }, { .050, .006 }, { .060, .016 }, { .088, .056 }, { .096, .084 }, { .090, .084 }, { .078, .056 }, { 0, .050 } }, 24, (k, w) => k < 5 ? k == 3 ? Toyhex(0xf4e6c8) : Toyhex(0x2f9aa0) : Toyhex(0xe9dcc0), C(0, 0, 0)); for (int k = 0; k < 15; k++) { double a = k * 2.39996, r = .068 * Math.Sqrt((k + .5) / 15); Orb(q, C(r * Math.Sin(a), .082 + .014 * (1 - r / .068), r * Math.Cos(a)), .0185, .0180, .0185, y => Mix(C(.600, .030, .040), C(.960, .290, .240), .5 * Ease(.5, 1, y)), 9, 6); } }, C(-.275, .003, .262), .84);
        }
        static void Toystyle(Sculpt m)
        {
            Toyplanks(m, 8); var rings = new[] { Toyhex(0xc8503c), Toyhex(0xf6e7c4), Toyhex(0x2f9aa0), Toyhex(0xf0b445) }; double[,] row = { { 0, .004 }, { .345, .004 }, { .350, .010 }, { .345, .016 }, { .270, .017 }, { .269, .017 }, { .190, .018 }, { .189, .018 }, { .100, .019 }, { .099, .019 }, { 0, .019 } }; Turn(m, row, 40, (k, w) => k < 5 ? rings[0] : k < 7 ? rings[1] : k < 9 ? rings[2] : rings[3], C(0, .003, .030));
            Ornaments.Put(m, q => Paintedchair(q, 1), C(-.110, .018, -.060), 2.25, .55); Toy(m, "own_hw_kitten", C(.165, .018, .175), 1.50, .25);
            void Tin(double x, double z, double[] c) { Turn(m, new[,] { { 0, .006 }, { .058, .006 }, { .062, .012 }, { .060, .098 }, { .064, .104 }, { .058, .104 }, { .054, .090 }, { 0, .090 } }, 20, (k, w) => k < 6 ? TINNED : c, C(x, 0, z)); Turn(m, new[,] { { .0622, .030 }, { .0632, .032 }, { .0628, .076 }, { .0614, .078 } }, 20, (k, w) => c, C(x, 0, z)); } Tin(.335, -.070, Toyhex(0x2f9aa0)); Tin(.265, -.210, Toyhex(0xe2513f)); m.Stick(new[] { C(.335, .085, -.070), C(.385, .215, -.110) }, new[] { .012, .008 }, HONEYWOOD, t => 1, 7);
        }
    }
}
