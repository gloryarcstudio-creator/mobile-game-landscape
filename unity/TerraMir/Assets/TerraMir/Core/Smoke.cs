// Smoke (step U65), the prototype's smoke puffs (smokeAt and updateSmoke's drift): forty puffs at most, each rising
// .34 a second, drifting with the wind (and a little east), growing and then fading out over its life. The outdoor oven
// puffs it now; the chimneys come with the houses' looks.
using System;

namespace TerraMir.Core
{
    public sealed class Smoke
    {
        public const int SMOKE_N = 40;

        public sealed class Puff { public double A = 9, L = 1, X, Y, Z; }   // its age and life, where it is

        public readonly Puff[] List = new Puff[SMOKE_N];
        public Wind Wind;
        int next;                                        // smokeI

        public Smoke() { for (int k = 0; k < SMOKE_N; k++) List[k] = new Puff(); }

        // smokeAt(x, y, z, l): the oldest puff starts again here
        public void At(double x, double y, double z, double l = 2.2)
        {
            var p = List[next = (next + 1) % SMOKE_N];
            p.A = 0; p.L = l; p.X = x; p.Y = y; p.Z = z;
        }

        // updateSmoke: the puffs rise and drift
        public void Update(double dt)
        {
            double a = Wind != null ? Wind.A : 0, s = Wind != null ? Wind.S : .5;
            foreach (var p in List)
            {
                if (p.A >= p.L) continue;
                p.A += dt; p.Y += dt * .34; p.X += dt * (.03 + Math.Sin(a) * s * .22); p.Z += dt * Math.Cos(a) * s * .22;
            }
        }

        // how big a puff is drawn: growing, then shrinking away at the end of its life (0: gone)
        public static double Scale(Puff p)
        {
            if (p.A >= p.L) return 0;
            double u = p.A / p.L;
            return Math.Max(0, (.5 + u * 1.3) * Math.Min(1, (1 - u) * 2.4));
        }
    }
}
