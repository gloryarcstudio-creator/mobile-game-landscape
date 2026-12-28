// games=KIND:x,z|KIND:x,z (step U1023): these decorations stand there and children play on them all the time, as many as there is room for, so that a picture shows how they fit
using TerraMir;
using TerraMir.Core;
using UnityEngine;

sealed class Games : MonoBehaviour
{
    readonly System.Collections.Generic.List<(int kind, int cell)> places = new System.Collections.Generic.List<(int, int)>(); LandView view;
    public static void Begin(LandView v, string what)
    {
        var g = v.gameObject.AddComponent<Games>(); g.view = v; foreach (var one in what.Split('|')) { var w = one.Split(':'); var at = w[1].Split(','); int c = v.Land.Idx(int.Parse(at[0]), int.Parse(at[1])); v.Land.Obj[c] = (byte)int.Parse(w[0]); g.places.Add((int.Parse(w[0]), c)); }
        v.Land.ObjVersion++;
    }
    void Update()
    {
        var all = view.Kids?.List; if (all == null) return; int n = 0;
        foreach (var (kind, cell) in places) for (int slot = 0; slot < (kind == 27 ? 3 : 2) && n < all.Count; slot++, n++) { var h = all[n]; if (h.St != "play" || h.Play != cell) { h.St = "play"; h.Play = cell; h.Pk = kind; h.Slot = slot; h.T0 = Time.time - 3; } h.Pt = 9; h.Grow = 1; }
    }
}
