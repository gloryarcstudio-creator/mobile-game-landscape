// among=SECONDS (step U917): animals and residents whose feet are inside a decoration as it is drawn, in a raised flower bed or through a bench: who, in what, for how long and how deep.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Among
{
    const float CELL = .06f, LEAST = .05f, MOST = .42f; static readonly Dictionary<long, List<(float y, string of)>> tops = new Dictionary<long, List<(float, string)>>();
    static long Key(float x, float z) => ((long)Math.Floor(x / CELL) << 32) ^ (uint)(int)Math.Floor(z / CELL);
    sealed class Kind { public double Times; public float Deep; public string At = ""; }
    // walls=1 (step U923): whose feet are on the cells of a finished building instead, below its roof
    public static bool Walls;
    // stones=1 (step U970): in one of the large stones of the headland
    public static bool Stones;
    // thorns=1 (step U956): what is drawn on the ground within so far of a cactus or an agave instead
    public static bool Thorns; const float PRICKS = .30f;
    static void Prick(LandView v, float seconds, Action<float> step)
    {
        var plants = new List<Lawn.Sprig>(); var one = new List<Lawn.Sprig>(); for (int c = 0; c < v.Land.N; c++) if (v.Land.Thorny(c)) { one.Clear(); v.Land.Under.Fill(c, 0, one); plants.AddRange(one); }
        var all = new Dictionary<string, (int n, string at)>(); int frames = 0;
        void One(string who, Vector3 p) { foreach (var s in plants) { var at = LandView.ToWorld(s.X, s.Y, s.Z); if (Math.Abs(at.y - p.y) < .5f && Mathf.Abs(at.x - p.x) < PRICKS && Mathf.Abs(at.z - p.z) < PRICKS) { all.TryGetValue(who, out var k); all[who] = (k.n + 1, $"{s.X:0.0},{s.Z:0.0} at {Time.time:0}"); } } }
        Rec.Watch += (m, at, n) => { for (int q = 0; q < n; q++) One(m.name, (Vector3)at[q].GetColumn(3)); };
        for (float t = 0; t < seconds; t += .1f) { step(.1f); frames++; foreach (var f in v.Folk.People) { Folk.Drawn(f, out double x, out double y, out double z); One("resident", LandView.ToWorld(x, y, z)); } }
        Console.WriteLine($"thorny plants: {plants.Count}; {frames} frames"); foreach (var k in all.OrderByDescending(k => k.Value.n).Take(45)) Console.WriteLine($"  {k.Key,-44} {(double)k.Value.n / frames,6:0.00} at a time, {k.Value.at}");
    }
    // plants=1 (step U1185): residents inside a bush or in the trunk of a tree, and animals whose middle is there
    public static bool Plants;
    static void Grown(LandView v, float seconds, Action<float> step)
    {
        var land = v.Land; var all = new Dictionary<string, (int n, double deep, string at)>(); int frames = 0; var where = new Dictionary<string, (int n, double deep)>(); Folk.Person who_ = null;
        void One(string who, double x, double z, double y)
        {
            TerraMath.Unwarp(x, z, out double gx, out double gz); int ci = (int)Math.Floor(gx), cj = (int)Math.Floor(gz); for (int j = cj - 1; j <= cj + 1; j++) for (int i = ci - 1; i <= ci + 1; i++)
            {
                if (!land.Inb(i, j)) continue; int c = land.Idx(i, j), o = land.Obj[c]; bool bush = o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY; if (!bush && o != Flora.T_TREE) continue; var at = Flora.Place(land, c, 1); double d = Math.Sqrt((x - at.X) * (x - at.X) + (z - at.Z) * (z - at.Z)), deep = (bush ? Elbows.BUSH : Elbows.TRUNK) * at.Scale - d; if (deep < .05 || Math.Abs(y - land.CurY[c]) > .4) continue;
                if (who_ != null && (who_.State == "walk" || who_.State == "idle")) { string w = (who_.State == "idle" ? $"idle rest {who_.Rest} chat {who_.Chat} load {who_.Load} carry {who_.CarryR} sit {who_.SitY} at {who_.X:0.00},{who_.Z:0.00} " : "") + $"{(bush ? "bush" : "tree")} {i},{j} step {(int)Math.Round(Math.Atan2(-who_.DX, who_.DZ) * 57.3)}:{Math.Sqrt(who_.DX * who_.DX + who_.DZ * who_.DZ):0.0} way {Math.Round(who_.Rot * 57.3 / 30) * 30}"; where.TryGetValue(w, out var u); where[w] = (u.n + 1, Math.Max(u.deep, deep)); }
                string key = who + (bush ? " in a bush" : " in a tree"); all.TryGetValue(key, out var k); all[key] = (k.n + 1, Math.Max(k.deep, deep), deep > k.deep ? $"{x:0.00},{z:0.00} at {Time.time:0}" : k.at);
            }
        }
        Rec.Watch += (m, at, n) => { string s = m.name; foreach (var f in new[] { "Building ", "Site " }) if (s.StartsWith(f)) s = s.Substring(f.Length); s = s.Split(' ')[0]; if (!(Draws.Book?.Of(s) is List<int> e) || e.Count == 0 || s.StartsWith("dec_") || s.StartsWith("bld_") || m.bounds.size.magnitude < .25f || Math.Abs(m.bounds.min.y) > .05f) return; for (int k = 0; k < n; k++) One(s, at[k].m03, -at[k].m23, at[k].m13); };
        for (float t = 0; t < seconds; t += .1f) { step(.1f); frames++; foreach (var f in v.Folk.People) { Folk.Drawn(f, out double x, out double y, out double z); who_ = f; One("resident " + (v.Doings.SceneOf?.Invoke(f)?.GetType().Name ?? f.State + (f.State == "walk" && f.Path != null && f.Pi >= f.Path.Count - 1 ? " last" : "")), x, z, y); who_ = null; } foreach (var h in v.Kids.List) if (h.Ok && h.Shown && h.St != "in") One("child " + h.St + (h.St == "play" ? " " + v.Doings.Kid(h) : ""), h.X + h.Wx, h.Z + h.Wz, h.Y); }
        Console.WriteLine($"{v.Folk.People.Count} residents, {frames} frames"); foreach (var k in all.OrderByDescending(k => k.Value.n).Take(45)) Console.WriteLine($"  {k.Key,-44} {(double)k.Value.n / frames,6:0.000} at a time, up to {k.Value.deep:0.00} deep, {k.Value.at}");
        foreach (var k in where.OrderByDescending(k => k.Value.n).Take(24)) Console.WriteLine($"   at {k.Key}: {k.Value.n} frames, up to {k.Value.deep:0.00}");
    }
    public static void Watch(LandView v, float seconds, Action<float> step)
    {
        if (Plants) { Grown(v, seconds, step); return; }
        if (Thorns) { Prick(v, seconds, step); return; }
        Rec.Keep = true; step(.05f); Rec.Keep = false; var seen = new HashSet<string>(); foreach (var d in Rec.Draws)
        {
            string s = d.mesh.name; int k = Stones ? (Boulders.Is(s) || s == "bougainvillea" || s == "sageGarden" || s == "lavender" || s == "hibiscus" ? 0 : -1) : s.IndexOf("dec_"); if (k < 0) continue; s = s.Substring(k).Split(' ')[0]; seen.Add(s); var c = d.mesh.V; var tri = d.mesh.Sub[d.part];
            for (int q = 0; q < d.n; q++) for (int i = 0; i + 2 < tri.Length; i += 3)
            {
                var a = d.at[q].MultiplyPoint3x4(c[tri[i]]); var b = d.at[q].MultiplyPoint3x4(c[tri[i + 1]]); var e = d.at[q].MultiplyPoint3x4(c[tri[i + 2]]); var n = Vector3.Cross(b - a, e - a); if (n.y < .5f * n.magnitude || n.magnitude < .002f) continue;
                for (float x = Mathf.Floor(Mathf.Min(a.x, Mathf.Min(b.x, e.x)) / CELL) * CELL + CELL / 2; x < Mathf.Max(a.x, Mathf.Max(b.x, e.x)); x += CELL) for (float z = Mathf.Floor(Mathf.Min(a.z, Mathf.Min(b.z, e.z)) / CELL) * CELL + CELL / 2; z < Mathf.Max(a.z, Mathf.Max(b.z, e.z)); z += CELL)
                {
                    float den = (b.z - e.z) * (a.x - e.x) + (e.x - b.x) * (a.z - e.z), p = ((b.z - e.z) * (x - e.x) + (e.x - b.x) * (z - e.z)) / den, r = ((e.z - a.z) * (x - e.x) + (a.x - e.x) * (z - e.z)) / den; if (p < 0 || r < 0 || p + r > 1) continue;
                    long key = Key(x, z); if (!tops.TryGetValue(key, out var l)) tops[key] = l = new List<(float, string)>(); l.Add((p * a.y + r * b.y + (1 - p - r) * e.y, s));
                }
            }
        }
        var all = new Dictionary<string, Kind>(); int frames = 0; var times = new Dictionary<string, int>();
        void One(string who, float x, float y, float z)
        {
            times[who] = times.GetValueOrDefault(who) + 1; if (Walls) { TerraMath.Unwarp(x, -z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!v.Land.Inb(i, j)) return; int c = v.Land.Idx(i, j), b = v.Land.Bld[c]; if (b <= 0 || !v.Sites.List[b - 1].Done || Array.IndexOf(ViewLine.AIRY, v.Sites.List[b - 1].T) >= 0 || y > v.Land.CurY[c] + .8 * v.GetComponent<SiteView>().Tall(v.Sites.List[b - 1])) return; string w = who + " in " + v.Sites.List[b - 1].T; if (!all.TryGetValue(w, out var kw)) all[w] = kw = new Kind(); kw.Times++; double inx = Math.Min(Math.Abs(gx - v.Sites.List[b - 1].I), Math.Abs(v.Sites.List[b - 1].I + 2 - gx)), inz = Math.Min(Math.Abs(gz - v.Sites.List[b - 1].J), Math.Abs(v.Sites.List[b - 1].J + 2 - gz)); if (Math.Min(inx, inz) > kw.Deep) { kw.Deep = (float)Math.Min(inx, inz); kw.At = $"{x:0.00},{-z:0.00} at {Time.time:0}"; } return; }
            if (!tops.TryGetValue(Key(x, z), out var l)) return; float top = -99; string of = ""; foreach (var (h, s) in l) if (h > y + LEAST && h < y + MOST && h > top) { top = h; of = s; } if (of == "") return;
            string key = who + " in " + of; if (!all.TryGetValue(key, out var k)) all[key] = k = new Kind(); k.Times++; if (top - y > k.Deep) { k.Deep = top - y; k.At = $"{x:0.00},{-z:0.00} at {Time.time:0}"; }
        }
        Rec.Watch += (m, at, n) => { string s = m.name; foreach (var f in new[] { "Building ", "Site " }) if (s.StartsWith(f)) s = s.Substring(f.Length); s = s.Split(' ')[0]; if (!(Draws.Book?.Of(s) is List<int> e) || e.Count == 0 || s.StartsWith("dec_") || s.StartsWith("bld_")) return; float low = m.bounds.min.y; if (m.bounds.size.magnitude < .15f) return; for (int k = 0; k < n; k++) { var p = at[k].MultiplyPoint3x4(new Vector3(m.bounds.center.x, low, m.bounds.center.z)); One(s, p.x, p.y, p.z); } };
        for (float t = 0; t < seconds; t += .1f) { step(.1f); frames++; foreach (var f in v.Folk.People) { Folk.Drawn(f, out double x, out double y, out double z); if (f.SitY > 0) continue; var p = LandView.ToWorld(x, y, z); One("resident " + (v.Doings.SceneOf?.Invoke(f)?.GetType().Name ?? f.State), p.x, p.y, p.z); } foreach (var h in v.Kids.List) if (h.Ok && h.Shown && h.St != "in") { var p = LandView.ToWorld(h.X + h.Wx, h.Y, h.Z + h.Wz); One("child " + h.St + (h.St == "play" ? " " + v.Doings.Kid(h) : ""), p.x, p.y, p.z); } }
        Console.WriteLine($"decorations: {seen.Count} kinds; {frames} frames"); foreach (var k in all.OrderByDescending(k => k.Value.Times).Take(45)) Console.WriteLine($"  {k.Key,-44} {k.Value.Times / frames,6:0.00} at a time, up to {k.Value.Deep:0.00} deep, {k.Value.At}");
    }
}
