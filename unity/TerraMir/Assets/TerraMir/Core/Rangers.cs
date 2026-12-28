// Step U1051: the ranger's lodge and the bird station. The page had wedges for their roofs, towers of square sticks with a board to climb by, a horn drawn in the air for antlers, a wind sock like a bucket and a
// notebook on a slab. Their walls of logs and plaster, doors, windows and beds stay. Here come roofs laid shingle by shingle (moss grows on the ranger's), a gabled porch with antlers, a chimney of field stones, a shed
// with split wood, towers that stand on stones with braces, rails, rungs and a pointed roof, a sock that swells in the wind and boxes for the birds. In the model's own space (y up, the doors look to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int LODGETILE = 0x8A7350, STATIONTILE = 0xA8593C; static double[] Mossgreen(double shade) => C(.150 * shade, .235 * shade, .045 * shade);

        // moss on what has been laid since this corner: in patches, thickest near the eaves (low), none at the ridge (high)
        static void Mossy(Sculpt m, int from, double low, double high, int seed)
        {
            for (int k = from; k < m.Count; k++)
            {
                if (m.Nor[k * 3 + 1] < .35) continue; double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1], z = m.Pos[k * 3 + 2], patch = Math.Sin(x * 5.3 + seed) + Math.Sin(z * 6.1 - x * 2.7 + seed * 1.7) + .8 * Math.Sin(x * 11.9 + z * 9.7 + seed * .6), up = Math.Max(0, Math.Min(1, (y - low) / (high - low)));
                double much = Ease(.10, 1.50, patch + .75 - 1.5 * up); if (much <= 0) continue; double light = .75 + .55 * Sculpt.Dice(Math.Round(x * 31), Math.Round(z * 37) + seed); var c = Mossgreen(light); for (int i = 0; i < 3; i++) m.Col[k * 3 + i] += (c[i] - m.Col[k * 3 + i]) * much * .92;
            }
        }
        // a split log: bark outside, light wood at both ends
        static void Cordwood(Sculpt m, double[] a, double[] b, double r, int seed)
        {
            var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); Posed(m, a, d, C(0, 1, .01), q => { double own = .85 + .4 * Sculpt.Dice(seed, 8401); var bark = Lit(C(.300, .175, .085), own); var cut = Lit(C(.680, .450, .210), .86 + .2 * Sculpt.Dice(seed, 8403)); double turn = Sculpt.Dice(seed, 8405) * 6; const int N = 7; double[] P(int k, double y, double f) => C(Math.Cos(turn + k * 2 * Math.PI / N) * r * f * (.90 + .16 * Sculpt.Dice(k % N, seed)), y, Math.Sin(turn + k * 2 * Math.PI / N) * r * f * (.90 + .16 * Sculpt.Dice(k % N, seed)));
                int f0 = q.Count; for (int e = 0; e < 2; e++) for (int k = 0; k < N; k++) { var p = P(k, e * l, 1); q.Corner(p, C(p[0], 0, p[2]), bark, k % 2 == 0 ? .85 : 1.15); } for (int k = 0; k < N; k++) { int n = (k + 1) % N; q.Face(f0 + k, f0 + N + k, f0 + n); q.Face(f0 + n, f0 + N + k, f0 + N + n); }
                for (int e = 0; e < 2; e++) { var g = C(0, e == 0 ? -1 : 1, 0); int o = q.Corner(C(0, e * l, 0), g, cut, .82); for (int k = 0; k < N; k++) q.Corner(P(k, e * l, .55), g, cut, 1.0); for (int k = 0; k < N; k++) q.Corner(P(k, e * l, .55), g, cut, .84); for (int k = 0; k < N; k++) q.Corner(P(k, e * l, 1), g, cut, 1.06); for (int k = 0; k < N; k++) { int n = (k + 1) % N; void Tri(int a0, int b0, int c0) { if (e == 0) q.Face(a0, b0, c0); else q.Face(a0, c0, b0); } Tri(o, o + 1 + k, o + 1 + n); Tri(o + 1 + N + k, o + 1 + N * 2 + k, o + 1 + N + n); Tri(o + 1 + N + n, o + 1 + N * 2 + k, o + 1 + N * 2 + n); } } });
        }

        // a watchtower in the open: four posts a little apart on stones, braces, a floor of boards with rails, rungs that lead up on the +z side, a roof of shingles. half: from the middle to a post under the floor
        static void Lookoutpost(Sculpt m, double x, double z, double half, double deck, double floor, double eave, double top, double foot, int rgb, int seed)
        {
            double[] Side(int s, double a, double y, double d) { double ox = Math.Round(Math.Sin(s * Math.PI / 2)), oz = Math.Round(Math.Cos(s * Math.PI / 2)); return C(x + ox * d + oz * a, y, z + oz * d - ox * a); } double[] Face(int s) => Sculpt.Less(Side(s, 0, 0, 1), C(x, 0, z)); double W(double y) => half + .050 * (1 - y / floor);
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { Slat(m, C(x + a * W(.020), .020, z + b * W(.020)), C(x + a * W(floor - .06), floor - .060, z + b * W(floor - .06)), C(0, 0, b), .0330, .0330, OAKEN, seed + a + b * 3); Beam(m, C(x + a * W(0), .0140, z + b * W(0)), C(.0600, .0240, .0600), FIELDSTONE, seed + 11 + a + b * 3, 1, .4); }
            int tall = floor > 1.8 ? 3 : 2; for (int s = 0; s < 4; s++) for (int k = 0; k < tall; k++)
                {
                    double y0 = .16 + (floor - .30) * k / tall, y1 = .16 + (floor - .30) * (k + 1) / tall; if (k > 0) Slat(m, Side(s, -W(y0), y0, W(y0) + .026), Side(s, W(y0), y0, W(y0) + .026), Face(s), .0180, .0120, OAKEN, seed + 20 + s * 5 + k); if (s == 0 && k + 1 < tall) continue;
                    Slat(m, Side(s, -W(y0), y0 + .03, W(y0) + .024), Side(s, W(y1), y1 - .03, W(y1) + .024), Face(s), .0145, .0090, PINEWOOD, seed + 40 + s * 5 + k); Slat(m, Side(s, W(y0), y0 + .03, W(y0) + .040), Side(s, -W(y1), y1 - .03, W(y1) + .040), Face(s), .0145, .0090, PINEWOOD, seed + 60 + s * 5 + k);
                }
            // the floor: two sleepers, joists, boards
            foreach (int a in new[] { -1, 1 }) Beam(m, C(x, floor - .0620, z + a * half), C(deck - .010, .0240, .0300), OAKEN, seed + 80 + a, 2, .3); for (int k = 0; k < 4; k++) Beam(m, C(x - half + 2 * half * k / 3, floor - .0220, z), C(.0190, .0170, deck - .006), Lit(OAKEN, 1.1), seed + 83 + k, 2, .3);
            int boards = (int)Math.Round(deck * 2 / .100); for (int k = 0; k < boards; k++) Beam(m, C(x, floor + .0100, z - deck + deck * (2 * k + 1) / boards), C(deck + .010 * Sculpt.Dice(k, seed), .0150, deck / boards - .0016), Lit(PINEWOOD, .86 + .28 * Sculpt.Dice(k, seed + 1)), seed + 90 + k, 2, .4);
            // the posts of the roof and the rail between them, open where one climbs up
            double e = deck - .030, rail = floor + .270; foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Beam(m, C(x + a * e, (floor + .024 + eave) / 2, z + b * e), C(.0235, (eave - floor - .024) / 2, .0235), OAKEN, seed + 110 + a + b * 3, 1, .3);
            for (int s = 0; s < 4; s++)
            {
                foreach (var (a0, a1) in s == 0 ? new[] { (-e, -.165), (.165, e) } : new[] { (-e, e) })
                {
                    int id = seed + 120 + s * 8 + (int)(a0 * 5); Slat(m, Side(s, a0, rail, e), Side(s, a1, rail, e), Face(s), .0170, .0210, OAKEN, id); Slat(m, Side(s, a0, floor + .085, e), Side(s, a1, floor + .085, e), Face(s), .0120, .0120, OAKEN, id + 1);
                    if (s == 0) { double g = Math.Abs(a0) < Math.Abs(a1) ? a0 : a1; Slat(m, Side(s, g, floor + .020, e), Side(s, g, rail + .020, e), Face(s), .0170, .0170, OAKEN, id + 2); } int bars = Math.Max(1, (int)Math.Round((a1 - a0) / .085)); for (int k = 1; k < bars; k++) m.Stick(new[] { Side(s, a0 + (a1 - a0) * k / bars, floor + .085, e), Side(s, a0 + (a1 - a0) * k / bars, rail, e) }, Even(2, .0085), PINEWOOD, t => .95 + .2 * Sculpt.Dice(id, bars), 5);
                }
                Slat(m, Side(s, -e - .040, eave, e), Side(s, e + .040, eave, e), Face(s), .0220, .0210, OAKEN, seed + 160 + s); foreach (int a in new[] { -1, 1 }) Slat(m, Side(s, a * (e - .014), eave - .140, e), Side(s, a * (e - .140), eave - .014, e), Face(s), .0110, .0110, OAKEN, seed + 170 + s * 2 + a);
            }
            Tented(m, C(x, 0, z), 4, 0, deck + .075, eave + .004, top, .18, 6, .092, rgb, OAKEN, seed + 200); m.Stick(new[] { C(x, top - .050, z), C(x, top + .020, z), C(x, top + .060, z), C(x, top + .110, z) }, new[] { .0230, .0200, .0110, .0030 }, OAKEN, t => 1.1, 8); Orb(m, C(x, top + .050, z), .0260, .0220, .0260, y => Lit(OAKEN, 1.3), 10, 7);
            // the ladder: from the grass past the edge of the floor
            double head = floor + .200, end = z + deck + .024 - (foot - z - deck - .024) * .200 / floor; double[] On(double u, double t) => C(x + u, head * t, foot + (end - foot) * t); foreach (int s in new[] { -1, 1 }) Slat(m, On(s * .118, 0), On(s * .118, 1), C(s, 0, 0), .0200, .0125, OAKEN, seed + 180 + s); int rungs = (int)Math.Round(floor / .125); for (int k = 1; k <= rungs; k++) m.Stick(new[] { On(-.128, k * floor / rungs / head), On(.128, k * floor / rungs / head) }, Even(2, .0115), PINEWOOD, t => .9 + .25 * Sculpt.Dice(k, seed), 6);
        }

        // ---- what comes in the place of this part of the ranger's lodge; false: it stays
        internal static bool Rangerhouse(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (At(-.45, 1.175, -.55))
            {
                int from = m.Count; var r = new Roofing { AlongX = true, U0 = -1.340, U1 = .440, Mid = -.550, Wide = .6400, Over = .150, End = .150, Eave = .8640, Top = 1.5000, Rgb = LODGETILE, Bend = .20 }; Roofed(m, r, Laid.Shake, 9, .115, OAKEN, 8421); Mossy(m, from, .86, 1.50, 3); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, .8720, Lit(PINEWOOD, .92), OAKEN, 8425 + s); return true;
            }
            if (At(-.45, 1.49, -.55)) return true;                                    // the page's ridge
            // the porch: a small gable with antlers, posts with braces, a floor and a step
            if (At(-.45, .79, .36))
            {
                int from = m.Count; var r = new Roofing { AlongX = false, U0 = -.250, U1 = .5600, Mid = -.450, Wide = .3600, Over = .062, End = .0520, Eave = .7560, Top = 1.0300, Rgb = LODGETILE, Bend = .12 }; Roofed(m, r, Laid.Shake, 4, .105, OAKEN, 8431); Mossy(m, from, .75, 1.03, 5); Gablewall(m, r, 1, .7600, Lit(PINEWOOD, 1.05), OAKEN, 8435);
                Posed(m, C(-.450, .8700, .5860), C(0, 0, 1), C(0, 1, 0), b => Turn(b, new[,] { { 0, -.004 }, { .0480, -.004 }, { .0520, .0040 }, { .0480, .0110 }, { 0, .0130 } }, 14, (k, w) => Lit(DARKWOOD, k == 2 ? 1.5 : 1.2))); Orb(m, C(-.450, .8620, .6040), .0240, .0300, .0140, t => C(.72, .62, .44), 10, 7); Ornaments.Put(m, DeerAntlers, C(-.450, .8740 - .6085 * 1.25, .6060 - .1970 * 1.25), 1.25); return true;
            }
            if (At(-.45, .84, .19) || At(-.45, .947, .19)) return true;
            if (At(-.45, .13, .36))
            {
                for (int k = 0; k < 5; k++) Beam(m, C(-.450, .1420, .1860 + .0860 * k), C(.3720 + .008 * Sculpt.Dice(k, 8441), .0150, .0415), Lit(PINEWOOD, .86 + .26 * Sculpt.Dice(k, 8442)), 8442 + k, 2, .4); foreach (int s in new[] { -1, 1 }) { Beam(m, C(-.450 + s * .3300, .1000, .3600), C(.0230, .0270, .2050), OAKEN, 8448 + s, 2, .3); foreach (double at in new[] { .1900, .5300 }) Beam(m, C(-.450 + s * .3300, .0400, at), C(.0440, .0400, .0440), FIELDSTONE, 8450 + s, 1, .4); } Beam(m, C(-.450, .0380, .6420), C(.1900, .0400, .0640), Lit(FIELDSTONE, .82), 8453, 2, .5); return true;
            }
            if (q.Faces == 12 && Math.Abs(y - .45) < .02 && Math.Abs(z - .54) < .02)
            {
                int s = x < -.45 ? -1 : 1; Beam(m, C(x, .4600, z), C(.0265, .3040, .0265), OAKEN, 8456 + s, 2, .3); foreach (double h in new[] { .1780, .7200 }) Beam(m, C(x, h, z), C(.0340, .0150, .0340), OAKEN, 8458 + s, 1, .3); Slat(m, C(x - s * .012, .6200, z), C(x - s * .1200, .7440, z), C(0, 0, 1), .0125, .0120, OAKEN, 8460 + s); Beam(m, C(-.450 + s * .3300, .7500, .3700), C(.0230, .0210, .2000), OAKEN, 8462 + s, 2, .3); if (s > 0) Beam(m, C(-.450, .7500, .5400), C(.3700, .0200, .0240), OAKEN, 8464, 2, .3);
                Slat(m, C(x, .4000, .1900), C(x, .4000, .5150), C(s, 0, 0), .0150, .0180, OAKEN, 8466 + s); Slat(m, C(x, .2200, .1900), C(x, .2200, .5150), C(s, 0, 0), .0110, .0110, OAKEN, 8468 + s); Slat(m, C(x + .006 * s, .2260, .1980), C(x + .006 * s, .3940, .5080), C(s, 0, 0), .0095, .0060, PINEWOOD, 8470 + s); Slat(m, C(x - .006 * s, .3940, .1980), C(x - .006 * s, .2260, .5080), C(s, 0, 0), .0095, .0060, PINEWOOD, 8472 + s); return true;
            }
            if (At(-.12, .62, .5)) { m.Stick(new[] { C(-.1000, .6900, .5400), C(-.0500, .7060, .5400), C(-.0200, .6960, .5400) }, Even(3, .0060), WROUGHT, t => 1.3, 6); Ornaments.Put(m, WatchLamp, C(-.0200, .6940, .5400), 1.35, .3); return true; }
            if (At(-1, 1.32, -.85)) { Walled(m, C(-1.105, .960, -.955), C(-.895, 1.640, -.745), 8, .105, HEWNSTONES, 8475, .0070); Beam(m, C(-1, 1.6560, -.850), C(.1240, .0180, .1240), Lit(FIELDSTONE, 1.1), 8476, 1, .4); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Tooth(m, C(-1 + a * .080, 1.7000, -.850 + b * .080), .0200, .0290, .0200, Lit(FIELDSTONE, .95)); Beam(m, C(-1, 1.7440, -.850), C(.1300, .0150, .1300), FIELDSTONE, 8477, 1, .4); return true; }
            // the shed with split wood
            if (At(1.22, .58, -1.2))
            {
                double[] On(double u, double t, double h) => C(u, .5080 + .1720 * t + h * .98, -.7700 - .8600 * t + h * .20); int from = m.Count; Tiles(m, On, .7300, 1.7100, 6, 9, LODGETILE, Laid.Shake, 8481); foreach (int s in new[] { 1, -1 }) { var g = C(0, .98 * s, .20 * s); double h = s > 0 ? -.001 : -.014; var c = s > 0 ? Workshops.Tint(LODGETILE, .5) : Lit(OAKEN, .7); for (int k = 0; k < 4; k++) { int f = m.Corner(On(.730, k / 4.0, h), g, c); m.Corner(On(1.710, k / 4.0, h), g, c); m.Corner(On(.730, (k + 1) / 4.0, h), g, c); m.Corner(On(1.710, (k + 1) / 4.0, h), g, c); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); } } Mossy(m, from, .50, .74, 11);
                foreach (double u in new[] { .730, 1.710 }) Slat(m, On(u, -.01, -.010), On(u, 1.01, -.010), C(Math.Sign(u - 1), 0, 0), .0170, .0095, OAKEN, 8484); foreach (double t in new[] { 0.0, 1 }) Slat(m, On(.730, t, -.010), On(1.710, t, -.010), C(0, 0, t < .5 ? 1 : -1), .0170, .0095, OAKEN, 8486);
                foreach (double u in new[] { .82, 1.62 }) { Beam(m, C(u, .3150, -1.550), C(.0245, .3150, .0245), OAKEN, 8490 + (int)u, 2, .3); Beam(m, C(u, .2450, -.850), C(.0245, .2450, .0245), OAKEN, 8492 + (int)u, 2, .3); Slat(m, C(u, .3600, -.860), C(u, .4740, -.9700), C(1, 0, 0), .0120, .0120, OAKEN, 8494); Slat(m, C(u, .4850, -.8400), C(u, .6240, -1.5600), C(1, 0, 0), .0190, .0180, OAKEN, 8495); foreach (double h in new[] { .1400, .3000 }) Slat(m, C(u, h, -1.540), C(u, h, -.8600), C(Math.Sign(u - 1), 0, 0), .0110, .0110, OAKEN, 8496); } foreach (int k in new[] { 0, 1 }) Slat(m, C(.820, .1500 + .2200 * k, -1.560), C(1.620, .1500 + .2200 * k, -1.560), C(0, 0, -1), .0130, .0110, OAKEN, 8498 + k);
                foreach (double u in new[] { -1.400, -1.000 }) Beam(m, C(1.2200, .0200, u), C(.3600, .0200, .0250), OAKEN, 8500, 2, .3); for (int row = 0; row < 5; row++) for (int k = 0; k < 7 - row % 2 - row / 4 * 2; k++) { int id = row * 9 + k; double r = .0430 + .0050 * Sculpt.Dice(id, 8502), a = .9450 + .0920 * k + .0460 * (row % 2) + row / 4 * .092, h = .0860 + .0800 * row; Cordwood(m, C(a, h, -1.500 + .030 * Sculpt.Dice(id, 8503)), C(a + .010 * (Sculpt.Dice(id, 8504) - .5), h, -.9150 + .050 * Sculpt.Dice(id, 8505)), r, id); } return true;
            }
            // the chopping block: a stump with its rings, an axe in it, some chips
            if (At(.35, .08, .62))
            {
                Ornaments.Log(m, C(.3500, -.0300, .6200), C(.3500, .1650, .6200), .1220, 8511); for (int k = 0; k < 5; k++) { double a = .6 + k * 1.257; m.Stick(new[] { C(.350 + Math.Cos(a) * .100, .0700, .620 + Math.Sin(a) * .100), C(.350 + Math.Cos(a) * .145, .0180, .620 + Math.Sin(a) * .145), C(.350 + Math.Cos(a) * .200, -.0120, .620 + Math.Sin(a) * .200) }, new[] { .0300, .0260, .0100 }, C(.200, .115, .055), t => 1.1, 6); }
                var d = Sculpt.Unit(C(-.42, -.55, -.72)); Posed(m, C(.3600 - d[0] * .30, .1960 - d[1] * .30, .6300 - d[2] * .30), C(-.28, .83, -.47), d, SplittingAxe); for (int k = 0; k < 9; k++) { double a = k * 2.4, l = .20 + .16 * Sculpt.Dice(k, 8515); Posed(m, C(.350 + Math.Cos(a) * l, .0120, .620 + Math.Sin(a) * l), C(.2 * Math.Cos(k * 3.1), 1, .2 * Math.Sin(k * 1.7)), C(Math.Cos(k * 5), 0, Math.Sin(k * 5)), b => Tooth(b, C(0, 0, 0), .0110, .0035, .0240, Lit(HONEYWOOD, 1.1))); } Cordwood(m, C(.5600, .0420, .5200), C(.6400, .0420, .7600), .0420, 71); Cordwood(m, C(.6500, .0400, .5000), C(.7000, .0400, .7500), .0400, 72); return true;
            }
            if (At(.38, .2, .62) || At(.38, .26, .72)) return true;                   // the page's axe
            if (At(1.25, 1.5, .97)) { Lookoutpost(m, 1.25, .97, .245, .350, 1.500, 1.930, 2.330, 1.720, LODGETILE, 8600); Ornaments.Put(m, WatchLamp, C(1.25, 1.9400, .97), 1.70, .3); return true; }
            if (q.Faces == 72 && z < -1 && x > .9) return true;                       // the page's woodpile
            return q.Faces == 12 && x > .75;                                          // the sticks of the shed and of the tower
        }

        // ---- the same for the bird station
        internal static bool Birdstation(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (At(.7, 1.035, -1))
            {
                var r = new Roofing { AlongX = true, U0 = .020, U1 = 1.380, Mid = -1.000, Wide = .5350, Over = .110, End = .125, Eave = .7760, Top = 1.3150, Rgb = STATIONTILE, Bend = .18 }; Roofed(m, r, Laid.Point, 7, .110, LACEWOOD, 8701); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, .7820, C(.80, .74, .60), LACEWOOD, 8705 + s); Lace(m, C(-.100, .7660, -.3560), C(1.500, .7660, -.3560), 30, .050, LACEWOOD); return true;
            }
            if (At(.7, 1.29, -1)) return true; if (At(1.05, 1.12, -1.2)) { Chimney(m, x, z, .0660, .980, 1.420, 8711); return true; }
            // the tower with the telescope's stand (the telescope itself: Core/BirdWatcher)
            if (At(-1.05, 2.0, -.15)) { Lookoutpost(m, -1.05, -.15, .300, .430, 2.005, 2.530, 2.980, .790, STATIONTILE, 8720); foreach (double a in new[] { .3, 2.4, 4.5 }) m.Stick(new[] { C(-1.05, 2.2850, -.0600), C(-1.05 + Math.Sin(a) * .100, 2.0300, -.0600 + Math.Cos(a) * .100) }, new[] { .0090, .0070 }, DARKWOOD, t => 1.3, 6); Orb(m, C(-1.05, 2.2850, -.0600), .0170, .0140, .0170, t => LEAFGOLD, 10, 6); return true; }
            // the wind sock: a white pole, a ring, a sleeve of bright rings that hangs a little
            if (At(1.62, .62, -.15)) { Ornaments.Put(m, b => Turn(b, new[,] { { .0500, 0 }, { .0500, .0300 }, { .0280, .0420 }, { .0190, .0520 }, { .0150, 1.2200 }, { .0150, 1.2500 }, { 0, 1.2500 } }, 12, (k, w) => k < 3 ? Lit(FIELDSTONE, 1.1) : SAILWHITE), C(x, 0, z), 1); Orb(m, C(x, 1.2720, z), .0240, .0240, .0240, t => LEAFGOLD, 12, 8); return true; }
            if (At(1.79, 1.16, -.15)) { Windsock(m, C(1.6500, 1.1700, -.1500)); return true; } if (At(1.72, 1.16, -.15)) return true;
            // the table of boards on crossed legs, the bench (the logbook and the lantern stay on them)
            if (At(.6, .32, .25)) { for (int k = 0; k < 4; k++) Beam(m, C(.6000, .3270, .0940 + .1040 * k), C(.3250 + .008 * Sculpt.Dice(k, 8741), .0130, .0505), Lit(PINEWOOD, .90 + .24 * Sculpt.Dice(k, 8742)), 8742 + k, 2, .4); foreach (int s in new[] { -1, 1 }) { Slat(m, C(.600 + s * .2300, .3060, .0800), C(.600 + s * .2300, .3060, .4200), C(s, 0, 0), .0110, .0150, OAKEN, 8748 + s); Slat(m, C(.600 + s * .2380, .0100, .0700), C(.600 + s * .2380, .3000, .3900), C(s, 0, 0), .0170, .0110, OAKEN, 8750 + s); Slat(m, C(.600 + s * .2180, .0100, .4300), C(.600 + s * .2180, .3000, .1100), C(s, 0, 0), .0170, .0110, OAKEN, 8752 + s); } Slat(m, C(.3700, .1550, .2500), C(.8300, .1550, .2500), C(0, 1, 0), .0140, .0110, OAKEN, 8754); return true; }
            if (q.Faces == 12 && Math.Abs(y - .15) < .02 && z > 0 && z < .5 && x > .2) return true;
            if (At(.6, .2, .68)) { foreach (int k in new[] { 0, 1 }) Beam(m, C(.6000, .2060, .6430 + .0740 * k), C(.3150, .0130, .0355), Lit(PINEWOOD, 1.0 + .12 * k), 8761 + k, 2, .4); foreach (int s in new[] { -1, 1 }) { foreach (int b in new[] { -1, 1 }) Slat(m, C(.600 + s * .2500, .0100, .680 + b * .0620), C(.600 + s * .2300, .1940, .680 + b * .0360), C(s, 0, 0), .0150, .0120, OAKEN, 8763 + s + b * 2); Slat(m, C(.600 + s * .2400, .1000, .6300), C(.600 + s * .2400, .1000, .7300), C(s, 0, 0), .0100, .0080, OAKEN, 8769 + s); } return true; }
            if (q.Faces == 12 && Math.Abs(y - .09) < .02 && Math.Abs(z - .68) < .02) return true;
            // boxes for the birds on their poles
            bool box = Math.Abs(x - 1.55) < .02 && Math.Abs(z - .95) < .09 || Math.Abs(x + .1) < .02 && Math.Abs(z - 1.45) < .09; if (box && q.Faces == 12) { if (Math.Abs(y - .45) < .02) { m.Stick(new[] { C(x, -.02, z), C(x + .006, .45, z), C(x, .900, z) }, new[] { .0240, .0210, .0190 }, C(.260, .160, .080), t => 1.1, 8); m.Stick(new[] { C(x, .7600, z + .012), C(x, .8850, z + .0560) }, Even(2, .0090), OAKEN, t => 1.1, 6); Ornaments.Put(m, Birdhouse, C(x, .8860, z), 2.95, x > 0 ? .25 : -.35); } return true; }
            return q.Faces == 12 && x < -.55 && y > .2 && z < 1;                      // the sticks of the tower
        }
        static void Windsock(Sculpt m, double[] o)
        {
            // the ring with three cords to the pole, then nine rings of cloth that narrow and sink a little
            double[] red = C(.830, .230, .030); const int N = 14, ROWS = 10; double X(double t) => o[0] + .030 + .305 * t; double Y(double t) => o[1] - .060 * t * t; double R(double t) => .0680 - .0330 * t; var ring = new double[N + 1][]; for (int k = 0; k <= N; k++) { double w = 2 * Math.PI * k / N; ring[k] = C(X(0), Y(0) + Math.Cos(w) * .0690, o[2] + Math.Sin(w) * .0690); } m.Stick(ring, Even(N + 1, .0045), WROUGHT, t => 1.4, 5); for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3; m.Stick(new[] { C(1.6200, o[1], o[2]), C(X(0), Y(0) + Math.Cos(w) * .0690, o[2] + Math.Sin(w) * .0690) }, Even(2, .0030), HEMPEN, t => 1, 4); }
            foreach (int side in new[] { 1, -1 }) for (int r = 0; r < ROWS; r++)
                {
                    double[] c = r / 2 % 2 == 0 ? red : C(.90, .84, .70); int f = m.Count; for (int e = 0; e < 2; e++) for (int k = 0; k < N; k++) { double t = (double)(r + e) / ROWS, w = 2 * Math.PI * k / N, fold = 1 + .05 * Math.Cos(w * 3 + t * 5) * t; m.Corner(C(X(t), Y(t) + Math.Cos(w) * R(t) * fold, o[2] + Math.Sin(w) * R(t) * fold), C(.10 * side, Math.Cos(w) * side, Math.Sin(w) * side), c, side > 0 ? 1 : .55); }
                    for (int k = 0; k < N; k++) { int n = (k + 1) % N; if (side > 0) { m.Face(f + k, f + N + k, f + n); m.Face(f + n, f + N + k, f + N + n); } else { m.Face(f + k, f + n, f + N + k); m.Face(f + n, f + N + n, f + N + k); } }
                }
        }
    }
}
