// Draws the buildings of a new game (step U6): the hall and the old ruins, with the prototype's own meshes,
// and the harbour from Glory's Terra-Mir file (step U7: quays, fishing huts, boats where they rest at start).
// They are flat shaded like matFlat: every triangle gets its own face normal. A ruin on one of the lands 1..8
// stays hidden until that land opens, as in the prototype (the other ruins are simply under the clouds).
// The fishers' boat of the harbour (harbour7, with its fish crates harbour8) sails the strait (step U20): it is drawn
// from its own geometry and placed every frame where updateBayBoat() puts it, bobbing; the mended boardwalk
// (harbour6, fixBoards) and the crates show in the phases the prototype shows them. The two fishers (harbour4, 5)
// walk up and down the cape's boardwalk (step U21). A ruin that is being restored or stands restored (step U26) is
// no longer drawn here: SiteView draws the restored place where it stood.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BuildingView : MonoBehaviour
    {
        public LandView View;
        readonly List<(BuildingMesh b, GameObject go, int site)> shown = new List<(BuildingMesh, GameObject, int)>();   // site: its number in Sites.List, -1 for the harbour
        public readonly List<BuildingMesh> Buildings = new List<BuildingMesh>();   // the hall and the ruins, without the harbour
        GameObject boat, crates, boards; float boatScale = 1;
        readonly GameObject[] fishers = new GameObject[2]; readonly float[] fisherScale = { 1, 1 };

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            if (shader == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth not found"); enabled = false; return; }
            var mat = new Material(shader);
            var art = View.GetComponent<HeadlandArt>();
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            var clad = View.Land.ArtRevision >= 455 && art != null && art.Surface != null ? Shader.Find("TerraMir/Cladding") : null;   // step U692
            if (clad != null) mat = new Material(clad) { mainTexture = HeadlandArt.Woven };
            var all = new List<BuildingMesh>();
            foreach (var file in new[] { "buildings448", "harbour" })
            {
                var bytes = Resources.Load<TextAsset>("TerraMir/" + file);
                if (bytes == null) { Debug.LogError("TerraMir: Resources/TerraMir/" + file + ".bytes is missing"); continue; }
                all.AddRange(BuildingMesh.Read(bytes.bytes));
            }
            foreach (var b in all) if (b.I >= 0) Buildings.Add(b);
            int site = 0;
            foreach (var b in all)
            {
                var go = new GameObject("Building " + b.Type);
                go.transform.SetParent(transform, false);
                // the export's names and sizes of the boat (neighborBoat), its crates and the mended boardwalk
                bool boatPart = (b.Type == "harbour7" && b.N == 972) || (b.Type == "harbour8" && b.N == 72);
                int fisher = b.N == 348 ? (b.Type == "harbour4" ? 0 : b.Type == "harbour5" ? 1 : -1) : -1;
                go.AddComponent<MeshFilter>().sharedMesh = boatPart || fisher >= 0 ? LocalMesh(b, gamma) : ToMesh(b, gamma, ROOF);
                if (clad != null) { var own = go.GetComponent<MeshFilter>().sharedMesh; SiteView.Straighten(own); var bushes = SiteView.Plant(own); SiteView.Clad(own, gamma); Round(own); SiteView.Leaf(own, bushes); if (b.Type.StartsWith("harbour")) { var lit = new List<Quayside.Light>(); SiteView.Kindle(own, gamma, lit); if (lit.Count > 0) lights.Add((go, lit)); } }
                if (fisher >= 0) { fishers[fisher] = go; fisherScale[fisher] = Mathf.Sqrt(b.Matrix[0] * b.Matrix[0] + b.Matrix[1] * b.Matrix[1] + b.Matrix[2] * b.Matrix[2]); }
                if (boatPart && b.Type == "harbour7") { boat = go; boatScale = Mathf.Sqrt(b.Matrix[0] * b.Matrix[0] + b.Matrix[1] * b.Matrix[1] + b.Matrix[2] * b.Matrix[2]); }
                if (boatPart && b.Type == "harbour8") crates = go;
                if (b.Type == "harbour6" && b.N == 2124) boards = go;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
                string landmark = b.Type == "hall" ? "hall" :
                    b.Ruin && b.I==13 && b.J==8 && b.Type=="mill" ? "ruinMill" :
                    b.Ruin && b.I==14 && b.J==17 && b.Type=="light" ? "ruinLight" : null;
                if (landmark != null && art != null && art.Meshes.TryGetValue(landmark, out Mesh model))
                {
                    var filter = go.GetComponent<MeshFilter>();
                    Destroy(filter.sharedMesh);
                    filter.sharedMesh = model;
                    go.transform.position = LandView.ToWorld(b.Matrix[12], b.Matrix[13], b.Matrix[14]);
                    mr.sharedMaterial = art.Surface;
                }
                shown.Add((b, go, b.I >= 0 ? site++ : -1));
            }
            UpdateVisible();
        }

        // step U696: soft light on what is round (Core/Creases); LandView turns it on for the U455 island
        public static bool Soft;
        internal const double ROOF = .9;               // a longer face of a building is the slope of a roof or a wall: it keeps its own light
        internal static void Soften(Vector3[] v, Vector3[] nr, int n, double angle, double most = double.MaxValue)
        {
            var p = new float[n * 3]; var q = new float[n * 3];
            for (int k = 0; k < n; k++) { p[k * 3] = v[k].x; p[k * 3 + 1] = v[k].y; p[k * 3 + 2] = v[k].z; q[k * 3] = nr[k].x; q[k * 3 + 1] = nr[k].y; q[k * 3 + 2] = nr[k].z; }
            Creases.Soften(p, q, angle, most); for (int k = 0; k < n; k++) nr[k] = new Vector3(q[k * 3], q[k * 3 + 1], q[k * 3 + 2]);
        }

        // steps U727 and U728: the boxes of a model get round edges and its balls more faces (Core/Curves). Living: the models read now are animals, whose edges are rounder
        internal static bool Living;
        static readonly List<float> loose = new List<float>(), joined = new List<float>(); static readonly List<int> ends = new List<int>(); static float[] unskinned;
        static void Round(double share, double skin, ref Vector3[] v, ref Vector3[] nr, ref Color[] col, ref int[] tri)
        {
            loose.Clear(); foreach (int k in tri) { Three(v[k]); Three(nr[k]); Three(new Vector3(col[k].r, col[k].g, col[k].b)); }
            unskinned = skin > 0 && SkinWork.Beside ? loose.ToArray() : null; joined.Clear(); ends.Clear(); Curves.Shape(loose, 9, share, -1, joined, ends, -1, unskinned != null ? 0 : skin); int n = joined.Count / 9; v = new Vector3[n]; nr = new Vector3[n]; col = new Color[n]; tri = ends.ToArray(); SkinWork.Fill(joined, n, v, nr, col);
        }
        static void Three(Vector3 p) { loose.Add(p.x); loose.Add(p.y); loose.Add(p.z); }

        // the same for a finished model with boards, thatch and stone on it (SiteView.Clad, which wants single triangles and so comes first)
        internal static void Round(Mesh m)
        {
            const int S = 16; var v = m.vertices; var nr = m.normals; var col = m.colors; var uv = m.uv; var on = new List<Vector4>(); m.GetUVs(1, on); if (v.Length == 0 || uv.Length != v.Length || on.Count != v.Length) return;
            loose.Clear(); foreach (int k in m.triangles) { Three(v[k]); Three(nr[k]); Three(new Vector3(col[k].r, col[k].g, col[k].b)); loose.Add(col[k].a); loose.Add(uv[k].x); loose.Add(uv[k].y); loose.Add(on[k].x); loose.Add(on[k].y); loose.Add(on[k].z); loose.Add(on[k].w); }
            joined.Clear(); ends.Clear(); Curves.Shape(loose, S, Rounding.MADE, 9, joined, ends, 14); int n = joined.Count / S; v = new Vector3[n]; nr = new Vector3[n]; col = new Color[n]; uv = new Vector2[n]; on.Clear();
            for (int k = 0, a = 0; k < n; k++, a += S) { v[k] = new Vector3(joined[a], joined[a + 1], joined[a + 2]); nr[k] = new Vector3(joined[a + 3], joined[a + 4], joined[a + 5]); col[k] = new Color(joined[a + 6], joined[a + 7], joined[a + 8], joined[a + 9]); uv[k] = new Vector2(joined[a + 10], joined[a + 11]); on.Add(new Vector4(joined[a + 12], joined[a + 13], joined[a + 14], joined[a + 15])); }
            m.Clear(); if (n > 65535) m.indexFormat = IndexFormat.UInt32; m.vertices = v; m.normals = nr; m.colors = col; m.uv = uv; m.SetUVs(1, on); m.triangles = ends.ToArray(); m.RecalculateBounds();
        }

        // world positions baked in, z mirrored, triangle order turned round, one normal per triangle (soft over what is round where Soft is on)
        // step U733 (Core/Plumage): the boards of a bird's wing as a wing; null when they are not spread
        internal static BuildingMesh Part(BuildingMesh b, List<int> corners, string type)
        {
            var q = new BuildingMesh { Type = type, I = b.I, J = b.J, Ruin = b.Ruin, VisibleAtStart = b.VisibleAtStart, Matrix = b.Matrix, Pos = new float[corners.Count * 3], Col = new float[corners.Count * 3] };
            for (int k = 0; k < corners.Count; k++) for (int x = 0; x < 3; x++) { q.Pos[k * 3 + x] = b.Pos[corners[k] * 3 + x]; q.Col[k * 3 + x] = b.Col[corners[k] * 3 + x]; } return q;
        }
        static Mesh Whole(BuildingMesh b, bool gamma)   // a bird drawn with its wings on
        {
            var wings = new List<int>(); var body = new List<int>(); Plumage.Boards(b.Pos, wings, body); if (wings.Count == 0 || body.Count == 0) return null; var w = Wing(Part(b, wings, b.Type), gamma); if (w == null) return null;
            return Join(ToMesh(Part(b, body, b.Type + "_body"), gamma), w, b.Type);
        }
        static Mesh Join(Mesh m, Mesh w, string type)
        {
            var v = new List<Vector3>(m.vertices); var nr = new List<Vector3>(m.normals); var col = new List<Color>(m.colors); var tri = new List<int>(m.triangles); int n = v.Count; v.AddRange(w.vertices); nr.AddRange(w.normals); col.AddRange(w.colors); foreach (int k in w.triangles) tri.Add(n + k);
            m.Clear(); m.name = "Building " + type; m.SetVertices(v); m.SetNormals(nr); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds(); SkinWork.Also(m, w); Gaits.Mark(m); Object.Destroy(w); return m;
        }
        static Mesh Bladed(BuildingMesh b, bool gamma)  // step U734 (Core/Blades): tails and fins
        {
            var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); if (!(Herds.Is(b.Type) ? Herds.Shape(b.Type, pos, nor, col, tri) : Leaflets.Is(b.Type) ? Leaflets.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Crowns.Is(b.Type) ? Crowns.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Dugouts.Is(b.Type) ? Dugouts.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Heaps.Is(b.Type) ? Heaps.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Antlers.Is(b.Type) ? Antlers.Shape(b.Type, p, b.Col, pos, nor, col, tri) : Outcrops.Is(b.Type) ? Outcrops.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Fittings.Is(b.Type) ? Fittings.Strip(b.Type, p, b.Col, rest, pos, nor, col, tri) : Ornaments.Is(b.Type) ? Ornaments.Strip(b.Type, p, b.Col, rest, pos, nor, col, tri) : Trinkets.Is(b.Type) ? Trinkets.Strip(b.Type, p, b.Col, rest, pos, nor, col, tri) : Blades.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri))) return null;   // U751: crowns, burrows, antlers
            var w = Made(b.Type, pos, nor, col, tri, gamma); return rest.Count == 0 ? w : Join(ToMesh(Part(b, rest, b.Type + "."), gamma), w, b.Type);
        }
        internal static Mesh Bloom(string type, bool gamma)      // steps U740, U746, U759, U782 (Core/Blooms, Corals, Fungi, Skiffs): dandelions, corals, mushrooms, boats
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); return Blooms.Shape(type, pos, nor, col, tri) || Corals.Shape(type, pos, nor, col, tri) || Fungi.Shape(type, pos, nor, col, tri) || Skiffs.Shape(type, pos, nor, col, tri) ? Made(type, pos, nor, col, tri, gamma) : null;
        }
        static Mesh Wing(BuildingMesh b, bool gamma)
        {
            var spots = new List<int>(); if (Plumage.Is(b.Type) && Plumage.Spots(b.Pos, spots) is List<int> boards) { var w = Wing(Part(b, boards, b.Type), gamma); return w == null ? null : Join(ToMesh(Part(b, spots, b.Type + "."), gamma), w, b.Type); }   // step U764: small balls on a wing stay on it
            var p = new List<double>(b.N * 3); var c = new List<double>(b.N * 3); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); for (int q = 0; q < 3; q++) c.Add(b.Col[k * 3 + q]); }
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); return (Flutter.Is(b.Type) ? Flutter.Shape(b.Type, p, c, pos, nor, col, tri) : Plumage.Shape(p, c, pos, nor, col, tri)) ? Made(b.Type, pos, nor, col, tri, gamma) : null;
        }
        // step U745: both wings of a butterfly, white with grey veins, as large as this triangle on either side
        public static Mesh Fly(double length, double before, double behind, bool gamma)
        {
            var p = new[] { 0, 0, 0, length, 0, before, length, 0, -behind, 0, 0, 0, -length, 0, before, -length, 0, -behind }; var c = new double[p.Length]; System.Array.Fill(c, 1); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>();
            Flutter.Shape("rs_bfl_wings", p, c, pos, nor, col, tri); return Made("rs_bfl_wings", pos, nor, col, tri, gamma);
        }
        // step U749 (Core/Vessels): the voyages' ship and the merchant's
        internal static Mesh Vessel(string type, bool gamma) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); return Soft && Vessels.Shape(type, pos, nor, col, tri) ? Made(type, pos, nor, col, tri, gamma) : null; }
        internal static Mesh Made(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri, bool gamma)
        {
            int n = pos.Count / 3; var v = new Vector3[n]; var nr = new Vector3[n]; var cs = new Color[n]; for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); nr[k] = LandView.ToWorld(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); var q = new Color((float)col[k * 3], (float)col[k * 3 + 1], (float)col[k * 3 + 2], 1); cs[k] = gamma ? q.gamma : q; }
            for (int t = 0; t + 2 < tri.Count; t += 3) (tri[t + 1], tri[t + 2]) = (tri[t + 2], tri[t + 1]);   // the space is mirrored
            var m = new Mesh { name = "Building " + type }; m.vertices = v; m.normals = nr; m.colors = cs; m.triangles = tri.ToArray(); m.RecalculateBounds(); return m;
        }

        // step U766 (Core/Fowl): a hen with eyes, wings and a tail of feathers on her body
        static bool dressing;
        static Mesh Dressed(BuildingMesh b, bool gamma)
        {
            var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); bool coat = Coats.Is(b.Type); if (!coat && !Fowl.Fits(b.Type, p)) { dressing = true; try { return ToMesh(b, gamma); } finally { dressing = false; } }
            if (coat) { var tint = new float[b.Col.Length]; Coats.Dress(b.Type, p, b.Col, tint, rest, pos, nor, col, tri); b = new BuildingMesh { Type = b.Type, I = b.I, J = b.J, Ruin = b.Ruin, VisibleAtStart = b.VisibleAtStart, Matrix = b.Matrix, Pos = b.Pos, Col = tint }; } else Fowl.Dress(b.Type, p, rest, pos, nor, col, tri);   // step U768: Coats, the pattern of its fur
            dressing = true; try { return Join(ToMesh(Part(b, rest, b.Type), gamma), Made(b.Type, pos, nor, col, tri, gamma), b.Type); } finally { dressing = false; }
        }

        public static Mesh ToMesh(BuildingMesh b, bool gamma, double most = double.MaxValue)
        {
            if (Soft && Living && most == double.MaxValue && !dressing && !Herds.Is(b.Type) && (Fowl.Is(b.Type) || Coats.Is(b.Type))) return Dressed(b, gamma);
            int n = b.N;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n - n % 3];
            for (int k = 0; k < n; k++)
            {
                b.World(k, out double x, out double y, out double z);
                v[k] = LandView.ToWorld(x, y, z);
                var c = new Color(b.Col[k * 3], b.Col[k * 3 + 1], b.Col[k * 3 + 2], 1);
                col[k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;
                Vector3 f = Vector3.Cross(v[t + 2] - v[t], v[t + 1] - v[t]);
                f = f.sqrMagnitude > 0 ? f.normalized : Vector3.up;
                nr[t] = nr[t + 1] = nr[t + 2] = f;
            }
            bool decor = b.Type.StartsWith("dec") || b.Type.StartsWith("bare_");
            if (Soft && Living && most == double.MaxValue && (Herds.Is(b.Type) || Leaflets.Is(b.Type) ? Bladed(b, gamma) : Plumage.Is(b.Type) ? Wing(b, gamma) : Plumage.Whole(b.Type) ? Whole(b, gamma) : Blades.Is(b.Type) || Crowns.Is(b.Type) || Dugouts.Is(b.Type) || Heaps.Is(b.Type) || Antlers.Is(b.Type) || Outcrops.Is(b.Type) || Fittings.Is(b.Type) || Ornaments.Is(b.Type) || Trinkets.Is(b.Type) ? Bladed(b, gamma) : Blooms.Is(b.Type) || Corals.Is(b.Type) || Fungi.Is(b.Type) || Skiffs.Is(b.Type) ? Bloom(b.Type, gamma) : Flutter.Is(b.Type) ? Wing(b, gamma) : null) is Mesh wing) { Gaits.Learn(wing, b); return wing; }   // steps U733, U734, U740, U745, U746 and U764
            if (Soft) Soften(v, nr, n - n % 3, decor ? Creases.ANGLE : Creases.LIVE, most);
            unskinned = null; if (Soft && most == double.MaxValue && !decor) Round(Rounding.Share(b.Type, Living), Living ? Skins.Of(b.Type) : 0, ref v, ref nr, ref col, ref tri);   // a decoration gets its boards first (DecorView)
            var m = new Mesh { name = "Building " + b.Type };
            if (v.Length > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.normals = nr; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            if (unskinned != null) { SkinWork.Add(m, unskinned, Rounding.Share(b.Type, Living), Skins.Of(b.Type)); unskinned = null; } if (Soft && Living && most == double.MaxValue) Gaits.Learn(m, b); return m;   // step U800
        }

        // the geometry in its own coordinates (the boat moves, a restored place grows): z mirrored, as ToMesh does with world positions
        public static Mesh LocalMesh(BuildingMesh b, bool gamma)
        {
            int n = b.N;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tri = new int[n - n % 3];
            for (int k = 0; k < n; k++)
            {
                v[k] = new Vector3(b.Pos[k * 3], b.Pos[k * 3 + 1], -b.Pos[k * 3 + 2]);
                var c = new Color(b.Col[k * 3], b.Col[k * 3 + 1], b.Col[k * 3 + 2], 1);
                col[k] = gamma ? c.gamma : c;
            }
            for (int t = 0; t + 2 < n; t += 3)
            {
                tri[t] = t; tri[t + 1] = t + 2; tri[t + 2] = t + 1;
                Vector3 f = Vector3.Cross(v[t + 2] - v[t], v[t + 1] - v[t]);
                f = f.sqrMagnitude > 0 ? f.normalized : Vector3.up;
                nr[t] = nr[t + 1] = nr[t + 2] = f;
            }
            if (Soft) Soften(v, nr, n - n % 3, Creases.ANGLE, ROOF);
            var m = new Mesh { name = "Boat " + b.Type };
            m.vertices = v; m.normals = nr; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        // step U797: the panes and lanterns of the harbour's houses and quay that are seen now
        readonly List<(GameObject go, List<Quayside.Light> lit)> lights = new List<(GameObject, List<Quayside.Light>)>();
        public void Lights(List<Quayside.Light> into) { foreach (var (go, lit) in lights) if (go.activeSelf) into.AddRange(lit); }

        void UpdateVisible()
        {
            var bay = View.Folk != null ? View.Folk.Bay : null;
            var list = View.Sites != null ? View.Sites.List : null;
            foreach (var (b, go, site) in shown)
            {
                bool on = go == boards && bay != null ? bay.BoardsShown : go == crates && bay != null ? bay.CratesShown : go == boat || BuildingMesh.Shown(View.Land, View.Lands, b);
                if (on && b.Ruin && list != null && site >= 0 && site < list.Count && !list[site].Ruin) on = false;   // restored: SiteView draws it
                if (go.activeSelf != on) go.SetActive(on);
            }
        }

        // updateBayBoat(): the boat at its place, bobbing (y WATER + .04 + sin(2t)·.025) and rolling (sin(1.3t)·.028)
        void PlaceBoat()
        {
            var bay = View.Folk != null ? View.Folk.Bay : null;
            if (boat == null || bay == null) return;
            bay.Pose(out double x, out double z, out double angle);
            float t = Time.time;
            var pos = LandView.ToWorld(x + TerraMath.Wdx(x, z), LandShape.WATER + .04 + Mathf.Sin(t * 2) * .025, z + TerraMath.Wdz(x, z));
            var rot = Quaternion.Euler(0, -(float)(angle * Mathf.Rad2Deg), Mathf.Sin(t * 1.3f) * .028f * Mathf.Rad2Deg);
            for (int k = 0; k < 2; k++)
            {
                var go = k == 0 ? boat : crates; if (go == null) continue;
                go.transform.SetPositionAndRotation(pos, rot);
                go.transform.localScale = Vector3.one * boatScale;
            }
        }

        // updateBayBoat(): the fishers walk along the cape's boardwalk, sway a little, and turn round at its ends
        void PlaceFishers()
        {
            float t = Time.time;
            for (int i = 0; i < 2; i++)
            {
                if (fishers[i] == null) continue;
                Bay.FisherPose(i, t, out double x, out double y, out double z, out double ry, out double rz);
                fishers[i].transform.SetPositionAndRotation(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(ry * Mathf.Rad2Deg), (float)(rz * Mathf.Rad2Deg)));
                fishers[i].transform.localScale = Vector3.one * fisherScale[i];
            }
        }

        void Update() { SkinWork.Take(); UpdateVisible(); PlaceBoat(); PlaceFishers(); }
    }
}
