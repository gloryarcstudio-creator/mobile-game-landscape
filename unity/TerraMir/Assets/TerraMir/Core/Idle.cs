// Step U879: a valley that is only looked at. The game stands open on the table, nobody touches it and the view stands still: thirty pictures a second do then, and the phone stays cooler and
// lasts longer. A finger, a key or a view that moves bring the sixty back with the next frame.
using System;

namespace TerraMir.Core
{
    public sealed class Idle
    {
        public const double PATIENCE = 15, SHORT = 5, STILL = .002;             // seconds without a touch before the pictures come more slowly; when the phone runs low or the player chose the economical picture; how far the view may drift in a frame and still stand
        double alone;
        public bool Rests { get; private set; }

        // one frame of dt seconds: touched by the player, the view went so far; saving: sooner. True: Rests has changed
        public bool Frame(double dt, bool touched, double moved, bool saving)
        {
            if (touched || moved > STILL) alone = 0; else alone += Math.Min(Math.Max(0, dt), 1);
            bool rests = alone >= (saving ? SHORT : PATIENCE); if (rests == Rests) return false; Rests = rests; return true;
        }
        public void Wake() { alone = 0; }
    }
}
