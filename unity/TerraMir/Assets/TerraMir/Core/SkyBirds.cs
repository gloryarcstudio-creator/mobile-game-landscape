// The birds high over the village (step U169), the prototype's updateBirds: five dark birds wheel round a point that drifts
// slowly about (13, 12), each circle a little wider and higher than the one before, rolling a little and beating their wings;
// in rain they climb away and shrink out of sight (wholly at .5). Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class SkyBirds
    {
        public const int N = 5;                  // BIRD_N
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<double> Roost;               // step U795: how far the evening has sent them to roost, or null
        public double Hide;                      // how far gone in the rain (0 to 1)
        public readonly double[][] At = new double[N][];   // each bird: where (x, y, z), the turn about y, the roll, the scale (x, y, z)

        public SkyBirds() { for (int k = 0; k < N; k++) At[k] = new double[8]; }

        // updateBirds(t)
        public void Update(double t)
        {
            Hide = Math.Min(1, Math.Max(0, (RainK != null ? RainK() : 0) * 2)); if (Roost != null) Hide = Math.Max(Hide, Math.Min(1, Roost()));
            double cx = 13 + Math.Sin(t * .021) * 9, cz = 12 + Math.Cos(t * .017) * 4;
            for (int k = 0; k < N; k++)
            {
                double a = t * .33 + k * .42, r = 6.5 + k * .45, fl = .45 + .55 * Math.Abs(Math.Sin(t * 7 + k * 1.7));
                var A = At[k];
                A[0] = cx + Math.Cos(a) * r + Math.Sin(k * 2.1) * .8; A[1] = 6 + Math.Sin(t * .5 + k) * .35 + k * .12 + Hide * 5; A[2] = cz + Math.Sin(a) * r * .7;
                A[3] = -a; A[4] = Math.Sin(t * 1.3 + k) * .15;
                A[5] = Math.Max(fl * (1 - Hide), .0001); A[6] = A[7] = Math.Max(1 - Hide, .0001);
            }
        }
    }
}
