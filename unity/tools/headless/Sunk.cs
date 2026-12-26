// sunk=SECONDS (step U912): residents and children whose feet stay for half a second or more in the ground as it is drawn under them, or over it: by scene, for how long in all, how deep at the most and where.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Sunk
{
    sealed class Kind { public double In, Over, Deep, High; public string At = "", Up = ""; }
    public static void Watch(LandView v, float seconds, Action<float> step)
    {
        const float dt = 1 / 20f; var all = new SortedDictionary<string, Kind>(); var deep = new Dictionary<object, double>(); var high = new Dictionary<object, double>();
        void One(object who, string scene, string name, double x, double y, double z, double sit)
        {
            double ground = Math.Max(LandShape.WATER - .3, v.Land.Underfoot(x, z)), off = y - ground; if (!all.TryGetValue(scene, out var k)) all[scene] = k = new Kind();
            double d = deep.GetValueOrDefault(who), h = high.GetValueOrDefault(who); deep[who] = d = off < -.1 ? d + dt : 0; high[who] = h = off - Math.Max(0, sit) > .2 ? h + dt : 0;
            if (d > .5) { k.In += dt; if (-off > k.Deep) { k.Deep = -off; k.At = $"{name} at {x:0.00},{z:0.00}, y {y:0.00}"; } } if (h > .5) { k.Over += dt; if (off > k.High) { k.High = off; k.Up = $"{name} at {x:0.00},{z:0.00}, y {y:0.00}"; } }
        }
        for (float t = 0; t < seconds; t += dt)
        {
            step(dt); for (int k = 0; k < v.Folk.People.Count; k++) { var f = v.Folk.People[k]; Folk.Drawn(f, out double x, out double y, out double z); One(f, (v.Doings.SceneOf?.Invoke(f)?.GetType().Name ?? "-") + " " + f.State, Folk.Name(k) + ", " + v.Doings.Now(f), x, y, z, f.SitY); }
        }
        foreach (var k in all.Where(k => k.Value.In > 0).OrderByDescending(k => k.Value.In)) Console.WriteLine($"in the ground {k.Key,-28} {k.Value.In,6:0.0} s, up to {k.Value.Deep:0.00}: {k.Value.At}");
        foreach (var k in all.Where(k => k.Value.Over > 0).OrderByDescending(k => k.Value.Over)) Console.WriteLine($"over the ground {k.Key,-28} {k.Value.Over,6:0.0} s, up to {k.Value.High:0.00}: {k.Value.Up}");
    }
}
