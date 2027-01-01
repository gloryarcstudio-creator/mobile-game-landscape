// Step U1244: the picture of the table harp the player plays on (Runtime/GusliPanel): a wing of honey-coloured wood with its grain, a walnut rim and a rail for the pegs, three carved roses, painted sprigs and a row of little triangles, a brass bar
// at which the strings end. It is painted once, as a landscape of heights that is lit from the upper left. The strings themselves, and the pegs they are wound on, are drawn over it: each tune has another number of them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Guslipaint
    {
        public const double HIGH = .225, LEFT = .212, RIGHT = .150, BAR = .026, BRIDGE = .052, RAIL = .026, FIRST = .070, LAST = .930;      // by its width: how high the picture is; the upper edge at the left and at the right end; where the strings end below, where they rest, how far under the edge the pegs are; the first and the last string
        // the upper edge at x
        public static double Edge(double x) => LEFT + (RIGHT - LEFT) * x;
        public static double StringX(int k, int n) => FIRST + (LAST - FIRST) * k / Math.Max(1, n - 1);
        public static double PegY(double x) => Edge(x) - RAIL;

        static readonly double[][] BODY = { new[] { .006, -.040 }, new[] { .994, -.040 }, new[] { .994, RIGHT - .001 }, new[] { .006, LEFT - .001 } }; const double ROUND = .030;
        // how deep within the body a point is; outside less than 0
        static double Inside(double x, double y)
        {
            double d = 1e9, sign = 1; for (int i = 0, j = 3; i < 4; j = i++)
            {
                double ax = Shrunk[i][0], ay = Shrunk[i][1], ex = Shrunk[j][0] - ax, ey = Shrunk[j][1] - ay, wx = x - ax, wy = y - ay, k = Math.Max(0, Math.Min(1, (wx * ex + wy * ey) / (ex * ex + ey * ey))), bx = wx - ex * k, by = wy - ey * k; d = Math.Min(d, bx * bx + by * by);
                bool a = y >= ay, b = y < Shrunk[j][1], c = ex * wy > ey * wx; if (a && b && c || !a && !b && !c) sign = -sign;
            }
            return ROUND + sign * -Math.Sqrt(d) * 1;
        }
        static readonly double[][] Shrunk = { new[] { BODY[0][0] + ROUND, BODY[0][1] + ROUND }, new[] { BODY[1][0] - ROUND, BODY[1][1] + ROUND }, new[] { BODY[2][0] - ROUND, BODY[2][1] - ROUND * .97 }, new[] { BODY[3][0] + ROUND, BODY[3][1] - ROUND * 1.03 } };
        static readonly double[][] ROSES = { new[] { .5, .0955, .0300 }, new[] { .215, .1120, .0225 }, new[] { .790, .0850, .0165 } };      // x, y, how wide
        static double Step(double a, double b, double v) { double k = Math.Max(0, Math.Min(1, (v - a) / (b - a))); return k * k * (3 - 2 * k); }

        // how much of the wood is cut away in a carved rose, 0…1: eight petals, as many drops between them
        static double Cut(double[] o, double x, double y)
        {
            double dx = (x - o[0]) / o[2], dy = (y - o[1]) / o[2], r = Math.Sqrt(dx * dx + dy * dy); if (r > 1) return 0; double w = Math.Atan2(dy, dx), soft = .035; double a = Wrapped(w, 8, 0), b = Wrapped(w, 8, .5);
            double px = r * Math.Cos(a) - .56, py = r * Math.Sin(a), petal = Math.Sqrt(px * px / (.27 * .27) + py * py / (.125 * .125 * (1 + 1.2 * px))) - 1, qx = r * Math.Cos(b) - .82, qy = r * Math.Sin(b), drop = Math.Sqrt(qx * qx + qy * qy) / .070 - 1, eye = r / .11 - 1;
            return Math.Max(1 - Step(-soft * 3, soft * 3, petal), Math.Max(1 - Step(-.2, .2, drop), 1 - Step(-.2, .2, eye)));
        }
        static double Wrapped(double w, int n, double off) { double q = w / (2 * Math.PI) * n - off; q -= Math.Round(q); return q * 2 * Math.PI / n; }

        static double Height(double x, double y, double d)
        {
            double k = Math.Max(0, 1 - Math.Min(1, d / .0095)), h = .0070 * Math.Sqrt(Math.Max(0, 1 - k * k)); double off = (d - .0150) / .0011; h -= .0011 * Math.Exp(-off * off);
            double e = Edge(x) - y, r = (e - RAIL) / .0135; if (Math.Abs(r) < 1 && d > .010) h += .0058 * Math.Sqrt(1 - r * r * r * r) * Step(.010, .016, d);
            double b = (y - BRIDGE) / .0028; if (Math.Abs(b) < 1 && x > .045 && x < .955) h += .0040 * (1 - b * b) * Step(.045, .055, x) * (1 - Step(.945, .955, x)); double m = (y - BAR) / .0052; if (Math.Abs(m) < 1 && x > .038 && x < .962) h += .0070 * Math.Sqrt(1 - m * m);
            foreach (var o in ROSES) { double dx = x - o[0], dy = y - o[1], q = Math.Sqrt(dx * dx + dy * dy) / o[2]; if (q > 1.25) continue; double ring = (q - 1.09) / .085; if (Math.Abs(ring) < 1) h += .0016 * (1 - ring * ring); h -= .0052 * Cut(o, x, y); }
            return h;
        }

        static readonly double[] PALE = { .735, .440, .172 }, DARK = { .470, .238, .078 }, WALNUT = { .165, .070, .026 }, BRASS = { .830, .560, .190 }, HOLLOW = { .030, .014, .007 }, TEAL = { .010, .205, .215 }, CORAL = { .640, .070, .030 }, CREAM = { .860, .730, .480 }, GOLD = { .880, .500, .080 }, LEAFY = { .070, .190, .040 };
        static double[] Mix(double[] a, double[] b, double k) => new[] { a[0] + (b[0] - a[0]) * k, a[1] + (b[1] - a[1]) * k, a[2] + (b[2] - a[2]) * k };

        // what is painted on it with a brush: leaves and petals, each an egg with its point ahead
        struct Dab { public double X, Y, A, Long, Wide; public double[] C; }
        static List<Dab> Dabs()
        {
            var L = new List<Dab>(); void Leaf(double x, double y, double a, double l, double w, double[] c) => L.Add(new Dab { X = x, Y = y, A = a, Long = l, Wide = w, C = c });
            void Flower(double x, double y, double r, double[] c, int n, double turn) { for (int k = 0; k < n; k++) { double a = 2 * Math.PI * k / n + turn; Leaf(x + Math.Cos(a) * r * .58, y + Math.Sin(a) * r * .58, a + Math.PI, r * .50, r * .30, c); } Leaf(x, y, 0, r * .26, r * .26, GOLD); }
            void Sprig(double x, double y, double a, double bend, double l, int n, double[] bloom) { double px = x, py = y; for (int k = 0; k < n; k++) { double t = (k + .5) / n, w = a + bend * t; px += Math.Cos(w) * l / n; py += Math.Sin(w) * l / n; double s = .0078 * (1 - .45 * t); foreach (int e in new[] { -1, 1 }) Leaf(px + Math.Cos(w + e * 1.15) * s, py + Math.Sin(w + e * 1.15) * s, w + e * .85, s * .95, s * .36, k % 2 == 0 ? TEAL : LEAFY); Leaf(px, py, w, l / n * .62, .00085, LEAFY); } Flower(px + Math.Cos(a + bend) * .007, py + Math.Sin(a + bend) * .007, .0085, bloom, 7, a); }
            foreach (int e in new[] { -1, 1 }) { double a = e > 0 ? 0 : Math.PI; Sprig(.5 + e * .041, .0960, a + e * .42, e * -.95, .088, 7, CORAL); Sprig(.5 + e * .041, .0860, a - e * .34, e * .60, .058, 5, GOLD); Flower(.5 + e * .0415, .0910, .0075, CREAM, 8, .2); }
            Sprig(.187, .110, Math.PI - .25, .55, .075, 6, CORAL); Sprig(.812, .084, .20, -.40, .070, 6, CORAL); Sprig(.244, .112, -.25, .35, .050, 4, GOLD); Sprig(.767, .086, Math.PI + .2, -.35, .040, 3, GOLD); return L;
        }

        // the picture, from above, four bytes a dot
        public static byte[] Board(int w, int h)
        {
            var high = new float[w * h]; var deep = new float[w * h]; var paint = new double[w * h][]; var much = new float[w * h]; for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { double x = (i + .5) / w, y = (h - j - .5) / w, d = Inside(x, y); deep[j * w + i] = (float)d; if (d > -.004) high[j * w + i] = (float)Height(x, y, d); }
            foreach (var q in Dabs())
            {
                double reach = Math.Max(q.Long, q.Wide) * 1.2, c = Math.Cos(q.A), s = Math.Sin(q.A); for (int j = Math.Max(0, (int)(h - (q.Y + reach) * w)); j <= Math.Min(h - 1, (int)(h - (q.Y - reach) * w)); j++) for (int i = Math.Max(0, (int)((q.X - reach) * w)); i <= Math.Min(w - 1, (int)((q.X + reach) * w)); i++)
                {
                    double x = (i + .5) / w - q.X, y = (h - j - .5) / w - q.Y, u = (x * c + y * s) / q.Long, v = (-x * s + y * c) / q.Wide; if (Math.Abs(u) > 1) continue; double wide = Math.Sqrt(Math.Max(0, 1 - u * u)) * (1 - .35 * u), m = 1 - Step(wide - .28, wide + .10, Math.Abs(v)); if (m <= 0) continue; int o = j * w + i; paint[o] = paint[o] == null ? q.C : Mix(paint[o], q.C, m); much[o] = Math.Max(much[o], (float)(m * (.86 + .14 * u)));
                }
            }
            var to = new byte[w * h * 4]; const double LX = -.42, LY = .55, LZ = .72; double hx = LX, hy = LY, hz = LZ + 1, hl = Math.Sqrt(hx * hx + hy * hy + hz * hz); hx /= hl; hy /= hl; hz /= hl;
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                int o = j * w + i; double d = deep[o], a = Math.Max(0, Math.Min(1, d * w + .5)); if (a <= 0) continue; double x = (i + .5) / w, y = (h - j - .5) / w, e = Edge(x) - y;
                double grain = .55 * Lawn.Noise(x * 330 + 3 * Lawn.Noise(x * 14, y * 9), y * 7) + .45 * Lawn.Noise(x * 120 + 31, y * 5 + 4), broad = Lawn.Noise(x * 9 + 5, y * 4 + 2); var c = Mix(PALE, DARK, Math.Max(0, Math.Min(1, .10 + .62 * (grain - .25) + .22 * (broad - .5)))); double gloss = .16, tight = 34;
                bool rail = Math.Abs(e - RAIL) < .0138 && d > .0105; if (d < .0125 || rail) { double g = Lawn.Noise(x * 46 + 9, (e + d) * 420); c = Mix(WALNUT, new[] { .330, .155, .060 }, g * .75); gloss = .26; } else if (Math.Abs(d - .0150) < .0012) c = WALNUT;
                // the row of little triangles under the rail
                double band = e - (RAIL + .0190); if (!rail && band > -.0042 && band < .0078 && d > .019) { double t = (band + .0042) / .0120; if (t < .10 || t > .90) c = CORAL; else { double n = x * 62, f = Math.Abs(n - Math.Floor(n) - .5) * 2; bool up = f < (t - .10) / .80; c = Mix(c, up ? ((int)Math.Floor(n) % 2 == 0 ? TEAL : CORAL) : CREAM, .92); } }
                if (much[o] > 0) c = Mix(c, paint[o], much[o] * .94);
                if (Math.Abs(y - BRIDGE) < .0030 && x > .045 && x < .955) { c = WALNUT; gloss = .3; } if (Math.Abs(y - BAR) < .0053 && x > .038 && x < .962) { c = BRASS; gloss = .9; tight = 22; } double cut = 0; foreach (var q in ROSES) if (Math.Abs(x - q[0]) < q[2] * 1.2 && Math.Abs(y - q[1]) < q[2] * 1.2) { double dx = x - q[0], dy = y - q[1], r = Math.Sqrt(dx * dx + dy * dy) / q[2]; if (r > 1.005 && r < 1.175) c = WALNUT; cut = Cut(q, x, y); } if (cut > 0) { c = Mix(c, HOLLOW, Math.Min(1, cut * 1.15)); gloss *= 1 - cut; }
                int i0 = Math.Max(0, i - 1), i1 = Math.Min(w - 1, i + 1), j0 = Math.Max(0, j - 1), j1 = Math.Min(h - 1, j + 1); double nx = -(high[j * w + i1] - high[j * w + i0]) * w / (i1 - i0) * .85, ny = (high[j1 * w + i] - high[j0 * w + i]) * w / (j1 - j0) * .85, nl = Math.Sqrt(nx * nx + ny * ny + 1); nx /= nl; ny /= nl; double nz = 1 / nl;
                double lit = .34 + .92 * Math.Max(0, nx * LX + ny * LY + nz * LZ), shine = gloss * Math.Pow(Math.Max(0, nx * hx + ny * hy + nz * hz), tight) - gloss * Math.Pow(hz, tight) * .55, sheen = 1 + .13 * Math.Exp(-Math.Pow((x * .8 + y * 1.6 - .42) / .16, 2)) - .10 * Math.Exp(-Math.Pow((x - 1.02) / .22, 2)) - .16 * Step(.06, -.01, y);
                // in the shadow of the rail and of the bar
                double shade = rail ? 1 : 1 - .34 * Math.Exp(-Math.Max(0, e - RAIL - .0135) / .0042) * (e > RAIL ? 1 : 0); bool under = x > .038 && x < .962; if (under && y < BAR - .005) shade *= 1 - .45 * Math.Exp(-(BAR - .005 - y) / .005); else if (under && y < BRIDGE - .0028 && y > BAR + .005) shade *= 1 - .22 * Math.Exp(-(BRIDGE - .0028 - y) / .004);
                for (int q = 0; q < 3; q++) { double v = c[q] * lit * sheen * shade + Math.Max(0, shine) * (q == 0 ? 1 : q == 1 ? .93 : .80); to[o * 4 + q] = (byte)Math.Round(255 * Math.Pow(Math.Max(0, Math.Min(1, v)), 1 / 2.2)); } to[o * 4 + 3] = (byte)Math.Round(255 * a);
            }
            return to;
        }

        // an amber bead on a string: the note that comes
        public static byte[] Bead(int n)
        {
            var to = new byte[n * n * 4]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                double x = ((i + .5) / n - .5) * 2.3, y = (.5 - (j + .5) / n) * 2.3, r = Math.Sqrt(x * x + y * y), a = 1 - Step(.94, 1.02, r), fall = .42 * (1 - Step(.55, 1.14, Math.Sqrt(x * x + (y + .12) * (y + .12)))), z = Math.Sqrt(Math.Max(0, 1 - r * r)), through = Step(-.6, 1, -(x * -.5 + y * .6)) * (1 - .35 * z), shine = Math.Pow(Math.Max(0, x * -.36 + y * .48 + z * .80), 60) * .9 + .25 * Step(.80, .98, r) * Step(0, .8, y); double[] c = Mix(new[] { .560, .150, .012 }, new[] { 1.0, .560, .080 }, Math.Max(0, Math.Min(1, .25 + .55 * through + .30 * z))); double all = a + fall * (1 - a); if (all <= 0) continue;
                for (int k = 0; k < 3; k++) { double v = (c[k] + shine) * a / all; to[(j * n + i) * 4 + k] = (byte)Math.Round(255 * Math.Pow(Math.Max(0, Math.Min(1, v)), 1 / 2.2)); } to[(j * n + i) * 4 + 3] = (byte)Math.Round(255 * all);
            }
            return to;
        }
        // across a string: round, lit from the left
        public static byte[] Wire(int n) { var to = new byte[n * 4]; for (int i = 0; i < n; i++) { double x = ((i + .5) / n - .5) * 2, a = 1 - Step(.80, 1, Math.Abs(x)), v = .30 + .62 * Math.Sqrt(Math.Max(0, 1 - x * x)) + .35 * Math.Exp(-Math.Pow((x + .35) / .22, 2)) - .18 * x; for (int k = 0; k < 3; k++) to[i * 4 + k] = (byte)Math.Round(255 * Math.Max(0, Math.Min(1, v))); to[i * 4 + 3] = (byte)Math.Round(255 * a); } return to; }
        // a soft light, white; n by n
        public static byte[] Glow(int n) { var to = new byte[n * n * 4]; for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { double x = ((i + .5) / n - .5) * 2, y = ((j + .5) / n - .5) * 2, r = Math.Sqrt(x * x + y * y), a = Math.Max(0, 1 - r); int o = (j * n + i) * 4; to[o] = to[o + 1] = to[o + 2] = 255; to[o + 3] = (byte)Math.Round(255 * a * a * (3 - 2 * a)); } return to; }

        // one peg from above, its flat head turned a little: as wide as high
        public static byte[] Peg(int n)
        {
            var to = new byte[n * n * 4]; double Egg(double x, double y, double turn) { double c = Math.Cos(turn), s = Math.Sin(turn), u = x * c + y * s, v = -x * s + y * c; return Math.Pow(Math.Pow(Math.Abs(u) / .62, 2.6) + Math.Pow(Math.Abs(v) / .30, 2.6), 1 / 2.6); }
            double High(double x, double y) { double r = Math.Sqrt(x * x + y * y), q = Egg(x, y, .9), h = r < .50 ? .16 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((r - .36) / .14, 2))) : 0; return q < 1 ? .30 + .26 * Math.Sqrt(1 - Math.Pow(q, 3)) : h; }
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                double x = ((i + .5) / n - .5) * 2.0, y = (.5 - (j + .5) / n) * 2.0, r = Math.Sqrt(x * x + y * y), q = Egg(x, y, .9), soft = 2.0 / n * 1.6; double a = Math.Max(1 - Step(1 - soft * 2, 1 + soft * 2, q), 1 - Step(.50 - soft, .50 + soft, r)); double fall = .55 * (1 - Step(.30, .98, Math.Sqrt((x - .16) * (x - .16) + (y + .20) * (y + .20)))); const double E = .02; double nx = -(High(x + E, y) - High(x - E, y)) / (2 * E), ny = -(High(x, y + E) - High(x, y - E)) / (2 * E), l = Math.Sqrt(nx * nx + ny * ny + 1); nx /= l; ny /= l; double nz = 1 / l, lit = .36 + .90 * Math.Max(0, nx * -.42 + ny * .55 + nz * .72), shine = .45 * Math.Pow(Math.Max(0, nx * -.23 + ny * .30 + nz * .93), 26);
                var c = q < 1 ? new[] { .300, .125, .045 } : BRASS; double all = a + fall * (1 - a); if (all <= 0) continue; for (int k = 0; k < 3; k++) { double v = (c[k] * lit + shine * (k == 2 ? .8 : 1)) * a / all; to[(j * n + i) * 4 + k] = (byte)Math.Round(255 * Math.Pow(Math.Max(0, Math.Min(1, v)), 1 / 2.2)); } to[(j * n + i) * 4 + 3] = (byte)Math.Round(255 * all);
            }
            return to;
        }
    }
}
