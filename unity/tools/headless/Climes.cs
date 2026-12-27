// climes=SECONDS (step U952): what is drawn on the ground of each land of the map (snow, sands, rocks, jungle), so long at each of a few places of it: which mesh, in how many frames, how many at once at the most and where.
// So one sees a lizard that basks on the snow or a snow hare in the sands. only=4 looks at one land only (1 sands, 2 jungle, 3 rocks, 4 snow).
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Climes
{
    sealed class Kind { public int Frames, Most, Now, Last = -1; public string At = ""; }
    static readonly string[] NAMES = { "", "sands", "jungle", "rocks", "snow" };
    public static void Watch(LandView v, CameraRig rig, float seconds, int only, Action<float> step)
    {
        const float dt = 1 / 10f; var land = v.Land; if (land.Climate == null) { Console.WriteLine("climes: no lands here"); return; } int frame = 0; byte here = 0; var seen = new SortedDictionary<string, Kind>();
        bool Whole(int c, byte k) { int i = c % land.W, j = c / land.W; for (int y = j - 1; y <= j + 1; y++) for (int x = i - 1; x <= i + 1; x++) if (!land.Inb(x, y) || land.Climate[land.Idx(x, y)] != k || land.Heights[land.Idx(x, y)] < 2) return false; return true; }
        Action<Mesh, Matrix4x4[], int> watch = (m, at, n) =>
        {
            if (here == 0) return; Kind k = null; for (int q = 0; q < n; q++)
            {
                var c = at[q].MultiplyPoint3x4(m.bounds.center); if ((at[q].MultiplyPoint3x4(m.bounds.max) - at[q].MultiplyPoint3x4(m.bounds.min)).magnitude is float large && (large < .01f || large > 4)) continue; double x = c.x, z = -c.z; TerraMath.Unwarp(x, z, out x, out z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j) || !Whole(land.Idx(i, j), here) || c.y - land.SampleY(x, z) > .45) continue; if (k == null && !seen.TryGetValue(m.name, out k)) seen[m.name] = k = new Kind { At = $"{x:0.0},{z:0.0}" };
                if (k.Last != frame) { k.Last = frame; k.Frames++; k.Now = 0; } k.Most = Math.Max(k.Most, ++k.Now);
            }
        };
        Rec.Watch += watch;
        for (byte k = 1; k <= 4; k++)
        {
            if (only != 0 && only != k) continue; seen.Clear(); var spots = new List<int>(); foreach (int c in Enumerable.Range(0, land.N).Where(c => Whole(c, k) && !v.Lands.Hidden(c)).OrderBy(c => Sculpt.Dice(c, 77))) { if (spots.TrueForAll(o => TerraMath.JsHypot(o % land.W - c % land.W, o / land.W - c / land.W) > 9)) spots.Add(c); if (spots.Count >= 9) break; }
            int from = frame; foreach (int c in spots) { here = 0; rig.tx = c % land.W + .5f; rig.tz = c / land.W + .5f; rig.dist = 13; rig.Apply(); for (float t = 0; t < 4; t += dt) step(dt); here = k; for (float t = 0; t < seconds; t += dt) { frame++; step(dt); } }
            Console.WriteLine($"{NAMES[k]}: {spots.Count} places ({string.Join(" ", spots.Select(c => c % land.W + "," + c / land.W))})"); foreach (var q in seen.OrderByDescending(q => q.Value.Frames)) Console.WriteLine($"  {NAMES[k]} {q.Key,-34} {100.0 * q.Value.Frames / Math.Max(1, frame - from),5:0}% up to {q.Value.Most,3} {q.Value.At}");
        }
        Console.WriteLine($"cells: {Enumerable.Range(0, land.N).Count(c => land.Climate[c] == 4)} of snow, {Enumerable.Range(0, land.N).Count(c => Whole(c, 4))} whole, {Enumerable.Range(0, land.N).Count(c => !v.Lands.Hidden(c))} open");         here = 0; Rec.Watch -= watch;
    }
}
