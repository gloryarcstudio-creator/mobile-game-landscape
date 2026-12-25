using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    // Step U874: what falls out of a tree that has been touched (Core/Answer): a handful of its leaves, needles of a fir, petals of an apple tree, a little snow. They sway down, lie a moment and are gone.
    public sealed class Shedding
    {
        public const int MAX = 40; const double LIES = 1.1, GOES = .5;
        public sealed class Leaf { public double X, Y, Z, X0, Z0, Ground, Fall, Phase, Turn, T, Down = -1, Size; public float R, G, B; public double Scale => Down < 0 ? Math.Min(1, T * 8) : Math.Max(0, Math.Min(1, 1 - (Down - LIES) / GOES)); }
        public readonly List<Leaf> List = new List<Leaf>();
        readonly Random luck = new Random(874);

        // linear colours, size and how fast they come down; null: nothing falls from a palm
        static double[] Of(string kind) => kind switch
        {
            "birch" => new[] { .44, .55, .09, .8, .42 }, "fir" => new[] { .06, .22, .09, .55, .75 }, "rock" => new[] { .06, .22, .09, .55, .75 }, "snow" => new[] { .86, .92, .97, .6, .5 },
            "jungle" => new[] { .10, .36, .05, 1.1, .5 }, "blossom" => new[] { .95, .60, .68, .65, .34 }, "sand" => null, _ => new[] { .27, .50, .06, 1.0, .45 }
        };
        public int Shed(string kind, double x, double z, double ground, double tall, int count)
        {
            var o = Of(kind); if (o == null) return 0; int n = 0; double R() => luck.NextDouble();
            for (; n < count && List.Count < MAX; n++)
            {
                double a = R() * Math.PI * 2, r = .12 + .32 * Math.Sqrt(R()), shade = .8 + .4 * R(); if (kind == "fir" || kind == "rock") r *= .8;
                List.Add(new Leaf { X0 = x + r * Math.Cos(a), Z0 = z + r * Math.Sin(a), Y = ground + tall * (.5 + .4 * R()), Ground = ground + .02, Fall = o[4] * (.8 + .4 * R()), Phase = R() * 6.28, Turn = R() * 6.28, Size = o[3] * (.8 + .4 * R()), R = (float)(o[0] * shade), G = (float)(o[1] * shade), B = (float)(o[2] * shade) });
            }
            return n;
        }
        // height: of the land under a place
        public void Update(double dt, Func<double, double, double> height)
        {
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var q = List[k]; q.T += dt; if (q.Down >= 0) { q.Down += dt; if (q.Down > LIES + GOES) List.RemoveAt(k); continue; }
                double w = Math.Min(1, q.T * 1.5) * .13; q.X = q.X0 + w * Math.Sin(q.T * 2.6 + q.Phase); q.Z = q.Z0 + w * Math.Cos(q.T * 2.1 + q.Phase * 1.7); q.Y -= q.Fall * dt * (.7 + .3 * Math.Abs(Math.Cos(q.T * 2.6 + q.Phase)));
                double g = Math.Max(height(q.X, q.Z), LandShape.WATER) + .02; if (q.Y <= g) { q.Y = g; q.Down = 0; }
            }
        }
    }
}
