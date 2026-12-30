// bury=1 (step U918): how the decorations (bury=houses: the buildings) stand on ground that is not level: how much of what one sees of each from above is under the ground as it is drawn, and how high its foot hangs in the air.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Bury
{
    public static void Tell(LandView v, Action<float> step, bool houses)
    {
        Rec.Keep = true; step(.05f); Rec.Keep = false; var by = new Dictionary<(string, int), (double area, double under, double foot, double x, double z, double deep, double wide, double low)>(); var land = v.Land;
        foreach (var d in Rec.Draws)
        {
            string s = d.mesh.name; int k = s.IndexOf("dec_"); if (k < 0 && s.IndexOf("bare_") is int e0 && e0 >= 0) { k = 0; s = "dec_" + s.Substring(e0 + 5); } if (houses) { if (!s.StartsWith("Building ") && !s.StartsWith("Site ") || k >= 0) continue; s = s.Substring(s.IndexOf(' ') + 1).Split(' ')[0]; } else { if (k < 0) continue; s = s.Substring(k).Split(' ')[0]; if (!int.TryParse(s.Substring(4), out _)) continue; } var c = d.mesh.V; var tri = d.mesh.Sub[d.part];
            for (int q = 0; q < d.n; q++)
            {
                var o = d.at[q].MultiplyPoint3x4(Vector3.zero); TerraMath.Unwarp(o.x, -o.z, out double gx, out double gz); int cell = land.Idx((int)Math.Floor(gx), (int)Math.Floor(gz)); var key = (s, cell); by.TryGetValue(key, out var r); r.x = gx; r.z = gz;
                for (int i = 0; i + 2 < tri.Length; i += 3)
                {
                    var a = d.at[q].MultiplyPoint3x4(c[tri[i]]); var b = d.at[q].MultiplyPoint3x4(c[tri[i + 1]]); var e = d.at[q].MultiplyPoint3x4(c[tri[i + 2]]); var n = Vector3.Cross(b - a, e - a); double up = Math.Abs(n.y) / 2; var m = (a + b + e) / 3; double g = land.Underfoot(m.x, -m.z), off = m.y - g;
                    if (n.y > .3f * n.magnitude) { r.area += up; if (off < -.01) { r.under += up; r.deep = Math.Max(r.deep, -off); } }
                    foreach (var p in new[] { a, b, e }) r.low = Math.Max(r.low, .5 - (p.y - land.Underfoot(p.x, -p.z)));
                    foreach (var p in new[] { a, b, e }) if (p.y < o.y + .02f) { r.foot = Math.Max(r.foot, p.y - land.Underfoot(p.x, -p.z)); var w = d.at[q].inverse.MultiplyPoint3x4(p); r.wide = Math.Max(r.wide, Math.Max(Math.Abs(w.x), Math.Abs(w.z))); }
                }
                by[key] = r;
            }
        }
        // step U1148: those that touch the ground with nothing
        foreach (var k in by.Where(k => k.Value.low < .47).OrderBy(k => k.Value.low)) Console.WriteLine($"  {k.Key.Item1,-7} at {k.Value.x:0.0},{k.Value.z:0.0}: nothing of it nearer to the ground than {.5 - k.Value.low:0.000}");
        Console.WriteLine($"decorations: {by.Count}, partly under the ground {by.Count(k => k.Value.under > .1 * k.Value.area)}, with the foot in the air {by.Count(k => k.Value.foot > .08)}");
        foreach (var k in by.Where(k => k.Value.under > .1 * k.Value.area || k.Value.foot > .08).OrderByDescending(k => k.Value.under / k.Value.area)) Console.WriteLine($"  {k.Key.Item1,-7} at {k.Value.x:0.0},{k.Value.z:0.0}: {100 * k.Value.under / k.Value.area,3:0} % under, {k.Value.deep:0.00} deep, foot {k.Value.foot:0.00} up, {k.Value.wide:0.00} wide");
    }

    // bury=plants (step U955): how far the foot of every tree, bush and stone that grows or lies in the open hangs over the ground: the lowest of its corners against the ground under them
    public static void Plants(LandView v, Action<float> step)
    {
        Rec.Keep = true; step(.05f); Rec.Keep = false; var land = v.Land; var all = new Dictionary<string, List<(double air, double part, double x, double z)>>();
        foreach (var d in Rec.Draws)
        {
            string s = d.mesh.name; if (d.mat == null || !d.mesh.isReadable || s.StartsWith("Building ") || s.StartsWith("Site ") || s.IndexOf("Land") >= 0 || s.IndexOf("quad") >= 0 || s.IndexOf("figure") >= 0 || s.IndexOf("Blob") >= 0) continue;
            var c = d.mesh.vertices; if (c.Length == 0 || c.Length > 60000) continue; float low = c.Min(p => p.y), high = c.Max(p => p.y); var foot = c.Where(p => p.y < low + (high - low) * .04f).ToArray();
            for (int q = 0; q < d.n; q++)
            {
                double air = 0; int over = 0; foreach (var f in foot) { var p = d.at[q].MultiplyPoint3x4(f); double off = p.y - land.Below(p.x, -p.z); air = Math.Max(air, off); if (off > .04) over++; }
                var o = d.at[q].MultiplyPoint3x4(Vector3.zero); if (!all.TryGetValue(s, out var list)) all[s] = list = new List<(double, double, double, double)>(); list.Add((air, (double)over / foot.Length, o.x, -o.z));
            }
        }
        foreach (var k in all.Where(k => k.Value.Count > 1).OrderByDescending(k => k.Value.Count(q => q.air > .08 && q.air < 3)))
        {
            var bad = k.Value.Where(q => q.air > .08 && q.air < 3).OrderByDescending(q => q.air * q.part).ToArray(); if (bad.Length == 0) continue; Console.WriteLine($"  {k.Key,-22} {bad.Length,4} of {k.Value.Count,4} hang; the worst: " + string.Join("; ", bad.Take(4).Select(q => $"{q.air:0.00} ({100 * q.part:0}%) at {q.x:0.0},{q.z:0.0}")));
        }
    }

    // bury=walls (step U970): trees, bushes and stones that stand partly in a building: how many of their corners are between its walls, and how deep
    public static void Walls(LandView v, Action<float> step)
    {
        Rec.Keep = true; step(.05f); Rec.Keep = false; var homes = new List<(string name, Matrix4x4 to, float x0, float x1, float z0, float z1, float low, float high, float x, float z)>(); var found = new List<(double deep, string words)>();
        foreach (var d in Rec.Draws)
        {
            if (!d.mesh.name.StartsWith("bld_") && !v.Land.Neighbours.Any(o => d.mesh.name.Contains(o.mesh)) || !d.mesh.isReadable) continue; var c = d.mesh.vertices; var wall = c.Where(p => p.y > .45f && p.y < .8f).ToArray(); if (wall.Length < 8) continue; float high = c.Max(p => p.y);
            for (int q = 0; q < d.n; q++) { var o = d.at[q].MultiplyPoint3x4(Vector3.zero); homes.Add((d.mesh.name, d.at[q].inverse, wall.Min(p => p.x), wall.Max(p => p.x), wall.Min(p => p.z), wall.Max(p => p.z), .1f, high, o.x, o.z)); }
        }
        foreach (var d in Rec.Draws)
        {
            string s = d.mesh.name; if (!d.mesh.isReadable || !(s.StartsWith("Flora ") || s.StartsWith("crag") || s == "rockGroup" || s == "bluff" || s.StartsWith("Building dec_") || Plants447.Contains(s))) continue; var c = d.mesh.vertices; if (c.Length == 0 || c.Length > 60000) continue;
            for (int q = 0; q < d.n; q++)
            {
                var o = d.at[q].MultiplyPoint3x4(Vector3.zero); foreach (var h in homes)
                {
                    if (Math.Abs(o.x - h.x) > 3.5 || Math.Abs(o.z - h.z) > 3.5) continue; var to = h.to * d.at[q]; double deep = 0; int within = 0;
                    foreach (var p in c) { var w = to.MultiplyPoint3x4(p); if (w.y < h.low || w.y > h.high) continue; double off = Math.Min(Math.Min(w.x - h.x0, h.x1 - w.x), Math.Min(w.z - h.z0, h.z1 - w.z)); if (off < .03) continue; within++; deep = Math.Max(deep, off); }
                    if (within > 0) found.Add((deep, $"  {s,-22} {deep:0.00} deep ({100.0 * within / c.Length:0}%) in {h.name} at {h.x:0.0},{-h.z:0.0}, stands at {o.x:0.00},{-o.z:0.00}"));
                }
            }
        }
        foreach (var g in homes.GroupBy(h => h.name)) { var h = g.First(); Console.WriteLine($"W {h.name} {h.x0:0.00} {h.x1:0.00} {h.z0:0.00} {h.z1:0.00} high {h.high:0.00}"); }
        foreach (var g in Rec.Draws.Where(d => d.mesh.isReadable && (d.mesh.name.StartsWith("Flora ") || d.mesh.name.StartsWith("crag") || d.mesh.name == "rockGroup" || d.mesh.name == "bluff" || Plants447.Contains(d.mesh.name))).GroupBy(d => d.mesh.name)) { var c = g.First().mesh.vertices; string w = ""; for (float y = 0; y < 1.8f; y += .3f) { var l = c.Where(p => p.y >= y && p.y < y + .3f).ToArray(); w += $" {(l.Length == 0 ? 0 : l.Max(p => Math.Sqrt(p.x * p.x + p.z * p.z))):0.00}"; } Console.WriteLine($"R {g.Key} {w}"); }
        Console.WriteLine($"in the walls: {found.Count}, {homes.Count} buildings"); foreach (var g in found.GroupBy(f => f.words.Trim().Split(' ')[0] + " " + f.words.Trim().Split(' ')[1]).OrderByDescending(g => g.Count()).Take(12)) Console.WriteLine($"  {g.Key}: {g.Count()}"); foreach (var f in found.OrderByDescending(f => f.deep).Take(60)) Console.WriteLine(f.words);
    }
    static readonly HashSet<string> Plants447 = new HashSet<string> { "bougainvillea", "sageGarden", "lavender", "coastOlive", "coastCypress", "coastFan453", "palmFan", "hibiscus" };

    // bury=panes (with eve=1): how far every lit pane that is laid over a building hangs from the walls that are drawn (step U920: those of the boat station were beside it)
    public static void Panes(LandView v, Action<float> step)
    {
        Rec.Keep = true; step(.05f); Rec.Keep = false; var wall = new List<(string name, Vector3 a, Vector3 b, Vector3 c)>(); var lit = new List<Vector3>();
        foreach (var d in Rec.Draws)
        {
            if (d.mesh.name == "Window") { for (int q = 0; q < d.n; q++) lit.Add(d.at[q].MultiplyPoint3x4(Vector3.zero)); continue; }
            string s = d.mesh.name; if (!d.mesh.isReadable || s.IndexOf("Land") >= 0 || s.IndexOf("Cloud") >= 0 || s.IndexOf("Mist") >= 0 || s.IndexOf("rs_") >= 0 || d.n > 60) continue; var c = d.mesh.vertices; var tri = d.mesh.triangles;
            for (int q = 0; q < d.n; q++) for (int i = 0; i + 2 < tri.Length; i += 3) wall.Add((d.mesh.name, d.at[q].MultiplyPoint3x4(c[tri[i]]), d.at[q].MultiplyPoint3x4(c[tri[i + 1]]), d.at[q].MultiplyPoint3x4(c[tri[i + 2]])));
        }
        int off = 0; var ms = new[] { 0f, .25f, .5f, .75f, 1 };
        foreach (var p in lit)
        {
            float best = 9; string who = "-"; foreach (var w in wall) if (Mathf.Abs(w.a.x - p.x) < 2 && Mathf.Abs(w.a.z - p.z) < 2) foreach (float s in ms) foreach (float t in ms) if (s + t <= 1) { float far = Vector3.Distance(p, w.a + (w.b - w.a) * s + (w.c - w.a) * t); if (far < best) { best = far; who = w.name; } }
            if (best > .16f) { off++; Console.WriteLine($"  a pane at {p.x:0.00},{p.y:0.00},{-p.z:0.00} is {best:0.00} from {who}"); }
        }
        Console.WriteLine($"panes: {lit.Count}, in the air {off}");
    }
}
