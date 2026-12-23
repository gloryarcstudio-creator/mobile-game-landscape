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

    public static class Voice
    {
        public static void Hiss(this IRustling who, double f, double to, double dur, double vol, double q = 3) { who.Rustle?.Invoke(f, to, dur, vol, q); }

        public static void Beep(this IVoiced who, double f, double dur, double vol, string wave = "sine", double to = 0, double delay = 0)
        {
            who.Tone?.Invoke(f, dur, vol, wave, to, delay);
        }
    }
}
