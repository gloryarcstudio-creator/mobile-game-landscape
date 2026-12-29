using System;

namespace TerraMir.Core
{
    // Step U1087: coins the player has just taken fly from the finger to the purse in the corner: a few of them, one after another. Each springs back a little first, is drawn in faster and
    // faster, turns about itself on the way, and the number in the purse grows as they fall in.
    public static class CoinFlight
    {
        public const double FLY = .68, EACH = .06; public const int MOST = 8;

        // how many coins fly for a sum, and how much of it the k-th of them carries
        public static int Count(int sum) => sum <= 0 ? 0 : Math.Min(Math.Min(MOST, sum), 3 + sum / 15);
        public static int Share(int sum, int k) { int n = Count(sum); return k < 0 || k >= n ? 0 : (int)((long)sum * (k + 1) / n - (long)sum * k / n); }
        public static double Whole(int sum) => FLY + EACH * Math.Max(0, Count(sum) - 1);      // until the last is there

        // where the k-th coin is so long after the press, from x0, y0 to x1, y1; unit: a point of the screen; big: its size, 1 on the way; wide: how much of its face is seen. False before it starts
        // and once it is there
        public static bool At(double t, int k, double x0, double y0, double x1, double y1, double unit, out double x, out double y, out double big, out double wide)
        {
            double p = (t - k * EACH) / FLY; x = x0; y = y0; big = wide = 1; if (p < 0 || p >= 1) return false;
            double way = p * p * (2.3 * p - 1.3), aside = Math.Sin(Math.PI * Math.Pow(p, .7)) * unit * (14 + 9 * (k % 3)) * (k % 2 == 0 ? 1 : -1), dx = x1 - x0, dy = y1 - y0, far = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy));
            x = x0 + dx * way - dy / far * aside; y = y0 + dy * way + dx / far * aside; big = .72 + .5 * Math.Sin(Math.PI * Math.Min(1, p * 1.15)); wide = .22 + .78 * Math.Abs(Math.Cos(p * 9 + k)); return true;
        }
        public static bool There(double t, int k) => t >= k * EACH + FLY;
    }
}
