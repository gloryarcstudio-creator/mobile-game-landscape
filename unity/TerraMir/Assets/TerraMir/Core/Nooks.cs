// Step U1022: the places where one sits down, as they look on a walk. The gazebo's roof was four green triangles with a picture of leaves on them, now it has rows of round shingles, cream boards on its
// ridges, a carved edge and struts, boards under it and a lantern on a cord; the rocking chair was a box with a board for a back, now its back has bars and a bent rail, with a pillow and a rug hung over it;
// the storyteller's bench has books with covers and pages, a sun carved on both sides of its arch, a woven rug with fringes and a lantern on a turned post. Core/Ornaments calls them and takes the page's
// boards away (`Goes`). In the models' own space, y up, z toward the front. What the player can paint anew keeps to the hue that Core/Dyes knows.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] SHINGLE = { .070, .250, .110 }, TRIM = { .890, .840, .750 }, SEAT = { .320, .140, .050 }, REDCLOTH = { .580, .075, .045 }, GILDING = { .810, .530, .130 }, LAGOON = { .040, .300, .310 }, PAPER = { .930, .880, .760 };

        // ---- the gazebo
        public const double EAVE = .4800, EAVE_Y = .6560, RISE = .3150, GAZEBO_LAMP = 1.35; const int COURSES = 7;
        // the roof so far up, 0 at its edge and 1 at its tip: how wide it is there and how high; it swings out a little at the edge
        static double Wide(double t) => EAVE * (1 - t); static double High(double t) => EAVE_Y + RISE * (.74 * t + .26 * t * t);
        static double[] Slope(int side, double s, double t, double lift)
        {
            double w = Wide(t), a = side * Math.PI / 2, co = Math.Cos(a), si = Math.Sin(a), rise = RISE * (.74 + .52 * t), l = Math.Sqrt(rise * rise + EAVE * EAVE), e = w + lift * rise / l; return C(co * e - si * s * w, High(t) + lift * EAVE / l, si * e + co * s * w);
        }
        static double[] Outward(int side, double t, double down = 0) { double a = side * Math.PI / 2, rise = RISE * (.74 + .52 * t); return C(Math.Cos(a) * rise, EAVE - down, Math.Sin(a) * rise); }

        internal static void GazeboTop(Sculpt m)
        {
            // boards under it, seen from the benches; the dark bed under the shingles
            for (int side = 0; side < 4; side++)
            {
                for (int k = 0; k < 6; k++) { double a = k / 6.0, b = (k + 1) / 6.0; var n = Outward(side, a); for (int i = 0; i < 3; i++) n[i] = -n[i]; double light = .84 + .30 * Sculpt.Dice(k, side); var c = C(.480, .300, .150); int f = m.Corner(Slope(side, -1, a, -.0120), n, c, light); m.Corner(Slope(side, 1, a, -.0120), n, c, light); m.Corner(Slope(side, -1, b, -.0120), n, c, light); m.Corner(Slope(side, 1, b, -.0120), n, c, light); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
                for (int k = 0; k < 4; k++) { double a = k / 4.0, b = (k + 1) / 4.0; var n = Outward(side, a); int f = m.Corner(Slope(side, -1, a, 0), n, SHINGLE, .55); m.Corner(Slope(side, 1, a, 0), n, SHINGLE, .55); m.Corner(Slope(side, -1, b, 0), n, SHINGLE, .55); m.Corner(Slope(side, 1, b, 0), n, SHINGLE, .55); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
                Courses(m, side);
            }
            // boards on the ridges, a knob at the end of each
            for (int k = 0; k < 4; k++)
            {
                double a = Math.PI / 4 + k * Math.PI / 2, co = Math.Cos(a) * Math.Sqrt(2), si = Math.Sin(a) * Math.Sqrt(2); var at = new List<double[]>(); at.Add(C(co * (EAVE + .0220), EAVE_Y + .0230, si * (EAVE + .0220))); for (int i = 0; i <= 5; i++) { double t = .97 * i / 5; at.Add(C(co * Wide(t), High(t) + .0100, si * Wide(t))); }
                m.Stick(at, Even(at.Count, .0135), TRIM, t => .86 + .12 * Math.Min(1, t), 7); Orb(m, C(at[0][0], at[0][1] + .0030, at[0][2]), .0215, .0215, .0215, y => Lit(TRIM, .82 + .16 * y), 10, 6);
            }
            // the carved edge, the struts
            for (int side = 0; side < 4; side++)
            {
                double a = side * Math.PI / 2, co = Math.Cos(a), si = Math.Sin(a); const double D = EAVE - .0140; const int TONGUES = 8; double[] At(double s, double y) => C(co * D - si * s * D, y, si * D + co * s * D);
                Plate(m, TONGUES * 6, 2, (s, t) => At(s * 2 - 1, EAVE_Y + .0060 - t * (.0340 + .0260 * Math.Abs(Math.Sin(Math.PI * TONGUES * s)))), (s, t) => .0045, (s, t, up) => Lit(TRIM, t > .9 ? .84 : 1.0));
                for (int k = 0; k < TONGUES; k++) { double s = (k + .5) / TONGUES * 2 - 1; var n = C(co, 0, si); var o = At(s, EAVE_Y - .0310); Disc(m, C(o[0] + co * .0044, o[1], o[2] + si * .0044), n, .0082, Lit(SHINGLE, 1.15)); }
                foreach (int e in new[] { -1, 1 }) { var at = new List<double[]>(); for (int k = 0; k <= 5; k++) { double w = Math.PI / 2 * k / 5, s = .3520 - .1150 * (1 - Math.Cos(w)), y = .5100 + .1130 * Math.Sin(w); at.Add(C(co * .3700 - si * e * s, y, si * .3700 + co * e * s)); } m.Stick(at, Even(6, .0095), TRIM, t => .94, 6); }
            }
            // its tip, turned and gilded
            Turn(m, new[,] { { .0420, .9500 }, { .0440, .9600 }, { .0260, .9720 }, { .0130, .9860 }, { .0120, 1.0000 }, { .0230, 1.0120 }, { .0230, 1.0170 }, { .0110, 1.0290 }, { .0110, 1.0340 }, { .0230, 1.0440 }, { .0290, 1.0620 }, { .0230, 1.0800 }, { .0100, 1.0930 }, { .0050, 1.1100 }, { 0, 1.1320 } }, 14, (k, w) => Lit(GILDING, .80 + .40 * Math.Max(0, Math.Cos(w - 1.05))));
            double hang = Gazebo.LAMP_Y + .0560 * GAZEBO_LAMP; m.Stick(new[] { C(0, hang - .0100, 0), C(0, .9200, 0) }, Even(2, .0032), C(.040, .038, .042), t => 1.3, 5); Ornaments.Put(m, WatchLamp, C(0, hang, 0), GAZEBO_LAMP, .4);
        }
        // rows of shingles with round ends, each row over the one below it
        static void Courses(Sculpt m, int side)
        {
            for (int row = 0; row < COURSES; row++)
            {
                double t0 = row / (double)COURSES, step = 1.0 / COURSES, top = Math.Min(.985, t0 + step * 1.12), low = t0 - step * .16; int n = Math.Max(1, (int)Math.Round(2 * Wide(t0) / .118)); var cut = new List<double>(); if (row % 2 == 0) for (int k = 0; k <= n; k++) cut.Add(-1 + 2.0 * k / n); else { cut.Add(-1); for (int k = 0; k < n; k++) cut.Add(-1 + (2.0 * k + 1) / n); cut.Add(1); }
                for (int k = 0; k + 1 < cut.Count; k++)
                {
                    double a = cut[k], b = cut[k + 1], w = b - a, own = .84 + .34 * Sculpt.Dice(k * 3 + row * 17, side + 4), gap = Math.Min(.03, w * .06); a += gap; b -= gap; w = b - a; var n0 = Outward(side, t0); var rim = new (double s, double t)[] { (b, low + step * .36), (b - w * .10, low + step * .15), (b - w * .30, low + step * .03), (a + w * .5, low), (a + w * .30, low + step * .03), (a + w * .10, low + step * .15), (a, low + step * .36) };
                    double Up(double t) => .0040 + .0090 * Math.Max(0, (top - t) / (top - low)); int o = m.Corner(Slope(side, (a + b) / 2, t0 + step * .30, Up(t0 + step * .30) + .0014), n0, SHINGLE, own * 1.04), f = m.Count; m.Corner(Slope(side, a, top, Up(top)), n0, SHINGLE, own * .74); m.Corner(Slope(side, b, top, Up(top)), n0, SHINGLE, own * .74); foreach (var (s, t) in rim) m.Corner(Slope(side, s, t, Up(t)), n0, SHINGLE, own * 1.16);
                    int all = 2 + rim.Length; for (int i = 0; i < all; i++) m.Face(o, f + i, f + (i + 1) % all);
                    var n1 = Outward(side, t0, EAVE * 1.7); int g = m.Count; foreach (var (s, t) in rim) { m.Corner(Slope(side, s, t, Up(t)), n1, SHINGLE, own * .80); m.Corner(Slope(side, s, t, 0), n1, SHINGLE, own * .50); } for (int i = 0; i + 1 < rim.Length; i++) { m.Face(g + i * 2, g + i * 2 + 1, g + i * 2 + 2); m.Face(g + i * 2 + 1, g + i * 2 + 3, g + i * 2 + 2); }
                }
            }
        }

        // ---- the rocking chair
        // a pillow lying at o, half so wide, high and deep, a cord round its seam
        static void Pillow(Sculpt m, double[] h, double[] c, double[] cord, Func<double, double, double[], double[]> paint = null)
        {
            const int N = 12; double[] P(double x, double z, int up) { double e = 1 - .10 * z * z, g = 1 - .10 * x * x; return C(h[0] * x * e, up * h[1] * Math.Pow(Math.Max(0, (1 - x * x * x * x) * (1 - z * z * z * z)), .42), h[2] * z * g); }
            foreach (int up in new[] { 1, -1 })
            {
                int from = m.Count, first = m.Tri.Count; for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++) { double x = Math.Sin(Math.PI / 2 * (2.0 * i / N - 1)), z = Math.Sin(Math.PI / 2 * (2.0 * j / N - 1)), r = Math.Max(Math.Abs(x), Math.Abs(z)); var own = Lit(c, 1.06 - .30 * r * r * r * r); m.Corner(P(x, z, up), C(x * .2, up, z * .2), paint == null ? own : paint(x, z, own)); }
                for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int e = from + i * (N + 1) + j; m.Face(e, e + 1, e + N + 1); m.Face(e + 1, e + N + 2, e + N + 1); } m.Light(from, first);
            }
            var at = new List<double[]>(); foreach (var (x0, z0, x1, z1) in new[] { (-1, -1, 1, -1), (1, -1, 1, 1), (1, 1, -1, 1), (-1, 1, -1, -1) }) for (int k = 0; k < 6; k++) at.Add(P(x0 + (x1 - x0) * k / 6.0, z0 + (z1 - z0) * k / 6.0, 1)); at.Add(at[0]); m.Stick(at, Even(at.Count, .0042), cord, t => 1, 5);
        }
        // where its back is, so far up it (0 at the seat, 1 at the rail) and so far across: it leans and is bent a little
        static double[] Lean(double x, double u, double ahead = 0) { double bow = .0220 * (1 - x * x / .0225) * Math.Sin(Math.PI / 2 * u); return C(x, .2560 + .3960 * u + ahead * .26, -.1390 - .0860 * u - bow + ahead * .96); }
        internal static void RockerBack(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) { var at = new double[6][]; for (int k = 0; k < 6; k++) at[k] = Lean(s * .1420, k / 5.0 * 1.04); m.Stick(at, new[] { .0125, .0110, .0130, .0110, .0125, .0100 }, SEAT, t => .92 + .14 * t, 8); var top = Lean(s * .1420, 1.075); Orb(m, top, .0165, .0165, .0165, y => Lit(SEAT, 1.0 + .2 * y), 10, 6); }
            for (int k = 0; k < 5; k++) { double x = -.0960 + .0480 * k; m.Stick(new[] { Lean(x, .10), Lean(x, .30), Lean(x, .52), Lean(x, .74), Lean(x, .90) }, new[] { .0055, .0068, .0088, .0068, .0055 }, SEAT, t => 1.02 + .16 * t, 6); }
            void Rail(double u0, double u1, double arch) { int from = m.Count; Plate(m, 14, 4, (s, t) => { double x = -.1420 + .2840 * s; return Lean(x, u0 + (u1 - u0) * t + arch * t * Math.Sin(Math.PI * s)); }, (s, t) => .0095, (s, t, up) => Lit(SEAT, .96 + .16 * t + .06 * Math.Sin(s * 23 + t * 5))); Planks.Board(m, from, C(1, 0, 0), C(0, 1, 0), Lean(0, (u0 + u1 + arch) / 2), u0 * 9); }
            Rail(.0550, .1150, 0); Rail(.8600, .9850, .0900);
            Ornaments.Put(m, q => Pillow(q, C(.1370, .0230, .1290), REDCLOTH, Lit(GILDING, .95)), C(0, .2830, .0080), 1);
            foreach (double x in new[] { -.050, .050 }) foreach (double z in new[] { -.042, .058 }) Orb(m, C(x, .3050, z), .0062, .0040, .0062, y => GILDING, 8, 4);
            // the pillow at its back: a sun on the cream of it
            Posed(m, Lean(0, .4700, .0350), C(0, .26, .96), C(0, -.96, .26), q =>
            {
                Pillow(q, C(.0980, .0250, .0820), GILDING, TRIM, (x, z, own) => { double r = Math.Max(Math.Abs(x), Math.Abs(z)); return r > .74 && r < .90 ? Lit(TRIM, .95) : own; }); Starlet(q, C(0, .0262, 0), C(0, 1, 0), .0360, TRIM);
            });
            // a rug hung over the rail
            const double X0 = .0300, X1 = .1180; double[] Over(double s, double t)
            {
                double x = X0 + (X1 - X0) * s, f = t < .46 ? t / .46 : t > .54 ? (1 - t) / .46 : 1; bool front = t < .5; double drop = front ? .52 : .34, u = 1.060 + .0060 * Math.Sin(s * 7) - (1 - f) * (1.0 - drop), over = Math.Sin(Math.PI * Math.Max(0, Math.Min(1, (t - .44) / .12)));
                return Lean(x, u + .012 * over, (t > .44 && t < .56 ? .0150 * Math.Cos(Math.PI * (t - .44) / .12) : front ? .0150 : -.0150) + .0022 * Math.Sin(s * 11 + t * 6));
            }
            for (int k = 0; k < 13; k++) { int at = k; Plate(m, 8, 3, (s, t) => Over(s, (at + t) / 13), (s, t) => .0030, (s, t, up) => Lit(at % 3 == 0 ? TRIM : at % 6 == 4 ? GILDING : LAGOON, .92 + .10 * Math.Sin(s * 11 + at * .5))); }
            for (int k = 0; k < 10; k++) foreach (double end in new[] { 0.0, 1 }) { var o = Over(k / 9.0, end); m.Stick(new[] { C(o[0], o[1] + .0020, o[2]), C(o[0] + .0020 * Math.Sin(k * 2.4), o[1] - .0190, o[2] + (end > 0 ? -.0010 : .0030)) }, new[] { .0022, .0034 }, TRIM, t => .95, 4); }
        }

        // ---- the storyteller's bench
        // a closed book lying at o, half so wide (across its back), high and deep, turned: its boards, its back, its pages
        static void Tome(Sculpt m, double[] o, double[] h, double turn, double[] c)
        {
            Posed(m, o, C(0, 1, 0), C(Math.Sin(turn), 0, Math.Cos(turn)), q =>
            {
                const double B = .0024; foreach (int s in new[] { -1, 1 }) Beam(q, C(0, s * (h[1] - B), 0), C(h[0], B, h[2]), c, 5, 1, .2); Beam(q, C(.0010, 0, 0), C(h[0] - .0050, h[1] - B * 1.6, h[2] - .0045), PAPER, 7, 5, .06);
                var back = new List<double[]>(); foreach (int s in new[] { -1, 1 }) back.Add(C(-h[0] + .0010, 0, s * h[2])); int from = q.Count; const int N = 8; for (int e = 0; e < 2; e++) for (int k = 0; k <= N; k++) { double w = Math.PI * k / N; q.Corner(C(-h[0] + .0010 - Math.Sin(w) * h[1] * .62, Math.Cos(w) * h[1], back[e][2]), C(-Math.Sin(w), Math.Cos(w), 0), c, .96 + .16 * Math.Cos(w)); }
                for (int k = 0; k < N; k++) { q.Face(from + k, from + k + 1, from + N + 1 + k); q.Face(from + k + 1, from + N + 2 + k, from + N + 1 + k); }
                foreach (double z in new[] { -.62, .62 }) { int g = q.Count; foreach (double d in new[] { -.0032, .0032 }) for (int k = 0; k <= N; k++) { double w = Math.PI * k / N; q.Corner(C(-h[0] + .0010 - Math.Sin(w) * (h[1] * .62 + .0009), Math.Cos(w) * (h[1] + .0009), z * h[2] + d), C(-Math.Sin(w), Math.Cos(w), 0), GILDING, 1.05); } for (int k = 0; k < N; k++) { q.Face(g + k, g + k + 1, g + N + 1 + k); q.Face(g + k + 1, g + N + 2 + k, g + N + 1 + k); } }
                Inlay(q, C(0, 1, 0), GILDING, 1, C(-.0140, h[1] + .0008, 0), C(0, h[1] + .0008, .0170), C(.0140, h[1] + .0008, 0), C(0, h[1] + .0008, -.0170));
            });
        }
        // an open one: its cover, the pages that rise to the fold, lines of print
        static void OpenBook(Sculpt m)
        {
            Beam(m, C(.1800, .2250, -.3000), C(.1020, .0030, .0740), REDCLOTH, 9, 1, .2);
            foreach (int s in new[] { -1, 1 }) Plate(m, 10, 6, (u, t) => C(.1800 + s * (.0010 + .0940 * u), .2320 + .0135 * Math.Sin(Math.PI * Math.Min(1, .12 + u * .95)) * (1 - .35 * u), -.3680 + .1360 * t), (u, t) => .0030, (u, t, up) => Lit(PAPER, 1 - .28 * Math.Exp(-u * 9)));
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 7; k++) { double z = -.3520 + .0165 * k, len = k == 6 ? .45 : 1; double Y(double u) => .2355 + .0135 * Math.Sin(Math.PI * Math.Min(1, .12 + u * .95)) * (1 - .35 * u); double[] At(double u, double d) => C(.1800 + s * (.0010 + .0940 * u), Y(u) + .0006, z + d); double a = s > 0 ? .18 : .86 - .68 * len, b = s > 0 ? .18 + .68 * len : .86; int f = m.Count; for (int i = 0; i <= 4; i++) { double u = a + (b - a) * i / 4; m.Corner(At(u, 0), C(0, 1, 0), C(.24, .15, .09)); m.Corner(At(u, .0052), C(0, 1, 0), C(.24, .15, .09)); } for (int i = 0; i < 4; i++) { m.Face(f + i * 2, f + i * 2 + 1, f + i * 2 + 2); m.Face(f + i * 2 + 1, f + i * 2 + 3, f + i * 2 + 2); } }
        }
        // the rug: a frame, a field and a border of diamonds, fringes at its ends
        static void StoryRug(Sculpt m)
        {
            const double Z = .1700; var up = C(0, 1, 0); void Mat(double x, double z, double y, double[] c, double light) { const int N = 8; int from = m.Count; for (int i = 0; i <= N; i++) for (int j = 0; j <= N; j++) m.Corner(C(x * (2.0 * i / N - 1), y, Z + z * (2.0 * j / N - 1)), up, c, light * (.95 + .10 * Sculpt.Dice(i, j + x))); for (int i = 0; i < N; i++) for (int j = 0; j < N; j++) { int e = from + i * (N + 1) + j; m.Face(e, e + 1, e + N + 1); m.Face(e + 1, e + N + 2, e + N + 1); } }
            void Gem(double x, double z, double w, double h, double y, double[] c) => Inlay(m, up, c, 1, C(x - w, y, Z + z), C(x, y, Z + z + h), C(x + w, y, Z + z), C(x, y, Z + z - h));
            Beam(m, C(0, .0050, Z), C(.4000, .0050, .2500), Lit(REDCLOTH, .80), 3, 1, .5); Mat(.3820, .2320, .0112, GILDING, .95); Mat(.3700, .2200, .0124, REDCLOTH, .92); Mat(.3020, .1520, .0136, TRIM, .90); Mat(.2920, .1420, .0148, REDCLOTH, .66);
            for (int k = -5; k <= 5; k++) foreach (int s in new[] { -1, 1 }) { Gem(k * .0600, s * .1860, .0200, .0200, .0138, k % 2 == 0 ? TRIM : LAGOON); if (Math.Abs(k) <= 2) Gem(s * .3360, k * .0600, .0200, .0200, .0138, k % 2 == 0 ? TRIM : LAGOON); }
            Gem(0, 0, .1900, .1160, .0162, GILDING); Gem(0, 0, .1700, .1030, .0174, LAGOON); Gem(0, 0, .0960, .0600, .0186, TRIM); Gem(0, 0, .0700, .0430, .0198, REDCLOTH); foreach (int s in new[] { -1, 1 }) { Gem(s * .2350, 0, .0320, .0420, .0162, GILDING); Gem(s * .2350, 0, .0200, .0270, .0174, LAGOON); foreach (int e in new[] { -1, 1 }) Gem(s * .2500, e * .1020, .0240, .0240, .0162, TRIM); }
            for (int k = 0; k < 19; k++) foreach (int s in new[] { -1, 1 }) { double z = Z - .2380 + .4760 * k / 18, w = .010 * (Sculpt.Dice(k, s) - .5); m.Stick(new[] { C(s * .3960, .0062, z), C(s * .4180, .0060, z + w), C(s * .4320, .0056, z + w * 1.8) }, new[] { .0036, .0034, .0052 }, TRIM, t => .95, 4); }
        }
        public const double STORY_LAMP = 1.55, STORY_X = .4200, STORY_Y = .6400, STORY_Z = -.3800;      // the bench's lantern: its size and where its flame is
        internal static void StoryBench(Sculpt m, bool open)      // open: with the open book on it, as the catalogue shows it; on the island whoever reads has it in their hands
        {
            StoryRug(m);
            // the arch: gilded rims, and the sun with a face to either side
            foreach (double z in new[] { -.3780, -.4320 }) { var at = new List<double[]>(); for (int k = 0; k <= 18; k++) { double w = Math.PI * k / 18; at.Add(C(Math.Cos(w) * .2190, .5240 + Math.Sin(w) * .2150, z)); } m.Stick(at, Even(at.Count, .0070), GILDING, t => 1, 6); }
            foreach (int s in new[] { 1, -1 }) Ornaments.Put(m, q => SunFace(q, C(0, 0, 0), C(0, 0, 1)), C(0, .5980, -.4050 + s * .0030), .5600, s > 0 ? 0 : Math.PI);      // it rises over the back
            Tome(m, C(-.2200, .2380, -.3000), C(.0520, .0170, .0700), .10, REDCLOTH); Tome(m, C(-.2240, .2690, -.2980), C(.0460, .0140, .0640), -.22, LAGOON); Tome(m, C(-.2170, .2940, -.3020), C(.0420, .0110, .0560), .34, Lit(GILDING, .92));
            if (open) OpenBook(m);
            // the lantern on its post
            double[] iron = C(.045, .043, .048); double top = STORY_Y + .0560 * STORY_LAMP, foot = top - HANGS * STORY_LAMP;
            Ornaments.Put(m, q => Turn(q, new[,] { { .0520, 0 }, { .0520, .0120 }, { .0430, .0200 }, { .0230, .0280 }, { .0170, .0520 }, { .0200, .0640 }, { .0150, .0760 }, { .0125, .2900 }, { .0185, .3000 }, { .0185, .3100 }, { .0125, .3200 }, { .0110, foot - .0400 }, { .0170, foot - .0240 }, { .0330, foot - .0060 }, { .0350, foot + .0010 }, { 0, foot + .0010 } }, 12, (k, w) => Lit(iron, k == 1 || k == 8 || k == 14 ? 2.6 : 1.4 + .5 * Math.Max(0, Math.Cos(w - 1.05)))), C(STORY_X, 0, STORY_Z), 1); Ornaments.Put(m, WatchLamp, C(STORY_X, top, STORY_Z), STORY_LAMP, .3);
        }
    }

    // the lanterns of the gazebos and the storytellers' benches, whose light falls on whoever sits there (Runtime/LamplightView)
    public static class Nooks
    {
        public static double Lit(double eve) => Math.Max(0, Math.Min(1, (eve - .45) / .15));
        // x, y, z and how strongly it burns (0..1): from the moment the page lights them, brighter as the evening comes on
        public static void Lamps(LandShape land, Decor decor, Folk folk, Func<int, bool> hidden, double eve, List<double[]> into)
        {
            into.Clear(); double on = Lit(eve); if (on <= 0 || land.ArtRevision < 455) return;
            foreach (int c in folk.CellsOf(Folk.T_GAZEBO)) if (!hidden(c)) { decor.Local(c, 0, Gazebo.LAMP_Y, 0, out double x, out double y, out double z); into.Add(new[] { x, y, z, on }); }
            foreach (int c in folk.CellsOf(Folk.T_STORY)) if (!hidden(c)) { decor.Local(c, Herds.STORY_X, Herds.STORY_Y, Herds.STORY_Z, out double x, out double y, out double z); into.Add(new[] { x, y, z, on }); }
            foreach (int c in folk.CellsOf(Folk.T_STAGE)) if (!hidden(c)) { decor.Local(c, 0, .260, -.040, out double x, out double y, out double z); into.Add(new[] { x, y, z, on }); }      // step U1028: the footlights
            foreach (int c in folk.CellsOf(Folk.T_JETTY)) if (!hidden(c)) { decor.Local(c, Bathhouse.PILE_X, Bathhouse.LAMP_Y, Bathhouse.PILE_Z, out double x, out double y, out double z); into.Add(new[] { x, y, z, on }); }      // step U1034: over the water, and before the window of the bath house
            foreach (int c in folk.CellsOf(Folk.T_BANYA)) if (!hidden(c)) { decor.Local(c, Bathhouse.PANE_X, Bathhouse.PANE_Y, Bathhouse.PANE_Z + .1200, out double x, out double y, out double z); into.Add(new[] { x, y, z, on * .7 }); }
            foreach (int c in folk.CellsOf(Folk.T_WATERWHEEL)) if (!hidden(c)) { decor.Local(c, Farmyard.PANE_X, Farmyard.PANE_Y, Farmyard.PANE_Z + .1000, out double x, out double y, out double z); into.Add(new[] { x, y, z, on * .55 }); }      // step U1037: the mill
            foreach (int c in folk.CellsOf(Folk.T_TELESCOPE)) if (!hidden(c)) { decor.Local(c, Toolyard.LAMP_X, Toolyard.LAMP_Y, Toolyard.LAMP_Z, out double x, out double y, out double z); into.Add(new[] { x, y, z, on * .6 }); }      // step U1033: whoever looks at the stars has a small one
            foreach (int c in folk.CellsOf(Folk.T_GREENHOUSE)) if (!hidden(c)) foreach (int s in new[] { -1, 1 }) { decor.Local(c, s * Herds.LANTERN_X, Herds.LANTERN_Y, 0, out double x, out double y, out double z); into.Add(new[] { x, y, z, on }); }      // step U1029: the lanterns under its ridge
        }
        // step U1030: the fire in the oven's mouth and the coals of the forge, as strong as they are hot
        public static void Hearths(LandShape land, Decor decor, Folk folk, Func<int, bool> hidden, double eve, Func<int, double> oven, Func<int, double> forge, List<double[]> into)
        {
            double on = Lit(eve); if (on <= 0 || land.ArtRevision < 455) return; void One(int c, double heat, double lx, double ly, double lz) { if (heat <= .05 || hidden(c)) return; decor.Local(c, lx, ly, lz, out double x, out double y, out double z); into.Add(new[] { x, y, z, on * Math.Min(1, heat) }); }
            foreach (int c in folk.CellsOf(Folk.T_OVEN)) One(c, oven(c), 0, .300, .340); foreach (int c in folk.CellsOf(Folk.T_ANVIL)) One(c, forge(c), Herds.FORGE_X - .060, .340, Herds.FORGE_Z);
        }
        // step U1028: the candles before the stage, in its own space; their flames are drawn by Runtime/StageView
        public const int FOOTLIGHTS = 4; public const double FOOT_Y = .1320, FOOT_Z = -.0480; public static double FootX(int k) => -.3300 + .2200 * k;
        // the glass of such a lantern when it is lit, over the painted one, round its own middle: corners, their light and the faces
        public static void Glass(double size, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); const int N = 8; double[,] rim = { { .0125, -.0242 }, { .0208, -.0204 }, { .0213, .0084 }, { .0116, .0242 } }; for (int k = 0; k < 4; k++) for (int s = 0; s < N; s++) { double a = 2 * Math.PI * s / N; m.Corner(new[] { Math.Sin(a) * rim[k, 0] * size, rim[k, 1] * size, Math.Cos(a) * rim[k, 0] * size }, new[] { Math.Sin(a), 0, Math.Cos(a) }, new double[] { 1, 1, 1 }); }
            for (int k = 0; k < 3; k++) for (int s = 0; s < N; s++) { int a = k * N + s, b = k * N + (s + 1) % N; m.Face(a, b, b + N); m.Face(a, b + N, a + N); }
        }
    }
}
