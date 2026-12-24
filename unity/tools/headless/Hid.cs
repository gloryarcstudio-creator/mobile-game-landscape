// hid=1: what is drawn inside the crowns of the trees, where nobody sees it (step U770). For each mesh: how often its middle lay between the lowest and the highest leaves of a tree, of how often it was
// drawn beside, over or under one; how deep, and the tree's kind.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Hid
{
    static LandView view; static readonly SortedDictionary<string, double[]> all = new SortedDictionary<string, double[]>(); static readonly Dictionary<string, Dictionary<string, int>> kinds = new Dictionary<string, Dictionary<string, int>>();
    public static bool On; public static void Begin(LandView v) { On = true; view = v; Rec.Watch = Look; }
    static void Look(Mesh m, Matrix4x4[] at, int n)
    {
        var land = view.Land; if (land.Canopy == null || !m.name.StartsWith("Building ")) return; var mid = m.bounds.center; string name = m.name.Substring(9);
        for (int k = 0; k < n && k < 300; k++)
        {
            var p = at[k].MultiplyPoint3x4(mid); if (((Vector3)at[k].GetColumn(1)).magnitude < .15f) continue; double x = p.x, z = -p.z; if (x < 2 || z < 2 || x > land.W - 2 || z > land.H - 2) continue; bool near = false, hid = false; double deep = 0; string kind = "";
            for (int j = (int)z - 1; j <= (int)z + 1; j++) for (int i = (int)x - 1; i <= (int)x + 1; i++)
            {
                int c = land.Idx(i, j); if (land.Obj[c] != Flora.T_TREE) continue; double sc = (.85 + TerraMath.Hash(i + 13, j + 29) * .4) * (view.Folk.GrowS != null && view.Folk.GrowS[c] != 0 ? view.Folk.GrowS[c] : 1), o = land.Canopy.Over(c, sc, x, z); if (double.IsNaN(o)) continue;
                near = true; double u = land.Canopy.Under(c, sc, x, z), d = Math.Min(o - p.y, p.y - u); if (d > .06 && d > deep) { hid = true; deep = d; kind = Flora.TreeZone(c, land.W, land.ArtRevision); }
            }
            if (!near) continue; if (!all.TryGetValue(name, out var v)) all[name] = v = new double[5]; v[0]++; if (!hid) continue; v[1]++; v[2] += deep; v[3] = x; v[4] = z; if (!kinds.TryGetValue(name, out var q)) kinds[name] = q = new Dictionary<string, int>(); q[kind] = q.TryGetValue(kind, out int w) ? w + 1 : 1;
        }
    }
    public static void Show() { foreach (var v in all.Where(q => q.Value[1] > 15).OrderByDescending(q => q.Value[1] / q.Value[0])) Console.WriteLine($"hid {v.Key}: {v.Value[1]} of {v.Value[0]}, {v.Value[2] / v.Value[1]:0.00} deep, last {v.Value[3]:0.0},{v.Value[4]:0.0} {string.Join(" ", kinds[v.Key].OrderByDescending(q => q.Value).Select(q => q.Key + ":" + q.Value))}"); }
}
