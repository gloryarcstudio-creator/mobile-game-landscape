// The reeds (step U175), the prototype's updateReeds82: at small enclosed ponds (water at level 1 or below without a bridge,
// 60 cells at most, not reaching the map's edge) reeds grow on the free bank cells at level 2 round each pond cell out of the
// fog, one clump for each pond cell beside it, each with its own place near the water, turn, size and sway; 220 at most. The
// list is made again when the world changes and every 4 s. The reeds sway with the wind (the harder it blows, the more), in
// the wind's direction. The first time there are any, the chronicle notes it. The prototype's palms of the sandy terraces,
// its autumn and winter tints, the crocodile flattening them and the seasonal piece by the hall (decC) that keeps them off
// its cell are not in the port's summer meadow. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Reed
    {
        public int C;                           // the bank cell
        public double X, Z, Y, A, S, Ph;        // where, its turn, its size, its sway's phase
    }

    public sealed class Reeds
    {
        public const int N = 220;               // RD_N
        public const string CHRON = "rd1";      // «У прудов вырос камыш»
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        public readonly List<Reed> List = new List<Reed>();          // rdList
        public readonly List<int[]> PondList = new List<int[]>();    // rdPondList: each small enclosed pond's cells
        public int Ponds;                       // rdPonds
        public double T;                        // rdT: seconds to the next look
        public Func<int> WorldV;                // wv: goes up when the world changes
        public Wind Wind;                       // wind.a, wind.s
        public bool ReducedMotion;              // reducedMotion: no sway
        public Func<string, bool> ChronOnce;
        // this frame: each reed's x, y, z, its Euler x, y, z (XYZ order) and its scale x, y, z
        public int Shown;
        public readonly double[][] At = new double[N][];
        readonly LandShape land; readonly Lands lands;
        readonly int[] comp; readonly List<int> q = new List<int>();
        int v = int.MinValue;

        public Reeds(LandShape land, Lands lands)
        {
            this.land = land; this.lands = lands; comp = new int[land.N];
            for (int k = 0; k < N; k++) At[k] = new double[9];
        }

        bool Wet(int c) => land.Heights[c] <= 1 && land.BridgeAt[c] == 0;

        // rdRebuild(): the ponds, and the reeds on their banks
        public void Rebuild()
        {
            List.Clear(); PondList.Clear(); Ponds = 0;
            for (int k = 0; k < comp.Length; k++) comp[k] = -1;
            for (int c0 = 0; c0 < land.N; c0++)
            {
                if (comp[c0] >= 0 || !Wet(c0)) continue;
                q.Clear(); q.Add(c0); comp[c0] = c0; bool edge = false;
                for (int h = 0; h < q.Count; h++)
                {
                    int c = q[h], i = c % land.W, j = c / land.W;
                    if (i == 0 || j == 0 || i == land.W - 1 || j == land.H - 1) edge = true;
                    for (int d = 0; d < 4; d++)
                    {
                        int x = i + DX[d], y = j + DZ[d];
                        if (!land.Inb(x, y)) continue;
                        int n = land.Idx(x, y);
                        if (comp[n] >= 0 || !Wet(n)) continue;
                        comp[n] = c0; q.Add(n);
                    }
                }
                if (edge || q.Count > 60) continue;
                Ponds++; PondList.Add(q.ToArray());
                foreach (int c in q)
                {
                    if (lands.Hidden(c)) continue;
                    int i = c % land.W, j = c / land.W;
                    for (int d = 0; d < 4; d++)
                    {
                        int x = i + DX[d], y = j + DZ[d];
                        if (!land.Inb(x, y)) continue;
                        int b = land.Idx(x, y);
                        if (land.Heights[b] != 2 || land.Obj[b] != 0 || land.Bld[b] != 0 || land.Path[b] != 0 || land.StairCell[b] != 0 || land.BridgeAt[b] != 0 || lands.Hidden(b)) continue;
                        if (List.Count >= N) continue;
                        double px = x + .5 - DX[d] * .36 + (TerraMath.Hash(b, c) - .5) * .32, pz = y + .5 - DZ[d] * .36 + (TerraMath.Hash(c, b) - .5) * .32;
                        List.Add(new Reed { C = b, X = px, Z = pz, Y = land.StandY(px, pz), A = TerraMath.Hash(b + 1, c) * 6.28, S = .85 + TerraMath.Hash(c + 2, b) * .35, Ph = TerraMath.Hash(b, c + 3) * 6.28 });
                    }
                }
            }
            if (List.Count > 0) ChronOnce?.Invoke(CHRON);
        }

        // updateReeds82(dt, t)
        public void Update(double dt, double t)
        {
            int wv = WorldV != null ? WorldV() : 0;
            if (wv != v || (T -= dt) <= 0) { v = wv; T = 4; Rebuild(); }
            Shown = List.Count;
            if (Shown == 0) return;
            double wa = Wind != null ? Wind.A : 0, ws = Wind != null ? Wind.S : .5;
            double sw = ReducedMotion ? 0 : .04 + ws * .07, wx = Math.Cos(wa), wz = -Math.Sin(wa);
            for (int k = 0; k < Shown; k++)
            {
                var r = List[k]; var P = At[k];
                double b = Math.Sin(t * 1.7 + r.Ph) * sw;
                P[0] = r.X + TerraMath.Wdx(r.X, r.Z); P[1] = r.Y; P[2] = r.Z + TerraMath.Wdz(r.X, r.Z);
                P[3] = b * wz; P[4] = r.A; P[5] = -b * wx;
                P[6] = r.S; P[7] = r.S; P[8] = r.S;
            }
        }
    }
}
