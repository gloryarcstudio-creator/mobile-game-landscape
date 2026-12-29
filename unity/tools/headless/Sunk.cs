// sunk=SECONDS (step U912): residents and children whose feet stay for half a second or more in the ground as it is drawn under them, or over it: by scene, for how long in all, how deep at the most and where. Step U1098: and those who stand still for a second or more in a tree or a bush. Step U1107: the children too, and whose feet are deeper than .22 under the water.
using System; using System.Collections.Generic; using System.Linq; using TerraMir; using TerraMir.Core; using UnityEngine;
static class Sunk
{
    sealed class Kind { public double In, Over, Deep, High; public string At = "", Up = ""; public double Leaves; public string Among = ""; public double Water, Drowned; public string Wet = ""; }
    public static void Watch(LandView v, float seconds, Action<float> step)
    {
        const float dt = 1 / 20f; var all = new SortedDictionary<string, Kind>(); var deep = new Dictionary<object, double>(); var high = new Dictionary<object, double>();
        var elbows = new Elbows(v.Land); var bathed = new Dictionary<object, double>(); var stood = new Dictionary<object, (double X, double Z, double T)>();
        void One(object who, string scene, string name, double x, double y, double z, double sit)
        {
            double ground = Math.Max(LandShape.WATER - .3, v.Land.Underfoot(x, z)), off = y - ground; if (!all.TryGetValue(scene, out var k)) all[scene] = k = new Kind();
            double d = deep.GetValueOrDefault(who), h = high.GetValueOrDefault(who); deep[who] = d = off < -.1 ? d + dt : 0; high[who] = h = off - Math.Max(0, sit) > .2 ? h + dt : 0;
            if (elbows.Among(x, y, z, out double nx, out double nz) && Math.Sqrt(nx * nx + nz * nz) > .1) { stood.TryGetValue(who, out var q); q = Math.Abs(q.X - x) + Math.Abs(q.Z - z) < .02 ? (x, z, q.T + dt) : (x, z, 0); stood[who] = q; if (q.T > 1) { k.Leaves += dt; k.Among = $"{name} at {x:0.00},{z:0.00}, {Math.Sqrt(nx * nx + nz * nz):0.00} deep"; } } else stood.Remove(who);
            double under = LandShape.WATER - y; bathed.TryGetValue(who, out double b); bathed[who] = b = under > .22 ? b + dt : 0; if (b > .5) { k.Water += dt; if (under > k.Drowned) { k.Drowned = under; k.Wet = $"{name} at {x:0.00},{z:0.00}, y {y:0.00}"; } }
            if (d > .5) { k.In += dt; if (-off > k.Deep) { k.Deep = -off; k.At = $"{name} at {x:0.00},{z:0.00}, y {y:0.00}"; } } if (h > .5) { k.Over += dt; if (off > k.High) { k.High = off; k.Up = $"{name} at {x:0.00},{z:0.00}, y {y:0.00}"; } }
        }
        for (float t = 0; t < seconds; t += dt)
        {
            step(dt); for (int k = 0; k < v.Folk.People.Count; k++) { var f = v.Folk.People[k]; Folk.Drawn(f, out double x, out double y, out double z); One(f, (v.Doings.SceneOf?.Invoke(f)?.GetType().Name ?? "-") + " " + f.State, Folk.Name(k) + ", " + v.Doings.Now(f), x, y, z, f.SitY); }
            foreach (var h in v.Kids.List) if (h.Grow > .3) One(h, "child " + h.St + " " + h.Pk, "child " + h.K + "." + h.Pi, h.X + h.Wx, h.Y, h.Z + h.Wz, 9);
        }
        foreach (var k in all.Where(k => k.Value.In > 0).OrderByDescending(k => k.Value.In)) Console.WriteLine($"in the ground {k.Key,-28} {k.Value.In,6:0.0} s, up to {k.Value.Deep:0.00}: {k.Value.At}");
        foreach (var k in all.Where(k => k.Value.Over > 0).OrderByDescending(k => k.Value.Over)) Console.WriteLine($"over the ground {k.Key,-28} {k.Value.Over,6:0.0} s, up to {k.Value.High:0.00}: {k.Value.Up}");
        foreach (var k in all.Where(k => k.Value.Water > 0).OrderByDescending(k => k.Value.Water)) Console.WriteLine($"in the water {k.Key,-28} {k.Value.Water,6:0.0} s, up to {k.Value.Drowned:0.00}: {k.Value.Wet}");
        foreach (var k in all.Where(k => k.Value.Leaves > 0).OrderByDescending(k => k.Value.Leaves)) Console.WriteLine($"in a plant {k.Key,-28} {k.Value.Leaves,6:0.0} s: {k.Value.Among}");
    }
}
