// Step U856 (Core/Paintwork): a building that has been painted is drawn with a copy of its model in its new colours. Two buildings of one kind painted alike share the copy; the copies
// nobody wears any more go once there are many, for whoever tries the colours one after another leaves one behind each time.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public sealed partial class SiteView
    {
        const int COATS = 24; readonly Dictionary<Mesh, Paintwork.Plan> plans = new Dictionary<Mesh, Paintwork.Plan>(); readonly Dictionary<(Mesh, int, int), Mesh> coats = new Dictionary<(Mesh, int, int), Mesh>();
        Building coatOf; int coatWall, coatRoof; string coatKey = "";

        Mesh Coat(Building b, Mesh mesh) => b.Wall == 0 && b.Roof == 0 || !Paintwork.Painted(b) ? mesh : Coat(mesh, b.Wall, b.Roof);
        Mesh Coat(Mesh mesh, int wall, int roof)
        {
            if (wall == 0 && roof == 0) return mesh; if (coats.TryGetValue((mesh, wall, roof), out var made)) return made; var plan = PlanOf(mesh); if (plan == null) return mesh;
            if (coats.Count >= COATS) Thin(); var c = mesh.colors; for (int k = 0; k < c.Length; k++) if (Paintwork.New(plan, k, wall, roof, out float r, out float g, out float b)) { var q = new Color(r, g, b, c[k].a); c[k] = gamma ? q : q.linear; }
            return coats[(mesh, wall, roof)] = Copy(mesh, c);
        }

        // the same model in other colours
        internal static Mesh Copy(Mesh mesh, Color[] c)
        {
            var made = new Mesh { name = mesh.name, indexFormat = mesh.indexFormat }; made.vertices = mesh.vertices; made.normals = mesh.normals; made.colors = c; var uv = mesh.uv; if (uv.Length == c.Length) made.uv = uv;
            var on = new List<Vector4>(); mesh.GetUVs(1, on); if (on.Count == c.Length) made.SetUVs(1, on); made.triangles = mesh.triangles; made.bounds = mesh.bounds; return made;
        }

        // what can be painted on this building, or null
        public Paintwork.Plan Paint(Building b) => Paintwork.Can(b) && Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m) && PlanOf(m) is Paintwork.Plan p && (p.Wall >= 0 || p.Roof >= 0) ? p : null;
        Paintwork.Plan PlanOf(Mesh mesh)
        {
            if (plans.TryGetValue(mesh, out var plan)) return plan; var c = mesh.colors; if (!mesh.isReadable || c.Length != mesh.vertexCount) return plans[mesh] = null; bool own = painted.Contains(mesh);
            var uv = mesh.uv; var on = new List<Vector4>(); if (!own) mesh.GetUVs(1, on); if (own ? uv.Length != c.Length : on.Count != c.Length) return plans[mesh] = null; var v = mesh.vertices; var tri = mesh.triangles; var rgb = new float[c.Length * 3]; var stuff = new Paintwork.Stuff[tri.Length / 3]; var area = new double[stuff.Length];
            for (int k = 0; k < c.Length; k++) { var q = gamma ? c[k] : c[k].gamma; rgb[k * 3] = q.r; rgb[k * 3 + 1] = q.g; rgb[k * 3 + 2] = q.b; }
            for (int t = 0; t < stuff.Length; t++)
            {
                int a = tri[t * 3], d = tri[t * 3 + 1], e = tri[t * 3 + 2]; area[t] = Vector3.Cross(v[d] - v[a], v[e] - v[a]).magnitude * .5; var mid = own ? (uv[a] + uv[d] + uv[e]) / 3 : default;
                stuff[t] = own ? Paintwork.Tile((int)(mid.x * 8), (int)((1 - mid.y) * 4)) : Paintwork.Faced(Mathf.RoundToInt(on[a].z));
            }
            int laid = Workshops.Roof(mesh.name); return plans[mesh] = Paintwork.Of(rgb, tri, stuff, area, own || laid >= 0, laid);      // step U1040: roofs laid tile by tile
        }

        void Thin()
        {
            var worn = new HashSet<(Mesh, int, int)>(); foreach (var b in View.Sites.List) if (Paintwork.Painted(b) && (meshes.TryGetValue(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m) || meshes.TryGetValue(MeshName(b.T, b.I, b.J), out m))) worn.Add((m, b.Wall, b.Roof));
            var gone = new List<(Mesh, int, int)>(); foreach (var k in coats.Keys) if (!worn.Contains(k)) gone.Add(k); foreach (var k in gone) { Off(coats[k]); coats.Remove(k); }
        }
        void Off(Mesh coat) { Thaw(coat); if (entire.TryGetValue(coat, out var whole)) { entire.Remove(coat); if (whole != null && whole != coat) Destroy(whole); } Distant.Forget(coat); Destroy(coat); }
        void Strip() { foreach (var c in coats.Values) if (c != null) Off(c); coats.Clear(); }

        // of its picture on the card
        string CoatKey(Building b) { if (coatOf != b || coatWall != b.Wall || coatRoof != b.Roof) { coatOf = b; coatWall = b.Wall; coatRoof = b.Roof; coatKey = "#" + b.Wall + "." + b.Roof; } return coatKey; }
    }
}
