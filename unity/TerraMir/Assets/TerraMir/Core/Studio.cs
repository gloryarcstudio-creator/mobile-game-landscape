// Step U1029: the painter's corner and the greenhouse. The easel was seven bars and an empty board, the greenhouse had green balls with red ones stuck to them. Now the easel is made of planed wood with a canvas on
// its stretcher, brushes on the shelf, an open box of paints and a jar of water, and the painter has a real brush and palette; in the greenhouse tomatoes grow up their stakes on one side, lettuces and seedlings in
// little pots on the other, and two lanterns hang from the ridge. In the models' own space, y up, the painter at +z. The pictures on the canvas are Core/Canvases', drawn by Runtime/CanvasView.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double CANVAS_Y = .52, CANVAS_Z = .055, CANVAS_LEAN = .12, CANVAS_THICK = .0075, LANTERN_X = .200, LANTERN_Y = .560, LANTERN = .62;      // the middle of the canvas and how it leans (Runtime/StudioView.CanvasAt); the two lanterns of the greenhouse, over its beds
        static readonly double[][] PIGMENTS = { new[] { .700, .055, .030 }, new[] { .900, .560, .050 }, new[] { .050, .190, .520 }, new[] { .120, .360, .080 }, new[] { .880, .850, .760 }, new[] { .820, .260, .060 }, new[] { .300, .075, .280 }, new[] { .030, .340, .330 } };
        static readonly double[] PRIMED = { .860, .810, .690 }, FERRULE = { .620, .500, .260 }, HOGHAIR = { .420, .235, .090 }, EARTHEN = { .560, .215, .095 }, STALK = { .170, .310, .060 }, FOLIAGE = { .090, .330, .050 }, SALAD = { .330, .600, .100 }, BRONZED = { .300, .110, .130 };

        // a bar from a to b, wide across and deep towards the front
        static void Batten(Sculpt m, double[] a, double[] b, double wide, double deep, double[] c, int seed) { var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); Posed(m, C((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2), d, C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(wide, l / 2, deep), c, seed)); }

        // ---- the easel
        // shown: with a picture on it, for the catalogue; on the island CanvasView draws what is painted
        internal static void EaselTrim(Sculpt m, bool shown)
        {
            foreach (int s in new[] { -1, 1 }) Batten(m, C(s * .1650, 0, .0900), C(s * .0520, .8050, .0080), .0110, .0090, HONEYWOOD, 201 + s); Batten(m, C(0, 0, -.2620), C(0, .7700, .0180), .0110, .0090, HONEYWOOD, 204); Batten(m, C(0, .3000, .0500), C(0, .8250, -.0010), .0125, .0085, HONEYWOOD, 205);
            Beam(m, C(0, .1700, .0730), C(.1340, .0100, .0070), HONEYWOOD, 206); Batten(m, C(0, .1700, .0660), C(0, .2300, -.1700), .0070, .0055, HONEYWOOD, 207); Beam(m, C(0, .3560, .0780), C(.1760, .0070, .0320), HONEYWOOD, 208); Beam(m, C(0, .3660, .1090), C(.1760, .0080, .0035), HONEYWOOD, 209);
            foreach (int s in new[] { -1, 1 }) foreach (double y in new[] { .1700, .3480 }) { double x = s * (.1650 - .1130 * y / .8050), z = .0900 - .0820 * y / .8050 + .0100; Orb(m, C(x, y, z), .0060, .0060, .0040, k => FERRULE, 8, 5); }      // the screws
            // the canvas on its stretcher, the clamp above it
            Posed(m, C(0, CANVAS_Y, CANVAS_Z), C(0, Math.Cos(CANVAS_LEAN), -Math.Sin(CANVAS_LEAN)), C(0, 0, 1), q =>
            {
                Beam(q, C(0, 0, .0010), C(.1800, .1500, CANVAS_THICK - .0010), PRIMED, 211, 1, .5); foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * .1660, 0, -.0080), C(.0120, .1460, .0040), PINEWOOD, 212 + s); Beam(q, C(0, s * .1360, -.0080), C(.1540, .0120, .0040), PINEWOOD, 215 + s); }
                if (shown) { const int N = 44, H = 36; int from = q.Count; for (int j = 0; j <= H; j++) for (int i = 0; i <= N; i++) { var c = Canvases.At(Canvases.LIGHTHOUSE, (double)i / N, (double)j / H); q.Corner(C(-.1720 + .3440 * i / N, -.1430 + .2860 * j / H, CANVAS_THICK + .0010), C(0, 0, 1), c); } for (int j = 0; j < H; j++) for (int i = 0; i < N; i++) { int a = from + j * (N + 1) + i; q.Face(a, a + 1, a + N + 2); q.Face(a, a + N + 2, a + N + 1); } }
            });
            Beam(m, C(0, .6800, .0330), C(.0260, .0100, .0170), HONEYWOOD, 218); m.Stick(new[] { C(0, .7020, .0060), C(0, .7020, .0300) }, Even(2, .0040), FERRULE, t => 1, 8); Beam(m, C(0, .7020, .0320), C(.0150, .0045, .0025), FERRULE, 219, 1);
            // on the shelf: two brushes, a tube of paint, a rag over the cross-bar
            Posed(m, C(-.1500, .3665, .0890), C(0, 1, 0), C(1, 0, .10), q => Paintbrush(q, PIGMENTS[2])); Posed(m, C(.0100, .3665, .0980), C(0, 1, 0), C(1, 0, -.12), q => Paintbrush(q, PIGMENTS[1])); Tube455(m, C(-.0560, .3690, .0760), .5, PIGMENTS[5]);
            Plate(m, 8, 10, (s, t) => { double x = .0420 + .0560 * s, w = t - .42, over = Math.Abs(w) < .06 ? 0 : 1; return C(x + .0040 * Math.Sin(t * 7), .1835 - .1500 * Math.Max(0, Math.Abs(w) - .03) + .0030 * Math.Sin(s * 9), .0730 + .0120 * Math.Tanh(w * 14) + .0050 * Math.Sin(s * 12 + 1) * over * (w > 0 ? 1 : -1)); }, (s, t) => .0012, (s, t, up) => { double d = Sculpt.Dice(Math.Floor(s * 5), Math.Floor(t * 7) + 3); return d > .80 ? Mix(PIGMENTS[(int)(d * 97) % 8], WASHED, .35) : Lit(WASHED, .90 + .10 * Math.Sin(s * 12)); });
            // the box of paints, open, and a jar of water
            Posed(m, C(.2150, 0, .1450), C(0, 1, 0), C(-.30, 0, 1), q =>
            {
                Beam(q, C(0, .0060, 0), C(.0740, .0060, .0480), DARKWOOD, 221); foreach (int s in new[] { -1, 1 }) { Beam(q, C(s * .0710, .0230, 0), C(.0030, .0190, .0480), HONEYWOOD, 222 + s); Beam(q, C(0, .0230, s * .0450), C(.0740, .0190, .0030), HONEYWOOD, 225 + s); }
                Posed(q, C(0, .0420, -.0480), C(0, 1, -.28), C(0, 0, 1), l => { Beam(l, C(0, .0460, 0), C(.0740, .0460, .0030), HONEYWOOD, 228); for (int k = 0; k < 6; k++) Orb(l, C(-.0500 + .0200 * k, .0500 + .0130 * (k % 2), .0035), .0075, .0070, .0022, y => PIGMENTS[(k * 3 + 1) % 8], 9, 5); });
                for (int k = 0; k < 7; k++) Tube455(q, C(-.0560 + .0185 * k, .0250 + .0020 * (k % 3), -.0060 + .0080 * (k % 2)), 1.5708 + .10 * (k % 3 - 1), PIGMENTS[k % 8]);
            });
            Posed(m, C(.3150, 0, .0700), C(0, 1, 0), C(1, 0, .4), q =>
            {
                Turn(q, new[,] { { 0, .0020 }, { .0220, .0020 }, { .0250, .0080 }, { .0250, .0480 }, { .0215, .0560 }, { .0230, .0640 }, { .0200, .0640 }, { .0190, .0560 }, { 0, .0520 } }, 14, (k, w) => k > 6 ? C(.120, .300, .340) : Lit(C(.420, .620, .640), .85 + .35 * Math.Max(0, Math.Cos(w - .8))));
                for (int k = 0; k < 3; k++) Posed(q, C(.0060 * (k - 1), .1500 + .0100 * k, .0040 * (k % 2)), C(.2 * (k - 1), .1, 1), C(.22 * (k - 1), 1, .10 * (k % 2)), b => Posed(b, C(0, 0, -.1300), C(0, 1, 0), C(0, 0, 1), e => Paintbrush(e, PIGMENTS[(k * 2 + 3) % 8])));
            });
        }
        // a tube of oil paint lying there, turned about y: lead with a painted band and a black cap
        static void Tube455(Sculpt m, double[] at, double turn, double[] c) => Posed(m, at, C(0, 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q =>
        {
            Plate(q, 6, 5, (s, t) => C((2 * s - 1) * .0078, 0, -.0230 + .0400 * t), (s, t) => .0010 + .0062 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(2 * s - 1, 2))) * Math.Min(1, .15 + t * 1.5), (s, t, up) => t > .30 && t < .85 ? c : Lit(TINNED, 1.35)); m.Stick(new[] { C(0, 0, .0160), C(0, 0, .0260) }, new[] { .0046, .0040 }, C(.040, .038, .040), t => 1.4, 8);
        });

        // the painter's brush in the page's space: from its end at 0 along z to the tip at .172; its tip in the paint it was dipped in
        internal static void Paintbrush(Sculpt m) => Paintbrush(m, PIGMENTS[5]);
        static void Paintbrush(Sculpt m, double[] c)
        {
            m.Stick(new[] { C(0, 0, 0), C(0, 0, .0200), C(0, 0, .0700), C(0, 0, .1150), C(0, 0, .1260) }, new[] { .0022, .0034, .0050, .0036, .0036 }, C(.600, .190, .050), t => t < .12 ? .5 : .95 + .2 * t, 8); m.Stick(new[] { C(0, 0, .1240), C(0, 0, .1420) }, new[] { .0044, .0050 }, FERRULE, t => 1 + .3 * Math.Sin(t * 9), 9);
            m.Stick(new[] { C(0, 0, .1410), C(0, 0, .1520), C(0, 0, .1580) }, new[] { .0050, .0066, .0062 }, HOGHAIR, t => 1, 9); m.Stick(new[] { C(0, 0, .1570), C(0, 0, .1640), C(0, -.0012, .1720) }, new[] { .0064, .0050, .0008 }, c, t => 1.05, 9);
        }
        // the palette: a board like a kidney with a hole for the thumb, the paints along its rim and a mixed one in the middle
        internal static void Paintpalette(Sculpt m)
        {
            Turn(m, new[,] { { 0, -.0030 }, { .0560, -.0030 }, { .0590, 0 }, { .0560, .0030 }, { 0, .0036 } }, 30, (k, w) => Lit(C(.640, .400, .170), k > 2 ? 1.08 : .8), (k, w) => k == 0 ? 1 : 1 - .30 * Math.Exp(-Math.Pow(Math.Atan2(Math.Sin(w - 5.3), Math.Cos(w - 5.3)) / .42, 2)), .80); Orb(m, C(.0230, .0030, -.0190), .0080, .0014, .0070, y => C(.120, .062, .028), 12, 5);
            for (int k = 0; k < 7; k++) { double w = .30 + k * .62, r = .0400; Orb(m, C(r * Math.Cos(w), .0042, r * Math.Sin(w) * .78), .0088 - .0008 * (k % 3), .0044 + .0010 * (k % 2), .0080, y => Lit(PIGMENTS[k], .9 + .22 * y), 10, 6); } Orb(m, C(-.0060, .0036, -.0020), .0150, .0018, .0100, y => Mix(PIGMENTS[2], PIGMENTS[4], .55), 12, 5); Orb(m, C(.0050, .0040, .0030), .0080, .0018, .0060, y => Mix(PIGMENTS[1], PIGMENTS[4], .40), 10, 5);
        }
        // the watering can in the page's space: round its middle, the rose of its spout at z .125
        internal static void GardenCan(Sculpt m)
        {
            double[] tin = C(.070, .330, .310); Turn(m, new[,] { { 0, -.0400 }, { .0440, -.0400 }, { .0470, -.0370 }, { .0440, -.0330 }, { .0425, -.0300 }, { .0420, .0200 }, { .0440, .0230 }, { .0440, .0270 }, { .0410, .0290 }, { .0330, .0370 }, { .0340, .0410 }, { .0300, .0410 }, { .0290, .0360 }, { 0, .0330 } }, 20, (k, w) => k > 11 ? C(.020, .060, .060) : Lit(k == 6 || k == 7 || k == 2 ? BUTTERCUP : tin, .88 + .30 * Math.Max(0, Math.Cos(w - .9))));
            m.Stick(new[] { C(0, -.0220, .0360), C(0, -.0080, .0640), C(0, .0280, .0960), C(0, .0480, .1140) }, new[] { .0120, .0088, .0068, .0062 }, tin, t => .95 + .1 * t, 10); m.Stick(new[] { C(0, .0180, .0380), C(0, .0320, .0960) }, Even(2, .0028), tin, t => .8, 6);
            Posed(m, C(0, .0470, .1130), C(0, .62, .78), C(0, 1, 0), q => Turn(q, new[,] { { .0062, 0 }, { .0150, .0110 }, { .0160, .0130 }, { .0140, .0145 }, { 0, .0165 } }, 14, (k, w) => k > 2 ? FERRULE : Lit(tin, 1.05))); m.Stick(new[] { C(0, .0300, -.0360), C(0, .0560, -.0460), C(0, .0740, -.0240), C(0, .0750, .0060), C(0, .0400, .0300) }, Even(5, .0044), tin, t => 1.1, 8);
        }

        // ---- the greenhouse: the soil of its beds is at y .192, the beds' middles at x -.2 and .2, their ends at z -.25 and .25
        internal static void GreenhouseTrim(Sculpt m)
        {
            const double SOIL = .190; foreach (int e in new[] { -1, 1 }) Sail(m, 8, 12, (s, t) => { double x = 2 * s - 1, z = 2 * t - 1, rim = Math.Min(1, 5 * Math.Min(1 - Math.Abs(x), 1 - Math.Abs(z))); return C(e * .2000 + x * .1010, SOIL - .0120 + rim * (.0110 + .0060 * Math.Sin(x * 11 + z * 5 + e) * Math.Sin(z * 19 + x * 3)), -z * .2410); }, (s, t) => .0004, (s, t, up) => Lit(C(.105, .050, .024), .70 + .75 * Sculpt.Dice(Math.Round(s * 8), Math.Round(t * 12) + e)));      // the soil
            double[][] ripe = { C(.780, .070, .025), C(.930, .520, .040), C(.880, .200, .030), C(.780, .070, .025) }; for (int k = 0; k < 4; k++) TomatoPlant(m, C(-.2000 + .0140 * (k % 2 * 2 - 1), SOIL, -.1850 + .1230 * k), .1900 + .0300 * Sculpt.Dice(k, 58), ripe[k], 231 + k);
            // lettuces in front, green and bronze, seedlings in pots on a tray behind
            for (int k = 0; k < 6; k++) SaladHead(m, C(.1500 + .1000 * (k % 2), SOIL, .0300 + .0820 * (k / 2)), .0480 + .0060 * Sculpt.Dice(k, 59), (k + k / 2) % 2 == 0 ? SALAD : BRONZED, 241 + k); Beam(m, C(.2000, SOIL + .0060, -.1370), C(.0860, .0050, .0900), PINEWOOD, 251); foreach (int s in new[] { -1, 1 }) Beam(m, C(.2000 + s * .0850, SOIL + .0120, -.1370), C(.0030, .0110, .0900), PINEWOOD, 252 + s);
            for (int k = 0; k < 12; k++) { double x = .1420 + .0580 * (k % 3), z = -.2020 + .0440 * (k / 3), own = Sculpt.Dice(k, 60), up = .0180 + .0220 * own; Posed(m, C(x, SOIL + .0110, z), C(0, 1, 0), null, q => Turn(q, new[,] { { .0120, 0 }, { .0165, .0240 }, { .0185, .0240 }, { .0185, .0300 }, { .0150, .0290 }, { 0, .0280 } }, 9, (r, w) => r > 3 ? C(.105, .050, .024) : Lit(EARTHEN, r > 1 ? 1.15 : .95))); double y = SOIL + .0380; m.Stick(new[] { C(x, y, z), C(x + .004 * (own - .5), y + up, z) }, new[] { .0018, .0013 }, STALK, t => 1.1, 5); for (int l = 0; l < 4; l++) { double w = own * 6 + l * 1.5708, r = l < 2 ? 1 : .72; Crowns.Blade(m, C(x, y + up * (l < 2 ? .72 : 1), z), Sculpt.Unit(C(Math.Cos(w) * r, .45 + .3 * (l / 2), Math.Sin(w) * r)), C(0, 1, 0), .0210 + .0040 * own, SALAD, 1.02); } }
            // names on little boards, a trowel in the bed, the lanterns under the ridge
            foreach (var (x, z, c) in new[] { (-.2900, .2300, PIGMENTS[5]), (.2950, .2260, SALAD), (.2950, -.0300, FOLIAGE) }) { m.Stick(new[] { C(x, SOIL - .01, z), C(x, SOIL + .0420, z) }, Even(2, .0026), PINEWOOD, t => 1, 5); Beam(m, C(x, SOIL + .0480, z), C(.0190, .0120, .0022), WASHED, 255, 1); Orb(m, C(x, SOIL + .0480, z + .0026), .0070, .0070, .0016, y => c, 9, 5); }
            Posed(m, C(-.1080, SOIL + .0120, .2180), C(.12, -1, .1), C(1, 0, 0), q => { Plate(q, 6, 5, (s, t) => C((2 * s - 1) * (.0150 - .0110 * t * t), .0260 * t, .0050 * Math.Pow(2 * s - 1, 2)), (s, t) => .0009, (s, t, up) => BURNISH); q.Stick(new[] { C(0, 0, .002), C(0, -.0200, .003), C(0, -.0520, 0) }, new[] { .0024, .0040, .0052 }, C(.600, .190, .050), t => 1.1, 8); });
            foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(s * LANTERN_X, LANTERN_Y + .0300, 0), C(s * LANTERN_X, .6420, 0) }, Even(2, .0022), WROUGHT, t => 1.3, 5); Ornaments.Put(m, WatchLamp, C(s * LANTERN_X, LANTERN_Y + .0560 * LANTERN, 0), LANTERN, .4); }
        }
        // a tomato up its stake: leaves of three with a drooping middle one, clusters of fruit, the lowest ripe
        static void TomatoPlant(Sculpt m, double[] o, double high, double[] ripe, int seed)
        {
            double Dice(int k) => Sculpt.Dice(k, seed); double[] Stem(double t) => C(o[0] + .0060 * Math.Sin(t * 7 + seed), o[1] + high * t, o[2] + .0060 * Math.Cos(t * 6 + seed)); m.Stick(new[] { C(o[0] - .0120, o[1] - .01, o[2]), C(o[0] - .0080, o[1] + high + .0450, o[2]) }, new[] { .0042, .0034 }, PINEWOOD, t => .95 + .1 * t, 6);
            var way = new double[9][]; for (int k = 0; k < 9; k++) way[k] = Stem(k / 8.0); m.Stick(way, new[] { .0052, .0050, .0046, .0042, .0038, .0034, .0030, .0026, .0020 }, STALK, t => .9 + .3 * t, 7); foreach (double t in new[] { .35, .72 }) { var p = Stem(t); m.Stick(Bowed2(C(p[0] - .006, p[1], p[2]), .0090), Even(9, .0014), HEMPEN, k => 1, 4); }
            const int N = 11; for (int k = 0; k < N; k++)
            {
                double t = .10 + .90 * k / (N - 1), w = k * 2.39996 + seed, size = .0480 - .0190 * t + .0080 * Dice(k); var p = Stem(t); var d = C(Math.Cos(w), .42 + .30 * t, Math.Sin(w)); var q = Plus(p, Sculpt.Unit(d), size * .72); m.Stick(new[] { p, q }, new[] { .0018, .0012 }, STALK, e => 1.1, 4); double tone = .86 + .26 * Dice(k + 40);
                for (int s = -1; s <= 1; s++) { double a = w + s * .95; Crowns.Blade(m, q, Sculpt.Unit(C(Math.Cos(a), s == 0 ? -.10 : .12, Math.Sin(a))), C(.25 * Math.Cos(w), 1, .25 * Math.Sin(w)), size * (s == 0 ? 1.15 : .84), FOLIAGE, tone); }
            }
            for (int k = 0; k < 3; k++)
            {
                double t = .22 + .24 * k, w = seed * 1.3 + k * 2.2; var p = Stem(t); var c = Mix(ripe, C(.330, .520, .080), k == 0 ? 0 : k == 1 ? .28 : .92); var hang = C(p[0] + .0260 * Math.Cos(w), p[1] + .0020, p[2] + .0260 * Math.Sin(w)); m.Stick(new[] { p, C(p[0] + .015 * Math.Cos(w), p[1] + .0080, p[2] + .015 * Math.Sin(w)), hang }, Even(3, .0016), STALK, e => 1, 4);
                for (int f = 0; f < 4 - k % 2; f++) { double a = w + f * 1.7, r = .0122 - .0014 * k + .0016 * Dice(f + k * 7); Orb(m, C(hang[0] + .0110 * Math.Cos(a), hang[1] - .0080 - .0105 * f, hang[2] + .0110 * Math.Sin(a)), r, r * .88, r, y => Lit(c, .92 + .20 * y), 7, 5); }
            }
        }
        static double[][] Bowed2(double[] o, double r) { var at = new double[9][]; for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 8; at[k] = C(o[0] + r * Math.Cos(w), o[1], o[2] + r * Math.Sin(w)); } return at; }
        // a head of lettuce: three rounds of leaves, the inner ones upright and paler
        static void SaladHead(Sculpt m, double[] o, double size, double[] c, int seed)
        {
            for (int ring = 0; ring < 3; ring++)
            {
                int n = 6 - 2 * ring; for (int k = 0; k < n; k++)
                {
                    double w = 2 * Math.PI * (k + ring * .5) / n + seed, co = Math.Cos(w), si = Math.Sin(w), l = size * (1.02 - .20 * ring), wide = size * (.56 - .08 * ring), up = .30 + .75 * ring, own = Sculpt.Dice(k, seed + ring) * 6; var tint = Mix(c, C(.560, .720, .240), .24 * ring);
                    double Broad(double t) => wide * Math.Sqrt(Math.Max(.02, Math.Sin(Math.PI * (.10 + .80 * t)))); Sail(m, 5, 3, (s, t) =>
                    {
                        double x = 2 * s - 1, e = Math.Abs(x), across = x * Broad(t), curl = size * .085 * Math.Sin(x * 9 + t * 7 + own) * Math.Max(e * e, t * t * t), far = l * t * (.80 - .10 * up), high = l * (up * t * (1.15 - .75 * t) + .16 * e * e) + curl; return C(o[0] + co * far - si * across, o[1] + .0030 + high, o[2] + si * far + co * across);
                    }, (s, t) => .0007, (s, t, side) => Lit(tint, (.62 + .46 * t + .20 * Math.Abs(2 * s - 1)) * (side > 0 ? 1 : .8) * (Math.Abs(s - .5) < .1 ? 1.25 : 1)));
                }
            }
        }
    }
}
