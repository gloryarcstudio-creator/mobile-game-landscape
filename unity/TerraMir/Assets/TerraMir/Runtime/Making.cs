// Step U1082: a building gets its boards, bushes, windows and round edges when it is first asked for (step U863: a new settlement shows a handful of the hundred). That takes a phone up to a second, so it is done
// beside the game (Hands): what stands in the settlement is asked for as soon as the game begins and is there in the first picture; whatever comes later is drawn as soon as it is made, one in a frame.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        const string LENDER = "bld_house_v1"; Sheet lender;      // step U1062: the house that lends its window (Core/Backs), as it was before its shutters were drawn anew
        internal readonly HashSet<Mesh> Raw = new HashSet<Mesh>(); readonly Dictionary<Mesh, Making> making = new Dictionary<Mesh, Making>(); bool begun; int landed = -1; Mesh hall;
        readonly Dictionary<Mesh, (float[] Walls, float[] Glass)> plain = new Dictionary<Mesh, (float[], float[])>();      // step U1061 (Core/Cottages): the houses as the scenes measure them, before their tiles and boards

        // a model on the bench and what comes of it besides: its lit windows, its lanterns, the walls and panes it had before
        sealed class Making { public string Name; public Mesh M; public Sheet S, White; public System.Func<Sheet> From; public bool Own; public Snow On; public List<double[]> Panes; public List<Quayside.Light> Lamps, Office; public float[] Walls, Glass; public Hands.Job Job; }

        // how the snow lies on it when it stands in the snow (Core/Snowcaps)
        sealed class Snow { public double Below = Snowcaps.BELOW; public bool House; public Vector3? Fire; }
        static readonly Snow VILLAGE = new Snow();
        readonly Dictionary<Mesh, System.Func<Sheet>> unread = new Dictionary<Mesh, System.Func<Sheet>>();      // those that are not even read yet: most of them never are

        Making Ask(string name, Mesh m, Snow on = null)
        {
            if (making.TryGetValue(m, out var k)) return k; if (on == null && name.StartsWith("bld_snow_", System.StringComparison.Ordinal)) on = VILLAGE;
            k = making[m] = new Making { Name = name, M = m, Own = m == hall || painted.Contains(m), On = on }; if (!unread.TryGetValue(m, out k.From)) k.S = Sheet.Of(m); k.Job = Hands.Begin(name, () => Shape(k)); return k;
        }
        void Lay(string name, string its, System.Func<Sheet> read) { var m = new Mesh { name = its }; if (meshes.TryGetValue(name, out var old)) { unread.Remove(old); Destroy(old); } meshes[name] = m; unread[m] = read; }
        // the model of this name, now; false: there is none
        bool Model(string name, out Mesh m) { if (!meshes.TryGetValue(name, out m)) return false; if (Raw.Contains(m)) Land(Ask(name, m)); return true; }
        Mesh Model(string name) => Model(name, out var m) ? m : null;
        // the same without waiting for it: false while it is being made. In a photograph and in the pictures of the stand it is there at once
        bool Ready(string name, out Mesh m, Snow on = null)
        {
            if (!meshes.TryGetValue(name, out m)) return false; if (!Raw.Contains(m)) return true; var k = Ask(name, m, on); if (!begun) return false;
            if (Forge.Beside) { if (landed == Time.frameCount || !k.Job.Done) return false; landed = Time.frameCount; } Land(k); return true;
        }
        internal bool Ready(string name) => Ready(name, out _);
        // what this building is drawn with; null: nothing
        string NameOf(Building b) { string n = MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look); return meshes.ContainsKey(n) || meshes.ContainsKey(n = MeshName(b.T, b.I, b.J)) ? n : null; }
        string Below(Building b) => b.Lvl > 1 ? MeshName(b.T, b.I, b.J, b.Lvl - 1, b.Style, b.Look) : null;
        string Higher(Building b) => MeshName(b.T, b.I, b.J, b.Lvl + 1, b.Style, b.Look);

        // everything that stands in the settlement
        void Order()
        {
            void One(string name, Snow on = null) { if (name != null && meshes.TryGetValue(name, out var m) && Raw.Contains(m)) Ask(name, m, on); } if (hall != null && Raw.Contains(hall)) Ask("bld_hall", hall); if (View.Sites == null) return;
            for (int q = 1; q < View.Sites.List.Count; q++) { var b = View.Sites.List[q]; if (Elsewhere(b, q)) continue; var on = b.Done && !Paintwork.Painted(b) ? SnowOn(b) : null; One(NameOf(b), on); if (!b.Done && Larger(b)) One(Below(b)); if (b.T == "windmill") { One("wm_cap", on); One("wm_sails"); } if (b.T == "school") { One("sch_crown"); One("sch_bell"); } }
            if (View.Folk != null && View.Folk.Bay != null && View.Folk.Bay.ProjectDone) One("bld_office");
        }
        void Begin() { Order(); foreach (var k in new List<Making>(making.Values)) Land(k); begun = true; }

        // on the main thread: it takes the place of the model as it was
        void Land(Making k)
        {
            var m = k.M; if (!Raw.Remove(m)) return; making.Remove(m); unread.Remove(m); if (!Hands.Need(k.Job)) return; Distant.Forget(m); Thaw(m); k.S.Into(m);
            if (k.Walls != null) plain[m] = (k.Walls, k.Glass); if (k.Panes != null) panes[m] = k.Panes; if (k.Lamps != null) lamps[m] = k.Lamps; if (k.Office != null) office = k.Office; if (k.On != null) Cap(m, k.White);
        }

        // on any thread
        void Shape(Making k)
        {
            var m = k.S; string name = k.Name; if (name == "bld_pier" || name == "pic_pier") { k.S = Pier(name); return; } if (k.From != null) m = k.S = k.From(); if (k.Own) Restore(k); else Finish(k);
            if (k.On != null) k.White = Whitened(m, k.On.Below, k.On.House, k.On.Fire);
        }
        // the island's own houses, painted by hand
        void Restore(Making k)
        {
            var m = k.S; string name = k.Name;
            if (Cottages.Is(name)) { Reglaze(m, name); k.Walls = Corners(m); k.Glass = Panes(m); Restock(m, name); Veil(m); } else { Restock(m, name); Veil(m); if (Backs.Is(name)) Reglaze(m, name); }
            if (name.StartsWith("bld_" + Teahouse.KIND, System.StringComparison.Ordinal)) Lampions(k);      // step U1228
        }
        void Finish(Making k)
        {
            var m = k.S; string type = m.name.Substring(m.name.LastIndexOf(' ') + 1); Straighten(m); var field = Crops.Is(m.name.Replace("Site ", "")) ? Field(m) : null; var made = Take(m, Fittings.Strip);
            var bushes = field == null ? Plant(m) : null; var joined = Fit(m, out k.Panes); var wall = Turn(m, gamma);
            Clad(m, gamma, 1, true, wall); BuildingView.Round(m); if (field != null) Sow(m, field, gamma); Leaf(m, bushes); Leaf(m, joined); Leaf(m, made, Fittings.Sway);   // step U729: their barrels, pots and posts are round too
            if (m.name.EndsWith(Customs.NAME, System.StringComparison.Ordinal)) { k.Office = new List<Quayside.Light>(); Kindle(m, gamma, k.Office, Herds.GLOWS); Kindle(m, gamma, k.Office); }      // step U1077: the harbour office's windows and its lantern
            Lit(k, type);
        }
        // step U1228: the little lamps of the tea house shine on the map as well (SiteView.Lanterns)
        static void Lampions(Making k)
        {
            var c = k.S.colors; var v = k.S.vertices; var tri = k.S.triangles; var at = new List<double>(); var kind = new List<int>(); for (int t = 0; t + 2 < tri.Length; t += 3) { var q = c[tri[t]]; if (q.a > .01f || !Teahouse.Lit(q.r, q.g, q.b)) continue; for (int e = 0; e < 3; e++) { var p = v[tri[t + e]]; at.Add(p.x); at.Add(p.y); at.Add(-p.z); } kind.Add(Quayside.LANTERN); }
            var lit = Quayside.Find(at, kind); var mid = lit.FindAll(l => l.Y > .5); mid.Sort((a, b) => System.Math.Abs(a.X + .29).CompareTo(System.Math.Abs(b.X + .29))); lit.RemoveAll(l => l.Y > .5 ? l != mid[0] : l.Z > 0); if (lit.Count > 0) k.Lamps = lit;      // one of the cord and that of the table at the back: with all six it was as bright as day
        }
        void Lit(Making k, string type) { int lamp = Quayside.Lamp(type); if (lamp == 0) return; var lit = new List<Quayside.Light>(); Kindle(k.S, gamma, lit, lamp); if (lit.Count > 0) k.Lamps = lit; }
        // step U784 (Core/Haven): the pier as it grows, and as the menus show it
        Sheet Pier(string name) { var b = Shaping(); var d = name == "bld_pier" ? DockMesh.HavenModel(Into(b)) : DockMesh.HavenPicture(Into(b)); var m = Tri(d.Pos, d.Col, name, gamma); Leaf(m, Shaped(b)); return m; }
    }
}
