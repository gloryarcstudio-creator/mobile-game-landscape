// leaves=NAME[,NAME…] (step U1167): how deep the animals that sit in the crowns of trees are hidden in the leaves. For each model drawn whose name holds one of NAMEs (leaves=all: of every small model that is more than
// .5 above the ground), the part of its corners with leaves of a tree straight above them, and how far the leaves reach over its top.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Leaves
{
    public static void Tell(LandView v, Action<float> step, string names, double tx, double tz)
    {
        Rec.Keep = true; step(.05f); Rec.Keep = false; var land = v.Land; var want = names.Split(','); var trees = new List<(string name, Vector3 a, Vector3 b, Vector3 c)>(); var beasts = new List<(string name, Vector3 at, Vector3[] p)>();
        foreach (var d in Rec.Draws)
        {
            string s = d.mesh.name; if (d.mat == null) continue; bool tree = d.mat.shader != null && d.mat.shader.name.IndexOf("Foliage") >= 0; bool one = names == "all" ? !tree && d.mesh.bounds.size.magnitude < 1.2f : want.Any(w => s.IndexOf(w) >= 0); if (!tree && !one) continue; var c = d.mesh.vertices; if (c.Length == 0) continue;
            for (int q = 0; q < d.n; q++)
            {
                var o = d.at[q].MultiplyPoint3x4(d.mesh.bounds.center); if (Math.Abs(o.x - tx) > 16 || Math.Abs(-o.z - tz) > 16) continue;
                if (one) { var p = Enumerable.Range(0, Math.Min(80, c.Length)).Select(k => d.at[q].MultiplyPoint3x4(c[(int)((long)k * c.Length / Math.Min(80, c.Length))])).ToArray(); TerraMath.Unwarp(o.x, -o.z, out double gx, out double gz); if (names != "all" || o.y > land.StandY(gx, gz) + .5) beasts.Add((s, o, p)); }
                else { var root = d.at[q].MultiplyPoint3x4(Vector3.zero); string who1 = $"{s.Replace("Flora ", "")}@{root.x:0.0},{root.y:0.00},{-root.z:0.0}x{d.at[q].MultiplyVector(Vector3.up).magnitude:0.00}"; for (int m = 0; m < d.mesh.subMeshCount; m++) { var t = d.mesh.GetTriangles(m); for (int i = 0; i + 2 < t.Length; i += 3) trees.Add((who1, d.at[q].MultiplyPoint3x4(c[t[i]]), d.at[q].MultiplyPoint3x4(c[t[i + 1]]), d.at[q].MultiplyPoint3x4(c[t[i + 2]]))); } }
            }
        }
        const float CELL = .25f; var grid = new Dictionary<(int, int), List<int>>(); for (int k = 0; k < trees.Count; k++) { var (_, a, b, c) = trees[k]; for (int i = (int)Math.Floor(Math.Min(a.x, Math.Min(b.x, c.x)) / CELL); i <= (int)Math.Floor(Math.Max(a.x, Math.Max(b.x, c.x)) / CELL); i++) for (int j = (int)Math.Floor(Math.Min(a.z, Math.Min(b.z, c.z)) / CELL); j <= (int)Math.Floor(Math.Max(a.z, Math.Max(b.z, c.z)) / CELL); j++) { if (!grid.TryGetValue((i, j), out var l)) grid[(i, j)] = l = new List<int>(); l.Add(k); } }
        Console.WriteLine($"leaves: {trees.Count} triangles of trees, {beasts.Count} animals");
        foreach (var g in beasts.GroupBy(b => b.name).OrderBy(g => g.Key))
        {
            var rows = new List<string>(); foreach (var b in g)
            {
                int under = 0; double over = 0; string by = ""; foreach (var p in b.p)
                {
                    double top = -9; string who = ""; if (grid.TryGetValue(((int)Math.Floor(p.x / CELL), (int)Math.Floor(p.z / CELL)), out var l)) foreach (int k in l)
                    {
                        var (name, a, e, c) = trees[k]; double area = (e.x - a.x) * (c.z - a.z) - (e.z - a.z) * (c.x - a.x); if (Math.Abs(area) < 1e-9) continue; double u = ((p.x - a.x) * (c.z - a.z) - (p.z - a.z) * (c.x - a.x)) / area, w = ((e.x - a.x) * (p.z - a.z) - (e.z - a.z) * (p.x - a.x)) / area; if (u < 0 || w < 0 || u + w > 1) continue; double y = a.y + (e.y - a.y) * u + (c.y - a.y) * w; if (y > top) { top = y; who = name; }
                    }
                    if (top > p.y + .01) { under++; if (top - p.y > over) { over = top - p.y; by = who; } }
                }
                rows.Add($"{100 * under / b.p.Length}% at {b.at.x:0.0},{b.at.y:0.00},{-b.at.z:0.0}" + (under > 0 ? $" ({over:0.00} under {by})" : ""));
            }
            Console.WriteLine($"hid {g.Key}: " + string.Join("; ", rows.Take(6)));
        }
    }
}
