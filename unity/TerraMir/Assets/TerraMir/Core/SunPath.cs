// Step U870: the sun goes over the sky. It stood still all day, so the shadows never moved and the evening's light came from as high as at noon. Now shadows are long in the morning, short at noon and long
// again when the light turns gold (Core/Dusk); while the blue of the dusk lasts, the light, now the moon's, wanders back to where the sun will rise. At noon it stands where it has always stood. It stays on
// the near side of the island, so what the camera sees is always lit, and never jumps. t: Time.time, as for Evening.At.
using System;

namespace TerraMir.Core
{
    public static class SunPath
    {
        const double RISE = -.05, SET = .65;                                   // of the day: where Evening.At is halfway, and the light at its most golden
        const double FROM = 30, TO = 76.26, LOW = 30, NOON = 26.31, MOON = 20; // degrees: from the south to the west; how high it is at least, and how much higher at noon and in the middle of the night

        static double Arch(double u) => 1 - Math.Pow(1 - Math.Sin(Math.PI * u), 1.5);
        static void Where(double t, out double way, out double high)
        {
            double p = t / Evening.DAY_LEN; p -= Math.Floor(p); if (p > 1 + RISE) p -= 1; double u = (p - RISE) / (SET - RISE);
            if (u <= 1) { way = FROM + (TO - FROM) * u; high = LOW + NOON * Arch(u); } else { u = (p - SET) / (1 + RISE - SET); way = TO + (FROM - TO) * u; high = LOW + MOON * Arch(u); }
        }
        public static double Height(double t) { Where(t, out _, out double h); return h; }

        // the way to the light, one long, in the world as drawn: x to the east, y up, z to the north
        public static double[] At(double t)
        {
            Where(t, out double w, out double h); w *= Math.PI / 180; h *= Math.PI / 180; return new[] { -Math.Sin(w) * Math.Cos(h), Math.Sin(h), -Math.Cos(w) * Math.Cos(h) };
        }
        // a low sun gives the ground less: the light is made up for most of it, or every morning would be a dull one
        public static double Makes(double t) => Over(Math.Sin(Height(t) * Math.PI / 180));
        public static double Over(double up) => Math.Pow(Math.Sin((LOW + NOON) * Math.PI / 180) / up, .7);      // up: how high the way to the light goes, as At has it

        // step U904: the light of a photograph is chosen, whatever the hour: when of the day the light stands so (0 the day, about .4 the sunset, 1 the night)
        public const double SUNSET = .4;
        public static double When(double light) => Evening.DAY_LEN * (light < .2 ? .3 : light < .7 ? .64 : .79);
    }
}
