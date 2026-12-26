// Step U907: the map can be tilted on a phone too. With the mouse the right button did that from the first version on; fingers could only turn and zoom, so nobody with a phone ever saw the hills of the
// home island stand up against the sea. Two fingers side by side that go up lay the view down, going down lift it again; a key does the same. The lower the view, the more stands in its way: the camera
// keeps over the ground, the roofs and the crowns under it and before it, and from far above it does not go down so low, where the far lands would only be a narrow strip.
using System;

namespace TerraMir.Core
{
    public sealed class Tilt
    {
        public const double USUAL = .72, LOW = .40, MOST = 1.45;                 // radians under the horizon: as the game begins, as the key lays it, the steepest
        const double RATE = .0042, IDLE = 9, LATE = 26, ALONG = 1.6, EVEN = .55;     // per point of the fingers' way; how far they go before it is clear what they mean, and at most; so much more up than aside; so little against each other
        double ax, ay, bx, by; bool told;
        public bool On { get; private set; }                                     // the fingers tilt the map, and do nothing else until they are lifted
        public void Begin() { On = told = false; ax = ay = bx = by = 0; }
        public void Not() { if (!On) told = true; }                              // they turn it already

        // how far both fingers have gone since the last time and how the second stands from the first, in points, y up; what is added to the pitch
        public double Turn(double dax, double day, double dbx, double dby, double x, double y)
        {
            if (told) return 0; if (On) return -(day + dby) / 2 * RATE; ax += dax; ay += day; bx += dbx; by += dby;
            double a = Math.Sqrt(ax * ax + ay * ay), b = Math.Sqrt(bx * bx + by * by), far = Math.Max(a, b); if (Math.Min(a, b) < IDLE) { if (far > LATE) told = true; return 0; }      // one finger may be late, but not for long
            bool up = ay * by > 0 && Math.Abs(ay) > ALONG * Math.Abs(ax) && Math.Abs(by) > ALONG * Math.Abs(bx), even = Math.Abs(ay - by) < EVEN * far, beside = Math.Abs(y) < 1.2 * Math.Abs(x);
            if (up && even && beside) { On = true; return 0; } told = true; return 0;
        }

        // the lowest view from so far away; half: half the camera's angle. The horizon stays over the picture's upper edge or right at it
        public static double Least(double dist, double half) => Math.Max(.34, half + .04) + .28 * Math.Max(0, Math.Min(1, (dist - 30) / 78));

        // how much higher than the plane the point is that a low view looks at: as the hill around it, the lower the view the more of it
        public static double Raise(double pitch, Func<double, double, double> ground, double x, double z, double plane)
        {
            double k = Math.Max(0, Math.Min(1, (USUAL - pitch) / (USUAL - LOW - .06))); if (k <= 0) return 0; double sum = 0; for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) sum += Math.Max(plane, ground(x + i * 1.4, z + j * 1.4)); return k * (sum / 9 - plane);
        }

        // the lowest pitch from `wish` up at which the camera is over all that stands around it and right before it; what the usual view does not clear is as it was. top: how high what stands within r of a
        // point as drawn reaches; at: the height of the point that the camera looks at
        const double STEP = .02, ROOM = 1.1, HEAD = .9; static readonly double[] AHEAD = { 1.6, 3.2, 4.8 };
        public static double Clear(Func<double, double, double, double> top, double tx, double at, double tz, double yaw, double dist, double wish)
        {
            for (double p = wish; p < USUAL; p += STEP)
            {
                double c = Math.Cos(p), s = Math.Sin(p), sx = Math.Sin(yaw), sz = Math.Cos(yaw); bool free = at + dist * s > top(tx + dist * c * sx, tz + dist * c * sz, ROOM) + HEAD;
                foreach (double d in AHEAD) if (free && d < dist * .6) { double l = dist - d; free = at + l * s > top(tx + l * c * sx, tz + l * c * sz, .5) + .25; }
                if (free) return p;
            }
            return Math.Max(wish, USUAL);
        }
    }
}
