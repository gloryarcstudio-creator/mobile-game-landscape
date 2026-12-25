// Step U858: the bridge to build next where a place is to be reached that nobody can walk to: the first one of the way with the fewest bridges, over the islets between. The card of such a
// place and the journal's button beside its deed show it at once, ready to be built.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Crossing
    {
        public const string READY = "Вот мост к этому месту: осталось нажать «Готово»", NEXT = "Начните с этого моста, дальше понадобится ещё один",
                            NONE = "Мост сюда не достаёт: он бывает до 10 клеток. Подсыпьте берег или поставьте лестницу";

        // reach: Construction.Reach(); there: the cells wanted; bridges: how many the way takes. Null where no bridge helps
        public static BridgeCheck Toward(Bridges all, LandShape land, Lands lands, byte[] reach, Func<int, bool> there, out int bridges)
        {
            int W = land.W; var seen = (byte[])reach.Clone(); var first = new BridgeCheck[land.N]; var ring = new List<int>(); for (int c = 0; c < land.N; c++) if (seen[c] != 0) ring.Add(c);
            for (bridges = 1; ring.Count > 0; bridges++)
            {
                var ways = new List<(int from, BridgeCheck over)>(); foreach (int c in ring) foreach (var r in all.From(c % W, c / W)) if (seen[all.End(r.Br)] == 0) ways.Add((c, r));
                ways.Sort((a, b) => a.over.Br.N != b.over.Br.N ? a.over.Br.N - b.over.Br.N : a.from - b.from); ring = new List<int>(); var open = new Stack<int>();
                foreach (var (from, over) in ways)
                {
                    int e = all.End(over.Br); if (seen[e] != 0) continue; var way = first[from] ?? over; if (there(e)) return way; if (lands.Hidden(e)) continue;      // what lies behind the clouds is not told
                    seen[e] = 1; open.Push(e);
                    while (open.Count > 0)
                    {
                        int c = open.Pop(); if (there(c)) return way; first[c] = way; ring.Add(c);
                        for (int d = 0; d < 4; d++)
                        {
                            int i = c % W + (d == 0 ? 1 : d == 1 ? -1 : 0), j = c / W + (d == 2 ? 1 : d == 3 ? -1 : 0); if (!land.Inb(i, j)) continue; int n = land.Idx(i, j);
                            if (seen[n] != 0 || land.Bld[n] != 0 || land.NeighbourAt(n) || land.Heights[n] < 2 && land.BridgeAt[n] != 1 || lands.Hidden(n) || Math.Abs(land.Lvl(n) - land.Lvl(c)) > 1.01 && !land.StairJoins(c, n)) continue; seen[n] = 1; open.Push(n);
                        }
                    }
                }
            }
            return null;
        }

        // the ground round a building, where its builders would stand
        public static HashSet<int> Doorstep(Construction town, Building b) { var a = new HashSet<int>(); town.Ring(b.T, b.I, b.J, c => { a.Add(c); return false; }); return a; }
    }
}
