// The voices of the animals and of the older scenes (step U630). A scene that sounds in the prototype has a Tone hook, the page's tone(f, dur, vol, type,
// end f, delay), and calls Beep() where the page calls tone(). Runtime/SoundView gives the hook the game's synthesizer; in the tests it is null.
// Beep takes its numbers ready made: a chance drawn for a pitch is drawn whether anyone listens or not, as on the page.
using System;

namespace TerraMir.Core
{
    public interface IVoiced
    {
        Action<double, double, double, string, double, double> Tone { get; set; }
    }

    // the page's scyNoise(f, end f, dur, vol, q): splashes and rustles
    public interface IRustling
    {
        Action<double, double, double, double, double> Rustle { get; set; }
    }

    // a scene that knows no camera of its own is told how far a place is from the view's centre and how far the camera stands (step U633)
    public interface IHeard : IVoiced
    {
        Func<double, double, double> Far { get; set; }
        Func<double> Zoom { get; set; }
    }

    public static class Voice
    {
        static readonly Random luck = new Random(633);

        // a chance of the sounds' own: the residents' older scenes draw none for their sounds, so that they go on as they did
        public static double Luck() => luck.NextDouble();

        // whether the place is within r of the view's centre with the camera nearer than zoom, and anyone listens
        public static bool By(this IHeard who, double x, double z, double r, double zoom) => who.Tone != null && who.Far != null && who.Zoom != null && who.Far(x, z) < r && who.Zoom() < zoom;

        // nearCam(c)
        public static bool ByCell(this IHeard who, LandShape land, int c) => who.By(c % land.W + .5, c / land.W + .5, 12, 40);

        public static void Hiss(this IRustling who, double f, double to, double dur, double vol, double q = 3) { who.Rustle?.Invoke(f, to, dur, vol, q); }

        public static void Beep(this IVoiced who, double f, double dur, double vol, string wave = "sine", double to = 0, double delay = 0)
        {
            who.Tone?.Invoke(f, dur, vol, wave, to, delay);
        }
    }
}
