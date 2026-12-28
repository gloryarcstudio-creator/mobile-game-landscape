// loads=x,z[,step[,turn]] (step U1025): residents stand there in a row, each with another load (Core/Burdens), in the order of Burdens.ALL; turn 0: their faces to the south, 3.14: their backs
using System.Globalization;
using System.Linq;
using TerraMir;
using TerraMir.Core;
using UnityEngine;

sealed class Loads : MonoBehaviour
{
    LandView view; double x, z, step = .45, turn; static readonly string[] FROM = { null, null, null, "garden", "farm", "fisher", "bakery", "bakery", null, null, null };
    static readonly string[] WHAT = { "wood", "stone", "food", "food", "food", "food", "food", null, "planks", "furn", "cloth" };
    public static void Begin(LandView v, string what) { var g = v.gameObject.AddComponent<Loads>(); g.view = v; var w = what.Split(',').Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray(); g.x = w[0]; g.z = w[1]; if (w.Length > 2) g.step = w[2]; if (w.Length > 3) g.turn = w[3]; System.Console.WriteLine("open places: " + g.Open()); }
    // level ground with nothing on it, five cells wide and three deep
    string Open()
    {
        var land = view.Land; var found = new System.Collections.Generic.List<string>(); for (int j = 1; j < 60; j++) for (int i = 2; i < land.W - 6; i++) { bool good = true; for (int b = 0; b < 3 && good; b++) for (int a = 0; a < 5 && good; a++) { int c = land.Idx(i + a, j + b); good = land.Heights[c] >= 2 && land.Heights[c] == land.Heights[land.Idx(i, j)] && land.Obj[c] == 0 && land.Bld[c] == 0; } if (good) found.Add($"{i + 2},{j + 1}"); }
        return string.Join(" ", found.Take(40));
    }
    void Update()
    {
        var all = view.Folk.People; for (int k = 0; k < WHAT.Length && k < all.Count; k++)
        {
            var f = all[k]; if (f.Rest) view.Folk.EndRest(f); f.Path = null; f.State = "held"; f.JobKind = null; f.Wait = 9; f.X = x + (k - 5) * step; f.Z = z; f.Rot = turn; f.Role = FROM[k] == null ? null : new Building { T = FROM[k], Done = true }; f.CarryR = WHAT[k]; f.CarryN = k == 3 ? 3 : 2; f.Load = WHAT[k] == null;
            if (Burdens.Of(f) != Burdens.ALL[k]) System.Console.WriteLine($"EXCEPTION load {k}: {Burdens.Of(f)}");
        }
    }
}
