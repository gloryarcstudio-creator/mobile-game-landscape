// The bats over the town hall on summer evenings (step U160), the prototype's updateBats: once the evening is past .55 (and
// not in rain over .3), six bats drop in from above (fading in over a few seconds) and flit in figures of eight 2.3 wide and
// 1.2 deep round the hall, 2.5 above its ground, jittering, banking and beating their wings fast; when the evening ends or
// the rain comes they rise and fade. Once they are all in, the chronicle notes them. Looks only: nothing is saved.
using System;

namespace TerraMir.Core
{
    public sealed class Bats
    {
        public const int N = 6;                 // BAT_N
        public const string CHRON = "bat1";     // «Летним вечером над ратушей закружили летучие мыши»
        public Func<double> Eve;                // eve
        public Func<double> RainK;              // weather.k while it rains, else 0
        public Func<string, bool> ChronOnce;
        public double K;                        // batK
        public int Shown;                       // batMesh.count
        // this frame's bats: where (x, y, z), the turn about y, the bank about z, the wings' width (scale x); the size is K
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly int hallI, hallJ;

        public Bats(LandShape land, int hallI, int hallJ)
        {
            this.land = land; this.hallI = hallI; this.hallJ = hallJ;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // updateBats(dt, t): seasonNow is summer here; buildings[0] is the hall
        public void Update(double dt, double t)
        {
            bool on = hallI >= 0 && (Eve != null ? Eve() : 0) > .55 && !((RainK != null ? RainK() : 0) > .3);
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .6);
            if (K < .02 || hallI < 0) { Shown = 0; return; }
            int c0 = land.Idx(hallI, hallJ);
            double cx = hallI + 1 + TerraMath.Wdx(hallI + 1, hallJ + 1), cz = hallJ + 1 + TerraMath.Wdz(hallI + 1, hallJ + 1), cy = land.CurY[c0] + 2.5;
            for (int k = 0; k < N; k++)
            {
                double a = t * (1 + k * .13) + k * 1.7;
                var A = At[k];
                A[0] = cx + Math.Sin(a) * 2.3 + Math.Sin(t * 3.3 + k * 2.1) * .35;
                A[1] = cy + Math.Sin(t * 1.7 + k * 1.3) * .45 + (1 - K) * 5;
                A[2] = cz + Math.Sin(2 * a) * 1.2 + Math.Cos(t * 2.7 + k) * .3;
                A[3] = Math.Atan2(Math.Cos(a) * 2.3, 2 * Math.Cos(2 * a) * 1.2); A[4] = Math.Sin(t * 2 + k) * .3;
                A[5] = .3 + .7 * Math.Abs(Math.Sin(t * 17 + k * 1.3));
            }
            Shown = N;
            if (K > .9) ChronOnce?.Invoke(CHRON);
        }
    }
}
