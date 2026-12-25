// Step U847: where a building fits. While a place for it is being chosen, the cells near the view on which it could stand are looked for, a few places
// in every frame, from the middle outwards: whether it would cut somebody's way is a walk over the whole island each time.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Vacancy
    {
        public const int REACH = 13, WALKS = 2;                 // how far from the middle of the view it looks, in cells; walks over the island in one Look
        static readonly (int, int)[] Order = Outwards();
        readonly Construction town; readonly LandShape land;
        readonly byte[] state, cover; readonly int[] asked;      // of a place: 1 it does not fit, 2 it fits; how many such places a cell belongs to; in which round it was asked about
        int round = 1, next, midI = -99, midJ = -99, townWas = -1, objWas = -1; byte[] reach;

        public string Kind { get; private set; }
        public Building Gone { get; private set; }               // the building being moved: its own place counts as free
        public int Marks { get; private set; }                   // goes up when the cells change
        public int Count { get; private set; }                   // how many cells there are
        public bool Done => next >= Order.Length;                // everything near the view has been asked about
        public bool Open(int c) => cover[c] != 0;

        public Vacancy(Construction town) { this.town = town; land = town.Land; state = new byte[land.N]; cover = new byte[land.N]; asked = new int[land.N]; }

        static (int, int)[] Outwards()
        {
            var a = new List<(int, int)>(); for (int j = -REACH; j <= REACH; j++) for (int i = -REACH; i <= REACH; i++) if (i * i + j * j <= REACH * REACH) a.Add((i, j));
            a.Sort((p, q) => { int d = (p.Item1 * p.Item1 + p.Item2 * p.Item2).CompareTo(q.Item1 * q.Item1 + q.Item2 * q.Item2); return d != 0 ? d : p.CompareTo(q); }); return a.ToArray();
        }

        // kind: null when no place is being chosen; x, z: the middle of the view
        public void Look(string kind, Building gone, double x, double z)
        {
            if (kind != Kind || gone != Gone) { Kind = kind; Gone = gone; Array.Clear(state, 0, state.Length); Array.Clear(cover, 0, cover.Length); Count = 0; Marks++; townWas = -1; }
            if (kind == null) return;
            if (town.Version != townWas || land.ObjVersion != objWas) { townWas = town.Version; objWas = land.ObjVersion; round++; next = 0; reach = null; }   // what is known stays until it is asked about again
            int mi = (int)Math.Floor(x) - 1, mj = (int)Math.Floor(z) - 1; if (mi != midI || mj != midJ) { midI = mi; midJ = mj; next = 0; }
            for (int walks = 0; next < Order.Length && walks < WALKS; next++)
            {
                int i = mi + Order[next].Item1, j = mj + Order[next].Item2; if (!land.Inb(i, j) || !land.Inb(i + 1, j + 1)) continue; int c = land.Idx(i, j); if (asked[c] == round) continue; asked[c] = round;
                bool fits = false; if (Plain(i, j)) { if (reach == null) reach = town.ReachWithout(gone); fits = town.Fits(kind, gone, i, j, reach); walks++; } Set(c, i, j, fits);
            }
        }

        // what can be seen at once: nothing stands there and the ground is level. A house on piles and what stands by the water are asked about as they are
        bool Plain(int i, int j)
        {
            if (Kind == "bayStilt" || Kind == "bayStilt2" || Kind == "shipyard" || Kind == "boats") return true; int g = Construction.Big(Kind) ? 1 : 0; if (!land.Inb(i - g, j - g) || !land.Inb(i + 1 + g, j + 1 + g)) return false; int h = land.Heights[land.Idx(i, j)]; if (h < 2) return false; int own = Gone != null ? town.List.IndexOf(Gone) + 1 : 0;
            for (int b = j - g; b < j + 2 + g; b++) for (int a = i - g; a < i + 2 + g; a++) { int c = land.Idx(a, b); if (land.Heights[c] != h || land.Rock[c] != 0 || land.Bld[c] != 0 && land.Bld[c] != own || g == 0 && land.Obj[c] != 0) return false; } return true;
        }

        void Set(int c, int i, int j, bool fits)
        {
            byte now = (byte)(fits ? 2 : 1), was = state[c]; if (now == was) return; state[c] = now; if (was == 2 == fits) return;
            foreach (int k in town.Cells(Kind, i, j)) { if (fits) { if (cover[k]++ == 0) { Count++; Marks++; } } else if (--cover[k] == 0) { Count--; Marks++; } }
        }
    }
}
