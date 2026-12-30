// trample=SECONDS (step U1133): the farm's animals (Core/YardRoom) on the earth of the flower beds: for each size of animal how many there are at a time, what share of the time one stands or walks in a bed, and where it was seen last.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core;
static class Trample
{
    static readonly System.Reflection.FieldInfo BEASTS = typeof(YardRoom).GetField("all", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); static int said;
    static YardRoom Room(LandView v) { for (int k = 0; k < v.Land.Around.Count; k++) if (v.Land.Around[k].Whose is YardRoom r) return r; return new YardRoom((x, z) => 0); }
    public static void Watch(LandView v, float seconds, Action<float> step)
    {
        const float dt = 1 / 20f; var all = new SortedDictionary<double, (int n, int on, int touch, string at)>(); int frames = 0; var bars = new SortedDictionary<string, (int n, int on, int ends, string at)>(); var geese = v.Scenes.OfType<FarmGeese>().FirstOrDefault();
        double Off(double x, double z) { double off = 9; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); for (int e = -1; e <= 1; e++) for (int a = -1; a <= 1; a++) if (v.Land.Inb(i + a, j + e) && v.Land.Obj[v.Land.Idx(i + a, j + e)] == Kerbs.BED) off = Math.Min(off, Math.Max(Math.Abs(x - i - a - .5), Math.Abs(z - j - e - .5)) - Kerbs.HALF); return off; }
        void Bar(string what, double x, double z, double rot, double half) { bars.TryGetValue(what, out var q); q.n++; if (Off(x, z) < 0) q.on++; if (Off(x + Math.Sin(rot) * half, z + Math.Cos(rot) * half) < 0 || Off(x - Math.Sin(rot) * half, z - Math.Cos(rot) * half) < 0) { q.ends++; q.at = $"{x:0.00},{z:0.00}"; } bars[what] = q; }
        for (float t = 0; t < seconds; t += dt)
        {
            step(dt); frames++; for (int k = 0; k < v.Cows.Shown; k++) { var c = v.Cows.List.Where(h => h.B != null && h.Ok).ElementAt(k); Bar("cow", c.X, c.Z, c.Rot, .27); } if (geese != null) foreach (var g in geese.List) if (g.Ok && geese.Now == "home") Bar("goose", g.Px, g.Pz, g.Rot, .13);
            for (int k = 0; k < v.Land.Around.Count; k++)
            {
                var b = v.Land.Around[k]; if (b.Whose is not YardRoom) continue; double r = Math.Round(b.Thick / 2, 3); all.TryGetValue(r, out var q); q.n++; TerraMath.Unwarp(b.X, b.Z, out double x, out double z);
                double off = 9; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); for (int e = -1; e <= 1; e++) for (int a = -1; a <= 1; a++) if (v.Land.Inb(i + a, j + e) && v.Land.Obj[v.Land.Idx(i + a, j + e)] == Kerbs.BED) off = Math.Min(off, Math.Max(Math.Abs(x - i - a - .5), Math.Abs(z - j - e - .5)) - Kerbs.HALF);
                if (off < 0) { q.on++; q.at = $"{x:0.00},{z:0.00}"; } if (off < r * .8) q.touch++; all[r] = q;
            }
            if (frames % 20 == 0 && said < 40) foreach (System.Collections.DictionaryEntry e in (System.Collections.IDictionary)BEASTS.GetValue(v.Land.Around.Count > 0 ? Room(v) : null))      // where each one's own way is, how far aside it goes and how fast
            {
                double G(string n) => (double)e.Value.GetType().GetField(n).GetValue(e.Value); double x = G("X"), z = G("Z"), dx = G("DX"), dz = G("DZ"); TerraMath.Unwarp(x + dx, z + dz, out double gx, out double gz); if (!(bool)e.Value.GetType().GetField("Here").GetValue(e.Value)) continue; int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (!v.Land.Inb(i, j) || v.Land.Obj[v.Land.Idx(i, j)] != Kerbs.BED || Math.Max(Math.Abs(gx - i - .5), Math.Abs(gz - j - .5)) > Kerbs.HALF) continue; TerraMath.Unwarp(x, z, out double bx, out double bz);
                said++; Console.WriteLine($"  {frames * dt:0} s: {e.Key} in the bed {i},{j} at {gx - i - .5:0.00},{gz - j - .5:0.00}, own way {bx - i - .5:0.00},{bz - j - .5:0.00}, aside {dx:0.00},{dz:0.00}, goes {G("VX"):0.00},{G("VZ"):0.00}, open {(v.Land.Kerbs.Open(i, j, 1, 0) ? "+x " : "")}{(v.Land.Kerbs.Open(i, j, -1, 0) ? "-x " : "")}{(v.Land.Kerbs.Open(i, j, 0, 1) ? "+z " : "")}{(v.Land.Kerbs.Open(i, j, 0, -1) ? "-z" : "")}");
            }
        }
        foreach (var k in all) Console.WriteLine($"trample: size {k.Key:0.000}: {k.Value.n / (double)frames:0.0} at a time, on a bed {100.0 * k.Value.on / k.Value.n:0.0}%, with a foot in it {100.0 * k.Value.touch / k.Value.n:0.0}%, last at {k.Value.at}");
        foreach (var k in bars) Console.WriteLine($"trample: {k.Key}: {k.Value.n / (double)frames:0.0} at a time, its middle on a bed {100.0 * k.Value.on / k.Value.n:0.0}%, one of its ends {100.0 * k.Value.ends / k.Value.n:0.0}%, last at {k.Value.at}");
        int beds = v.Land.Obj.Count(o => o == Kerbs.BED); Console.WriteLine($"trample: {beds} beds");
    }
}
