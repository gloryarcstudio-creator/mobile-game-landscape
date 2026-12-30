// feet=1: what stands on the ground beside where the ground is drawn. The drawn ground is moved sideways a little (TerraMath.Wdx, Wdz); a scene that forgets that puts its animals at the height the
// ground has a quarter of a cell further on, so they hang over slopes or walk on the water. For each mesh: how often it stood where the two heights differ, on the ground as reckoned and as drawn.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Feet
{
    public static bool On; static LandShape land; static readonly SortedDictionary<string, double[]> all = new SortedDictionary<string, double[]>(); static readonly Dictionary<Mesh, double[]> low = new Dictionary<Mesh, double[]>();
    public static void Begin(LandShape l) { On = true; land = l; Rec.Watch = Look; }
    // feet=2: what walks on the bottom of the water: how often each mesh stood on ground that lies more than 6 hundredths under the water, how deep at the worst, and where
    static readonly SortedDictionary<string, double[]> wet = new SortedDictionary<string, double[]>();
    public static void BeginWet(LandShape l) { On = true; land = l; Rec.Watch = Wet; }
    static void Wet(Mesh m, Matrix4x4[] at, int n)
    {
        if (!m.name.StartsWith("Building ")) return; if (!low.TryGetValue(m, out var f)) { var b = m.bounds; low[m] = f = new double[] { b.min.y, 0 }; }
        for (int k = 0; k < n && k < 60; k++)
        {
            var q = at[k]; double l = Math.Sqrt(q.m01 * q.m01 + q.m11 * q.m11 + q.m21 * q.m21); if (l < .05 || q.m11 < .93 * l) continue; double x = q.m03, z = -q.m23, y = q.m13 + f[0] * l; if (x < 1 || z < 1 || x > land.W - 1 || z > land.H - 1) continue;
            TerraMath.Unwarp(x, z, out double ux, out double uz); double s = land.StandY(ux, uz); if (Math.Abs(y - s) > .06) continue; string name = m.name.Substring(9); if (!wet.TryGetValue(name, out var v)) wet[name] = v = new double[5]; v[0]++; double deep = LandShape.WATER - s; if (deep < .06) continue; v[1]++; if (deep > v[2]) { v[2] = deep; v[3] = x; v[4] = z; }
        }
    }
    public static void ShowBoth() { if (wet.Count > 0) ShowWet(); else Show(); }
    public static void ShowWet() { foreach (var v in wet.Where(q => q.Value[1] > 3).OrderByDescending(q => q.Value[1] / q.Value[0])) Console.WriteLine($"wet {v.Key}: {v.Value[1]} of {v.Value[0]}, {v.Value[2]:0.00} deep at {v.Value[3]:0.0} {v.Value[4]:0.0}"); }
    static void Look(Mesh m, Matrix4x4[] at, int n)
    {
        if (!m.name.StartsWith("Building ")) return; if (!low.TryGetValue(m, out var f)) { var b = m.bounds; low[m] = f = new double[] { b.min.y, 0 }; }
        for (int k = 0; k < n && k < 60; k++)
        {
            var q = at[k]; double l = Math.Sqrt(q.m01 * q.m01 + q.m11 * q.m11 + q.m21 * q.m21); if (l < .05 || q.m11 < .93 * l) continue; double x = q.m03, z = -q.m23, y = q.m13 + f[0] * l; if (x < 1 || z < 1 || x > land.W - 1 || z > land.H - 1) continue;
            TerraMath.Unwarp(x, z, out double ux, out double uz); double s1 = land.StandY(x, z), s2 = land.StandY(ux, uz); if (Math.Abs(s1 - s2) < .05 || y > Math.Max(s1, s2) + .3) continue; string name = m.name.Substring(9);
            if (!all.TryGetValue(name, out var v)) all[name] = v = new double[5]; v[0]++; double d1 = Math.Abs(y - s1), d2 = Math.Abs(y - s2); if (d1 < .02 && d2 > .04) { v[1]++; v[3] += y - s2; if (s2 < LandShape.WATER - .02) v[4]++; } else if (d2 < .02 && d1 > .04) v[2]++;
        }
    }
    public static void Show()
    {
        foreach (var v in all.Where(q => q.Value[1] > 20 && q.Value[1] > 4 * q.Value[2]).OrderBy(q => q.Key)) Console.WriteLine($"feet {v.Key}: {v.Value[1]} times on the ground as reckoned, {v.Value[2]} as drawn, of {v.Value[0]}; {v.Value[3] / v.Value[1]:0.000} over it, {v.Value[4]} over water");
        Console.WriteLine("feet right: " + string.Join(" ", all.Where(q => q.Value[2] > 20 && q.Value[2] > 4 * q.Value[1]).Select(q => q.Key)));
    }
    // places=1: where each scene of the wild has found its place, and why not: one line each, to compare two builds
    public static void Places(LandView v)
    {
        const System.Reflection.BindingFlags ALL = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        foreach (var p in typeof(LandView).GetProperties(ALL).OrderBy(q => q.Name))
        {
            object o; try { o = p.GetValue(v); } catch { continue; } if (o == null) continue; var t = o.GetType(); if (t.Namespace != "TerraMir.Core" || t.GetMethod("Site", ALL, null, Type.EmptyTypes, null) == null && t.GetField("Why", ALL) == null) continue;
            string l = "place " + p.Name; foreach (string n in new[] { "Why", "Init", "On", "Ok", "Shown", "C", "X", "Z", "Cx", "Cz" }) if (t.GetField(n, ALL) is var f && f != null && (f.FieldType.IsPrimitive || f.FieldType == typeof(string))) l += $" {n}={(f.GetValue(o) is double d ? d.ToString("0.0") : f.GetValue(o))}"; Console.WriteLine(l);
        }
    }
}
