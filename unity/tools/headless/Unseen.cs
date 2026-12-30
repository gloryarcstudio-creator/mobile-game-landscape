// UNSEEN=1 (step U1151): how many of a frame's triangles lie beside the picture or are smaller than a point of the screen, and in which models. Told of every picture. As a phone draws it: 2340 to 1080 points
using System; using System.Collections.Generic; using System.Linq; using UnityEngine;
static class Unseen
{
    public static void Tell(bool all)
    {
        long shade = 0, idle = 0; var ways = new long[6]; string one = Environment.GetEnvironmentVariable("ONE") ?? "";
        var cam = Camera.main; var planes = GeometryUtility.CalculateFrustumPlanes(cam); var eye = cam.transform.position; float tall = 1080 / (2 * Mathf.Tan(cam.fieldOfView * Mathf.Deg2Rad / 2)); var by = new Dictionary<string, long[]>(); long[] sum = new long[4]; var far = new long[7];
        foreach (var d in Rec.Draws)
        {
            var b = d.mesh.bounds; int tris = d.mesh.Tris(d.part); if (!by.TryGetValue(d.mesh.name, out var v)) by[d.mesh.name] = v = new long[5];
            for (int k = 0; k < d.n; k++)
            {
                var m = d.at[k]; Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int c = 0; c < 8; c++) { var p = m.MultiplyPoint3x4(new Vector3((c & 1) == 0 ? b.min.x : b.max.x, (c & 2) == 0 ? b.min.y : b.max.y, (c & 4) == 0 ? b.min.z : b.max.z)); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
                var box = new Bounds((lo + hi) / 2, hi - lo); bool seen = GeometryUtility.TestPlanesAABB(planes, box); float away = Mathf.Max(.3f, Mathf.Sqrt(box.SqrDistance(eye))), size = (hi - lo).magnitude * tall / away; double points = size * size * .35; v[0] += tris; sum[0] += tris; v[4]++;
                if (one != "" && d.mesh.name == one && !seen) { var ey = (TerraMir.Core.InSight)typeof(TerraMir.Draws).GetField("eye", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null); var e = (hi - lo) / 2; Console.WriteLine($"   {one} beside: {tris} triangles, box {box.center.x:f1} {box.center.y:f1} {box.center.z:f1} half {e.x:f1} {e.y:f1} {e.z:f1}, holds {ey.Holds(box.center.x, box.center.y, box.center.z, e.x, e.y, e.z)}, ball {ey.Sees(box.center.x, box.center.y, box.center.z, e.magnitude, false)}, shadow {ey.Sees(box.center.x, box.center.y, box.center.z, e.magnitude, true)}, shade {ey.Shade(box.center.x, box.center.y, box.center.z, e.magnitude) * Screen.height:f0} points; eye {eye.x:f1} {eye.y:f1} {eye.z:f1}"); }
                if (one != "" && d.mesh.name == one && seen) Console.WriteLine($"   {one}: {tris} triangles, {size:f0} points long, {away:f1} away, {d.n} together, at {m.m03:f1} {m.m13:f1} {-m.m23:f1}");
                if (!seen) { if (Falls(planes, box)) shade += tris; else { idle += tris; } for (int q = 0; q < 6; q++) if (Cut(planes, box, q % 3 == 0 ? -1 : q % 3 == 1 ? .3f : (float)TerraMir.Draws.Ground(box.center.x, -box.center.z) - .6f, q > 2)) ways[q] += tris; v[1] += tris; sum[1] += tris; if (d.n > 1) sum[3] += tris; continue; } if (tris > points / 6) { long much = (long)(tris - points / 6); v[2] += much; sum[2] += much; } far[Math.Min(6, (int)Math.Log(Math.Max(1, away), 2))] += tris;
            }
        }
        if (Environment.GetEnvironmentVariable("COPIES") is { Length: > 0 } names) foreach (System.Collections.DictionaryEntry e in (System.Collections.IDictionary)typeof(TerraMir.Distant).GetField("known", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).GetValue(null))
        {
            var m = (Mesh)e.Key; if (!names.Split(',').Contains(m.name)) continue; var c = (TerraMir.Distant.Copies)e.Value; const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            Console.WriteLine($"copies of {m.name}: whole {c.Triangles(-1)}, never {c.GetType().GetField("Never", F).GetValue(c)}, ready {c.GetType().GetField("Ready", F).GetValue(c)}: " + string.Join(" ", Enumerable.Range(0, 10).Select(k => c.At(k) == null ? "-" : c.Triangles(k).ToString())));
        }
        Console.WriteLine($"beside the picture: the shadow of {shade} falls into it, of {idle} not; shadows reach {QualitySettings.shadowDistance:f0}; other ways to tell keep: " + string.Join(" ", ways));
        Console.WriteLine($"triangles: {sum[0]}; beside the picture {sum[1]} (of them {sum[3]} in batches, which Unity does not sort out itself), too fine for their size {sum[2]}; those seen by distance, 0-2-4-8-16-32-64: " + string.Join(" ", far));
        foreach (var p in by.OrderByDescending(p => p.Value[1] + p.Value[2]).Take(all ? 400 : 40)) Console.WriteLine($"  {p.Key}: {p.Value[4]} of them, {p.Value[0]} triangles, beside the picture {p.Value[1]}, too fine {p.Value[2]}");
    }
    // does the shadow of this box fall on ground that is in the picture
    static bool Falls(Plane[] planes, Bounds box)
    {
        var sun = TerraMir.Draws.Sun != null ? TerraMir.Draws.Sun.forward : new Vector3(-.44f, -.83f, -.33f); float r = box.extents.magnitude; var p = box.center;
        for (float t = 0; t < 30; t += .25f) { var q = p + sun * t; if (GeometryUtility.TestPlanesAABB(planes, new Bounds(q, Vector3.one * r * 2))) return true; if (q.y + r < TerraMir.Draws.Ground(q.x, -q.z)) return false; } return false;
    }
    // the ball's way with the light down to the height low, clipped by the picture's sides (and by how far shadows reach)
    static bool Cut(Plane[] planes, Bounds box, float low, bool reach)
    {
        var sun = TerraMir.Draws.Sun != null ? TerraMir.Draws.Sun.forward : new Vector3(-.44f, -.83f, -.33f); float r = box.extents.magnitude; var p = box.center; float t0 = 0, t1 = Mathf.Max(0, (p.y + r - low) / -Mathf.Min(-.12f, sun.y));
        foreach (var pl in planes) { float a = Vector3.Dot(pl.normal, p) + pl.distance + r, b = Vector3.Dot(pl.normal, sun); if (Mathf.Abs(b) < 1e-6f) { if (a < 0) return false; } else if (b > 0) t0 = Mathf.Max(t0, -a / b); else t1 = Mathf.Min(t1, -a / b); }
        if (t0 > t1) return false; if (!reach) return true; var cam = Camera.main.transform; return Vector3.Dot(p + sun * t0 - cam.position, cam.forward) - r < QualitySettings.shadowDistance || Vector3.Dot(p + sun * t1 - cam.position, cam.forward) - r < QualitySettings.shadowDistance;
    }
}
