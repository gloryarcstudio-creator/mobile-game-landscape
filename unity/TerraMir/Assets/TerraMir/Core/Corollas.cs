// Step U1015: the blossoms and the leaves of what climbs in the jungle (Core/Lianas, Core/WildTrees) and the golden trees' trumpets. Each petal was a flat four-cornered piece and each leaf a folded one, and on a walk
// they looked cut out of paper. Now each is a card with a picture on it: a blossom of five petals with ruffled edges and veins that lie one over the other round a yellow throat; a leaf with its ribs, a little dented
// between them. Red is how light a place is, green how much of it is the throat, alpha what there is. The colour comes from the plant.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Corollas
    {
        public const int SIDE = 128, ACROSS = 2 * SIDE, HIGH = 2 * SIDE; public const float CARD = 8;       // two pictures side by side, above them the sprig of Core/Sprigs; the third number beside the place in the picture, by which Foliage.shader knows them
        const double INSET = .012;                                      // so far from its edge a card ends
        // where a card's corner lies in the picture: a blossom's from -1 to 1 across and up; a leaf's across from -1 to 1 and from its stalk 0 to its tip 1
        public static void Blossom(double x, double y, out double u, out double v) { u = .25 + x * (.25 - INSET); v = .25 + y * (.25 - INSET); }
        public static void Leaf(double x, double t, out double u, out double v) { u = .75 + x * (.25 - INSET); v = INSET + t * (.5 - 2 * INSET); }

        // a blossom whose middle is at p and which looks along o, a little like a funnel; far: flat. size: how far its petals reach. The light falls through petals: those that look down are not dark
        internal static void Flower(Sculpt m, Barks.Coat cards, double[] p, double[] o, double size, double[] hue, double turn, bool far, double deep = .20)
        {
            var u = Sculpt.Unit(Rounding.Cross(o, Math.Abs(o[1]) < .9 ? new double[] { 0, 1, 0 } : new double[] { 1, 0, 0 })); var v = Rounding.Cross(o, u); double c = Math.Cos(turn), s = Math.Sin(turn), half = size * 1.03; int first = m.Count;
            int Put(double x, double y, double h) { double a = (x * c - y * s) * half, b = (x * s + y * c) * half; var d = new double[3]; for (int q = 0; q < 3; q++) d[q] = u[q] * a + v[q] * b; Blossom(x, y, out double i, out double j); int at = m.Corner(new[] { p[0] + d[0] + o[0] * h, p[1] + d[1] + o[1] * h, p[2] + d[2] + o[2] * h }, Sculpt.Unit(new[] { o[0] + d[0] / size * .35, o[1] + d[1] / size * .35 + .5, o[2] + d[2] / size * .35 }), hue, 1); cards.Add(at, i, j); return at; }
            double rim = far ? size * .1 : size * deep; for (int k = 0; k < 4; k++) Put(k == 0 || k == 3 ? -1 : 1, k < 2 ? -1 : 1, rim); if (far) { Lianas.Turned(m, first, first + 1, first + 2, o); Lianas.Turned(m, first, first + 2, first + 3, o); return; }
            int mid = Put(0, 0, 0); for (int k = 0; k < 4; k++) Lianas.Turned(m, mid, first + k, first + (k + 1) % 4, o);
        }

        // a leaf from its stalk at p along o, bent over like a bow, its upper side towards `face`; far: flat
        internal static void Leaf(Sculpt m, Barks.Coat cards, double[] p, double[] o, double[] face, double size, double[] c, double light, bool far)
        {
            var side = Sculpt.Unit(Rounding.Cross(o, face)); var n = Sculpt.Unit(Rounding.Cross(side, o)); if (Rounding.Dot(n, face) < 0) n = new[] { -n[0], -n[1], -n[2] }; int rows = far ? 1 : 2, first = m.Count; double half = size * .42;
            for (int k = 0; k <= rows; k++) for (int e = -1; e <= 1; e += 2)
            {
                double t = (double)k / rows, h = size * (.34 * t * (1 - t) - .05 * t); var at = new double[3]; var nor = new double[3]; for (int q = 0; q < 3; q++) { at[q] = p[q] + o[q] * size * t + side[q] * half * e + n[q] * h; nor[q] = n[q] + side[q] * e * .40 + o[q] * .5 * (t - .5); }
                Leaf(e, t, out double u, out double v); cards.Add(m.Corner(at, Sculpt.Unit(nor), c, light * (.86 + .24 * t)), u, v);
            }
            for (int k = 0; k < rows; k++) { int b = first + k * 2; Lianas.Turned(m, b, b + 1, b + 3, n); Lianas.Turned(m, b, b + 3, b + 2, n); }
        }

        // the same as a mesh of its own: two numbers of the place in the picture for every corner
        public static void Bunch(out List<double> pos, out List<double> nor, out List<double> col, out List<double> uv, out List<int> tri)
        {
            pos = new List<double>(); nor = new List<double>(); col = new List<double>(); tri = new List<int>(); var cards = new Barks.Coat(); Trumpets(new Sculpt(pos, nor, col, tri), cards); uv = new List<double>(); for (int k = 0; k < cards.At.Count; k++) { uv.Add(cards.U[k]); uv.Add(cards.V[k]); }
        }

        // a bunch of the golden tree's trumpets, as wide as the page's four balls: blossoms close together that look every way but down
        public const int TRUMPETS = 11; static readonly double[] GOLD = { 1, .56, .012 };
        internal static void Trumpets(Sculpt m, Barks.Coat cards)
        {
            for (int k = 0; k < TRUMPETS; k++)
            {
                double y = .99 - 1.25 * k / (TRUMPETS - 1), flat = Math.Sqrt(1 - y * y), a = k * 2.399963, own = Sculpt.Dice(k, 1015), r = .074 + .012 * own, tone = .86 + .22 * Sculpt.Dice(k, 1016); var o = new[] { flat * Math.Cos(a), y, flat * Math.Sin(a) };
                Flower(m, cards, new[] { o[0] * r, .03 + o[1] * r * .85, o[2] * r }, o, .064 + .008 * own, new[] { GOLD[0] * tone, GOLD[1] * tone * (.9 + .2 * own), GOLD[2] }, k * 1.3, false, .34);
            }
        }

        static double Soft(double a, double b, double x) { double t = Math.Max(0, Math.Min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t); }

        // rows from below, 4 bytes a point
        public static byte[] Picture()
        {
            var px = new byte[ACROSS * HIGH * 4]; const int FINE = 3;
            for (int j = 0; j < HIGH; j++) for (int i = 0; i < ACROSS; i++)
            {
                double light = 0, heart = 0, there = 0; for (int q = 0; q < FINE * FINE; q++)
                {
                    double x = (i % SIDE + (q % FINE + .5) / FINE) / SIDE * 2 - 1, y = (j % SIDE + (q / FINE + .5) / FINE) / SIDE * 2 - 1, h = 0, l; bool on = j >= SIDE ? Sprigs.Shade(y, (i + (q % FINE + .5) / FINE) / ACROSS, out l) : i < SIDE ? Petals(x, y, out l, out h) : Blade(x, y, out l, out h); if (!on) continue; there++; light += l; heart += h;
                }
                int o = (j * ACROSS + i) * 4; if (there > 0) { light /= there; heart /= there; } else light = .62; px[o] = Byte(light); px[o + 1] = Byte(heart); px[o + 2] = 0; px[o + 3] = Byte(there / (FINE * FINE));
            }
            return px;
        }
        static byte Byte(double v) => (byte)Math.Round(Math.Max(0, Math.Min(1, v)) * 255);

        const int FIVE = 5; const double MID = .53, LONG = .42, WIDE = .385;
        // one petal: how far inside its edge, 1 at its middle, below 0 outside; along: from the heart 0 to its end 1, side: across -1 to 1
        static double Petal(double x, double y, int k, out double along, out double side)
        {
            double a = 2 * Math.PI * k / FIVE + .31, c = Math.Cos(a), s = Math.Sin(a), u = x * c + y * s, w = y * c - x * s; along = (u - MID) / LONG; side = w / WIDE; double turn = Math.Atan2(side, along), ruffle = 1 + .035 * Math.Sin(turn * 9 + k * 2.1) + .025 * Math.Sin(turn * 14 + k * 4.7) - .10 * Math.Exp(-turn * turn / .02);
            double narrow = along < 0 ? 1 - .42 * along * along : 1; return ruffle - Math.Sqrt(along * along + side * side / (narrow * narrow));
        }
        static bool Petals(double x, double y, out double light, out double heart)
        {
            light = heart = 0; double r = Math.Sqrt(x * x + y * y); int best = -1; double al = 0, si = 0, inside = 0, over = 1;
            // each lies over the one before it and under the next: the first one's left half is under the last
            for (int k = 0; k < FIVE; k++)
            {
                double d = Petal(x, y, k, out double a, out double s); if (d <= 0) continue; Petal(x, y, (k + 1) % FIVE, out double na, out double ns); double next = Petal(x, y, (k + 1) % FIVE, out na, out ns); if (next > 0 && r > .12) continue; best = k; al = a; si = s; inside = d; over = Soft(-.20, .0, next);      // near the edge of the one above it lies in its shade
            }
            if (best < 0) { if (r > .3) return false; best = 0; inside = .5; al = -1; over = 0; }
            double vein = Math.Pow(Math.Abs(Math.Cos(Math.Atan2(si * WIDE, (al + 1.35) * LONG) * 13)), 7), out1 = Math.Max(0, Math.Min(1, (al + 1) / 2)); light = .40 + .30 * out1 + .10 * Math.Cos(si * 2.2 + .5) - .10 * vein * (1 - .5 * out1) - .20 * over + .16 * Soft(.10, .0, inside) * out1;
            heart = Soft(.27 + .05 * Math.Cos(5 * (Math.Atan2(y, x) - .31)), .13, r); if (r < .30) light = light * (1 - heart) + heart * (.66 - .42 * Soft(.10, .03, r)); for (int k = 0; k < 5; k++) { double a = k * 1.2566 + .9, dx = x - .085 * Math.Cos(a), dy = y - .085 * Math.Sin(a); if (dx * dx + dy * dy < .0016) { light = .95; heart = 1; } } return true;
        }

        internal static bool Blade(double x, double y, out double light, out double heart)
        {
            heart = 0; light = 0; double t = (y + .97) / 1.94; if (t < 0 || t > 1) return false; double side = Math.Abs(x), stalk = t < .06 ? .035 : 0, half = t < .035 ? 0 : .72 * Math.Pow(Math.Sin(Math.PI * Math.Pow((t - .035) / .965, .72)), .86) * (1 - .30 * Soft(.62, .95, t)) * (1 + .020 * Math.Sin(t * 44 + (x > 0 ? 1.4 : 0))); if (side > Math.Max(half, stalk)) return false;
            double rib = Soft(.040 * (1.15 - t), .010, side), run = (t - .30 * side * (1 - .3 * t)) * 9.5, near = Math.Abs(run - Math.Round(run)), fine = Soft(.13, .03, near) * Soft(.90, .78, t) * Soft(1.0, .75, side / Math.Max(.01, half)), bulge = .5 + .5 * Math.Cos((run - Math.Floor(run) - .62) * 2 * Math.PI) * Soft(.92, .80, t);
            light = .46 + .10 * bulge + .07 * (x > 0 ? 1 : -1) + .12 * t + .16 * fine * .7 + .26 * rib - .10 * Soft(.82, 1, side / Math.Max(.01, half)); return true;
        }
    }
}
