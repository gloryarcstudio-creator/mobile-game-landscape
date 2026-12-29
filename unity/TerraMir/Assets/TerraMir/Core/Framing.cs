using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // Step U872: what the player has touched stands beside its card and not behind it. A card takes the left two thirds of a phone's screen from the middle down, so the house whose card it is
    // was wholly hidden, and a resident who is followed walked behind the card as well.
    public static class Framing
    {
        // Where the ground under a point of the picture is, counted from the middle of the picture: so far to the right and so far towards the camera. x, y: from −1 to 1, to the right and up;
        // dist, pitch: the camera's; tan: of half its angle; aspect: the picture's width by its height; high: how much higher than the point the camera looks at that ground lies (step U874:
        // from near by a house on a hill was brought a fifth of the screen away from its place).
        public static void Ground(double x, double y, double dist, double pitch, double tan, double aspect, double high, out double right, out double near)
        {
            double s = Math.Sin(pitch), c = Math.Cos(pitch), far = (dist * s - high) / Math.Max(.05, s - y * tan * c);
            right = far * x * tan * aspect; near = dist * c - far * (c + y * tan * s);
        }

        // The middle of the larger free part of the screen, as Ground has it: above the card or to the right of it. In points from the left upper corner: the edges left and right, the upper
        // row's lower edge, that of the cards under it, and the card's own upper and right edges.
        public static void Free(double w, double h, double left, double right, double top, double low, double cardTop, double cardRight, out double x, out double y)
        {
            double above = Math.Min(right - left, cardTop - Math.Max(top, low)), beside = Math.Min(right - cardRight, h - top), px, py;
            if (above > beside) { px = (left + right) * .5; py = (Math.Max(top, low) + cardTop) * .5; } else { px = (cardRight + right) * .5; py = (top + h) * .5; }
            x = px / w * 2 - 1; y = 1 - py / h * 2;
        }

        // Step U1086: where the camera comes down as a game goes on: the middle of what the player has built round the hall, and from how far all of it is seen. Every start showed the picture of the
        // first minute, the meadow below the hall in the middle and the village itself under the messages. False while hardly anything is built: that first picture is meant for a new game.
        public const double ROUND = 15, NEAREST = 25, FARTHEST = 33; public const int VILLAGE = 4;
        public static bool Home(IReadOnlyList<Building> all, int starts, out double x, out double z, out double dist)
        {
            x = z = dist = 0; Building hall = null; foreach (var b in all) if (b.T == "hall") { hall = b; break; } if (hall == null) return false;
            double n = 1, sx = hall.I, sz = hall.J, far = 0; bool Counts(int k) => all[k] != hall && !all[k].Ruin && TerraMath.JsHypot(all[k].I - hall.I, all[k].J - hall.J) <= ROUND;
            for (int k = Math.Max(0, starts); k < all.Count; k++) if (Counts(k)) { n++; sx += all[k].I; sz += all[k].J; }
            if (n <= VILLAGE) return false; x = sx / n; z = sz / n;
            for (int k = Math.Max(0, starts); k < all.Count; k++) if (Counts(k)) { double dx = all[k].I - x, dz = all[k].J - z; far += dx * dx + dz * dz; }
            dist = Math.Min(FARTHEST, Math.Max(NEAREST, 15 + 2.2 * Math.Sqrt(far / n))); x += 1; z += 1; return true;
        }
    }
}
