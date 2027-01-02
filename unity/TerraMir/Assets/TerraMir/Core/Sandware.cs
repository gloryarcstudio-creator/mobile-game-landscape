// Step U1285: what a castle of sand is made of (rules: Core/Sandwork, the beach: Core/Sandlife): what comes out of the moulds, the moulds themselves, shells, pebbles, twigs and flags, the mound with its ditch. In the models' own space,
// y up, z toward whoever builds; a piece stands on 0 in the middle of its cell. The sand is painted here by how wet it is, its grains are in the shader (Shaders/Sand).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Sdwet() => C(.430, .252, .088); static double[] Sddry() => C(.680, .440, .165);
        static double[] Sdsand(double y, double dry = .5) => Mix(Sdwet(), Sddry(), dry + y * 4.2);

        // a block with round corners, set up from rows of how far its sides lean in and how high; its top is closed. hx, hz: half its width and depth
        static void Sdblock(Sculpt m, double hx, double hz, double corner, double[,] row, Func<double, double[]> paint)
        {
            const int ROUND = 3; int from = m.Count, first = m.Tri.Count, n = row.GetLength(0), around = 4 * (ROUND + 1); bool Same(int a, int b) => Math.Abs(row[a, 0] - row[b, 0]) < 1e-9 && Math.Abs(row[a, 1] - row[b, 1]) < 1e-9;
            double[] At(int k, int q, out double cx, out double cz) { int s = q / (ROUND + 1); double w = (s + (double)(q % (ROUND + 1)) / ROUND) * Math.PI / 2, x = hx - row[k, 0], z = hz - row[k, 0], r = Math.Min(corner, Math.Min(x, z) * .9), sx = s == 0 || s == 3 ? 1 : -1, sz = s < 2 ? 1 : -1; cx = Math.Cos(w); cz = Math.Sin(w); return C(sx * (x - r) + cx * r, row[k, 1], sz * (z - r) + cz * r); }
            for (int k = 0; k < n; k++) { int a = k > 0 && !Same(k, k - 1) ? k - 1 : k, b = k < n - 1 && !Same(k, k + 1) ? k + 1 : k; double dr = row[a, 0] - row[b, 0], dy = row[b, 1] - row[a, 1]; for (int q = 0; q < around; q++) { var p = At(k, q, out double cx, out double cz); m.Corner(p, Sculpt.Unit(C(dy * cx, -dr, dy * cz)), paint(row[k, 1]), .96 + .08 * Sculpt.Dice(q, k * 7 + (int)(hx * 9000))); } }
            for (int k = 0; k < n - 1; k++) for (int q = 0; q < around; q++) { int a = from + k * around + q, b = from + k * around + (q + 1) % around; m.Face(a, b, a + around); m.Face(b, b + around, a + around); }
            m.Light(from, first); int top = m.Corner(C(0, row[n - 1, 1], 0), C(0, 1, 0), paint(row[n - 1, 1]), 1.05), o = m.Count; for (int q = 0; q < around; q++) m.Corner(At(n - 1, q, out _, out _), C(0, 1, 0), paint(row[n - 1, 1]), 1.05); for (int q = 0; q < around; q++) m.Face(top, o + q, o + (q + 1) % around);
        }
        static void Sdtooth(Sculpt m, double x, double y, double z, double hx, double hz, double high, double turn = 0) => Ornaments.Put(m, q => Sdblock(q, hx, hz, .0022, new[,] { { -.0004, -.004 }, { 0, .001 }, { .0006, high - .002 }, { .0016, high } }, h => Sdsand(y + h, .62)), C(x, y, z), 1, turn);
        // a small window pressed in: at a place of the wall, the way the wall looks
        static void Sdwindow(Sculpt m, double[] at, double[] way, double wide, double high) => Posed(m, at, way, C(0, 1, 0), q => { var rim = new double[9][]; rim[0] = C(-wide, .0006, -high); rim[1] = C(wide, .0006, -high); for (int k = 0; k < 7; k++) { double a = Math.PI * k / 6; rim[2 + k] = C(Math.Cos(a) * wide, .0006, high * .35 + Math.Sin(a) * wide); } Inlay(q, C(0, 1, 0), C(.135, .080, .036), 1, rim); });

        // ---- what comes out of the moulds
        static void Sdround(Sculpt m)
        {
            const double R = .0420, H = .0900; Turn(m, new[,] { { R * 1.10, -.0100 }, { R * 1.07, .0010 }, { R * 1.01, .0050 }, { R * .955, .0300 }, { R * .955, .0300 }, { R * .975, .0315 }, { R * .975, .0345 }, { R * .950, .0360 }, { R * .950, .0360 }, { R * .910, .0660 }, { R * .930, .0700 }, { R * 1.010, .0745 }, { R * 1.025, .0760 }, { R * 1.025, H }, { R * 1.025, H }, { R * .780, H }, { R * .780, H }, { R * .770, H - .0070 }, { R * .770, H - .0070 }, { 0, H - .0065 } }, 26, (k, w) => Lit(Sdsand(k > 15 ? .05 : new[] { 0, 0, .004, .03, .03, .032, .035, .036, .036, .066, .07, .075, .076, .09, .09, .09 }[k]), (k > 15 ? .80 : 1) * (.965 + .07 * Sculpt.Dice((int)(w * 40), k * 3))));
            for (int k = 0; k < 8; k++) { double w = (k + .5) * Math.PI / 4, e = R * .905; Sdtooth(m, Math.Cos(w) * e, H, Math.Sin(w) * e, .0048, .0086, .0115, -w); }
            foreach (double w in new[] { Math.PI / 2, Math.PI / 2 + 2.09, Math.PI / 2 - 2.09 }) Sdwindow(m, C(Math.Cos(w) * R * .928, .0520, Math.Sin(w) * R * .928), Sculpt.Unit(C(Math.Cos(w), .05, Math.Sin(w))), .0052, .0068);
        }
        static void Sdsquare(Sculpt m)
        {
            const double R = .0395, H = .0840; Sdblock(m, R, R, .0060, new[,] { { -.0034, -.0100 }, { -.0026, .0010 }, { -.0004, .0044 }, { .0022, .0300 }, { .0030, .0620 }, { .0030, .0620 }, { -.0006, .0660 }, { -.0010, .0675 }, { -.0010, H }, { -.0010, H } }, y => Sdsand(y));
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Sdtooth(m, a * (R - .0070), H, b * (R - .0070), .0078, .0078, .0125);
            foreach (int a in new[] { -1, 1 }) { Sdtooth(m, 0, H, a * (R - .0045), .0078, .0052, .0110); Sdtooth(m, a * (R - .0045), H, 0, .0052, .0078, .0110); }
            for (int s = 0; s < 4; s++) { double a = s * Math.PI / 2, x = Math.Sin(a), z = Math.Cos(a); foreach (int e in s % 2 == 0 ? new[] { -1, 1 } : new[] { 0 }) Sdwindow(m, C(x * (R - .0024) + z * e * .0155, .0440, z * (R - .0024) - x * e * .0155), Sculpt.Unit(C(x, .03, z)), .0050, .0068); }
        }
        // the middle of a wall, and a half of it that runs toward +x up to the next cell
        static void Sdhub(Sculpt m) { Sdblock(m, .0165, .0165, .0050, new[,] { { -.0026, -.0100 }, { -.0018, .0010 }, { 0, .0040 }, { .0018, .0510 }, { .0028, .0530 } }, y => Sdsand(y)); Sdtooth(m, 0, .0530, 0, .0105, .0105, .0060); }
        static void Sdarm(Sculpt m)
        {
            Ornaments.Put(m, q => Sdblock(q, .0290, .0135, .0030, new[,] { { -.0026, -.0100 }, { -.0018, .0010 }, { 0, .0040 }, { .0012, .0450 }, { .0020, .0465 } }, y => Sdsand(y)), C(.0270, 0, 0), 1); foreach (double x in new[] { .0230, .0410 }) Sdtooth(m, x, .0465, 0, .0052, .0112, .0078);
        }
        // a gate: one goes through it from front to back; two small turrets beside the arch
        static void Sdgate(Sculpt m)
        {
            const double W = .0470, D = .0200, H = .0660, A = .0165, S = .0240; var inner = new List<double[]>(); var outer = new List<double[]>(); for (int k = 0; k <= 3; k++) { inner.Add(C(-A, -.006 + (S + .006) * k / 3, 0)); outer.Add(C(-W, -.006 + (H + .006) * k / 3, 0)); } for (int k = 1; k < 10; k++) { double a = Math.PI * (1 - k / 10.0); inner.Add(C(Math.Cos(a) * A, S + Math.Sin(a) * A, 0)); outer.Add(C(-W + 2 * W * k / 10, H, 0)); } for (int k = 3; k >= 0; k--) { inner.Add(C(A, -.006 + (S + .006) * k / 3, 0)); outer.Add(C(W, -.006 + (H + .006) * k / 3, 0)); }
            foreach (int s in new[] { -1, 1 }) { int f = m.Count; for (int k = 0; k < inner.Count; k++) { m.Corner(C(inner[k][0], inner[k][1], s * D), C(0, 0, s), Sdsand(inner[k][1]), .94); m.Corner(C(outer[k][0], outer[k][1], s * D), C(0, 0, s), Sdsand(outer[k][1])); } for (int k = 0; k + 1 < inner.Count; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
            int o = m.Count; for (int k = 0; k < inner.Count; k++) { var g = k <= 3 ? C(1, 0, 0) : k >= inner.Count - 4 ? C(-1, 0, 0) : C(-inner[k][0], S - inner[k][1], 0); foreach (int s in new[] { -1, 1 }) m.Corner(C(inner[k][0], inner[k][1], s * D), g, Sdsand(inner[k][1]), .58); } for (int k = 0; k + 1 < inner.Count; k++) { int a = o + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            void Quad(double[] a, double[] b, double[] c, double[] d, double[] n) { int f = m.Count; foreach (var p in new[] { a, b, c, d }) m.Corner(p, n, Sdsand(p[1])); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            foreach (int s in new[] { -1, 1 }) Quad(C(s * W, -.006, -D), C(s * W, -.006, D), C(s * W, H, D), C(s * W, H, -D), C(s, 0, 0)); Quad(C(-W, H, -D), C(W, H, -D), C(W, H, D), C(-W, H, D), C(0, 1, 0));
            foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Ornaments.Put(m, q => Turn(q, new[,] { { .0140, -.0060 }, { .0132, .0030 }, { .0116, .0560 }, { .0136, .0620 }, { .0140, .0640 }, { .0140, .0760 }, { .0126, .0780 }, { 0, .0785 } }, 14, (k, w) => Sdsand(k * .011)), C(s * .0335, 0, e * (D - .0015)), 1);
            for (int k = -1; k <= 1; k += 2) Sdtooth(m, k * .0085, H, 0, .0055, D, .0080); for (int k = 0; k < 7; k++) { double a = Math.PI * (k + .5) / 7, x = Math.Cos(a), y = Math.Sin(a); foreach (int e in new[] { -1, 1 }) Posed(m, C(x * (A + .0055), S + y * (A + .0055), e * D), C(0, 0, e), C(x, y, 0), q => Sdblock(q, .0034, .0044, .0012, new[,] { { 0, -.0010 }, { .0002, .0010 }, { .0010, .0020 } }, h => Sdsand(.07, .6))); }
        }
        // a roof from a mould like a shell: its ribs wind up to the tip
        static void Sdcone(Sculpt m) { const int N = 11; var row = new double[N + 4, 2]; row[0, 0] = .0480; row[0, 1] = -.0060; row[1, 0] = .0500; row[1, 1] = .0010; row[2, 0] = .0496; row[2, 1] = .0044; for (int k = 0; k < N; k++) { double t = (k + .2) / (N - .4); row[3 + k, 0] = .0470 * Math.Pow(1 - t, .92) + .0032 * t; row[3 + k, 1] = .0060 + .0800 * t; } row[N + 3, 0] = 0; row[N + 3, 1] = .0880; Turn(m, row, 32, (k, w) => Lit(Sdsand(k < 3 ? .03 : .03 + .006 * k), 1 + .10 * Math.Cos(8 * w + k * .55)), (k, w) => k < 2 || k > N + 1 ? 1 : 1 + .050 * Math.Cos(8 * w + k * .55)); }
        // a dome like a cake
        static void Sddome(Sculpt m) { const int N = 9; var row = new double[N + 4, 2]; row[0, 0] = .0440; row[0, 1] = -.0080; row[1, 0] = .0455; row[1, 1] = .0020; row[2, 0] = .0450; row[2, 1] = .0100; for (int k = 0; k < N; k++) { double a = .12 + (Math.PI / 2 - .20) * k / (N - 1); row[3 + k, 0] = .0450 * Math.Cos(a); row[3 + k, 1] = .0120 + .0400 * Math.Sin(a); } row[N + 3, 0] = 0; row[N + 3, 1] = .0525; Turn(m, row, 36, (k, w) => Lit(Sdsand(.02 + row[k, 1]), 1 + .09 * Math.Cos(12 * w)), (k, w) => k < 1 || k > N ? 1 : 1 + .040 * Math.Cos(12 * w)); Orb(m, C(0, .0530, 0), .0075, .0062, .0075, t => Sdsand(.08), 10, 6); }

        // ---- the moulds: each the other way up over what it makes, its rim on the sand
        static readonly int[] SDPAINT = { 0xe2574c, 0x2fa39a, 0x4b7fc4, 0xf0b63c, 0x9a6bc0, 0xef8a4a };
        static void Sdmould(Sculpt m, int k)
        {
            var c = Evening.Lin(SDPAINT[k]); var pale = Mix(c, C(1, 1, 1), .28); void Box(double hx, double hz, double high) { Sdblock(m, hx, hz, .0070, new[,] { { -.0050, -.0010 }, { -.0050, .0030 }, { -.0044, .0042 }, { -.0004, .0044 }, { -.0004, .0044 }, { .0026, high - .0050 }, { .0042, high - .0012 }, { .0070, high } }, y => y < .0045 ? pale : c); m.Stick(new[] { C(-.0180, high - .001, 0), C(-.0165, high + .0110, 0), C(0, high + .0155, 0), C(.0165, high + .0110, 0), C(.0180, high - .001, 0) }, Even(5, .0032), pale, t => 1, 7); }
            switch (k)
            {
                case 0: Turn(m, new[,] { { .0500, -.0010 }, { .0528, 0 }, { .0528, .0036 }, { .0490, .0050 }, { .0478, .0050 }, { .0478, .0050 }, { .0440, .0960 }, { .0420, .1000 }, { .0385, .1000 }, { .0375, .0985 }, { 0, .0985 } }, 26, (q, w) => q < 4 ? pale : Lit(c, q > 8 ? .86 : 1 + .05 * Math.Sin(w * 2))); m.Stick(new[] { C(-.0500, .0060, 0), C(-.0520, .0140, .0200), C(-.0330, .0200, .0440), C(0, .0225, .0540), C(.0330, .0200, .0440), C(.0520, .0140, .0200), C(.0500, .0060, 0) }, Even(7, .0024), C(.80, .80, .76), t => 1, 7); break;
                case 1: Box(.0440, .0440, .0940); break; case 2: Box(.0560, .0190, .0600); break; case 3: Box(.0530, .0300, .0820); break;
                case 4: Turn(m, new[,] { { .0530, -.0010 }, { .0558, 0 }, { .0558, .0036 }, { .0520, .0050 }, { .0520, .0050 }, { .0300, .0450 }, { .0100, .0850 }, { .0080, .0900 }, { .0110, .0935 }, { .0115, .0990 }, { .0070, .1030 }, { 0, .1035 } }, 32, (q, w) => q < 4 ? pale : Lit(c, 1 + .08 * Math.Cos(8 * w + q * .5)), (q, w) => q > 4 && q < 7 ? 1 + .04 * Math.Cos(8 * w + q * .5) : 1); break;
                default: Turn(m, new[,] { { .0490, -.0010 }, { .0518, 0 }, { .0518, .0036 }, { .0482, .0050 }, { .0482, .0050 }, { .0478, .0160 }, { .0430, .0340 }, { .0320, .0480 }, { .0170, .0565 }, { .0110, .0585 }, { .0110, .0650 }, { .0070, .0680 }, { 0, .0685 } }, 36, (q, w) => q < 4 ? pale : Lit(c, 1 + .08 * Math.Cos(12 * w)), (q, w) => q > 4 && q < 9 ? 1 + .035 * Math.Cos(12 * w) : 1); break;
            }
        }

        // ---- what adorns it
        // a scallop standing on its hinge and looking at z: so large, so many ribs
        static void Sdscallop(Sculpt m, double r, int ribs, int per, double[] deep, double[] pale)
        {
            int n = ribs * per; double[] At(double s, double t) { double a = (s * 2 - 1) * 1.22, e = .10 + .90 * t, l = r * (1 - .13 * Math.Pow(Math.Abs(s * 2 - 1), 2.2)) * (1 + .018 * Math.Cos(2 * Math.PI * ribs * s) * t); return C(Math.Sin(a) * l * e, .02 * r + Math.Cos(a) * l * e * .98, r * (.30 * Math.Sin(Math.PI * Math.Pow(t, .72) * .80 + .12) * (1 - .55 * Math.Pow(s * 2 - 1, 2)) + .022 * Math.Cos(2 * Math.PI * ribs * s) * t)); }
            Plate(m, n, 8, At, (s, t) => r * .020, (s, t, up) => Lit(Mix(deep, pale, .5 - .5 * Math.Cos(2 * Math.PI * ribs * s) * .7 + .35 * Math.Sin(t * 19) * .5), up < 0 ? .9 : 1)); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * r * .17, r * .055, r * .075), C(r * .15, r * .060, r * .030), Lit(deep, .95), 3, 1, .6);
        }
        static void Sdshell(Sculpt m) => Sdscallop(m, .0300, 9, 4, C(.800, .360, .260), C(.960, .800, .680));
        static void Sdlying(Sculpt m) => Posed(m, C(0, .0010, .0150), C(0, .16, -1), C(0, 1, .16), q => Sdscallop(q, .0340, 9, 4, C(.800, .360, .260), C(.960, .800, .680)));
        static readonly double[][] SDSTONES = { new[] { .46, .43, .40 }, new[] { .70, .66, .60 }, new[] { .33, .35, .40 }, new[] { .58, .40, .31 }, new[] { .82, .80, .76 } };
        static void Sdstone(Sculpt m, double x, double z, double r, int seed, double low = 0) { double a = Sculpt.Dice(seed, 5) * 6.28; Posed(m, C(x, low + r * .34, z), Sculpt.Unit(C(.2 * Math.Cos(a), 1, .2 * Math.Sin(a))), C(Math.Cos(a * 1.7), 0, Math.Sin(a * 1.7)), q => Orb(q, C(0, 0, 0), r, r * .58, r * (.68 + .25 * Sculpt.Dice(seed, 6)), t => Lit(SDSTONES[seed % 5], .78 + .30 * t), 10, 6)); }
        static void Sdpebbles(Sculpt m) { double[,] at = { { 0, .004, .0160 }, { -.0235, -.0060, .0120 }, { .0215, -.0100, .0130 }, { .0110, .0230, .0110 }, { -.0140, .0210, .0095 }, { .0010, -.0230, .0100 }, { .0300, .0120, .0075 } }; for (int k = 0; k < 7; k++) Sdstone(m, at[k, 0], at[k, 1], at[k, 2], k + 3); }
        static void Sdring(Sculpt m) { for (int k = 0; k < 15; k++) { double a = k * 2 * Math.PI / 15; Sdstone(m, Math.Cos(a) * .0475, Math.Sin(a) * .0475, .0080 + .0022 * Sculpt.Dice(k, 8), k * 2 + 1); } }
        // a twig stuck in like a small tree
        static void Sdsprig(Sculpt m)
        {
            // a twig stuck into the sand as a tree: a thin stem that forks, and round leaves all over a round crown
            var bark = C(.230, .130, .060); var green = C(.110, .330, .070); var young = C(.360, .580, .130); double[] mid = C(.0010, .0640, .0005); m.Stick(new[] { C(0, -.010, 0), C(.0022, .0180, .0010), C(-.0008, .0400, 0), C(.0010, .0640, .0005) }, new[] { .0036, .0031, .0026, .0014 }, bark, t => 1, 7); foreach (double a in new[] { .6, 2.7, 4.6 }) m.Stick(new[] { C(0, .0400, 0), C(.0090 * Math.Cos(a), .0530, .0090 * Math.Sin(a)), C(.0165 * Math.Cos(a), .0650, .0165 * Math.Sin(a)) }, new[] { .0020, .0015, .0008 }, bark, t => 1, 5);
            const int LEAVES = 27; for (int k = 0; k < LEAVES; k++)
            {
                double h = 1 - 2 * (k + .5) / LEAVES, a = k * 2.39996, r = Math.Sqrt(1 - h * h), n = Sculpt.Dice(k, 7), far = .0150 + .0045 * Sculpt.Dice(k, 3); if (h < -.72) continue; var way = C(r * Math.Cos(a), h, r * Math.Sin(a)); var at = C(mid[0] + way[0] * far, mid[1] + way[1] * far * .92, mid[2] + way[2] * far); double lit = .5 + .5 * h; Posed(m, at, Sculpt.Unit(C(way[0], way[1] + .35, way[2])), Sculpt.Unit(C(way[0] * .25 - Math.Sin(a + n * 3) * .9, -.35 + .5 * n, way[2] * .25 + Math.Cos(a + n * 3) * .9)), q => Plate(q, 4, 5, (s, t) => { double u = t * 2 - 1, w = (s * 2 - 1) * .0098 * Math.Sqrt(Math.Max(0, 1 - u * u * (u > 0 ? 1 : .88))); return C(w, .0016 * Math.Abs(s * 2 - 1) - .0022 * u * u, .0098 * u); }, (s, t) => .0004, (s, t, side) => Lit(Mix(green, young, .15 + .55 * lit + .25 * n), (side < 0 ? .80 : 1) * (Math.Abs(s - .5) < .06 ? 1.16 : .96 + .08 * n))));
            }
        }
        static void Sdstick(Sculpt m) { m.Stick(new[] { C(0, -.0120, 0), C(0, .0660, 0) }, Even(2, .0016), C(.560, .380, .190), t => 1, 7); Orb(m, C(0, .0675, 0), .0030, .0030, .0030, t => C(.90, .62, .16), 7, 5); }
        static void Sdcloth(Sculpt m) => Plate(m, 9, 4, (s, t) => C(.0012 + .0400 * s, .0630 - .0260 * t * (1 - s * .55) - .0060 * s, .0042 * Math.Sin(s * 5.2) * (.3 + s)), (s, t) => .0004, (s, t, up) => C(1, 1, 1));

        // ---- the mound the castle stands on, its ditch, the sand thrown up round it, and the way the sea comes in
        public const double SDTOP = .0460, SDWIDE = .3400, SDDEEP = .2480, SDCORNER = .0900;
        static double Sdedge(double x, double z) { double qx = Math.Abs(x) - SDWIDE + SDCORNER, qz = Math.Abs(z) - SDDEEP + SDCORNER; return Math.Sqrt(Math.Pow(Math.Max(0, qx), 2) + Math.Pow(Math.Max(0, qz), 2)) + Math.Min(0, Math.Max(qx, qz)) - SDCORNER; }
        static double Sdease(double a, double b, double v) { v = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return v * v * (3 - 2 * v); }
        public static double Sdground(double x, double z)
        {
            double d = Sdedge(x, z), hand = .0040 * (TerraMath.VNoise(x * 14 + 5, z * 14 + 9) - .5); if (d < -.004) return SDTOP + .0009 * Math.Sin(x * 190 + 2.4 * Math.Sin(z * 23)) + .0016 * (TerraMath.VNoise(x * 30 + 1, z * 30) - .5);
            double way = Math.Exp(-x * x / .0032) * Sdease(-.10, -.20, z), y = SDTOP + (.0060 - SDTOP) * Sdease(-.004, .024, d), rim = .0340 + hand * 2.2 - .0290 * way; y += (rim - .0060) * Sdease(.050, .088, d); return y - (rim + .1100) * Math.Pow(Sdease(.088, .260, d), 1.15) + hand * Sdease(.05, .09, d);
        }
        static void Sdbase(Sculpt m)
        {
            const double STEP1 = .0160, OUT = .2000; int nx = (int)((SDWIDE + OUT) * 2 / STEP1), nz = (int)((SDDEEP + OUT) * 2 / STEP1), from = m.Count, first = m.Tri.Count; double X(int i) => (i - nx / 2.0) * STEP1; double Z(int j) => (j - nz / 2.0) * STEP1;
            for (int i = 0; i <= nx; i++) for (int j = 0; j <= nz; j++) { double x = X(i), z = Z(j), y = Sdground(x, z), d = Sdedge(x, z), wet = d < 0 ? .30 : d < .07 ? .62 : .62 * (1 - Sdease(.07, .17, d)); var n = C(Sdground(x - .008, z) - Sdground(x + .008, z), .016, Sdground(x, z - .008) - Sdground(x, z + .008)); var c = Mix(Mix(Sddry(), C(.760, .600, .370), Sdease(.06, .18, d)), Sdwet(), wet); m.Corner(C(x, y, z), Sculpt.Unit(n), c, .95 + .10 * Sculpt.Dice(i, j)); }
            for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) { int e = from + i * (nz + 1) + j; if (Sdedge(X(i), Z(j)) > .175 && Sdedge(X(i + 1), Z(j + 1)) > .175) continue; m.Face(e, e + 1, e + nz + 1); m.Face(e + 1, e + nz + 2, e + nz + 1); } m.Light(from, first);
        }
        // the water in the ditch: a ring that lies at 0, and the way out to the sea; red: foam, green: how much one sees of it
        static double[] Sdrim(double s, double off) { double hx = SDWIDE - SDCORNER, hz = SDDEEP - SDCORNER, r = SDCORNER + off, arc = Math.PI / 2 * (SDCORNER + .04), all = 4 * (hx + hz) + 4 * arc; s = (s % 1 + 1) % 1 * all; for (int q = 0; q < 4; q++) { double side = q % 2 == 0 ? 2 * hz : 2 * hx, a = q * Math.PI / 2, cx = q is 0 or 3 ? hx : -hx, cz = q < 2 ? hz : -hz; if (s < side) { double k = s - side / 2; return q == 0 ? C(hx + r, 0, k) : q == 1 ? C(-k, 0, hz + r) : q == 2 ? C(-hx - r, 0, -k) : C(k, 0, -hz - r); } s -= side; if (s < arc) { double w = a + s / arc * Math.PI / 2; return C(cx + Math.Cos(w) * r, 0, cz + Math.Sin(w) * r); } s -= arc; } return C(hx + r, 0, -hz); }
        static void Sdwater(Sculpt m)
        {
            const int N = 88; int f = m.Count; for (int k = 0; k < N; k++) for (int j = 0; j < 3; j++) m.Corner(Sdrim(k / (double)N, new[] { -.002, .036, .082 }[j]), C(0, 1, 0), C(0, 1, 0)); for (int k = 0; k < N; k++) for (int j = 0; j < 2; j++) { int a = f + k * 3 + j, b = f + (k + 1) % N * 3 + j; m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); }
            f = m.Count; for (int k = 0; k <= 6; k++) foreach (int s in new[] { -1, 1 }) m.Corner(C(s * .034, 0, -SDDEEP - .070 - .022 * k), C(0, 1, 0), C(.1 + .1 * k, 1 - k / 6.0, 0)); for (int k = 0; k < 6; k++) { int a = f + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
        }
        // the sheet of foam a wave leaves as it runs up: its front edge at 0, the rest behind it toward the sea
        static void Sdfoam(Sculpt m) { const int U = 30, V = 9; int f = m.Count; for (int i = 0; i <= U; i++) for (int j = 0; j <= V; j++) { double x = -.62 + 1.24 * i / U, v = j / (double)V, edge = .060 * Math.Cos(x * 2.6) + .016 * Math.Sin(x * 17 + 1) + .008 * Math.Sin(x * 41), side = Sdease(.62, .44, Math.Abs(x)); double foam = v < .12 ? 1 : Math.Max(0, .75 - v) * (.4 + .9 * TerraMath.VNoise(x * 24 + 3, v * 12)); m.Corner(C(x, 0, edge - .52 * v), C(0, 1, 0), C(Math.Min(1, foam), side * (v < .01 ? 0 : 1) * (1 - v) * (1.1 - .2 * v), 0)); } for (int i = 0; i < U; i++) for (int j = 0; j < V; j++) { int a = f + i * (V + 1) + j; m.Face(a, a + 1, a + V + 1); m.Face(a + 1, a + V + 2, a + V + 1); } }
        static void Sddot(Sculpt m) => Turn(m, new[,] { { .0060, 0 }, { .0050, .0006 }, { 0, .0007 } }, 12, (k, w) => C(1, 1, 1));
        static void Sdbridge(Sculpt m) { double[][] wood = { C(.430, .290, .150), C(.500, .350, .190), C(.380, .255, .135) }; for (int k = 0; k < 3; k++) Posed(m, C(-.0300 + .0300 * k, SDTOP + .0020 - .0010 * (k % 2), SDDEEP + .0440), C(.03 * (k - 1), 1, .09), C(.02 * (1 - k), 0, 1), q => Beam(q, C(0, 0, 0), C(.0130, .0034, .0680 - .0040 * (k % 2)), wood[k], 41 + k * 3, 2, .5)); }

        // what the children have brought: a pail of wet sand with a spade in it
        static void Sdpail(Sculpt m)
        {
            var c = Evening.Lin(0x4b7fc4); var pale = Evening.Lin(0xf4efe2); Turn(m, new[,] { { 0, .0020 }, { .0400, .0020 }, { .0420, .0040 }, { .0530, .0860 }, { .0560, .0870 }, { .0560, .0910 }, { .0510, .0910 }, { .0490, .0800 } }, 26, (k, w) => k is 4 or 5 or 6 ? pale : Lit(c, .94 + .08 * Math.Sin(w * 2))); Turn(m, new[,] { { .0500, .0800 }, { .0420, .0900 }, { .0220, .1010 }, { 0, .1040 } }, 20, (k, w) => Lit(Sdsand(.03, .2), .92 + .16 * Sculpt.Dice((int)(w * 9), k)));
            m.Stick(new[] { C(-.0545, .0860, 0), C(-.0560, .0700, .0260), C(-.0340, .0560, .0500), C(0, .0510, .0585), C(.0340, .0560, .0500), C(.0560, .0700, .0260), C(.0545, .0860, 0) }, Even(7, .0024), C(.62, .62, .60), t => 1, 7);
            Posed(m, C(.0120, .0900, -.0060), C(.32, 1, -.20), C(.5, 0, 1), q => { q.Stick(new[] { C(0, .0100, 0), C(0, .1050, 0) }, Even(2, .0058), C(.520, .320, .140), t => 1.05, 8); q.Stick(new[] { C(-.0200, .1060, 0), C(0, .1085, 0), C(.0200, .1060, 0) }, new[] { .0056, .0064, .0056 }, Evening.Lin(0xe2574c), t => 1, 8); });
        }
        static void Sdspade(Sculpt m) { m.Stick(new[] { C(0, .0480, 0), C(0, .1420, 0) }, Even(2, .0056), C(.520, .320, .140), t => 1.05, 8); m.Stick(new[] { C(-.0200, .1430, 0), C(0, .1455, 0), C(.0200, .1430, 0) }, new[] { .0056, .0064, .0056 }, Evening.Lin(0xe2574c), t => 1, 8); var iron = Evening.Lin(0xf0b63c); Plate(m, 8, 7, (s, t) => { double w = .0260 * (t < .65 ? 1 : Math.Cos((t - .65) / .35 * 1.30)); return C((s * 2 - 1) * w, .0540 - t * .0640, .0062 * (s * 2 - 1) * (s * 2 - 1)); }, (s, t) => .0018, (s, t, up) => Lit(iron, up < 0 ? .9 : 1)); }

        // ---- the picture on the page «Занятия», and the decoration for half the shelf
        static void Toysand(Sculpt m)
        {
            double Edge(double w) => 1 + .022 * Math.Sin(w * 5 + 2) + .014 * Math.Sin(w * 11); var dry = C(.720, .560, .330); Turn(m, new[,] { { 0, -.130 }, { .360, -.130 }, { .430, -.105 }, { .465, -.050 }, { .485, -.022 }, { .490, -.004 }, { .470, .008 }, { .400, .010 }, { .200, .010 }, { 0, .010 } }, 34, (k, w) => k < 2 ? Sdwet() : Mix(Sdwet(), dry, k < 4 ? .25 + .2 * Math.Sin(w * 6 + k) : .75 + .2 * Math.Sin(w * 4 + k * 2)), (k, w) => k < 2 ? 1 : Edge(w));
            const double S = 2.15; double[] At(double x, double y, double z) => C(x * S, .006 + y * S, z * S - .010); void Put(string name, double x, double z, double y = 0, double yaw = 0, double size = 1) => Toy(m, name, At(x, y, z), S * size, yaw); const double G = .0920; foreach (int a in new[] { -1, 1 }) { Put("own_sd_round", a * G, G * .55); Put("own_sd_square", a * G, -G * .75); Put("own_sd_cone", a * G, -G * .75, .084, 0, .92); Put("own_sd_arm", 0, -G * .75, 0, a > 0 ? 0 : Math.PI); } Put("own_sd_gate", 0, G * .55); Put("own_sd_hub", 0, -G * .75); Put("own_sd_round", 0, -G * .12, 0, 0, 1.12); Put("own_sd_round", 0, -G * .12, .1008, 0, 1.0); Put("own_sd_cone", 0, -G * .12, .1908, 0, .9);
            int n = 0; foreach (var (x, z, y, c) in new[] { (0.0, -G * .12, .268, 0xe2574c), (-G, G * .55, .086, 0xf0b63c), (G, G * .55, .086, 0x2fa39a) }) { double yaw = -.5 + .25 * n++; Toy(m, "own_sd_stick", At(x, y, z), S * .95, yaw); Toy(m, "own_sd_cloth", At(x, y, z), S * .95, yaw, 0, 0, Evening.Lin(c)); }
            Toy(m, "own_sd_lying", C(.120, .008, .345), 2.5, -.5); Toy(m, "own_sd_lying", C(-.215, .008, .300), 1.9, .9); Toy(m, "own_sd_pail", C(.350, .008, .120), 1.55, -.6); for (int k = 0; k < 5; k++) Sdstone(m, -.335 + .035 * k * Math.Cos(k * 2), .060 + .045 * k * Math.Sin(k * 1.7), .020 - .002 * k, k + 2);
        }
        // a shell as tall as a child, half open, with a pearl in it
        static void Trscallop(Sculpt m, double under)
        {
            Trfloor(m, .235, .056, under, 37, 9); double[] rose = C(.760, .330, .250), cream = C(.960, .800, .680), inside = C(.980, .860, .800); Posed(m, C(0, .134, -.100), Sculpt.Unit(C(0, 1, -.20)), Sculpt.Unit(C(0, .20, 1)), q => Sdscallop(q, .400, 11, 6, rose, cream)); Posed(m, C(0, .150, -.085), Sculpt.Unit(C(0, .05, 1)), Sculpt.Unit(C(0, -1, .05)), q => Sdscallop(q, .300, 11, 6, rose, cream));
            Orb(m, C(0, .198, .058), .062, .062, .062, t => Mix(C(.80, .76, .80), inside, t), 24, 16); for (int k = 0; k < 11; k++) { double a = k * .571 + .3, r = .190 + .016 * Sculpt.Dice(k, 3); Sdstone(m, Math.Cos(a) * r, Math.Sin(a) * r, .018 + .010 * Sculpt.Dice(k, 9), k + 11, .056); }
        }
    }
}
