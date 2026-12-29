// the tap #topped (step U1088): the three buildings nearest to the place the camera looks at are finished once more: a jump, dust and stars (Core/Ovation); soon=SECONDS: the picture so long afterwards
using System.Linq; using TerraMir; using TerraMir.Core;
static class Topped
{
    public static void Now(LandView view)
    {
        var rig = UnityEngine.Object.FindFirstObjectByType<CameraRig>(); rig.GroundAt(new UnityEngine.Vector2(UnityEngine.Screen.width * .5f, UnityEngine.Screen.height * .5f), out var g); double x = g.x, z = g.y; var show = view.GetComponent<OvationView>();
        foreach (var b in view.Sites.List.Where(b => b.Done && !b.Ruin).OrderBy(b => TerraMath.JsHypot(b.I + 1 - x, b.J + 1 - z)).Take(3)) { b.Pop = .55; show.Begin(b); System.Console.WriteLine("topped: " + b.T + " at " + b.I + "," + b.J); }
    }
}
