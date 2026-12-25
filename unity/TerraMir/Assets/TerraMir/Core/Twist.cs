// Step U849: two fingers on the map turn it as they would turn a sheet of paper. Fingers that only pinch or push also turn a little against each other,
// so the first degrees count for nothing.
using System;

namespace TerraMir.Core
{
    public sealed class Twist
    {
        public const double IDLE = 12 * Math.PI / 180, NEAR = 60;      // how far the fingers turn before the map does; fingers nearer to each other than this, in points, turn nothing
        double sum;
        public bool On { get; private set; }                          // the map goes with the fingers

        public void Begin() { On = false; sum = 0; }

        // d: how far the line between the fingers has turned on the ground since the last time, in radians; apart: between the fingers, in points; how far the map turns now
        public double Turn(double d, double apart)
        {
            if (double.IsNaN(d) || apart < NEAR) return 0; if (d > Math.PI) d -= 2 * Math.PI; else if (d < -Math.PI) d += 2 * Math.PI;
            if (Math.Abs(d) > 1) return 0;                            // the fingers have changed places
            if (On) return d; sum += d; if (Math.Abs(sum) < IDLE) return 0; On = true; return sum - Math.Sign(sum) * IDLE;
        }
    }
}
