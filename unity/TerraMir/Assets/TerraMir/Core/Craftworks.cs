// Step U1030: three corners where things are made: the potter's wheel, the oven and the smithy. They were tubs, boxes and a half ball boarded like a barrel. Now the potter kicks a wheel that turns under a splash pan and
// jugs, vases and lidded pots of six glazes stand on the shelf; the oven is a clay dome on fieldstones with a brick arch before its mouth; the smith has an anvil with a waist and a horn on a stump, a brick
// forge with coals and bellows. In the models' own space, y up; the measures of what the residents touch (Core/Handwork) and of what the scenes put there (Crafts.POT_SLOT, Oven.LOAF_SLOT) are the page's.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int POTS = 6;                                                    // as many as Crafts.GLAZE
        public const double FORGE_X = .400, FORGE_Y = .200, FORGE_Z = .140, MOUTH_Y = .190, MOUTH_Z = .186;      // the bed of coals in the forge; where the fire lies in the oven's mouth
        static readonly double[][] FIELDSTONES = { new[] { .400, .370, .320 }, new[] { .330, .310, .275 }, new[] { .460, .410, .330 }, new[] { .370, .330, .270 } }, BRICKWORK = { new[] { .500, .185, .090 }, new[] { .420, .140, .070 }, new[] { .560, .240, .120 }, new[] { .470, .200, .110 } };
        static readonly double[] MORTARED = { .300, .260, .210 }, LOAMY = { .640, .350, .190 }, SOOTY = { .030, .024, .020 }, WETCLAY = { .440, .165, .070 }, COWHIDE = { .230, .095, .040 };

        // a box walled with stones or bricks: rows of blocks along its four sides, each course beginning elsewhere, over a core of mortar
        static void Walled(Sculpt m, double[] lo, double[] hi, int rows, double length, double[][] paint, int seed, double proud = .0050)
        {
            Beam(m, C((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2), C((hi[0] - lo[0]) / 2 - proud, (hi[1] - lo[1]) / 2, (hi[2] - lo[2]) / 2 - proud), MORTARED, seed, 1, .05); double high = (hi[1] - lo[1]) / rows; const double DEEP = .0140;
            for (int r = 0; r < rows; r++) for (int side = 0; side < 4; side++)
            {
                bool x = side < 2; int a = x ? 0 : 2, b = x ? 2 : 0; double from = lo[a] + (r % 2 == 0 == x ? 0 : 2 * DEEP), to = hi[a] - (r % 2 == 0 == x ? 0 : 2 * DEEP), at = side % 2 == 0 ? hi[b] - DEEP : lo[b] + DEEP; int n = Math.Max(1, (int)Math.Round((to - from) / length)); double begin = from;
                for (int k = 0; k < n; k++)
                {
                    double own = Sculpt.Dice(k + side * 11, r + seed), end = k == n - 1 ? to : from + (to - from) * (k + 1) / n + length * .22 * (own - .5), mid = (begin + end) / 2, half = (end - begin) / 2 - .0016, y = lo[1] + high * (r + .5), out0 = (own - .5) * .0030 * (side % 2 == 0 ? 1 : -1); begin = end;
                    var o = x ? C(mid, y, at + out0) : C(at + out0, y, mid); var h = x ? C(half, high / 2 - .0016, DEEP) : C(DEEP, high / 2 - .0016, half); Beam(m, o, h, Lit(paint[(int)(own * 97) % paint.Length], .88 + .24 * Sculpt.Dice(k, r * 7 + side + seed)), seed + k, 1, .28);
                }
            }
        }
        // a body with cross-sections like rounded squares: each row its height, its half measures along x and z and where its middle is in x
        static void Forged(Sculpt m, double[,] row, double[] c, double shine = .25)
        {
            const int S = 16; int n = row.GetLength(0), from = m.Count, first = m.Tri.Count; for (int k = 0; k < n; k++) for (int q = 0; q < S; q++) { double w = 2 * Math.PI * (q + .5) / S, co = Math.Cos(w), si = Math.Sin(w), r = Math.Pow(Math.Pow(Math.Abs(co), 7) + Math.Pow(Math.Abs(si), 7), -1.0 / 7); m.Corner(C(row[k, 3] + row[k, 1] * co * r, row[k, 0], row[k, 2] * si * r), C(co, 0, si), Lit(c, .90 + shine * (q % 4 == 0 ? .5 : 0) + .10 * Sculpt.Dice(q, k))); }
            for (int k = 0; k < n - 1; k++) for (int q = 0; q < S; q++) { int a = from + k * S + q, b = from + k * S + (q + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } m.Light(from, first);
            int mid = m.Corner(C(row[n - 1, 3], row[n - 1, 0], 0), C(0, 1, 0), Lit(c, 1.25)); for (int q = 0; q < S; q++) m.Corner(C(m.Pos[(from + (n - 1) * S + q) * 3], row[n - 1, 0], m.Pos[(from + (n - 1) * S + q) * 3 + 2]), C(0, 1, 0), Lit(c, 1.15)); for (int q = 0; q < S; q++) m.Face(mid, mid + 1 + (q + 1) % S, mid + 1 + q);
        }
        // a tub of staves with two hoops
        static void Staved(Sculpt m, double[] at, double r0, double r1, double high, double[] c, int seed)
        {
            double R(double t) => r0 + (r1 - r0) * t; const int N = 22; Posed(m, at, C(0, 1, 0), null, q => Turn(q, new[,] { { R(0), 0 }, { R(.12), high * .12 }, { R(.12) + .0024, high * .12 }, { R(.24) + .0024, high * .24 }, { R(.24), high * .24 }, { R(.70), high * .70 }, { R(.70) + .0024, high * .70 }, { R(.82) + .0024, high * .82 }, { R(.82), high * .82 }, { R(1), high }, { R(1) - .0060, high }, { R(.60) - .0060, high * .60 }, { 0, high * .60 } }, N, (k, w) => k is 2 or 3 or 6 or 7 ? Lit(WROUGHT, 1.3) : Lit(c, (k > 9 ? .55 : .78) + .42 * Sculpt.Dice(Math.Floor(w / (2 * Math.PI) * N / 2), seed))));
        }

        // ---- the potter's wheel: its middle at z .08, the clay from y .21 up; the potter on the stool behind it
        internal static void PotteryTrim(Sculpt m, bool shown)
        {
            const double Z = .080, SEAT = -.170; Posed(m, C(0, 0, SEAT), C(0, 1, 0), null, q => { Turn(q, new[,] { { 0, .1080 }, { .0700, .1080 }, { .0770, .1130 }, { .0780, .1210 }, { .0740, .1270 }, { .0400, .1255 }, { 0, .1240 } }, 20, (k, w) => Lit(HONEYWOOD, .84 + .26 * Sculpt.Dice(Math.Round(w * 1.1), k / 3 + 5))); for (int k = 0; k < 3; k++) { double w = k * 2.0944 + .5; q.Stick(new[] { C(.0720 * Math.Cos(w), 0, .0720 * Math.Sin(w)), C(.0440 * Math.Cos(w), .1120, .0440 * Math.Sin(w)) }, new[] { .0100, .0120 }, HONEYWOOD, t => .9, 8); } });
            // the frame: four legs, a splash pan round the head of the wheel, a kicking bar
            for (int k = 0; k < 4; k++) { double w = k * Math.PI / 2 + Math.PI / 4, co = Math.Cos(w), si = Math.Sin(w); m.Stick(new[] { C(.1780 * co, 0, Z + .1780 * si), C(.1450 * co, .1600, Z + .1450 * si) }, new[] { .0130, .0150 }, HONEYWOOD, t => .86 + .16 * t, 9); double v = w + Math.PI / 2; m.Stick(new[] { C(.1670 * co, .0560, Z + .1670 * si), C(.1670 * Math.Cos(v), .0560, Z + .1670 * Math.Sin(v)) }, Even(2, .0080), HONEYWOOD, t => .9, 7); }
            Posed(m, C(0, 0, Z), C(0, 1, 0), null, q => { Turn(q, new[,] { { .0180, .1500 }, { .1420, .1500 }, { .1560, .1580 }, { .1580, .1760 }, { .1630, .1790 }, { .1620, .1830 }, { .1530, .1810 }, { .1500, .1620 }, { .0180, .1590 } }, 30, (k, w) => k > 5 ? Mix(C(.090, .310, .300), WETCLAY, k == 7 || Sculpt.Dice(Math.Round(w * 3), 9) > .7 ? .75 : .15) : C(.055, .220, .215)); });
            for (int k = 0; k < 5; k++) { double w = 1.1 + k * .5 + .3 * Sculpt.Dice(k, 1030), r = .1280; Cobble(m, C(r * Math.Cos(w), .1640, Z + r * Math.Sin(w)), .0110, .0070, .0090, WETCLAY, 301 + k); }
            // a little shelf at the potter's right hand: a bowl of water, a sponge, a wooden knife and a loop of wire
            Beam(m, C(-.2000, .1640, .0600), C(.0480, .0060, .0620), HONEYWOOD, 305); foreach (double z in new[] { .0100, .1100 }) m.Stick(new[] { C(-.1500, .1100, z), C(-.2300, .1600, z) }, Even(2, .0065), HONEYWOOD, t => .85, 6); Posed(m, C(-.2100, .1700, .0820), C(0, 1, 0), null, q => { Turn(q, new[,] { { 0, .0010 }, { .0170, .0010 }, { .0280, .0140 }, { .0300, .0230 }, { .0275, .0230 }, { .0250, .0150 } }, 16, (k, w) => Lit(k == 3 || k == 4 ? WASHED : C(.500, .180, .075), .95)); Pool(q, .0262, .0180, C(.330, .400, .400)); });
            Cobble(m, C(-.1980, .1760, .0320), .0150, .0085, .0110, C(.800, .560, .180), 307); m.Stick(new[] { C(-.2350, .1735, .0060), C(-.1820, .1735, .0120) }, new[] { .0034, .0022 }, PINEWOOD, t => 1.1, 6); m.Stick(Bowed2(C(-.2280, .1725, .0260), .0080), Even(9, .0011), WROUGHT, t => 1.6, 4);
            // the tub of clay
            Staved(m, C(-.2400, 0, .1800), .0430, .0520, .0760, OAKEN, 309); foreach (var (x, y, z, r) in new[] { (-.2550, .0640, .1700, .0250), (-.2210, .0660, .1810, .0230), (-.2420, .0660, .2030, .0220), (-.2400, .0840, .1840, .0240) }) Cobble(m, C(x, y, z), r, r * .72, r * .92, WETCLAY, 311 + (int)(x * -100));
            // the shelf along x .33
            const double X = .330; foreach (int e in new[] { -1, 1 }) { double z = .0700 + e * .1770; foreach (int s in new[] { -1, 1 }) Beam(m, C(X + s * .0480, .2550, z), C(.0085, .2550, .0085), HONEYWOOD, 321 + s + e * 3); Beam(m, C(X, .4900, z), C(.0480, .0080, .0060), HONEYWOOD, 326 + e); Batten(m, C(X - .0440, .0400, z), C(X + .0440, .1800, z), .0055, .0040, HONEYWOOD, 327 + e); }
            foreach (double y in new[] { .2020, .4020 }) for (int k = 0; k < 3; k++) Beam(m, C(X - .0380 + .0380 * k, y, .0700), C(.0180, .0080, .1900), HONEYWOOD, 331 + k + (int)(y * 10)); m.Stick(new[] { C(X + .0520, .4700, -.1070), C(X + .0520, .4700, .2470) }, Even(2, .0060), HONEYWOOD, t => 1, 7);
            Beam(m, C(X, .0360, .0700), C(.0520, .0060, .1850), HONEYWOOD, 337); Posed(m, C(X, .0420, -.0150), C(0, 1, 0), null, q => Jar(q, 1, C(.520, .230, .110), 1.15)); Posed(m, C(X, .0420, .1450), C(0, 1, 0), null, q => Jar(q, 2, C(.480, .200, .090), 1.05)); for (int k = 0; k < 3; k++) Posed(m, C(X - .0180 + .0180 * k, .2100 + .0004, .2330 - .0060 * (k % 2)), C(0, 1, 0), null, q => Turn(q, new[,] { { 0, 0 }, { .0100, 0 }, { .0130, .0100 }, { .0128, .0210 }, { .0108, .0210 }, { .0100, .0060 }, { 0, .0040 } }, 10, (r, w) => r == 3 || r == 4 ? WASHED : Evening.Lin(Crafts.GLAZE[k * 2 % 6])));
            if (!shown) return; Posed(m, C(0, .2000, Z), C(0, 1, 0), null, Potdisc); Posed(m, C(0, .2100, Z), C(0, 1, 0), null, Potclay); for (int k = 0; k < 4; k++) { int g = (k * 4 + 1) % POTS; Posed(m, C(Crafts.POT_SLOT[k][0], Crafts.POT_SLOT[k][1], Crafts.POT_SLOT[k][2]), C(0, 1, 0), C(1, 0, .3), q => Potjug(q, g)); }
        }
        // what turns: the head of the wheel, its shaft and the heavy wheel below, round the middle of the head
        internal static void Potdisc(Sculpt m)
        {
            Turn(m, new[,] { { .0100, -.0100 }, { .0980, -.0100 }, { .1000, -.0060 }, { .1000, .0060 }, { .0980, .0095 }, { .0760, .0095 }, { .0740, .0080 }, { .0500, .0080 }, { .0480, .0100 }, { 0, .0100 } }, 28, (k, w) => k > 4 && k < 8 ? Mix(PINEWOOD, WETCLAY, .55) : Lit(PINEWOOD, .86 + .24 * Sculpt.Dice(Math.Round(w * 1.4), k / 3))); m.Stick(new[] { C(0, -.1900, 0), C(0, -.0080, 0) }, Even(2, .0110), WROUGHT, t => 1.3, 10);
            Turn(m, new[,] { { .0100, -.1780 }, { .1120, -.1780 }, { .1180, -.1730 }, { .1180, -.1560 }, { .1120, -.1510 }, { .0100, -.1510 } }, 30, (k, w) => Lit(OAKEN, .85 + .40 * Sculpt.Dice(Math.Floor(w / (2 * Math.PI) * 7.5), 3))); for (int k = 0; k < 4; k++) { double w = k * Math.PI / 2; Orb(m, C(.0860 * Math.Cos(w), -.1500, .0860 * Math.Sin(w)), .0120, .0040, .0120, y => k == 0 ? BUTTERCUP : Lit(WROUGHT, 1.5), 10, 5); }
        }
        // the clay as it grows (the view makes it lower at first): rings of the fingers up its side
        internal static void Potclay(Sculpt m)
        {
            const int N = 15; var row = new double[N + 5, 2]; for (int k = 0; k < N; k++) { double t = (double)k / (N - 1); row[k, 0] = .0360 + .0235 * Math.Sin(Math.PI * Math.Pow(t, .8) * .98) - .0070 * t + .0009 * (k % 2); row[k, 1] = .1260 * t; } row[N, 0] = .0330; row[N, 1] = .1340; row[N + 1, 0] = .0290; row[N + 1, 1] = .1340; row[N + 2, 0] = .0250; row[N + 2, 1] = .1200; row[N + 3, 0] = .0420; row[N + 3, 1] = .0700; row[N + 4, 0] = 0; row[N + 4, 1] = .0500;
            Turn(m, row, 24, (k, w) => Lit(WETCLAY, (k > N ? .5 : .94) + .16 * Math.Max(0, Math.Cos(w - .8 + k * .12)) + (k % 2 == 0 ? .05 : -.03)));
        }
        // a finished one: 0..5, the glazes of Crafts.GLAZE, on three shapes; bare clay below, a band painted round it
        internal static void Potjug(Sculpt m, int which) => Jar(m, which % 3, Evening.Lin(Crafts.GLAZE[which]), 1);
        static void Jar(Sculpt m, int shape, double[] c, double size)
        {
            double[][] rim =
            {
                new[] { .0320, 0, .0350, .0040, .0480, .0260, .0560, .0500, .0530, .0720, .0390, .0920, .0310, .1060, .0330, .1220, .0390, .1330, .0365, .1345, .0300, .1230, .0280, .1060, .0350, .0900, 0, .0700 },
                new[] { .0280, 0, .0310, .0040, .0360, .0200, .0500, .0520, .0540, .0740, .0470, .0930, .0280, .1080, .0230, .1190, .0330, .1330, .0310, .1350, .0200, .1220, .0220, .1080, .0300, .0960, 0, .0800 },
                new[] { .0340, 0, .0370, .0040, .0520, .0200, .0590, .0440, .0570, .0660, .0470, .0840, .0480, .0880, .0490, .0920, .0400, .1040, .0230, .1130, .0100, .1160, .0070, .1190, .0130, .1290, 0, .1340 }
            };
            var q = rim[shape]; int n = q.Length / 2; var row = new double[n, 2]; for (int k = 0; k < n; k++) { row[k, 0] = q[k * 2] * size; row[k, 1] = q[k * 2 + 1] * size; } double[] bare = C(.560, .270, .130), light = Mix(c, WASHED, .72);
            Turn(m, row, 22, (k, w) => { double gleam = .92 + .42 * Math.Pow(Math.Max(0, Math.Cos(w - .9)), 5); bool drip = k == 2 && Math.Sin(w * 5 + shape) > .2; return k < 2 || k == 2 && !drip ? bare : k == 4 ? Lit(light, gleam) : k > 9 && shape < 2 ? Lit(c, .45) : Lit(c, gleam); });
            void Ear(double x0, double y0, double x1, double y1, double far, int s) => m.Stick(new[] { C(s * x0 * size, y0 * size, 0), C(s * (x0 + far) * size, (y0 + .006) * size, 0), C(s * (x1 + far * .9) * size, (y0 + y1) / 2 * size, 0), C(s * x1 * size, y1 * size, 0) }, new[] { .0050 * size, .0055 * size, .0052 * size, .0045 * size }, c, t => 1.1, 8); if (shape == 0) Ear(.0320, .1180, .0500, .0640, .0240, -1); else if (shape == 1) foreach (int s in new[] { -1, 1 }) Ear(.0230, .1160, .0440, .0900, .0170, s);
        }

        // ---- the oven: its mouth to +z at z .20, the table at the baker's left
        internal static void OvenTrim(Sculpt m, bool shown)
        {
            Walled(m, C(-.2800, 0, -.3000), C(.2800, .1660, .2000), 3, .1200, FIELDSTONES, 341); Beam(m, C(0, .1740, -.0500), C(.2900, .0090, .2600), C(.480, .430, .350), 342, 1, .5);
            // an arch in the wall with wood in it
            const double AX = .1500; Plate(m, 8, 5, (s, t) => { double x = (2 * s - 1) * .0560; return C(AX + x, .0100 + t * (.0500 + Math.Sqrt(Math.Max(0, .0560 * .0560 - x * x))), .2030); }, (s, t) => .0008, (s, t, up) => SOOTY); for (int k = 0; k < 7; k++) { double w = Math.PI * (k + .5) / 7; Posed(m, C(AX + .0660 * Math.Cos(w), .0600 + .0660 * Math.Sin(w), .2030), C(Math.Cos(w), Math.Sin(w), 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0140, .0115, .0100), FIELDSTONES[k % 4], 343 + k, 1, .3)); }
            for (int k = 0; k < 5; k++) { double up = k > 2 ? .0510 : .0240, x = AX - .0320 + .0320 * (k % 3) + (k > 2 ? .0160 : 0); Posed(m, C(x, up, .1500), C(0, 0, 1), C(Math.Cos(k * 2.0), Math.Sin(k * 2.0), 0), q => Turn(q, new[,] { { .0150, 0 }, { .0148, .0640 }, { .0135, .0660 }, { .0125, .0660 }, { .0060, .0662 }, { 0, .0663 } }, 11, (r, w) => r < 3 ? Lit(BARKED, .8 + .5 * Sculpt.Dice(Math.Round(w * 1.7), k)) : r == 3 ? SAPWOOD : r == 4 ? Lit(SAPWOOD, .86) : HEARTWOOD)); }
            // the dome, plastered with clay by hand, darker over the mouth
            Posed(m, C(0, .1810, -.0500), C(0, 1, 0), null, q =>
            {
                const int N = 11; var row = new double[N, 2]; for (int k = 0; k < N; k++) { double a = Math.PI / 2 * k / (N - 1); row[k, 0] = .2380 * Math.Pow(Math.Cos(a), .82); row[k, 1] = .2060 * Math.Sin(a); } row[N - 1, 0] = 0;
                Turn(q, row, 32, (k, w) => { double front = Math.Exp(-Math.Pow(Math.Atan2(Math.Sin(w - Math.PI / 2), Math.Cos(w - Math.PI / 2)) / .42, 2)); return Mix(Lit(LOAMY, .90 + .18 * Sculpt.Dice(Math.Round(w * 1.6), k / 2) + .02 * k), SOOTY, front * (k > 4 && k < 9 ? .42 : .15)); }, (k, w) => 1 + .012 * Math.Sin(w * 5 + k * 1.3) + .010 * Math.Sin(w * 9 - k), .955);
            });
            for (int k = 0; k < 24; k++) { double w = 2 * Math.PI * k / 24; if (Math.Sin(w) > .90) continue; Posed(m, C(.2400 * Math.Cos(w), .1920, -.0500 + .2290 * Math.Sin(w)), C(0, 1, 0), C(Math.Cos(w), 0, Math.Sin(w)), q => Beam(q, C(0, 0, 0), C(.0270, .0110, .0130), Lit(BRICKWORK[k % 4], 1.05), 361 + k, 1, .3)); }
            // the mouth: dark, a sill, an arch of bricks before it
            Plate(m, 10, 6, (s, t) => { double x = (2 * s - 1) * .0740; return C(x, .1840 + t * (.0510 + Math.Sqrt(Math.Max(0, .0740 * .0740 - x * x))), MOUTH_Z - .0060); }, (s, t) => .0008, (s, t, up) => SOOTY); Beam(m, C(0, .1870, .2020), C(.1080, .0070, .0240), C(.480, .430, .350), 371, 1, .4);
            for (int k = 0; k < 11; k++) { double w = Math.PI * (k + .5) / 11; Posed(m, C(.0890 * Math.Cos(w), .2350 + .0890 * Math.Sin(w), .1720), C(Math.Cos(w), Math.Sin(w), 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0112, .0160, .0400), BRICKWORK[(k * 3) % 4], 373 + k, 1, .22)); } foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) Beam(m, C(s * .0890, .2040 + .0210 * k, .1720), C(.0160, .0095, .0400), BRICKWORK[(k + s + 2) % 4], 385 + k, 1, .22);
            // the chimney: a clay pipe on a ring of bricks
            Posed(m, C(-.0800, 0, -.1000), C(0, 1, 0), null, q => { Turn(q, new[,] { { .0460, .3300 }, { .0440, .3760 }, { .0400, .3820 }, { .0320, .3860 }, { .0300, .4500 }, { .0320, .4560 }, { .0390, .4640 }, { .0400, .4820 }, { .0370, .4900 }, { .0290, .4900 }, { .0270, .4600 }, { 0, .4400 } }, 16, (k, w) => k > 8 ? SOOTY : k == 6 || k == 7 ? Lit(BRICKWORK[0], 1.2) : Lit(k < 3 ? LOAMY : BRICKWORK[2], .9 + .2 * Sculpt.Dice(Math.Round(w), k))); });
            // the shutter of the mouth, a hearth brush
            Posed(m, C(-.2200, .0020, .2250), C(0, 1, -.16), C(.12, 0, 1), q => { Plate(q, 8, 5, (s, t) => { double x = (2 * s - 1) * .0700; return C(x, t * (.0540 + Math.Sqrt(Math.Max(0, .0700 * .0700 - x * x))), 0); }, (s, t) => .0045, (s, t, up) => Lit(OAKEN, .80 + .50 * Sculpt.Dice(Math.Floor(s * 5), 6))); foreach (double y in new[] { .0240, .0700 }) Beam(q, C(0, y, .0060), C(.0560, .0055, .0022), WROUGHT, 391, 1); m.Stick(new[] { C(0, .0400, .0050), C(0, .0440, .0170), C(0, .0560, .0170), C(0, .0600, .0050) }, Even(4, .0028), WROUGHT, t => 1.6, 6); });
            // logs beside it, the table with a runner, a bowl of dough and a sack of flour
            Timber(m, C(-.2900, .0300, .2850), C(-.0800, .0300, .2750), .0290, .0280, 393); Timber(m, C(-.2600, .0290, .3380), C(-.0500, .0290, .3300), .0280, .0270, 394); Timber(m, C(-.2700, .0760, .3100), C(-.0750, .0780, .3040), .0260, .0270, 395);
            const double TX = .340, TZ = .170; for (int k = 0; k < 3; k++) Beam(m, C(TX, .3020, TZ - .0600 + .0600 * k), C(.1200, .0110, .0292), HONEYWOOD, 397 + k); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(TX + s * .1060, 0, TZ + e * .0760), C(TX + s * .1000, .1500, TZ + e * .0700), C(TX + s * .0960, .2920, TZ + e * .0660) }, new[] { .0100, .0140, .0120 }, HONEYWOOD, t => .85 + .15 * t, 8); foreach (int e in new[] { -1, 1 }) Beam(m, C(TX, .2700, TZ + e * .0680), C(.0960, .0160, .0060), HONEYWOOD, 401 + e);
            foreach (int e in new[] { -1, 1 }) Plate(m, 14, 5, (s, t) => { double x = TX - .0800 + .1600 * s, d = t * .0620; return C(x, .3148 - Math.Max(0, d - .0080), TZ + e * (.0860 + Math.Min(d, .0080) + .0030 + .0040 * Math.Sin(s * 19) * t)); }, (s, t) => .0011, (s, t, up) => t > .60 && t < .82 ? LAGOON : Lit(WASHED, .92 + .10 * Math.Sin(s * 19))); Beam(m, C(TX, .3138, TZ), C(.0800, .0012, .0900), WASHED, 405, 1);
            Posed(m, C(.4320, .3130, .2360), C(0, 1, 0), null, q => { Turn(q, new[,] { { 0, .0010 }, { .0150, .0010 }, { .0250, .0120 }, { .0290, .0240 }, { .0270, .0250 }, { .0230, .0160 } }, 16, (k, w) => k == 3 || k == 4 ? BUTTERCUP : LAGOON); Orb(q, C(0, .0220, 0), .0230, .0110, .0230, y => C(.860, .740, .520), 12, 6); }); Sack(m, C(.3500, 0, .1500), .0560, .1150, 2.4, C(.720, .600, .400));
            if (!shown) return; foreach (var s in Oven.LOAF_SLOT) if (s[2] < .20) Posed(m, C(s[0], s[1], s[2]), C(0, 1, 0), C(.3, 0, 1), Ovenloaf);
        }
        internal static void Ovenloaf(Sculpt m) => Loaf(m, C(0, 0, 0), .0640, .0520, .0440, C(.560, .260, .070), 3);
        // the light in its mouth, in the oven's own space: strongest over the embers, nothing at the bricks
        internal static void Ovenglow(Sculpt m)
        {
            const int N = 12, H = 7; for (int t = 0; t <= H; t++) for (int s = 0; s <= N; s++) { double u = 2.0 * s / N - 1, x = u * .0730, up = (double)t / H, y = .1840 + up * (.0510 + Math.Sqrt(Math.Max(0, .0730 * .0730 - x * x))), v = Math.Pow(1 - up, .9) * (1 - Math.Pow(Math.Abs(u), 3)); m.Corner(C(x, y, MOUTH_Z - .0035), C(0, 0, 1), C(v, v, v)); }
            for (int t = 0; t < H; t++) for (int s = 0; s < N; s++) { int a = t * (N + 1) + s, b = a + N + 1; m.Face(a, a + 1, b + 1); m.Face(a, b + 1, b); }
        }
        // the baker's shovel: its handle from 0 along z, the blade from .39 to .50
        internal static void Breadpeel(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, 0), C(0, 0, .0100), C(0, 0, .3000), C(0, 0, .4200) }, new[] { .0050, .0078, .0066, .0072 }, HONEYWOOD, t => .9 + .15 * t, 8); Plate(m, 8, 6, (s, t) => { double x = 2 * s - 1, wide = t < .3 ? .0120 + .0400 * Math.Sin(t / .3 * Math.PI / 2) : .0520 * Math.Pow(Math.Max(0, 1 - Math.Pow((t - .3) / .72, 6)), .4); return C(x * wide, -.0010, .3860 + .1140 * t); }, (s, t) => .0036 * (1 - .6 * t), (s, t, up) => Lit(PINEWOOD, .86 + .30 * Sculpt.Dice(Math.Floor(s * 6), 4)));
        }

        // ---- the smithy: the anvil's face at y .305 round the middle, the forge to the smith's left
        internal static void SmithyTrim(Sculpt m)
        {
            Timber(m, C(0, 0, 0), C(0, .2230, 0), .1160, .1000, 411, null, .05, 18); foreach (var (y, r) in new[] { (.0420, .1150), (.1720, .1050) }) Turn(m, new[,] { { r, y - .0100 }, { r + .0055, y - .0100 }, { r + .0050, y + .0100 }, { r - .0010, y + .0100 } }, 24, (k, w) => Lit(WROUGHT, k == 1 || k == 2 ? 1.4 : .9));
            Forged(m, new[,] { { .2220, .0640, .0440, 0 }, { .2340, .0620, .0420, 0 }, { .2440, .0420, .0280, 0 }, { .2560, .0360, .0240, 0 }, { .2680, .0420, .0260, .0020 }, { .2780, .0860, .0310, .0060 }, { .2860, .0980, .0325, 0 }, { .3030, .1000, .0325, 0 }, { .3050, .0980, .0310, 0 } }, FORGED); m.Stick(new[] { C(.0900, .2860, 0), C(.1200, .2880, 0), C(.1650, .2950, 0), C(.2050, .3030, 0) }, new[] { .0190, .0180, .0120, .0025 }, FORGED, t => 1.1 + .2 * t, 12);
            Beam(m, C(-.0820, .3054, .0120), C(.0060, .0006, .0060), SOOTY, 413, 1); m.Stick(new[] { C(.0640, .2240, .0720), C(.0660, .2520, .0740) }, new[] { .0040, .0080 }, FORGED, t => 1.6, 8);      // the hole for chisels, a punch in the wood
            // the smith's spare tongs and a hammer in the loops of the upper hoop
            Posed(m, C(-.0700, .2060, .0860), C(-.18, 1, -.10), C(-.6, 0, .8), q => { q.Stick(new[] { C(0, -.1300, .0060), C(0, .0420, .0060) }, new[] { .0058, .0062 }, HONEYWOOD, t => 1, 8); Beam(q, C(0, .0460, .0060), C(.0260, .0120, .0120), FORGED, 415, 1, .4); });
            // the forge of bricks: an arch in front, a stone rim, coals; behind it the chimney
            Walled(m, C(.2700, 0, .0200), C(.5300, .1820, .2600), 5, .0800, BRICKWORK, 421, .0030); foreach (int s in new[] { -1, 1 }) { Beam(m, C(.4000, .1910, FORGE_Z + s * .1080), C(.1380, .0110, .0180), C(.400, .370, .310), 431 + s, 1, .4); Beam(m, C(.4000 + s * .1200, .1910, FORGE_Z), C(.0180, .0110, .0900), C(.400, .370, .310), 434 + s, 1, .4); } Beam(m, C(.4000, .1840, FORGE_Z), C(.1040, .0040, .0920), SOOTY, 436, 1);
            Plate(m, 8, 5, (s, t) => { double x = (2 * s - 1) * .0480; return C(.4000 + x, .0140 + t * (.0420 + Math.Sqrt(Math.Max(0, .0480 * .0480 - x * x))), .2618); }, (s, t) => .0008, (s, t, up) => SOOTY); for (int k = 0; k < 7; k++) { double w = Math.PI * (k + .5) / 7; Posed(m, C(.4000 + .0570 * Math.Cos(w), .0560 + .0570 * Math.Sin(w), .2600), C(Math.Cos(w), Math.Sin(w), 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0120, .0100, .0080), Lit(BRICKWORK[k % 4], 1.15), 437 + k, 1, .25)); }
            Coalbed(m, 1, k => { double v = .016 + .022 * Sculpt.Dice(k, 7); return C(v * 1.1, v, v * .95); });
            for (int k = 0; k < 9; k++) { double y = .2160 + .0330 * k; bool x = k % 2 == 0; foreach (int s in new[] { -1, 1 }) Beam(m, x ? C(.4700, y, .2200 + s * .0230) : C(.4700 + s * .0230, y, .2200), x ? C(.0455, .0155, .0222) : C(.0222, .0155, .0455), Lit(BRICKWORK[(k * 3 + s + 1) % 4], .92 + .16 * Sculpt.Dice(k, s)), 445 + k, 1, .22); } Beam(m, C(.4700, .5180, .2200), C(.0560, .0100, .0560), C(.400, .370, .310), 455, 1, .4); Beam(m, C(.4700, .5340, .2200), C(.0420, .0070, .0420), SOOTY, 456, 1);
            // a rail with horseshoes, the tub of water, the bellows on their block before the arch
            m.Stick(new[] { C(.4460, .3900, .1760), C(.4460, .3900, .1500), C(.4460, .3960, .1440) }, Even(3, .0036), WROUGHT, t => 1.4, 6); Posed(m, C(.4460, .3560, .1560), C(0, 0, 1), C(0, -1, 0), q => Horseshoe(q, Lit(BURNISH, .9))); Posed(m, C(.4205, .4300, .2100), C(-1, 0, 0), C(0, -1, 0), q => Horseshoe(q, Lit(BURNISH, .8)));
            Staved(m, C(-.2600, 0, .1200), .0450, .0530, .0880, OAKEN, 461); Posed(m, C(-.2600, 0, .1200), C(0, 1, 0), null, q => Pool(q, .0465, .0740, C(.080, .230, .330)));
            Posed(m, C(.4000, .0560, .3400), C(0, 1, 0), null, q => { Beam(q, C(0, -.0300, .0300), C(.0340, .0260, .0220), HONEYWOOD, 463); for (int k = 0; k < 6; k++) { double open = k / 5.0, big = k == 0 || k == 5 ? 1 : k % 2 == 0 ? .92 : .80; bool board = k == 0 || k == 5; Plate(q, 7, 6, (s, t) => { double x = 2 * s - 1, wide = big * .0560 * Math.Sin(Math.PI * (.10 + .78 * t)) + .004; return C(x * wide, .0060 + open * (.0120 + .0560 * t), -.0560 + .1240 * t); }, (s, t) => board ? .0050 : .0060, (s, t, up) => board ? Lit(HONEYWOOD, .86 + .28 * Sculpt.Dice(Math.Floor(s * 5), k)) : COWHIDE); } q.Stick(new[] { C(0, .0100, -.0500), C(0, .0060, -.0860) }, new[] { .0100, .0060 }, WROUGHT, t => 1.3, 9); q.Stick(new[] { C(0, .0740, .0600), C(0, .0830, .1050) }, new[] { .0070, .0090 }, HONEYWOOD, t => 1, 8); });
        }
        // a piece of coal: seven sides, flat faces turned about its own middle
        static void Lump(Sculpt m, double[] o, double rx, double ry, double rz, double[] c)
        {
            const int S = 7; double own = Sculpt.Dice((int)(o[0] * 1e4), (int)(o[2] * 1e4)) * 6; var row = new[] { (-.75, .60), (0.0, 1.0), (.72, .66) }; int from = m.Count, first = m.Tri.Count;
            foreach (var (y, r) in row) for (int q = 0; q < S; q++) { double w = own + 2 * Math.PI * (q + .3 * y) / S, big = r * (.86 + .28 * Sculpt.Dice(q, (int)(own * 40) + (int)(y * 4))); m.Corner(C(o[0] + rx * big * Math.Cos(w), o[1] + ry * y, o[2] + rz * big * Math.Sin(w)), C(Math.Cos(w), y, Math.Sin(w)), Lit(c, .85 + .3 * Sculpt.Dice(q, 3))); }
            for (int k = 0; k < 2; k++) for (int q = 0; q < S; q++) { int a = from + k * S + q, b = from + k * S + (q + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } int top = m.Corner(C(o[0], o[1] + ry * .95, o[2]), C(0, 1, 0), c); for (int q = 0; q < S; q++) m.Face(top, from + 2 * S + (q + 1) % S, from + 2 * S + q); m.Light(from, first);
        }
        // the lumps in the forge; the glowing ones are a little larger and lie over them
        static void Coalbed(Sculpt m, double size, Func<int, double[]> paint) { for (int k = 0; k < 30; k++) { double r = Math.Sqrt((k + .5) / 30), w = k * 2.39996, own = Sculpt.Dice(k, 1031), s = (.0150 + .0070 * own) * size; Lump(m, C(FORGE_X + .0860 * r * Math.Cos(w), .1930 + .0170 * (1 - r * r) + .004 * own, FORGE_Z + .0720 * r * Math.Sin(w)), s, s * .72, s * .92, paint(k)); } }
        // the coals when they glow, round the place where the view puts them (FORGE_X, .218, FORGE_Z): a little redder than the light the view gives them, dark on top
        internal static void Forgecoals(Sculpt m) { int from = m.Count; Coalbed(m, 1.10, k => { double v = .55 + .45 * Sculpt.Dice(k, 1033) * (1 - .4 * k / 30.0); return C(v, v * .70, v * .55); }); for (int k = from; k < m.Count; k++) { double deep = Math.Max(0, Math.Min(1, (.2230 - m.Pos[k * 3 + 1] + .010 * Sculpt.Dice(k / 9, 5)) / .0220)), v = .12 + 2.4 * deep * deep; for (int q = 0; q < 3; q++) m.Col[k * 3 + q] *= (float)v; m.Pos[k * 3] -= FORGE_X; m.Pos[k * 3 + 1] -= .2180; m.Pos[k * 3 + 2] -= FORGE_Z; } }
        // the smith's hammer: its handle from 0 along z, the head at .20
        internal static void Forgehammer(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, -.0060), C(0, 0, .0100), C(0, 0, .0900), C(0, 0, .1900), C(0, 0, .2220) }, new[] { .0070, .0092, .0070, .0076, .0070 }, HONEYWOOD, t => .88 + .20 * t, 9); Beam(m, C(.0020, 0, .2000), C(.0230, .0160, .0170), FORGED, 501, 1, .35); Beam(m, C(-.0310, 0, .2000), C(.0110, .0185, .0190), Lit(FORGED, 1.2), 503, 1, .35); m.Stick(new[] { C(.0230, 0, .2000), C(.0400, 0, .2000) }, new[] { .0150, .0040 }, FORGED, t => 1.3, 8);
        }
        // a horseshoe lying flat, open to -x, .08 across; white: the view gives it its heat
        internal static void Horseshoe(Sculpt m) => Horseshoe(m, C(1, 1, 1));
        static void Horseshoe(Sculpt m, double[] c)
        {
            Plate(m, 2, 18, (s, t) => { double w = (2 * t - 1) * 2.45, r = .0330 + (2 * s - 1) * .0078 * (1 - .25 * Math.Abs(2 * t - 1)); return C(.0060 + r * Math.Cos(w) * 1.06, 0, r * Math.Sin(w) * (1 - .10 * Math.Max(0, Math.Abs(w) - 1.5))); }, (s, t) => .0036, (s, t, up) => c); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double w = e * (.55 + .55 * k), r = .0330; Orb(m, C(.0060 + r * Math.Cos(w) * 1.06, .0036, r * Math.Sin(w)), .0022, .0008, .0022, y => Lit(c, .4), 6, 4); }
        }
    }
}
