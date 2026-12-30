// wade=1 (step U1176): which residents and children stand in the water up to their knees and deeper, by what they do there. Looked at once a second.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core;
static class Wade
{
    static LandView v; static readonly SortedDictionary<string, double[]> kinds = new SortedDictionary<string, double[]>(); public static bool On; static double wait; static int looks; static readonly SortedDictionary<string, int> cells = new SortedDictionary<string, int>();
    public static void Begin(LandView view) { v = view; On = true; }
    static void Note(string what, double x, double z, double y)
    {
        if (!kinds.TryGetValue(what, out var k)) kinds[what] = k = new double[5]; k[0]++; double ground = v.Land.StandY(x, z), deep = LandShape.WATER - ground; if (!v.Land.Drowned(x, z) || y > ground + .1) return; k[1]++; string at = $"{what} {(int)x},{(int)z} level {v.Land.Heights[v.Land.Idx((int)x, (int)z)]}{(v.Land.Drowned(v.Land.Idx((int)x, (int)z)) ? ", its middle too" : "")}"; cells.TryGetValue(at, out int many); cells[at] = many + 1; if (deep > k[2]) { k[2] = deep; k[3] = x; k[4] = z; }
    }
    static string Kind(int c) => c < 0 ? "?" : v.Decor.Set.kinds.FirstOrDefault(d => d.t == v.Land.Obj[c])?.k ?? "obj" + v.Land.Obj[c];
    public static void Look(double dt)
    {
        if (!On || (wait -= dt) > 0) return; wait = 1; looks++;
        foreach (var f in v.Folk.People) Note(f.Rest ? "rests at " + Kind(f.RestC) + (f.Icv == 2 ? " as a buyer" : "") : "resident " + f.State + " " + (f.JobKind ?? ""), f.X, f.Z, f.Y);
        foreach (var h in v.Kids.List) if (h.Shown) Note("child " + h.St + " at " + (h.St != "play" ? "" : h.Pk >= 1000 ? "game " + h.Pk : Kind(h.Play) + " " + h.Pk), h.X, h.Z, h.Y);
    }
    public static void Tell()
    {
        Console.WriteLine($"wade: looked {looks} times"); foreach (var q in kinds.Where(q => q.Value[1] > 0).OrderByDescending(q => q.Value[1])) Console.WriteLine($"wade {q.Key}: {q.Value[1]} of {q.Value[0]}, {q.Value[2]:0.00} deep at {q.Value[3]:0.0} {q.Value[4]:0.0}");
        foreach (var q in cells.OrderByDescending(q => q.Value).Take(14)) Console.WriteLine($"wade place {q.Key}: {q.Value}");
        Console.WriteLine("wade dry: " + string.Join(", ", kinds.Where(q => q.Value[1] == 0).Select(q => q.Key + " " + q.Value[0])));
    }
}
