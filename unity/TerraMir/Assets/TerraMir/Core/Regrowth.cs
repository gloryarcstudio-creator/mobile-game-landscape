// Step U887: a valley without wood. Whoever felled the wood round the hall and spent the last log on flower beds could build nothing more, not even
// the woodcutters' lodge, and nothing told them that the trees still standing can be cleared for logs. In the campaign a wood that has grown thin
// comes up again on its own, and Core/Meanwhile offers to have the nearest trees felled when there is no other way to a log.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Folk
    {
        const int THIN = 24, SEEDS = 60, NEAR = 5, WIDE = 18;      // fewer trees than that where the residents walk: seeds are carried there, to a place that far from the hall
        void Reseed()
        {
            if (!Climbs || Sites == null) return; Survey(); int trees = 0; for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE && zone[c] == homeZone && ++trees >= THIN) return;
            for (int k = 0; k < SEEDS; k++)
            {
                int i = HallI + (int)Math.Floor((R() * 2 - 1) * WIDE), j = HallJ + (int)Math.Floor((R() * 2 - 1) * WIDE); if (!land.Inb(i, j) || Math.Max(Math.Abs(i - HallI), Math.Abs(j - HallJ)) < NEAR) continue;
                int c = land.Idx(i, j); if (zone[c] != homeZone || !Sprouts(c, i, j)) continue; land.Obj[c] = Flora.T_TREE; GrowS[c] = .12f; land.ObjVersion++; return;
            }
        }
        // whether a tree of the wood may come up there by itself
        bool Sprouts(int c, int i, int j)
        {
            if (land.NeighbourAt(c) || land.Heights[c] < 2 || land.Obj[c] != 0 || land.Bld[c] != 0 || land.Rock[c] != 0 || lands.Hidden(c)) return false;
            if (EarthBusy != null && EarthBusy(c) || land.ArtRevision >= 455 && Kept(c) || Soaked(c)) return false;
            if (Sites != null) foreach (var b in Sites.List) if (Math.Max(Math.Abs(i - b.I - .5), Math.Abs(j - b.J - .5)) < 3.6) return false;
            return true;
        }

        // the grown trees nearest to the hall that somebody can walk to, no more than n
        public List<int> Fellable(int n)
        {
            var all = new List<(int d, int c)>(); if (Sites == null) return new List<int>(); Survey();
            for (int c = 0; c < land.N; c++) if (land.Obj[c] == Flora.T_TREE && GrowS[c] >= .6 && zone[c] == homeZone && !Reserved.Contains(c)) all.Add((Math.Abs(c % land.W - HallI) + Math.Abs(c / land.W - HallJ), c));
            all.Sort(); var L = new List<int>(); for (int k = 0; k < all.Count && k < n; k++) L.Add(all[k].c); return L;
        }
        // these are felled first of all, by the workers too when nobody is free
        public int Fell(int n) { var L = Fellable(n); foreach (int c in L) { Mark[c] = 1; Called.Add(c); } Wake(); return L.Count; }
        public bool Felling() { foreach (int c in Called) if (Mark[c] == 1 && land.Obj[c] == Flora.T_TREE) return true; return false; }

        // whether logs can still come in: a lodge with people and a tree in its wood, one that is being built, or somebody on the way with a log
        public bool WoodComes()
        {
            foreach (var f in People) if (f.CarryR == "wood" || f.JobKind == "clear") return true;
            foreach (var b in Sites.List)
            {
                if (b.T != "lumber" || b.Ruin) continue; if (!b.Done) return true; if (WorkersOf(b) == 0) continue;
                for (int j = b.J - 10; j <= b.J + 10; j++) for (int i = b.I - 10; i <= b.I + 10; i++) if (land.Inb(i, j)) { int c = land.Idx(i, j); if (land.Obj[c] == Flora.T_TREE || RegrowT[c] > 0) return true; }
            }
            return false;
        }
    }
}
