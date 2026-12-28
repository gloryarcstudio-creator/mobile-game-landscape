// Step U1042: the museum as a small temple of finds (columns with grooves, a frieze, a gable with an ammonite, a ribbed gilded dome) and the gardener's cottage under green tiles, grown over with ivy.
// Made like the workshops (Core/Workshops): the walls, doors and windows of the page stay, Core/Joinery finds them there. In the model's own space (y up, the door looks to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] MARBLE = { .800, .735, .610 }, LEAFGOLD = { .86, .55, .12 }, IVYGREEN = { .070, .270, .060 };
        static readonly double[][] HEWNSTONES = { new[] { .640, .590, .480 }, new[] { .560, .515, .420 }, new[] { .700, .640, .520 }, new[] { .600, .540, .430 } };

        // a column: a round foot on a square one, a shaft with twelve grooves that swells a little, a cushion and a square slab under the beam
        static void Fluted(Sculpt m, double x, double z, double y0, double y1, double r, double[] c, int seed, int sides = 24)
        {
            Beam(m, C(x, y0 + .011, z), C(r * 1.42, .0110, r * 1.42), c, seed, 1, .3); Beam(m, C(x, y1 - .013, z), C(r * 1.48, .0130, r * 1.48), c, seed + 1, 1, .3); double h = y1 - y0;
            Ornaments.Put(m, q => Turn(q, new[,] { { r * 1.18, .022 }, { r * 1.32, .031 }, { r * 1.18, .041 }, { r * 1.02, .046 }, { r, .056 }, { r * 1.03, h * .34 }, { r * .97, h * .64 }, { r * .84, h - .076 }, { r * .84, h - .066 }, { r * .96, h - .061 }, { r * .96, h - .055 }, { r * .90, h - .052 }, { r * 1.30, h - .026 } }, sides, (k, w) => Lit(c, k >= 4 && k <= 7 ? (Math.Round(w * sides / 6.2832) % 2 == 0 ? 1.04 : .74) : k < 4 ? .98 : 1.05), (k, w) => k >= 4 && k <= 7 && Math.Round(w * sides / 6.2832) % 2 != 0 ? .90 : 1), C(x, y0, z), 1);
        }

        // an ammonite standing on a wall that looks along z: a ribbed coil that grows as it winds
        static void Ammonite(Sculpt m, double[] o, double r, double[] c, int N = 60, int sides = 8)
        {
            var way = new double[N + 1][]; var wide = new double[N + 1]; for (int k = 0; k <= N; k++) { double t = (double)k / N, a = -.6 + t * 2 * Math.PI * 2.35, d = r * .74 * Math.Pow(t, .92); way[k] = C(o[0] + Math.Cos(a) * d, o[1] + Math.Sin(a) * d, o[2] + r * .10 * (1 - t * .5)); wide[k] = r * (.050 + .215 * t) * (k % 2 == 0 ? 1.10 : .88); } m.Stick(way, wide, c, t => 1.04, sides);
        }

        // a fern pressed into the stone: a stem that bows outwards, fronds to both sides, shorter towards the tip; s = -1 or 1, the way it leads along x
        static void Fernleaf(Sculpt m, double[] o, int s, double length, double[] c)
        {
            double[] On(double t) => C(o[0] + s * length * t, o[1] + .062 * Math.Sin(t * 2.6) - .020 * t, o[2] + .006); var way = new double[9][]; for (int k = 0; k <= 8; k++) way[k] = On(k / 8.0); m.Stick(way, new[] { .0070, .0068, .0064, .0060, .0054, .0048, .0040, .0032, .0020 }, c, t => .95, 5);
            for (int k = 0; k < 9; k++) { double t = .10 + k * .098, l = .066 * (1 - t * .62) * Math.Min(1, .62 + k * .19); var a = On(t); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { a, C(a[0] + s * l * .42, a[1] + e * l * .56, a[2] + .004), C(a[0] + s * l * .95, a[1] + e * l * .74, a[2]) }, new[] { .0058, .0070, .0016 }, c, q => 1.08, 5); }
        }

        internal static bool Gallery(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 12 && q.Hi[1] > 1.3)
            {
                var r = new Roofing { AlongX = false, U0 = -.650, U1 = .430, Mid = 0, Wide = .745, Over = .072, End = .080, Eave = .940, Top = 1.318, Rgb = 0x5F7F8F, Bend = .06 }; Roofed(m, r, Laid.Beaver, 10, .082, MARBLE, 5301);
                // the frieze under it with its row of teeth, the gables with their frames
                Beam(m, C(0, .872, -.118), C(.748, .0330, .5440), MARBLE, 5310, 1, .15); Beam(m, C(0, .916, -.118), C(.774, .0130, .5700), Lit(MARBLE, 1.06), 5311, 1, .5); for (int k = 0; k < 19; k++) Beam(m, C((k - 9) * .079, .893, .4330), C(.0190, .0100, .0075), Lit(MARBLE, 1.05), 5312 + k, 1, .4);
                foreach (int s in new[] { -1, 1 })
                {
                    double z = s > 0 ? .424 : -.644; var n = C(0, 0, s); const int CUT = 10; int f = m.Count; for (int k = 0; k <= CUT; k++) { double v = -.752 + 1.504 * k / CUT; m.Corner(C(v, .925, z), n, MARBLE, .80); m.Corner(C(v, r.Y(v) - .006, z), n, MARBLE, .66); } for (int k = 0; k < CUT; k++) { int o = f + k * 2; m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
                    foreach (int e in new[] { -1, 1 }) Slat(m, C(e * .735, .952, z + s * .012), C(0, 1.270, z + s * .012), n, .0140, .0120, Lit(MARBLE, 1.04), 5340 + e); Slat(m, C(-.735, .938, z + s * .012), C(.735, .938, z + s * .012), n, .0130, .0120, Lit(MARBLE, 1.04), 5343);
                }
                Posed(m, C(0, 1.075, .4260), C(0, 0, 1), C(0, 1, 0), b => Turn(b, new[,] { { .1120, 0 }, { .1120, .0100 }, { .1040, .0160 }, { .0960, .0160 }, { .0930, .0080 }, { 0, .0080 } }, 28, (k, w) => k < 5 ? LEAFGOLD : CURTAINTEAL)); Ammonite(m, C(-.004, 1.078, .4400), .0820, LEAFGOLD); foreach (int s in new[] { -1, 1 }) Fernleaf(m, C(s * .140, .972, .4300), s, .400, LEAFGOLD);
                // the walls: a course of dressed stones, flat pillars with their heads
                Walled(m, C(-.700, .118, -.660), C(.700, .196, .2160), 1, .1700, HEWNSTONES, 5350, .0070); foreach (int s in new[] { -1, 1 }) foreach (double z in new[] { -.605, -.345, -.085, .160 }) { Beam(m, C(s * .684, .505, z), C(.0170, .3100, .0360), MARBLE, 5360, 1, .3); Beam(m, C(s * .688, .822, z), C(.0230, .0150, .0440), Lit(MARBLE, 1.05), 5361, 1, .4); }
                foreach (double x in new[] { -.640, -.215, .215, .640 }) { Beam(m, C(x, .505, -.644), C(.0360, .3100, .0170), MARBLE, 5362, 1, .3); Beam(m, C(x, .822, -.648), C(.0440, .0150, .0230), Lit(MARBLE, 1.05), 5363, 1, .4); }
                // the steps before the platform
                for (int k = 0; k < 2; k++) Beam(m, C(0, .0205 - .0200 * k, .735 + .055 * k), C(.400 + .040 * k, .0655 - .0200 * k, .0550), Lit(MARBLE, .92), 5370 + k, 1, .3); return true;
            }
            if (q.Faces == 12 && q.Half(0) > .69 && q.Lo[1] > .8) return true;                                              // the page's beams: the frieze has their place
            if (q.Faces == 32) { Fluted(m, q.Mid(0), q.Mid(2), .120, .842, .0500, MARBLE, 5380 + (int)(q.Mid(0) * 20)); return true; }
            if (q.Faces == 132)
            {
                Ornaments.Put(m, b => { Turn(b, new[,] { { .226, 0 }, { .226, .1050 }, { .240, .1120 }, { .240, .1240 }, { .222, .1300 } }, 28, (k, w) => Lit(MARBLE, k < 2 ? .95 : 1.06)); Turn(b, new[,] { { .218, .1280 }, { .216, .1600 }, { .200, .2080 }, { .166, .2540 }, { .116, .2880 }, { .058, .3060 }, { .030, .3110 }, { .030, .3240 }, { 0, .3280 } }, 32, (k, w) => Lit(LEAFGOLD, Math.Round(w * 32 / 6.2832) % 4 == 0 ? 1.22 : .92), (k, w) => k < 6 && Math.Round(w * 32 / 6.2832) % 4 == 0 ? 1.045 : 1);
                    for (int k = 0; k < 8; k++) { double w = Math.PI * (k + .5) / 4; var n = C(Math.Sin(w), 0, Math.Cos(w)); var u = C(Math.Cos(w), 0, -Math.Sin(w)); double[] A(double s, double y) => C(n[0] * .2275 + u[0] * s, y, n[2] * .2275 + u[2] * s); Inlay(b, n, C(.045, .135, .255), 1, A(-.030, .024), A(.030, .024), A(.030, .072), A(.018, .090), A(0, .096), A(-.018, .090), A(-.030, .072)); } }, C(q.Mid(0), 1.176, q.Mid(2)), 1); return true;
            }
            if (q.Faces == 24) { double x = q.Mid(0), z = q.Mid(2); m.Stick(new[] { C(x, 1.490, z), C(x, 1.560, z), C(x, 1.670, z) }, new[] { .0140, .0085, .0020 }, LEAFGOLD, t => 1.1, 8); Orb(m, C(x, 1.555, z), .0260, .0260, .0260, y => Lit(LEAFGOLD, 1.1), 12, 7); return true; }
            if (q.Faces == 12 && q.Half(1) < .035 && q.Lo[1] > .05 && q.Lo[1] < .13 && q.Half(0) > .3) { if (q.Hi[1] > .15) { Beam(m, C(0, .1400, .345), C(.430, .0200, .1350), Lit(MARBLE, .96), 5390, 1, .3); Beam(m, C(0, .1700, .290), C(.370, .0120, .0800), Lit(MARBLE, 1.02), 5391, 1, .3); } return true; }
            if (q.Faces == 12 && q.Mid(1) > .7 && q.Mid(1) < .76 && q.Half(2) < .02)
            {
                Beam(m, C(0, .740, .2230), C(.2350, .0620, .0140), LEAFGOLD, 5392, 1, .4); Beam(m, C(0, .740, .2330), C(.2200, .0480, .0080), CURTAINTEAL, 5393, 1, .2); Ammonite(m, C(0, .739, .2410), .0360, LEAFGOLD, 34, 5); foreach (int s in new[] { -1, 1 }) { Starlet(m, C(s * .100, .740, .2425), C(0, 0, 1), .0260, LEAFGOLD); Starlet(m, C(s * .168, .740, .2425), C(0, 0, 1), .0170, LEAFGOLD); } return true;
            }
            if (q.Faces == 12 && Math.Abs(Math.Abs(q.Mid(0)) - .68) < .03 && q.Hi[1] < .4) { double x = q.Mid(0), z = q.Mid(2); Beam(m, C(x, .137, z), C(.0920, .0170, .0920), MARBLE, 5394, 1, .4); Beam(m, C(x, .250, z), C(.0720, .1000, .0720), Lit(MARBLE, .95), 5395, 1, .15); Beam(m, C(x, .363, z), C(.0900, .0170, .0900), Lit(MARBLE, 1.05), 5396, 1, .4); foreach (int s in new[] { -1, 1 }) { Slat(m, C(x - .044, .175, z + s * .0730), C(x - .044, .322, z + s * .0730), C(0, 0, s), .0060, .0040, MARBLE, 5397); Slat(m, C(x + .044, .175, z + s * .0730), C(x + .044, .322, z + s * .0730), C(0, 0, s), .0060, .0040, MARBLE, 5398); } return true; }
            return false;
        }

        // ---- the gardener's cottage: green tiles, ivy up its side, a barrel under the eaves, pumpkins on a trellis
        internal static bool Gardenhouse(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 12 && q.Hi[1] > 1.0)
            {
                var r = new Roofing { AlongX = true, U0 = -.65, U1 = .35, Mid = -.10, Wide = .400, Over = .130, End = .125, Eave = .578, Top = 1.080, Rgb = 0x6F9A62 }; Roofed(m, r, Laid.Beaver, 9, .080, OAKEN, 5401); foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, .585, PINEWOOD, OAKEN, 5440 + e);
                Framed(m, -.65, .35, -.50, .30, .040, .600, .0290, OAKEN, 5460); Walled(m, C(-.686, -.030, -.536), C(.386, .044, .336), 1, .1450, FIELDSTONES, 5470, .0090); Beam(m, C(-.150, .016, .392), C(.150, .024, .062), Lit(FIELDSTONE, 1.1), 5471, 1, .30);
                Struts(m, false, .30, 1, .0160, OAKEN, 5480, C4(-.306, .055, -.306, .560), C4(.006, .055, .006, .560), C4(-.545, .135, -.365, .135), C4(.065, .135, .245, .135)); Struts(m, false, -.50, -1, .0160, OAKEN, 5490, C4(-.320, .055, -.320, .560), C4(.020, .055, .020, .560), C4(-.616, .075, -.340, .540), C4(.316, .075, .040, .540), C4(-.300, .310, 0, .310));
                foreach (int s in new[] { -1, 1 }) Struts(m, true, s < 0 ? -.65 : .35, s, .0160, OAKEN, 5500, C4(-.268, .055, -.268, .560), C4(.068, .055, .068, .560), C4(-.470, .075, -.285, .360), C4(.270, .075, .085, .360));
                // the ivy: a stem from the ground up the corner and along the gable, leaves all along it
                var stem = new[] { C(-.690, .000, .275), C(-.684, .180, .235), C(-.688, .360, .262), C(-.686, .520, .205), C(-.690, .660, .120), C(-.690, .800, .030), C(-.690, .905, -.070) }; m.Stick(stem, new[] { .0120, .0110, .0100, .0085, .0070, .0055, .0030 }, OAKEN, t => .9, 5); for (int k = 0; k + 1 < stem.Length; k++) Monuments.Ivy(m, stem[k], stem[k + 1], C(-1, 0, 0), .150 - .012 * k, 13, 5510 + k); Monuments.Ivy(m, C(-.640, .040, .335), C(-.610, .520, .335), C(0, 0, 1), .070, 16, 5520); Monuments.Ivy(m, C(-.690, .100, .150), C(-.690, .180, -.040), C(-1, 0, 0), .110, 12, 5521);
                Ornaments.Put(m, b => RainBarrel(b), C(.480, 0, -.020), 1.15); Ornaments.Put(m, b => RainBarrel(b), C(.470, 0, -.280), .85); return true;
            }
            if (q.Faces == 12 && q.Mid(0) > .5)
            {
                if (q.Half(1) > .25) { double x = q.Mid(0); m.Stick(new[] { C(x, 0, .500), C(x + .003, .320, .500), C(x, .640, .500) }, new[] { .0190, .0175, .0150 }, OAKEN, t => 1, 7); return true; }
                double y = q.Mid(1); if (y > .5) for (int k = 0; k < 4; k++) m.Stick(new[] { C(.565 + .105 * k, 0, .497), C(.565 + .105 * k, .600, .497) }, new[] { .0065, .0060 }, PINEWOOD, t => 1, 4); m.Stick(new[] { C(.495, y, .507), C(.955, y, .507) }, new[] { .0110, .0110 }, PINEWOOD, t => 1.05, 6); if (y < .5) foreach (double h in new[] { .130, .235, .460 }) m.Stick(new[] { C(.515, h, .505), C(.935, h, .505) }, new[] { .0060, .0060 }, PINEWOOD, t => 1, 4); return true;
            }
            if (q.Faces == 80)
            {
                foreach (int s in new[] { -1, 1 }) { var vine = new[] { C(.725 + s * .130, 0, .525), C(.725 + s * .060, .140, .522), C(.725 + s * .120, .300, .522), C(.725 + s * .030, .440, .522), C(.725 + s * .110, .590, .522) }; m.Stick(vine, new[] { .0085, .0080, .0070, .0055, .0030 }, IVYGREEN, t => 1, 5); for (int k = 0; k + 1 < vine.Length; k++) Monuments.Ivy(m, vine[k], vine[k + 1], C(0, 0, 1), .150, 10, 5530 + k + s * 9); Monuments.Ivy(m, vine[1], vine[4], C(0, 0, -1), .200, 12, 5550 + s); } return true;
            }
            if (q.Faces == 20) { bool low = q.Mid(1) < .47; Fittings.Gourd(m, C(q.Mid(0), q.Mid(1) - .030, .560), low ? .0520 : .0440, q.Mid(0) * 9); if (low) Fittings.Gourd(m, C(.850, .000, .590), .0640, 2.2); return true; }
            return false;
        }
    }
}
