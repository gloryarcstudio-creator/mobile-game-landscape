// The mushrooms after the rain (step U168), the prototype's makeMushes and updateMushes in summer: once a heavy rain (over .5)
// has stopped, every 6 s (the first time 4 s) three to five mushrooms come up near the trees round the finished houses,
// lumberjacks' and gatherers' huts (a free cell beside a tree, within 5 of the corner), until there are six or more; about
// one in five is a fly agaric. Each grows in over 3 s, stands 80 to 130 s, then shrinks away over 4 s; one whose cell gets
// built on, covered or hidden goes at once. In summer nobody picks them (that is autumn's). Looks only: nothing is saved.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Mushroom
    {
        public int Id, C;               // id, cell
        public double X, Z, S, Life, R; // where, how grown, how long it has left, turn about y
        public bool Ama, Gone;          // a fly agaric; picked (autumn only, never here)
    }

    public sealed class Mushrooms
    {
        public const int N = 14;                 // MUSH_N, for each of the two looks
        public Func<double> Rand;                // Math.random
        public Func<double> RainK;               // weather.k while it rains, else 0
        public bool Rain;                        // mushRain: a heavy rain has fallen
        public double T = 4;                     // mushT
        public int LastId;                       // mushId
        public readonly List<Mushroom> List = new List<Mushroom>();   // mushes
        public int Shown, ShownAma;              // mushMesh.count, amaMesh.count
        public readonly double[][] At = new double[N][], AmaAt = new double[N][];   // where (x, y, z), the turn, the size
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS
        readonly LandShape land; readonly Lands lands; readonly Construction sites;
        readonly List<int> L = new List<int>();

        public Mushrooms(LandShape land, Lands lands, Construction sites, int seed = 168)
        {
            this.land = land; this.lands = lands; this.sites = sites;
            var r = new Random(seed); Rand = r.NextDouble;
            for (int k = 0; k < N; k++) { At[k] = new double[5]; AmaAt[k] = new double[5]; }
        }

        // mushCell: free, open, not on a path, a bridge or stairs, and next to a tree (decC, the seasonal piece, is not ported)
        public bool Cell(int c)
        {
            if (land.Heights[c] < 2 || land.Rock[c] != 0 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.Path[c] != 0 || lands.Hidden(c) || land.BridgeAt[c] != 0 || land.StairCell[c] != 0 || !land.Green(c)) return false;
            int i = c % land.W, j = c / land.W;
            for (int d = 0; d < 4; d++)
            {
                int a = i + DX[d], b = j + DZ[d];
                if (land.Inb(a, b) && land.Obj[land.Idx(a, b)] == Flora.T_TREE) return true;
            }
            return false;
        }

        // makeMushes(n): up to n new ones on the cells round the houses and huts, picked at random
        public int Make(int n)
        {
            L.Clear();
            foreach (var h in sites.List)
            {
                if (h.T != "house" && h.T != "lumber" && h.T != "gather" || !h.Done || h.Ruin) continue;
                for (int j = h.J - 5; j <= h.J + 6; j++)
                    for (int i = h.I - 5; i <= h.I + 6; i++)
                    {
                        if (!land.Inb(i, j)) continue;
                        int c = land.Idx(i, j);
                        if (Cell(c) && !L.Contains(c) && !List.Exists(m => m.C == c)) L.Add(c);
                    }
            }
            int k = 0;
            for (int q = 0; q < n && L.Count > 0 && List.Count < N; q++)
            {
                int at = (int)Math.Floor(Rand() * L.Count), cell = L[at]; L.RemoveAt(at);
                int ci = cell % land.W, cj = cell / land.W;
                List.Add(new Mushroom { Id = ++LastId, C = cell, X = ci + .5 + (Rand() - .5) * .6, Z = cj + .5 + (Rand() - .5) * .6, S = 0, Life = 80 + Rand() * 50, Ama = Rand() < .22, R = Rand() * 6.28 });
                k++;
            }
            return k;
        }

        // updateMushes(dt, t): summer here (aut is true in summer too)
        public void Update(double dt, double t)
        {
            bool raining = (RainK != null ? RainK() : 0) > .5;
            if (raining) Rain = true;
            if (Rain && !raining && (T -= dt) <= 0) { T = 6; if (Make(3 + (int)Math.Floor(Rand() * 3)) > 0 && List.Count >= 6) Rain = false; }
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var m = List[k];
                if (land.Obj[m.C] != 0 || land.Bld[m.C] != 0 || lands.Hidden(m.C)) { List.RemoveAt(k); continue; }
                m.Life -= dt;
                if (m.Gone || m.Life < 0) m.S -= dt / (m.Gone ? .6 : 4); else m.S = Math.Min(1, m.S + dt / 3);
                if (m.S <= 0 && (m.Gone || m.Life < 0)) List.RemoveAt(k);
            }
            int a = 0, b = 0;
            foreach (var u in List)
            {
                double g = Math.Max(.001, Math.Min(1, u.S)) * 2.1;
                double[] A;
                if (u.Ama) { if (b >= N) continue; A = AmaAt[b++]; }
                else { if (a >= N) continue; A = At[a++]; }
                A[0] = u.X + TerraMath.Wdx(u.X, u.Z); A[1] = land.StandY(u.X, u.Z); A[2] = u.Z + TerraMath.Wdz(u.X, u.Z); A[3] = u.R; A[4] = g;
            }
            Shown = a; ShownAma = b;
        }
    }
}
