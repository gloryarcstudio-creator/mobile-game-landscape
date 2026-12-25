using System;

namespace TerraMir.Core
{
    // Step U874: the valley answers the finger. What has just been touched moves for a second: a tree sways, a bush shivers, an animal hops, a bench gives a little under the hand. One thing at a time.
    public sealed class Answer
    {
        public enum How { None, Sway, Shiver, Hop, Give }
        public How What { get; private set; }
        public double X, Y, Z, Size; public double T { get; private set; }      // its foot; how large it is
        public bool On => What != How.None;

        public void Begin(How what, double x, double y, double z, double size) { What = what; X = x; Y = y; Z = z; Size = size; T = 0; }
        public void Stop() => What = How.None;
        public static double Long(How what) => what == How.Sway ? 1.9 : what == How.Shiver ? .9 : what == How.Hop ? .62 : .5;
        public void Update(double dt) { if (!On) return; T += dt; if (T >= Long(What)) What = How.None; }

        // so far it leans to the side, radians
        public double Lean => What == How.Sway ? .075 * Rest(2.4) * Math.Sin(T * 9.5) : What == How.Shiver ? .10 * Rest(4) * Math.Sin(T * 27) : 0;
        // so high it is off the ground: two hops, the second a small one. An elephant hardly leaves it
        const double FIRST = .30, SECOND = .22;
        public double Lift { get { if (What != How.Hop) return 0; double h = Math.Min(.13, .30 * Size) / Math.Max(1, Size * Size * 1.4); return T < FIRST ? h * Math.Sin(Math.PI * T / FIRST) : T < FIRST + SECOND ? .4 * h * Math.Sin(Math.PI * (T - FIRST) / SECOND) : 0; } }
        // so tall it is, 1 as ever; what it loses in height it gains in width
        public double Tall { get { if (What == How.Give) return 1 - .09 * Rest(5) * Math.Sin(T * 17); if (What != How.Hop) return 1; double land = T - FIRST; return 1 + (T < FIRST ? .07 * Math.Sin(Math.PI * T / FIRST) : land < .14 ? -.11 * Math.Sin(Math.PI * land / .14) : 0); } }
        public double Wide => 1 / Math.Sqrt(Tall);
        // it dies away and is quite still at the end
        double Rest(double k) { double left = 1 - T / Long(What); return Math.Exp(-k * T) * Math.Min(1, left * 4); }
    }
}
