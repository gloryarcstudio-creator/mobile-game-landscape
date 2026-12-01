// The storks at the stork nests (step U158), the prototype's updateStorks in spring and summer: at each nest out of the fog
// (decor 42, the first sixty in cell order) one stork stands in the nest, slowly turning its head this way and that; its mate,
// by its own 36 s round (shifted by the cell's hash), is out for 22 s circling 2.4 round the nest and 1.8 above it, wings
// beating, and otherwise stands beside it; it rises and settles over a few seconds (a smoothstep), and stays home late in the
// evening. The first time a nest is in sight the chronicle notes the storks' arrival, with a message. Autumn's leaving the
// port has not (it is always summer). Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Storks
    {
        public const int N = 16, NEST = 42;    // STK_N, the stork nest's decor
        public const string CHRON = "stork1";  // «На гнездо прилетели аисты»
        public const string ARRIVED = "На гнездо прилетели аисты. Осенью они улетят на юг, а весной вернутся";
        public Func<double> Eve;               // eve
        public Func<string, bool> ChronOnce;
        public event Action<string, float> Toast;
        public readonly Dictionary<int, double> E = new Dictionary<int, double>();   // stE: how far each mate is up
        // this frame's storks standing (x, y, z, turn about y) and flying (x, y, z, turn about y, bank about z, wings' width)
        public readonly double[][] Stand = new double[N][], Fly = new double[N][];
        public int NStand, NFly;               // storkStand.count, storkFly.count
        readonly LandShape land; readonly Lands lands;
        readonly List<int> cells = new List<int>();

        public Storks(LandShape land, Lands lands)
        {
            this.land = land; this.lands = lands;
            for (int k = 0; k < N; k++) { Stand[k] = new double[4]; Fly[k] = new double[6]; }
        }

        // storkCells: the nests in cell order (refreshObjects keeps the first 60)
        public List<int> Cells()
        {
            cells.Clear();
            for (int c = 0; c < land.N && cells.Count < 60; c++) if (land.Obj[c] == NEST) cells.Add(c);
            return cells;
        }

        // updateStorks(dt, t)
        public void Update(double dt, double t)
        {
            int ns = 0, nf = 0;
            var L = Cells();
            if (L.Exists(c => !lands.Hidden(c)) && ChronOnce != null && ChronOnce(CHRON)) Toast?.Invoke(ARRIVED, 5.2f);
            double eve = Eve != null ? Eve() : 0;
            foreach (int c in L)
            {
                if (ns >= N - 1 || nf >= N - 1) break;
                if (lands.Hidden(c)) continue;
                int i = c % land.W, j = c / land.W;
                double cx = i + .5 + TerraMath.Wdx(i + .5, j + .5), cz = j + .5 + TerraMath.Wdz(i + .5, j + .5), y0 = land.CurY[c] + 1.39, hs = TerraMath.Hash(i + 7, j + 17);
                var S = Stand[ns++];
                S[0] = cx - .06; S[1] = y0; S[2] = cz; S[3] = hs * 6.283 + Math.Sin(t * .1 + hs * 5) * 1.2;
                bool fly = (t + hs * 36) % 36 < 22 && eve < .7;
                if (!E.TryGetValue(c, out double e)) e = fly ? 1 : 0;
                e += ((fly ? 1 : 0) - e) * Math.Min(1, dt * .5); E[c] = e;
                double s3 = e * e * (3 - 2 * e);
                double a = t * .35 + hs * 6.283, r = 2.4, fx = cx + Math.Sin(a) * r, fy = y0 + 1.8 + Math.Sin(t * .3 + hs) * .2, fz = cz + Math.Cos(a) * r, sx = cx + .09, sz = cz + .04;
                double x = sx + (fx - sx) * s3, y = y0 + (fy - y0) * s3, z = sz + (fz - sz) * s3;
                if (s3 > .35)
                {
                    var F = Fly[nf++];
                    F[0] = x; F[1] = y; F[2] = z; F[3] = Math.Atan2(Math.Cos(a), -Math.Sin(a)); F[4] = -.2; F[5] = .75 + .25 * Math.Abs(Math.Sin(t * 2.6 + hs * 4));
                }
                else
                {
                    var M = Stand[ns++];
                    M[0] = x; M[1] = y; M[2] = z; M[3] = hs * 6.283 + 2.2;
                }
            }
            NStand = ns; NFly = nf;
        }
    }
}
