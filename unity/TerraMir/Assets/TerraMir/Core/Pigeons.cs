// The doves over the dovecotes (step U149), the prototype's updatePigeons: five doves at each dovecote (decor 39, the first
// six out of the fog, in cell order). By its own 40 s round (shifted by the cell's hash) each flock is out for 25 s, circling
// 1.7 or so round the dovecote and 1.9 above it, wings beating; otherwise the doves sit on its perches, now and then bobbing.
// They rise and settle over a second or so (a smoothstep), and stay home late in the evening and in heavy rain. The first time
// a flock is up the chronicle notes it. Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pigeons
    {
        public const int K = 5, N = 30, DOVECOTE = 39;   // PIG_K, PIG_N, the dovecote's decor
        public const string CHRON = "dove1";              // «Над поселением закружили голуби»
        // PIG_SIT: the perches, (across, up, along) the dovecote's turn
        public static readonly double[][] SIT = { new[] { -.12, .95, .21 }, new[] { 0, .95, .22 }, new[] { .12, .95, .21 }, new[] { -.12, 1.2, -.06 }, new[] { .12, 1.2, .06 } };
        public Func<double> Eve;              // eve
        public Func<double> RainK;            // weather.k while it rains, else 0
        public Func<int, double> Rot;         // decRot(c)
        public Func<string, bool> ChronOnce;
        public readonly Dictionary<int, double> E = new Dictionary<int, double>();   // doveE: how far each flock is up
        // this frame's doves: where (x, y, z), the turn about y, the roll about z, the wings' width (scale x)
        public readonly double[][] At = new double[N][];
        public int Shown;                     // pigMesh.count
        readonly LandShape land; readonly Lands lands;
        readonly List<int> cells = new List<int>();

        public Pigeons(LandShape land, Lands lands)
        {
            this.land = land; this.lands = lands;
            for (int k = 0; k < N; k++) At[k] = new double[6];
        }

        // doveCells: the dovecotes in cell order (refreshObjects keeps the first 60)
        public List<int> Cells()
        {
            cells.Clear();
            for (int c = 0; c < land.N && cells.Count < 60; c++) if (land.Obj[c] == DOVECOTE) cells.Add(c);
            return cells;
        }

        // updatePigeons(dt, t)
        public void Update(double dt, double t)
        {
            int n = 0;
            double rk = RainK != null ? RainK() : 0;
            bool calm = (Eve != null ? Eve() : 0) > .62 || rk > .4;
            foreach (int c in Cells())
            {
                if (n + K > N) break;
                if (lands.Hidden(c)) continue;
                int i = c % land.W, j = c / land.W;
                double cx = i + .5 + TerraMath.Wdx(i + .5, j + .5), cz = j + .5 + TerraMath.Wdz(i + .5, j + .5), y0 = land.CurY[c];
                double r0 = Rot != null ? Rot(c) : 0, cs = Math.Cos(r0), sn = Math.Sin(r0), hs = TerraMath.Hash(i + 11, j + 3);
                bool fly = !calm && (t + hs * 40) % 40 < 25;
                if (!E.TryGetValue(c, out double e)) e = fly ? 1 : 0;
                e += ((fly ? 1 : 0) - e) * Math.Min(1, dt * .7); E[c] = e;
                double s3 = e * e * (3 - 2 * e);
                if (s3 > .5) ChronOnce?.Invoke(CHRON);
                for (int k = 0; k < K; k++)
                {
                    var p = SIT[k];
                    double sx = cx + p[0] * cs + p[2] * sn, sz = cz - p[0] * sn + p[2] * cs, sy = y0 + p[1] + (s3 < .05 ? Math.Max(0, Math.Sin(t * 2.3 + k * 1.9 + hs * 9)) * .012 : 0);
                    double a = t * .85 + k * .42 + hs * 6.283, r = 1.7 + Math.Sin(k * 1.7 + t * .3) * .25, fx = cx + Math.Sin(a) * r, fz = cz + Math.Cos(a) * r, fy = y0 + 1.9 + Math.Sin(t * .5 + k) * .3;
                    var A = At[n++];
                    A[0] = sx + (fx - sx) * s3; A[1] = sy + (fy - sy) * s3 + Math.Sin(Math.PI * s3) * .6; A[2] = sz + (fz - sz) * s3;
                    A[3] = s3 > .5 ? Math.Atan2(Math.Cos(a), -Math.Sin(a)) : r0 + (k - 1) * .3; A[4] = s3 > .5 ? -.25 : 0;
                    A[5] = s3 > .05 ? .45 + .55 * Math.Abs(Math.Sin(t * 15 + k * 1.3)) : .5;
                }
            }
            Shown = n;
        }
    }
}
