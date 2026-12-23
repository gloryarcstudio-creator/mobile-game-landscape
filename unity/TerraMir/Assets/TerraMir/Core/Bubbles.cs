// Soap bubbles (step U102), the prototype's bubs: a child playing with bubbles blows six at a time (blowBubbles), one
// every .2 s, each living 3..6.5 s; they drift with the wind and rise, and pop at the end of their life. Sixty at most,
// the oldest going first. The second blowing goes into the chronicle (bub1). updateBubbles moves them; Look gives the
// place and size it draws each one with (growing in over .35 s, shrinking the last .12 s, wobbling).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Bubbles : IHeard
    {
        public Action<double, double, double, string, double, double> Tone { get; set; }   // step U633
        public Func<double, double, double> Far { get; set; }
        public Func<double> Zoom { get; set; }
        public const int MAX = 60;
        public const string CHRON = "bub1";   // «Дети впервые пускали мыльные пузыри»
        public static readonly int[] COL = { 0xffd0ec, 0xc8f0ff, 0xfff0b8, 0xd0ffe0, 0xe8d8ff };   // BUB_COL

        public sealed class Bubble { public double X, Y, Z, Vx, Vy, Vz, T, D, L, S, Ph; public int Col; }

        public readonly List<Bubble> List = new List<Bubble>();
        public int N;                          // bubN: how many times bubbles were blown
        public Wind Wind;
        public Func<string, bool> ChronOnce;
        readonly Random rnd;

        public Bubbles(int seed = 102) { rnd = new Random(seed); }
        double R() => rnd.NextDouble();

        // blowBubbles(x, y, z)
        public void Blow(double x, double y, double z)
        {
            for (int k = 0; k < 6; k++)
            {
                if (List.Count >= MAX) List.RemoveAt(0);
                List.Add(new Bubble { X = x, Y = y, Z = z, Vy = .03, D = k * .2, L = 3 + R() * 3.5, S = .6 + R() * .8, Ph = R() * 6, Col = (int)(R() * 5) });
            }
            N++;
            if (N >= 2) ChronOnce?.Invoke(CHRON);
        }

        // updateBubbles: each waits its turn, then eases toward the wind and a slow rise (v540 has no winter to end them)
        public void Update(double dt)
        {
            double wa = Wind != null ? Wind.A : 0, ws = Wind != null ? Wind.S : .5, wx = Math.Sin(wa) * (.1 + ws * .3), wz = Math.Cos(wa) * (.1 + ws * .3);
            for (int q = List.Count - 1; q >= 0; q--)
            {
                var b = List[q];
                if (b.D > 0) { b.D -= dt; continue; }
                b.T += dt;
                if (b.T >= b.L) { if (this.By(b.X, b.Z, 8, 45) && Voice.Luck() < .3) this.Beep(1900, .03, .004); List.RemoveAt(q); continue; }
                b.Vx += (wx - b.Vx) * Math.Min(1, dt * .9); b.Vz += (wz - b.Vz) * Math.Min(1, dt * .9); b.Vy += (.07 - b.Vy) * Math.Min(1, dt * .5);
                b.X += b.Vx * dt; b.Z += b.Vz * dt; b.Y += b.Vy * dt;
            }
        }

        // the drawn bubble: false while it waits its turn
        public static bool Look(Bubble b, double t, out double x, out double y, out double z, out double sx, out double s)
        {
            x = y = z = sx = s = 0;
            if (b.D > 0) return false;
            double g = Math.Min(1, b.T / .35) * (b.T > b.L - .12 ? Math.Max(.05, (b.L - b.T) / .12 * 1.3) : 1), w = Math.Sin(t * 2.3 + b.Ph) * .03;
            x = b.X + w; y = b.Y + Math.Sin(t * 1.7 + b.Ph) * .02; z = b.Z - w;
            s = b.S * g; sx = s * (1 + Math.Sin(t * 6 + b.Ph) * .05);
            return true;
        }
    }
}
