// Step U688: the map or a list goes on a little after the finger has left it, and slows down. While the finger is down Held is told each frame how far it
// has moved, so that a finger that came to rest before it was lifted leaves nothing behind.
using System;

namespace TerraMir.Core
{
    public sealed class Fling
    {
        const double CATCH = 24, SLOW = 4.2;           // how soon the speed follows the finger; how soon it is lost, 1/s
        double vx, vy, least;
        public bool On { get; private set; }
        public double Speed => Math.Sqrt(vx * vx + vy * vy);

        public void Held(double dx, double dy, double dt)
        {
            On = false; if (dt <= 0) return;
            double k = 1 - Math.Exp(-dt * CATCH); vx += (dx / dt - vx) * k; vy += (dy / dt - vy) * k;
        }

        // the finger is lifted: slower than `slow` nothing happens, and it goes no faster than `fast` (units a second)
        public void Let(double slow, double fast)
        {
            double v = Speed; if (!(v > slow)) { Stop(); return; }
            if (v > fast) { vx *= fast / v; vy *= fast / v; }
            On = true; least = slow * .15;
        }

        public void Stop() { On = false; vx = vy = 0; }

        // how far it goes in dt; the way does not depend on how the time is cut into frames
        public bool Step(double dt, out double dx, out double dy)
        {
            dx = dy = 0; if (!On || dt <= 0) return false;
            double k = Math.Exp(-dt * SLOW), way = (1 - k) / SLOW; dx = vx * way; dy = vy * way; vx *= k; vy *= k;
            if (Speed < least) Stop();
            return true;
        }
    }
}
