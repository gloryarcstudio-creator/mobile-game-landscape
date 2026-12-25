using System;

namespace TerraMir.Core
{
    // Step U874: the yellow ring around what was touched lies on the land. It was a flat disc at the height of its cell, so on a slope half of it was under the grass and what was left seemed to lie
    // around something else. Up in the air (a bird) and over deep water it stays flat,
    // and it climbs no terrace: so much steeper than BEND and it goes into the wall as before.
    public static class GroundRing
    {
        public const int N = 40; public const double INNER = 1.18, OUTER = 1.36, OVER = .06, NEAR = .45, BEND = .3;

        // The heights of the points of the ring over its middle, inner and outer in turn, N + 1 of each; x, z: where it is on the drawn map, y: how high; false: it lies flat.
        public static bool Lay(LandShape land, double x, double y, double z, double size, double[] over)
        {
            double Ground(double px, double pz) => Math.Max(land.Underfoot(px, pz), LandShape.WATER);
            bool lies = land.ArtRevision >= 455 && Math.Abs(Ground(x, z) - y) < NEAR;
            for (int q = 0; q <= N; q++)
            {
                double a = q * 2 * Math.PI / N, c = Math.Cos(a) * size, s = Math.Sin(a) * size;
                for (int k = 0; k < 2; k++) { double r = k == 0 ? INNER : OUTER; over[2 * q + k] = OVER + (lies ? Math.Max(-BEND, Math.Min(BEND, Ground(x + r * c, z + r * s) - y)) : 0); }
            }
            return lies;
        }
    }
}
