// tarns=SECONDS (step U1139): what swims, lies or stands in the waters that the sea does not reach, so long at each: which mesh, in how many frames, how many at once at the most and where. So one sees an octopus in a
// hippo's pond. only=N looks at the N-th of them alone; brine=1 looks at the places of the open sea near the shore instead (a frog on a lily in the surf).
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Tarns
{
    sealed class Kind { public int Frames, Most, Now, Last = -1; public string At = ""; public HashSet<int> Where = new HashSet<int>(); }
    public static void Watch(LandView v, CameraRig rig, float seconds, int only, bool brine, Action<float> step)
    {
        const float dt = 1 / 10f; var land = v.Land; bool Wet(int c) => land.Heights[c] <= 1; var sea = new bool[land.N]; var open = new Stack<int>(); int W = land.W, H = land.N / land.W, frame = 0, here = -1;
        for (int c = 0; c < land.N; c++) if (Wet(c) && (c % W == 0 || c % W == W - 1 || c / W == 0 || c / W == H - 1)) { sea[c] = true; open.Push(c); }
        void Go(int i, int j) { if (i < 0 || j < 0 || i >= W || j >= H) return; int c = j * W + i; if (sea[c] || !Wet(c)) return; sea[c] = true; open.Push(c); }
        while (open.Count > 0) { int c = open.Pop(), i = c % W, j = c / W; Go(i + 1, j); Go(i - 1, j); Go(i, j + 1); Go(i, j - 1); }
        var of = new int[land.N]; Array.Fill(of, -1); var all = new List<List<int>>();
        if (!brine) { for (int c = 0; c < land.N; c++) if (Wet(c) && !sea[c] && of[c] < 0) { var l = new List<int>(); var s = new Stack<int>(); s.Push(c); of[c] = all.Count; while (s.Count > 0) { int q = s.Pop(); l.Add(q); foreach (int o in new[] { q - 1, q + 1, q - W, q + W }) if (o >= 0 && o < land.N && Wet(o) && !sea[o] && of[o] < 0) { of[o] = all.Count; s.Push(o); } } all.Add(l); } }
        else { foreach (int c in Enumerable.Range(0, land.N).Where(c => sea[c] && !v.Lands.Hidden(c) && c % W > 2 && c % W < W - 3 && new[] { 1, -1, W, -W }.Any(d => c + d >= 0 && c + d < land.N && !Wet(c + d))).OrderBy(c => Sculpt.Dice(c, 91))) if (all.TrueForAll(l => TerraMath.JsHypot(l[0] % W - c % W, l[0] / W - c / W) > 13)) all.Add(new List<int> { c }); for (int c = 0; c < land.N; c++) if (sea[c]) of[c] = 0; }
        var seen = new SortedDictionary<string, Kind>();
        Action<Mesh, Matrix4x4[], int> watch = (m, at, n) =>
        {
            if (here < 0) return; Kind k = null; for (int q = 0; q < n; q++)
            {
                var c = at[q].MultiplyPoint3x4(m.bounds.center); if ((at[q].MultiplyPoint3x4(m.bounds.max) - at[q].MultiplyPoint3x4(m.bounds.min)).magnitude is float large && (large < .01f || large > 4)) continue; double x = c.x, z = -c.z; TerraMath.Unwarp(x, z, out x, out z); int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                if (!land.Inb(i, j) || of[land.Idx(i, j)] != (brine ? 0 : here) || c.y > LandShape.WATER + .22) continue; if (k == null && !seen.TryGetValue(m.name, out k)) seen[m.name] = k = new Kind { At = $"{x:0.0},{z:0.0}" };
                if (k.Last != frame) { k.Last = frame; k.Frames++; k.Now = 0; } k.Most = Math.Max(k.Most, ++k.Now); k.Where.Add(here);
            }
        };
        Rec.Watch += watch; int from = frame;
        for (int k = 0; k < all.Count; k++)
        {
            var l = all[k]; if (only != 0 && only != k + 1 || v.Lands.Hidden(l[0]) || !brine && l.Count < 3) continue; here = -1; rig.tx = (float)l.Average(c => c % W + .5); rig.tz = (float)l.Average(c => c / W + .5); rig.dist = 9; rig.Apply(); Console.WriteLine($"{(brine ? "shore" : "tarn")} {k + 1}: {l.Count} cells round {rig.tx:0.0},{rig.tz:0.0}");
            for (float t = 0; t < 4; t += dt) step(dt); here = k; for (float t = 0; t < seconds; t += dt) { frame++; step(dt); }
        }
        foreach (var q in seen.OrderByDescending(q => q.Value.Frames)) Console.WriteLine($"  {q.Key,-34} {100.0 * q.Value.Frames / Math.Max(1, frame - from):0}%  most {q.Value.Most}  first {q.Value.At}  in {string.Join(",", q.Value.Where.Take(9).Select(w => w + 1))}"); here = -1; Rec.Watch -= watch;
    }
}
