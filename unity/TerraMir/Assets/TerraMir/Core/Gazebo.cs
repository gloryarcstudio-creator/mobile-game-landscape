// The gazebo (step U62), the prototype's gazFolk and updateGazebos' lantern without their sound. Up to four residents
// sit on its benches (10..19 s), two on each side facing in, and talk, swaying a little; the first talk goes into the
// chronicle (gaz1, in Core/Folk). Its lantern is lit once the evening has come far enough. In the rain residents hurry
// to it and fold their umbrellas: that comes with the weather. The places are in Core/Folk.
using System;

namespace TerraMir.Core
{
    public sealed class Gazebo
    {
        public const double LAMP_Y = .576;               // the lantern under the roof

        public Gazebo(Folk folk) { folk.GazFolk = GazFolk; }

        // gazFolk(f, dt, t)
        public void GazFolk(Folk.Person f, double dt, double t)
        {
            f.GzT += dt; f.RotX = Math.Sin(t * 1.3 + f.Ph) * .05;
        }

        // updateGazebos: the lantern glows once eve > .45
        public static bool Lit(double eve) => eve > .45;
    }
}
