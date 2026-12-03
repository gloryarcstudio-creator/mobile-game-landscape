// The sparrows at the bird feeders (step U170), the prototype's updateFeeders in summer: at each feeder out of the fog (decor 41,
// the first sixty in cell order; eight feeders at most, three places each) two brown birds come and go by their own rounds
// (each there 40% of its round, shifted by the cell's hash): one flies in from 1.4 away along an arc and settles on the rail
// (a smoothstep), hopping to a new spot now and then and pecking; it flies off again at night (the evening past .7) or in
// heavy rain (over .5). The third place, and the red and yellow winter birds, are winter's. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Feeders
    {
        public const int N = 24, FEEDER = 41;    // FB_N, the bird feeder's decor
        public const int SUMMER = 0x9a7a55;      // FB_SUM, the summer birds' tint
        static readonly double[][] SPOT = { new[] { -.07, .15, .625 }, new[] { .07, .16, .625 }, new[] { 0, -.02, .855 } };   // FB_SPOT
        public Func<double> Eve;                 // eve
        public Func<double> RainK;               // weather.k while it rains, else 0
        public bool ReducedMotion;               // reducedMotion: no pecking
        public readonly Dictionary<int, double> E = new Dictionary<int, double>();   // fbE: how far each bird has come in (cell * 4 + place)
        public int Shown;                        // fbMesh.count
        public readonly double[][] At = new double[N][];   // each bird: where (x, y, z), the peck (about x), the turn (about y), the width
        readonly LandShape land; readonly Lands lands; readonly Folk folk;
        readonly List<int> cells = new List<int>();

        public Feeders(LandShape land, Lands lands, Folk folk)
        {
            this.land = land; this.lands = lands; this.folk = folk;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // feedCells: the feeders in cell order (refreshObjects keeps the first 60)
        public List<int> Cells()
        {
            cells.Clear();
            for (int c = 0; c < land.N && cells.Count < 60; c++) if (land.Obj[c] == FEEDER) cells.Add(c);
            return cells;
        }

        // updateFeeders(dt, t), summer
        public void Update(double dt, double t)
        {
            int n = 0;
            bool night = (Eve != null ? Eve() : 0) > .7 || (RainK != null ? RainK() : 0) > .5;
            foreach (int c in Cells())
            {
                if (n + 3 > N) break;
                if (lands.Hidden(c)) continue;
                int i = c % land.W, j = c / land.W;
                double cx = i + .5 + TerraMath.Wdx(i + .5, j + .5), cz = j + .5 + TerraMath.Wdz(i + .5, j + .5), r0 = folk.DecRot(c), cs = Math.Cos(r0), sn = Math.Sin(r0), hs = TerraMath.Hash(i + 21, j + 5);
                for (int k = 0; k < 3; k++)
                {
                    bool want = !night && k < 2 && (t * .04 + hs + k * .5) % 1 < .4;
                    int key = c * 4 + k;
                    if (!E.TryGetValue(key, out double e)) e = want ? 1 : 0;
                    e += ((want ? 1 : 0) - e) * Math.Min(1, dt * 1.2); E[key] = e;
                    if (e < .02) continue;
                    var p = SPOT[k];
                    double y0 = land.CurY[c] + p[2], hop = Math.Floor(t * .6 + k * 1.7 + hs * 5), jx = (TerraMath.Hash(hop, k + i) - .5) * (k < 2 ? .05 : .12), jz = k < 2 ? (TerraMath.Hash(k + j, hop) - .5) * .03 : 0;
                    double sx = cx + (p[0] + jx) * cs + (p[1] + jz) * sn, sz = cz - (p[0] + jx) * sn + (p[1] + jz) * cs;
                    double a = hs * 6.283 + k * 2.1, fx = sx + Math.Sin(a) * 1.4, fz = sz + Math.Cos(a) * 1.4, s3 = e * e * (3 - 2 * e);
                    bool sat = s3 > .98;
                    double peck = sat && !ReducedMotion ? Math.Max(0, Math.Sin(t * 6 + k * 2 + hs * 7)) * .5 : 0;
                    var A = At[n++];
                    A[0] = fx + (sx - fx) * s3; A[1] = y0 + (1 - s3) * 1.1 + Math.Sin(Math.PI * s3) * .25; A[2] = fz + (sz - fz) * s3;
                    A[3] = peck; A[4] = sat ? r0 + TerraMath.Hash(hop, k) * 6.283 : Math.Atan2(sx - fx, sz - fz); A[5] = sat ? 1 : .5 + .5 * Math.Abs(Math.Sin(t * 22 + k));
                }
            }
            Shown = n;
        }
    }
}
