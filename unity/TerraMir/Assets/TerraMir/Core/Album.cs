// Step U715: the album of the notebook: where the photograph of a sight is taken from and how wide. A thing that is near is photographed along the way the
// player sees it, but from a few steps, so that no tree stands between; what is seen from afar (the moon, a rainbow, the balloon) from the player's own place.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Album
    {
        public const double HUGE = 14;                 // what is larger than this is not one thing
        const double THING = 1.1, STEPS = 6;           // the size where it is not known (a resident, a child); how far the camera stands, and more for a large thing

        const double LEAST = .75;                      // a butterfly
        const double PERSON = 1.9;                     // a resident at work is in the picture whole, whatever the thing in their hands

        // X, Y, Z: the camera's place; wide: so much of the land is in the picture; angle: the field of view, degrees; far: how far the picture reaches
        public struct Pose { public double X, Y, Z, Wide, Angle, Far; }

        public static Pose Of(double camX, double camY, double camZ, double x, double y, double z, double size, bool afar, bool people, double wide = 0)
        {
            double dx = camX - x, dy = camY - y, dz = camZ - z, d = Math.Max(1e-3, Math.Sqrt(dx * dx + dy * dy + dz * dz)), s = size > 0 ? size : THING; var p = new Pose();
            if (afar)
            {
                p.X = camX; p.Y = camY; p.Z = camZ; p.Wide = Math.Max(11, s * 1.7); p.Angle = Math.Min(46, Math.Max(15, Degrees(p.Wide, d))); p.Far = 300;
                return p;
            }
            double at = Math.Min(d, wide > 0 ? wide * 1.6 : STEPS + s); p.X = x + dx / d * at; p.Y = y + dy / d * at; p.Z = z + dz / d * at;
            p.Wide = wide > 0 ? wide : Math.Min(11, Math.Max(people ? PERSON : LEAST, s * 1.5 + .45)); p.Angle = Math.Min(60, Degrees(p.Wide, at)); p.Far = at + 45;
            return p;
        }

        // what is larger than the mesh it is known by: the waterspout with its cloud, the bear's rapids, the brooks
        static readonly Dictionary<string, double> WIDE = new Dictionary<string, double> { ["vsm282"] = 9, ["rainbarrel"] = 1.9, ["windmill"] = 5, ["waterwheel"] = 3, ["inn"] = 4, ["stable"] = 3.5, ["mist"] = 6, ["brk353"] = 7, ["rdn357"] = 3, ["brf368"] = 3, ["glowsea236"] = 8, ["dew232"] = 2.5 };
        public static int Wides => WIDE.Count;
        public static double WideOf(string key) => WIDE.TryGetValue(key, out double w) ? w : 0;

        static double Degrees(double wide, double at) => 2 * Math.Atan2(wide / 2, at) * 180 / Math.PI;
    }
}
