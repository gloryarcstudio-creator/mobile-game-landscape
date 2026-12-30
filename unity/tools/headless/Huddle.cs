using System; using System.Collections.Generic; using System.Linq; using TerraMir.Core; using TerraMir; using UnityEngine;

// huddle=1 (step U889): which animals stand or go in one another. Every animal is a bar along its model's z, as thick as the model is wide; two of a kind whose bars come nearer than HALF of that
// thickness are in one another. Said for every kind: in how much of its time in the picture, how near at worst, and where that was.
static class Huddle
{
    const float HALF = .55f, LEAST = .03f; sealed class Kind { public string Name; public double Times, In; public int Most; public float Worst = 9, X, Z, When, Long, Thick; }
    static readonly Dictionary<string, Kind> kinds = new Dictionary<string, Kind>(); static readonly Dictionary<Mesh, string> known = new Dictionary<Mesh, string>(); static readonly Dictionary<string, List<Bar>> now = new Dictionary<string, List<Bar>>(); static int frame = -1;
    struct Bar { public Vector3 A, M, B; public float Thick; }
    public static readonly string Say = Environment.GetEnvironmentVariable("HUDDLE") ?? "-"; static float said; public static bool On;
    // huddle=2 (step U890): and who stands in one of another kind, residents with them; HUDDLE=ONE/OTHER prints every place of such a pair
    static bool mixed; static readonly HashSet<Mesh> people = new HashSet<Mesh>(); static readonly HashSet<int> bodies = new HashSet<int>(); sealed class Pair { public int Times; public float Worst = 9, X, Y, Z, When; } static readonly SortedDictionary<string, Pair> pairs = new SortedDictionary<string, Pair>();
    public static void Begin(bool all)
    {
        On = true; Unlaid(); mixed = all; Rec.Watch += Look; if (!all) return; for (int k = 0; k < FigureShape.BODIES; k++) bodies.Add(FigureShape.Body(k).n);
        Rec.Made += (m, a) => { if (a != null && a.shader != null && a.shader.name == "TerraMir/Person" && bodies.Contains(m.vertexCount)) people.Add(m); };
    }

    // step U1143: and in what the residents' scenes have put on the ground; THINGS=0: as if the game did not know of it
    static readonly HashSet<string> laid = new HashSet<string>(Bystanders.Things);
    static void Unlaid() { if (laid.Count > 0 && Environment.GetEnvironmentVariable("THINGS") == "0") ((HashSet<string>)Bystanders.Things).Clear(); }

    static string Of(Mesh m)
    {
        if (known.TryGetValue(m, out var s)) return s; string n = m.name; foreach (var f in new[] { "Building ", "Site " }) if (n.StartsWith(f)) n = n.Substring(f.Length); n = n.Split(' ')[0]; var l = Draws.Book?.Of(n); return known[m] = l != null && l.Any(k => Calls.Has(Draws.Book.List[k].k)) || n.EndsWith("_body") || laid.Contains(n) ? n : null;
    }

    // step U987: and who stands in the trunk of a scene's own tree, in a mound, a rock or a shrub: how wide they are at the foot
    static readonly Dictionary<string, float> PROPS = new Dictionary<string, float> { ["shk_tree"] = .05f, ["leo_tree"] = .10f, ["bao_tree"] = .27f, ["chm_branch"] = .04f, ["nkt_shrub"] = .12f, ["kdu_shrub"] = .17f, ["kkr_palm"] = .08f, ["atr_mound"] = .36f, ["pgl_mound"] = .30f, ["mng_mound"] = .38f, ["ah_mound"] = .32f, ["lct_nest"] = .30f, ["agm_rock"] = .9f, ["klp_rock"] = .24f, ["cht_rock"] = .48f, ["bbn_rock"] = .5f, ["kkr_rock"] = .25f, ["plh_rocks"] = .2f, ["dmn_rocks"] = .5f, ["rdn_stone"] = .9f, ["odp_stone"] = .9f, ["kry_rock"] = .42f, ["brd_stump"] = .17f, ["hmk_nest"] = .16f, ["drg_stick"] = .02f, ["pgz_stick"] = .02f };
    static readonly List<(string n, Vector3 at, float r)> props = new List<(string, Vector3, float)>(); static readonly Dictionary<Mesh, string> bare = new Dictionary<Mesh, string>();
    static string Bare(Mesh m) { if (bare.TryGetValue(m, out var s)) return s; string n = m.name; foreach (var f in new[] { "Building ", "Site " }) if (n.StartsWith(f)) n = n.Substring(f.Length); return bare[m] = n.Split(' ')[0]; }

