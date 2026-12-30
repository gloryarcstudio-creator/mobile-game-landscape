// careless=SEED[,TIMES] (step U885): in the first TIMES times (default one) the robot does something thoughtless every two seconds beside what it is
// asked for: builds and digs anywhere, fells the wood round the hall, pulls houses down, sends workers away. Afterwards it plays on as always, and
// whatever it could not get out of any more shows in «waited for» and «could not». More in one time: careless=SEED,TIMES,EACH (a deed every EACH s).
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core;
static partial class Robot
{
    public static string Carelessness = ""; static Random luck; static readonly Dictionary<string, int> silly = new Dictionary<string, int>(); static int sillyTimes = 1, sillyEach = 2, calls;
    // what the game offers against it (Core/Approach): the way's cost, or that it knows none
    static string Path(Building b) { if (S.Access == null) return ""; var p = S.Access.To(b); return p == null ? " NO WAY OFFERED" : $" (a way for wood {p.Wood} stone {p.Stone})"; }
    static void Careless(int session)
    {
        if (Carelessness == "") return; if (luck == null) { var q = Carelessness.Split(',').Select(int.Parse).ToArray(); sillyTimes = q.Length > 1 ? q[1] : 1; sillyEach = q.Length > 2 ? q[2] : 2; luck = new Random(q[0] * 1000 + session); }
        if (session >= sillyTimes || ++calls % Math.Max(1, sillyEach / 2) != 0) return; var L = v.Land; var hall = S.Hall; int Near() { int r = 3 + luck.Next(9), i = hall.I + luck.Next(-r, r + 1), j = hall.J + luck.Next(-r, r + 1); return L.Inb(i, j) ? L.Idx(i, j) : L.Idx(hall.I, hall.J); }
        void Did(string what, bool ok) { string key = what + (ok ? "" : " refused"); silly.TryGetValue(key, out int n); silly[key] = n + 1; }
        T Any<T>(IList<T> of) => of.Count == 0 ? default : of[luck.Next(of.Count)];
        var mine = S.List.Where(b => !b.Ruin && b.T != "hall").ToList();
        switch (luck.Next(16))
        {
            case 0: case 1: case 2: { string kind = Any(Construction.Menu.Where(t => S.LockReason(t) == "" && S.Lack(t) == "").ToList()); if (kind == null) return; for (int t = 0; t < 60; t++) { int c = Near(); if (S.PlaceCheck(c % L.W, c / L.W, kind) == "") { Did("built", S.Place(c % L.W, c / L.W, kind) != null); return; } } Did("built", false); return; }
            case 3: case 4: { string key = Any(v.Decor.Kinds.Keys.Where(t => v.Decor.Lack(t) == "").ToList()); if (key == null) return; for (int t = 0; t < 20; t++) if (v.Decor.Place(Near(), key)) { Did("decoration", true); return; } Did("decoration", false); return; }
            case 5: case 6: case 7: case 8:
            {
                var w = v.Works; w.Cancel(); w.Mode = luck.Next(4) == 0 ? EarthMode.Raise : EarthMode.Lower; w.Brush = 1; int at = Near(), many = 1 + luck.Next(6), deep = 1 + luck.Next(3);
                for (int k = 0; k < many; k++) { int c = at + (luck.Next(2) == 0 ? k : k * L.W); if (c >= L.N) break; for (int t = 0; t < deep; t++) { w.SaveCheckpoint(); w.BeginStroke(c); w.EndStroke(); } while (w.Short) { w.Undo(); if (w.Op == null || w.Op.Stone == 0) break; } if (w.Short) break; }
                bool ok = !w.Short && w.Op != null && w.Confirm(); if (!ok) w.Cancel(); Did(w.Mode == EarthMode.Raise ? "raised" : "dug", ok); return;
            }
            case 9: case 10: for (int k = 0; k < 30; k++) { int c = Near(); if (v.Folk.Mark[c] == 0 && (L.Obj[c] == Flora.T_TREE || L.Obj[c] == Flora.T_BOULDER || L.Obj[c] == Flora.T_BUSH)) v.Folk.ToggleMark(c); } Did("marked for clearing", true); return;
            case 11: { var b = Any(mine); if (b != null) Did("pulled down", S.Demolish(b)); return; }
            case 12: { var b = Any(mine.Where(q => q.Done && Construction.MaxW(q) > 0).ToList()); if (b != null) Did("worker sent away", v.Folk.RemoveWorker(b)); return; }
            case 13: { var b = Any(mine.Where(q => Construction.MoveRefusal(q) == "").ToList()); if (b == null) return; for (int t = 0; t < 30; t++) { int c = Near(); if (S.MoveCheck(b, c % L.W, c / L.W) == "") { Did("moved", S.Move(b, c % L.W, c / L.W) != null); return; } } return; }
            case 14: { int c = Near(); var r = Any(v.Bridges.From(c % L.W, c / L.W)); if (r != null) Did("bridge", v.Bridges.Build(r)); return; }
            default: { int c = Near(); if (!PathStroke.CanLay(L, v.Lands, c)) return; var st = new PathStroke(L, v.Lands, v.Works.Surface); st.Begin(c % L.W, c / L.W); st.End(); Did("path", true); return; }
        }
    }
    // why nothing near the hall is good enough for it: the reasons with the number of places
    static string WhyNowhere(string kind)
    {
        var sums = new Dictionary<string, int>(); for (int j = S.Hall.J - 12; j <= S.Hall.J + 12; j++) for (int i = S.Hall.I - 12; i <= S.Hall.I + 12; i++) { if (!v.Land.Inb(i, j) || v.Land.Heights[v.Land.Idx(i, j)] < 2) continue; string why = S.PlaceCheck(i, j, kind); if (why == "") why = "GOOD"; sums.TryGetValue(why, out int n); sums[why] = n + 1; }
        return string.Join("; ", sums.OrderByDescending(p => p.Value).Take(6).Select(p => p.Value + " " + p.Key));
    }
    static bool Beside(int c, byte[] reach) { foreach (int n in new[] { c - 1, c + 1, c - v.Land.W, c + v.Land.W }) if (n >= 0 && n < v.Land.N && reach[n] != 0) return true; return reach[c] != 0; }
    /// How many cells can be walked to from this one: a resident on five of them is marooned.
    static int Piece(int from)
    {
        var land = v.Land; var seen = new HashSet<int> { from }; var next = new Queue<int>(); next.Enqueue(from);
        while (next.Count > 0) { int c = next.Dequeue(); foreach (int n in new[] { c - 1, c + 1, c - land.W, c + land.W }) if (n >= 0 && n < land.N && Math.Abs(n % land.W - c % land.W) < 2 && !seen.Contains(n) && v.Folk.CanStep(c, n)) { seen.Add(n); next.Enqueue(n); } }
        return seen.Count;
    }

