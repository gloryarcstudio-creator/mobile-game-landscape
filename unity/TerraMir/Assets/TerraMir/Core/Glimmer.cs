// Step U797: a lamp by the sea is seen a second time, on the water. Small waves draw its picture out into a trembling path toward the one who looks. Here is where the path lies, how long and wide it is, and whether
// the lamp is seen from there at all; Shaders/Glimmer draws the water in it.
using System;

namespace TerraMir.Core
{
    public static class Glimmer
    {
        public const double SEA = LandShape.WATER, LOW = .12, FAR = 3.4;         // a flame lower than LOW over the water has no path; the path of a high one is not longer than FAR

        // where the water mirrors a lamp for an eye: the same angle down to it and up from it
        public static bool Spot(double x, double y, double z, double ex, double ey, double ez, out double sx, out double sz, out double dx, out double dz)
        {
            double h = y - SEA, high = ey - SEA; sx = x; sz = z; dx = dz = 0; if (h < LOW || high < .5) return false; double k = h / (h + high), wx = ex - x, wz = ez - z, far = Math.Sqrt(wx * wx + wz * wz); if (far < 1e-6) return false;
            sx = x + wx * k; sz = z + wz * k; dx = wx / far; dz = wz / far; return true;
        }
        public static double Long(double h) => Math.Min(FAR, .55 + 1.05 * h);         // from the lamp's picture toward the eye; away from it the path is half as long
        public static double Wide(double h) => .12 + .04 * Math.Min(4, h);          // half its width
        public const double BACK = .5;

        // how much of the path is there: the share of its water that is open sea, 0 when the land stands between the lamp and the water. ground: how high it is
        public static double Open(double x, double y, double z, double sx, double sz, double dx, double dz, Func<double, double, double> ground)
        {
            for (double t = .30; t < .95; t += .2) if (ground(x + (sx - x) * t, z + (sz - z) * t) > y + (SEA - y) * t + .06) return 0;
            double far = Long(y - SEA), sea = 0; for (int k = -1; k < 4; k++) { double f = k < 0 ? -BACK * .6 : k * .24; if (ground(sx + dx * far * f, sz + dz * far * f) < SEA - .05) sea += k < 0 ? .1 : .3 - .05 * k; } return Math.Min(1, sea);
        }

        // Step U935: how bright a lamp is on the water so many metres from it. One high up in the village laid as bright a pillar before the pier as the pier's own lantern, and nobody could see where it came from.
        public const double NEAR = 1.6, HALF = 2.4;      // so far it is whole; so much further it is half
        public static double Carry(double run) { double q = Math.Max(0, run - NEAR) / HALF; return 1 / (1 + q * q); }

        // The panes of a lighthouse are lit by its one lamp: all that lies so close to it is that lamp, not four more pillars in the same place.
        public static bool Within(System.Collections.Generic.IReadOnlyList<double[]> towers, double x, double z) { for (int k = 0; k < towers.Count; k++) { double dx = towers[k][0] - x, dz = towers[k][2] - z; if (dx * dx + dz * dz < .75 * .75) return true; } return false; }

        // how a pane is seen on the water from there: from its front well, from behind not at all
        public static double Facing(double nx, double nz, double dx, double dz) => nx == 0 && nz == 0 ? 1 : Math.Max(0, Math.Min(1, (nx * dx + nz * dz) * 1.6));
    }
}
