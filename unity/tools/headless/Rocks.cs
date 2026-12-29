// rocks=1 (step U1108): how the heaps of stones of the garden lie: how far the worst stone of each hangs over the ground, level as they were and as Core/Scree seats them now; and those of the map
using System; using System.Diagnostics; using System.Linq; using TerraMir; using TerraMir.Core;
static class Rocks
{
    public static void Tell(LandView v)
    {
        var land = v.Land; var scree = land.Scree; if (scree == null) return; var lands = v.Lands; var made = HeadlandPlanting.Sample(land, lands, new bool[land.N]).Where(d => scree.Knows(d.Kind)).Select(d => new Scree.Stone { Kind = d.Kind, X = d.X, Y = d.Y, Z = d.Z, Rot = d.Turn, Size = d.Size }).ToList();
        var clock = Stopwatch.StartNew(); var now = made.Select(s => scree.Seat(s)).ToList(); double ms = clock.Elapsed.TotalMilliseconds; string Far(double[] h) => $"over .03: {h.Count(x => x > .031)}, over .1: {h.Count(x => x > .1)}, over .3: {h.Count(x => x > .3)}, worst {h.DefaultIfEmpty(-9).Max():0.00}";
        Console.WriteLine($"stones of the garden: {made.Count}, seated in {ms:0.0} ms; level: {Far(made.Select(s => scree.Hangs(s)).ToArray())}; now: {Far(now.Select(s => scree.Hangs(s)).ToArray())}; moved {Enumerable.Range(0, made.Count).Count(k => made[k].Y != now[k].Y)}, sunk by up to {Enumerable.Range(0, made.Count).Select(k => made[k].Y - now[k].Y).DefaultIfEmpty(0).Max():0.00}");
        foreach (int k in Enumerable.Range(0, made.Count).OrderByDescending(k => scree.Hangs(made[k])).Take(8)) Console.WriteLine($"  {made[k].Kind} at {made[k].X:0.00},{made[k].Z:0.00}: hung {scree.Hangs(made[k]):0.00}, now {scree.Hangs(now[k]):0.00}, leans {Math.Sqrt(now[k].A * now[k].A + now[k].B * now[k].B):0.00}, lower by {made[k].Y - now[k].Y:0.00}");
        var map = scree.Lie(0); Console.WriteLine($"stones of the map: {map.Count}; {Far(map.Select(s => scree.Hangs(s)).ToArray())}"); foreach (var s in map.OrderByDescending(s => scree.Hangs(s)).Take(8)) Console.WriteLine($"  {s.Kind} at {s.X:0.00},{s.Z:0.00}: hangs {scree.Hangs(s):0.00}");
    }
}
