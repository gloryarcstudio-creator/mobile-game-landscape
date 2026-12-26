// bury=1 (step U918): how the decorations (bury=houses: the buildings) stand on ground that is not level: how much of what one sees of each from above is under the ground as it is drawn, and how high its foot hangs in the air.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Bury
{
    public static void Tell(LandView v, Action<float> step, bool houses)
    {
        Rec.Keep = true; step(.05f); Rec.Keep = false; var by = new Dictionary<(string, int), (double area, double under, double foot, double x, double z, double deep, double wide)>(); var land = v.Land;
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
                    foreach (var p in new[] { a, b, e }) if (p.y < o.y + .02f) { r.foot = Math.Max(r.foot, p.y - land.Underfoot(p.x, -p.z)); var w = d.at[q].inverse.MultiplyPoint3x4(p); r.wide = Math.Max(r.wide, Math.Max(Math.Abs(w.x), Math.Abs(w.z))); }
                }
                by[key] = r;
            }
        }
        Console.WriteLine($"decorations: {by.Count}, partly under the ground {by.Count(k => k.Value.under > .1 * k.Value.area)}, with the foot in the air {by.Count(k => k.Value.foot > .08)}");
        foreach (var k in by.Where(k => k.Value.under > .1 * k.Value.area || k.Value.foot > .08).OrderByDescending(k => k.Value.under / k.Value.area)) Console.WriteLine($"  {k.Key.Item1,-7} at {k.Value.x:0.0},{k.Value.z:0.0}: {100 * k.Value.under / k.Value.area,3:0} % under, {k.Value.deep:0.00} deep, foot {k.Value.foot:0.00} up, {k.Value.wide:0.00} wide");
    }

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
