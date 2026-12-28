// games=KIND:x,z|KIND:x,z (step U1023): these decorations stand there and children play on them all the time, as many as there is room for, so that a picture shows how they fit; on one that is for
// the residents (step U1024: 22 the swing, 12 the bench, 50 the rocking chair) one of them rests again and again: KIND:x,z:K the K-th
using System.Linq;
using TerraMir;
using TerraMir.Core;
using UnityEngine;

sealed class Games : MonoBehaviour
{
    readonly System.Collections.Generic.List<(int kind, int cell, int who)> places = new System.Collections.Generic.List<(int, int, int)>(); LandView view;
    public static void Begin(LandView v, string what)
    {
        var g = v.gameObject.AddComponent<Games>(); g.view = v; foreach (var one in what.Split('|')) { var w = one.Split(':'); var at = w[1].Split(','); int c = v.Land.Idx(int.Parse(at[0]), int.Parse(at[1])); v.Land.Obj[c] = (byte)int.Parse(w[0]); g.places.Add((int.Parse(w[0]), c, w.Length > 2 ? int.Parse(w[2]) : -1)); }
        v.Land.ObjVersion++; foreach (var p in v.Folk.People) if (g.places.Any(q => q.cell == v.Folk.CellOf(p) || q.cell == p.RestC)) { v.Folk.EndRest(p); p.X += 1.2; p.Wait = 30; }      // whoever sat in what stood there before
    }
    void Update()
    {
        var all = view.Kids?.List; if (all == null) return; int n = 0;
        foreach (var (kind, cell, who) in places)
        {
            if (Folk.RestKind(kind))
            {
                var folk = view.Folk; if (who >= 0 ? folk.People[who].Rest && folk.People[who].RestC == cell : folk.People.Any(p => p.Rest && p.RestC == cell)) continue; var f = who >= 0 ? folk.People[who] : folk.People.FirstOrDefault(p => p.State == "idle" && !p.Rest && p.Role == null && p.SitY == 0); if (f == null) continue; if (who >= 0) { folk.EndRest(f); f.State = "idle"; f.Path = null; }
                f.X = cell % view.Land.W + .5; f.Z = cell / view.Land.W + .5; f.RestC = cell; folk.Resting[cell] = 1; folk.Sit(f); System.Console.WriteLine($"resident {folk.People.IndexOf(f)} sits down on {kind}"); continue;
            }
            for (int slot = 0; slot < (kind == 27 ? 3 : 2) && n < all.Count; slot++, n++) { var h = all[n]; if (h.St != "play" || h.Play != cell) { h.St = "play"; h.Play = cell; h.Pk = kind; h.Slot = slot; h.T0 = Time.time - 3; } h.Pt = 9; h.Grow = 1; }
        }
    }
}
