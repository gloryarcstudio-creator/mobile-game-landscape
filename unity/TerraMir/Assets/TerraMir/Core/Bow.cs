using System;

namespace TerraMir.Core
{
    // Step U902: the campaign's rainbow. The page stands a ring of paint, seven cells high, among the houses: it cuts through them and covers their colours. A real one is light in the air between the eye
    // and the land, as wide as the view from near and from afar: so the arc spans the picture over the place where it came, its light is added to what is behind, the bow is narrow, it is a little
    // brighter inside, and a second pale one with its colours the other way round stands outside.
    public static class Bow
    {
        public const double INNER = .86, SECOND = 1.17, LAST = 1.31, GLOW = .45, STRENGTH = .62, PAINT = .6;     // radii, the bow's outer rim being 1; how strong the light is and how much of what is behind it hides
        public const double SKY = .8;                       // how strong on a walk, before the bright sky
        public const int SEG = 72, RINGS = 43;
        // on a walk it stands so far away, its outer rim so high over the horizon (radians) and so wide
        public const double FAR = 70, TOP = .17, WIDE = .42;

        // the light (linear r, g, b) so far from the middle, at the angle th round it (0 and π: level with the middle)
        public static double[] Light(double r, double th)
        {
            var c = new double[3]; double ends = TerraMath.Clamp(Math.Sin(th) * 2.2, 0, 1), u = (r - INNER) / (1 - INNER);
            if (u > 0 && u < 1) Add(c, u, Math.Pow(Math.Sin(u * Math.PI), .8) * ends);
            double v = (r - SECOND) / (LAST - SECOND); if (v > 0 && v < 1) Add(c, 1 - v, Math.Sin(v * Math.PI) * .2 * ends);
            double w = TerraMath.Clamp((r - GLOW) / (INNER + .05 - GLOW), 0, 1); if (r < 1) { double g = .07 * w * w * TerraMath.Clamp((1 - r) / (.95 - INNER), 0, 1) * ends; for (int k = 0; k < 3; k++) c[k] += g; }
            return c;
        }
        static void Add(double[] c, double u, double a)
        {
            double f = u * (Rainbow.BAND.Length - 1); int q = Math.Min(Rainbow.BAND.Length - 2, (int)f); var m = Evening.Mix(Rainbow.BAND[q], Rainbow.BAND[q + 1], f - q); for (int k = 0; k < 3; k++) c[k] += m[k] * a;
        }

        // seen from above, for every step of distance: the radius of the outer rim and how far its middle is over the place (below it: less than 0). tall: the tangent of half the view's height, aspect: width to height
        public static void Span(double tall, double aspect, out double radius, out double middle) { radius = .92 * tall * Math.Max(aspect, .9); middle = .72 * tall - radius; }
    }
}
