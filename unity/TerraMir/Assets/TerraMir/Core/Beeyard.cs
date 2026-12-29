// Step U1054: the apiary. The page had six boxes for hives, whose paints Core/Cladding took for woven cloth, thatch and leaves, a wedge of straw for the roof of the hut and planks for the fence. Now the
// hives are built of boards with cream corners, a landing board and a painted sign over the way in, by which the bees find their home; the hut is of logs under a thatch as thick as a hand, the fence is
// woven of hazel with jugs drying on its posts, and a board with a bee hangs over the gate. The roofs of the hives are not here: the beekeeper lifts them (Core/Wayfarers, HiveRoof).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] HAZELROD = { .335, .195, .088 }, THATCHING = { .690, .490, .185 }, JUGCLAY = { .500, .150, .058 };
        const int HUTLOG = 0x94643C;

        // ---- a roof of straw: four courses, each ending in a ragged step over the next, rolled at the eaves, with a scalloped cap held down by hazel rods
        static void Thatched(Sculpt m, Roofing r, int seed)
        {
            const int COURSES = 4, EACH = 6; const double THICK = .0560; double[] at = { 0, .10, .36, .66, .92, 1 }; int n = (int)Math.Round((r.To - r.From) / .0190); double U(int k) => r.From + (r.To - r.From) * k / n;
            foreach (int s in new[] { -1, 1 })
            {
                int from = m.Count, first = m.Tri.Count, rows = COURSES * EACH + 3; for (int u = 0; u < rows; u++) for (int k = 0; k <= n; k++)
                {
                    int c = Math.Min(COURSES - 1, u / EACH), e = u - c * EACH; double own = Sculpt.Dice(k + c * 53, seed + s), light, t, h; if (e < EACH)
                    {
                        // from the ridge down: e 0 lies in the shade under the ragged end of the course above
                        double f = at[e]; t = 1 - (c + f) / COURSES + (e == EACH - 1 ? .052 * (own - .6) : e == 0 ? (c == 0 ? 0 : .036) : 0); h = THICK * (.60 + .48 * f) + .0130 * (own - .5) * Math.Min(1, f * 2); light = e == 0 ? .40 : (e == 1 ? .66 : .78) + .46 * own * own;
                    }
                    else { t = e == EACH ? -.022 + .020 * (own - .5) : e == EACH + 1 ? -.004 : .10; h = e == EACH ? THICK * .42 : e == EACH + 1 ? -.0100 : -.0180; light = e == EACH ? .62 + .3 * own : .46; }
                    m.Corner(r.On(s, U(k), t, h), r.Up(s, t), THATCHING, light);
                }
                for (int u = 0; u + 1 < rows; u++) for (int k = 0; k < n; k++) { int a = from + u * (n + 1) + k, b = a + 1, a2 = a + n + 1, b2 = a2 + 1; m.Tri.AddRange(s > 0 ? new[] { a, b, a2, b, b2, a2 } : new[] { a, a2, b, b, a2, b2 }); } Upwards(m, from, first, r, s);      // step U1099: laid as they are: Face turned what looks down under the ragged end of a course to the inside, and there the roof had holes
                // step U1099: the straw from below: between the laths the sky was seen
                { int o = m.Count; for (int k = 0; k <= 4; k++) { double t = k / 4.0; var g = r.Up(s, t); foreach (double u in new[] { r.From, r.To }) m.Corner(r.On(s, u, t, -.0120), C(-g[0], -g[1], -g[2]), THATCHING, .42); } for (int k = 0; k < 4; k++) { int a = o + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
                // the laths it lies on, seen from below where it stands out over the walls
                for (int k = 0; k < 9; k++) { double t0 = .04 + .96 * k / 9, t1 = .04 + .96 * (k + 1) / 9; var g = r.Up(s, t0); int o = m.Count; foreach (double t in new[] { t0, t1 - .012 }) foreach (double u in new[] { r.From, r.To }) m.Corner(r.On(s, u, t, -.0180), C(-g[0], -g[1], -g[2]), HAZELROD, .95); m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
                // the cut ends of the straw at both gables
                foreach (double end in new[] { r.From, r.To })
                {
                    var way = r.Way(end == r.From ? -1 : 1, 0, 0); int o = m.Count; for (int k = 0; k <= 16; k++) { double t = 1 - k / 16.0; int c = Math.Min(COURSES - 1, k * COURSES / 16); double f = k * COURSES / 16.0 - c; m.Corner(r.On(s, end, t, THICK * (.62 + .46 * f)), way, THATCHING, .70 + .16 * Sculpt.Dice(k, seed + 3)); m.Corner(r.On(s, end, t, -.0180), way, THATCHING, .48); }
                    for (int k = 0; k < 16; k++) { int a = o + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
                }
            }
            // the cap: over the ridge, its edge in scallops, two rods along each side and a zigzag between them
            {
                const int W = 10; int from = m.Count, first = m.Tri.Count; double Reach(int k) => .235 + .055 * Math.Abs(Math.Sin(Math.PI * k / n * Math.Round(n / 9.0))); double[] Cap(int k, double w, double more) { double a = Math.Abs(w), t = 1 - a * Reach(k); var p = r.On(w < 0 ? -1 : 1, U(k), t, THICK * (.62 + .30 * a) + .0200 + more); if (a < .30) { double v = 1 - a / .30; var q = r.P(U(k), r.Top + THICK * 1.12 + .0200 + more, 0); p = Mix(p, q, v * v * (3 - 2 * v)); } return p; }
                for (int i = 0; i <= W; i++) for (int k = 0; k <= n; k++) { double w = i * 2.0 / W - 1; m.Corner(Cap(k, w, (i == 0 || i == W ? -.0170 : 0) + .0060 * (Sculpt.Dice(k, seed + 11) - .5)), C(0, 1, 0), THATCHING, (i == 0 || i == W ? .50 : .92) + .36 * (Sculpt.Dice(k, seed + 12) - .4)); } for (int i = 0; i < W; i++) for (int k = 0; k < n; k++) { int a = from + i * (n + 1) + k, b = a + 1, a2 = a + n + 1, b2 = a2 + 1; m.Face(a, b, a2); m.Face(b, b2, a2); } Upwards(m, from, first, r, 0);
                foreach (int k0 in new[] { 0, n }) { var way = r.Way(k0 == 0 ? -1 : 1, 0, 0); int o = m.Count; for (int i = 0; i <= W; i++) { double w = i * 2.0 / W - 1; m.Corner(Cap(k0, w, 0), way, THATCHING, .74); m.Corner(Cap(k0, w, -.0300), way, THATCHING, .50); } for (int i = 0; i < W; i++) { int a = o + i * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
                // and at the top of a gable, where the two slopes meet under the cap
                foreach (int k0 in new[] { 0, n }) { double end = U(k0) + (k0 == 0 ? .004 : -.004); var way = r.Way(k0 == 0 ? -1 : 1, 0, 0); var a = Cap(k0, 0, -.0200); int o = m.Corner(r.P(end, a[1], 0), way, THATCHING, .55); foreach (int s in new[] { -1, 1 }) { var b = r.On(s, end, .96, THICK * .70); m.Corner(b, way, THATCHING, .55); } m.Corner(r.P(end, r.On(1, end, .93, -.0180)[1], 0), way, THATCHING, .42); m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
                foreach (int s in new[] { -1, 1 }) { foreach (double w in new[] { .36, .74 }) { var rod = new double[7][]; for (int k = 0; k < 7; k++) rod[k] = Cap(k * n / 6, w * s, .0060); m.Stick(rod, Even(7, .0068), HAZELROD, t => 1.15, 5); } int zig = n / 4; var cross = new double[zig + 1][]; for (int k = 0; k <= zig; k++) cross[k] = Cap(k * n / zig, s * (k % 2 == 0 ? .36 : .74), .0080); m.Stick(cross, Even(zig + 1, .0052), HAZELROD, t => .95, 4); }
            }
        }
        // the light on a surface of these triangles, whichever way round they were laid: it looks out of the roof
        static void Upwards(Sculpt m, int from, int first, Roofing r, int side)
        {
            m.Light(from, first); int up = 0, n = m.Count - from; for (int k = from; k < m.Count; k++) { double y = m.Nor[k * 3 + 1]; if (y > 0) up++; } if (up * 2 >= n) return;
            for (int k = from * 3; k < m.Count * 3; k++) m.Nor[k] = -m.Nor[k]; for (int t = first; t < m.Tri.Count; t += 3) { int a = m.Tri[t + 1]; m.Tri[t + 1] = m.Tri[t + 2]; m.Tri[t + 2] = a; }
        }

        // ---- a hive of two boxes. which: the sign painted on it
        static void Beehive(Sculpt m, double x, double z, double[] paint, int which)
        {
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Slat(m, C(x + a * .1520, 0, z + b * .1220), C(x + a * .1230, .1450, z + b * .1020), C(0, 0, b), .0145, .0145, OAKEN, 9701 + a + b * 2); foreach (int b in new[] { -1, 1 }) Slat(m, C(x - .1280, .0820, z + b * .1080), C(x + .1280, .0820, z + b * .1080), C(0, 0, b), .0100, .0065, OAKEN, 9706);
            Beam(m, C(x, .1520, z), C(.1930, .0110, .1630), PINEWOOD, 9707 + which, 2, .3); Tooth(m, C(x, .3060, z), .1720, .1425, .1420, Lit(paint, .30)); Tooth(m, C(x, .4488, z), .1640, .0010, .1340, C(.050, .032, .018)); for (int k = 0; k < 7; k++) Tooth(m, C(x - .1350 + .0450 * k, .4500, z), .0090, .0020, .1300, Lit(PINEWOOD, .9 + .2 * Sculpt.Dice(k, 9711)));
            // two boards to a wall in each box; the cream corners hide where they meet
            for (int k = 0; k < 4; k++) { double y = .1985 + .0720 * k + (k > 1 ? .0040 : 0); Beam(m, C(x, y, z + .1440), C(.1750, .0345, .0085), Lit(paint, .94 + .12 * Sculpt.Dice(k, 9721 + which)), 9731 + k + which * 20, 1, .22); Tooth(m, C(x, y, z - .1440), .1750, .0345, .0085, Lit(paint, .94 + .12 * Sculpt.Dice(k, 9723 + which))); foreach (int s in new[] { -1, 1 }) Tooth(m, C(x + s * .1740, y, z), .0085, .0345, .1450, Lit(paint, .90 + .14 * Sculpt.Dice(k + s, 9725 + which))); }
            foreach (int a in new[] { -1, 1 }) { foreach (int b in new[] { -1, 1 }) Tooth(m, C(x + a * .1770, .3060, z + b * .1470), .0105, .1425, .0105, LACEWOOD); Slat(m, C(x + a * .1840, .3950, z - .0450), C(x + a * .1840, .3950, z + .0450), C(a, 0, 0), .0100, .0080, LACEWOOD, 9761); }
            // the way in, a lath over it, the board they land on
            Tooth(m, C(x, .1790, z + .1530), .0640, .0110, .0012, C(.018, .012, .008)); Slat(m, C(x - .0760, .1970, z + .1560), C(x + .0760, .1970, z + .1560), C(0, 0, 1), .0070, .0050, LACEWOOD, 9763); Slat(m, C(x, .1640, z + .1520), C(x, .1500, z + .2350), C(0, 1, .17), .0800, .0050, Lit(PINEWOOD, 1.08), 9764);
            Posed(m, C(x, .3200, z + .1536), C(0, 0, 1), C(0, 1, 0), q => Hivesign(q, which));
        }
        // what is painted on the front of a hive, in dabs, one over the other; y: out of the wall, z: up
        static void Hivesign(Sculpt q, int which)
        {
            int over = 0; void Dab(double x, double z, double rx, double rz, double turn, double[] c) { var p = new double[12][]; double o = .0004 * ++over, a = Math.Cos(turn), b = Math.Sin(turn); for (int k = 0; k < 12; k++) { double w = 2 * Math.PI * k / 12, u = Math.Cos(w) * rx, v = Math.Sin(w) * rz; p[k] = C(x + u * a - v * b, .0004 + o, z + u * b + v * a); } Inlay(q, C(0, 1, 0), c, 1, p); }
            double[] white = SAILWHITE, gold = LEAFGOLD, leaf = C(.085, .260, .075), rose = C(.640, .095, .080), black = C(.030, .024, .020); void Petals(double x, double z, int n, double r, double wide, double[] c, double turn = 0) { for (int k = 0; k < n; k++) { double w = 2 * Math.PI * k / n + turn; Dab(x + Math.Cos(w) * r * .62, z + Math.Sin(w) * r * .62, r * .46, wide, w, c); } }
            switch (which)
            {
                case 0: Petals(0, 0, 9, .0620, .0125, white); Dab(0, 0, .0190, .0190, 0, gold); break;                                                                                               // a daisy
                case 1: foreach (int s in new[] { -1, 1 }) Dab(s * .0190, .0130, .0270, .0270, 0, rose); { var p = new double[22][]; for (int k = 0; k < 22; k++) { double w = 2 * Math.PI * k / 22; p[k] = C(16 * Math.Pow(Math.Sin(w), 3) * .0031, .0014, (13 * Math.Cos(w) - 5 * Math.Cos(2 * w) - 2 * Math.Cos(3 * w) - Math.Cos(4 * w)) * .0031); } Inlay(q, C(0, 1, 0), rose, 1, p); } over = 3; Dab(-.0200, .0200, .0070, .0110, .6, Lit(white, .95)); break;      // a heart
                case 2: Petals(0, 0, 12, .0700, .0060, gold); Dab(0, 0, .0310, .0310, 0, gold); Dab(-.0100, .0060, .0036, .0046, 0, black); Dab(.0100, .0060, .0036, .0046, 0, black); Dab(0, -.0090, .0110, .0030, 0, rose); break;      // the sun
                case 3: Petals(0, 0, 5, .0600, .0200, white, Math.PI / 2); Petals(0, 0, 5, .0280, .0050, gold, Math.PI / 2); Dab(0, 0, .0110, .0110, 0, gold); break;                                 // apple blossom
                case 4: Dab(0, -.0280, .0036, .0330, 0, leaf); foreach (int s in new[] { -1, 1 }) Dab(s * .0190, -.0330, .0250, .0075, s * .9, leaf); Dab(-.0140, .0260, .0130, .0290, .20, rose); Dab(.0140, .0260, .0130, .0290, -.20, rose); Dab(0, .0240, .0130, .0310, 0, Lit(rose, 1.35)); break;      // a tulip
                default: foreach (int s in new[] { -1, 1 }) { Dab(s * .0230, .0240, .0270, .0140, s * .5, white); Dab(s * .0210, .0060, .0190, .0100, -s * .1, Lit(white, .9)); } Dab(0, -.0060, .0170, .0340, 0, gold); foreach (double z in new[] { -.0220, -.0080, .0060 }) Dab(0, z, .0160, .0042, 0, black); Dab(0, .0300, .0125, .0110, 0, black); break;      // a bee
            }
            if (which < 6) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) Dab(s * (.0880 + .0220 * k), 0, .0060 - .0012 * k, .0060 - .0012 * k, 0, which == 1 || which == 4 ? rose : white);
        }

        // a hive of straw rope on a stump; at: the middle of its foot
        static void Strawhive(Sculpt m, double[] at)
        {
            Timber(m, C(at[0], at[1] - .0300, at[2]), C(at[0], at[1] + .1150, at[2]), .0900, .0840, 9771, null, .08, 11); Posed(m, C(at[0], at[1] + .1150, at[2]), C(0, 1, 0), C(0, 0, 1), q =>
            {
                Beam(q, C(0, .0090, .0100), C(.1080, .0090, .1100), PINEWOOD, 9773, 3, .3); const int COILS = 8; var row = new double[COILS * 3 + 2, 2]; double Wide(double t) => .0980 * Math.Pow(Math.Max(0, 1 - Math.Pow(t, 2.8)), .5); row[0, 0] = .0800; row[0, 1] = .0180; for (int k = 0; k < COILS * 3; k++) { double t = (k + .5) / (COILS * 3); row[k + 1, 0] = Wide(t) + (k % 3 == 0 ? -.0035 : k % 3 == 1 ? .0040 : .0030); row[k + 1, 1] = .0190 + .1560 * t; } row[COILS * 3 + 1, 0] = 0; row[COILS * 3 + 1, 1] = .1770;
                Turn(q, row, 16, (k, w) => Lit(THATCHING, k % 3 == 1 ? .58 : .96 + .16 * Math.Sin(w * 8 + k))); Fittings.Drum(q, C(0, .0460, .0820), C(0, .1, 1), .0190, .0240, .0220, THATCHING, 12, C(.030, .020, .012)); q.Stick(new[] { C(-.0200, .1680, 0), C(-.0170, .1880, 0), C(0, .1980, 0), C(.0170, .1880, 0), C(.0200, .1680, 0) }, Even(5, .0052), THATCHING, t => .9, 5);
            });
        }
        // honey in a jar whose lid is tied over with cloth
        static void Honeyjar(Sculpt m, double[] at, double size, double[] cloth) => Ornaments.Put(m, q =>
        {
            Turn(q, new[,] { { 0, .0005 }, { .0190, .0005 }, { .0230, .0040 }, { .0235, .0340 }, { .0190, .0400 }, { .0190, .0420 }, { .0262, .0400 }, { .0240, .0470 }, { .0222, .0520 }, { .0130, .0550 }, { 0, .0555 } }, 12, (k, w) => k < 5 ? Lit(C(.780, .330, .022), k < 2 ? .7 : 1 + .5 * Math.Pow(Math.Max(0, Math.Cos(w - .9)), 12)) : Lit(cloth, k == 6 ? .8 + .25 * Math.Sin(w * 8) : 1)); q.Stick(Circle(C(0, .0440, 0), .0225, 10), Even(11, .0015), HEMPEN, t => 1, 4);
        }, at, size);

        // rods woven round stakes, from a to b along the ground
        static void Wovenfence(Sculpt m, double[] a, double[] b, int seed)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); d = Sculpt.Unit(d); var side = C(-d[2], 0, d[0]); int n = Math.Max(2, (int)Math.Round(l / .1330)); const int LEVELS = 5;
            for (int k = 1; k < n; k++) { double u = l * k / n, high = .2750 + .0350 * Sculpt.Dice(k, seed); var foot = Plus(a, d, u); m.Stick(new[] { C(foot[0], .0400, foot[2]), C(foot[0], high, foot[2]) }, new[] { .0130, .0100 }, HAZELROD, t => .72 + .1 * t, 4); }
            for (int r = 0; r < LEVELS; r++)
            {
                var rod = new double[n + 1][]; var wide = new double[n + 1]; double tone = .82 + .42 * Sculpt.Dice(r, seed + 5); for (int k = 0; k <= n; k++) { double off = (k + r) % 2 == 0 ? .0170 : -.0170, u = l * k / n; var p = Plus(Plus(a, d, u), side, off); rod[k] = C(p[0], .0640 + .0440 * r + .0080 * (Sculpt.Dice(k, r + seed) - .5), p[2]); wide[k] = .0190 - .0050 * Math.Abs(2.0 * k / n - 1); } m.Stick(rod, wide, HAZELROD, t => tone, 4);
            }
        }
        static void Beejug(Sculpt m, double x, double z, int seed) => Posed(m, C(x, .3080, z), Sculpt.Unit(C(.16 * (Sculpt.Dice(seed, 1) - .5), 1, .16 * (Sculpt.Dice(seed, 2) - .5))), null, q => Turn(q, new[,] { { .0240, .0020 }, { .0330, 0 }, { .0345, .0060 }, { .0280, .0150 }, { .0330, .0270 }, { .0480, .0430 }, { .0510, .0600 }, { .0450, .0820 }, { .0320, .0980 }, { 0, .1000 } }, 12, (k, w) => k == 5 ? C(.820, .700, .480) : Lit(JUGCLAY, .92 + .10 * Math.Sin(w * 2 + seed) + (k == 6 ? .1 : 0))));

        // ---- what comes in the place of this part of the apiary; false: it stays
        internal static bool Beeyard(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (q.Faces == 28 && y > .3 && y < .4) { if (Math.Abs(x + .5) > .02) Beejug(m, x, z < 1 ? .266 : 1.86, (int)(x * 7 + z * 3)); return true; } if (q.Faces == 24 && Math.Abs(z + .745) < .01) return true;      // jugs; the hut's logs
            if (q.Faces == 60 && At(-.3, .18, -1.5)) { Garrison.Cask(m, x, .0500, z, .1080, .3100, 9781); return true; } if (q.Faces == 32 && Math.Abs(x + .3) < .01 && Math.Abs(z + 1.5) < .01) return true;
            if (q.Faces == 44 && At(-1.45, .265, -.62)) { Posed(m, C(x, .1920, z), C(0, 1, 0), C(0, 0, 1), e => { Turn(e, new[,] { { 0, 0 }, { .0360, 0 }, { .0390, .0040 }, { .0390, .0720 }, { .0360, .0800 }, { .0240, .0960 }, { .0230, .1120 }, { .0300, .1140 }, { .0300, .1240 }, { .0100, .1300 }, { .0080, .1380 }, { 0, .1390 } }, 18, (k, w) => Lit(TIN, (k > 5 ? 1.05 : .92) + .45 * Math.Pow(Math.Max(0, Math.Cos(w - .8)), 6))); foreach (int s in new[] { -1, 1 }) e.Stick(new[] { C(s * .0230, .1040, 0), C(s * .0420, .1030, 0), C(s * .0440, .0800, 0), C(s * .0370, .0700, 0) }, Even(4, .0034), TIN, t => .8, 5); }); return true; }
            if (q.Faces != 12 && q.Faces != 24) return false;
            // the hut
            if (At(-1.1, .925, -1.25))
            {
                var r = new Roofing { AlongX = true, U0 = -1.7500, U1 = -.4500, Mid = -1.2500, Wide = .5000, Over = .1240, End = .1350, Eave = .6500, Top = 1.1300, Bend = .05 }; Thatched(m, r, 9801); foreach (int s in new[] { -1, 1 }) { Gablewall(m, r, s, .6600, PINEWOOD, OAKEN, 9805 + s); foreach (var (v, h) in new[] { (0.0, 1.0750), (-.4650, .6900), (.4650, .6900) }) Timber(m, C(s > 0 ? -.4700 : -1.7300, h, r.Mid + v), C(s > 0 ? -.3450 : -1.8550, h, r.Mid + v), .0300, .0290, 9809 + s, null, .05, 9); }
                Walled(m, C(-1.7900, .0300, -1.7900), C(-.4100, .0950, -.7100), 1, .1500, FIELDSTONES, 9812, .0090); Loghouse(m, -1.7450, -.4550, -1.7450, -.7550, .0850, .6600, .0400, HUTLOG, 9815, C5(0, -1.2650, -.9350, 0, .5600), C5(0, -.8300, -.5300, .2900, .5700)); return true;
            }
            if (At(-1.1, 1.18, -1.25) || At(-1.75, .44, -1.25)) return true;      // the page's ridge; a pane that stood across the wall
            // the bench by the door, with honey on it
            if (At(-1.55, .17, -.62)) { foreach (int s in new[] { -1, 1 }) Beam(m, C(x, .1790, z + s * .0330), C(.2250, .0130, .0310), HONEYWOOD, 9821 + s, 2, .4); Honeyjar(m, C(-1.5450, .1920, -.6250), 1.05, SAILWHITE); Honeyjar(m, C(-1.6100, .1920, -.6050), 1.05, CURTAINTEAL); Honeyjar(m, C(-1.6780, .1920, -.6300), 1.05, C(.640, .095, .080)); return true; }
            if (Math.Abs(z + .62) < .01 && y < .1 && x < -1.3) { foreach (int s in new[] { -1, 1 }) Slat(m, C(x, .0300, z + s * .0520), C(x, .1700, z + s * .0320), C(Math.Sign(x + 1.55), 0, 0), .0150, .0150, OAKEN, 9825); return true; }
            // the hives: all of one is made where its body stands
            foreach (double row in new[] { -1.2, -.15 }) foreach (double w in new[] { .25, .95, 1.6 }) if (Math.Abs(x - w) < .2 && Math.Abs(z - row) < .2 && y < .31) { if (Math.Abs(q.Half(0) - .18) < .005 && q.Half(1) > .14) Beehive(m, w, row, q.Col, (row < -1 ? 0 : 3) + (w < .5 ? 0 : w < 1.2 ? 1 : 2)); return true; }
            // the fence, its posts, the gate
            if (Math.Abs(Math.Abs(x) - 1.86) < .01 && q.Half(2) > .4 || Math.Abs(Math.Abs(z) - 1.86) < .01 && q.Half(0) > .4)
            {
                if (q.Half(1) < .1) return true; if (q.Half(0) > .4) Wovenfence(m, C(q.Lo[0], 0, z), C(q.Hi[0], 0, z), 9831 + (int)(z * 3 + x * 5)); else Wovenfence(m, C(x, 0, q.Lo[2]), C(x, 0, q.Hi[2]), 9835 + (int)(x * 3)); if (z < -1.8) Strawhive(m, C(-1.6200, .0450, .1200)); return true;
            }
            if (Math.Abs(y - .16) < .01 && q.Half(0) < .025 && q.Half(2) < .025)
            {
                bool gate = z > 1.8 && (At(-1, .16, 1.86) || At(-.5, .16, 1.86)); Fencepost(m, x, z, .0350, gate ? .7200 : .3150, gate ? .0290 : .0235, OAKEN, 9841 + (int)(x * 13 + z * 7)); if (gate && x < -.8)
                {
                    Timber(m, C(-1.0900, .7300, z), C(-.4100, .7300, z), .0240, .0220, 9845, null, .06, 8); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(-.7500 + s * .0480, .7200, z), C(-.7500 + s * .0480, .6650, z) }, Even(2, .0030), HEMPEN, t => 1, 4);
                    foreach (int s in new[] { -1, 1 }) Posed(m, C(-.7500, .6050, z), C(0, 0, s), C(0, 1, 0), e => { if (s > 0) Turn(e, new[,] { { 0, -.0090 }, { .0720, -.0090 }, { .0750, -.0050 }, { .0750, .0060 }, { .0720, .0095 }, { .0660, .0095 }, { .0650, .0080 }, { 0, .0080 } }, 24, (k, w) => k < 6 ? LEAFGOLD : CURTAINTEAL); else Turn(e, new[,] { { .0650, .0090 }, { .0650, .0096 }, { 0, .0096 } }, 24, (k, w) => CURTAINTEAL); Posed(e, C(0, s > 0 ? .0082 : .0098, 0), C(0, 1, 0), C(0, 0, 1), f => Hivesign(f, 6)); });
                }
                return true;
            }
            return false;
        }
    }
}
