// Step U1008: the moss that hangs from the old trees of the jungle (Core/WildTrees). It was made of straight strips, and on a walk they looked like cut paper. Now each beard is a card with this picture on it:
// strands of different length that wave and grow thinner to their ends, with short hairs all along them, darker ones behind paler ones; what lies between them is cut away. Red is how light a place is, alpha what there is.
using System;

namespace TerraMir.Core
{
    public static class Mosses
    {
        public const int WIDE = 128, HIGH = 256; public const float CARD = 7;      // the third number beside the place in the picture, by which Foliage.shader knows a beard of moss

        // rows from where it hangs to the ends of the strands, 4 bytes a point
        public static byte[] Picture()
        {
            var light = new double[WIDE * HIGH]; var there = new double[WIDE * HIGH]; Array.Fill(light, .5);
            void Dot(double x, double y, double r, double shine)
            {
                for (int j = Math.Max(0, (int)(y - r - 1)); j <= Math.Min(HIGH - 1, (int)(y + r + 1)); j++) for (int i = Math.Max(0, (int)(x - r - 1)); i <= Math.Min(WIDE - 1, (int)(x + r + 1)); i++)
                {
                    double d = Math.Sqrt((i + .5 - x) * (i + .5 - x) + (j + .5 - y) * (j + .5 - y)), a = Math.Max(0, Math.Min(1, r + .5 - d)); if (a <= 0) continue; int k = j * WIDE + i; light[k] += (shine * (1.06 - .22 * d / Math.Max(1, r)) - light[k]) * a; there[k] = Math.Max(there[k], a);
                }
            }
            // tufts side by side, each of many thin strands: long ones in its middle, shorter ones round them
            const int TUFTS = 5, BEHIND = 20, STRANDS = 52; for (int s = 0; s < STRANDS; s++)
            {
                bool front = s >= BEHIND; int tuft = s % TUFTS; double Dice(int k) => Sculpt.Dice(s, 1010 + k); double off = (Dice(0) - .5) * 1.25, x0 = 14 + (WIDE - 28) * (tuft + .5 + off * .8) / TUFTS;
                double end = HIGH * Math.Min(.985, (.74 + .46 * Sculpt.Dice(tuft, 1031)) * (front ? .55 + .42 * Dice(1) : .78 + .26 * Dice(1)) * (1 - .35 * Math.Abs(off))), wave = 2 + 4 * Dice(2), slow = 1.4 + 1.8 * Dice(3), turn = Dice(4) * 6.28, shine = front ? .56 + .40 * Dice(5) : .26 + .20 * Dice(5), thick = 1.1 + .9 * Dice(6), pull = -off * 9;      // to the middle of the tuft
                int own = 0; double top = 3 + 26 * Dice(7) * Dice(8) + 16 * Math.Abs(off); for (double y = top; y < end; y += 1, own++)      // they do not begin in one line
                {
                    double t = (y - top) / (end - top), x = x0 + pull * t * t + (Math.Sin(turn + t * slow * 3.1) - Math.Sin(turn)) * wave * (.3 + t); Dot(x, y, thick * (1 - .6 * t), shine * (.80 + .30 * t)); if (own % 5 != s % 5) continue;
                    double to = (own / 5 + s) % 2 == 0 ? 1 : -1, l = (6 + 8 * Sculpt.Dice(own, s)) * (1 - .5 * t); for (double q = 0; q < l; q += .8) { double r = q / l; Dot(x + to * l * .62 * Math.Sin(r * 1.9), y + l * (.35 * r + .75 * r * r), .95 * (1 - .4 * r), shine * (.86 + .34 * r)); }      // a hair goes aside and hangs down
                }
            }
            var px = new byte[WIDE * HIGH * 4]; for (int k = 0; k < light.Length; k++) { px[k * 4] = px[k * 4 + 1] = px[k * 4 + 2] = (byte)Math.Round(Math.Max(0, Math.Min(1, light[k])) * 255); px[k * 4 + 3] = (byte)Math.Round(there[k] * 255); }
            for (int x = 0; x < WIDE; x++) px[((HIGH - 1) * WIDE + x) * 4 + 3] = 0; for (int y = 0; y < HIGH; y++) px[y * WIDE * 4 + 3] = px[(y * WIDE + WIDE - 1) * 4 + 3] = 0; return px;      // nothing runs over the edge of the card
        }
    }
}
