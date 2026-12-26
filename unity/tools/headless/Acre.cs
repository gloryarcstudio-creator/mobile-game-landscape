// field=SECONDS[,X,Z[,DIST]] (step U900): the ploughed field near that place (the camera's) as it is so long after its first row was sown, and the camera over it. Under 0: ploughing begins there now.
// What the ploughing, the sower and the reapers do is said each time it changes.
using System;
using System.Linq;
using TerraMir;
using TerraMir.Core;
using UnityEngine;

static class Acre
{
    static LandView view; static string was = ""; static float said;
    static T Of<T>() where T : class => view.Scenes.OfType<T>().FirstOrDefault();
    public static void Begin(LandView v, CameraRig rig, string how)
    {
        view = v; var q = how.Split(',').Select(s => double.Parse(s, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); var f = Of<Ploughing>(); if (f == null) return; if (q.Length > 2) { rig.tx = (float)q[1]; rig.tz = (float)q[2]; } if (q.Length > 3) rig.dist = (float)q[3];
        if (f.Furrows.Count > 0) f.Leave(); bool ok = q[0] < 0 ? f.Start(true) : f.Sown(rig.tx, rig.tz, q[0], Time.time); var m = f.On(f.L / 2.0, 1); if (ok) { rig.tx = (float)m[0]; rig.tz = (float)m[1]; } Console.WriteLine($"field: {ok}, {f.L} long at {m[0]:0.0}, {m[1]:0.0}, along {f.Ax}");
    }
    public static void Look()
    {
        if (view == null) return; var f = Of<Ploughing>(); if (Of<Reaping>() is Reaping z && z.St == "off" && z.Ready(Time.time) && Time.time - said > 20) { said = Time.time; Console.WriteLine($"{said:0} ripe: ok {z.Ok()}, evening {z.Eve():0.00}, wet {z.WetK():0.00}, away {z.CamDist():0}, free near {view.Folk.People.Count(p => view.Folk.SceneFree(p) && Math.Abs(p.X - f.X) + Math.Abs(p.Z - f.Z) < 25)} of {view.Folk.People.Count}"); } var s = Of<Sower>(); var r = Of<Reaping>(); string now = $"plough {f.St}, {f.Furrows.Count} furrows, sower {s.St}, reapers {r?.St}, row {r?.Row}, stooks {r?.Stooks.Count}{(f.Fallow > 0 ? ", going" : "")}"; if (now != was) Console.WriteLine($"{Time.time:0.0} {now}"); was = now;
    }
}
