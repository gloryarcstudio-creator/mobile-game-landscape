// The gazebo (step U62), the prototype's gazFolk and updateGazebos' lantern without their sound. Up to four residents
// sit on its benches (10..19 s), two on each side facing in, and talk, swaying a little; the first talk goes into the
// chronicle (gaz1, in Core/Folk). Its lantern is lit once the evening has come far enough. Step U80: in the rain
// (k > .3) idle residents hurry to it (Folk.SeekGaz) and fold their umbrellas, and stay while it rains (70 s at most).
// The places are in Core/Folk.
using System;

namespace TerraMir.Core
{
    public sealed class Gazebo : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const double LAMP_Y = .576;               // the lantern under the roof

        double chat;                                     // when a word is heard from it again
        readonly Folk folk;

        public Gazebo(Folk folk) { this.folk = folk; folk.GazFolk = GazFolk; }

        // gazFolk(f, dt, t)
        public void GazFolk(Folk.Person f, double dt, double t)
        {
            f.GzT += dt; f.RotX = Math.Sin(t * 1.3 + f.Ph) * .05;
            if (t >= chat && this.By(f.X, f.Z, 12, 40)) { chat = t + 2.5 + Voice.Luck() * 3; this.Beep(420 + Voice.Luck() * 200, .09, .004, "triangle", 520 + Voice.Luck() * 120); }   // gazChat
            if (folk.Wet(.3) && f.GzT < 70) f.Wait = Math.Max(f.Wait, 1.2);   // gazRain(): sitting out the rain
        }

        // updateGazebos: the lantern glows once eve > .45
        public static bool Lit(double eve) => eve > .45;
    }
}
