// Step U885: a place made ready for a building. On the page a site has to be free and level already, and on the first island there soon is none
// (the careless robot player ran out of them after ten minutes): now the game says what is in the way there, the residents fell the trees, the
// ground is made level for stone, and the building is begun.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Groundwork
    {
        public sealed class Plan
        {
            public string Kind; public int I, J, Stone;                                           // Stone: what the levelling costs
            public readonly List<int> Clear = new List<int>();                                    // cells with a tree, a boulder or a bush to be cleared
            public readonly Dictionary<int, int> Levels = new Dictionary<int, int>();             // cells to be raised or lowered, and to what level
        }

        readonly Construction town; readonly LandShape land; readonly Earthworks works;
        public readonly List<Plan> Orders = new List<Plan>();                                     // begun by the residents; not saved: the marks on the trees are, and what is cleared stays cleared
        public Action<string, bool> Toast; public Action<Building> Begun;

        public Groundwork(Construction town, LandShape land, Earthworks works) { this.town = town; this.land = land; this.works = works; }

        // what has to be done at i, j; null where nothing has to or nothing helps
        public Plan Of(string kind, int i, int j)
        {
            if (!land.Inb(i, j) || !land.Inb(i + 1, j + 1) || town.LockReason(kind) != "" || Construction.Designs.TryGetValue(kind, out var home) && home.Style == "stilt") return null;
            var cells = town.Cells(kind, i, j); bool big = Construction.Big(kind); var levels = new List<int>();
            foreach (int c in cells)
            {
                if (c < 0 || c >= land.N || land.Bld[c] != 0 || land.Rock[c] != 0 || land.Heights[c] < 2 || land.Obj[c] != 0 && !Construction.NatObj(land.Obj[c])) return null;
                if (!levels.Contains(land.Heights[c])) levels.Add(land.Heights[c]);
            }
            if (levels.Count > 4) return null; Plan best = null;
            foreach (int level in levels)
            {
                var p = new Plan { Kind = kind, I = i, J = j };
                foreach (int c in cells)
                {
                    int h = land.Heights[c]; if (h != level) { p.Levels[c] = level; p.Stone += Earthworks.Cost73(h, level); }
                    if (land.Obj[c] != 0 && (!big || h != level)) p.Clear.Add(c);
                }
                if ((best == null || p.Stone < best.Stone) && p.Clear.Count + p.Levels.Count > 0 && Helps(p)) best = p;
            }
            return best;
        }

        // the land as it would be then, looked at and put back
        bool Helps(Plan p)
        {
            var was = new List<(int c, int h, byte o)>(); void Keep(int c) => was.Add((c, land.Heights[c], land.Obj[c]));
            foreach (int c in p.Clear) { Keep(c); land.Obj[c] = 0; }
            bool fits = true; foreach (var q in p.Levels) if (works.EarthReason(q.Key, q.Value, true) != "") { fits = false; break; }
            if (fits) { foreach (var q in p.Levels) { Keep(q.Key); land.Heights[q.Key] = q.Value; } fits = town.PlaceCheck(p.I, p.J, p.Kind) == ""; }
            for (int k = was.Count - 1; k >= 0; k--) { land.Heights[was[k].c] = was[k].h; land.Obj[was[k].c] = was[k].o; }
            return fits;
        }

        // the place near the hall that needs the least work; lodges and gatherers' huts stay by their trees and bushes
        const int FAR = 16, TRIES = 48;
        public Plan Suggest(string kind)
        {
            var hall = town.Hall; if (hall == null || town.LockReason(kind) != "") return null; int need = kind == "lumber" ? Flora.T_TREE : kind == "gather" ? Flora.T_BUSH : 0; var all = new List<(double score, int i, int j)>();
            for (int j = hall.J - FAR; j <= hall.J + FAR; j++) for (int i = hall.I - FAR; i <= hall.I + FAR; i++)
            {
                double d = Math.Sqrt((double)(i - hall.I) * (i - hall.I) + (double)(j - hall.J) * (j - hall.J)); if (d > FAR || d < 2.9 || !land.Inb(i, j) || !land.Inb(i + 1, j + 1)) continue;
                int low = 99, high = 0, busy = 0; bool can = true;
                foreach (int c in town.Cells(kind, i, j)) { if (c < 0 || c >= land.N || land.Bld[c] != 0 || land.Rock[c] != 0 || land.Heights[c] < 2 || land.Obj[c] != 0 && !Construction.NatObj(land.Obj[c])) { can = false; break; } low = Math.Min(low, land.Heights[c]); high = Math.Max(high, land.Heights[c]); if (land.Obj[c] != 0) busy++; }
                if (!can || high - low > 3 || need != 0 && !Around(kind, i, j, need)) continue; all.Add((d + busy + 2 * (high - low), i, j));
            }
            all.Sort((a, b) => a.score.CompareTo(b.score)); Plan dear = null;
            for (int k = 0; k < all.Count && k < TRIES; k++) { var p = Of(kind, all[k].i, all[k].j); if (p == null) continue; if (p.Stone <= Spare(kind)) return p; if (dear == null || p.Stone < dear.Stone) dear = p; }
            return dear;
        }
        int Spare(string kind) => town.Stock.Stone - Construction.Kinds[kind].Stone;       // what is left for the ground
        bool Around(string kind, int i, int j, int need)
        {
            var own = town.Cells(kind, i, j); for (int y = j - 3; y <= j + 4; y++) for (int x = i - 3; x <= i + 4; x++) if (land.Inb(x, y) && land.Obj[land.Idx(x, y)] == need && !own.Contains(land.Idx(x, y))) return true;
            return false;
        }

        static string Some(int n, string one, string few, string many) => n == 1 ? one : n + " " + Outcome.Word(n, one, few, many);
        // what the bar says of the place under the outline
        public string Words(Plan p)
        {
            int trees = 0, stones = 0, bushes = 0; foreach (int c in p.Clear) { int o = land.Obj[c]; if (o == Flora.T_TREE) trees++; else if (o == Flora.T_BOULDER) stones++; else if (o != 0) bushes++; }
            var L = new List<string>(); if (trees > 0) L.Add(Some(trees, "дерево", "дерева", "деревьев")); if (stones > 0) L.Add(Some(stones, "валун", "валуна", "валунов")); if (bushes > 0) L.Add(Some(bushes, "куст", "куста", "кустов"));
            string even = p.Levels.Count == 0 ? "" : p.Stone > 0 ? "выровняют землю (камень: " + p.Stone + ")" : "выровняют землю";
            return "Жители " + (L.Count > 0 ? "уберут " + string.Join(", ", L) + (even != "" ? ", " + even : "") : even) + " и начнут стройку";
        }

        // what is lacking for the building and the ground under it
        public string Lack(Plan p) { var d = Construction.Kinds[p.Kind]; return town.Lack(d.Wood, d.Planks, d.Stone + p.Stone); }

        // «Готово»: the trees are marked, and somebody comes to fell them; without any the building is begun at once
        public bool Order(Plan p)
        {
            string why = town.LockReason(p.Kind); if (why == "") why = Lack(p);
            if (why != "") { Toast?.Invoke(why, true); return false; }
            if (p.Clear.Count == 0 || town.Folk == null) return Finish(p);
            foreach (int c in p.Clear) { town.Folk.Mark[c] = 1; town.Folk.Called.Add(c); }
            Orders.Add(p); town.Folk.Wake(); Toast?.Invoke("Жители готовят место: " + Construction.Kinds[p.Kind].Name + ". Стройка начнётся сама", false); return true;
        }

        double wait;
        public void Update(double dt)
        {
            if (Orders.Count == 0 || (wait -= dt) > 0) return; wait = .5;
            for (int k = Orders.Count - 1; k >= 0; k--)
            {
                var p = Orders[k]; bool ready = true, off = false;
                foreach (int c in p.Clear) if (land.Obj[c] != 0) { ready = false; if (town.Folk.Mark[c] == 0) off = true; }      // the player took the mark away
                if (off) { Drop(k); continue; }
                if (!ready || works.Op != null) continue;                      // the player is shaping the ground now: wait
                Drop(k); Finish(p);
            }
        }
        void Drop(int k) { foreach (int c in Orders[k].Clear) town.Folk.Called.Remove(c); Orders.RemoveAt(k); }

        bool Finish(Plan p)
        {
            string name = Construction.Kinds[p.Kind].Name, lack = Lack(p); if (lack != "") { Toast?.Invoke("Место расчищено: " + name + ". " + lack, true); return false; }
            if (p.Levels.Count > 0 && !works.Even(p.Levels)) return false;
            var b = town.Place(p.I, p.J, p.Kind); if (b != null) Begun?.Invoke(b); return b != null;
        }
    }
}
