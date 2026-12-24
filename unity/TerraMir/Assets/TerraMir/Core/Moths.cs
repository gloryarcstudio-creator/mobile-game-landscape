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
        public readonly double[] Way = new double[N], Beat = new double[N];      // step U792: where it flies, and how high its wings are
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

        // step U792: a moth has wings; it was a white dot. The right half of it: the fore and the hind wing, pale, with a brown band and an eye, and half of the furry body. It flies toward +z.
        public static void Half(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); double[] pale = { .93, .84, .62 }, band = { .52, .33, .15 }, edge = { .74, .58, .34 }, fur = { .80, .66, .42 };
            Trinkets.Sheet(m, 6, 5, (u, v) => new[] { .003 + .046 * u, .0015 + .004 * Math.Sin(Math.PI * u), .013 + .012 * u - v * (.010 + .024 * Math.Pow(u, .7)) + .004 * Math.Sin(Math.PI * v) * u }, (u, v) => u > .93 ? edge : u > .60 && u < .76 ? band : pale, .9);
            Trinkets.Sheet(m, 5, 5, (u, v) => { double w = -.25 - 1.25 * v, r = (.030 + .005 * Math.Sin(Math.PI * v)) * u; return new[] { .002 + Math.Cos(w) * r, -.0005 + .002 * u, .000 + Math.Sin(w) * r }; }, (u, v) => u > .9 ? edge : u > .55 && u < .74 && v > .3 && v < .8 ? band : pale, .9);
            Trinkets.Sheet(m, 6, 4, (u, v) => { double w = Math.PI * (v - .5), r = .0062 * Math.Sqrt(Math.Max(0, Math.Sin(Math.PI * (.04 + .92 * u)))); return new[] { Math.Cos(w) * r, Math.Sin(w) * r + .001, .020 - .042 * u }; }, (u, v) => fur, .9);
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
                    Way[n] = a + (k % 2 == 1 ? 1 : -1) * Math.PI / 2; Beat[n] = .25 + .85 * Math.Sin(t * (23 + q % 4) + q); var A = At[n++];
                    A[0] = x + Math.Cos(a) * r; A[1] = y + .1 * Math.Sin(t * 2.1 + q) + .02 * Math.Sin(t * 19 + q); A[2] = z + Math.Sin(a) * r;
                }
            }
            Shown = n;
            if (n > 0 && K > .6) ChronOnce?.Invoke(CHRON);
        }
    }
}
