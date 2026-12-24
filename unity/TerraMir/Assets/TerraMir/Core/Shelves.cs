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

        public static List<Shelf> Of(Decor decor, int deliveries, bool stones)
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
