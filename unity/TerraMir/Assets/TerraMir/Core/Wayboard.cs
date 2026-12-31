// Step U1229: the board of the travellers beside the explorers' tent (Core/Camplife): the map of the archipelago under a small roof, painted as the land is now (Runtime/TentView), a pin in every land that has been
// opened and a thread from it to a pigeonhole with what the ship brought home from there. The lands lie on the map so that four have their holes on the left and four on the right, and no thread crosses another.
// Then the places in the camp and how one gets from one to another between the tent, the table and the telescope. All in the model's own frame: u to the right, w to the front, y from the ground.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Wayboard
    {
        public const string KIND = "explorer"; public const int LANDS = 8, ACROSS = 70, DOWN = 170;
        // the middle of its foot; the map: half its width, its lower and its upper edge, how far its face stands before the foot's middle; a pigeonhole: how high, how far its middle is from the board's, how far its floor goes back and forth
        public const double U = .680, W = -.345, HALF = .0988, LOW = .130, HIGH = .610, FACE = .0420, CELL = .120, CASE = .1655, BACK = .0130, FRONT = .0780, SIDE = .2235;
        public static readonly int[] FLAGS = { 0x4a8f8a, 0xf19e39, 0x6f95c8, 0x3f9e61, 0xce4b50, 0x27aeb5, 0x7fb3d6, 0xae458c, 0xf08f7c };      // as the lands' banners on the map of the sheet (Core/Glyphs)
        public static readonly string[] FINDS = { null, "Витая раковина", "Горный хрусталь", "Янтарь с мошкой", "Оленьи рога", "Синяя морфо", "Пустое гнездо", "Деревянный жираф", "Ветка коралла" };
        public static readonly string[] TELLS =
        {
            null, "Лежала на песке у самой воды. Приложишь к уху и слышишь прибой.", "Вырос в расщелине под снежной вершиной. На солнце играет, как лёд.", "Выкатился из-под корней старого дерева. Мошка внутри помнит совсем другой лес.",
            "Олени сбрасывают рога каждый год. Эти остались лежать на снежном склоне.", "Крылья нашли на тропе в джунглях. Синими их делает не краска, а свет.", "Птенцы выросли и улетели. Исследователи подождали, пока гнездо опустеет.",
            "Вырезан у костра по памяти: живой жираф подошёл к лагерю и долго смотрел на гостей.", "Отломилась в шторм, и волна вынесла её на белый песок атолла.",
        };
        public static bool West(int k) => k is 1 or 4 or 5 or 7;
        public static int Row(int k) => k < 1 ? 0 : (k - 1) / 2;      // from above: 1 and 2, 3 and 4, 5 and 6, 7 and 8
        // where a land's pin is on the map: to the right of the board's middle, and how high
        public static void Pin(int k, out double s, out double y) { s = (ArchipelagoMap.X(k) / ACROSS - .5) * 2 * HALF; y = HIGH - (HIGH - LOW) * ArchipelagoMap.Z(k) / DOWN; }
        // the middle of a pigeonhole's floor
        public static double[] Hole(int k) => new[] { U + (West(k) ? -CASE : CASE), LOW + CELL * (3 - Row(k)) + .0065, W + (BACK + FRONT) / 2 };

        // ---- the places: before the board on its left and on its right, on the box behind the telescope, on the log before the tent
        public const int LEFT = 0, RIGHT = 1, SCOPE = 2, LOG = 3, POSTS = 4; public const double STEP = .0740, SEAT = .1120;      // how high the box is, and the log
        public static readonly double[] EYE = { .620, .447, .252 };      // where one looks into the telescope (Core/Fittings)
        // the points one walks by: the four places first; the log's is before it, from there one sits down
        public static readonly double[][] POINT =
        {
            new[] { .415, -.075 }, new[] { .945, -.075 }, new[] { .620, .135 }, new[] { -.400, .975 },
            new[] { .680, -.075 }, new[] { .900, .120 }, new[] { .940, .780 }, new[] { .420, .950 }, new[] { -.080, .960 },
        };
        static readonly int[][] LINKS = { new[] { 0, 4 }, new[] { 4, 1 }, new[] { 4, 5 }, new[] { 1, 5 }, new[] { 2, 5 }, new[] { 5, 6 }, new[] { 6, 7 }, new[] { 7, 8 }, new[] { 8, 3 } };
        // from the ground beside the camp: in front, on the right, on the left; and the point one comes to first
        public static readonly double[][] GATE = { new[] { .420, 1.200 }, new[] { 1.200, .450 }, new[] { -1.200, .900 } }; public static readonly int[] FIRST = { 7, 5, 3 };
        public static readonly double[] SITS = { -.400, .868 };      // the middle of the log
        // the way from one point to another, without the first
        public static List<int> Path(int from, int to)
        {
            var back = new int[POINT.Length]; var far = new double[POINT.Length]; for (int k = 0; k < far.Length; k++) { far[k] = 1e9; back[k] = -1; } far[to] = 0; for (int n = 0; n < POINT.Length; n++) foreach (var q in LINKS) for (int e = 0; e < 2; e++) { int a = q[e], b = q[1 - e]; double d = far[a] + TerraMath.JsHypot(POINT[a][0] - POINT[b][0], POINT[a][1] - POINT[b][1]); if (d < far[b] - 1e-9) { far[b] = d; back[b] = a; } }
            var way = new List<int>(); for (int k = from; k != to && back[k] >= 0; k = back[k]) way.Add(back[k]); return way;
        }
        // which way one looks at a place: at the map beside one, through the telescope, from the tent
        public static double Facing(int post) => post == LEFT ? 1.95 : post == RIGHT ? -1.95 : 0;
        // how high the ground is: the box behind the telescope
        public const double BOXU = .620, BOXW = .118, BOXX = .098, BOXZ = .078;
        public static double Lift(double u, double w) { double over = Math.Max(Math.Abs(u - BOXU) - BOXX, Math.Abs(w - BOXW) - BOXZ); return over <= 0 ? STEP : over > .055 ? 0 : STEP * (1 - over / .055); }
    }

    public static partial class Herds
    {
        static readonly double[] BOARDWOOD = { .300, .155, .062 };
        static double[] Bannered(int k) => Evening.Lin(Wayboard.FLAGS[k]);

        // what always stands there: the board with its roof and its holes, the box behind the telescope, the log
        internal static void Travelboard(Sculpt m)
        {
            Posed(m, C(Wayboard.U, 0, Wayboard.W), C(0, 1, 0), C(0, 0, 1), Boardhouse); Crate(m, C(Wayboard.BOXU, 0, Wayboard.BOXW), .088, .0330, .068, .04, 12291, false); foreach (int s in new[] { -1, 1 }) Beam(m, C(Wayboard.BOXU + .003, .0690, Wayboard.BOXW + s * .034), C(.096, .0050, .0325), HONEYWOOD, 12293 + s, 2, .3);
            var a = C(Wayboard.SITS[0] - .165, .0560, Wayboard.SITS[1] - .012); var b = C(Wayboard.SITS[0] + .160, .0560, Wayboard.SITS[1] + .010); Ornaments.Log(m, a, b, .0560, 12295);
        }
        static void Boardhouse(Sculpt m)
        {
            const double L = Wayboard.LOW, H = Wayboard.HIGH, S = Wayboard.SIDE, HALF = Wayboard.HALF, B = Wayboard.BACK, F = Wayboard.FRONT; double mid = (B + F) / 2, deep = (F - B) / 2; var trim = Lit(LAGOON, 1.1);
            // the posts, which are the walls of the holes too, on their feet; the boards behind
            foreach (int s in new[] { -1, 1 })
            {
                Beam(m, C(s * (S + .009), (H + .060) / 2 - .010, mid), C(.0100, (H + .060) / 2 + .010, deep + .004), OAKEN, 12301 + s, 1, .25); Beam(m, C(s * (S + .009), .0160, mid), C(.0165, .0180, .108), OAKEN, 12304 + s, 2, .3);
                foreach (int e in new[] { -1, 1 }) Slat(m, C(s * (S + .009), .0300, mid + e * .092), C(s * (S + .009), .1080, mid + e * (deep - .004)), C(1, 0, 0), .0085, .0075, OAKEN, 12307 + s + 3 * e);
                Beam(m, C(s * (HALF + .0100), (L + H) / 2, mid), C(.0055, (H - L) / 2, deep), trim, 12313 + s, 1, .25);                         // between the holes and the map
                for (int k = 0; k <= 4; k++) Beam(m, C(s * Wayboard.CASE, L + k * Wayboard.CELL, mid + (k == 0 ? .004 : 0)), C(.0575, .0052, deep + (k == 0 ? .008 : 0)), HONEYWOOD, 12316 + s + 3 * k, 1, .3);
            }
            for (int k = 0; k < 9; k++) Beam(m, C(-S + 2 * S * (k + .5) / 9, (L + H) / 2 + .012, B - .0065), C(S / 9 - .0008, (H - L) / 2 + .030, .0062), k is > 1 and < 7 ? PINEWOOD : Lit(LAGOON, .62 + .10 * Sculpt.Dice(k, 12331)), 12331 + k, 1, .2);
            // what the map is on, its frame, a shelf-rail under all of it
            Beam(m, C(0, (L + H) / 2, (B + Wayboard.FACE) / 2 - .0012), C(HALF + .004, (H - L) / 2 + .0040, (Wayboard.FACE - B) / 2 - .0012), SIGNCREAM, 12341, 1, .1); foreach (int e in new[] { -1, 1 }) Beam(m, C(0, e < 0 ? L - .0050 : H + .0050, Wayboard.FACE - .010), C(HALF + .0045, .0060, .0150), LEAFGOLD, 12343 + e, 1, .3);
            Beam(m, C(0, L - .0200, mid + .006), C(S + .018, .0095, deep + .004), OAKEN, 12346, 2, .3);
            // a plate in the colour of its land under each hole
            for (int k = 1; k <= Wayboard.LANDS; k++) { var o = Wayboard.Hole(k); double x = o[0] - Wayboard.U, y = o[1] - .0065; Tooth(m, C(x, y, F + (Wayboard.Row(k) == 3 ? .0125 : .0008)), .0190, .0046, .0014, Bannered(k)); }
            // the roof: two slopes of three boards each over a beam, its ridge with a knob at either end
            double[] ridge = C(0, H + .138, mid); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double t0 = k * .335, y = ridge[1] - .008 - .078 * (t0 + .19), z = ridge[2] + e * .118 * (t0 + .19); Posed(m, C(0, y, z), Sculpt.Unit(C(0, .118, e * .078)), C(0, -.078, e * .118), q => Beam(q, C(0, .0010 * (3 - k), 0), C(S + .052 + .004 * k, .0055, .0300), Lit(CORALINK, .84 + .10 * Sculpt.Dice(k, 12351 + e)), 12351 + k + 4 * e, 2, .35)); }
            Beam(m, C(ridge[0], ridge[1] - .001, ridge[2]), C(S + .062, .0095, .0095), OAKEN, 12361, 1, .3); foreach (int s in new[] { -1, 1 }) { Orb(m, C(s * (S + .066), ridge[1] - .001, ridge[2]), .0135, .0135, .0135, y => LEAFGOLD, 9, 6); foreach (int e in new[] { -1, 1 }) Slat(m, C(s * (S + .009), H + .046, ridge[2] + e * .083), C(s * (S + .009), ridge[1] - .018, ridge[2]), C(1, 0, 0), .0095, .0085, OAKEN, 12363 + s + 3 * e); }
            foreach (int e in new[] { -1, 1 }) Beam(m, C(0, H + .048, mid + e * .036), C(S + .020, .0085, .0085), OAKEN, 12371 + e, 1, .3);
            // on the right post an arm of iron with a lantern: in the evening it shines on the map (Core/WatchLamps)
            { double x = S + .0190, tx = S + .0520, y = H - .0060, tz = F + .0520; m.Stick(new[] { C(x, y - .0420, F - .0140), C(x + .0060, y - .0060, F + .0040), C(tx - .0100, y + .0030, tz - .0160), C(tx, y, tz), C(tx + .0030, y + .0050, tz + .0070) }, new[] { .0036, .0034, .0032, .0030, .0020 }, WROUGHT, t => 1.4, 6); Tooth(m, C(x, y - .0420, F - .0140), .0030, .0150, .0080, WROUGHT); Ornaments.Put(m, WatchLamp, C(tx, y, tz), 1.30, .35); }
            // home has its pin always
            Wayboard.Pin(0, out double hs, out double hy); Pinhead(m, hs, hy, Bannered(0), 1.35);
        }
        static void Pinhead(Sculpt m, double s, double y, double[] c, double size) { double z = Wayboard.FACE; m.Stick(new[] { C(s, y, z - .0010), C(s, y - .0006, z + .0075) }, Even(2, .0009), TINNED, t => 1, 5); Orb(m, C(s, y - .0008, z + .0085), .0046 * size, .0046 * size, .0036 * size, v => c, 9, 6); }
        // the pin of a land and the thread to its hole, in the board's frame
        static void Pinned(Sculpt m, int k)
        {
            Wayboard.Pin(k, out double s, out double y); Pinhead(m, s, y, Bannered(k), 1); int e = Wayboard.West(k) ? -1 : 1; var o = Wayboard.Hole(k); var a = C(s, y - .0008, Wayboard.FACE + .0060); var b = C(e * (Wayboard.HALF + .0100), o[1] + .066, Wayboard.FRONT + .0022); var way = new double[5][]; for (int n = 0; n < 5; n++) { double t = n / 4.0; way[n] = C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t - .010 * 4 * t * (1 - t), a[2] + (b[2] - a[2]) * t + .006 * Math.Sin(Math.PI * t)); }
            m.Stick(way, Even(5, .0011), C(.560, .040, .030), t => 1, 5); Orb(m, C(b[0], b[1], b[2]), .0032, .0032, .0026, v => LEAFGOLD, 8, 5);
        }

        // ---- what they brought home: each stands on y 0, about its middle, and fits into its hole
        static void Fitin(Sculpt m, Action<Sculpt> draw, double turn, double wide, double high, double deep)
        {
            var t = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); Ornaments.Put(t, draw, C(0, 0, 0), 1, turn); double[] lo = C(9, 9, 9), hi = C(-9, -9, -9); for (int k = 0; k < t.Pos.Count; k++) { lo[k % 3] = Math.Min(lo[k % 3], t.Pos[k]); hi[k % 3] = Math.Max(hi[k % 3], t.Pos[k]); }
            double size = Math.Min(wide / (hi[0] - lo[0]), Math.Min(high / (hi[1] - lo[1]), deep / (hi[2] - lo[2]))); Ornaments.Put(m, draw, C(-size * (lo[0] + hi[0]) / 2, -size * lo[1], -size * (lo[2] + hi[2]) / 2), size, turn);
        }
        static void Brought(Sculpt m, int k)
        {
            switch (k)
            {
                case 1: Fitin(m, CoiledShell, .5, .080, .086, .060); break;
                case 2: Druse(m); break;
                case 3: Fitin(m, Amber, 0, .066, .062, .056); break;
                case 4: Fitin(m, DeerAntlers, 0, .096, .092, .060); break;
                case 5: Butterflybox(m); break;
                case 6: Fitin(m, EmptyNest, .3, .092, .060, .062); break;
                case 7: Toygiraffe(m); break;
                default: Turn(m, new[,] { { 0, 0 }, { .0260, 0 }, { .0250, .0050 }, { .0170, .0110 }, { .0080, .0130 }, { 0, .0130 } }, 12, (n, w) => Lit(C(.70, .60, .46), .9 + .15 * Math.Sin(w * 3))); Fitin2(m, q => Staghorn(q, C(0, 0, 0), 1, C(.880, .215, .175), 7, 12381), C(0, .0080, 0), .084, .076, .058); break;
            }
        }
        static void Fitin2(Sculpt m, Action<Sculpt> draw, double[] at, double wide, double high, double deep) => Ornaments.Put(m, q => Fitin(q, draw, 0, wide, high, deep), at, 1);
        // clear crystals with six sides on a grey stone
        static void Druse(Sculpt m)
        {
            Orb(m, C(0, .0070, 0), .0380, .0125, .0250, y => Lit(C(.300, .285, .275), .9 + .25 * y), 11, 6); int n = 0; foreach (var (x, z, lx, lz, r, h) in new[] { (.000, -.003, .02, -.05, .0100, .0740), (-.016, .002, -.34, .05, .0085, .0560), (.017, .001, .36, -.02, .0088, .0600), (-.005, .012, -.10, .42, .0068, .0400), (.011, .013, .22, .46, .0060, .0340), (-.027, .004, -.72, .12, .0055, .0340), (.029, .003, .78, .16, .0055, .0320) })
            {
                n++; Posed(m, C(x, .0060, z), C(lx, 1, lz), C(0, 0, 1), q =>
                {
                    for (int s = 0; s < 6; s++)
                    {
                        double a0 = Math.PI * s / 3 + n, a1 = a0 + Math.PI / 3, am = (a0 + a1) / 2, top = h * (.72 + .06 * Sculpt.Dice(s, n)); var g = C(Math.Cos(am), 0, Math.Sin(am)); var up = Sculpt.Unit(C(Math.Cos(am), .75, Math.Sin(am))); var c = Mix(C(.560, .760, .900), C(.930, .970, 1), Sculpt.Dice(s, n + 9)); int f = q.Count, t = q.Tri.Count;
                        double[] P(double a, double y, double w) => C(Math.Cos(a) * r * w, y, Math.Sin(a) * r * w); q.Corner(P(a0, 0, .92), g, c, .62); q.Corner(P(a1, 0, .92), g, c, .62); q.Corner(P(a1, h * .74, 1), g, c, 1); q.Corner(P(a0, h * .74, 1), g, c, 1); q.Lay(f, f + 1, f + 2); q.Lay(f, f + 2, f + 3); q.Corner(P(a0, h * .74, 1), up, c, 1.05); q.Corner(P(a1, h * .74, 1), up, c, 1.05); q.Corner(C(0, h, 0), up, c, 1.15); q.Lay(f + 4, f + 5, f + 6); q.Settle(t);
                    }
                });
            }
        }
        // the blue butterfly behind the rim of a small box
        static void Butterflybox(Sculpt m) => Posed(m, C(0, .0440, -.004), C(0, .970, .240), C(0, -.240, .970), q =>
        {
            Tooth(q, C(0, 0, -.0060), .0440, .0400, .0040, HONEYWOOD); Tooth(q, C(0, 0, -.0010), .0400, .0360, .0016, SIGNCREAM); foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * .0440, 0, 0), C(.0040, .0440, .0090), DARKWOOD, 12391 + s, 1, .3); Beam(q, C(0, s * .0400, 0), C(.0400, .0040, .0090), DARKWOOD, 12394 + s, 1, .3); }
            Fitin2(q, w => Posed(w, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), v => { MorphoRight(v); MorphoLeft(v); MorphoBody(v); }), C(0, -.0280, .0060), .070, .058, .012);
        });
        // a giraffe carved of light wood, with burnt spots
        static void Toygiraffe(Sculpt m)
        {
            double[] wood = C(.720, .400, .130), burnt = C(.250, .095, .030); Beam(m, C(0, .0035, 0), C(.0330, .0035, .0180), OAKEN, 12397, 1, .3); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(s * .0150, .0060, e * .0070), C(s * .0140, .0260, e * .0062), C(s * .0120, .0420, e * .0050) }, new[] { .0032, .0028, .0046 }, wood, t => .8 + .2 * t, 7);
            m.Stick(new[] { C(-.0200, .0400, 0), C(-.0150, .0450, 0), C(.0040, .0480, 0), C(.0150, .0500, 0), C(.0190, .0520, 0) }, new[] { .0050, .0098, .0105, .0095, .0050 }, wood, t => 1, 10); m.Stick(new[] { C(.0110, .0500, 0), C(.0190, .0660, 0), C(.0240, .0840, 0), C(.0260, .0910, 0) }, new[] { .0078, .0052, .0040, .0042 }, wood, t => 1.04, 9);
            Orb(m, C(.0310, .0900, 0), .0095, .0050, .0045, y => Lit(wood, 1.05), 10, 7); m.Stick(new[] { C(-.0200, .0440, 0), C(-.0245, .0360, 0), C(-.0245, .0280, 0) }, new[] { .0018, .0014, .0026 }, burnt, t => 1, 5); foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(.0260, .0930, s * .0022), C(.0250, .1000, s * .0028) }, Even(2, .0012), burnt, t => 1, 5); Orb(m, C(.0230, .0930, s * .0060), .0025, .0018, .0040, y => wood, 7, 5); Orb(m, C(.0340, .0915, s * .0040), .0011, .0011, .0008, y => SOOTY, 6, 4); }
            for (int k = 0; k < 9; k++) foreach (int s in new[] { -1, 1 }) { double x = -.0140 + .0052 * (k % 6) + .002 * Sculpt.Dice(k, 5), y = k < 6 ? .0440 + .0055 * (k % 2) + .0004 * k : .0600 + .0095 * (k - 6), w = k < 6 ? .0092 : .0046 - .0003 * (k - 6); if (k >= 6) x = .0165 + .0028 * (k - 6); Orb(m, C(x, y, s * w), .0023, .0024, .0012, v => burnt, 7, 4); }
        }

        // ---- what they have in their hands
        // a pointer with a brass tip: its grip at the origin, its tip .20 along z
        static void Pointer(Sculpt m) { m.Stick(new[] { C(0, 0, -.0500), C(0, 0, .0300), C(0, 0, .1960) }, new[] { .0046, .0042, .0026 }, HONEYWOOD, t => .9 + .15 * t, 7); m.Stick(new[] { C(0, 0, .1900), C(0, 0, .2000) }, new[] { .0034, .0020 }, LEAFGOLD, t => 1.1, 7); Orb(m, C(0, 0, -.0500), .0068, .0068, .0068, y => CORALINK, 8, 6); }
        // the traveller's diary lies open, seen from above, its lower edge towards -z; the pencil stands on its point
        static void Travelog(Sculpt m)
        {
            Tooth(m, C(0, -.0022, 0), .0500, .0016, .0340, LEATHER); foreach (int s in new[] { -1, 1 }) { Plate(m, 4, 2, (u, v) => C(s * (.0020 + .0455 * u), .0028 + .0046 * Math.Sin(Math.PI * Math.Min(1, .12 + u * .9)), (v - .5) * -.0620 * s), (u, v) => .0014, (u, v, up) => SIGNCREAM); for (int k = 0; k < 5; k++) { double y = .0092; m.Stick(new[] { C(s * .0100, y - .0010, .0220 - .0095 * k), C(s * .0240, y, .0220 - .0095 * k), C(s * (.0300 + .0080 * Sculpt.Dice(k, 7 + s)), y - .0004, .0220 - .0095 * k) }, Even(3, .0007), C(.060, .070, .120), t => 1, 4); } }
            Tooth(m, C(.0030, .0060, -.0390), .0022, .0008, .0070, CORALINK);
        }
        static void Pencil(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, .0060, 0), C(0, .0062, 0), C(0, .0430, 0) }, new[] { .0006, .0026, .0030, .0030 }, LAGOON, t => t < .13 ? 1.6 : 1.1, 6);
        // the little ship on the map that shows how far an expedition is
        static void Mapship(Sculpt m) { m.Stick(new[] { C(-.0085, .0020, 0), C(-.0040, -.0010, 0), C(.0040, -.0010, 0), C(.0085, .0020, 0) }, new[] { .0008, .0030, .0030, .0008 }, C(.430, .175, .060), t => 1, 7); m.Stick(new[] { C(0, 0, 0), C(0, .0140, 0) }, Even(2, .0007), OAKEN, t => 1, 5); Plate(m, 2, 2, (u, v) => C(.0008 + .0072 * u * (1 - v * .85), .0030 + .0095 * v, .0010 * Math.Sin(Math.PI * u)), (u, v) => .0005, (u, v, up) => SIGNCREAM); }
        static void Mapdot(Sculpt m) => Orb(m, C(0, 0, 0), .0017, .0017, .0012, y => SIGNCREAM, 7, 4);
    }
}
