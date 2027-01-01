// Step U1249: the painted figures of the storytellers' court (Core/Fablelife): each is sawn out of a board, has a dark contour and its colours on both sides, and a stick under it by which the teller moves it over the screen on the
// stage. Shapes are told in hundredths of a figure's height, x to the right and y up from the edge of the screen; a point told twice is a corner, all others are rounded.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double CUTSIZE = .00122, CUTDEEP = .0062;      // one hundredth; half of the board's thickness
        static double[] CutInk() => C(.085, .045, .030); static double[] CutWood() => C(.620, .400, .190);

        // a closed outline: rounded through its points, three steps between two of them
        static List<double[]> Outlined(double[] shape, int steps)
        {
            int n = shape.Length / 2; var q = new List<double[]>(); double[] P(int k) { k = (k % n + n) % n; return C(shape[k * 2], shape[k * 2 + 1], 0); }
            for (int k = 0; k < n; k++)
            {
                var a = P(k - 1); var b = P(k); var c = P(k + 1); var d = P(k + 2); if (Math.Abs(b[0] - c[0]) + Math.Abs(b[1] - c[1]) < 1e-6) continue;      // the second of two at one place: a corner
                for (int s = 0; s < steps; s++) { double t = (double)s / steps, t2 = t * t, t3 = t2 * t; double At(int i) => .5 * (2 * b[i] + (c[i] - a[i]) * t + (2 * a[i] - 5 * b[i] + 4 * c[i] - d[i]) * t2 + (3 * b[i] - a[i] - 3 * c[i] + d[i]) * t3); q.Add(C(At(0), At(1), 0)); }
            }
            double area = 0; for (int k = 0; k < q.Count; k++) { var a = q[k]; var b = q[(k + 1) % q.Count]; area += a[0] * b[1] - b[0] * a[1]; } if (area < 0) q.Reverse(); return q;      // against the clock
        }
        // the same, drawn in by so much all round
        static List<double[]> Inset(List<double[]> q, double by)
        {
            int n = q.Count; var r = new List<double[]>(); for (int k = 0; k < n; k++) { var a = q[(k + n - 1) % n]; var b = q[k]; var c = q[(k + 1) % n]; double ux = b[0] - a[0], uy = b[1] - a[1], vx = c[0] - b[0], vy = c[1] - b[1], u = Math.Max(1e-9, Math.Sqrt(ux * ux + uy * uy)), v = Math.Max(1e-9, Math.Sqrt(vx * vx + vy * vy)), nx = -uy / u - vy / v, ny = ux / u + vx / v, d = Math.Max(.28, (nx * nx + ny * ny) / 2); r.Add(C(b[0] + nx / d * by, b[1] + ny / d * by, 0)); } return r;      // further in at a sharp corner, so that both its sides keep their distance
        }
        // three corners at a time are cut off the outline
        static List<int> Eared(List<double[]> q)
        {
            var left = new List<int>(); for (int k = 0; k < q.Count; k++) left.Add(k); var tri = new List<int>(); double Side(double[] a, double[] b, double[] c) => (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]);
            while (left.Count > 2)
            {
                int n = left.Count, best = -1; double most = -1e9; for (int k = 0; k < n; k++)
                {
                    var a = q[left[(k + n - 1) % n]]; var b = q[left[k]]; var c = q[left[(k + 1) % n]]; double s = Side(a, b, c); if (s < -1e-9) continue; bool clear = true; for (int e = 0; e < n && clear; e++) { if (e == k || e == (k + n - 1) % n || e == (k + 1) % n) continue; var p = q[left[e]]; if (Side(a, b, p) > 1e-9 && Side(b, c, p) > 1e-9 && Side(c, a, p) > 1e-9) clear = false; } if (!clear) continue;
                    double far = Math.Sqrt((c[0] - a[0]) * (c[0] - a[0]) + (c[1] - a[1]) * (c[1] - a[1])), good = -far; if (good > most) { most = good; best = k; }      // the shortest cut first: no long splinters
                }
                if (best < 0) { double least = 1e9; for (int k = 0; k < n; k++) { double s = Math.Abs(Side(q[left[(k + n - 1) % n]], q[left[k]], q[left[(k + 1) % n]])); if (s < least) { least = s; best = k; } } } tri.Add(left[(best + n - 1) % n]); tri.Add(left[best]); tri.Add(left[(best + 1) % n]); left.RemoveAt(best);
            }
            return tri;
        }

        // one figure: the board, then one coat of paint over the other
        sealed class Fret
        {
            readonly Sculpt m; readonly double s, dx, dy; readonly int[] coats; const double COAT = .00018; double Over => CUTDEEP + COAT * ++coats[0];      // every coat lies over all that were laid before
            public Fret More() => new Fret(m, coats);      // another board on the same stick, before the others
            public Fret(Sculpt m, int[] coats = null, double size = 1, double x = 0, double y = 0) { this.m = m; this.coats = coats ?? new int[1]; s = CUTSIZE * size; dx = x * CUTSIZE; dy = y * CUTSIZE; }
            double[] At(double[] p, double z) => C(dx + p[0] * s, dy + p[1] * s, z);
            void Flat(List<double[]> q, double z, double[] c) { var t = Eared(q); foreach (int e in new[] { 1, -1 }) { int from = m.Count; foreach (var p in q) m.Corner(At(p, z * e), C(0, 0, e), c, 1); for (int k = 0; k < t.Count; k += 3) if (e > 0) m.Face(from + t[k], from + t[k + 1], from + t[k + 2]); else m.Face(from + t[k], from + t[k + 2], from + t[k + 1]); } }
            // the board itself with its edge, a dark contour so wide and the ground colour
            public Fret Sawn(double[] c, double ink, params double[] shape)
            {
                var q = Outlined(shape, 3); int n = q.Count, from = m.Count; var rim = Inset(q, .9); for (int k = 0; k < n; k++) { var a = q[(k + n - 1) % n]; var b = q[(k + 1) % n]; double x = b[1] - a[1], y = a[0] - b[0], l = Math.Max(1e-9, Math.Sqrt(x * x + y * y)); var nor = C(x / l, y / l, 0); foreach (int e in new[] { -1, 1 }) m.Corner(At(q[k], e * CUTDEEP * .72), nor, CutWood(), e > 0 ? 1.1 : .95); }
                for (int k = 0; k < n; k++) { int a = from + k * 2, b = from + (k + 1) % n * 2; m.Face(a, b, a + 1); m.Face(b, b + 1, a + 1); }
                double over = Over; foreach (int e in new[] { -1, 1 }) { int at = m.Count; for (int k = 0; k < n; k++) { m.Corner(At(q[k], e * CUTDEEP * .72), C(0, 0, e), CutWood(), 1.1); m.Corner(At(rim[k], e * over), C(0, 0, e), CutInk(), 1); } for (int k = 0; k < n; k++) { int a = at + k * 2, b = at + (k + 1) % n * 2; if (e > 0) { m.Face(a, b, a + 1); m.Face(b, b + 1, a + 1); } else { m.Face(a, a + 1, b); m.Face(b, a + 1, b + 1); } } }
                Flat(rim, over, CutInk()); Flat(Inset(q, .9 + ink), Over, c); return this;
            }
            public Fret Coat(double[] c, params double[] shape) { Flat(Outlined(shape, 3), Over, c); return this; }
            public Fret Oval(double[] c, double x, double y, double rx, double ry, double turn = 0, int n = 16) { var q = new List<double[]>(); for (int k = 0; k < n; k++) { double a = 2 * Math.PI * k / n, u = rx * Math.Cos(a), v = ry * Math.Sin(a), cs = Math.Cos(turn), sn = Math.Sin(turn); q.Add(C(x + u * cs - v * sn, y + u * sn + v * cs, 0)); } Flat(q, Over, c); return this; }
            // a stroke of the brush, thinner at its ends
            public Fret Stroke(double[] c, double wide, params double[] way)
            {
                int n = way.Length / 2; var mid = new List<double[]>(); const int S = 4; double[] P(int k) { k = Math.Max(0, Math.Min(n - 1, k)); return C(way[k * 2], way[k * 2 + 1], 0); } for (int k = 0; k + 1 < n; k++) { var a = P(k - 1); var b = P(k); var d = P(k + 1); var e = P(k + 2); for (int q = 0; q < S || k + 2 == n && q == S; q++) { double t = (double)q / S, t2 = t * t, t3 = t2 * t; double At(int i) => .5 * (2 * b[i] + (d[i] - a[i]) * t + (2 * a[i] - 5 * b[i] + 4 * d[i] - e[i]) * t2 + (3 * b[i] - a[i] - 3 * d[i] + e[i]) * t3); mid.Add(C(At(0), At(1), 0)); } }
                double over = Over; int l = mid.Count; foreach (int e in new[] { 1, -1 }) { int from = m.Count; for (int k = 0; k < l; k++) { var a = mid[Math.Max(0, k - 1)]; var b = mid[Math.Min(l - 1, k + 1)]; double x = b[0] - a[0], y = b[1] - a[1], r = Math.Max(1e-9, Math.Sqrt(x * x + y * y)), w = wide / 2 * (.45 + .55 * Math.Sin(Math.PI * (k + .5) / l)); foreach (int f in new[] { -1, 1 }) m.Corner(At(C(mid[k][0] - y / r * w * f, mid[k][1] + x / r * w * f, 0), e * over), C(0, 0, e), c, 1); } for (int k = 0; k + 1 < l; k++) { int a = from + k * 2; if (e > 0) { m.Face(a, a + 2, a + 1); m.Face(a + 2, a + 3, a + 1); } else { m.Face(a, a + 1, a + 2); m.Face(a + 2, a + 1, a + 3); } } } return this;
            }
            public Fret Eye(double x, double y, double r = 3.4, double to = .9) { Oval(C(.930, .900, .800), x, y, r * 1.25, r * 1.35, 0, 12); Oval(CutInk(), x + to, y - .2, r * .78, r * .92, 0, 10); return Oval(C(.950, .950, .900), x + to + r * .25, y + r * .32, r * .26, r * .26, 0, 6); }
            public Fret Cheek(double x, double y, double r = 4) => Oval(C(.860, .300, .200), x, y, r, r * .8, 0, 12);
            public void Stick() { m.Stick(new[] { C(dx, dy - .118, 0), C(dx, dy + .030, 0) }, new[] { .0046, .0040 }, CutWood(), t => .9 + .2 * t, 7); }
        }

        public const int CUTS = 24; public const int CUT_WHALE = 0, CUT_GULL = 1, CUT_FOX = 2, CUT_GREYFOX = 3, CUT_BOAT = 4, CUT_FIRE = 5, CUT_MOON = 6, CUT_CAT = 7, CUT_HARE = 8, CUT_TURTLE = 9, CUT_BEAR = 10, CUT_OWL = 11, CUT_CRAB = 12, CUT_MOUNTAIN = 13, CUT_HONEY = 14, CUT_WAVE = 15, CUT_STAR = 16, CUT_LANTERN = 17, CUT_GIRL = 18, CUT_GRANDDAD = 19, CUT_GOLDFISH = 20, CUT_CLOUD = 21, CUT_HOUSE = 22, CUT_TREE = 23;
        public static string Cutname(int kind) => "own_wc_" + kind;

        static double[] CutCream() => C(.900, .820, .620); static double[] CutWhite() => C(.900, .890, .840); static double[] CutRust() => C(.800, .250, .035); static double[] CutTeal() => C(.040, .340, .360); static double[] CutGold() => C(.880, .540, .070); static double[] CutRed() => C(.700, .085, .045); static double[] CutBrown() => C(.360, .165, .060);

        // for the list of the fables: the figure alone
        public static bool Cutface(int kind, List<double> p, List<double> n, List<double> c, List<int> t) { Woodcut(new Sculpt(p, n, c, t), kind, false); return p.Count > 0; }
        public static void Woodcut(Sculpt m, int kind, bool held = true)
        {
            var f = new Fret(m); if (held) f.Stick(); switch (kind)
            {
                case CUT_WHALE:
                    f.Sawn(C(.070, .250, .480), 1.4, 64, 34, 58, 54, 36, 68, 4, 70, -26, 58, -44, 46, -54, 52, -60, 70, -76, 80, -76, 80, -66, 60, -84, 54, -84, 54, -64, 42, -50, 26, -28, 12, 8, 4, 42, 8, 60, 20);
                    f.Coat(C(.780, .840, .800), 62, 30, 42, 26, 14, 24, -14, 26, -34, 24, -24, 14, 8, 7, 41, 11, 57, 20); for (int k = 0; k < 5; k++) f.Stroke(C(.480, .600, .640), 1.6, 50 - k * 15, 23 - k * .4, 46 - k * 15, 15 - k * 1.2 + (k > 3 ? 3 : 0)); f.Eye(42, 40, 4.2).Cheek(50, 32, 4).Stroke(CutInk(), 1.8, 61, 31, 52, 27, 46, 31); f.Coat(C(.050, .180, .380), 8, 30, -4, 22, -16, 6, -2, 10, 14, 24); for (int k = 0; k < 3; k++) f.Stroke(C(.320, .560, .760), 2.2, -18 + k * 15, 50 + k * 4, -11 + k * 15, 56 + k * 3, -4 + k * 15, 53 + k * 3.4); break;
                case CUT_GULL:
                    f.Sawn(CutWhite(), 1.3, 46, 48, 38, 56, 28, 56, 20, 48, 6, 50, -6, 66, -24, 84, -44, 92, -44, 92, -32, 72, -28, 56, -24, 46, -46, 42, -46, 42, -40, 30, -22, 30, -4, 24, 16, 28, 28, 38); f.Coat(C(.400, .470, .540), 6, 50, -6, 64, -24, 81, -38, 87, -28, 70, -23, 54, -10, 46); f.Coat(CutInk(), -32, 82, -44, 91, -44, 91, -38, 80); f.Coat(CutGold(), 37, 51, 52, 46, 52, 46, 37, 43); f.Eye(31, 49, 2.9); f.Stroke(CutGold(), 2.4, -6, 25, -10, 14, -4, 12); f.Stroke(CutGold(), 2.4, 4, 25, 2, 14, 9, 12); break;
                case CUT_FOX: case CUT_GREYFOX:
                    {
                        var coat = kind == CUT_FOX ? CutRust() : C(.330, .330, .330); var dark = kind == CUT_FOX ? C(.300, .070, .020) : C(.120, .120, .130);
                        f.Sawn(coat, 1.3, 56, 58, 56, 58, 44, 68, 36, 76, 35, 94, 35, 94, 25, 82, 17, 94, 17, 94, 13, 76, 6, 64, -8, 58, -24, 54, -36, 64, -44, 82, -60, 94, -60, 94, -66, 70, -60, 48, -44, 36, -34, 32, -36, 16, -37, 2, -37, 2, -24, 2, -24, 2, -20, 18, -4, 26, 10, 24, 12, 2, 12, 2, 25, 2, 25, 2, 27, 26, 34, 42, 44, 50);
                        f.Coat(CutCream(), 52, 58, 40, 58, 32, 50, 24, 40, 22, 26, 27, 30, 34, 43, 44, 52); f.Coat(CutCream(), -48, 82, -60, 91, -60, 91, -63, 72, -58, 64, -52, 74); f.Coat(dark, -36, 12, -36, 3, -36, 3, -25, 3, -25, 3, -23, 13); f.Coat(dark, 13, 13, 13, 3, 13, 3, 24, 3, 24, 3, 25, 13); f.Coat(dark, 34, 79, 34, 90, 34, 90, 28, 82); f.Coat(dark, 18, 79, 18, 90, 18, 90, 23, 82); f.Eye(35, 65, 3.1).Oval(CutInk(), 54.5, 58.5, 3, 2.4); f.Stroke(C(.960, .620, .260), 2, -14, 50, -8, 46, -2, 49).Stroke(C(.960, .620, .260), 2, -24, 46, -18, 42, -12, 44); break;
                    }
                case CUT_BOAT:
                    f.Sawn(CutRed(), 1.3, 66, 34, 66, 34, 50, 10, 30, 2, -26, 2, -46, 10, -62, 34, -62, 34, -12, 30, -6, 32, -6, 84, -6, 84, -2, 90, 2, 84, 2, 84, 2, 32); f.Coat(C(.620, .420, .200), 60, 33, 60, 33, 46, 24, -42, 24, -57, 33, -57, 33, -12, 29, 2, 29); f.Coat(C(.600, .380, .160), -5, 30, -5, 30, -5, 84, -5, 84, 1, 84, 1, 84, 1, 30, 1, 30); f.Stroke(CutGold(), 2.6, -46, 16, -20, 11, 20, 11, 50, 16);
                    f.More().Sawn(CutCream(), 1.2, 4, 40, 4, 40, 4, 88, 4, 88, 26, 76, 44, 52, 50, 40, 50, 40).Coat(CutRed(), 6, 52, 6, 52, 6, 62, 6, 62, 36, 60, 42, 52, 42, 52).Coat(CutRed(), 6, 72, 6, 72, 6, 82, 6, 82, 20, 76, 25, 72, 25, 72); f.More().Sawn(CutGold(), 1.1, -8, 48, -8, 48, -8, 80, -8, 80, -24, 62, -32, 48, -32, 48); break;
                case CUT_FIRE: f.Sawn(C(.850, .200, .020), 1.2, 0, 72, 0, 72, 6, 54, 18, 44, 22, 26, 14, 10, 0, 6, -14, 10, -22, 26, -16, 42, -8, 50, -6, 58).Coat(C(.960, .480, .040), 1, 54, 4, 42, 13, 34, 15, 22, 8, 11, -8, 11, -15, 22, -10, 34, -4, 40).Coat(C(1.000, .840, .300), 0, 36, 7, 26, 7, 16, 0, 11, -7, 16, -6, 26); foreach (int e in new[] { -1, 1 }) f.More().Sawn(CutBrown(), 1, e * -26, 2, e * -24, 10, e * 24, 18, e * 27, 10, e * 24, 5); break;
                case CUT_MOON: f.Sawn(C(.920, .720, .280), 1.4, 14, 96, 14, 96, -14, 90, -34, 68, -36, 42, -20, 16, 12, 4, 12, 4, 34, 8, 34, 8, 14, 20, 4, 42, 6, 66); f.Coat(C(1.000, .880, .560), 4, 88, -16, 80, -29, 62, -30, 44, -18, 24, -2, 14, -10, 34, -8, 62); f.Eye(-8, 60, 3.2, 1.2).Cheek(-10, 46, 4.2).Stroke(CutInk(), 1.8, -2, 42, -6, 37, -12, 37); break;
                case CUT_CAT:
                    f.Sawn(C(.130, .130, .150), 1.2, -18, 2, -18, 2, -28, 20, -26, 42, -14, 56, -18, 70, -20, 92, -20, 92, -6, 82, 8, 82, 20, 92, 20, 92, 20, 70, 14, 56, 20, 36, 20, 2, 20, 2); f.More().Sawn(C(.130, .130, .150), 1.2, -22, 2, -22, 2, -44, 6, -52, 22, -46, 42, -36, 46, -34, 38, -42, 32, -40, 18, -30, 14, -20, 14);
                    f.Coat(CutWhite(), -8, 46, 10, 46, 14, 28, 10, 14, -6, 14, -10, 28); f.Coat(CutWhite(), -16, 10, -16, 3, -16, 3, 0, 3, 0, 3, 0, 9); f.Coat(CutWhite(), 3, 9, 3, 3, 3, 3, 18, 3, 18, 3, 18, 10); f.Coat(CutWhite(), 0, 66, 9, 60, 5, 55, 0, 55, -5, 55, -9, 60); f.Coat(C(.800, .360, .320), -17, 76, -18, 86, -18, 86, -10, 80); f.Coat(C(.800, .360, .320), 17, 76, 18, 86, 18, 86, 10, 80); foreach (int e in new[] { -1, 1 }) { f.Oval(C(.480, .700, .150), e * 8.5, 69, 4.6, 5); f.Oval(CutInk(), e * 8.5, 69, 1.8, 4.2); f.Stroke(CutWhite(), 1, e * 8, 60, e * 24, 63); f.Stroke(CutWhite(), 1, e * 8, 58, e * 24, 56); } f.Oval(C(.820, .360, .320), 0, 63.5, 2.6, 2); f.Stroke(CutRed(), 3.4, -13, 53, 0, 49.5, 13, 53).Oval(CutGold(), 0, 47.5, 3.2, 3.2); break;
                case CUT_HARE:
                    f.Sawn(C(.560, .470, .370), 1.2, -18, 2, -18, 2, -26, 16, -24, 34, -14, 46, -16, 58, -12, 68, -22, 88, -20, 104, -12, 104, -4, 88, -2, 74, 2, 74, 6, 90, 14, 106, 22, 104, 22, 88, 12, 68, 16, 58, 14, 46, 22, 32, 22, 14, 18, 2, 18, 2); f.More().Sawn(CutWhite(), 1, -24, 12, -32, 8, -38, 16, -32, 24, -24, 22); f.Coat(CutCream(), -8, 44, 8, 44, 14, 28, 8, 10, -8, 10, -14, 28); f.Coat(C(.820, .480, .400), -16, 84, -18, 99, -13, 99, -8, 86, -8, 76); f.Coat(C(.820, .480, .400), 9, 86, 15, 100, 18, 98, 17, 86, 10, 76);
                    f.Eye(-6.5, 62, 2.9, .4).Eye(6.5, 62, 2.9, .4).Oval(C(.700, .260, .220), 0, 55.5, 2.4, 1.8).Cheek(-11, 54, 3).Cheek(11, 54, 3); f.Coat(CutWhite(), -2.6, 52, -2.6, 52, 2.6, 52, 2.6, 52, 2, 47.5, -2, 47.5); foreach (int e in new[] { -1, 1 }) f.Coat(C(.480, .390, .300), e * 20, 34, e * 12, 36, e * 2, 30, e * 4, 25, e * 14, 27); f.Coat(C(.480, .390, .300), -20, 9, -17, 3, -3, 3, -3, 9).Coat(C(.480, .390, .300), 3, 9, 3, 3, 17, 3, 20, 9); break;
                case CUT_TURTLE:
                    f.Sawn(C(.300, .420, .120), 1.3, 40, 30, 48, 46, 60, 52, 70, 46, 70, 34, 58, 28, 46, 14, 38, 2, 38, 2, 22, 2, 22, 2, 20, 10, -18, 10, -20, 2, -20, 2, -36, 2, -36, 2, -38, 14, -54, 12, -54, 12, -42, 24); f.More().Sawn(C(.560, .300, .090), 1.4, 44, 18, 44, 18, 40, 40, 22, 58, 0, 64, -22, 58, -38, 40, -42, 18, -42, 18, 0, 12);
                    { var g = f.More(); g.Coat(C(.820, .560, .190), 0, 56, 12, 48, 12, 34, 0, 26, -12, 34, -12, 48); foreach (int e in new[] { -1, 1 }) { g.Coat(C(.820, .560, .190), e * 16, 48, e * 24, 50, e * 34, 38, e * 28, 28, e * 16, 32); g.Coat(C(.740, .460, .130), e * 6, 24, e * 20, 26, e * 30, 23, e * 24, 18, e * 6, 18); } } f.Eye(60, 43, 2.8).Stroke(CutInk(), 1.6, 70, 37, 64, 34, 60, 36); break;
                case CUT_BEAR:
                    f.Sawn(CutBrown(), 1.4, -24, 2, -24, 2, -28, 20, -34, 36, -28, 54, -18, 62, -24, 72, -34, 78, -34, 90, -24, 96, -16, 90, 0, 96, 16, 90, 24, 96, 34, 90, 34, 78, 24, 72, 18, 62, 28, 54, 34, 36, 28, 20, 24, 2, 24, 2, 4, 2, 4, 2, 0, 10, -4, 2, -4, 2); f.Coat(C(.620, .360, .150), 0, 52, 15, 44, 17, 26, 8, 14, -8, 14, -17, 26, -15, 44); f.Oval(C(.720, .480, .250), 0, 70, 11, 8.5).Oval(CutInk(), 0, 74, 4.4, 3).Stroke(CutInk(), 1.6, -5, 67, 0, 65, 5, 67); foreach (int e in new[] { -1, 1 }) { f.Oval(C(.620, .360, .150), e * 27, 85, 4.4, 4.6); f.Eye(e * 10, 82, 2.8, 0); f.Coat(C(.240, .100, .035), e * 31, 40, e * 24, 46, e * 15, 36, e * 20, 30, e * 30, 30); f.Oval(C(.240, .100, .035), e * 14, 6.5, 8, 4); } f.Stroke(CutRed(), 4, -17, 60, 0, 55, 17, 60); break;
                case CUT_OWL:
                    f.Sawn(C(.420, .270, .140), 1.3, 0, 84, 14, 86, 26, 98, 26, 98, 28, 76, 30, 50, 24, 24, 12, 8, -12, 8, -24, 24, -30, 50, -28, 76, -26, 98, -26, 98, -14, 86); f.Coat(C(.820, .680, .440), 0, 54, 14, 48, 16, 28, 8, 14, -8, 14, -16, 28, -14, 48); for (int r = 0; r < 3; r++) for (int k = -1; k <= 1; k++) { double x = k * 8 + (r % 2) * 4 - 2, y = 42 - r * 10; f.Stroke(C(.460, .260, .110), 1.7, x - 3, y + 2, x, y - 2, x + 3, y + 2); } foreach (int e in new[] { -1, 1 }) { f.Oval(C(.900, .780, .520), e * 11.5, 70, 11.5, 12); f.Oval(CutGold(), e * 11, 70, 7, 7.4); f.Oval(CutInk(), e * 10.5, 70, 4, 4.4); f.Oval(CutWhite(), e * 10.5 + 1.4, 72, 1.3, 1.3, 0, 6); f.Coat(C(.260, .150, .070), e * 28, 58, e * 20, 50, e * 17, 26, e * 22, 22, e * 28, 40); f.Stroke(CutGold(), 2.6, e * 8, 10, e * 8, 3); } f.Coat(CutGold(), 0, 58, 0, 58, 4, 67, -4, 67); break;
                case CUT_CRAB:
                    f.Sawn(C(.820, .190, .060), 1.3, 0, 46, 18, 44, 30, 34, 30, 22, 18, 12, -18, 12, -30, 22, -30, 34, -18, 44); foreach (int e in new[] { -1, 1 }) { f.More().Sawn(C(.820, .190, .060), 1.1, e * 26, 34, e * 40, 42, e * 42, 54, e * 34, 66, e * 38, 78, e * 46, 82, e * 46, 82, e * 44, 70, e * 54, 78, e * 54, 78, e * 58, 62, e * 52, 44, e * 42, 32, e * 28, 26); for (int k = 0; k < 3; k++) f.More().Sawn(C(.680, .130, .040), .8, e * (22 - k * 7), 16, e * (38 - k * 9), 16 - k * 2, e * (44 - k * 10), 2 - k, e * (38 - k * 10), 2 - k, e * (33 - k * 9), 10 - k * 2, e * (18 - k * 7), 9); f.More().Sawn(C(.820, .190, .060), .7, e * 6, 42, e * 7, 56, e * 12, 56, e * 12, 42); } { var g = f.More(); foreach (int e in new[] { -1, 1 }) g.Eye(e * 9.5, 58, 3.8, 0); g.Coat(C(.960, .480, .240), -18, 38, 0, 42, 18, 38, 20, 32, 0, 35, -20, 32); g.Stroke(CutInk(), 1.9, -8, 24, 0, 20, 8, 24).Cheek(-16, 25, 3.6).Cheek(16, 25, 3.6); } break;
                case CUT_MOUNTAIN:
                    f.Sawn(C(.230, .330, .330), 1.3, 72, 0, 72, 0, 54, 26, 40, 46, 26, 58, 14, 84, 2, 100, 2, 100, -14, 82, -24, 56, -36, 62, -48, 40, -62, 20, -74, 0, -74, 0); f.Coat(C(.130, .360, .090), 68, 2, 68, 2, 48, 26, 24, 30, 0, 24, -24, 32, -48, 26, -68, 2, -68, 2); f.Coat(CutWhite(), 2, 96, 2, 96, 12, 82, 8, 74, 2, 80, -5, 72, -12, 80); foreach (int k in new[] { -46, -28, 20, 42 }) f.Coat(C(.060, .220, .070), k, 30, k, 30, k + 8, 8, k + 8, 8, k - 8, 8, k - 8, 8); f.Stroke(C(.360, .470, .470), 2, 12, 66, 20, 50, 26, 40).Stroke(C(.360, .470, .470), 2, -12, 64, -18, 50, -16, 40); break;
                case CUT_HONEY: f.Sawn(C(.560, .300, .120), 1.2, -18, 2, -18, 2, -24, 20, -20, 38, -14, 44, -14, 52, 14, 52, 14, 44, 20, 38, 24, 20, 18, 2, 18, 2).Coat(C(.940, .600, .060), -15, 50, -15, 50, 15, 50, 15, 50, 16, 40, 10, 30, 6, 40, 0, 34, -6, 42, -12, 34, -16, 40).Coat(CutCream(), -13, 26, 13, 26, 13, 12, -13, 12).Oval(CutGold(), 0, 19, 5, 4).Stroke(CutInk(), 1.3, -2, 23, -2, 15).Stroke(CutInk(), 1.3, 2, 23, 2, 15); break;
                case CUT_WAVE: f.Sawn(CutTeal(), 1.3, 74, -4, 74, -4, 74, 14, 62, 24, 50, 18, 38, 26, 26, 34, 12, 30, 4, 20, -8, 24, -20, 34, -34, 30, -42, 20, -54, 24, -66, 28, -74, 16, -74, -4, -74, -4); foreach (int k in new[] { -52, -6, 40 }) { f.Stroke(C(.560, .800, .760), 3, k - 16, 14, k - 4, 22, k + 10, 20, k + 14, 12); f.Stroke(C(.120, .520, .520), 2.4, k - 18, 6, k - 2, 10, k + 16, 6); } break;
                case CUT_STAR: { var p = new double[40]; for (int k = 0; k < 10; k++) { double a = Math.PI / 2 + Math.PI * k / 5, r = k % 2 == 0 ? 27 : 13.5; p[k * 4] = p[k * 4 + 2] = r * Math.Cos(a); p[k * 4 + 1] = p[k * 4 + 3] = 40 + r * Math.Sin(a); } f.Sawn(C(.960, .700, .180), 1.2, p); f.Eye(-5, 43, 2.5, 0).Eye(5, 43, 2.5, 0).Cheek(-9, 37, 2.6).Cheek(9, 37, 2.6).Stroke(CutInk(), 1.4, -4, 37, 0, 34.5, 4, 37); break; }
                case CUT_LANTERN: f.Sawn(CutTeal(), 1.1, -20, 2, -20, 2, -20, 10, -20, 10, -16, 12, -16, 12, -16, 52, -16, 52, -21, 55, -21, 55, -10, 66, 0, 70, 10, 66, 21, 55, 21, 55, 16, 52, 16, 52, 16, 12, 16, 12, 20, 10, 20, 10, 20, 2, 20, 2).Coat(C(1.000, .780, .300), -12, 16, -12, 16, -12, 50, -12, 50, 12, 50, 12, 50, 12, 16, 12, 16).Coat(C(1.000, .930, .640), 0, 44, 7, 30, 5, 20, -5, 20, -7, 30).Stroke(CutTeal(), 2, -12, 33, 12, 33); f.Stroke(CutInk(), 2, 0, 50, 0, 16); f.More().Sawn(CutGold(), .7, -8, 66, -6, 78, 0, 83, 6, 78, 8, 66, 4.5, 66, 3.5, 75, 0, 78, -3.5, 75, -4.5, 66); break;
                case CUT_GIRL:
                    f.Sawn(CutRed(), 1.2, -30, 2, -30, 2, -18, 36, -12, 52, 12, 52, 18, 36, 30, 2, 30, 2); f.More().Sawn(CutRed(), 1, -12, 50, -28, 38, -34, 24, -28, 21, -20, 31, -10, 40); f.More().Sawn(CutRed(), 1, 12, 50, 28, 38, 34, 24, 28, 21, 20, 31, 10, 40); f.More().Sawn(C(.400, .190, .070), 1, -19, 72, -14, 92, 0, 98, 14, 92, 19, 72, 24, 58, 22, 42, 16, 42, 17, 56, 10, 54, -10, 54, -17, 56, -16, 42, -22, 42, -24, 58);
                    { var g = f.More(); g.Coat(C(.880, .640, .460), -5, 58, -5, 58, 5, 58, 5, 58, 6, 48, -6, 48).Oval(C(.880, .640, .460), 0, 72, 14.5, 15, 0, 20); g.Coat(C(.400, .190, .070), -15, 76, -10, 90, 0, 92, 10, 90, 15, 76, 8, 83, 0, 80, -8, 83); g.Eye(-5.5, 71, 2.6, 0).Eye(5.5, 71, 2.6, 0).Cheek(-9.5, 64.5, 3).Cheek(9.5, 64.5, 3).Stroke(CutInk(), 1.4, -4, 63, 0, 61, 4, 63); g.Coat(CutWhite(), -9, 48, 9, 48, 13, 30, 15, 10, -15, 10, -13, 30); foreach (int e in new[] { -1, 1 }) { g.Oval(C(.880, .640, .460), e * 31, 22.5, 3.6, 3.6); g.Oval(CutGold(), e * 19, 44, 3.4, 2.6); } g.Stroke(CutRed(), 2, -14, 16, 0, 14, 14, 16); g.Stroke(CutGold(), 2.4, -27, 7, 0, 5, 27, 7); } break;
                case CUT_GRANDDAD:
                    f.Sawn(C(.120, .250, .420), 1.2, -24, 2, -24, 2, -22, 34, -14, 54, 14, 54, 22, 34, 24, 2, 24, 2); f.More().Sawn(C(.120, .250, .420), 1, -13, 52, -28, 38, -33, 24, -27, 21, -20, 31, -10, 40); f.More().Sawn(C(.120, .250, .420), 1, 13, 52, 28, 38, 33, 24, 27, 21, 20, 31, 10, 40); f.More().Sawn(CutWhite(), 1, 0, 95, 14, 92, 20.5, 85, 20, 74, 19.5, 57, 12, 42.5, 0, 33.5, -12, 42.5, -19.5, 57, -20, 74, -20.5, 85, -14, 92);
                    { var g = f.More(); g.Coat(C(.820, .580, .400), 0, 92, 12, 88, 16, 76, 12, 62, -12, 62, -16, 76, -12, 88); g.Coat(CutWhite(), -17, 74, -12, 68, -4, 69, 0, 67, 4, 69, 12, 68, 17, 74, 17, 58, 10, 44, 0, 36, -10, 44, -17, 58); g.Coat(CutWhite(), -18, 84, -13, 90, -13, 80, -17, 76).Coat(CutWhite(), 18, 84, 13, 90, 13, 80, 17, 76); g.Eye(-6, 78, 2.5, 0).Eye(6, 78, 2.5, 0).Stroke(CutWhite(), 2, -10, 83, -6, 85, -2, 83).Stroke(CutWhite(), 2, 10, 83, 6, 85, 2, 83).Oval(C(.860, .460, .320), 0, 72, 3.4, 3).Stroke(CutInk(), 1.4, -3.5, 63, 0, 61, 3.5, 63); g.Stroke(CutGold(), 3.4, -21, 26, 0, 23, 21, 26).Coat(CutInk(), -20, 8, -20, 3, -20, 3, -3, 3, -3, 3, -3, 8).Coat(CutInk(), 20, 8, 20, 3, 20, 3, 3, 3, 3, 3, 3, 8); foreach (int e in new[] { -1, 1 }) g.Oval(C(.820, .580, .400), e * 30, 22.5, 3.6, 3.6); } break;
                case CUT_GOLDFISH:
                    f.Sawn(C(.940, .560, .060), 1.2, 38, 36, 28, 50, 8, 56, -8, 50, -20, 42, -40, 60, -40, 60, -36, 38, -42, 18, -42, 18, -20, 30, -6, 22, 10, 18, 28, 24); f.More().Sawn(CutRed(), .9, 14, 54, 4, 68, -12, 66, -6, 56, -4, 50); for (int r = 0; r < 3; r++) for (int k = 0; k < 3 - r % 2; k++) { double x = 8 - r * 8, y = 29 + k * 7 + r % 2 * 3.5; f.Stroke(C(.760, .300, .030), 1.5, x + 2, y + 3, x - 2, y, x + 2, y - 3); } f.Coat(C(1.000, .780, .300), 30, 30, 20, 22, 4, 21, 12, 27); f.Stroke(CutRed(), 2, -24, 40, -36, 50).Stroke(CutRed(), 2, -24, 34, -36, 26); f.Eye(25, 40, 3.2).Cheek(28, 32, 2.6).Stroke(CutInk(), 1.3, 36, 35, 32, 33); break;
                case CUT_CLOUD: f.Sawn(C(.800, .860, .880), 1.3, -40, 24, -50, 34, -44, 48, -32, 50, -26, 64, -10, 72, 6, 64, 18, 68, 32, 60, 34, 48, 48, 44, 50, 30, 38, 22).Coat(C(.930, .950, .940), -40, 32, -34, 46, -22, 48, -18, 60, -6, 66, 6, 58, 18, 62, 27, 54, 26, 44, 14, 38, -10, 40, -26, 32); f.Eye(-8, 46, 3.4, 0).Eye(8, 46, 3.4, 0).Cheek(-16, 38, 3.8).Cheek(16, 38, 3.8).Stroke(CutInk(), 1.6, -4, 36, 0, 38, 4, 36); break;
                case CUT_HOUSE:
                    f.Sawn(C(.880, .640, .300), 1.3, -32, 2, -32, 2, -32, 44, -32, 44, 32, 44, 32, 44, 32, 2, 32, 2); f.More().Sawn(CutRed(), 1.3, -42, 42, -42, 42, 0, 88, 0, 88, 42, 42, 42, 42); { var g = f.More(); for (int k = 0; k < 3; k++) g.Stroke(C(.880, .300, .160), 2, -30 + k * 9, 50 + k * 11, 0, 48 + k * 11, 30 - k * 9, 50 + k * 11); g.Coat(CutTeal(), -24, 4, -24, 4, -24, 30, -16, 34, -8, 30, -8, 4, -8, 4); g.Oval(CutGold(), -11, 18, 1.6, 1.6, 0, 8); g.Coat(CutWhite(), 2, 14, 2, 14, 2, 36, 2, 36, 26, 36, 26, 36, 26, 14, 26, 14); g.Coat(C(1.000, .820, .400), 5, 17, 5, 17, 5, 33, 5, 33, 23, 33, 23, 33, 23, 17, 23, 17); g.Stroke(CutWhite(), 2.4, 14, 33, 14, 17).Stroke(CutWhite(), 2.4, 5, 25, 23, 25); } break;
                default:
                    f.Sawn(CutBrown(), 1.1, -12, 0, -12, 0, -6, 12, -5, 44, 5, 44, 6, 12, 13, 0, 13, 0); f.More().Sawn(C(.120, .330, .060), 1.4, -24, 36, -40, 44, -42, 60, -30, 70, -28, 86, -10, 98, 10, 98, 26, 88, 30, 72, 42, 62, 40, 44, 24, 36, 8, 42, -8, 42); { var g = f.More(); g.Coat(C(.230, .470, .100), -30, 50, -36, 60, -24, 68, -22, 82, -6, 92, 8, 90, 2, 74, -10, 62, -18, 50); foreach (var q in new[] { C(-16, 74, 0), C(12, 82, 0), C(20, 60, 0), C(-28, 56, 0), C(0, 56, 0) }) { g.Oval(CutRed(), q[0], q[1], 4, 4); g.Oval(C(.950, .520, .400), q[0] - 1.2, q[1] + 1.4, 1.2, 1.2, 0, 6); } } break;
            }
        }
    }
}