    static void Look(Mesh m, Matrix4x4[] at, int n)
    {
        if (mixed && PROPS.TryGetValue(Bare(m), out float foot)) { if (Time.frameCount != frame) { Count(); frame = Time.frameCount; } for (int k = 0; k < n; k++) { var q = at[k]; props.Add((Bare(m), new Vector3(q.m03, q.m13, q.m23), foot * Mathf.Sqrt(q.m00 * q.m00 + q.m10 * q.m10 + q.m20 * q.m20))); } return; }
        if (Time.frameCount != frame) { Count(); frame = Time.frameCount; } if (people.Contains(m)) return; string s = Of(m); if (s == null || n == 0) return; if (!now.TryGetValue(s, out var l)) now[s] = l = new List<Bar>(); var b = m.bounds; float w = b.size.x, d = b.size.z; if (Math.Max(w, d) <= 0) return; bool wide = w > d; float thick = Math.Min(w, d), half = (Math.Max(w, d) - thick) / 2;
        for (int k = 0; k < n; k++)
        {
            var q = at[k]; float size = Mathf.Sqrt(q.m00 * q.m00 + q.m10 * q.m10 + q.m20 * q.m20); if (size * thick < LEAST) continue; var along = wide ? new Vector3(half, 0, 0) : new Vector3(0, 0, half);
            l.Add(new Bar { A = q.MultiplyPoint3x4(b.center - along), M = q.MultiplyPoint3x4(b.center), B = q.MultiplyPoint3x4(b.center + along), Thick = thick * size });
        }
    }

    // how near two lines come, by five places of each
    static float Between(in Bar a, in Bar b) { float d = 9; for (int i = 0; i < 5; i++) for (int j = 0; j < 5; j++) d = Math.Min(d, (Vector3.Lerp(a.A, a.B, i / 4f) - Vector3.Lerp(b.A, b.B, j / 4f)).magnitude); return d; }

    // step U980: who stands or goes in a house of the neighbours, whose cells are on no list of buildings
    static LandView town; static readonly Dictionary<string, (int n, float x, float z, float t)> homes = new Dictionary<string, (int, float, float, float)>(); static int looks;
    static void Homes()
    {
        if (town == null) town = UnityEngine.Object.FindFirstObjectByType<LandView>(); if (town == null) return; looks++;
        foreach (var (s, l) in now) foreach (var b in l) { TerraMath.Unwarp(b.M.x, -b.M.z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!town.Land.Inb(i, j) || !town.Land.NeighbourAt(town.Land.Idx(i, j)) || b.M.y > town.Land.StandY(gx, gz) + .7) continue; homes.TryGetValue(s, out var h); homes[s] = h.n == 0 ? (1, (float)gx, (float)gz, Time.time) : (h.n + 1, h.x, h.z, h.t); }
    }

    static void Mixed()
    {
        Homes();
        if (Say[0] == '@' && Time.time > said + 3)      // HUDDLE=@x,z: who is within a cell and a half of there
        {
            var p = Say.Substring(1).Split(',').Select(q => float.Parse(q, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); said = Time.time;
            Console.WriteLine($"NEAR {Time.time:0}: " + string.Join("; ", now.SelectMany(q => q.Value.Where(b => Math.Abs(b.M.x - p[0]) < 1.5f && Math.Abs(-b.M.z - p[1]) < 1.5f).Select(b => $"{q.Key} {b.M.x:0.00},{b.M.y:0.00},{-b.M.z:0.00} {(b.B - b.A).magnitude + b.Thick:0.00}x{b.Thick:0.00}"))));
        }
        var all = now.SelectMany(p => p.Value.Select(b => (p.Key, b))).ToList();
        foreach (var q in props) foreach (var (n, b) in all)
        {
            if (Math.Abs(b.M.y - q.at.y) > .45f) continue; float d = 9; for (int i = 0; i < 5; i++) { var o = Vector3.Lerp(b.A, b.B, i / 4f) - q.at; o.y = 0; d = Math.Min(d, o.magnitude); } float room = (q.r + b.Thick / 2) * .75f; if (d > room) continue;
            string key = q.n + "<" + n; if (!pairs.TryGetValue(key, out var p)) pairs[key] = p = new Pair(); p.Times++; if (d / room < p.Worst) { p.Worst = d / room; p.X = b.M.x; p.Y = b.M.y; p.Z = -b.M.z; p.When = Time.time; }
        }
        for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count; j++)
        {
            var (n, a) = all[i]; var (o, b) = all[j]; if (n == o) continue; float reach = (a.B - a.A).magnitude + (b.B - b.A).magnitude + a.Thick + b.Thick; if (Math.Abs(a.M.x - b.M.x) > reach || Math.Abs(a.M.z - b.M.z) > reach) continue;
            float d = Between(a, b) / ((a.Thick + b.Thick) / 2); if (d > HALF) continue; string key = string.CompareOrdinal(n, o) < 0 ? n + "/" + o : o + "/" + n; if (!pairs.TryGetValue(key, out var p)) pairs[key] = p = new Pair(); p.Times++;
            if (key == Say && Time.time > said + 3) { said = Time.time; Console.WriteLine($"HUDDLE {key} at {Time.time:0.0}: {a.M.x:0.00},{a.M.y:0.00},{-a.M.z:0.00} {b.M.x:0.00},{b.M.y:0.00},{-b.M.z:0.00}"); }
            if (d < p.Worst) { p.Worst = d; p.X = a.M.x; p.Y = a.M.y; p.Z = -a.M.z; p.When = Time.time; }
        }
    }

