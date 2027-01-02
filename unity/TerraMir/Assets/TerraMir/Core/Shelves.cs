// The catalogue of decorations as a showcase (step U781): what stands on which shelf. A shelf is a group of the page's catalogue with the
// decorations that may be put down now; the curiosities bought from the ship and still in store come first. An empty shelf is not shown.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Shelf
    {
        public string Name; public readonly List<DecorKind> Things = new List<DecorKind>();
        public bool Fresh;                              // something on it is new
    }

    public static class Shelves
    {
        public const string RARE = "Диковины";

        // statues: the notebook is open, and what it gives stands on the last shelf (step U865)
        public static List<Shelf> Of(Decor decor, int deliveries, bool stones, bool statues = false)
        {
            var all = new List<Shelf>(); var rare = new Shelf { Name = RARE };
            foreach (var key in TradeShip.RARE) if (decor.Rare(key) > 0 && decor.Kinds.TryGetValue(key, out var d)) rare.Things.Add(d);
            if (rare.Things.Count > 0) all.Add(rare);
            foreach (var g in decor.Set.groups)
            {
                var shelf = new Shelf { Name = g.name };
                foreach (var key in g.keys)
                {
                    if (!decor.Kinds.TryGetValue(key, out var d) || !Decor.Listed(d, deliveries, stones)) continue;
                    shelf.Things.Add(d); if (decor.IsNew(key)) shelf.Fresh = true;
                }
                if (shelf.Things.Count > 0) all.Add(shelf);
            }
            if (statues) { var shelf = new Shelf { Name = Statues.SHELF }; foreach (var s in Statues.LIST) if (decor.Kinds.TryGetValue(s.Key, out var d)) { shelf.Things.Add(d); shelf.Fresh |= decor.Rare(s.Key) > 0; } if (shelf.Things.Count > 0) all.Add(shelf); }
            var kept = new Shelf { Name = Souvenirs.SHELF }; HashSet<int> mine = null; foreach (var s in Souvenirs.LIST)      // step U896: only those that were given
            {
                if (!decor.Kinds.TryGetValue(s.Key, out var d)) break; bool lies = decor.Rare(s.Key) > 0; if (!lies) { mine ??= new HashSet<int>(Standing(decor.Land).Keys); if (!mine.Contains(s.T)) continue; } kept.Things.Add(d); kept.Fresh |= lies;
            }
            if (kept.Things.Count > 0) all.Insert(kept.Fresh ? 0 : all.Count, kept);
            var won = new Shelf { Name = Trophies.SHELF }; foreach (var s in Trophies.LIST)      // step U1280: and the rewards of the collections
            {
                if (!decor.Kinds.TryGetValue(s.Key, out var d)) break; bool lies = decor.Rare(s.Key) > 0; if (!lies) { mine ??= new HashSet<int>(Standing(decor.Land).Keys); if (!mine.Contains(s.T)) continue; } won.Things.Add(d); won.Fresh |= lies;
            }
            if (won.Things.Count > 0) all.Insert(won.Fresh ? 0 : all.Count, won);
            return all;
        }

        // how many of each kind (DecorKind.t) stand on the islands
        public static Dictionary<int, int> Standing(LandShape land)
        {
            var n = new Dictionary<int, int>();
            for (int c = 0; c < land.N; c++) { int t = land.Obj[c]; if (t >= 10) { n.TryGetValue(t, out int was); n[t] = was + 1; } }
            return n;
        }

        // so many cards beside each other, none narrower than `least`
        public static int Across(float wide, float gap, float least) => System.Math.Max(2, (int)((wide + gap) / (least + gap)));
    }
}
