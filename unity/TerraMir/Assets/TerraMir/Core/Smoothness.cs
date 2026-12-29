// Step U736: a game that watches its own pace. Phones differ, and a picture that jerks is worse than one a little less sharp: while the frames come too slowly, one thing after another is
// made cheaper (Easing). After each the pace is measured again: what has not helped is given back, since then the phone waits for something else. What helped is remembered for the next start.
// When nothing is left and sixty pictures a second are still out of reach, an even thirty is better than a wandering forty.
using System;

namespace TerraMir.Core
{
    [Flags] public enum Easing { None = 0, Sharp = 1, Shadows = 2, Plain = 4, Sharper = 8, Calm = 16, Lean = 32 }      // the picture 15 % smaller; short coarse shadows; no colour pass; 30 % smaller; thirty frames a second; models drawn with fewer triangles (step U1071)

    public sealed class Smoothness
    {
        public const double SLOW = .0215, WINDOW = 4, SETTLE = 1.5, START = 10, JUMP = .25, HELPS = .95, STEADY = .031, AGAIN = 240;    // seconds: a frame that is too slow (under 47 a second); how long is measured; not measured after a
                                                                                                             // change and after the start; a frame longer than this is a stop, no pace; how much better a change must make it; from which pace on
                                                                                                             // thirty a second are kept anyway; after which time what did not help is tried once more
        static readonly Easing[] ORDER = { Easing.Lean, Easing.Sharp, Easing.Shadows, Easing.Plain, Easing.Sharper };
        public Easing Taken { get; private set; }
        public double Pace { get; private set; }                               // seconds a frame in the last window, 0 before the first
        public int PerSecond => Pace > 0 ? (int)Math.Round(1 / Pace) : 0;
        public double Scale => (Taken & Easing.Sharper) != 0 ? .7 : (Taken & Easing.Sharp) != 0 ? .85 : 1;       // of the picture's sides
        Easing useless, trying; double before, wait = START, sum, idle; int n, slow; bool again;

        public Smoothness(Easing taken = Easing.None) { Taken = taken; }

        // the game was in the background, or a sheet covered it: measure anew
        public void Rest() { sum = 0; n = 0; wait = Math.Max(wait, SETTLE); }

        // one frame of dt seconds; true: Taken has changed
        public bool Frame(double dt)
        {
            if (dt <= 0) return false; idle += Math.Min(dt, 1); if (wait > 0) { wait -= Math.Min(dt, JUMP); return false; } if (dt > JUMP) return false;
            sum += dt; n++; if (sum < WINDOW) return false; Pace = sum / n; sum = 0; n = 0;
            if (trying != Easing.None)
            {
                var was = trying; trying = Easing.None; if (Pace <= before * HELPS) { slow = Pace > SLOW ? 1 : 0; return false; }
                Taken &= ~was; useless |= was; wait = SETTLE; slow = 1; return true;
            }
            if ((Taken & Easing.Calm) != 0 || Pace <= SLOW) { slow = 0; return false; }
            if (++slow < 2) return false;                                      // one slow window may be anything
            foreach (var step in ORDER) if (((Taken | useless) & step) == 0 && (step != Easing.Sharper || (Taken & Easing.Sharp) != 0)) { before = Pace; trying = step; Taken |= step; wait = SETTLE; return true; }
            if (Pace < STEADY) { Taken |= Easing.Calm; wait = SETTLE; return true; }
            if (!again && useless != Easing.None && idle > AGAIN) { again = true; useless = Easing.None; slow = 0; } return false;
        }
    }
}
