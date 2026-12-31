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
        // step U1082: a ruin, a house or a piece of the quay while its boards, stones and leaves are being made beside the game (Hands). What is seen at the start is asked for at once and is there in the first
        // picture, a ruin on a land that is not open yet when it is first seen (step U1059), one in a frame
        sealed class Making { public BuildingMesh B; public bool Local, Snowy; public Sheet S; public List<Quayside.Light> Lit = new List<Quayside.Light>(); public Hands.Job Job; }
        readonly Dictionary<GameObject, Making> making = new Dictionary<GameObject, Making>(); readonly Dictionary<GameObject, List<Quayside.Light>> lights = new Dictionary<GameObject, List<Quayside.Light>>(); bool begun, gamma;
        GameObject boat, crates, boards, skipper; float boatScale = 1;
        readonly GameObject[] fishers = new GameObject[2]; readonly float[] fisherScale = { 1, 1 };

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            if (shader == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth not found"); enabled = false; return; }
            var mat = new Material(shader);
            var art = View.GetComponent<HeadlandArt>();
            gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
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
                string landmark = b.Type == "hall" ? "hall" :
                    b.Ruin && b.I==13 && b.J==8 && b.Type=="mill" ? "ruinMill" :
                    b.Ruin && b.I==14 && b.J==17 && b.Type=="light" ? "ruinLight" : null;
                if (clad != null && Tumbledown.Has(b)) landmark = null;      // step U1057
                Mesh model = null; if (landmark != null && art != null) art.Meshes.TryGetValue(landmark, out model);
                bool local = boatPart || fisher >= 0, made = clad != null && fisher < 0 && model == null; go.AddComponent<MeshFilter>().sharedMesh = model != null ? model : made ? new Mesh { name = (local ? "Boat " : "Building ") + b.Type } : local ? LocalMesh(b, gamma) : ToMesh(b, gamma, ROOF);
                if (made) making[go] = new Making { B = b, Local = local, Snowy = Tumbledown.Has(b) && Snowcaps.Lies(View.Land, b.I, b.J) };
                if (fisher >= 0 && clad != null) Dressed(go, fisher, mat);
                if (fisher >= 0) { fishers[fisher] = go; fisherScale[fisher] = Mathf.Sqrt(b.Matrix[0] * b.Matrix[0] + b.Matrix[1] * b.Matrix[1] + b.Matrix[2] * b.Matrix[2]); }
                if (boatPart && b.Type == "harbour7") { boat = go; boatScale = Mathf.Sqrt(b.Matrix[0] * b.Matrix[0] + b.Matrix[1] * b.Matrix[1] + b.Matrix[2] * b.Matrix[2]); }
                if (boatPart && b.Type == "harbour8") crates = go;
                if (boatPart && b.Type == "harbour7" && clad != null) skipper = Aboard(go, mat);      // step U1079
                if (b.Type == "harbour6" && b.N == 2124) boards = go;
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
                if (model != null) { go.transform.position = LandView.ToWorld(b.Matrix[12], b.Matrix[13], b.Matrix[14]); mr.sharedMaterial = art.Surface; }
                if (making.TryGetValue(go, out var k) && Seen(b, go)) Ask(k);
                shown.Add((b, go, b.I >= 0 ? site++ : -1));
            }
            if (clad == null) UpdateVisible();
        }

        void Ask(Making k) { if (k.Job == null) k.Job = Hands.Begin(k.B.Type, () => Shape(k)); }
        // on any thread
        void Shape(Making k)
        {
            var b = k.B; var m = k.S = k.Local ? Local(b, gamma) : Sheet.Of(Drafted(b, gamma, ROOF)); SiteView.Straighten(m);
            var house = Skiffs.Fishes(b.Type, b.N) ? SiteView.Take(m, (type, p, c, rest, pos, nor, col, tri) => Skiffs.Fishing(b.Type, pos, nor, col, tri)) : Fishhouses.Which(b.Type) >= 0 ? SiteView.Take(m, (type, p, c, rest, pos, nor, col, tri) => Fishhouses.Strip(b, rest, pos, nor, col, tri)) : Quayboards.Has(b.Type, b.N) ? SiteView.Take(m, (type, p, c, rest, pos, nor, col, tri) => Quayboards.Strip(b, rest, pos, nor, col, tri)) : Tumbledown.Has(b) ? SiteView.Take(m, (type, p, c, rest, pos, nor, col, tri) => Tumbledown.Strip(b, rest, pos, nor, col, tri)) : null;
            var bushes = SiteView.Plant(m); SiteView.Clad(m, gamma); Round(m); SiteView.Leaf(m, bushes); SiteView.Leaf(m, house); if (k.Snowy) k.S = SiteView.Whitened(m, .04, true, null, (float)b.Matrix[13]) ?? m; if (b.Type.StartsWith("harbour")) SiteView.Kindle(m, gamma, k.Lit);
        }
        // on the main thread. False: it is still being made
        bool Land(GameObject go, bool wait)
        {
            if (!making.TryGetValue(go, out var k)) return true; Ask(k); if (!wait && !k.Job.Done) return false; making.Remove(go); if (!Hands.Need(k.Job)) return true;
            var m = go.GetComponent<MeshFilter>().sharedMesh; k.S.Into(m); Slim.Later(m); Foliate(go, m); if (k.Lit.Count > 0) lights[go] = k.Lit; return true;
        }

        // step U1111: the twigs of its trees are drawn by an object of their own that comes and goes with it
        static void Foliate(GameObject go, Mesh m)
        {
            void Add(string name, Mesh of, Material with, ShadowCastingMode cast) { if (of == null || with == null) return; var its = new GameObject(name); its.transform.SetParent(go.transform, false); its.AddComponent<MeshFilter>().sharedMesh = of; var mr = its.AddComponent<MeshRenderer>(); mr.sharedMaterial = with; mr.shadowCastingMode = cast; mr.receiveShadows = true; }
            Add("Twigs", Draws.Green(m), Draws.Twigs, ShadowCastingMode.On); Add("Lawn", Draws.Lawn(m), Draws.Turf, ShadowCastingMode.Off);      // step U1112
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
        // Step U863: models are made by several threads at once (Forge), and what is made of the numbers alone is a Draft; each thread has its own lists and its own Living
        [System.ThreadStatic] internal static bool Living;
        [System.ThreadStatic] static bool dressing;
        [System.ThreadStatic] static Bench bench;
        sealed class Bench
        {
            public readonly List<float> Loose = new List<float>(), Joined = new List<float>(); public readonly List<int> Ends = new List<int>();
            readonly List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); readonly List<int> tri = new List<int>();
            public void Clear(out List<double> p, out List<double> n, out List<double> c, out List<int> t) { pos.Clear(); nor.Clear(); col.Clear(); tri.Clear(); p = pos; n = nor; c = col; t = tri; }      // only until the next Cast
        }
        static void Round(double share, double skin, ref Vector3[] v, ref Vector3[] nr, ref Color[] col, ref int[] tri)
        {
            var of = bench ??= new Bench(); var loose = of.Loose; var joined = of.Joined; var ends = of.Ends; loose.Clear(); foreach (int k in tri) { Three(loose, v[k]); Three(loose, nr[k]); Three(loose, new Vector3(col[k].r, col[k].g, col[k].b)); }
            joined.Clear(); ends.Clear();
            if (!Curves.Shape(loose, 9, share, -1, joined, ends, -1, skin) && skin > 0) { joined.Clear(); ends.Clear(); Curves.Shape(loose, 9, share, -1, joined, ends); }      // nothing grew together: its small parts stay as they are
            int n = joined.Count / 9; v = new Vector3[n]; nr = new Vector3[n]; col = new Color[n]; tri = ends.ToArray();
            for (int k = 0, a = 0; k < n; k++, a += 9) { v[k] = new Vector3(joined[a], joined[a + 1], joined[a + 2]); nr[k] = new Vector3(joined[a + 3], joined[a + 4], joined[a + 5]); col[k] = new Color(joined[a + 6], joined[a + 7], joined[a + 8], 1); }
        }
        static void Three(List<float> to, Vector3 p) { to.Add(p.x); to.Add(p.y); to.Add(p.z); }

        // the same for a finished model with boards, thatch and stone on it (SiteView.Clad, which wants single triangles and so comes first)
        internal static void Round(Sheet m)
        {
            const int S = 16; var v = m.vertices; var nr = m.normals; var col = m.colors; var uv = m.uv; var on = new List<Vector4>(); m.GetOn(on); if (v.Length == 0 || uv.Length != v.Length || on.Count != v.Length) return;
            var of = bench ??= new Bench(); var loose = of.Loose; var joined = of.Joined; var ends = of.Ends; loose.Clear(); foreach (int k in m.triangles) { Three(loose, v[k]); Three(loose, nr[k]); Three(loose, new Vector3(col[k].r, col[k].g, col[k].b)); loose.Add(col[k].a); loose.Add(uv[k].x); loose.Add(uv[k].y); loose.Add(on[k].x); loose.Add(on[k].y); loose.Add(on[k].z); loose.Add(on[k].w); }
            joined.Clear(); ends.Clear(); Curves.Shape(loose, S, Rounding.MADE, 9, joined, ends, 14); int n = joined.Count / S; v = new Vector3[n]; nr = new Vector3[n]; col = new Color[n]; uv = new Vector2[n]; on.Clear();
            for (int k = 0, a = 0; k < n; k++, a += S) { v[k] = new Vector3(joined[a], joined[a + 1], joined[a + 2]); nr[k] = new Vector3(joined[a + 3], joined[a + 4], joined[a + 5]); col[k] = new Color(joined[a + 6], joined[a + 7], joined[a + 8], joined[a + 9]); uv[k] = new Vector2(joined[a + 10], joined[a + 11]); on.Add(new Vector4(joined[a + 12], joined[a + 13], joined[a + 14], joined[a + 15])); }
            m.Clear(); m.vertices = v; m.normals = nr; m.colors = col; m.uv = uv; m.SetOn(on); m.triangles = ends.ToArray();
        }

        // world positions baked in, z mirrored, triangle order turned round, one normal per triangle (soft over what is round where Soft is on)
        // step U733 (Core/Plumage): the boards of a bird's wing as a wing; null when they are not spread
        internal static BuildingMesh Part(BuildingMesh b, List<int> corners, string type)
        {
            var q = new BuildingMesh { Type = type, I = b.I, J = b.J, Ruin = b.Ruin, VisibleAtStart = b.VisibleAtStart, Matrix = b.Matrix, Pos = new float[corners.Count * 3], Col = new float[corners.Count * 3] };
            for (int k = 0; k < corners.Count; k++) for (int x = 0; x < 3; x++) { q.Pos[k * 3 + x] = b.Pos[corners[k] * 3 + x]; q.Col[k * 3 + x] = b.Col[corners[k] * 3 + x]; } return q;
        }
        static Draft Whole(BuildingMesh b, bool gamma)   // a bird drawn with its wings on
        {
            var wings = new List<int>(); var body = new List<int>(); Plumage.Boards(b.Pos, wings, body); if (wings.Count == 0 || body.Count == 0) return null; var w = Wing(Part(b, wings, b.Type), gamma); if (w == null) return null;
            return Drafted(Part(b, body, b.Type + "_body"), gamma).With(w, b.Type);
        }
        static Draft Bladed(BuildingMesh b, bool gamma)  // step U734 (Core/Blades): tails and fins
        {
            var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            var twigs = Herds.Is(b.Type) && Herds.Wooded(b.Type) ? new Greenery() : null; if (twigs != null) Leafage.Listen(twigs); if (Carpentry.Is(b.Type)) Planks.Listen();      // steps U1118, U1146
            var rest = new List<int>(); (bench ??= new Bench()).Clear(out var pos, out var nor, out var col, out var tri); if (!(Herds.Is(b.Type) ? Herds.Shape(b.Type, pos, nor, col, tri) : Leaflets.Is(b.Type) ? Leaflets.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Crowns.Is(b.Type) ? Crowns.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Dugouts.Is(b.Type) ? Dugouts.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Heaps.Is(b.Type) ? Heaps.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Antlers.Is(b.Type) ? Antlers.Shape(b.Type, p, b.Col, pos, nor, col, tri) : Outcrops.Is(b.Type) ? Outcrops.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri) : Fittings.Is(b.Type) ? Fittings.Strip(b.Type, p, b.Col, rest, pos, nor, col, tri) : Ornaments.Is(b.Type) ? Ornaments.Strip(b.Type, p, b.Col, rest, pos, nor, col, tri) : Trinkets.Is(b.Type) ? Trinkets.Strip(b.Type, p, b.Col, rest, pos, nor, col, tri) : Blades.Shape(b.Type, p, b.Col, rest, pos, nor, col, tri))) return null;   // U751: crowns, burrows, antlers
            if (twigs != null) Leafage.Refine(pos, nor, col, tri, twigs); var w = Cast(b.Type, pos, nor, col, tri, gamma); if (twigs != null && twigs.Any) { var s = new Sheet { name = "Building " + b.Type }; s.Grow(twigs); w.Green = s.Green; } return rest.Count == 0 ? w : Drafted(Part(b, rest, b.Type + "."), gamma).With(w, b.Type);
        }
        internal static Mesh Bloom(string type, bool gamma) => Blossom(type, gamma)?.Build();
        static Draft Blossom(string type, bool gamma)      // steps U740, U746, U759, U782 (Core/Blooms, Corals, Fungi, Skiffs): dandelions, corals, mushrooms, boats
        {
            (bench ??= new Bench()).Clear(out var pos, out var nor, out var col, out var tri); if (Carpentry.Is(type)) Planks.Listen(); return Blooms.Shape(type, pos, nor, col, tri) || Corals.Shape(type, pos, nor, col, tri) || Fungi.Shape(type, pos, nor, col, tri) || Skiffs.Shape(type, pos, nor, col, tri) ? Cast(type, pos, nor, col, tri, gamma) : null;
        }
        static Draft Wing(BuildingMesh b, bool gamma)
        {
            var spots = new List<int>(); if (Plumage.Is(b.Type) && Plumage.Spots(b.Pos, spots) is List<int> boards) { var w = Wing(Part(b, boards, b.Type), gamma); return w == null ? null : Drafted(Part(b, spots, b.Type + "."), gamma).With(w, b.Type); }   // step U764: small balls on a wing stay on it
            var p = new List<double>(b.N * 3); var c = new List<double>(b.N * 3); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); for (int q = 0; q < 3; q++) c.Add(b.Col[k * 3 + q]); }
            (bench ??= new Bench()).Clear(out var pos, out var nor, out var col, out var tri); return (Flutter.Is(b.Type) ? Flutter.Shape(b.Type, p, c, pos, nor, col, tri) : Plumage.Shape(p, c, pos, nor, col, tri)) ? Cast(b.Type, pos, nor, col, tri, gamma) : null;
        }
        // step U745: both wings of a butterfly, white with grey veins, as large as this triangle on either side
        public static Mesh Fly(double length, double before, double behind, bool gamma)
        {
            var p = new[] { 0, 0, 0, length, 0, before, length, 0, -behind, 0, 0, 0, -length, 0, before, -length, 0, -behind }; var c = new double[p.Length]; System.Array.Fill(c, 1); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>();
            Flutter.Shape("rs_bfl_wings", p, c, pos, nor, col, tri); return Made("rs_bfl_wings", pos, nor, col, tri, gamma);
        }
        // step U749 (Core/Vessels): the voyages' ship and the merchant's
        internal static Mesh Vessel(string type, bool gamma) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Planks.Listen(); return Soft && Vessels.Shape(type, pos, nor, col, tri) ? Made(type, pos, nor, col, tri, gamma) : null; }
        // step U882: one of the models of Core/Herds that no exported one stands for
        internal static Mesh Figure(string type, bool gamma) => Own(type, gamma)?.Build();
        internal static Draft Own(string type, bool gamma) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); if (Carpentry.Is(type)) Planks.Listen(); return Soft && Herds.Is(type) && Herds.Shape(type, pos, nor, col, tri) ? Cast(type, pos, nor, col, tri, gamma) : null; }
        internal static Mesh Later(string type, bool gamma) => Soft && Herds.Is(type) ? Forge.Lay(type, gamma) : null;      // step U1083: the same, shaped when it is first seen
        internal static Mesh Glass(double size, bool gamma) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Nooks.Glass(size, pos, nor, col, tri); return Made("glass", pos, nor, col, tri, gamma); }      // step U1022
        internal static Mesh Made(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri, bool gamma) => Cast(type, pos, nor, col, tri, gamma).Build();
        static Draft Cast(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri, bool gamma)
        {
            var grain = Soft && Carpentry.Is(type) ? Planks.Grain(pos, 1) : null;      // step U1146: the fibres of its boards, Shaders/Fibres.cginc
            if (Soft && Crisp.Is(type)) Crisp.Cut(pos, nor, col, tri, grain);      // step U1125
            int n = pos.Count / 3; float coat = Soft ? (float)Pelts.Alpha(type) : 1; var gloss = Soft ? Gloss.Of(type) : null; var v = new Vector3[n]; var nr = new Vector3[n]; var cs = new Color[n]; for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); nr[k] = LandView.ToWorld(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); var q = new Color((float)col[k * 3], (float)col[k * 3 + 1], (float)col[k * 3 + 2], coat); if (gloss != null) { float shine = (float)Gloss.Share(q.r, q.g, q.b, nor[k * 3 + 1]); q.r += shine * (float)gloss[0]; q.g += shine * (float)gloss[1]; q.b += shine * (float)gloss[2]; } cs[k] = gamma ? q.gamma : q; }
            for (int t = 0; t + 2 < tri.Count; t += 3) (tri[t + 1], tri[t + 2]) = (tri[t + 2], tri[t + 1]);   // the space is mirrored
            Vector4[] wood = null; if (grain != null) { wood = new Vector4[n]; for (int k = 0; k < grain.At.Count; k++) wood[grain.At[k]] = new Vector4((float)grain.U[k], (float)grain.V[k], grain.Pale[k] ? (float)Planks.VEIL : .6f, 0); }
            if (Soft && Carpentry.Turned(type)) { wood ??= new Vector4[n]; float way = 2.5f + Carpentry.Way(pos), fine = (float)(1 / Cladding.STUFF[Cladding.BOARDS].Size); for (int k = 0; k < n; k++) if (wood[k].z == 0 && Planks.Wood(new[] { col[k * 3], col[k * 3 + 1], col[k * 3 + 2] }, .40)) wood[k] = new Vector4(8, fine, way, 0); }
            return new Draft { Name = "Building " + type, V = v, N = nr, C = cs, T = tri.ToArray(), Wood = wood };
        }

        // step U766 (Core/Fowl): a hen with eyes, wings and a tail of feathers on her body
        static Draft Dressed(BuildingMesh b, bool gamma)
        {
            var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); bool coat = Coats.Is(b.Type); if (!coat && !Fowl.Fits(b.Type, p)) { dressing = true; try { return Drafted(b, gamma); } finally { dressing = false; } }
            if (coat) { var tint = new float[b.Col.Length]; Coats.Dress(b.Type, p, b.Col, tint, rest, pos, nor, col, tri); b = new BuildingMesh { Type = b.Type, I = b.I, J = b.J, Ruin = b.Ruin, VisibleAtStart = b.VisibleAtStart, Matrix = b.Matrix, Pos = b.Pos, Col = tint }; } else Fowl.Dress(b.Type, p, rest, pos, nor, col, tri);   // step U768: Coats, the pattern of its fur
            dressing = true; try { return Drafted(Part(b, rest, b.Type), gamma).With(Cast(b.Type, pos, nor, col, tri, gamma), b.Type); } finally { dressing = false; }
        }

        // a living one is shaped when it is first seen (step U876)
        public static Mesh ToMesh(BuildingMesh b, bool gamma, double most = double.MaxValue) => Living && most == double.MaxValue ? Forge.Lay(b, gamma) : Drafted(b, gamma, most).Build();

        internal static Draft Drafted(BuildingMesh b, bool gamma, double most = double.MaxValue)
        {
            if (Soft && Living && most == double.MaxValue && !dressing && !Herds.Is(b.Type) && (Fowl.Is(b.Type) || Coats.Is(b.Type))) return Dressed(b, gamma);
            if (Soft && Living && most == double.MaxValue && (Herds.Is(b.Type) || Leaflets.Is(b.Type) ? Bladed(b, gamma) : Plumage.Is(b.Type) ? Wing(b, gamma) : Plumage.Whole(b.Type) ? Whole(b, gamma) : Blades.Is(b.Type) || Crowns.Is(b.Type) || Dugouts.Is(b.Type) || Heaps.Is(b.Type) || Antlers.Is(b.Type) || Outcrops.Is(b.Type) || Fittings.Is(b.Type) || Ornaments.Is(b.Type) || Trinkets.Is(b.Type) ? Bladed(b, gamma) : Blooms.Is(b.Type) || Corals.Is(b.Type) || Fungi.Is(b.Type) || Skiffs.Is(b.Type) ? Blossom(b.Type, gamma) : Flutter.Is(b.Type) ? Wing(b, gamma) : null) is Draft wing) { wing.Learn(b); return wing; }   // steps U733, U734, U740, U745, U746 and U764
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
            if (Soft) Soften(v, nr, n - n % 3, decor ? Creases.ANGLE : Creases.LIVE, most);
            if (Soft && most == double.MaxValue && !decor) Round(Rounding.Share(b.Type, Living), Living ? Skins.Of(b.Type) : 0, ref v, ref nr, ref col, ref tri);   // a decoration gets its boards first (DecorView)
            var d = new Draft { Name = "Building " + b.Type, V = v, N = nr, C = col, T = tri };
            if (Soft && Living && most == double.MaxValue) d.Learn(b); return d;   // step U800
        }

        // the geometry in its own coordinates (the boat moves, a restored place grows): z mirrored, as ToMesh does with world positions
        public static Mesh LocalMesh(BuildingMesh b, bool gamma) => Local(b, gamma).Build();
        internal static Sheet Local(BuildingMesh b, bool gamma)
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
            return new Sheet { name = "Boat " + b.Type, vertices = v, normals = nr, colors = col, triangles = tri };
        }

        // step U797: the panes and lanterns of the harbour's houses and quay that are seen now
        public void Lights(List<Quayside.Light> into) { foreach (var (_, go, _) in shown) if (go.activeSelf && lights.TryGetValue(go, out var lit)) into.AddRange(lit); }

        bool Seen(BuildingMesh b, GameObject go)
        {
            var bay = View.Folk != null ? View.Folk.Bay : null; return go == boards && bay != null ? bay.BoardsShown : go == crates && bay != null ? bay.CratesShown : go == boat || BuildingMesh.Shown(View.Land, View.Lands, b);
        }

        // step U1193: the hall while one looks into it: this mesh and this material; null: its own again
        GameObject council; Mesh councilMesh; Material councilSkin;
        public void Cut(Mesh mesh, Material with)
        {
            if (council == null) { foreach (var (b, go, _) in shown) if (b.Type == "hall") council = go; if (council == null) return; councilMesh = council.GetComponent<MeshFilter>().sharedMesh; councilSkin = council.GetComponent<MeshRenderer>().sharedMaterial; }
            var f = council.GetComponent<MeshFilter>(); var r = council.GetComponent<MeshRenderer>(); var m = mesh != null ? mesh : councilMesh; var s = with != null ? with : councilSkin; if (f.sharedMesh != m) f.sharedMesh = m; if (r.sharedMaterial != s) r.sharedMaterial = s;
        }

        void UpdateVisible()
        {
            var list = View.Sites != null ? View.Sites.List : null; bool busy = false;
            foreach (var (b, go, site) in shown)
            {
                bool on = Seen(b, go);
                if (on && b.Ruin && list != null && site >= 0 && site < list.Count && !list[site].Ruin) on = false;   // restored: SiteView draws it
                if (on && making.ContainsKey(go)) { if (busy || !Land(go, !begun || !Forge.Beside)) on = false; else busy = begun; }      // all that is seen at the start, then one in a frame
                if (go.activeSelf != on) go.SetActive(on);
            }
            begun = true;
        }

        // updateBayBoat(): the boat at its place, bobbing (y WATER + .04 + sin(2t)·.025) and rolling (sin(1.3t)·.028)
        void PlaceBoat()
        {
            var bay = View.Folk != null ? View.Folk.Bay : null;
            if (boat == null || bay == null) return;
            bay.Pose(out double x, out double z, out double angle);
            if (skipper != null && skipper.activeSelf != bay.Moving) skipper.SetActive(bay.Moving);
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
        // step U1045: in Glory's line they are people like the residents, who really walk (Core/Fishhouses)
        readonly Transform[] boots = new Transform[4];
        // step U1079: who sits at the tiller while the boat is under way
        GameObject Aboard(GameObject go, Material mat)
        {
            var its = new Sheet { name = "Boat skipper" }; var b = new SiteView.Bushes(); if (!Skiffs.Fishing("skipper", b.Pos, b.Nor, b.Col, b.Tri)) return null; SiteView.Leaf(its, b); var man = its.Build(); var who = new GameObject("Skipper"); who.transform.SetParent(go.transform, false); who.AddComponent<MeshFilter>().sharedMesh = man; var mr = who.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true; who.SetActive(false); return who;
        }
        void Dressed(GameObject go, int who, Material mat)
        {
            var man = SiteView.Make("quayman" + who); var leg = SiteView.Make("quayleg" + who); if (man == null || leg == null) return; var filter = go.GetComponent<MeshFilter>(); Destroy(filter.sharedMesh); filter.sharedMesh = man;
            for (int s = 0; s < 2; s++)
            {
                var boot = new GameObject("Leg"); boot.transform.SetParent(go.transform, false); boot.AddComponent<MeshFilter>().sharedMesh = leg; var mr = boot.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
                boot.transform.localPosition = LandView.ToWorld(FigureShape.HIP_X * (s * 2 - 1), FigureShape.HIP_Y, 0); boots[who * 2 + s] = boot.transform;
            }
        }
        void PlaceFishers()
        {
            float t = Time.time;
            for (int i = 0; i < 2; i++)
            {
                if (fishers[i] == null) continue;
                Bay.FisherPose(i, t, out double x, out double y, out double z, out double ry, out double rz);
                fishers[i].transform.SetPositionAndRotation(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(ry * Mathf.Rad2Deg), (float)(rz * Mathf.Rad2Deg)));
                if (boots[i * 2] != null)
                {
                    Fishhouses.Stroll(i, t, out double rot, out double leg, out double sink); fishers[i].transform.SetPositionAndRotation(LandView.ToWorld(x, y - sink, z), Quaternion.Euler(0, -(float)(rot * Mathf.Rad2Deg), (float)(leg * .06 * Mathf.Rad2Deg))); fishers[i].transform.localScale = Vector3.one;
                    for (int s = 0; s < 2; s++) boots[i * 2 + s].localRotation = Quaternion.AngleAxis((s == 0 ? 1 : -1) * (float)(leg * Mathf.Rad2Deg), Vector3.right);
                    continue;
                }
                fishers[i].transform.localScale = Vector3.one * fisherScale[i];
            }
        }

        void Update() { Forge.Step(); Slim.Step(); UpdateVisible(); PlaceBoat(); PlaceFishers(); }
    }
}
