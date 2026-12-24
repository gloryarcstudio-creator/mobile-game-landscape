// Step U761: the little waves that lap the shore where the sandpipers and the sanderlings feed. The page lays a row of white boards along the edge of the wave; here one strip follows it: a bright
// torn lip in front, lace behind it and a thin film of water that runs back to the sea (Shaders/Lap, Runtime/LapView). This makes the strip.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Laps
    {
        public const int FINE = 4; public static readonly double[] BACK = { 0, .035, .09, 1 };       // pieces between two points of the edge; the rows of the strip, how far behind its front (the last: of the film's length)
        const double FRONT = .018, OVER = .007;        // the front lies so far before the edge, the strip so high over the ground

        // at: the edge of the wave, n places [x, z], one after another along the shore; back: how far the film reaches behind each; wx, wz: toward the water; ground: how high the ground or the water is
        // under a place. pos: x, y, z of each corner, way: how far along the shore, how far behind the front, how near the strip's middle (0 at its ends, 1 inside), the film's length there; tri: seen from above
        public static bool Strip(IList<double[]> at, int n, Func<int, double> back, double wx, double wz, Func<double, double, double> ground, List<double> pos, List<double> way, List<int> tri)
        {
            pos.Clear(); way.Clear(); tri.Clear(); if (n < 2) return false; double l = Math.Sqrt(wx * wx + wz * wz); if (l < 1e-9) return false; wx /= l; wz /= l; int rows = BACK.Length, all = (n - 1) * FINE + 1; double far = 0, px = 0, pz = 0;
            for (int k = 0; k < all; k++)
            {
                int i = Math.Min(n - 2, k / FINE); double u = k / (double)FINE - i, x = Curve(at, n, i, u, 0), z = Curve(at, n, i, u, 1), film = Math.Max(.1, back(i) + (back(i + 1) - back(i)) * u), end = Math.Min(1, 2.5 * Math.Min(k, all - 1 - k) / (all - 1.0) * Math.Min(1, n / 4.0) * 2); end *= end * (3 - 2 * end); if (k > 0) far += Math.Sqrt((x - px) * (x - px) + (z - pz) * (z - pz)); px = x; pz = z;
                for (int r = 0; r < rows; r++)
                {
                    double d = r == rows - 1 ? film : Math.Min(film * .9, BACK[r]), X = x + wx * (d - FRONT), Z = z + wz * (d - FRONT); pos.Add(X); pos.Add(ground(X, Z) + OVER); pos.Add(Z); way.Add(far); way.Add(d); way.Add(end); way.Add(film);
                }
                if (k == 0) continue; for (int r = 0; r + 1 < rows; r++) { int a = (k - 1) * rows + r, b = a + rows; Up(pos, tri, a, a + 1, b + 1); Up(pos, tri, a, b + 1, b); }
            }
            return true;
        }
        static void Up(List<double> p, List<int> tri, int a, int b, int c)
        {
            double y = (p[b * 3 + 2] - p[a * 3 + 2]) * (p[c * 3] - p[a * 3]) - (p[b * 3] - p[a * 3]) * (p[c * 3 + 2] - p[a * 3 + 2]); tri.Add(a); if (y >= 0) { tri.Add(b); tri.Add(c); } else { tri.Add(c); tri.Add(b); }
        }
        // a smooth line through the places
        static double Curve(IList<double[]> at, int n, int i, double u, int q)
        {
            double b = at[i][q], c = at[i + 1][q], a = i > 0 ? at[i - 1][q] : 2 * b - c, d = i + 2 < n ? at[i + 2][q] : 2 * c - b; return .5 * (2 * b + (c - a) * u + (2 * a - 5 * b + 4 * c - d) * u * u + (3 * b - a - 3 * c + d) * u * u * u);
        }
    }
}
