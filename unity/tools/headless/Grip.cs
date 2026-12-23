// grips=1: where the things of the residents' scenes come nearest to the hands (for Core/Grips.cs): for each scene and each of its meshes the point of the mesh that stays nearest
// to a hand held forward, how far it is on the average and at most of the time, and where that is from the body. With poke, tour or round many scenes run.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Grip
{
    public static bool On; static Dictionary<string, double[][]> pts;
    sealed class Seen { public int N; public double[] Sum, Far; public double[][] At; public readonly HashSet<string> St = new HashSet<string>(); }
    static readonly SortedDictionary<string, Seen> all = new SortedDictionary<string, Seen>();
    static readonly double[][] HANDS = { new[] { -.079, .24, .10 }, new[] { .079, .24, .10 } };

    static void Load()
    {
        pts = new Dictionary<string, double[][]>();
        foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes)) if (b.Type.StartsWith("rs_") || b.Type.StartsWith("kb_"))
        {
            var L = new List<double[]>(); var had = new HashSet<string>(); double sx = 0, sy = 0, sz = 0;
            for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); sx += x; sy += y; sz += z; if (had.Add($"{x:0.00} {y:0.00} {z:0.00}")) L.Add(new[] { x, y, z }); }
            int step = Math.Max(1, L.Count / 90); var few = L.Where((_, k) => k % step == 0).ToList(); if (b.N > 0) few.Insert(0, new[] { sx / b.N, sy / b.N, sz / b.N }); few.Insert(0, new double[] { 0, 0, 0 }); pts[b.Type] = few.ToArray();
        }
    }
    public static void Look(LandView v)
    {
        if (pts == null) Load();
        foreach (var q in v.Scenes)
        {
            foreach (var f in v.Folk.People) { if (!q.Holds(f) || f != q.F && f.State == "walk" || f.State == "work" || q.St == "left") continue;
            Folk.Drawn(f, out double gx, out double gy, out double gz); double cr = Math.Cos(f.Rot), sr = Math.Sin(f.Rot), cx = Math.Cos(f.RotX), sx = Math.Sin(f.RotX);
            foreach (var p in q.Parts)
            {
                if (p.N == 0 || p.Clear != null || p.Mesh.EndsWith("_arm") || !pts.TryGetValue(p.Mesh, out var P)) continue; string key = q.GetType().Name + " " + p.Mesh;
                if (!all.TryGetValue(key, out var s)) all[key] = s = new Seen { Sum = new double[P.Length * 2], Far = new double[P.Length * 2], At = new double[P.Length * 2][] };
                double near = 9; for (int k = 0; k < p.N && k < 40; k++) { var m = p.M[k]; for (int a = 0; a < P.Length; a += 3) { double x = m[0] * P[a][0] + m[4] * P[a][1] + m[8] * P[a][2] + m[12] - gx, y = m[1] * P[a][0] + m[5] * P[a][1] + m[9] * P[a][2] + m[13] - gy - .2, z = m[2] * P[a][0] + m[6] * P[a][1] + m[10] * P[a][2] + m[14] - gz; near = Math.Min(near, x * x + y * y + z * z); } }
                if (near > .1) continue; s.N++; s.St.Add(q.St);
                for (int a = 0; a < P.Length; a++)
                {
                    double b0 = 9, b1 = 9; double[] at0 = null, at1 = null;
                    for (int k = 0; k < p.N && k < 40; k++)
                    {
                        var m = p.M[k]; double x = m[0] * P[a][0] + m[4] * P[a][1] + m[8] * P[a][2] + m[12] - gx, y = m[1] * P[a][0] + m[5] * P[a][1] + m[9] * P[a][2] + m[13] - gy, z = m[2] * P[a][0] + m[6] * P[a][1] + m[10] * P[a][2] + m[14] - gz;
                        double lx = x * cr - z * sr, z1 = x * sr + z * cr, ly = y * cx + z1 * sx, lz = -y * sx + z1 * cx;
                        double d0 = Math.Sqrt((lx - HANDS[0][0]) * (lx - HANDS[0][0]) + (ly - .24) * (ly - .24) + (lz - .1) * (lz - .1)), d1 = Math.Sqrt((lx - HANDS[1][0]) * (lx - HANDS[1][0]) + (ly - .24) * (ly - .24) + (lz - .1) * (lz - .1));
                        if (d0 < b0) { b0 = d0; at0 = new[] { lx, ly, lz }; } if (d1 < b1) { b1 = d1; at1 = new[] { lx, ly, lz }; }
                    }
                    One(s, a * 2, b0, at0); One(s, a * 2 + 1, b1, at1);
                }
            } }
        }
    }
    // meshes=FILE: the triangles of every mesh of the scenes, for a look at them
    public static void Dump(string file)
    {
        using var w = new System.IO.StreamWriter(file);
        foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes)) if (b.Type.StartsWith("rs_") || b.Type.StartsWith("kb_"))
        { w.Write(b.Type); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); w.Write($" {x:0.0000} {y:0.0000} {z:0.0000} {b.Col[k * 3]:0.00} {b.Col[k * 3 + 1]:0.00} {b.Col[k * 3 + 2]:0.00}"); } w.WriteLine(); }
    }
    static void One(Seen s, int k, double d, double[] at) { if (at == null) return; s.Sum[k] += d; if (d > .2) s.Far[k]++; var o = s.At[k] ??= new double[3]; for (int i = 0; i < 3; i++) o[i] += at[i]; }
    public static void Show()
    {
        foreach (var kv in all)
        {
            var s = kv.Value; if (s.N < 10) continue; var P = pts[kv.Key.Split(' ')[1]]; string t = "";
            for (int h = 0; h < 2; h++) { int best = h; for (int k = h; k < s.Sum.Length; k += 2) if (s.Sum[k] < s.Sum[best]) best = k; var p = P[best / 2]; var o = s.At[best]; t += $" {(h == 0 ? "R" : "L")} {s.Sum[best] / s.N:0.00} far {100 * s.Far[best] / s.N:0}% mesh {p[0]:0.000},{p[1]:0.000},{p[2]:0.000} body {o[0] / s.N:0.00},{o[1] / s.N:0.00},{o[2] / s.N:0.00};"; }
            Console.WriteLine($"grip {kv.Key} n={s.N}{t} [{string.Join(" ", s.St)}]");
        }
    }
}