    // step U1100: residents by where the game says they are drawn, with the scene they are in: their figures have had other models since U818, and were not found any more
    static void Residents()
    {
        if (town == null) town = UnityEngine.Object.FindFirstObjectByType<LandView>(); if (town?.Folk == null) return;
        foreach (var f in town.Folk.People)
        {
            if (f.Swim) continue; Folk.Drawn(f, out double x, out double y, out double z); var at = new Vector3((float)x, (float)y + .15f, -(float)z); string s = "resident " + (town.Doings.SceneOf?.Invoke(f)?.GetType().Name ?? (f.Rest ? "rest" : f.State));
            if (!now.TryGetValue(s, out var l)) now[s] = l = new List<Bar>(); l.Add(new Bar { A = at, M = at, B = at, Thick = .2f });
        }
    }

    static void Count()
    {
        if (mixed && frame % 10 == 0) { Residents(); Mixed(); } props.Clear();
        foreach (var (s, l) in now)
        {
            if (l.Count < 2) { l.Clear(); continue; } if (!kinds.TryGetValue(s, out var k)) kinds[s] = k = new Kind { Name = s }; k.Times++; int most = 0;
            for (int i = 0; i < l.Count; i++) { int with = 0; for (int j = 0; j < l.Count; j++) { if (i == j) continue; float t = Math.Min(l[i].Thick, l[j].Thick), d = Between(l[i], l[j]) / t; if (d > HALF) continue; with++; if (d < k.Worst) { k.Worst = d; k.X = l[i].M.x; k.Z = -l[i].M.z; k.When = Time.time; k.Thick = t; k.Long = (l[i].A - l[i].B).magnitude + l[i].Thick; } } most = Math.Max(most, with); }
            if (most > 0) { k.In++; if (s == Say && Time.time > said + 3) { said = Time.time; Console.WriteLine($"HUDDLE {s} {most} at {Time.time:0.0}: " + string.Join(" ", l.Select(b => $"{b.M.x:0.00},{b.M.y:0.00},{-b.M.z:0.00}"))); } } k.Most = Math.Max(k.Most, most); l.Clear();
        }
    }

    public static void Tell()
    {
        // step U978: how many free level cells the yard (4 x 4) and the meadow (6 x 6, 8 x 8, 10 x 10) of each farm have for its animals
        var v = UnityEngine.Object.FindFirstObjectByType<LandView>(); if (v != null) foreach (var f in v.Sites.List.Where(b => b.T == "farm" || b.T == "weaver")) { int Free(int r) { int n = 0; for (int j = f.J - r; j <= f.J + 1 + r; j++) for (int i = f.I - r; i <= f.I + 1 + r; i++) if (v.Land.Inb(i, j) && v.Flock.Land(v.Land.Idx(i, j), f)) n++; return n; } Console.WriteLine($"{f.T} at {f.I},{f.J}: free {Free(1)}, {Free(2)}, {Free(3)}, {Free(4)}{(f.Done && !f.Ruin ? "" : " (not built)")}"); }
        foreach (var h in homes.OrderByDescending(h => h.Value.n).Take(24)) Console.WriteLine($"home {h.Key,-16} {h.Value.n / (double)looks:0.00} at a time, first at {h.Value.x:0.0},{h.Value.z:0.0} after {h.Value.t:0} s");
        Count(); foreach (var (n, p) in pairs.OrderByDescending(p => p.Value.Times)) Console.WriteLine($"mixed {n,-28} {p.Times}, nearest {p.Worst:0.00} at {p.X:0.0},{p.Z:0.0} after {p.When:0} s"); foreach (var k in kinds.Values.Where(k => k.In > 0).OrderByDescending(k => k.In)) Console.WriteLine($"huddle {k.Name,-16} in one another in {k.In:0} of {k.Times:0} pictures ({k.In * 100 / k.Times:0}%), up to {k.Most} at one, nearest {k.Worst:0.00} of its thickness at {k.X:0.0},{k.Z:0.0} after {k.When:0} s; {k.Long:0.00} long, {k.Thick:0.00} thick"); Console.WriteLine($"huddles: {kinds.Values.Count(k => k.In > 0)} of {kinds.Count} kinds");
    }
}
