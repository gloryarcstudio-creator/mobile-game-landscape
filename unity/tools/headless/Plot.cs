// plot=I0,J0,I1,J1: a map of the land in letters: ~ water, . sand, , low, g golden grass, letters for the trees by what they are drawn as, B a building, R a rock, o anything else
using System; using System.Text; using TerraMir; using TerraMir.Core;
static class Plot
{
    public static void Print(LandShape land, string box)
    {
        var b = Array.ConvertAll(box.Split(','), int.Parse); int gold = 0, trees = 0;
        for (int j = b[1]; j <= b[3]; j++)
        {
            var s = new StringBuilder(j.ToString("000") + " "); for (int i = b[0]; i <= b[2]; i++)
            {
                int c = land.Idx(i, j); bool g = Glades.Golden(land, c) > 0; if (g) gold++; string zone = Flora.TreeZone(c, land.W, land.ArtRevision);
                if (land.Obj[c] == Flora.T_TREE && land.Climate[c] == Dweller.SAND) trees++;
                s.Append(land.Heights[c] < 1 ? '~' : land.Bld[c] != 0 ? 'B' : land.Rock[c] != 0 ? 'R' : land.Obj[c] == Flora.T_TREE ? (zone == Palms.TREE ? (g ? 'A' : 'P') : 'T') : land.Obj[c] != 0 ? 'o' : g ? 'g' : land.Climate[c] == Dweller.SAND ? (land.Heights[c] < 2 ? '.' : land.Heights[c] == 2 ? '-' : '=') : ' ');
            }
            Console.WriteLine(s);
        }
        Console.WriteLine($"golden {gold}, trees of the sands {trees}");
    }
    // reach=I0,J0,I1,J1 (step U1175): the levels of the land, in brackets where nobody can walk to, a building as its first two letters; below it what every building cut off is offered
    public static void Reach(LandView v, string box)
    {
        var b = Array.ConvertAll(box.Split(','), int.Parse); var reach = v.Sites.Reach(); var land = v.Land; var t = new StringBuilder("     "); for (int i = b[0]; i <= b[2]; i++) t.Append(i.ToString("00") + "  "); Console.WriteLine(t);
        for (int j = b[1]; j <= b[3]; j++)
        {
            var s = new StringBuilder(j.ToString("000") + "  "); for (int i = b[0]; i <= b[2]; i++)
            {
                int c = land.Idx(i, j); var at = land.Bld[c] > 0 && land.Bld[c] <= v.Sites.List.Count ? v.Sites.List[land.Bld[c] - 1] : null; s.Append(at != null ? (at.Done ? at.T.Substring(0, 2) : at.T.Substring(0, 1).ToUpper() + "?") + "  " : (reach[c] == 0 ? "[" : " ") + (int)land.Lvl(c) + (reach[c] == 0 ? "]" : land.BridgeAt[c] != 0 ? "=" : land.Obj[c] != 0 ? "o" : land.Rock[c] != 0 ? "R" : " ") + " ");
            }
            Console.WriteLine(s);
        }
        foreach (var q in v.Sites.List) if (v.Sites.Access != null && v.Sites.Access.Cut(q)) { var p = v.Sites.Access.To(q); Console.WriteLine($"cut off: {q.T} {q.I},{q.J}: " + (p == null ? "no way" : $"wood {p.Wood} stone {p.Stone}{(p.Wet ? ", water filled up" : "")}, " + string.Join(" ", System.Linq.Enumerable.Select(p.Levels, l => $"{l.Key % land.W},{l.Key / land.W} to {l.Value}"))) + (Crossing.Toward(v.Bridges, land, v.Lands, reach, Crossing.Doorstep(v.Sites, q).Contains, out int all) is BridgeCheck r ? $"; a bridge from {r.Br.Ai},{r.Br.Aj} of {r.Br.N}, {all} in all" : "; no bridge")); }
        for (int j = b[1]; j <= b[3]; j++) for (int i = b[0]; i <= b[2]; i++) for (int d = 0; d < 4; d++)      // why no stair stands at the border of what is cut off, and why its two cells stay as they are
        {
            int ni = i + (d == 0 ? 1 : d == 1 ? -1 : 0), nj = j + (d == 2 ? 1 : d == 3 ? -1 : 0), c = land.Idx(i, j), n = land.Idx(ni, nj); if (!land.Inb(ni, nj) || reach[c] == 0 || reach[n] != 0 || land.Heights[n] < 2 || land.Bld[n] != 0) continue;
            Console.WriteLine($"border {i},{j} level {land.Heights[c]} to {ni},{nj} level {land.Heights[n]}: stair «{v.Stairs.Check(i, j, ni, nj).Why}», this side «{v.Works.EarthReason(c, land.Heights[c] + 1, true)}», that side «{v.Works.EarthReason(n, land.Heights[n] - 1, true)}»");
        }
        foreach (var q in land.Stairs) if (q.A % land.W >= b[0] && q.A % land.W <= b[2] && q.A / land.W >= b[1] && q.A / land.W <= b[3]) Console.WriteLine($"stair {q.A % land.W},{q.A / land.W} to {q.B % land.W},{q.B / land.W}");
    }
}
static class Sorts { public static void Print(FloraView f) { var k = (System.Collections.IDictionary)typeof(FloraView).GetField("kinds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(f); foreach (System.Collections.DictionaryEntry e in k) { UnityEngine.Mesh M(string n) => (UnityEngine.Mesh)e.Value.GetType().GetField(n).GetValue(e.Value); int T(UnityEngine.Mesh m) => m == null ? 0 : m.triangles.Length / 3; Console.WriteLine($"SORT {e.Key} {T(M("Mesh"))} {T(M("LowMesh"))}"); } } }
