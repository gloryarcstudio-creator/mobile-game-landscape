// Step U1044: three of the old places as the settlers restored them. The observatory: a dome of copper plates with stars and an open slit, a brass telescope, an armillary sphere. The pavilion: six
// columns under a roof of tiles, a balustrade with benches, a star on its floor, roses and a lantern. The old quarry: a crane with a windlass, dressed blocks, a tool shed under slates.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        const int PATINATED = 0x5C9C92, MEADOWTILE = 0x6F9A62; static readonly double[] LENSBLUE = { .105, .330, .400 }, NIGHTSLIT = { .022, .030, .060 }, ROSEPINK = { .860, .330, .330 }, ROSECREAM = { .930, .740, .520 };

        // ---- the observatory. The dome's middle is at DOME_Y, d: the angle over its foot, w: the way round, 0 = over the door
        const double DOME_Y = 1.070, DOME_R = .600;
        static double[] Vault(double d, double w, double r) => C(Math.Sin(w) * Math.Cos(d) * r, DOME_Y + Math.Sin(d) * r, Math.Cos(w) * Math.Cos(d) * r);
        internal static bool Skydome(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 210)
            {
                // the plates: every other gore and every other course a little lighter, a bead along the seams
                const int GORES = 20, ROWS = 6; double Deg(int r) => Math.PI / 2 * Math.Min(1, r / 6.3); for (int g = 0; g < GORES; g++) for (int r = 0; r < ROWS; r++)
                    {
                        double w0 = 2 * Math.PI * g / GORES, w1 = 2 * Math.PI * (g + 1) / GORES, own = .90 + .16 * Sculpt.Dice(g, r + 6201) - (r % 2) * .05; var c = Workshops.Tint(PATINATED, own); const int U = 3; int f = m.Count; for (int a = 0; a <= U; a++) for (int b = 0; b <= U; b++) { double d = Deg(r) + (Deg(r + 1) - Deg(r)) * a / U, w = w0 + (w1 - w0) * b / U; var p = Vault(d, w, DOME_R + .0070 * (1 - (double)a / U)); m.Corner(p, Vault(d, w, 1)[1] > 0 ? C(Math.Sin(w) * Math.Cos(d), Math.Sin(d), Math.Cos(w) * Math.Cos(d)) : C(0, 1, 0), c, a == U ? .72 : 1); }
                        for (int a = 0; a < U; a++) for (int b = 0; b < U; b++) { int o = f + a * (U + 1) + b; m.Face(o, o + 1, o + U + 2); m.Face(o, o + U + 2, o + U + 1); }
                    }
                for (int g = 0; g < GORES; g++) { double w = 2 * Math.PI * g / GORES; if (Math.Abs(Math.Sin(w)) * .5 < .12 && Math.Cos(w) > 0) continue; var seam = new double[8][]; for (int k = 0; k < 8; k++) seam[k] = Vault(Deg(0) + (Math.PI / 2 * .93) * k / 7, w, DOME_R + .0040); m.Stick(seam, new[] { .0100, .0098, .0095, .0090, .0085, .0075, .0065, .0050 }, Workshops.Tint(PATINATED, 1.10), t => 1, 5); }
                // the ring it turns on, the crown at its top with a star
                m.Stick(Circle(C(0, 1.0820, 0), .6130, 44), Even(45, .0190), LEAFGOLD, t => .95, 7); Ornaments.Put(m, e => Turn(e, new[,] { { .1900, -.0130 }, { .2020, -.0060 }, { .1960, .0060 }, { .1500, .0180 }, { .0800, .0300 }, { .0420, .0400 }, { .0320, .0560 }, { .0440, .0700 }, { .0440, .0840 }, { .0220, .1000 }, { .0100, .1100 }, { .0080, .1900 }, { 0, .1920 } }, 24, (k, w) => Lit(LEAFGOLD, k < 3 ? 1.1 : .95)), C(0, DOME_Y + DOME_R * .952, -.0600), 1);
                foreach (int s in new[] { -1, 1 }) Starlet(m, C(0, 1.900, -.0600 + s * .0060), C(0, 0, s), .0650, LEAFGOLD);
                // the slit: dark within, a rail on either side, its two shutters pushed aside
                const int N = 10; double From = .16, To = 1.30; int e0 = m.Count; for (int k = 0; k <= N; k++) { double d = From + (To - From) * k / N, r = DOME_R + .0160; foreach (int s in new[] { -1, 1 }) m.Corner(C(s * .0950, DOME_Y + Math.Sin(d) * r, Math.Cos(d) * r), C(0, Math.Sin(d), Math.Cos(d)), NIGHTSLIT, 1); } for (int k = 0; k < N; k++) { int o = e0 + k * 2; m.Face(o, o + 1, o + 2); m.Face(o + 1, o + 3, o + 2); }
                foreach (int s in new[] { -1, 1 })
                {
                    var rail = new double[N + 1][]; for (int k = 0; k <= N; k++) { double d = From - .03 + (To - From + .06) * k / N, r = DOME_R + .0180; rail[k] = C(s * .1020, DOME_Y + Math.Sin(d) * r, Math.Cos(d) * r); } m.Stick(rail, Even(N + 1, .0140), LEAFGOLD, t => 1, 6);
                    int f = m.Count; for (int k = 0; k <= N; k++) { double d = From + (To - From) * k / N; for (int u = 0; u <= 2; u++) { double x = s * (.1100 + .0450 * u), flat = Math.Sqrt(Math.Max(.01, DOME_R * DOME_R - x * x)) + .0240; m.Corner(C(x, DOME_Y + Math.Sin(d) * flat, Math.Cos(d) * flat), C(x, Math.Sin(d) * flat, Math.Cos(d) * flat), Workshops.Tint(PATINATED, 1.12), u == 2 ? .7 : 1); } } for (int k = 0; k < N; k++) for (int u = 0; u < 2; u++) { int o = f + k * 3 + u; m.Face(o, o + 1, o + 4); m.Face(o, o + 4, o + 3); }
                }
                foreach (double d in new[] { From - .02, To + .02 }) { double r = DOME_R + .0180; m.Stick(new[] { C(-.1080, DOME_Y + Math.Sin(d) * r, Math.Cos(d) * r), C(.1080, DOME_Y + Math.Sin(d) * r, Math.Cos(d) * r) }, Even(2, .0140), LEAFGOLD, t => 1, 6); }
                // stars on the plates, large and small
                for (int k = 0; k < 26; k++) { double w = .42 + (2 * Math.PI - .84) * (k + .5 * Sculpt.Dice(k, 6211)) / 26, d = .18 + 1.02 * Sculpt.Dice(k * 3, 6212), r = k % 4 == 0 ? .0400 : k % 2 == 0 ? .0260 : .0180; Starlet(m, Vault(d, w, DOME_R + .0110), Vault(d, w, 1)[1] > 0 ? Sculpt.Less(Vault(d, w, 1), C(0, DOME_Y, 0)) : C(0, 1, 0), r, LEAFGOLD); }
                Beam(m, C(0, .0450, .860), C(.2300, .0900, .0950), Lit(FIELDSTONE, 1.35), 6220, 1, .35); Beam(m, C(0, .0080, .9700), C(.2600, .0550, .0750), Lit(FIELDSTONE, 1.28), 6221, 1, .35);
                Starlet(m, C(0, .7300, .6330), C(0, 0, 1), .0620, LEAFGOLD); foreach (int s in new[] { -1, 1 }) Starlet(m, C(s * .1150, .7060, .6240), C(s * .17, 0, 1), .0330, LEAFGOLD); Armillary(m, C(-.5450, .1400, .4800)); return true;
            }
            // the telescope looks out of the slit; its eyepiece is inside
            if (q.Faces == 32)
            {
                double[] a = C(0, 1.4400, .2300), way = Sculpt.Unit(C(0, .66, .75)); double[] L(double t) => Plus(a, way, t); m.Stick(new[] { L(0), L(.150), L(.155), L(.185), L(.190), L(.400), L(.405), L(.435), L(.440), L(.560), L(.565), L(.610) }, new[] { .0600, .0600, .0740, .0740, .0660, .0660, .0800, .0800, .0720, .0720, .0880, .0880 }, LEAFGOLD, t => 1.05, 20); m.Stick(new[] { L(.2050), L(.3850) }, new[] { .0668, .0668 }, CURTAINTEAL, t => 1.2, 20);
                Posed(m, L(.6080), way, C(1, 0, 0), e => { Turn(e, new[,] { { .0880, 0 }, { .0880, .0060 }, { .0740, .0060 }, { .0720, -.0020 }, { 0, .0060 } }, 20, (k, w) => k < 3 ? LEAFGOLD : Lit(LENSBLUE, k == 4 ? 1.5 : .9)); }); return true;
            }
            if (q.Faces == 12 && q.Lo[1] > 1.2) return true; if (q.Faces == 12 && q.Mid(2) > .75 && q.Hi[1] < .25) return true;
            // the lamp beside the door gets a post of iron and a cage; the lamp itself stays, by its paint it is known in the evening (Core/Quayside)
            if (q.Faces == 12 && q.Half(0) < .025)
            {
                double x = q.Mid(0), z = q.Mid(2); m.Stick(new[] { C(x, .130, z), C(x, .155, z), C(x, .160, z), C(x, .385, z), C(x, .400, z), C(x, .418, z) }, new[] { .0380, .0340, .0150, .0130, .0320, .0400 }, WROUGHT, t => 1.25, 9); for (int k = 0; k < 6; k++) { var rib = new double[7][]; for (int i = 0; i < 7; i++) { double d = -1.05 + 2.10 * i / 6, w = Math.PI * k / 3; rib[i] = C(x + Math.Cos(w) * Math.Cos(d) * .0660, .4800 + Math.Sin(d) * .0690, z + Math.Sin(w) * Math.Cos(d) * .0660); } m.Stick(rib, Even(7, .0045), WROUGHT, t => 1.3, 5); }
                Ornaments.Put(m, e => Turn(e, new[,] { { .0560, 0 }, { .0600, .0050 }, { .0340, .0300 }, { .0120, .0400 }, { .0150, .0520 }, { 0, .0620 } }, 14, (k, w) => Lit(WROUGHT, 1.3)), C(x, .5330, z), 1); return true;
            }
            return false;
        }

        // an armillary sphere on its pedestal: rings for the horizon, the noon and the sun's way, a little earth in the middle
        static void Armillary(Sculpt m, double[] o)
        {
            Ornaments.Put(m, e => Turn(e, new[,] { { .0780, 0 }, { .0780, .0240 }, { .0560, .0320 }, { .0440, .0500 }, { .0380, .1500 }, { .0400, .1620 }, { .0620, .1760 }, { .0620, .1900 }, { 0, .1900 } }, 18, (k, w) => MARBLE), o, 1); double[] mid = C(o[0], o[1] + .3130, o[2]); m.Stick(new[] { C(o[0], o[1] + .185, o[2]), C(o[0], o[1] + .215, o[2]) }, new[] { .0150, .0090 }, LEAFGOLD, t => 1, 8);
            void Hoop(double[] u, double[] v, double r, double wide) { var at = new double[29][]; for (int k = 0; k <= 28; k++) { double w = 2 * Math.PI * k / 28; at[k] = Plus(Plus(mid, u, Math.Cos(w) * r), v, Math.Sin(w) * r); } m.Stick(at, Even(29, wide), LEAFGOLD, t => 1.05, 5); }
            Hoop(C(1, 0, 0), C(0, 0, 1), .1080, .0070); Hoop(C(0, 1, 0), C(.6, 0, .8), .1000, .0060); Hoop(C(0, 1, 0), C(.8, 0, -.6), .0960, .0050); Hoop(Sculpt.Unit(C(.8, .42, 0)), C(0, 0, 1), .0900, .0070); m.Stick(new[] { C(mid[0] - .050, mid[1] - .096, mid[2]), C(mid[0] + .050, mid[1] + .096, mid[2]) }, Even(2, .0036), LEAFGOLD, t => 1, 5); Orb(m, mid, .0320, .0320, .0320, y => LAGOON, 14, 9);
        }

        // ---- the pavilion: its floor stays
        internal static bool Pavilion(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 32) return false; if (q.Faces != 24 || q.Hi[1] < 1.2) return true; double[] Way(double deg) => C(Math.Sin(deg * Math.PI / 180), 0, Math.Cos(deg * Math.PI / 180)); double[] At(double deg, double y, double r) { var n = Way(deg); return C(n[0] * r, y, n[2] * r); } const double R = .700;
            Tented(m, C(0, 0, 0), 6, Math.PI / 6, .850, .868, 1.380, .22, 8, .108, MEADOWTILE, SAILWHITE, 6301); Ornaments.Put(m, e => Turn(e, new[,] { { .0720, 0 }, { .0760, .0120 }, { .0440, .0340 }, { .0300, .0500 }, { .0420, .0660 }, { .0580, .0940 }, { .0520, .1240 }, { .0220, .1480 }, { .0100, .1600 }, { .0060, .2100 }, { 0, .2120 } }, 18, (k, w) => LEAFGOLD), C(0, 1.3450, 0), 1);
            for (int k = 0; k < 6; k++)
            {
                double a = k * 60, b = a + 60, mid = a + 30; var n = Way(mid); double[] A(double y, double back = 0) => Plus(At(a, y, R), n, back); double[] B(double y, double back = 0) => Plus(At(b, y, R), n, back); double[] On(double t, double y, double back = 0) { var p = A(y, back); var z = B(y, back); return C(p[0] + (z[0] - p[0]) * t, y, p[2] + (z[2] - p[2]) * t); }
                Fluted(m, At(a, 0, R)[0], At(a, 0, R)[2], .118, .850, .0400, MARBLE, 6320 + k * 3, 16); Slat(m, A(.8640), B(.8640), n, .0190, .0330, SAILWHITE, 6340 + k); Valance(m, On(.07, .8460, .0100), On(.93, .8460, .0100), 6, .0620, CURTAINTEAL, SAILWHITE);
                var arch = new double[13][]; for (int i = 0; i <= 12; i++) { double t = i / 12.0; arch[i] = On(.06 + .88 * t, .640 + .150 * Math.Sin(Math.PI * t), -.0140); } m.Stick(arch, Even(13, .0085), SAILWHITE, t => 1, 6);
                if (mid == 30 || mid == 330) continue;                                                                      // the two ways in, to either side of the column before the door's side
                Slat(m, On(.05, .3700), On(.95, .3700), n, .0130, .0260, SAILWHITE, 6360 + k); Slat(m, On(.05, .1500), On(.95, .1500), n, .0130, .0220, SAILWHITE, 6370 + k); for (int i = 0; i < 6; i++) { var p = On(.15 + .14 * i, .1620); Ornaments.Put(m, e => Turn(e, new[,] { { .0150, 0 }, { .0080, .0220 }, { .0170, .0700 }, { .0070, .1480 }, { .0140, .1960 } }, 6, (r, w) => SAILWHITE), p, 1); }
                for (int i = 0; i < 2; i++) Slat(m, On(.12, .2750, -.0650 - .0560 * i), On(.88, .2750, -.0650 - .0560 * i), C(0, 1, 0), .0250, .0110, Lit(HONEYWOOD, 1 + .1 * i), 6380 + k * 2 + i); foreach (double t in new[] { .20, .80 }) { var p = On(t, .1200, -.0900); Beam(m, C(p[0], .1920, p[2]), C(.0200, .0740, .0200), HONEYWOOD, 6395, 1, .3); }
            }
            // the star on the floor, a round table with a vase of roses
            for (int k = 0; k < 16; k++) { double a = k * 22.5, r = k % 4 == 0 ? .560 : k % 2 == 0 ? .450 : .330; var c = k % 4 == 0 ? CURTAINTEAL : k % 2 == 0 ? ROSECREAM : Lit(CURTAINTEAL, 1.5); double y = .1215 + (k % 4 == 0 ? .0016 : k % 2 == 0 ? .0010 : .0004); foreach (int s in new[] { -1, 1 }) Inlay(m, C(0, 1, 0), c, s > 0 ? 1 : .72, C(0, y, 0), At(a, y, r), At(a + s * 13, y, .200)); } m.Stick(Circle(C(0, .1200, 0), .6000, 40), Even(41, .0060), CURTAINTEAL, t => 1, 4);
            Ornaments.Put(m, e => { Turn(e, new[,] { { .0900, 0 }, { .0950, .0120 }, { .0400, .0300 }, { .0260, .0600 }, { .0300, .1300 }, { .0700, .1560 }, { .1850, .1600 }, { .1950, .1680 }, { .1950, .1800 }, { .1880, .1860 }, { 0, .1860 } }, 26, (k, w) => k < 6 ? OAKEN : Lit(HONEYWOOD, k > 8 ? 1.12 : 1)); Turn(e, new[,] { { .0240, .1860 }, { .0360, .2000 }, { .0390, .2200 }, { .0260, .2440 }, { .0220, .2560 }, { .0290, .2660 }, { .0220, .2660 }, { .0180, .2500 } }, 16, (k, w) => Lit(LAGOON, k == 2 ? 1.3 : 1)); for (int k = 0; k < 7; k++) { double w = k * 2.4, d = k == 0 ? 0 : .036; var top = C(Math.Cos(w) * d, .315 - .012 * (k % 3), Math.Sin(w) * d); e.Stick(new[] { C(0, .250, 0), top }, new[] { .0026, .0022 }, IVYGREEN, t => 1.1, 4); Shrubs.Bloom(e, top, Sculpt.Unit(C(Math.Cos(w) * d * 9, 1, Math.Sin(w) * d * 9)), .0300, 5, k % 3 == 0 ? ROSECREAM : ROSEPINK, LEAFGOLD, .5, k); } }, C(0, .1200, 0), 1);
            // climbing roses on two of the columns
            foreach (double deg in new[] { 120.0, 240.0 })
            {
                double[] G(double t) { double w = t * 9.0 + deg, r = .0560; var o = At(deg, .100 + .720 * t, R); return C(o[0] + Math.Cos(w) * r, o[1], o[2] + Math.Sin(w) * r); } var stem = new double[19][]; for (int k = 0; k <= 18; k++) stem[k] = G(k / 18.0); m.Stick(stem, Even(19, .0070), OAKEN, t => .9 + .3 * t, 5);
                for (int k = 0; k < 18; k++) { var p = G((k + .5) / 18); var o = At(deg, p[1], R); var n = Sculpt.Unit(C(p[0] - o[0], .1, p[2] - o[2])); Monuments.Ivy(m, G(k / 18.0), G((k + 1) / 18.0), n, .070, 3, 6420 + k + deg); if (k % 4 == 1) Shrubs.Bloom(m, Plus(p, n, .0160), n, .0400, 5, k % 2 == 0 ? ROSECREAM : ROSEPINK, LEAFGOLD, .5, k); }
            }
            Ornaments.Put(m, WatchLamp, C(0, .8900, 0), 2.30, .2); m.Stick(new[] { C(0, .880, 0), C(0, 1.300, 0) }, Even(2, .0050), WROUGHT, t => 1.2, 5); return true;
        }

        // a roof of n slopes that meet in one point, laid with shingles; apothem: from the middle to the middle of an eave; first: the way the first slope looks
        static void Tented(Sculpt m, double[] mid, int n, double first, double apothem, double y0, double y1, double bend, int rows, double tile, int rgb, double[] trim, int seed, Laid? kind = null)
        {
            double tan = Math.Tan(Math.PI / n); double Way(double t) => y0 + (y1 - y0) * ((1 - bend) * t + bend * t * t); double[] Out(int s) => C(Math.Sin(first + s * 2 * Math.PI / n), 0, Math.Cos(first + s * 2 * Math.PI / n));
            double[] On(int s, double u, double t, double h) { var o = Out(s); double k = Math.Max(0, Math.Min(1, t)), dy = (y1 - y0) * (1 - bend + 2 * bend * k), l = Math.Sqrt(dy * dy + apothem * apothem), d = apothem * (1 - t) + dy / l * h; return C(mid[0] + o[0] * d + o[2] * u, Way(t) + apothem / l * h, mid[2] + o[2] * d - o[0] * u); }
            for (int s = 0; s < n; s++)
            {
                double half = apothem * tan; const int CUT = 6; for (int k = 0; k < CUT; k++) { double a = (double)k / CUT, b = (k + 1.0) / CUT; var g0 = Sculpt.Less(On(s, 0, a, 1), On(s, 0, a, 0)); foreach (int side in new[] { 1, -1 }) { var g = C(g0[0] * side, g0[1] * side, g0[2] * side); double h = side > 0 ? 0 : -.0140; var c = side > 0 ? Workshops.Tint(rgb, .46) : PINEWOOD; int f = m.Corner(On(s, -half * (1 - a), a, h), g, c, side > 0 ? 1 : .9); m.Corner(On(s, half * (1 - a), a, h), g, c, side > 0 ? 1 : .9); m.Corner(On(s, -half * (1 - b), b, h), g, c, side > 0 ? 1 : .9); m.Corner(On(s, half * (1 - b), b, h), g, c, side > 0 ? 1 : .9); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); } }
                for (int r = 0; r < rows; r++) { double w = half * (1 - (r + .4) / rows); int count = Math.Max(1, (int)Math.Round(2 * w / tile)); if (count % 2 != r % 2) count++; int row = r, side = s; Tiles(m, (u, t, h) => On(side, u / w * half * (1 - Math.Min(1, (row + t) / rows)), (row + t) / rows, h), -w, w, 1, count, rgb, kind ?? (n == 4 ? Laid.Shake : Laid.Beaver), seed + r * 17 + s * 211); }
                Slat(m, On(s, -half, .012, -.010), On(s, half, .012, -.010), Out(s), .0150, .0110, trim, seed + 900 + s); var hip = new double[7][]; for (int k = 0; k <= 6; k++) { double t = k / 6.0; hip[k] = On(s, half * (1 - t), t, .0100); } Planks.Deaf((kind ?? (n == 4 ? Laid.Shake : Laid.Beaver)) != Laid.Shake, () => m.Stick(hip, new[] { .0200, .0195, .0190, .0185, .0180, .0175, .0170 }, Workshops.Tint(rgb, .80), t => .95, 6));
            }
        }

        // ---- the old quarry: a crane over the working place, dressed blocks, the shed for the tools
        static readonly double[][] QUARRIED = { new[] { .430, .415, .360 }, new[] { .500, .480, .410 }, new[] { .360, .355, .320 } };
        // a dressed block: worn edges, the marks of the chisel on two of its sides, the halves of the wedge holes along its top
        static void Dressed(Sculpt m, double[] o, double[] half, double[] c, double turn, int seed) => Ornaments.Put(m, q =>
        {
            Beam(q, C(0, 0, 0), half, c, seed, 1, .14); int n = (int)(half[0] * 2 / .045); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < n; k++) { double x = -half[0] + (k + .5) * half[0] * 2 / n, lean = .012 * (Sculpt.Dice(k, seed) - .5), top = half[1] * (.55 + .25 * Sculpt.Dice(k, seed + 1)), low = -half[1] * (.55 + .3 * Sculpt.Dice(k, seed + 2)); q.Stick(new[] { C(x + lean, top, s * (half[2] + .0004)), C(x - lean, low, s * (half[2] + .0004)) }, new[] { .0022, .0030 }, c, t => .66, 3); }
            for (int k = 0; k < 4; k++) q.Stick(new[] { C(-half[0] * .72 + half[0] * .48 * k, half[1] + .0005, half[2] - .003), C(-half[0] * .72 + half[0] * .48 * k, half[1] * .62, half[2] - .001) }, new[] { .0085, .0070 }, c, t => .50, 6);
        }, o, 1, turn);
        internal static bool Stonecrane(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; if (q.Half(0) < .6 || q.Lo[1] < 1) return true;
            // two pairs of legs, a beam laid over them, stays between
            foreach (int s in new[] { -1, 1 }) { foreach (int z in new[] { -1, 1 }) { m.Stick(new[] { C(s * .560, .010, .100 + z * .270), C(s * .505, 1.165, .100 + z * .020) }, new[] { .0480, .0380 }, OAKEN, t => .95 + .1 * t, 9); Dressed(m, C(s * .560, .012, .100 + z * .270), C(.0900, .0400, .0900), QUARRIED[2], .2 * s * z, 6501 + s + z * 3); } m.Stick(new[] { C(s * .552, .420, -.120), C(s * .552, .420, .320) }, Even(2, .0220), OAKEN, t => 1, 7); m.Stick(Circle(C(s * .506, 1.120, .100), .0560, 12), Even(13, .0130), HEMPEN, t => .9, 5); m.Stick(Circle(C(s * .506, 1.142, .100), .0550, 12), Even(13, .0130), HEMPEN, t => 1, 5); }
            m.Stick(new[] { C(-.740, 1.190, .100), C(-.735, 1.190, .100), C(.735, 1.190, .100), C(.740, 1.190, .100) }, new[] { .0420, .0520, .0500, .0400 }, OAKEN, t => 1.05, 11);
            // the windlass between the left legs' stays: a drum with its rope, a crank, the rope up over the wheel and down to the block
            m.Stick(new[] { C(-.640, .4520, .100), C(-.300, .4520, .100) }, Even(2, .0140), WROUGHT, t => 1.3, 8); m.Stick(new[] { C(-.520, .4520, .100), C(-.330, .4520, .100) }, Even(2, .0520), PINEWOOD, t => 1, 12); for (int k = 0; k < 9; k++) { var ring = new double[13][]; for (int i = 0; i <= 12; i++) { double w = 2 * Math.PI * i / 12; ring[i] = C(-.500 + .0165 * k, .4520 + Math.Cos(w) * .0580, .100 + Math.Sin(w) * .0580); } m.Stick(ring, Even(13, .0085), HEMPEN, t => .95, 5); }
            Slat(m, C(-.315, .400, -.085), C(-.315, .400, .285), C(1, 0, 0), .0200, .0120, OAKEN, 6510); foreach (int z in new[] { -1, 1 }) Slat(m, C(-.315, .000, .100 + z * .180), C(-.315, .480, .100 + z * .060), C(1, 0, 0), .0180, .0140, OAKEN, 6511 + z); Slat(m, C(-.6400, .4520, .100), C(-.6400, .5800, .150), C(1, 0, 0), .0110, .0080, WROUGHT, 6513); m.Stick(new[] { C(-.6400, .5750, .148), C(-.7300, .5750, .148) }, Even(2, .0120), HONEYWOOD, t => 1.05, 8);
            void Wheel(double x, double y, double r) => Posed(m, C(x, y, .100), C(0, 0, 1), C(0, 1, 0), e => { Turn(e, new[,] { { 0, -.0150 }, { r, -.0150 }, { r, -.0080 }, { r * .80, 0 }, { r, .0080 }, { r, .0150 }, { 0, .0150 } }, 16, (k, w) => HONEYWOOD); foreach (int s in new[] { -1, 1 }) Beam(e, C(0, s * .0200, r * .35), C(.0140, .0030, r * 1.15), WROUGHT, 6515, 1, .3); });
            Wheel(0, 1.0750, .0480); Wheel(0, .7900, .0420); m.Stick(new[] { C(-.420, .5000, .110), C(-.0480, 1.0700, .104) }, Even(2, .0085), HEMPEN, t => .95, 6); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .0440, 1.0700, .100), C(s * .0400, .7950, .100) }, Even(2, .0080), HEMPEN, t => 1, 6);
            m.Stick(new[] { C(0, .7450, .100), C(0, .7150, .100), C(.0240, .6950, .100), C(.0180, .6700, .100), C(-.0060, .6680, .100) }, new[] { .0085, .0085, .0085, .0075, .0050 }, WROUGHT, t => 1.3, 7); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) m.Stick(new[] { C(.006, .6750, .100), C(x * .100, .6050, .100 + z * .105), C(x * .104, .3880, .100 + z * .109) }, Even(3, .0070), HEMPEN, t => 1, 5);
            Dressed(m, C(0, .4900, .100), C(.1500, .1080, .1400), QUARRIED[1], 0, 6520);
            // blocks that wait for the cart, one on another, and chips about them
            Dressed(m, C(-.5500, .0900, .6300), C(.2200, .1000, .1700), QUARRIED[0], .06, 6530); Dressed(m, C(-.5200, .2830, .6200), C(.1900, .0930, .1550), QUARRIED[1], -.14, 6531); Dressed(m, C(.5000, .0880, .6300), C(.2000, .0980, .1650), QUARRIED[2], .24, 6532); Dressed(m, C(.0400, .0650, .7000), C(.1650, .0750, .1300), QUARRIED[1], -.30, 6533); Dressed(m, C(.5600, .1150, -.4900), C(.2000, .1300, .1900), QUARRIED[0], -.10, 6534); Dressed(m, C(.5300, .3200, -.5000), C(.1500, .0800, .1450), QUARRIED[1], .22, 6535);
            for (int k = 0; k < 12; k++) { double x = -.32 + .80 * Sculpt.Dice(k, 6541), z = .36 + .16 * Sculpt.Dice(k, 6542), s = .018 + .024 * Sculpt.Dice(k, 6543); Orb(m, C(x, s * .3, z), s * 1.3, s * .8, s, y => QUARRIED[k % 3], 6, 4); }
            // a mallet and a chisel left on the block, a crowbar at its side
            Posed(m, C(-.4700, .3930, .6400), C(.55, .06, .8), C(0, 1, 0), e => { e.Stick(new[] { C(0, -.070, 0), C(0, .080, 0) }, new[] { .0095, .0085 }, HONEYWOOD, t => 1, 6); e.Stick(new[] { C(0, .075, 0), C(0, .080, 0), C(0, .140, 0), C(0, .145, 0) }, new[] { .0240, .0280, .0280, .0240 }, OAKEN, t => 1, 10); }); m.Stick(new[] { C(-.6300, .3850, .5600), C(-.5400, .3850, .5300) }, new[] { .0090, .0070 }, TINNED, t => 1, 6); m.Stick(new[] { C(.3000, .000, .800), C(.3450, .3200, .7600), C(.3560, .3550, .7450) }, new[] { .0100, .0090, .0050 }, WROUGHT, t => 1.4, 6);
            // the shed: a wall of boards on a sill of stone, a door, slates
            var roof = new Roofing { AlongX = true, U0 = -.720, U1 = -.080, Mid = -.550, Wide = .250, Over = .085, End = .075, Eave = .440, Top = .760, Rgb = 0x5F6F76 }; Walled(m, C(-.735, -.040, -.815), C(-.065, .050, -.285), 1, .1300, FIELDSTONES, 6550, .0080); const int B = 9; for (int k = 0; k < B; k++) foreach (int s in new[] { -1, 1 }) { double x = -.720 + .640 * (k + .5) / B; if (s > 0 && k > 4 && k < 8) continue; Beam(m, C(x, .2450, -.550 + s * .2430), C(.320 / B, .2000, .0090), Lit(HONEYWOOD, .82 + .3 * Sculpt.Dice(k, 6551 + s)), 6552 + k, 1, .3); }
            for (int k = 0; k < 7; k++) foreach (int s in new[] { -1, 1 }) Beam(m, C(s < 0 ? -.711 : -.089, .2450, -.7930 + .0810 * k), C(.0090, .2000, .0395), Lit(HONEYWOOD, .82 + .3 * Sculpt.Dice(k, 6561 + s)), 6562 + k, 1, .3); foreach (int e in new[] { -1, 1 }) Gablewall(m, roof, e, .440, HONEYWOOD, OAKEN, 6570 + e); Roofed(m, roof, Laid.Point, 6, .075, OAKEN, 6575); Framed(m, -.720, -.080, -.800, -.300, .045, .455, .0210, OAKEN, 6580);
            for (int k = 0; k < 3; k++) Beam(m, C(-.3290 + .0700 * (k + .5), .2250, -.3020), C(.0335, .1750, .0100), Lit(CURTAINTEAL, .9 + .25 * Sculpt.Dice(k, 6590)), 6590 + k, 1, .4); foreach (double y in new[] { .130, .320 }) Beam(m, C(-.2300, y, -.2910), C(.0900, .0090, .0040), WROUGHT, 6594, 1, .3); Orb(m, C(-.1420, .2250, -.2850), .0110, .0110, .0110, y => LEAFGOLD, 8, 6); foreach (int s in new[] { -1, 1 }) Beam(m, C(-.2240 + s * .1180, .2350, -.2960), C(.0130, .1950, .0140), OAKEN, 6596 + s, 1, .3);
            // a pick and a shovel lean at its wall, a barrel for the water
            m.Stick(new[] { C(-.4400, .000, -.1900), C(-.4600, .3600, -.2720) }, new[] { .0110, .0095 }, HONEYWOOD, t => 1, 6); m.Stick(new[] { C(-.5700, .3050, -.2660), C(-.5150, .3450, -.2630), C(-.4590, .3560, -.2620), C(-.4030, .3450, -.2630), C(-.3480, .3050, -.2660) }, new[] { .0030, .0100, .0140, .0100, .0030 }, WROUGHT, t => 1.4, 6); m.Stick(new[] { C(-.6200, .080, -.2000), C(-.6000, .3950, -.2700) }, new[] { .0100, .0095 }, HONEYWOOD, t => 1, 6); Posed(m, C(-.6250, .0450, -.1930), C(-.06, 1, -.2), C(0, .2, 1), e => Beam(e, C(0, 0, 0), C(.0440, .0600, .0050), TINNED, 6599, 1, .4)); Ornaments.Put(m, e => RainBarrel(e), C(.0600, 0, -.5600), 1.05); return true;
        }
    }
}
