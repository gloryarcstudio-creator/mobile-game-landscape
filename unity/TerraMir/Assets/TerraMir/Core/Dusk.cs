// The evening's light on the island U455 (step U678). The page's evening is the day with a warmer sun a fifth weaker, and the lit windows, the
// fireflies, the moon's path and the glowing sea have little to shine against. Here it goes on: the sun turns golden while the evening comes,
// then a blue dusk stays, clear enough to play in, and the gold comes back before the morning. e is the page's eve, 0..1.
using System;

namespace TerraMir.Core
{
    public static class Dusk
    {
        static double Gold(double e) => 4 * e * (1 - e);                       // most halfway
        static double Blue(double e) => Evening.Sstep(.35, 1, e);              // most when the evening has come

        // the colours, red, green, blue as the screen has them (sRGB): of the sun, of the sky's light, of the sky and the fog
        static readonly double[] SUN = { 1, .96, .86 }, SUN_G = { 1, .70, .42 }, SUN_B = { .60, .76, 1 }, SKY_G = { 1, .88, .78 }, SKY_B = { .62, .75, 1 }, AIR_B = { .37, .46, .70 };
        static double[] Mix(double[] a, double[] b, double[] c, double g, double d)
        {
            var r = new double[3]; for (int q = 0; q < 3; q++) { double v = a[q] + (b[q] - a[q]) * g; r[q] = v + (c[q] - v) * d; } return r;
        }
        static readonly double[] WHITE = { 1, 1, 1 };
        public static double[] Sun(double e) => Mix(SUN, SUN_G, SUN_B, Gold(e), Blue(e));
        public static double[] Hemi(double e) => Mix(WHITE, SKY_G, SKY_B, Gold(e), Blue(e));
        // how much is left of the day's sun and of the sky's light
        public static double SunK(double e) => (1 - .1 * Gold(e)) * (1 - .46 * Blue(e));
        public static double HemiK(double e) => (1 - .05 * Gold(e)) * (1 - .30 * Blue(e));
        // the sky as the page has it for the evening and the weather, on its way to the dusk's
        public static double[] Sky(double[] page, double e) { double d = Blue(e) * .9; return new[] { page[0] + (AIR_B[0] - page[0]) * d, page[1] + (AIR_B[1] - page[1]) * d, page[2] + (AIR_B[2] - page[2]) * d }; }
        // what the sea and the clouds, which have no light of their own in their shaders, lose of red, green and blue
        public static double[] Night(double e) { double d = Blue(e), g = Gold(e); return new[] { .56 * d, .06 * g + .48 * d, .14 * g + .32 * d }; }
        // step U975: the eye sees less colour then. The colour that the dusk's own light leaves, and how much of it: Shaders/Dusk.cginc
        static readonly double[] ROSE = { 1.05, .78, 1.20 }, MOON = { .58, .90, 1.62 };      // on the way from the gold to the blue everything would be grey: it goes by way of lilac
        public static double[] Moon(double e) { double d = Blue(e), a = 1 - (1 - d) * (1 - d); return new[] { ROSE[0] + (MOON[0] - ROSE[0]) * d, ROSE[1] + (MOON[1] - ROSE[1]) * d, ROSE[2] + (MOON[2] - ROSE[2]) * d, a }; }
    }
}
