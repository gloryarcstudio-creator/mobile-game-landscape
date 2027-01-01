// Draws the buildings the player adds (step U11) and their upgraded levels (U16): a building site rises from the ground as the residents work
// (scale y .1 + .9 × progress, with the scaffold around it), and gives a little jump when it is finished (pops).
// Also the see-through green or red outline of the place being chosen (ghostHouse). The meshes are the
// prototype's own (GEO.bay_cottage1_v0..2, GEO.lumber, GEO.gather, GEO.pier, scaffoldGeo), flat shaded like matFlat.
// The pier (U18) turns to the open water beside it, as pierLayout() turns it (rotation.y, mirrored here); a finished
// pier gets its landing, bank wall, gangway and lantern (U19, makeHomeDock), rebuilt when the ground near it changes.
// When the harbour office is open (U21) it stands in the pier's place (showBayOffice: GEO.bay_stone2 at .74).
// The hall and the ruins of a new game are drawn by BuildingView; a ruin being restored or restored (step U26) is drawn
// here, with the prototype's GEO[t] at the ruin's place (restored.bytes), and the restored mill turns its sails.
// The bridges (step U32, bridgeGeo) are one mesh, built again when one is added, and the bridge being drawn is shown
// in the outline's green or red (ghostBridge). So are the stairs (step U33, stairGeo), whose outline is ghostBridge too.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class SiteView : MonoBehaviour
    {
        public LandView View;
        readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        Material mat, ghostMat;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // the place being chosen; Kind is null when there is none
        public string GhostKind; public int GhostI, GhostJ; public bool GhostOk; public Building GhostOf;      // GhostOf: the building that is being moved (step U898)
        // the bridge being drawn (ghostBridge); null when there is none
        public Bridge GhostBridge; public bool GhostBridgeOk;

        Mesh bridgeMesh, ghostBridgeMesh; int bridgeVer = -1; string ghostBridgeKey = "";
        // the stair being drawn: its lower and higher cell (GhostStairLo -1 when there is none)
        public int GhostStairLo = -1, GhostStairHi = -1; public bool GhostStairOk;
        Mesh stairMesh, ghostStairMesh; int stairVer = -1, ghostStairLo = -1, ghostStairHi = -1;

        Mesh dock, blades; bool haven; Matrix4x4 dockAt = Matrix4x4.identity; string dockKey = ""; float dockCheck; bool gamma;
        Mesh stiltAcc; string stiltKey = ""; float stiltCheck; int ghostStiltAt = -1; double ghostStiltRot;   // step U101

        HeadlandArt art;
        readonly HashSet<Mesh> painted = new HashSet<Mesh>();

        void Start()
        {
            var models = Models.All();
            var smooth = Shader.Find("TerraMir/Smooth");
            var blob = Shader.Find("TerraMir/Blob");
            if (models == null || smooth == null || blob == null) { Debug.LogError("TerraMir: meshes.bytes or the Smooth/Blob shaders are missing"); enabled = false; return; }
            gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in models.meshes)
                if (d.name.StartsWith("bld_") || d.name.StartsWith("wm_") || d.name.StartsWith("sch_") || d.name == "scaffold") Lay(d.name, "Site " + d.name, () => Facets(d, gamma));   // the windmill's cap and sails, the school's birch and bell too
            foreach (var n in new[] { "bld_house_v0", "bld_house_v1", "bld_house_v2", "bld_house2_v0", "bld_house2_v1", "bld_house2_v2", "bld_lumber", "bld_gather", "bld_lumber2", "bld_gather2", "bld_pier", "bld_sawmill", "bld_sawmill2", "bld_quarry", "bld_quarry2", "bld_fisher", "bld_fisher2", "bld_farm", "bld_farm2", "bld_store", "bld_store2", "bld_market", "bld_market2", "bld_bakery", "bld_tools", "bld_carpenter", "bld_weaver", "bld_office", "scaffold" })
                if (!meshes.ContainsKey(n)) { Debug.LogError("TerraMir: meshes.bytes has no mesh " + n); enabled = false; return; }
            // the restored places as GEO.mill, GEO.garden ... and the mill's sails (bladesGeo), in their own coordinates
            var restored = Resources.Load<TextAsset>("TerraMir/restored");
            if (restored == null) Debug.LogError("TerraMir: Resources/TerraMir/restored.bytes is missing");
            else
                foreach (var b in BuildingMesh.Read(restored.bytes))
                {
                    if (b.Type == "blades") blades = BuildingView.LocalMesh(b, gamma);
                    else Lay(MeshName(b.Type, b.I, b.J), "Boat " + b.Type, () => BuildingView.Local(b, gamma));
                }
            // the forest, stone and stilt houses at levels 1 and 2, three variants each (step U100): GEO.bay_<style><level>_v<n>
            var houses = Resources.Load<TextAsset>("TerraMir/housemesh");
            if (houses == null) Debug.LogError("TerraMir: Resources/TerraMir/housemesh.bytes is missing");
            else foreach (var b in BuildingMesh.Read(houses.bytes)) Lay(b.Type, "Boat " + b.Type, () => BuildingView.Local(b, gamma));
            art = View.GetComponent<HeadlandArt>();
            if (art != null)
                foreach (var item in art.Meshes)
                {
                    if (item.Key.StartsWith("palm_") || item.Key.StartsWith("pass_") || item.Key.StartsWith("snow_"))
                    {
                        meshes["bld_" + item.Key] = item.Value;
                        painted.Add(item.Value);
                        continue;
                    }
                    if (!item.Key.StartsWith("bld_")) continue;
                    if (meshes.TryGetValue(item.Key, out var previous)) { unread.Remove(previous); Destroy(previous); }
                    meshes[item.Key] = item.Value;
                    painted.Add(item.Value);
                }
            mat = new Material(smooth); clads = false;
            var clad = Shader.Find("TerraMir/Cladding");
            if (View.Land.ArtRevision >= 455 && art != null && art.Surface != null && clad != null)   // step U692
            {
                mat = new Material(clad) { mainTexture = HeadlandArt.Woven };
                foreach (var m in meshes.Values) if (!painted.Contains(m)) Raw.Add(m);
                if (blades != null) { var m = Sheet.Of(blades); var made = Take(m, Fittings.Strip); Clad(m, gamma); Leaf(m, made); m.Into(blades); }   // step U777
                foreach (var kv in meshes) if (painted.Contains(kv.Value) && (Fittings.Own(kv.Key) || Backs.Is(kv.Key))) Raw.Add(kv.Value);
                if (meshes.TryGetValue(LENDER, out var its) && painted.Contains(its)) lender = Sheet.Of(its); if (art.Meshes.TryGetValue("hall", out hall)) Raw.Add(hall);      // drawn by BuildingView from the first moment
                clads = true;
            }
            else { foreach (var kv in unread) kv.Value().Into(kv.Key); unread.Clear(); }
            haven = View.Land.ArtRevision >= 455;                                                      // step U784
            if (haven && clads) foreach (string name in new[] { "bld_pier", "pic_pier" }) { Lay(name, name, null); Raw.Add(meshes[name]); }      // Pier makes them
            else if (haven) { var d = DockMesh.HavenModel(); meshes["bld_pier"] = TriMesh(d.Pos, d.Col, "bld_pier", gamma); d = DockMesh.HavenPicture(); meshes["pic_pier"] = TriMesh(d.Pos, d.Col, "pic_pier", gamma); }
            ghostMat = new Material(blob);   // MeshBasicMaterial, transparent, opacity .62, no depth writes
            Order();
        }

        // step U741 (Core/Crops): the farm without the bars that stood for its rows, and the plants in their place; before the cladding, while every triangle has corners of its own
        static Crops Field(Sheet m)
        {
            var v = m.vertices; var nr = m.normals; var col = m.colors; var p = new List<float>(v.Length * 3); var c = new List<float>(v.Length * 3); for (int k = 0; k < v.Length; k++) { p.Add(v[k].x); p.Add(v[k].y); p.Add(-v[k].z); c.Add(col[k].r); c.Add(col[k].g); c.Add(col[k].b); }
            // the corners of a triangle stand as on the page, only their order in it is turned (Flat), which a box does not mind
            var rows = new List<Crops.Row>(); var rest = new List<int>(); Crops.Bars(p, c, rows, rest); if (rows.Count == 0) return null; var field = new Crops(); field.Sow(rows);
            int n = rest.Count; var v2 = new Vector3[n]; var n2 = new Vector3[n]; var c2 = new Color[n]; var tri = new int[n]; for (int k = 0; k < n; k++) { v2[k] = v[rest[k]]; n2[k] = nr[rest[k]]; c2[k] = col[rest[k]]; tri[k] = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1; }
            m.Clear(); m.vertices = v2; m.normals = n2; m.colors = c2; m.triangles = tri; return field;
        }
        static void Sow(Sheet m, Crops field, bool gamma)
        {
            var v = new List<Vector3>(m.vertices); var nr = new List<Vector3>(m.normals); var col = new List<Color>(m.colors); var uv = new List<Vector2>(m.uv); var on = new List<Vector4>(); m.GetOn(on); var tri = new List<int>(m.triangles); int first = v.Count;
            for (int k = 0; k < field.Sway.Count; k++)
            {
                v.Add(LandView.ToWorld(field.Pos[k * 3], field.Pos[k * 3 + 1], field.Pos[k * 3 + 2])); nr.Add(LandView.ToWorld(field.Nor[k * 3], field.Nor[k * 3 + 1], field.Nor[k * 3 + 2])); var c = new Color((float)field.Col[k * 3], (float)field.Col[k * 3 + 1], (float)field.Col[k * 3 + 2], 1); if (gamma) c = c.gamma; c.a = 0; col.Add(c); uv.Add(Vector2.zero); on.Add(new Vector4(0, 0, Cladding.NONE, 1 + (float)field.Sway[k]));
            }
            for (int t = 0; t + 2 < field.Tri.Count; t += 3) { tri.Add(first + field.Tri[t]); tri.Add(first + field.Tri[t + 2]); tri.Add(first + field.Tri[t + 1]); }      // the space is mirrored
            m.Clear(); m.SetVertices(v); m.SetNormals(nr); m.SetColors(col); m.SetUVs(uv); m.SetOn(on); m.SetTriangles(tri);
        }

        // step U753 (Core/Crowns): a building, ruin or decoration without the green balls that stood for its bushes, and leafy ones in their place. Plant: before the cladding, while every triangle has
        // corners of its own; Leaf: after it, when the edges are round
        internal sealed class Bushes { public readonly List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public readonly List<int> Tri = new List<int>(); public Barks.Coat Coat, Veins, Grain; public readonly Greenery Green = new Greenery(); public List<double> Sod; }
        // step U1125 (Core/Crisp): two paints meet in a line
        static void Edged(Bushes b, string type) { if (Flowerbeds.Sort(type) < 0 && Flowerbeds.PieceOf(type) < 0 && type != "dec_16") Crisp.Cut(b.Pos, b.Nor, b.Col, b.Tri, b.Coat, b.Veins, b.Grain); }      // petals keep their soft paint
        // step U785 (Core/Hips): roofs whose corners stood askew; before everything else, while every triangle has corners of its own
        internal static void Straighten(Sheet m)
        {
            var v = m.vertices; if (m.triangles.Length != v.Length) return; var p = new float[v.Length * 3]; for (int k = 0; k < v.Length; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = -v[k].z; }
            var moved = Hips.Straighten(m.name.Substring(m.name.LastIndexOf(' ') + 1), p); if (moved == null) return; var nr = m.normals; moved.Sort(); foreach (int k in moved) v[k] = new Vector3(p[k * 3], p[k * 3 + 1], -p[k * 3 + 2]);
            for (int t = 0; t + 2 < moved.Count; t += 3) { int a = moved[t]; var f = Vector3.Cross(v[a + 1] - v[a], v[a + 2] - v[a]).normalized; if (Vector3.Dot(f, nr[a]) < 0) f = -f; nr[a] = nr[a + 1] = nr[a + 2] = f; }
            m.vertices = v; m.normals = nr;
        }
        // step U786 (Core/Masonry): the round walls of towers in narrow strips, at the end of the mesh; what they are faced with is known then
        static Masonry Turn(Sheet m, bool gamma)
        {
            string type = m.name.Substring(m.name.LastIndexOf(' ') + 1); if (!Masonry.Is(type)) return null; var v = m.vertices; if (m.triangles.Length != v.Length) return null; var c = m.colors; var nr = m.normals; var p = new float[v.Length * 3]; var paint = new float[v.Length * 3];
            for (int k = 0; k < v.Length; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = -v[k].z; var q = gamma ? c[k] : c[k].gamma; paint[k * 3] = q.r; paint[k * 3 + 1] = q.g; paint[k * 3 + 2] = q.b; } var wall = Masonry.Of(type, p, paint); if (wall == null) return null;
            var v2 = new List<Vector3>(); var n2 = new List<Vector3>(); var c2 = new List<Color>(); var old = m.triangles; var tri = new List<int>(v.Length); for (int t = 0; t + 2 < v.Length; t += 3) if (!wall.Gone.Contains(t / 3)) for (int k = 0; k < 3; k++) { tri.Add(tri.Count / 3 * 3 + old[t + k] - t); v2.Add(v[t + k]); n2.Add(nr[t + k]); c2.Add(c[t + k]); }
            for (int f = 0; f < wall.From.Count; f++) for (int k = 0; k < 3; k++) { int e = ((k == 0 ? 0 : 3 - k) + f * 3) * 3; v2.Add(LandView.ToWorld(wall.Pos[e], wall.Pos[e + 1], wall.Pos[e + 2])); n2.Add(LandView.ToWorld(wall.Nor[e], wall.Nor[e + 1], wall.Nor[e + 2])); tri.Add(tri.Count); c2.Add(c[wall.From[f] * 3]); }
            m.Clear(); m.vertices = v2.ToArray(); m.normals = n2.ToArray(); m.colors = c2.ToArray(); m.triangles = tri.ToArray(); return wall;
        }
        internal static Bushes Plant(Sheet m) { var coat = new Barks.Coat(); var b = Take(m, (type, p, c, rest, pos, nor, col, tri) => Crowns.Strip(type, p, c, rest, pos, nor, col, tri, coat)); if (b != null) b.Coat = coat; return b; }
        internal delegate bool Strips(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri);
        internal static Bushes Take(Sheet m, Strips strip)      // step U776: the same for Core/Fittings
        {
            var v = m.vertices; var nr = m.normals; var col = m.colors; if (m.triangles.Length != v.Length) return null; var p = new float[v.Length * 3]; var c = new float[v.Length * 3]; for (int k = 0; k < v.Length; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = -v[k].z; c[k * 3] = col[k].r; c[k * 3 + 1] = col[k].g; c[k * 3 + 2] = col[k].b; }
            var rest = new List<int>(); var b = new Bushes(); Leafage.Listen(); Planks.Listen(); string type = m.name.Substring(m.name.LastIndexOf(' ') + 1); if (!type.StartsWith("dec_") && !type.StartsWith("bare_")) Posts.Note(type, p, c); bool some = strip(type, p, c, rest, b.Pos, b.Nor, b.Col, b.Tri); b.Grain = Planks.Grain(b.Pos, type.StartsWith("dec_") || type.StartsWith("bare_") ? .5 : 1); b.Veins = Leafage.Refine(b.Pos, b.Nor, b.Col, b.Tri, b.Green); if (!some) return null; b.Sod = Sods.Cut(b.Pos, b.Tri); Edged(b, type); rest.Sort();      // step U1021: the leaves
            int n = rest.Count; var v2 = new Vector3[n]; var n2 = new Vector3[n]; var c2 = new Color[n]; var tri = new int[n]; for (int k = 0; k < n; k++) { v2[k] = v[rest[k]]; n2[k] = nr[rest[k]]; c2[k] = col[rest[k]]; tri[k] = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1; }
            m.Clear(); m.vertices = v2; m.normals = n2; m.colors = c2; m.triangles = tri; return b;
        }
        // step U1024: a model that is made of nothing else (Core/Ornaments): what moves on a decoration
        internal static Mesh Make(string type)
        {
            var b = new Bushes(); Leafage.Listen(); Planks.Listen(); bool some = Ornaments.Strip(type, new float[0], new float[0], new List<int>(), b.Pos, b.Nor, b.Col, b.Tri); b.Grain = Planks.Grain(b.Pos, .5); b.Veins = Leafage.Refine(b.Pos, b.Nor, b.Col, b.Tri, b.Green); if (!some) return null; Edged(b, type); var m = new Sheet { name = "Building " + type }; Leaf(m, b); return m.Build();
        }
        // step U777: the same for a building painted by hand, which keeps its corners and its place in the picture of the surfaces
        static void Restock(Sheet m, string type)
        {
            var v = m.vertices; var col = m.colors; var old = m.triangles; var p = new float[old.Length * 3]; var c = new float[old.Length * 3]; for (int k = 0; k < old.Length; k++) { int a = old[k]; p[k * 3] = v[a].x; p[k * 3 + 1] = v[a].y; p[k * 3 + 2] = -v[a].z; c[k * 3] = col[a].r; c[k * 3 + 1] = col[a].g; c[k * 3 + 2] = col[a].b; }
            var rest = new List<int>(); var b = new Bushes(); Leafage.Listen(); Hamlets.Listen(); Planks.Listen(); if (!Cottages.Is(type)) Posts.Note(type, p, c); bool some = Cottages.Is(type); if (some) Cottages.Make(type, p, c, rest, b.Pos, b.Nor, b.Col, b.Tri); else some = Fittings.Strip(type, p, c, rest, b.Pos, b.Nor, b.Col, b.Tri); var veins = Leafage.Refine(b.Pos, b.Nor, b.Col, b.Tri, b.Green); b.Grain = Planks.Grain(b.Pos, 1); if (!some) return; b.Veins = veins; Edged(b, type); rest.Sort(); var tri = new List<int>(rest.Count + b.Tri.Count); foreach (int k in rest) tri.Add(old[k]);
            var at = new List<Vector3>(v); var nr = new List<Vector3>(m.normals); var paint = new List<Color>(col); var uv = new List<Vector2>(m.uv); int first = at.Count; bool tea = type.StartsWith("bld_" + Teahouse.KIND, System.StringComparison.Ordinal);
            for (int k = 0; k < b.Pos.Count; k += 3) { at.Add(LandView.ToWorld(b.Pos[k], b.Pos[k + 1], b.Pos[k + 2])); nr.Add(LandView.ToWorld(b.Nor[k], b.Nor[k + 1], b.Nor[k + 2])); paint.Add(new Color((float)b.Col[k], (float)b.Col[k + 1], (float)b.Col[k + 2], Festivities.Lit(b.Col[k], b.Col[k + 1], b.Col[k + 2]) || HutWindows.Lit(b.Col[k], b.Col[k + 1], b.Col[k + 2]) || tea && Teahouse.Lit(b.Col[k], b.Col[k + 1], b.Col[k + 2]) ? 0 : 1)); uv.Add(Vector2.zero); }   // alpha 0: lit in the evening
            for (int t = 0; t + 2 < b.Tri.Count; t += 3) { tri.Add(first + b.Tri[t]); tri.Add(first + b.Tri[t + 2]); tri.Add(first + b.Tri[t + 1]); }
            foreach (var (corner, u, w) in Hamlets.Laid(b.Pos)) uv[first + corner] = new Vector2((float)u, (float)w);      // step U1064: straw
            List<Vector4> wood = null; if (b.Grain != null) { wood = new List<Vector4>(at.Count); for (int k = 0; k < at.Count; k++) wood.Add(Vector4.zero); for (int k = 0; k < b.Grain.At.Count; k++) wood[first + b.Grain.At[k]] = b.Grain.U[k] < 0 ? new Vector4(0, 0, 0, -1) : new Vector4((float)b.Grain.U[k], (float)b.Grain.V[k], 0, b.Grain.Pale[k] ? (float)Planks.VEIL : .6f); }      // step U1141
            float rise = (float)Festivities.Rise(type); if (rise > 0) { for (int k = 0; k < at.Count; k++) at[k] += new Vector3(0, rise, 0); b.Green.Lift(rise); }      // step U789
            m.Clear(); m.SetVertices(at); m.SetNormals(nr); m.SetColors(paint); m.SetUVs(uv); if (wood != null) m.SetOn(wood); m.SetTriangles(tri); m.Grow(b.Green);
        }
        // step U1039 (Core/Joinery): curtains in the windows of the island's own houses; an alpha of .6 lets some of the evening's light through them, .1 (the gleam) nearly all; glass itself has 0
        static void Veil(Sheet m)
        {
            var p = Soup(m, out var glass, out _); var lit = new List<float>(); for (int t = 0; t < glass.Length; t++) if (glass[t]) for (int q = 0; q < 9; q++) lit.Add(p[t * 9 + q]); if (lit.Count == 0) return; var b = new Bushes(); var s = new Sculpt(b.Pos, b.Nor, b.Col, b.Tri); int seed = 0; foreach (var pane in OwnHouse.Glass(lit.ToArray())) if (Joinery.Glazed(pane)) Joinery.Veil(s, pane, seed++); if (b.Tri.Count == 0) return;
            var v = new List<Vector3>(m.vertices); var nr = new List<Vector3>(m.normals); var col = new List<Color>(m.colors); var uv = new List<Vector2>(m.uv); if (uv.Count != v.Count) return; var tri = new List<int>(m.triangles); int first = v.Count; var on = new List<Vector4>(); m.GetOn(on);
            for (int k = 0; k < b.Pos.Count; k += 3) { v.Add(LandView.ToWorld(b.Pos[k], b.Pos[k + 1], b.Pos[k + 2])); nr.Add(LandView.ToWorld(b.Nor[k], b.Nor[k + 1], b.Nor[k + 2])); col.Add(new Color((float)b.Col[k], (float)b.Col[k + 1], (float)b.Col[k + 2], b.Col[k + 2] > b.Col[k] * 2 ? .1f : .6f)); uv.Add(Vector2.zero); }
            for (int t = 0; t + 2 < b.Tri.Count; t += 3) { tri.Add(first + b.Tri[t]); tri.Add(first + b.Tri[t + 2]); tri.Add(first + b.Tri[t + 1]); }
            m.Clear(); m.SetVertices(v); m.SetNormals(nr); m.SetColors(col); m.SetUVs(uv); Grown(m, on); m.SetTriangles(tri);
        }
        static void Grown(Sheet m, List<Vector4> on) { if (on.Count == 0) return; while (on.Count < m.vertexCount) on.Add(Vector4.zero); m.SetOn(on); }      // step U1141: what is new has no grain
        // step U880 (Core/Backs): windows on the walls that have none
        void Reglaze(Sheet m, string name)
        {
            var v = new List<Vector3>(m.vertices); var nr = new List<Vector3>(m.normals); var col = new List<Color>(m.colors); var uv = new List<Vector2>(m.uv); var tri = new List<int>(m.triangles); int n = tri.Count; if (uv.Count != v.Count) return; var p = Soup(m, out var glass, out var corner); var on = new List<Vector4>(); m.GetOn(on);
            string from = Backs.Lender(name); Backs.Window window; var fv = v; var fn = nr; var fc = col; var fu = uv; if (from == null) window = Backs.Of(p, glass); else { var its = lender; if (its == null) return; var q = Soup(its, out var g, out corner); window = Backs.Of(q, g); fv = new List<Vector3>(its.vertices); fn = new List<Vector3>(its.normals); fc = new List<Color>(its.colors); fu = new List<Vector2>(its.uv); }
            foreach (var w in Backs.Find(p, glass, window, from != null))
            {
                var at = new Dictionary<int, int>(); int first = tri.Count;
                foreach (int k in w.Corners)
                {
                    int c = corner[k]; if (!at.TryGetValue(c, out int here)) { at[c] = here = v.Count; Vector3 a = fv[c], b = fn[c]; var paint = fc[c]; var tile = fu[c]; var q = Backs.Set(w, a.x, a.y, -a.z); v.Add(LandView.ToWorld(q[0], q[1], q[2])); q = Backs.Set(w, b.x, b.y, -b.z, true); nr.Add(LandView.ToWorld(q[0], q[1], q[2])); col.Add(paint); uv.Add(tile); }
                    tri.Add(here);
                }
                for (int k = first; k < tri.Count; k += 3) (tri[k + 1], tri[k + 2]) = (tri[k + 2], tri[k + 1]);
            }
            if (tri.Count == n) return; m.Clear(); m.SetVertices(v); m.SetNormals(nr); m.SetColors(col); m.SetUVs(uv); Grown(m, on); m.SetTriangles(tri);
        }
        // the corners of a model in the page's space, z mirrored and each triangle turned back; which of its vertices each is; which triangles are glass
        static float[] Soup(Sheet m, out bool[] glass, out int[] corner)
        {
            var v = m.vertices; var c = m.colors; var t = m.triangles; var p = new float[t.Length * 3]; glass = new bool[t.Length / 3]; corner = new int[t.Length];
            for (int k = 0; k < t.Length; k++) { int a = corner[k] = t[k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1]; p[k * 3] = v[a].x; p[k * 3 + 1] = v[a].y; p[k * 3 + 2] = -v[a].z; if (k % 3 == 0) glass[k / 3] = c[a].a < .05f; }
            return p;
        }

        // step U775 (Core/Joinery): the planks, frames and sills of its doors and windows
        readonly Dictionary<Mesh, List<double[]>> panes = new Dictionary<Mesh, List<double[]>>();   // the windows as they are lit in the evening
        public List<double[]> Panes(Building b) => (Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m) || Model(MeshName(b.T, b.I, b.J), out m)) && panes.TryGetValue(m, out var lit) ? lit : null;
        static Bushes Fit(Sheet m, out List<double[]> panes)
        {
            panes = null; var v = m.vertices; var col = m.colors; if (m.triangles.Length != v.Length) return null; var p = new float[v.Length * 3]; var c = new float[v.Length * 3]; for (int k = 0; k < v.Length; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = -v[k].z; c[k * 3] = col[k].r; c[k * 3 + 1] = col[k].g; c[k * 3 + 2] = col[k].b; }
            var b = new Bushes(); string full = m.name.Substring(m.name.LastIndexOf(' ') + 1), type = full.StartsWith("bld_") ? full.Substring(4) : full;
            var lit = new List<double[]>(); foreach (var s in Joinery.Find(p, c, full)) if (!s.Door) lit.Add(Joinery.Glow(s)); if (type == "light") lit.AddRange(Fittings.LampPanes()); lit.AddRange(Fittings.Slits(type)); if (lit.Count > 0) panes = lit;
            Planks.Listen(); bool some = Joinery.Make(p, c, b.Pos, b.Nor, b.Col, b.Tri, full); b.Grain = Planks.Grain(b.Pos, 1); return some ? b : null;      // step U1145: their fibres
        }
        internal static void Leaf(Sheet m, Bushes b, System.Func<string, double, double, double, double> sway = null)
        {
            if (b == null) return; string type = m.name.Substring(m.name.LastIndexOf(' ') + 1); var v = new List<Vector3>(m.vertices); var nr = new List<Vector3>(m.normals); var col = new List<Color>(m.colors); var uv = v.Count == 0 ? new List<Vector2>() : new List<Vector2>(m.uv); var on = new List<Vector4>(); m.GetOn(on);   // a tree's crown may be nothing but leaves
            var tri = new List<int>(m.triangles); int first = v.Count;
            for (int k = 0; k < b.Pos.Count; k += 3) { v.Add(LandView.ToWorld(b.Pos[k], b.Pos[k + 1], b.Pos[k + 2])); nr.Add(LandView.ToWorld(b.Nor[k], b.Nor[k + 1], b.Nor[k + 2])); col.Add(new Color((float)b.Col[k], (float)b.Col[k + 1], (float)b.Col[k + 2], 0)); uv.Add(Vector2.zero); on.Add(new Vector4(0, 0, Cladding.NONE, 1 + (sway == null ? 0 : (float)sway(type, b.Pos[k], b.Pos[k + 1], b.Pos[k + 2])))); }
            void Wear(Barks.Coat coat, int stuff, int pale) { if (coat != null) for (int k = 0; k < coat.At.Count; k++) { int at = first + coat.At[k], what = coat.Pale[k] ? pale : stuff; var q = Cladding.STUFF[what]; uv[at] = new Vector2((float)coat.U[k], (float)coat.V[k]); on[at] = new Vector4(q.Col, q.Row, what, on[at].w); var paint = col[at]; paint.a = (float)q.Strength; col[at] = paint; } }
            Wear(b.Grain, Cladding.BOARDS, Cladding.BOARDS); if (b.Grain != null) for (int k = 0; k < b.Grain.At.Count; k++) if (b.Grain.U[k] < 0) { int at = first + b.Grain.At[k]; var paint = col[at]; paint.a = 0; col[at] = paint; uv[at] = Vector2.zero; on[at] = new Vector4(3, 2, Cladding.NONE, on[at].w); } else if (b.Grain.Pale[k]) { int at = first + b.Grain.At[k]; var paint = col[at]; paint.a = (float)Planks.VEIL; col[at] = paint; var tile = on[at]; tile.z = Cladding.NONE; on[at] = tile; }      // step U1141: under paint
            Wear(b.Coat, Cladding.BARK, Cladding.BIRCH); Wear(b.Veins, Cladding.LEAF, Cladding.LEAVES);   // steps U1023, U1007, U1021
            for (int t = 0; t + 2 < b.Tri.Count; t += 3) { tri.Add(first + b.Tri[t]); tri.Add(first + b.Tri[t + 2]); tri.Add(first + b.Tri[t + 1]); }      // the space is mirrored
            m.Clear(); m.SetVertices(v); m.SetNormals(nr); m.SetColors(col); m.SetUVs(uv); m.SetOn(on); m.SetTriangles(tri); m.Grow(b.Green); if (b.Sod != null) m.Turf(b.Sod);
        }

        // step U692: the boards, tiles, plaster and stone of Core/Cladding over a mesh of single triangles
        static bool clads;                             // bridges, stairs and piers too
        internal static void Clad(Sheet m, bool gamma, double fine = 1, bool roof = true, Masonry wall = null)
        {
            var v = m.vertices; var c = m.colors; var uv = new Vector2[v.Length]; var on = new List<Vector4>(v.Length); var p = new double[9]; var at = new double[6];
            int own = wall == null ? 0 : v.Length - wall.From.Count * 3; for (int t = 0; t + 2 < v.Length; t += 3)
            {
                if (wall != null && t >= own) { int f = (t - own) / 3; var q = Cladding.STUFF[wall.What[f]]; for (int k = 0; k < 3; k++) { int e = (k == 0 ? 0 : 3 - k) + f * 3; uv[t + k] = new Vector2((float)wall.Uv[e * 2], (float)wall.Uv[e * 2 + 1]); on.Add(new Vector4(q.Col, q.Row, wall.What[f], 1)); c[t + k].a = (float)q.Strength; } continue; }
                for (int k = 0; k < 3; k++) { p[k * 3] = v[t + k].x; p[k * 3 + 1] = v[t + k].y; p[k * 3 + 2] = -v[t + k].z; }
                var paint = gamma ? c[t] : c[t].gamma; int what = Cladding.Face(p, paint.r, paint.g, paint.b, at, fine); if (what == Cladding.TILES && !roof) what = Cladding.NONE; if (fine < 1) what = Cladding.Suits(m.name, what); var s = Cladding.STUFF[what];
                for (int k = 0; k < 3; k++) { uv[t + k] = new Vector2((float)at[k * 2], (float)at[k * 2 + 1]); on.Add(new Vector4(s.Col, s.Row, what, 1)); c[t + k].a = (float)s.Strength; }
            }
            m.uv = uv; m.SetOn(on); m.colors = c;
        }

        // step U797: the panes and lanterns of a finished model shine in the evening (Core/Quayside, Shaders/Cladding); they are added to all, in the place of the model
        public readonly List<Quayside.Light> PierLights = new List<Quayside.Light>();
        readonly Dictionary<Mesh, List<Quayside.Light>> lamps = new Dictionary<Mesh, List<Quayside.Light>>();
        List<Quayside.Light> office;
        public void Lanterns(List<Quayside.Light> into)                     // the pier's, and those of the buildings (step U798)
        {
            if (office != null && View.Folk.Bay != null && View.Folk.Bay.OfficePose(out double ox, out double oy, out double oz, out double oa)) { var at = Matrix4x4.TRS(LandView.ToWorld(ox, oy, oz), Quaternion.Euler(0, -(float)(oa * Mathf.Rad2Deg), 0), Vector3.one * .74f); foreach (var l in office) { var p = at.MultiplyPoint3x4(LandView.ToWorld(l.X, l.Y, l.Z)); var n = at.MultiplyVector(LandView.ToWorld(l.Nx, 0, l.Nz)) / .74f; into.Add(new Quayside.Light { Kind = l.Kind, X = p.x, Y = p.y, Z = -p.z, Nx = n.x, Nz = -n.z, Size = l.Size * .74 }); } }
            into.AddRange(PierLights); foreach (var lit in bridgeLights.Values) into.AddRange(lit); Smithlights(into); if (lamps.Count == 0) return; foreach (var b in View.Sites.List)
            {
                if (!b.Done || b.Ruin || !Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m) && !Model(MeshName(b.T, b.I, b.J), out m) || !lamps.TryGetValue(m, out var lit) || View.Lands.Hidden(View.Land.Idx(b.I, b.J))) continue;
                var at = Matrix4x4.TRS(Corner(b.I, b.J, View.Land.Heights[View.Land.Idx(b.I, b.J)]), Turn(b.T, b.I, b.J, b.Rot), Vector3.one); foreach (var l in lit) { var p = at.MultiplyPoint3x4(LandView.ToWorld(l.X, l.Y, l.Z)); into.Add(new Quayside.Light { Kind = l.Kind, X = p.x, Y = p.y, Z = -p.z, Size = l.Size }); }
            }
        }
        internal static void Kindle(Sheet m, bool gamma, List<Quayside.Light> all, int lamp = 0)      // lamp: a lantern of this colour and nothing else
        {
            var c = m.colors; var on = new List<Vector4>(); m.GetOn(on); if (on.Count != c.Length) return; var v = m.vertices; var tri = m.triangles; var at = new List<double>(tri.Length * 3); var kind = new List<int>(tri.Length / 3); var glass = new int[c.Length]; bool any = false;
            for (int k = 0; k < c.Length; k++) { var paint = gamma ? c[k] : c[k].gamma; if ((glass[k] = lamp == 0 ? Quayside.Glass(paint.r, paint.g, paint.b) : Quayside.Near(lamp, paint.r, paint.g, paint.b) ? Quayside.LANTERN : Quayside.NONE) != Quayside.NONE) any = true; } if (!any) return;
            for (int t = 0; t < tri.Length; t++) { var p = v[tri[t]]; at.Add(p.x); at.Add(p.y); at.Add(-p.z); if (t % 3 == 0) kind.Add(glass[tri[t]]); } var found = Quayside.Find(at, kind);
            for (int k = 0; k < c.Length; k++)
            {
                if (glass[k] == Quayside.NONE) continue; Quayside.Light best = null; double near = 1e9; foreach (var l in found) { double d = (l.X - v[k].x) * (l.X - v[k].x) + (l.Y - v[k].y) * (l.Y - v[k].y) + (l.Z + v[k].z) * (l.Z + v[k].z); if (l.Kind == glass[k] && d < near) { near = d; best = l; } }
                on[k] = new Vector4(on[k].x, on[k].y, 40, best == null || best.Kind == Quayside.LANTERN ? -1 : -1 - (float)Quayside.Turn(best.X, best.Y, best.Z)); if (glass[k] == Quayside.PANE) { var day = new Color((float)Quayside.BYDAY[0], (float)Quayside.BYDAY[1], (float)Quayside.BYDAY[2]); c[k] = gamma ? day.gamma : day; } c[k].a = 0;
            }
            m.colors = c; m.SetOn(on); all.AddRange(found);
        }

        // a non-indexed three.js mesh -> Unity, z mirrored, one normal per triangle (flatShading)
        internal static Mesh Flat(MeshData d, bool gamma) => Facets(d, gamma).Build();
        static Sheet Facets(MeshData d, bool gamma)
        {
            int n = d.n;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n - n % 3];
            for (int k = 0; k < n; k++)
            {
                v[k] = new Vector3(d.pos[k * 3], d.pos[k * 3 + 1], -d.pos[k * 3 + 2]);
                var c = d.col != null && d.col.Length == n * 3 ? new Color(d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2], 1) : Color.white;
                col[k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;
                var f = Vector3.Cross(v[t + 2] - v[t], v[t + 1] - v[t]).normalized;
                nr[t] = nr[t + 1] = nr[t + 2] = f;
            }
            if (BuildingView.Soft) BuildingView.Soften(v, nr, n - n % 3, Creases.ANGLE, BuildingView.ROOF);
            return new Sheet { name = "Site " + d.name, vertices = v, colors = col, normals = nr, triangles = tri };
        }

        readonly Dictionary<int,string> houseBiomes = new Dictionary<int,string>();
        string MeshName(string t, int i, int j, int lvl = 1, string style = null, int look = 0)
        {
            if (t == "house" && (string.IsNullOrEmpty(style) || style == "cottage") && View.Land.Inb(i,j) && (i >= 25 || j >= 30))
            {
                int c = View.Land.Idx(i,j);
                if (!houseBiomes.TryGetValue(c, out string prefix))
                {
                    string zone = LandSurface.BayRegion(i+1, j+1, View.Land.ArtRevision);
                    prefix = zone=="jungle" ? "palm_" : zone=="rock" ? "pass_" : zone=="snow" ? "snow_" : "";
                    houseBiomes[c] = prefix;
                }
                if (prefix.Length>0) return prefix=="palm_" ? (lvl>=2 ? "bld_palm_large" : "bld_palm_small") : prefix=="pass_" ? (lvl>=2 ? "bld_pass_large" : "bld_pass_small")
                    : lvl>=2 ? "bld_snow_large" : "bld_snow_small";
            }
            return Construction.MeshName(t, i, j, lvl, style, look);
        }

        // a house's mesh round its origin in the prototype's coordinates, three vertices a triangle, for the scenes that lean on its walls (step U651)
        readonly Dictionary<string, float[]> walls = new Dictionary<string, float[]>();
        public float[] Walls(Building b)
        {
            string n = MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look); if (walls.TryGetValue(n, out var w)) return w;
            if (!Model(n, out var m) || !m.isReadable) return null;
            return walls[n] = plain.TryGetValue(m, out var was) ? was.Walls : Corners(Sheet.Of(m));
        }
        // the corners of a mesh, three for each triangle
        internal static float[] Corners(Sheet m)
        {
            var v = m.vertices; var t = m.triangles; var w = new float[t.Length * 3];
            for (int k = 0; k < t.Length; k++) { var p = v[t[k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1]]; w[k * 3] = p.x; w[k * 3 + 1] = p.y; w[k * 3 + 2] = -p.z; }   // z mirrored, each triangle turned back
            return w;
        }
        // drawn with the island's own mesh, whose windows light up themselves (step U679); the hall is BuildingView's
        public bool Lamps(Building b) => b.T == "hall" ? art != null && art.Meshes.ContainsKey("hall")
            : (Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m) || Model(MeshName(b.T, b.I, b.J), out m)) && painted.Contains(m);
        // a house drawn with the island's own model, as the scenes need to know it (step U680); null: one of the page's houses
        readonly Dictionary<Mesh, OwnHouse> own = new Dictionary<Mesh, OwnHouse>();
        public OwnHouse Own(Building b)
        {
            if (b.T != "house" || !Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m) || !painted.Contains(m)) return null; if (own.TryGetValue(m, out var h)) return h;
            var w = Walls(b); if (w == null) return null; return own[m] = new OwnHouse(m.name, w, plain.TryGetValue(m, out var was) ? was.Glass : Panes(Sheet.Of(m)));
        }
        // three corners for each triangle of glass
        static float[] Panes(Sheet m)
        {
            var w = Corners(m); var c = m.colors; var t = m.triangles; var glass = new List<float>(); for (int k = 0; k < t.Length; k += 3) if (c[t[k]].a < .05f) for (int q = 0; q < 9; q++) glass.Add(w[k * 3 + q]); return glass.ToArray();
        }
        // drawn as the prototype draws a Terra Mir house, not as one of the houses of the hot, rocky or snowy land (step U649)
        public bool Plain(Building b) => MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look).StartsWith("bld_house");

        // the point over a building's roof, for the sign it carries (step U711); a building site is as high as it has grown, its scaffold at least
        const float SIGN = 1.5f;      // step U1089: how high the sign of a site hangs at least; over one that was only just laid out it lay on the ground and hid the half of it
        public bool Above(Building b, out Vector3 top)
        {
            top = default; string called = NameOf(b); if (called == null || !(begun ? Ready(called, out var m) : Model(called, out m))) return false;
            top = Corner(b.I, b.J, View.Land.Heights[View.Land.Idx(b.I, b.J)]); if (Construction.Stilt(b)) top.y = Mathf.Max(top.y, (float)LandShape.WATER);
            float high = m.bounds.max.y; if (!b.Done && clads && WorkOf(m, b.T).Site is Worksite w) high = (float)w.Top(w.At(b.Prog, Larger(b))); else if (!b.Done) high = Mathf.Max(high * (float)(.1 + .9 * System.Math.Min(1, b.Prog)), Mathf.Min(high, 1.1f)); if (!b.Done && clads) high = Mathf.Max(high, SIGN); top.y += high + .12f; return true;
        }

        // step U1088: half of its width and depth, for the dust that rolls out from under it (OvationView)
        public bool Reach(Building b, out float x, out float z)
        {
            x = z = 1; string called = NameOf(b); if (called == null || !Ready(called, out var m)) return false; x = Mathf.Clamp(m.bounds.extents.x, .5f, 3); z = Mathf.Clamp(m.bounds.extents.z, .5f, 3); return true;
        }

        // step U969: the crowns of the trees that belong to a building, for ViewLine
        public void Into(ViewLine sight)
        {
            foreach (var b in View.Sites.List) { if (!b.Done || !Model(MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look), out var m)) continue; var at = Corner(b.I, b.J, View.Land.Heights[View.Land.Idx(b.I, b.J)]); sight.Crowns(m.name.Substring(m.name.LastIndexOf(' ') + 1), at.x, at.y, -at.z); }
        }

        // how high it stands over the ground of its corner cell (step U875: a camera beside it)
        public double Tall(Building b) => Above(b, out var top) ? top.y - .12 - View.Land.CurY[View.Land.Idx(b.I, b.J)] : 1.5;

        // bldWorld(i, j, h)
        static Vector3 Corner(int i, int j, double level)
        {
            double x = i + 1, z = j + 1;
            return LandView.ToWorld(x + TerraMath.Wdx(x, z), level * LandShape.STEP, z + TerraMath.Wdz(x, z));   // levelY(h)
        }

        // a building of a new game that is drawn by BuildingView: the hall and the ruins
        bool Elsewhere(Building b, int q) => q < View.StartBuildings && (b.Ruin || !Construction.Kinds.TryGetValue(b.T, out var kind) || kind.Restore == null);

        void Update()
        {
            if (!begun) Begin(); pictures?.Update();   // step U482
            var sites = View.Sites; var land = View.Land;
            float dt = Mathf.Min(Time.deltaTime, .05f);
            Building mill = null;
            for (int q = 1; q < sites.List.Count; q++)
            {
                var b = sites.List[q];
                if (Elsewhere(b, q)) continue;
                if (b.T == "mill" && b.Done) mill = b;
                if (b.T == "pier" && b.Done && View.Folk.Bay != null && View.Folk.Bay.ProjectDone) continue;   // the office stands there
                if (haven && b.T == "pier" && b.Done && b.Pop < 0 && dock != null) continue;          // step U784: the whole pier is made for its place (Core/Haven)
                string called = NameOf(b); if (called == null) continue; var at = Stand(b, out var way);   // addBuildingMesh: a stilt house stands on the water at least, turned to the shore (step U101)
                if (!Ready(called, out var mesh, b.Done ? SnowOn(b) : null)) { if (Below(b) is string low && Ready(low, out mesh)) Draws.One(Snowed(b, Coat(b, mesh)), Matrix4x4.TRS(at, way, Vector3.one), painted.Contains(mesh) ? art.Surface : mat, 0, null, 0, null, ShadowCastingMode.On, true); continue; }      // step U1082: as it was until the larger one is made
                if (!b.Done && Raise(b, mesh, Matrix4x4.TRS(at, way, Vector3.one))) continue;      // step U914
                Vector3 scale;
                if (!b.Done) scale = new Vector3(1, (float)(.1 + .9 * System.Math.Min(1, b.Prog)), 1);
                else if (b.Pop >= 0)
                {
                    // pops: t goes .55 -> 1 at 2.6 per second, scale 1 + 2.2e^3 + 1.2e^2 with e = t - 1
                    b.Pop = System.Math.Min(1, b.Pop + dt * 2.6);
                    double e = b.Pop - 1, s = 1 + 2.2 * e * e * e + 1.2 * e * e;
                    scale = Vector3.one * (float)System.Math.Max(.01, s);
                    if (b.Pop >= 1) b.Pop = -1;
                }
                else scale = Vector3.one;
                Draws.One(b.Done ? Look(b, Snowed(b, Coat(b, mesh))) : Coat(b, mesh), Matrix4x4.TRS(at, way, scale), Skin(b, painted.Contains(mesh)), 0, null, 0, null, ShadowCastingMode.On, true);
                if (!b.Done)
                {
                    var sc = Construction.Big(b.T) ? new Vector3(2.1f, 1.4f, 2.6f) : Vector3.one;
                    Draws.One(Model("scaffold"), Matrix4x4.TRS(at, Quaternion.identity, sc), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
            }

            Smithed(); Tidy(); if (open.Count > 0 || roomy) Cuts(dt);      // steps U1227 and U1187

            // placeBlades(): the sails of the working mill, 1.12 up and .62 to the front, turning (rotation.z = time × 1.1)
            if (mill != null && blades != null)
            {
                var at = Corner(mill.I, mill.J, land.Heights[land.Idx(mill.I, mill.J)]) + new Vector3(0, 1.12f, -.62f);
                Draws.One(blades, Matrix4x4.TRS(at, Quaternion.Euler(0, 0, Time.time * 1.1f * Mathf.Rad2Deg), Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            }

            // updateWindmill: the windmill's cap turned to the wind and its sails spinning (step U89)
            var wm = View.Windmill != null ? View.Windmill.Update(dt) : null;
            if (wm != null && Ready("wm_cap", out var capM) && Ready("wm_sails", out var sailM))
            {
                var wv = View.Windmill; var o = Evening.Origin(land, wm.I, wm.J);
                wv.Cap(o, out double cx, out double cy, out double cz);
                wv.Hub(o, out double hx, out double hy, out double hz);
                var yaw = Quaternion.AngleAxis(-(float)(wv.Yaw * Mathf.Rad2Deg), Vector3.up);   // rotation.y
                Draws.One(Snowed(wm, capM), Matrix4x4.TRS(LandView.ToWorld(cx, cy, cz), yaw, Vector3.one), Capped(wm), 0, null, 0, null, ShadowCastingMode.On, true);
                Draws.One(sailM, Matrix4x4.TRS(LandView.ToWorld(hx, hy, hz), yaw * Quaternion.AngleAxis((float)(wv.Spin * Mathf.Rad2Deg), Vector3.forward), Vector3.one), Capped(wm), 0, null, 0, null, ShadowCastingMode.On, true);
            }

            // updateSchool: the birch's crown beside the finished school, summer green (baked into sch_crown), and the bell on
            // its post, which swings when the lessons and the breaks begin (steps U90 and U648)
            var sb = sites.List.Find(x => x.T == "school" && x.Done && !x.Ruin);
            if (sb != null && !View.Lands.Hidden(land.Idx(sb.I, sb.J)) && Ready("sch_crown", out var crownM) && Ready("sch_bell", out var bellM))
            {
                var so = Evening.Origin(land, sb.I, sb.J); float stands = Standing(sb);      // (they are not before the lens when one looks into the class)
                if (stands > .02f) Draws.One(crownM, Matrix4x4.TRS(LandView.ToWorld(so[0] + 1.62, so[1] + 1.0 * stands, so[2] + .45), Quaternion.identity, Vector3.one * stands), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (stands > .02f) Draws.One(bellM, Matrix4x4.TRS(LandView.ToWorld(so[0] + .66, so[1] + .955, so[2] + .55), Quaternion.AngleAxis(-(float)(View.School != null ? View.School.Swing : 0) * Mathf.Rad2Deg, Vector3.right), Vector3.one * stands), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
            }

            UpdateDock(dt);
            if (dock != null && !(haven && View.Sites.List.Exists(b => b.T == "pier" && b.Done && b.Pop >= 0 && !dockKey.EndsWith("o")))) Draws.One(dock, dockAt, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            UpdateStilts(dt);
            if (stiltAcc != null) Draws.One(stiltAcc, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            DrawBridges();
            DrawStairs();
            if (View.Folk.Bay != null && View.Folk.Bay.OfficePose(out double ox, out double oy, out double oz, out double oa) && Ready("bld_office", out var officeM))
                Draws.One(officeM, Matrix4x4.TRS(LandView.ToWorld(ox, oy, oz), Quaternion.Euler(0, -(float)(oa * Mathf.Rad2Deg), 0), Vector3.one * .74f), mat, 0, null, 0, null, ShadowCastingMode.On, true);

            // setHouse: the outline stands at the highest of its four cells, at least 1.6 levels up
            DrawRoom(); if (Chosen != null) { Mark(Chosen); if (Chosen.Done && !Chosen.Ruin) Ready(Higher(Chosen)); } if (clads && View.Groundwork != null) foreach (var p in View.Groundwork.Orders) Plot(p);
            if (GhostKind != null && Ready(meshes.ContainsKey(GhostName()) ? GhostName() : MeshName(GhostKind, GhostI, GhostJ), out var gm))
            {
                int i = GhostI, j = GhostJ;
                double h = System.Math.Max(System.Math.Max(land.Heights[land.Idx(i, j)], land.Heights[land.Idx(i + 1, j)]),
                                           System.Math.Max(land.Heights[land.Idx(i, j + 1)], land.Heights[land.Idx(i + 1, j + 1)]));
                h = System.Math.Max(h, 1.6);
                var c = Lin(GhostOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                var gq = Turn(GhostKind, i, j);
                if (Construction.Designs.TryGetValue(GhostKind, out var gd) && gd.Style == "stilt")   // ghostHouse.rotation.y = stiltShore117({i, j}).angle (step U101)
                {
                    int gk = j * land.W + i;
                    if (gk != ghostStiltAt) { ghostStiltAt = gk; ghostStiltRot = View.Sites.StiltRot(i, j, View.Sites.Reach()); }
                    gq = Quaternion.Euler(0, -(float)(ghostStiltRot * Mathf.Rad2Deg), 0);
                }
                if (clads) Trial(gm, Corner(i, j, h), gq, GhostOk, Construction.Big(GhostKind) ? 2 : 1);
                else Draws.One(gm, Matrix4x4.TRS(Corner(i, j, h), gq, Vector3.one), ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // Step U703. The page's outline is the building in one see-through colour: on the bright meadow a pale spot in which nothing can be made out,
        // and that is the first thing a new player is asked to look at. Here the building itself hovers over its place, as a decoration does that is
        // being moved, in a frame of the outline's colour; where it cannot stand it is red all over. half: half the side of the place in cells.
        // step U712: the building whose panel is open stands in a light frame, a little wider than its place
        public Building Chosen; Material chosenMat;
        void Mark(Building b)
        {
            if (ghostMat == null || b.Ruin && View.Lands.Hidden(View.Land.Idx(b.I, b.J))) return; int half = Construction.Big(b.T) ? 2 : 1; if (frames[half] == null) { frames[half] = Frame(half, .13f, .3f); floors[half] = Frame(half - .13f, half, .2f); }
            if (chosenMat == null) chosenMat = new Material(ghostMat); var c = Lin(0xfff3c4); c.a = .78f + .16f * Mathf.Sin(Time.time * 3.4f); chosenMat.SetVector(ColorId, c); var at = Corner(b.I, b.J, View.Land.Heights[View.Land.Idx(b.I, b.J)]);
            if (Construction.Stilt(b)) at.y = Mathf.Max(at.y, (float)LandShape.WATER); Draws.One(frames[half], Matrix4x4.TRS(at + new Vector3(0, .08f, 0), Quaternion.identity, new Vector3(1.06f, 1, 1.06f)), chosenMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // step U885: a place the residents are making ready: its frame lies there until the building is begun
        Material plotMat, plotFloor;
        void Plot(Groundwork.Plan p)
        {
            var land = View.Land; int half = Construction.Big(p.Kind) ? 2 : 1, h = 2; foreach (int c in View.Sites.Cells(p.Kind, p.I, p.J)) h = System.Math.Max(h, land.Heights[c]);
            if (plotMat == null) { plotMat = new Material(ghostMat); plotFloor = new Material(ghostMat); }
            Lay(Corner(p.I, p.J, h), half, plotMat, plotFloor, 0xffe08a, .2f); Through(frames[half], Matrix4x4.TRS(Corner(p.I, p.J, h) + new Vector3(0, .07f, 0), Quaternion.identity, Vector3.one), true, true);
        }
        // the frame of a place and the light within it
        void Lay(Vector3 at, int half, Material edge, Material ground, int colour, float light)
        {
            if (frames[half] == null) { frames[half] = Frame(half, .13f, .3f); floors[half] = Frame(half - .13f, half, .2f); }
            var c = Lin(colour); c.a = .75f + .2f * (.5f + .5f * Mathf.Sin(Time.time * 3.4f)); edge.SetVector(ColorId, c); c.a = light; ground.SetVector(ColorId, c);
            Draws.One(frames[half], Matrix4x4.TRS(at + new Vector3(0, .07f, 0), Quaternion.identity, Vector3.one), edge, 0, null, 0, null, ShadowCastingMode.Off, false);
            Draws.One(floors[half], Matrix4x4.TRS(at + new Vector3(0, .055f, 0), Quaternion.identity, Vector3.one), ground, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        Camera eye; readonly Mesh[] frames = new Mesh[3], floors = new Mesh[3]; Material frameMat, floorMat;
        void Trial(Mesh m, Vector3 at, Quaternion turn, bool ok, int half)
        {
            if (frameMat == null) { frameMat = new Material(ghostMat); floorMat = new Material(ghostMat); }
            float beat = .5f + .5f * Mathf.Sin(Time.time * 3.4f); Lay(at, half, frameMat, floorMat, ok ? 0xd8ff9a : 0xff5a3c, ok ? .2f : .34f);
            Through(frames[half], Matrix4x4.TRS(at + new Vector3(0, .07f, 0), Quaternion.identity, Vector3.one), ok, true);
            var who = GhostOf ?? Chosen; var coat = who != null ? Coat(who, m) : m; m = painted.Contains(m) ? coat : Entire(m, coat); var stand = Matrix4x4.TRS(at + new Vector3(0, .16f + .05f * beat, 0), turn, Vector3.one); Fit(m, stand, ok); Through(m, stand, ok);
        }

        // the thing in its own colours, with a breath of green or a coat of red
        void Fit(Mesh m, Matrix4x4 at, bool ok)
        {
            Draws.One(m, at, painted.Contains(m) ? art.Surface : mat, 0, null, 0, null, ShadowCastingMode.On, true);
            var c = Lin(ok ? 0xd8ff9a : 0xff3a24); c.a = ok ? .12f : .5f; ghostMat.SetVector(ColorId, c);
            if (eye == null) eye = Camera.main; var near = eye != null ? -eye.transform.forward * .03f : new Vector3(0, .03f, 0);   // a little nearer to the eye than the thing itself
            Draws.One(m, Matrix4x4.Translate(near) * at, ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // step U835: the player looks at the island from one side, and a place behind trees or houses was not to be made out: what stands behind something shows through it
        static readonly int WashId = Shader.PropertyToID("_Wash"), FloorId = Shader.PropertyToID("_Floor"); readonly Material[] hiddenMats = new Material[3]; bool hiddenSought;   // clad, painted, the frame
        void Through(Mesh m, Matrix4x4 at, bool ok, bool frame = false)
        {
            if (!hiddenSought)
            {
                hiddenSought = true; var s = Shader.Find("TerraMir/Hidden"); if (s == null) return; for (int k = 0; k < 3; k++) hiddenMats[k] = new Material(s);
                hiddenMats[0].mainTexture = HeadlandArt.Woven; hiddenMats[0].SetFloat("_Clad", 1); if (art != null && art.Surface != null) hiddenMats[1].mainTexture = art.Surface.mainTexture; hiddenMats[2].renderQueue = 3001;
            }
            var mine = hiddenMats[frame ? 2 : painted.Contains(m) ? 1 : 0]; if (mine == null) return;
            var c = Lin(ok ? 0xd8ff9a : 0xff3a24); c.a = frame ? .6f : .8f; mine.SetVector(ColorId, c); mine.SetFloat(WashId, frame ? 1 : ok ? .07f : .5f); mine.SetFloat(FloorId, at.m13 - .12f);
            Draws.One(m, at, mine, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // a flat square with round corners facing up: a band so wide along its edge, or all of it when the band is as wide as the half
        static Mesh Frame(float half, float wide, float round)
        {
            const int N = 6; int n = 4 * (N + 1); var v = new Vector3[2 * n]; var t = new int[6 * n];
            for (int k = 0; k < n; k++)
            {
                int q = k / (N + 1); float a = (q + k % (N + 1) / (float)N) * Mathf.PI / 2, cs = Mathf.Cos(a), sn = Mathf.Sin(a), sx = q == 0 || q == 3 ? 1 : -1, sz = q < 2 ? 1 : -1;
                float mid = half - round, inner = Mathf.Max(0, round - wide), keep = Mathf.Min(mid, half - wide);   // the inner edge: round too while the band is narrower than the corner
                v[2 * k] = new Vector3(sx * keep + cs * inner * (inner > 0 ? 1 : 0), 0, sz * keep + sn * inner * (inner > 0 ? 1 : 0)); v[2 * k + 1] = new Vector3(sx * mid + cs * round, 0, sz * mid + sn * round);
                int o = 2 * k, p = 2 * ((k + 1) % n);
                t[6 * k] = o; t[6 * k + 1] = p; t[6 * k + 2] = o + 1; t[6 * k + 3] = o + 1; t[6 * k + 4] = p; t[6 * k + 5] = p + 1;
            }
            var m = new Mesh { name = "Place", vertices = v, triangles = t }; m.RecalculateBounds(); return m;
        }

        // refreshStiltAccess117(): the finished stilt houses' piles and boardwalks, built again when a stilt house is finished
        // or the drawn ground around one changes (step U101)
        void UpdateStilts(float dt)
        {
            if ((stiltCheck -= dt) > 0) return;
            stiltCheck = .5f;
            var land = View.Land;
            var sb = new System.Text.StringBuilder();
            foreach (var b in View.Sites.List)
            {
                if (!Construction.Stilt(b) || !b.Done) continue;
                double hsum = 0;
                for (int y = b.J - 2; y <= b.J + 3; y++)
                    for (int x = b.I - 2; x <= b.I + 3; x++)
                        if (land.Inb(x, y)) { int c = land.Idx(x, y); hsum = hsum * 1.0001 + land.CurY[c] + 3 * land.Bld[c] + 7 * land.Obj[c]; }
                sb.Append(b.I).Append(',').Append(b.J).Append(':').Append(hsum.ToString("R")).Append(';');
            }
            string key = sb.ToString();
            if (key == stiltKey) return;
            stiltKey = key;
            if (stiltAcc != null) { Destroy(stiltAcc); stiltAcc = null; }
            if (key.Length == 0) return;
            Bushes shaped = haven && clads ? Shaping() : null; var d = DockMesh.StiltAccess(land, View.Sites, Into(shaped));
            if (d.Tris == 0 && shaped == null) return; var m = Tri(d.Pos, d.Col, "Stilt access", gamma); if (shaped != null) Leaf(m, Shaped(shaped)); stiltAcc = m.Build();      // step U1080
        }

        // refreshHarbor117(): the dock of the finished pier, built again when the pier or the drawn ground around it changes
        // step U1078: what Core/Pierwork shapes: listened to for its boards and leaves
        static Bushes Shaping() { Leafage.Listen(); Planks.Listen(); return new Bushes(); }
        static Sculpt Into(Bushes b) => b == null ? null : new Sculpt(b.Pos, b.Nor, b.Col, b.Tri);
        static Bushes Shaped(Bushes b) { b.Grain = Planks.Grain(b.Pos, 1); b.Veins = Leafage.Refine(b.Pos, b.Nor, b.Col, b.Tri, b.Green); return b; }
        void UpdateDock(float dt)
        {
            if ((dockCheck -= dt) > 0) return;
            dockCheck = .5f;
            var land = View.Land;
            Building pier = null;
            foreach (var b in View.Sites.List) if (b.T == "pier" && b.Done) { pier = b; break; }
            string key = "";
            if (pier != null)
            {
                double hsum = 0;
                for (int y = pier.J - 4; y <= pier.J + 6; y++)
                    for (int x = pier.I - 4; x <= pier.I + 6; x++)
                        if (land.Inb(x, y)) { int c = land.Idx(x, y); hsum = hsum * 1.0001 + land.CurY[c] + 3 * land.Bld[c]; }
                key = pier.I + "," + pier.J + ":" + hsum.ToString("R") + (haven && View.Folk.Bay != null && View.Folk.Bay.ProjectDone ? "o" : "");
            }
            if (key == dockKey) return;
            dockKey = key;
            if (dock != null) { Destroy(dock); dock = null; } PierLights.Clear();
            if (pier == null) return;
            Bushes shaped = haven && clads ? Shaping() : null; var d = haven ? DockMesh.Haven(land, View.Sites, pier.I, pier.J, key.EndsWith("o"), Into(shaped)) : DockMesh.Build(land, View.Sites, pier.I, pier.J);
            if (d != null && (d.Tris > 0 || shaped != null)) { var m = Tri(d.Pos, d.Col, "Pier dock", gamma); if (shaped != null) Leaf(m, Shaped(shaped)); Kindle(m, gamma, PierLights); dock = m.Build(); }      // step U1078
            if (dock != null) { if (haven) foreach (var l in PierLights) { double c = System.Math.Cos(d.Turn), s = System.Math.Sin(d.Turn), x = l.X, z = l.Z; l.X = d.Stands.X + x * c + z * s; l.Y += d.Stands.Y; l.Z = d.Stands.Z - x * s + z * c; } }
            if (haven && d != null) dockAt = Matrix4x4.TRS(LandView.ToWorld(d.Stands.X, d.Stands.Y, d.Stands.Z), Quaternion.Euler(0, -(float)(d.Turn * Mathf.Rad2Deg), 0), Vector3.one);
        }

        // the bridges (addBridgeMesh), and the one being drawn in the outline's colour (ghostBridge)
        void DrawBridges()
        {
            var land = View.Land;
            if (land.BridgeVersion != bridgeVer)
            {
                bridgeVer = land.BridgeVersion;
                if (clads) Hew(footbridges, land.Bridges, b => b.Ai + "," + b.Aj + "," + b.Di + "," + b.Dj + "," + b.N + "," + b.Ha + "," + b.Hb, (b, m) => Footbridges.Model(b, m.Pos, m.Nor, m.Col, m.Tri)); else {
                if (bridgeMesh != null) { Destroy(bridgeMesh); bridgeMesh = null; }
                if (land.Bridges.Count > 0) bridgeMesh = TriMesh(BridgeMesh.Build(land.Bridges), "Bridges"); }
            }
            foreach (var m in footbridges.Values) Draws.One(m, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (bridgeMesh != null) Draws.One(bridgeMesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);

            var g = GhostBridge;
            string key = g == null ? "" : g.Ai + "," + g.Aj + "," + g.Di + "," + g.Dj + "," + g.N + "," + g.Ha + "," + g.Hb;
            if (key != ghostBridgeKey)
            {
                ghostBridgeKey = key;
                if (ghostBridgeMesh != null) { Destroy(ghostBridgeMesh); ghostBridgeMesh = null; }
                if (g != null) ghostBridgeMesh = TriMesh(BridgeMesh.Build(new[] { g }), "Bridge outline");
            }
            if (ghostBridgeMesh != null)
            {
                var c = Lin(GhostBridgeOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                if (clads) Fit(ghostBridgeMesh, Matrix4x4.TRS(new Vector3(0, .05f, 0), Quaternion.identity, Vector3.one), GhostBridgeOk);   // step U703
                else Draws.One(ghostBridgeMesh, Matrix4x4.identity, ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // step U1056: each bridge and each stair as a model of its own (Core/Footbridges); only what is new is made when one is added
        readonly Dictionary<string, Mesh> footbridges = new Dictionary<string, Mesh>(), stoneSteps = new Dictionary<string, Mesh>(); readonly Dictionary<Mesh, List<Quayside.Light>> bridgeLights = new Dictionary<Mesh, List<Quayside.Light>>();
        void Hew<T>(Dictionary<string, Mesh> had, List<T> all, System.Func<T, string> key, System.Action<T, Bushes> build)
        {
            var now = new HashSet<string>(); foreach (var one in all)
            {
                string k = key(one); now.Add(k); if (!had.TryGetValue(k, out var m)) { var b = new Bushes(); Leafage.Listen(); Planks.Listen(); build(one, b); b.Grain = Planks.Grain(b.Pos, 1); b.Veins = Leafage.Refine(b.Pos, b.Nor, b.Col, b.Tri, b.Green); var made = new Sheet { name = "Building way" }; Leaf(made, b); var lit = new List<Quayside.Light>(); Kindle(made, gamma, lit, Herds.GLOWS); m = had[k] = made.Build(); if (lit.Count > 0) bridgeLights[m] = lit; }
            }
            foreach (var k in new List<string>(had.Keys)) if (!now.Contains(k)) { bridgeLights.Remove(had[k]); Destroy(had[k]); had.Remove(k); }
        }

        Mesh TriMesh(BridgeMesh b, string name) => b.Tris > 0 ? TriMesh(b.Pos, b.Col, name, gamma) : null;

        // the stairs (addStairMesh), and the one being drawn in the outline's colour (stairGeo in ghostBridge)
        void DrawStairs()
        {
            var land = View.Land;
            if (land.StairVersion != stairVer)
            {
                stairVer = land.StairVersion;
                if (clads) Hew(stoneSteps, land.Stairs, s => s.A + "," + s.B + "," + land.Heights[s.A] + "," + land.Heights[s.B], (s, m) => Footbridges.Steps(land, s.A, s.B, m.Pos, m.Nor, m.Col, m.Tri)); else {
                if (stairMesh != null) { Destroy(stairMesh); stairMesh = null; }
                var sm = StairMesh.Build(land, land.Stairs);
                if (sm.Tris > 0) stairMesh = TriMesh(sm.Pos, sm.Col, "Stairs", gamma); }
            }
            foreach (var m in stoneSteps.Values) Draws.One(m, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (stairMesh != null) Draws.One(stairMesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true);

            if (GhostStairLo != ghostStairLo || GhostStairHi != ghostStairHi)
            {
                ghostStairLo = GhostStairLo; ghostStairHi = GhostStairHi;
                if (ghostStairMesh != null) { Destroy(ghostStairMesh); ghostStairMesh = null; }
                if (ghostStairLo >= 0)
                {
                    var gs = new StairMesh(); gs.Add(land, ghostStairLo, ghostStairHi);
                    ghostStairMesh = TriMesh(gs.Pos, gs.Col, "Stair outline", gamma);
                }
            }
            if (ghostStairMesh != null)
            {
                var c = Lin(GhostStairOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                if (clads) Fit(ghostStairMesh, Matrix4x4.TRS(new Vector3(0, .05f, 0), Quaternion.identity, Vector3.one), GhostStairOk);
                else Draws.One(ghostStairMesh, Matrix4x4.identity, ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // triangles in prototype coordinates -> Unity, as Flat() does: z mirrored, the winding turned, one normal per triangle
        static Mesh TriMesh(List<V3> pos, List<int> colors, string name, bool gamma) => Tri(pos, colors, name, gamma).Build();
        static Sheet Tri(List<V3> pos, List<int> colors, string name, bool gamma)
        {
            int n = pos.Count, tris = colors.Count;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n];
            for (int k = 0; k < n; k++) { var p = pos[k]; v[k] = LandView.ToWorld(p.X, p.Y, p.Z); }
            for (int t = 0; t < tris; t++)
            {
                int a = 3 * t;
                tri[a] = a; tri[a + 1] = a + 2; tri[a + 2] = a + 1;
                var f = Vector3.Cross(v[a + 2] - v[a], v[a + 1] - v[a]).normalized;
                nr[a] = nr[a + 1] = nr[a + 2] = f;
                var c = Lin(colors[t]);
                col[a] = col[a + 1] = col[a + 2] = gamma ? c.gamma : c;
            }
            var m = new Sheet { name = name, vertices = v, colors = col, normals = nr, triangles = tri };
            if (clads) Clad(m, gamma);
            return m;
        }

        // ---------- step U482: a small picture of each building for the build menu (Runtime/Pictures) ----------
        Pictures pictures; Material previewMat, previewPaint, previewPlain;
        public Texture Preview(string kind) => Album.Get(kind == "hall" ? "@hall" : Next(kind));
        // step U898: the house that will be built, in its own colours: in the menu and under the finger
        readonly Dictionary<string, (int look, string key)> nexts = new Dictionary<string, (int, string)>();
        string Next(string kind)
        {
            int look = View.Sites.NextLook(kind); if (look == 0) return kind; if (nexts.TryGetValue(kind, out var had) && had.look == look) return had.key;
            string name = Built(kind, 0, 0, look), key = meshes.ContainsKey(name) ? "@" + name : kind; nexts[kind] = (look, key); return key;
        }
        string Built(string kind, int i, int j, int look) => Construction.Designs.TryGetValue(kind, out var d) ? MeshName("house", i, j, d.Level, d.Style, look) : MeshName(kind, i, j, 1, null, look);
        string GhostName()
        {
            var b = GhostOf; if (b != null) return MeshName(b.T, GhostI, GhostJ, b.Lvl, b.Style, b.T == "house" ? 1 + Construction.LookOf(b) : 0);
            int look = View.Sites.NextLook(GhostKind); return look == 0 ? MeshName(GhostKind, GhostI, GhostJ) : Built(GhostKind, GhostI, GhostJ, look);
        }
        public Texture Wonder(int id) => Album.Get("@wonder" + id);      // step U793: a monument of the voyages
        public Texture Place(int id, bool restored) => Album.Get("@place" + id + (restored ? "+" : ""));      // step U841: an old place of the archipelago
        // step U712: this very building, with its own style, level and land; the hall is BuildingView's
        public Texture Portrait(Building b)
        {
            string name = b.T == "hall" ? "@hall" : b.T == "pier" && b.Done && View.Folk.Bay != null && View.Folk.Bay.ProjectDone ? "@bld_office" : MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look); if (name != portraitOf) { portraitOf = name; portraitKey = name[0] == '@' ? name : "@" + name; }
            bool drawn = name[0] == '@' || meshes.ContainsKey(name); return Album.Get(!drawn ? b.T : Paintwork.Painted(b) ? portraitKey + CoatKey(b) : portraitKey);
        }
        string portraitOf, portraitKey;
        Pictures Album => pictures ??= new Pictures(Picture, 330, side: 192) { Ready = Drawable };
        // the model a picture shows
        string Shown(string kind)
        {
            if (haven && (kind == "pier" || kind == "@bld_pier")) return "pic_pier"; if (kind[0] == '@') return kind.Substring(1); string n = MeshName(kind, 0, 0, 1, null); return meshes.ContainsKey(n) ? n : MeshName(kind, 0, 0);
        }
        // step U1082: false: what it shows is still being made
        bool Drawable(string kind)
        {
            if (kind.StartsWith("@wonder") || kind.StartsWith("@place")) return true; int cut = kind.IndexOf('#'); string n = Shown(cut > 0 ? kind.Substring(0, cut) : kind); bool There(string name) => !meshes.ContainsKey(name) || Ready(name);
            return There(n) && (n != "bld_windmill" || There("wm_cap") && There("wm_sails")) && (n != "bld_school" || There("sch_crown") && There("sch_bell"));
        }
        (Mesh, Material) Picture(string kind)
        {
            int wall = 0, roof = 0; if (kind.IndexOf('#') is int cut && cut > 0) { var c = kind.Substring(cut + 1).Split('.'); wall = int.Parse(c[0]); roof = int.Parse(c[1]); kind = kind.Substring(0, cut); }      // step U856: painted
            if (kind.StartsWith("@wonder")) { if (previewPlain == null) previewPlain = Pictures.Paint(null, false); return (art != null ? art.Whole(kind[7] - '0') : null, previewPlain); }
            if (kind.StartsWith("@place")) { if (previewPlain == null) previewPlain = Pictures.Paint(null, false); return (art != null ? art.Sight(kind[6] - '0', kind.EndsWith("+")) : null, previewPlain); }
            if (!Model(Shown(kind), out var mesh) && (kind[0] != '@' || art == null || !art.Meshes.TryGetValue(kind.Substring(1), out mesh))) return (null, null);
            var surface = art != null && art.Surface != null ? art.Surface.mainTexture : null;
            if (previewMat == null) { previewMat = Pictures.Paint(clads ? HeadlandArt.Woven : null, true); previewPaint = Pictures.Paint(surface, false); }
            if (painted.Contains(mesh) || kind == "@hall") return (Coat(mesh, wall, roof), previewPaint); return (Entire(mesh, Coat(mesh, wall, roof)), previewMat);
        }
        // step U834: with what turns or swings on it in the valley and is drawn apart: the windmill's cap and sails, the old mill's sails, the school's birch and bell
        readonly Dictionary<Mesh, Mesh> entire = new Dictionary<Mesh, Mesh>();
        Mesh Entire(Mesh mesh, Mesh coat)      // coat: the same painted (step U856), or itself
        {
            if (entire.TryGetValue(coat, out var done)) return done; var L = new List<(Mesh, Matrix4x4)> { (coat, Matrix4x4.identity) };
            bool Is(string name) => meshes.TryGetValue(name, out var m) && m == mesh; void Put(Mesh part, double x, double y, double z, Quaternion turn) { if (part != null) L.Add((part, Matrix4x4.TRS(LandView.ToWorld(x, y, z), turn, Vector3.one))); } Mesh Part(string name) => Model(name, out var m) ? m : null;
            if (Is("bld_windmill"))
            {
                const double YAW = .2; var yaw = Quaternion.AngleAxis(-(float)YAW * Mathf.Rad2Deg, Vector3.up); double x = Windmill.CAP_X, y = Windmill.CAP_Y, z = Windmill.CAP_Z;
                Put(Part("wm_cap"), x, y, z, yaw); Put(Part("wm_sails"), x + System.Math.Sin(YAW) * Windmill.SAIL_OUT, y + Windmill.SAIL_UP, z + System.Math.Cos(YAW) * Windmill.SAIL_OUT, yaw * Quaternion.AngleAxis(20, Vector3.forward));
            }
            else if (Is("bld_mill")) Put(blades, 0, 1.12, .62, Quaternion.AngleAxis(20, Vector3.forward));
            else if (Is("bld_school")) { Put(Part("sch_crown"), 1.62, 1, .45, Quaternion.identity); Put(Part("sch_bell"), .66, .955, .55, Quaternion.identity); }
            else if (Is("bld_shipyard")) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape("own_sy_show", p, n, c, t); Put(BuildingView.Made("own_sy_show", p, n, c, t, QualitySettings.activeColorSpace == ColorSpace.Gamma), 0, 0, 0, Quaternion.identity); }      // step U1260
            return entire[coat] = L.Count > 1 ? DecorView.Join(L) : coat;
        }

        void OnDestroy()
        {
            if (dock != null) Destroy(dock);
            pictures?.Destroy(); Strip(); Unsmith();
            foreach (var e in entire) if (e.Value != null && e.Value != e.Key) Destroy(e.Value);
            if (previewMat != null) Destroy(previewMat);
            if (previewPaint != null) Destroy(previewPaint);
            if (previewPlain != null) Destroy(previewPlain);
            if (bridgeMesh != null) Destroy(bridgeMesh);
            if (ghostBridgeMesh != null) Destroy(ghostBridgeMesh);
            if (stairMesh != null) Destroy(stairMesh);
            if (ghostStairMesh != null) Destroy(ghostStairMesh);
        }

        // m.rotation.y = pierLayout(b).angle for the pier, b.rot (yardRot, the side with the most water) for the shipyard;
        // three.js turns the other way round once z is mirrored
        Quaternion Turn(string t, int i, int j, double rot = double.NaN)
        {
            double a;
            if (t == "pier") View.Sites.PierBerth(i, j, out a);
            else if (t == "shipyard" || t == "boats") a = double.IsNaN(rot) ? View.Sites.YardRot(i, j) : rot;   // the boat station too (step U98)
            else return Quaternion.identity;
            return Quaternion.Euler(0, -(float)(a * Mathf.Rad2Deg), 0);
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
    }
}
