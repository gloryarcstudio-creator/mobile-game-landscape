// The free residents' walks (step U677): home, to the neighbours and to the town's buildings. On the page someone without work only steps from
// one cell to the next, so everybody stays where the day has left them, a second village over the bridge stands empty, and the scenes there
// find nobody. The game turns it on (Folk.Strolls); it draws no chances of the folk's own. In the rain and in the evening they go home; while
// something is being built or cleared nobody goes far, for the free residents are the builders.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class HomeWalks
    {
        public const string NEXT = "stroll";
        public const int FAR = 110, NEAR = 24;         // the longest way in steps, and while there is work
        public Func<bool> Rain = () => false;
        public Func<double> Eve = () => 0;
        public int Walks;                              // how many have set off

        readonly LandShape land; readonly Lands lands; readonly Construction sites; readonly Folk folk; readonly Random rnd;
        readonly Dictionary<Folk.Person, double> next = new Dictionary<Folk.Person, double>(); double clock, free, rooms;
        readonly List<Building> goals = new List<Building>(); readonly List<int> spots = new List<int>();

        public HomeWalks(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 677) { this.land = land; this.lands = lands; this.sites = sites; this.folk = folk; rnd = new Random(seed); }

        public void Update(double dt) => clock += dt;

        // the house the resident lives in; the first five have none and live by the hall
        public Building Home(Folk.Person f)
        {
            int k = folk.People.IndexOf(f); if (k < 0 || !folk.Homes.TryGetValue(k, out string id)) return null;
            int comma = id.IndexOf(','); if (comma < 0 || !int.TryParse(id.Substring(0, comma), out int i) || !int.TryParse(id.Substring(comma + 1), out int j)) return null;
            foreach (var b in sites.List) if (b.T == "house" && b.I == i && b.J == j) return b;
            return null;
        }

        public bool Work()                                    // something waits for the free residents
        {
            foreach (var b in sites.List) if (!b.Done && !b.Ruin) return true;
            return folk.MarkCount() > 0;
        }

        // a resident with nothing to do: true when it has set off
        public bool Stroll(Folk.Person f)
        {
            if (!next.TryGetValue(f, out double at)) { next[f] = clock + rnd.NextDouble() * 40; return false; }
            if (clock < at || clock < free) return false;
            if (clock >= rooms) { rooms = clock + 5; sites.Settle(); }   // the newcomers take the free rooms; until now they did when somebody tapped a house
            free = clock + .5; bool late = Eve() > .6, on = Choose(f, late, Rain());   // one search in half a second
            next[f] = clock + (!on ? 12 : late ? 90 : 35) + rnd.NextDouble() * (on ? 70 : 12); return on;
        }

        bool Choose(Folk.Person f, bool late, bool wet)
        {
            var home = Home(f) ?? sites.Hall; int most = Work() ? NEAR : FAR; double pick = rnd.NextDouble();
            if (home != null && (wet || late || pick < .5) && Off(f, home) > 5) return Go(f, home, most, home.T == "house" ? "идёт домой" : "идёт к ратуше");
            if (wet || late) return false;
            goals.Clear(); bool guest = pick < .75; foreach (var b in sites.List) if (b != home && b.Done && !b.Ruin && b.T == "house" == guest && !lands.Hidden(land.Idx(b.I, b.J)) && Off(f, b) is var d && d > 5 && d < 60) goals.Add(b);
            if (goals.Count == 0) return false;
            var to = goals[rnd.Next(goals.Count)];
            return Go(f, to, most, guest ? "идёт в гости к соседям" : "идёт по делам: " + Construction.DisplayName(to).ToLowerInvariant());
        }
        static double Off(Folk.Person f, Building b) => TerraMath.JsHypot(b.I + 1 - f.X, b.J + 1 - f.Z);

        // the free cells round a building where one can stand
        List<int> Spots(Building b)
        {
            spots.Clear(); int g = Construction.Big(b.T) ? 1 : 0;
            for (int j = b.J - 1 - g; j <= b.J + 2 + g; j++)
                for (int i = b.I - 1 - g; i <= b.I + 2 + g; i++)
                {
                    if (!land.Inb(i, j)) continue; int c = land.Idx(i, j);
                    if (Free(c)) spots.Add(c);
                }
            return spots;
        }

        bool Free(int c) => land.Bld[c] == 0 && land.Obj[c] == 0 && !land.Drowned(c) && !land.Thorny(c) && land.Rock[c] == 0 && land.Heights[c] >= 2 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && !lands.Hidden(c);

        bool Go(Folk.Person f, Building b, int most, string words)
        {
            var L = Spots(b); int from = folk.CellOf(f); if (Folk.Many && L.Exists(c => folk.Standing(c) == 0)) L.RemoveAll(c => folk.Standing(c) > 0);      // step U861
            for (int n = 0; n < 4 && L.Count > 0; n++)
            {
                int k = rnd.Next(L.Count), c = L[k]; L.RemoveAt(k); if (c == from || !folk.Reaches(from, c)) continue;
                var way = folk.PathTo(from, c, most); if (way == null || way.Count == 0 || way.Count > most) return false;
                f.Stroll = words; Walks++; folk.Send(f, way, NEXT); return true;
            }
            return false;
        }

        // a loaded game: the free residents stand by their houses, not all of them round the hall
        public int AtHome()
        {
            sites.Settle(); int hall = -1, n = 0; if (sites.Hall != null) foreach (int c in Spots(sites.Hall)) { hall = c; break; }
            foreach (var f in folk.People)
            {
                var home = f.Role == null && f.State == "idle" ? Home(f) : null; if (home == null || !home.Done) continue;
                var L = Spots(home); while (L.Count > 0) { int k = rnd.Next(L.Count), c = L[k]; L.RemoveAt(k); if (hall >= 0 && !folk.Reaches(hall, c)) continue; folk.Foothold(f, c, out f.X, out f.Z); n++; break; }
            }
            if (Folk.Many) Spread(); return n;
        }

        // Step U861: a big settlement has more residents than there are free cells by the houses, and after a start of the game up to nine of them stood in one cell, most among the flowers of the beds. Whoever
        // has nothing to do gets a cell of their own, as near as there is one.
        public int Spread()
        {
            var taken = new HashSet<int>(); int moved = 0; foreach (var f in folk.People) if (f.State != "idle") taken.Add(folk.CellOf(f));
            foreach (var f in folk.People)
            {
                if (f.State != "idle") continue; int from = folk.CellOf(f), to = Near(from, taken); if (to < 0) continue; taken.Add(to); if (to == from) { if (land.Drowned(f.X, f.Z)) folk.Foothold(f, to, out f.X, out f.Z); continue; }
                folk.Foothold(f, to, out f.X, out f.Z); moved++;
            }
            return moved;
        }
        const int REACH = 700;                        // so many cells are looked at
        readonly Queue<int> wave = new Queue<int>(); readonly HashSet<int> met = new HashSet<int>();
        int Near(int from, HashSet<int> taken)
        {
            wave.Clear(); met.Clear(); wave.Enqueue(from); met.Add(from);
            while (wave.Count > 0 && met.Count < REACH)
            {
                int c = wave.Dequeue(), i = c % land.W, j = c / land.W; if (!taken.Contains(c) && Free(c)) return c;
                for (int d = 0; d < 4; d++) { int x = i + (d == 0 ? 1 : d == 1 ? -1 : 0), z = j + (d == 2 ? 1 : d == 3 ? -1 : 0); if (land.Inb(x, z) && folk.CanStep(c, land.Idx(x, z)) && met.Add(land.Idx(x, z))) wave.Enqueue(land.Idx(x, z)); }
            }
            return -1;
        }
    }
}
