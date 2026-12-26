using System; using System.Collections.Generic; using System.Linq; using TerraMir.Core; using TerraMir; using UnityEngine;

// huddle=1 (step U889): which animals stand or go in one another. Every animal is a bar along its model's z, as thick as the model is wide; two of a kind whose bars come nearer than HALF of that
// thickness are in one another. Said for every kind: in how much of its time in the picture, how near at worst, and where that was.
static class Huddle
{
    const float HALF = .55f, LEAST = .03f; sealed class Kind { public string Name; public double Times, In; public int Most; public float Worst = 9, X, Z, When, Long, Thick; }
    static readonly Dictionary<string, Kind> kinds = new Dictionary<string, Kind>(); static readonly Dictionary<Mesh, string> known = new Dictionary<Mesh, string>(); static readonly Dictionary<string, List<Bar>> now = new Dictionary<string, List<Bar>>(); static int frame = -1;
    struct Bar { public Vector3 A, M, B; public float Thick; }
    public static readonly string Say = Environment.GetEnvironmentVariable("HUDDLE") ?? "-"; static float said; public static bool On; public static void Begin() { On = true; Rec.Watch += Look; }

    static string Of(Mesh m)
    {
        if (known.TryGetValue(m, out var s)) return s; string n = m.name; foreach (var f in new[] { "Building ", "Site " }) if (n.StartsWith(f)) n = n.Substring(f.Length); n = n.Split(' ')[0]; var l = Draws.Book?.Of(n); return known[m] = l != null && l.Any(k => Calls.Has(Draws.Book.List[k].k)) || n.EndsWith("_body") ? n : null;
    }

    static void Look(Mesh m, Matrix4x4[] at, int n)
    {
        if (Time.frameCount != frame) { Count(); frame = Time.frameCount; } string s = Of(m); if (s == null || n == 0) return; if (!now.TryGetValue(s, out var l)) now[s] = l = new List<Bar>(); var b = m.bounds; float w = b.size.x, d = b.size.z; if (Math.Max(w, d) <= 0) return; bool wide = w > d; float thick = Math.Min(w, d), half = (Math.Max(w, d) - thick) / 2;
        for (int k = 0; k < n; k++)
        {
            var q = at[k]; float size = Mathf.Sqrt(q.m00 * q.m00 + q.m10 * q.m10 + q.m20 * q.m20); if (size * thick < LEAST) continue; var along = wide ? new Vector3(half, 0, 0) : new Vector3(0, 0, half);
            l.Add(new Bar { A = q.MultiplyPoint3x4(b.center - along), M = q.MultiplyPoint3x4(b.center), B = q.MultiplyPoint3x4(b.center + along), Thick = thick * size });
        }
    }

    // how near two lines come, by five places of each
    static float Between(in Bar a, in Bar b) { float d = 9; for (int i = 0; i < 5; i++) for (int j = 0; j < 5; j++) d = Math.Min(d, (Vector3.Lerp(a.A, a.B, i / 4f) - Vector3.Lerp(b.A, b.B, j / 4f)).magnitude); return d; }

    static void Count()
    {
        foreach (var (s, l) in now)
        {
            if (l.Count < 2) { l.Clear(); continue; } if (!kinds.TryGetValue(s, out var k)) kinds[s] = k = new Kind { Name = s }; k.Times++; int most = 0;
            for (int i = 0; i < l.Count; i++) { int with = 0; for (int j = 0; j < l.Count; j++) { if (i == j) continue; float t = Math.Min(l[i].Thick, l[j].Thick), d = Between(l[i], l[j]) / t; if (d > HALF) continue; with++; if (d < k.Worst) { k.Worst = d; k.X = l[i].M.x; k.Z = -l[i].M.z; k.When = Time.time; k.Thick = t; k.Long = (l[i].A - l[i].B).magnitude + l[i].Thick; } } most = Math.Max(most, with); }
            if (most > 0) { k.In++; if (s == Say && Time.time > said + 3) { said = Time.time; Console.WriteLine($"HUDDLE {s} {most} at {Time.time:0.0}: " + string.Join(" ", l.Select(b => $"{b.M.x:0.00},{b.M.y:0.00},{-b.M.z:0.00}"))); } } k.Most = Math.Max(k.Most, most); l.Clear();
        }
    }

    public static void Tell()
    {
        Count(); foreach (var k in kinds.Values.Where(k => k.In > 0).OrderByDescending(k => k.In)) Console.WriteLine($"huddle {k.Name,-16} in one another in {k.In:0} of {k.Times:0} pictures ({k.In * 100 / k.Times:0}%), up to {k.Most} at one, nearest {k.Worst:0.00} of its thickness at {k.X:0.0},{k.Z:0.0} after {k.When:0} s; {k.Long:0.00} long, {k.Thick:0.00} thick"); Console.WriteLine($"huddles: {kinds.Values.Count(k => k.In > 0)} of {kinds.Count} kinds");
    }
}
