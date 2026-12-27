// Step U1000: the needles of the conifers (Core/Firs). Their boughs were large plain teeth, and from near a fir looked like skirts of green paper. Now each bough is a card with this picture on it: a rib,
// twigs to both sides that grow shorter towards the tip, needles along all of them; what lies outside is cut away, so the edge of the tree is made of needles. Red is how light a place is, alpha what there is; green tells where snow lies on it and blue how light the snow is there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Needles
    {
        public const int WIDE = 128, HIGH = 256; public const double CARD = 4, COLD = 5;      // the third number beside the place in the picture, by which Foliage.shader knows such a bough, and one with snow on it

        // half the width of the bough so far along it, 1: the edge of the card
        public static double Reach(double v) => v <= 0 || v >= 1 ? 0 : .93 * Math.Pow(Math.Min(1, (v + .06) / .34), .75) * Math.Pow(1 - v, .62) * (1.13 + .12 * v);

        // snow in lumps: along the rib and on the thick parts of the twigs, not on the tips
        static void Snow(double u, double v, out double lies, out double pale)
        {
            lies = 0; pale = .80; for (int k = 0; k < 15; k++)
            {
                double at = .02 + .049 * k, side = k % 3 == 0 ? 0 : k % 3 == 1 ? 1 : -1, x = side * Reach(at) * (.34 + .16 * Sculpt.Dice(k, 1003)), r = .150 * (1 - .62 * at) * (.80 + .4 * Sculpt.Dice(k, 1004)) + (side == 0 ? .030 : 0), dx = (u - x) * .5, dy = v - at, d = Math.Sqrt(dx * dx + dy * dy) / r; if (d >= 1.4) continue;
                lies = Math.Max(lies, Math.Max(0, Math.Min(1, .5 + (1 - d) * 5))); if (d < 1) pale = Math.Max(pale, .80 + .20 * Math.Sqrt(1 - d * d));
            }
            if (v > .84) lies = 0;
        }
        // rows from the trunk to the tip, 4 bytes a point
        public static byte[] Picture()
        {
            var light = new double[WIDE * HIGH]; var there = new double[WIDE * HIGH]; Array.Fill(light, .46);
            for (int y = 0; y < HIGH; y++) { double v = (y + .5) / HIGH, half = Reach(v) * .50; for (int x = 0; x < WIDE; x++) { double u = Math.Abs((x + .5) / WIDE * 2 - 1), a = Math.Max(0, Math.Min(1, (half - u) * WIDE / 2 + .5)); if (a <= 0) continue; there[y * WIDE + x] = a; light[y * WIDE + x] = .16 + .10 * u; } }
            void Line(double x0, double y0, double x1, double y1, double wide, double from, double to)
            {
                double dx = x1 - x0, dy = y1 - y0, l = Math.Max(1e-6, dx * dx + dy * dy); int xa = Math.Max(0, (int)(Math.Min(x0, x1) - wide - 1)), xb = Math.Min(WIDE - 1, (int)(Math.Max(x0, x1) + wide + 1)), ya = Math.Max(0, (int)(Math.Min(y0, y1) - wide - 1)), yb = Math.Min(HIGH - 1, (int)(Math.Max(y0, y1) + wide + 1));
                for (int y = ya; y <= yb; y++) for (int x = xa; x <= xb; x++)
                {
                    double px = x + .5 - x0, py = y + .5 - y0, t = Math.Max(0, Math.Min(1, (px * dx + py * dy) / l)), ex = px - dx * t, ey = py - dy * t, a = Math.Max(0, Math.Min(1, wide * (1 - .55 * t) + .5 - Math.Sqrt(ex * ex + ey * ey))); if (a <= 0) continue; int k = y * WIDE + x; light[k] += (from + (to - from) * t - light[k]) * a; there[k] = Math.Max(there[k], a);
                }
            }
            int own = 0; double Dice() => Sculpt.Dice(own++, 1000);
            // a twig with its needles, from its root to its tip
            void Twig(double x0, double y0, double x1, double y1, double needle, double shine)
            {
                double dx = x1 - x0, dy = y1 - y0, l = Math.Sqrt(dx * dx + dy * dy); if (l < 3) return; dx /= l; dy /= l; int n = (int)(l / 2.5);
                for (int k = 0; k <= n; k++)
                {
                    double t = (double)k / n, x = x0 + (x1 - x0) * t, y = y0 + (y1 - y0) * t, much = needle * (1 - .45 * t) * (.8 + .4 * Dice()); for (int s = -1; s <= 1; s += 2) { double lean = .75 + .3 * Dice(), ax = dx * Math.Cos(lean) - dy * Math.Sin(lean) * s, ay = dy * Math.Cos(lean) + dx * Math.Sin(lean) * s, tone = shine * (.62 + .38 * Dice()) * (.78 + .32 * t); Line(x, y, x + ax * much, y + ay * much, 1.05, tone * .55, tone); }
                }
                Line(x0, y0, x1, y1, 1.0, shine * .34, shine * .62); Line(x1 - dx * 2, y1 - dy * 2, x1 + dx * needle * .7, y1 + dy * needle * .7, 1.1, shine * .8, shine);
            }
            const double OUT = 2.9; double mid = WIDE / 2.0; for (int k = 0; k < 10; k++) for (int s = -1; s <= 1; s += 2)
            {
                double v = -.10 + .098 * k + (s > 0 ? .046 : 0) + .014 * (Dice() - .5), end = v; while (end < .02 || end < .97 && Reach(end) * .95 > (end - v) * OUT) end += .004;      // out and forward, as far as the bough is wide there
                double x = mid + s * (end - v) * OUT * mid; Twig(mid, v * HIGH, x, end * HIGH, 10.5, .78 + .22 * Dice());
            }
            Twig(mid, 2, mid, HIGH * .955, 11, 1); var px = new byte[WIDE * HIGH * 4]; for (int k = 0; k < light.Length; k++) { byte b = (byte)Math.Round(Math.Max(0, Math.Min(1, light[k])) * 255); px[k * 4] = b; px[k * 4 + 3] = (byte)Math.Round(there[k] * 255); Snow((k % WIDE + .5) / WIDE * 2 - 1, (k / WIDE + .5) / HIGH, out double lies, out double pale); px[k * 4 + 1] = (byte)Math.Round(lies * 255); px[k * 4 + 2] = (byte)Math.Round(pale * 255); }
            for (int x = 0; x < WIDE; x++) px[x * 4 + 3] = px[((HIGH - 1) * WIDE + x) * 4 + 3] = 0; for (int y = 0; y < HIGH; y++) px[y * WIDE * 4 + 3] = px[(y * WIDE + WIDE - 1) * 4 + 3] = 0;      // nothing runs over the edge of the card
            return px;
        }
    }
}
