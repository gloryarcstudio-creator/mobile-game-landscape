// dwellers=SECONDS (step U1206): which entries of the notebook are met on each of the lands that are explored by ship (and on the shore of it), so long at each of a few places of it: in how many of the moments, how many at once, where.
// only=5 looks at one land only. From this comes the list of Core/Newfound.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Dwellers
{
    sealed class Kind { public int Frames, Most, Now, Last = -1; public string At = ""; public HashSet<int> Spots = new HashSet<int>(); }
    public static void Watch(LandView v, CameraRig rig, float seconds, int only, Action<float> step)
    {
        const float dt = 1 / 10f; var land = v.Land; var book = v.Notebook; var entries = (Func<Mesh, List<int>>)typeof(Draws).GetMethod("Entries", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).CreateDelegate(typeof(Func<Mesh, List<int>>)); int frame = 0, here = 0, spot = 0; var seen = new Dictionary<int, Kind>();
        bool Near(int i, int j, int k) { for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++) if (land.Inb(x, y) && land.Region[land.Idx(x, y)] == k) return true; return false; }
        Action<Mesh, Matrix4x4[], int> watch = (m, at, n) =>
        {
            if (here == 0 || entries(m) is not List<int> of) return;
            for (int q = 0; q < n; q++)
            {
                var c = at[q].MultiplyPoint3x4(m.bounds.center); if ((at[q].MultiplyPoint3x4(m.bounds.max) - at[q].MultiplyPoint3x4(m.bounds.min)).magnitude < .01f) continue; double x = c.x, z = -c.z; TerraMath.Unwarp(x, z, out x, out z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!Near(i, j, here)) continue;
                foreach (int e in of) { if (!seen.TryGetValue(e, out var k)) seen[e] = k = new Kind { At = $"{x:0.0},{z:0.0}" }; if (k.Last != frame) { k.Last = frame; k.Frames++; k.Now = 0; k.Spots.Add(spot); } k.Most = Math.Max(k.Most, ++k.Now); }
            }
        };
        Rec.Watch += watch;
        for (int k = 1; k < Voyage.LANDS.Length; k++)
        {
            if (only != 0 && only != k) continue; seen.Clear(); var spots = new List<int>(); foreach (int c in Enumerable.Range(0, land.N).Where(c => land.Region[c] == k && land.Heights[c] >= 2).OrderBy(c => Sculpt.Dice(c, 77))) { if (spots.TrueForAll(o => TerraMath.JsHypot(o % land.W - c % land.W, o / land.W - c / land.W) > 12)) spots.Add(c); if (spots.Count >= 4) break; }
            int from = frame; foreach (int c in spots) { spot = c; here = 0; rig.tx = c % land.W + .5f; rig.tz = c / land.W + .5f; rig.dist = 16; rig.Apply(); for (float t = 0; t < 3; t += dt) step(dt); here = k; for (float t = 0; t < seconds; t += dt) { frame++; step(dt); } }
            Console.WriteLine($"land {k} {Voyage.LANDS[k].Name}: {spots.Count} places ({string.Join(" ", spots.Select(c => c % land.W + "," + c / land.W))})"); foreach (var q in seen.OrderByDescending(q => q.Value.Frames)) { var s = book.List[q.Key]; Console.WriteLine($"  {k} {s.g} {s.k,-14} {s.n,-28} {100.0 * q.Value.Frames / Math.Max(1, frame - from),5:0}% {q.Value.Spots.Count} up to {q.Value.Most,3} {q.Value.At}"); }
        }
        Rec.Watch -= watch;
    }
}
