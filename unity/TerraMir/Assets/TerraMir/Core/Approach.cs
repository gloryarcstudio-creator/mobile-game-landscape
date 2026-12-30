// Step U887: a way up to a building nobody can walk to. Whoever digs round a house or raises the ground before it cuts it off from the hall; the
// only sign of that were its idle workers. Now its card says so, and one button has the cheapest way made: single cells raised or lowered by as
// much as a step needs, and wooden stairs where these cost less. Only the campaign has it; where water lies between, a bridge is offered as before.
// Step U1175: and where no bridge reaches, or only a longer one (a house on a strip of shore with others built before it, a canal behind it), shallow water is filled up, never beside a pier or a boat
// house, and never so that the pier's boat could not put to sea any more.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Approach
    {
        public sealed class Plan
        {
            public int Wood, Stone; public bool Wet;                                              // Wet: some of it is to be water no longer
            public readonly Dictionary<int, int> Levels = new Dictionary<int, int>();             // cells to be raised or lowered, and to what level
            public readonly List<Stair> Stairs = new List<Stair>();
        }

        const int AROUND = 14, LOW = 2, HIGH = LandShape.MAXL, RISES = HIGH - LOW + 1, TRIES = 8;            // how far round the building the way is looked for; the levels of dry land
        const double STEP = 1, PRICE = 6, CHANGE = 4;                                             // what a cell of the way costs, a wood or a stone, and a cell that is not left as it is
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };

        readonly Construction town; readonly LandShape land; readonly Earthworks works; readonly Stairs stairs;
        public Action<string, bool> Toast; public Func<Building, int> Bridge;                     // the wood that a bridge to it takes, 0: none reaches; null: nobody asks
        public Approach(Construction town, LandShape land, Earthworks works, Stairs stairs) { this.town = town; this.land = land; this.works = works; this.stairs = stairs; }

        // what was found stays true until the ground, a building, a stair or a bridge changes
        (int, int, int, int) seen = (-1, -1, -1, -1); byte[] reach; readonly Dictionary<Building, Plan> plans = new Dictionary<Building, Plan>();
        void Fresh()
        {
            var now = (town.Version, works.Version, land.StairVersion, land.BridgeVersion); if (reach != null && now.Equals(seen)) return;
            seen = now; reach = town.Reach(); plans.Clear();
        }

        // nobody can walk to it: a building, a site or a ruin on this side of the clouds, not one the people of another land look after
        public bool Cut(Building b)
        {
            if (b == null || b.LocalCrew || b == town.Hall || town.Lands.Hidden(land.Idx(b.I, b.J))) return false;
            Fresh(); return !town.Reached(b, reach);
        }

        // the way to it; null where nobody needs one, or none can be made
        public Plan To(Building b)
        {
            if (!Cut(b)) return null; if (!plans.TryGetValue(b, out var p)) plans[b] = p = Seek(b, false) ?? Filled(b); return p;
        }

        // the first building of the town that needs a way which can be made, and which the store can pay for if so asked
        public Building Next(bool paid)
        {
            foreach (var b in town.List) { var p = b.Ruin ? null : To(b); if (p != null && (!paid || Lack(p) == "")) return b; }
            return null;
        }

        public string Lack(Plan p) => town.Lack(p.Wood, 0, p.Stone);
        public static int[] Cost(Plan p) => new[] { p.Wood, 0, p.Stone };

        public bool Make(Building b)
        {
            var p = To(b); if (p == null || works.Op != null) return false; string lack = Lack(p); if (lack != "") { Toast?.Invoke(lack, true); return false; }
            if (p.Levels.Count > 0 && !works.Even(p.Levels)) return false;
            if (p.Stairs.Count > 0) { town.Stock.Wood -= p.Wood; foreach (var s in p.Stairs) land.Stairs.Add(new Stair { A = s.A, B = s.B }); land.IndexStairs(); }
            town.Folk?.Wake(); Toast?.Invoke("Подход готов: " + Construction.DisplayName(b), false); return true;
        }

        // the cheapest way over cells and the levels they could have, from where the residents walk to the ring round the building; wet: over water too
        Plan Seek(Building b, bool wet)
        {
            int i0 = Math.Max(1, b.I - AROUND), j0 = Math.Max(1, b.J - AROUND), w = Math.Min(land.W - 2, b.I + AROUND) - i0 + 1, h = Math.Min(land.H - 2, b.J + AROUND) - j0 + 1, n = w * h * RISES;
            var dist = new double[n]; var from = new int[n]; for (int k = 0; k < n; k++) { dist[k] = double.MaxValue; from[k] = -1; }
            int Cell(int k) => land.Idx(i0 + k / RISES % w, j0 + k / RISES / w); int Level(int k) => LOW + k % RISES;
            int tries = 0; var open = new SortedSet<(double d, int k)>(); void Reach(int k, double d, int by) { if (d >= dist[k]) return; if (dist[k] < double.MaxValue) open.Remove((dist[k], k)); dist[k] = d; from[k] = by; open.Add((d, k)); }
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { int c = land.Idx(i0 + x, j0 + y), l = (int)land.Lvl(c); if (reach[c] != 0 && l >= LOW && l <= HIGH) Reach((y * w + x) * RISES + l - LOW, 0, -1); }
            while (open.Count > 0)
            {
                var (d, k) = open.Min; open.Remove(open.Min); int c = Cell(k), l = Level(k), was = (int)land.Lvl(c);
                if (town.InRing(c, b)) { var p = Trace(k, from, Cell, Level); if (Holds(p, b)) return p; if (++tries >= TRIES) return null; }
                for (int q = 0; q < 4; q++)
                {
                    int x = k / RISES % w + DX[q], y = k / RISES / w + DZ[q]; if (x < 0 || y < 0 || x >= w || y >= h) continue; int at = y * w + x, nc = land.Idx(i0 + x, j0 + y); if (land.Bld[nc] != 0 || town.Lands.Hidden(nc) || land.NeighbourAt(nc) || Passed(k, at, from)) continue; int has = (int)land.Lvl(nc);
                    for (int nl = Math.Max(LOW, l - 1); nl <= Math.Min(HIGH, l + 1); nl++)
                    {
                        double price = STEP; if (nl != has) { if (land.BridgeAt[nc] != 0 || has < LOW && town.Lands.BaseH[nc] < LOW && !(wet && Fills(nc)) || works.EarthReason(nc, nl, true) != "") continue; price += CHANGE + PRICE * Earthworks.Cost73(has, nl); }
                        Reach(at * RISES + nl - LOW, d + price, k);
                    }
                    if (l != was || has < LOW || has > HIGH || Math.Abs(has - l) < 2) continue;                       // both as they are: by a stair, one that stands there or a new one
                    if (land.StairJoins(c, nc)) Reach(at * RISES + has - LOW, d + STEP, k);
                    else { var s = stairs.Check(c % land.W, c / land.W, nc % land.W, nc / land.W); if (s.Ok) Reach(at * RISES + has - LOW, d + STEP + CHANGE + PRICE * s.Cost, k); }
                }
            }
            return null;
        }

        // whether the way so far has been over that cell already: it can have only one level
        static bool Passed(int k, int at, int[] from) { for (; k >= 0; k = from[k]) if (k / RISES == at) return true; return false; }

        Plan Trace(int k, int[] from, Func<int, int> cell, Func<int, int> level)
        {
            var p = new Plan();
            for (; k >= 0; k = from[k])
            {
                int c = cell(k), l = level(k), has = (int)land.Lvl(c); if (l != has && has < LOW && town.Lands.BaseH[c] < LOW) p.Wet = true; if (l != has) { p.Levels[c] = l; p.Stone += Earthworks.Cost73(has, l); }
                if (from[k] < 0) continue; int c0 = cell(from[k]), l0 = level(from[k]); if (Math.Abs(l - l0) < 2 || land.StairJoins(c0, c)) continue;
                p.Stairs.Add(new Stair { A = l0 < l ? c0 : c, B = l0 < l ? c : c0 }); p.Wood += Math.Abs(l - l0) * Core.Stairs.COST;
            }
            return p;
        }

        // the first building that will be cut off by what the earth tool is about to do; null: none
        int asked; Building cuts;
        public Building Cuts()
        {
            var op = works.Op; if (op == null || op.Cells.Count == 0) return null; Fresh(); int now = town.Version * 31 + land.StairVersion; foreach (var q in op.Cells) now = now * 397 ^ (q.Key * 37 + q.Value); if (now == asked) return cuts; asked = now;
            var was = new List<(int c, int h)>(); foreach (var q in op.Cells) { was.Add((q.Key, land.Heights[q.Key])); land.Heights[q.Key] = q.Value; }
            var then = town.Reach(); cuts = town.List.Find(b => !b.LocalCrew && town.Reached(b, reach) && !town.Reached(b, then)); foreach (var (c, h) in was) land.Heights[c] = h; return cuts;
        }

        // step U1175: a way over water that is filled up, where no bridge reaches or the bridge takes more
        Plan Filled(Building b)
        {
            if (Bridge == null || land.Region[land.Idx(b.I, b.J)] != land.Region[land.Idx(town.Hall.I, town.Hall.J)]) return null;       // between two lands the strait stays, there bridges are built
            int wood = Bridge(b); var p = Seek(b, true); return p != null && (wood == 0 || p.Wood + p.Stone < wood) ? p : null;
        }
        // water that may be filled up: nobody's boat lies there
        bool Fills(int c) { int i = c % land.W, j = c / land.W; return !town.List.Exists(b => (b.T == "pier" || b.T == "boats") && i >= b.I - 2 && i <= b.I + 3 && j >= b.J - 2 && j <= b.J + 3); }
        // the piers' boat finds its way out
        bool Sails() => town.Folk?.Bay == null || town.List.TrueForAll(b => b.T != "pier" || !b.Done || town.Folk.Bay.WaterRoute(b) != null);

        // the land as it would be then, looked at and put back: the building can be reached, and nothing else is cut off instead
        bool Holds(Plan p, Building b)
        {
            foreach (var s in p.Stairs) if (p.Levels.ContainsKey(s.A) || p.Levels.ContainsKey(s.B)) return false;
            var was = new List<(int c, int h)>(); foreach (var q in p.Levels) { was.Add((q.Key, land.Heights[q.Key])); land.Heights[q.Key] = q.Value; }
            int n = land.Stairs.Count, version = land.StairVersion; if (p.Stairs.Count > 0) { land.Stairs.AddRange(p.Stairs); land.IndexStairs(); }
            var then = town.Reach(); bool good = town.Reached(b, then); foreach (var o in town.List) if (good && o != b && town.Reached(o, reach) && !town.Reached(o, then)) good = false;
            if (p.Stairs.Count > 0) { land.Stairs.RemoveRange(n, land.Stairs.Count - n); land.IndexStairs(); land.StairVersion = version; }
            bool sails = !p.Wet || Sails(); foreach (var (c, h) in was) land.Heights[c] = h; return good && (sails || !Sails());                    // a boat that was shut in before stays so
        }
    }
}
