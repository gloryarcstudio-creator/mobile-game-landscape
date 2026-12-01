// The moths round the lanterns on summer evenings (step U162), the prototype's updateMoths in summer: once the evening is past
// .55 (and not in rain heavier than .3) they gather over a second or two (mothK), six round each lantern out of the fog (the
// lanterns in cell order, 120 moths at most), each circling at its own pace and height, fluttering; they fade as the evening
// ends or the rain comes. Once they are fully out the chronicle notes them. The first twelve lanterns with moths are listed
// (mothPos, for the guide). Spring's late evenings the port has not (it is always summer). Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Moths
    {
        public const int N = 120;                // MOTH
        public const string CHRON = "moth1";     // «Летним вечером вокруг фонарей закружили мотыльки»
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public Func<string, bool> ChronOnce;
        public double K;                         // mothK: how far out they are (the points' opacity)
        public int Shown;                        // the draw range (0 when the points are hidden)
        public readonly double[][] At = new double[N][];                 // this frame's moths: x, y, z
        public readonly List<double[]> Pos = new List<double[]>();       // mothPos: the first twelve lanterns (x, y, z)
        readonly LandShape land; readonly Lands lands;
        readonly List<int> cells = new List<int>();

        public Moths(LandShape land, Lands lands)
        {
            this.land = land; this.lands = lands;
            for (int k = 0; k < N; k++) At[k] = new double[3];
        }

        // lampCells: the lanterns in cell order (refreshObjects keeps the first 240)
        public List<int> Cells()
        {
            cells.Clear();
            for (int c = 0; c < land.N && cells.Count < Evening.LAMP_MAX; c++) if (land.Obj[c] == Evening.T_LANTERN) cells.Add(c);
            return cells;
        }

        // updateMoths(dt, t): seasonNow is summer here
        public void Update(double dt, double t)
        {
            bool on = (Eve != null ? Eve() : 0) > .55 && !((RainK != null ? RainK() : 0) > .3);
            K += ((on ? 1 : 0) - K) * Math.Min(1, dt * .7); Pos.Clear();
            var L = Cells();
            if (K < .02 || L.Count == 0) { Shown = 0; return; }
            int n = 0;
            foreach (int c in L)
            {
                if (n >= N) break;
                if (lands.Hidden(c)) continue;
                int i = c % land.W, j = c / land.W;
                double x = i + .5 + TerraMath.Wdx(i + .5, j + .5), z = j + .5 + TerraMath.Wdz(i + .5, j + .5), y = land.CurY[c] + .88;
                if (Pos.Count < 12) Pos.Add(new[] { x, y, z });
                for (int k = 0; k < 6 && n < N; k++)
                {
                    int q = c * 7 + k * 13;
                    double a = t * (2.2 + (q % 5) * .35) * (k % 2 == 1 ? 1 : -1) + q, r = (.24 + .08 * Math.Sin(t * 1.3 + q)) * K;
                    var A = At[n++];
                    A[0] = x + Math.Cos(a) * r; A[1] = y + .1 * Math.Sin(t * 2.1 + q) + .02 * Math.Sin(t * 19 + q); A[2] = z + Math.Sin(a) * r;
                }
            }
            Shown = n;
            if (n > 0 && K > .6) ChronOnce?.Invoke(CHRON);
        }
    }
}