    static void Regrets()
    {
        var reach = S.Reach(); var lost = S.List.Where(b => !b.LocalCrew && !(b.Ruin && v.Lands.Hidden(v.Land.Idx(b.I, b.J))) && !b.Ruin && !S.Reached(b, reach)).ToList(); if (lost.Count > 0) Say("nobody can walk to: " + string.Join(", ", lost.Select(b => $"{b.T} {b.I},{b.J}{(b.Done ? "" : " (a site)")}{Path(b)}")));
        int all = 0, near = 0, grown = 0; for (int c = 0; c < v.Land.N; c++) if (v.Land.Obj[c] == Flora.T_TREE && !v.Lands.Hidden(c)) { all++; if (Beside(c, reach)) { near++; if (v.Folk.GrowS[c] >= .6) grown++; } }
        Say($"trees: {all}, {near} of them within reach, {grown} fit to be felled");
        var alone = v.Folk.People.Where(f => reach[v.Folk.CellOf(f)] == 0).ToList(); if (alone.Count > 0) Say(alone.Count + " residents stand where nobody can walk to: " + string.Join("; ", alone.Take(9).Select(f => $"{f.X:0.0},{f.Z:0.0} land {v.Land.Region[v.Folk.CellOf(f)]} level {v.Land.Heights[v.Folk.CellOf(f)]}, {Piece(v.Folk.CellOf(f))} cells to walk on, {f.Role?.T ?? "no work"} {f.State}")));
        if (silly.Count > 0) Say("careless: " + string.Join(", ", silly.OrderBy(p => p.Key).Select(p => p.Key + " " + p.Value)));
    }
}
