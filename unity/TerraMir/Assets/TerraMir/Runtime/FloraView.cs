// Draws the trees, bushes, boulders and the old orchard (step U5). The meshes are the prototype's own, exported
// into Resources/TerraMir/meshes.bytes; where each one stands comes from TerraMir.Core.Flora (placeInst).
// Trees use the foliage shader (leafy sprig cards, leaf surface texture, a light breeze like forestMat118),
// bushes and boulders a plain lit vertex-colour shader (matSmooth). All are drawn with GPU instancing.
// Step U10: when residents clear a tree, bush or boulder it shrinks away in 0.2 s, then is gone.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FloraView : MonoBehaviour
    {
        public LandView View;

        public static float Fine;      // so near the trees are drawn whole; 0: as the quality has it (the stand's «trees=»)
        sealed class Kind { public Mesh Mesh, LowMesh; public Material Mat; public Matrix4x4[] Mats = new Matrix4x4[0]; }
        readonly Dictionary<string, Kind> kinds = new Dictionary<string, Kind>();
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        readonly List<Scree.Stone> heap = new List<Scree.Stone>(); uint standing; int placedOn = -1, builtOn = -1, groundSeen = -1, openSeen = -1, objSeen = -1, growSeen = -1;
        readonly List<(Kind of, int at, int c)> saplings = new List<(Kind, int, int)>(); readonly Matrix4x4[] one = new Matrix4x4[1]; readonly Plane[] edges = new Plane[6];
        Material stone750; bool climate;
        static readonly int BreezeId = Shader.PropertyToID("_Breeze");

        void Start()
        {
            var models = Models.All();
            if (models == null) { Debug.LogError("TerraMir: Resources/TerraMir/meshes.bytes is missing"); enabled = false; return; }
            var set = models;
            var foliageShader = Shader.Find("TerraMir/Foliage");
            var smoothShader = Shader.Find("TerraMir/Smooth");
            if (foliageShader == null || smoothShader == null) { Debug.LogError("TerraMir: shaders TerraMir/Foliage or TerraMir/Smooth not found"); enabled = false; return; }
            var foliage = new Material(foliageShader) { enableInstancing = true };
            foliage.SetTexture("_TwigTex", Resources.Load<Texture2D>("TerraMir/Textures/twig"));
            foliage.SetTexture("_LeafTex", Resources.Load<Texture2D>("TerraMir/Textures/leaf")); barked = View.Land.ArtRevision >= 455; if (barked) { foliage.SetTexture("_Bark", Paints.Of("Bark")); foliage.SetTexture("_Moss", Paints.Of("Moss")); foliage.SetTexture("_Corolla", Paints.Of("Corolla")); }
            foliage.SetTexture("_Bough", Resources.Load<Texture2D>("TerraMir/Textures/HeadlandBough"));
            foliage.SetTexture("_Canopy", Resources.Load<Texture2D>("TerraMir/Textures/VillageCanopy"));
            var low = new Material(foliage); low.SetFloat("_Whole", .5f);      // step U957: the bushes
            var smooth = new Material(smoothShader) { enableInstancing = true };
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in set.meshes)
                if (System.Array.IndexOf(Flora.Kinds, d.name) >= 0)
                    kinds[d.name] = new Kind { Mesh = ToMesh(d, gamma), Mat = d.name == "boulder" || d.name == "bush" || d.name == "bushEmpty" || d.name == "winterBush" || d.name == "snowBoulder" ? smooth : foliage };
            foreach (var d in set.meshes)
                if (d.name.EndsWith("__lod") && kinds.TryGetValue(d.name.Substring(0,d.name.Length-5),out var kind))
                    kind.LowMesh=ToMesh(d,gamma);
            var groves = Resources.Load<TextAsset>("TerraMir/groves454");
            var grove = groves != null ? MeshSet.Read(groves.bytes).meshes : null; if (grove != null && Orchard.Bears(View.Land)) Ripe(grove, foliage, gamma);
            if (grove != null)
                foreach (var d in grove)
                {
                    bool distant = d.name.EndsWith("__lod");
                    string key = distant ? d.name.Substring(0, d.name.Length - 5) : d.name;
                    if (!kinds.TryGetValue(key, out var kind)) continue;
                    kind.Mat = foliage;
                    Mesh old = distant ? kind.LowMesh : kind.Mesh;
                    if (old != null) Destroy(old);
                    if (distant) kind.LowMesh = ToMesh(Worn(d, true), gamma); else kind.Mesh = ToMesh(Worn(d, false), gamma);
                }
            var headland = View.GetComponent<HeadlandArt>(); bool hewn = headland != null && View.Land.ArtRevision >= 455; if (hewn) { headland.Hew(); headland.Raise(gamma); stone750 = headland.Stone; hewn = stone750 != null; }   // step U750
            if (headland != null && headland.Meshes.TryGetValue("cragA",out var stone) && kinds.TryGetValue("boulder",out var boulder))
            {
                Destroy(boulder.Mesh);
                if(boulder.LowMesh != null) Destroy(boulder.LowMesh);
                boulder.Mesh=stone; boulder.LowMesh=null; boulder.Mat=headland.Of("cragA");
                if (hewn && kinds.TryGetValue("snowBoulder", out var snowy)) { Destroy(snowy.Mesh); if (snowy.LowMesh != null) Destroy(snowy.LowMesh); snowy.Mesh = headland.Meshes["cragB"]; snowy.LowMesh = null; snowy.Mat = stone750; }
            }
            if (headland != null && headland.Meshes.TryGetValue("rockGroup",out var granite))
                kinds["graniteBoulder"] = new Kind { Mesh = granite, Mat = headland.Of("rockGroup") };
            if (headland != null && View.Land.ArtRevision >= 455)   // step U752: palms with feathered fronds, here and in the gardens
            {
                if (kinds.ContainsKey(Palms.TREE)) Grove(foliage, gamma);
                foreach (string key in new[] { "fir", "rock", "snow" }) if (kinds.TryGetValue(key, out var k)) { foliage.SetTexture("_Needles", Paints.Of("Needles")); Destroy(k.Mesh); if (k.LowMesh != null) Destroy(k.LowMesh); k.Mesh = Fir(key, false, gamma); k.LowMesh = Fir(key, true, gamma); k.Mat = foliage; }     // step U756 (Core/Firs)
                if (!barked) headland.Palms(Palm(2, false, gamma, Palms.NUTS), Palm(3, false, gamma, Palms.DATES), foliage);
                foreach (string key in Shrubs.Kinds) headland.Plant(key, Shrub(key, gamma), low);   // step U774
                foreach (string key in new[] { BerryBush.FULL, BerryBush.BARE }) if (kinds.TryGetValue(key, out var k) && k.Mat == foliage) k.Mat = low; if (grove != null) Berries(grove, low, gamma);
                foreach (string key in LandBushes.Kinds) kinds[key] = new Kind { Mesh = ToMesh(LandBushes.Make(key, false), gamma), LowMesh = ToMesh(LandBushes.Make(key, true), gamma), Mat = low };     // steps U963, U1001
            }
            if (View.Land.ArtRevision >= 455) { View.Land.Canopy = Reach(View.Land); Stems(gamma); View.Land.Kerbs = new Kerbs(View.Land); if (hewn) Heaps(headland); }
            if (grove != null && View.Land.ArtRevision >= 455 && kinds.ContainsKey(Lianas.TREE)) Overgrow(grove, foliage, gamma);      // steps U959, U1002
            if (View.Land.ArtRevision >= 455) foreach (var (key, k) in kinds) if ((k.Mat == foliage || palmy != null && k.Mat == palmy) && Crown(k.Mesh) is Vector4 crown) { k.Mat = new Material(k.Mat); k.Mat.SetVector("_Crown", crown); k.Mat.SetFloat("_Shades", key.StartsWith(Lianas.TREE) ? 1 : .5f); }
            if (barked && headland != null) foreach (var (key, seed, look) in new[] { ("palmFan", 2, Palms.NUTS), ("coastFan453", 3, Palms.DATES) }) if (kinds.TryGetValue(Palms.Key(look), out var k)) headland.Stand(key, Palm(seed, false, gamma, look), k.Mat);      // step U1020
            if (barked && grove != null && headland != null) foreach (var (key, tree) in new[] { ("coastOlive", "meadow"), ("coastCypress", "birch") }) foreach (var d in grove) if (d.name == tree && kinds.TryGetValue(tree, out var k)) headland.Stand(key, ToMesh(Worn(d, false), gamma), k.Mat);      // step U1006
            if (barked && palmy != null && View.GetComponent<HenView>() is HenView crab && crab != null)      // step U1075: the palm of the atoll
            {
                var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var twig = new List<float>(); Palms.Atoll(pos, nor, col, tri, twig); var m = Carded("palm atoll", pos, nor, col, tri, twig, gamma);
                var green = new Material(palmy); if (Crown(m) is Vector4 crown) { green.SetVector("_Crown", crown); green.SetFloat("_Shades", .5f); } crab.Palm(m, green);
            }
            foreach (var k in Flora.Kinds) if (!kinds.ContainsKey(k)) Debug.LogError("TerraMir: meshes.bytes has no mesh " + k);
        }

        // step U969: from what height up to what height a tree has leaves, and how wide they reach (Shaders/Foliage, _Crown)
        static Vector4? Crown(Mesh m)
        {
            if (m == null) return null; var v = m.vertices; var c = m.colors; var card = new List<Vector4>(); m.GetUVs(1, card); if (card.Count != v.Length || c.Length != v.Length) return null; float lo = 9, hi = -9; double sum = 0; int n = 0;
            for (int k = 0; k < v.Length; k++) if (card[k].z > .5f && card[k].z < 5.5f || card[k].z < .5f && c[k].g > c[k].r * 1.16f)      // neither bark nor moss (step U1009)
                { lo = Mathf.Min(lo, v[k].y); hi = Mathf.Max(hi, v[k].y); sum += v[k].x * v[k].x + v[k].z * v[k].z; n++; }
            return n == 0 ? (Vector4?)null : new Vector4(lo, hi, Mathf.Sqrt((float)(sum / n)) * 1.3f, 0);      // a few twigs reach further
        }

        // step U937: the old apple trees with their apples (Core/Orchard)
        void Ripe(MeshData[] grove, Material foliage, bool gamma)
        {
            MeshData bloom = null, distant = null; foreach (var d in grove) { if (d.name == "blossom") bloom = d; else if (d.name == "blossom__lod") distant = d; } if (bloom == null) return;
            var at = Orchard.Places(bloom); kinds[Orchard.RIPE] = new Kind { Mesh = ToMesh(Worn(Orchard.Ripe(bloom, at, false), false), gamma), LowMesh = distant != null ? ToMesh(Worn(Orchard.Ripe(distant, at, true), true), gamma) : null, Mat = foliage };
        }

        // step U960: the bush with its berries (Core/BerryBush)
        void Berries(MeshData[] grove, Material low, bool gamma)
        {
            MeshData Of(string name) { foreach (var d in grove) if (d.name == name) return d; return null; } var full = Of(BerryBush.FULL); if (full == null) return; var ways = BerryBush.Ways(full);
            var distant = Of(BerryBush.FULL + "__lod"); if (kinds.TryGetValue(BerryBush.FULL, out var old)) { Destroy(old.Mesh); if (old.LowMesh != null) Destroy(old.LowMesh); }
            Berrying.Grove = full; /* step U1264 */ kinds[BerryBush.FULL] = new Kind { Mesh = ToMesh(BerryBush.Make(full, ways, false), gamma), LowMesh = distant != null ? ToMesh(BerryBush.Make(distant, ways, true), gamma) : null, Mat = low };
            // step U1018: the picked one wears the same leaves
            var bare = Of(BerryBush.BARE); if (bare != null && kinds.TryGetValue(BerryBush.BARE, out var picked)) { Destroy(picked.Mesh); picked.Mesh = ToMesh(BerryBush.Make(bare, null, false), gamma); }
        }

        // steps U959, U1002: the trees of the jungle with their lianas, moss and blossoms (Core/Lianas, Core/WildTrees)
        void Overgrow(MeshData[] grove, Material foliage, bool gamma)
        {
            MeshData near = null, distant = null; foreach (var d in grove) { if (d.name == Lianas.TREE) near = d; else if (d.name == Lianas.TREE + "__lod") distant = d; } if (near == null) return;
            for (int look = 0; look < WildTrees.LOOKS; look++)
            {
                string key = WildTrees.Key(look); var dress = WildTrees.Of(near, look); if (kinds.TryGetValue(key, out var old)) { Destroy(old.Mesh); if (old.LowMesh != null) Destroy(old.LowMesh); }
                kinds[key] = new Kind { Mesh = ToMesh(WildTrees.Make(Worn(near, false), dress, false), gamma), LowMesh = distant != null ? ToMesh(WildTrees.Make(Worn(distant, true), dress, true), gamma) : null, Mat = foliage };
            }
            var all = new string[WildTrees.LOOKS]; for (int look = 0; look < all.Length; look++) all[look] = WildTrees.Key(look); looks[Lianas.TREE] = (all, Wild);
        }
        // step U1004: palms with nuts, with dates, with a skirt of dry fronds (Core/Palms)
        Material palmy;
        void Grove(Material foliage, bool gamma)
        {
            palmy = Palmy(foliage); var all = new string[Palms.LOOKS]; for (int look = 0; look < all.Length; look++)
            {
                string key = all[look] = Palms.Key(look); if (kinds.TryGetValue(key, out var old)) { Destroy(old.Mesh); if (old.LowMesh != null) Destroy(old.LowMesh); } kinds[key] = new Kind { Mesh = Palm(1, false, gamma, look), LowMesh = Palm(1, true, gamma, look), Mat = palmy };
            }
            // step U1163: away from the water umbrella acacias (Core/Acacias)
            var thorny = new List<string>(all); for (int look = 0; barked && look < Acacias.LOOKS; look++) { string key = Acacias.Key(look); thorny.Add(key); kinds[key] = new Kind { Mesh = Acacia(look, false, gamma), LowMesh = Acacia(look, true, gamma), Mat = foliage }; }
            looks[Palms.TREE] = (thorny.ToArray(), c => barked && Acacias.On(View.Land, c) ? Acacias.Key(Acacias.Look(c % View.Land.W, c / View.Land.W)) : Palms.Key(Palms.Look(c % View.Land.W, c / View.Land.W)));
        }
        // trees that are not all alike: under what names they are drawn and which of them stands on a cell
        readonly Dictionary<string, (string[] keys, System.Func<int, string> of)> looks = new Dictionary<string, (string[], System.Func<int, string>)>(); int gold;
        // the look of the jungle tree on this cell
        string Wild(int c) { bool among = false; if (View.GoldenTrees != null) foreach (var g in View.GoldenTrees.Group) among |= g.C == c; return WildTrees.Key(WildTrees.Look(c % View.Land.W, c / View.Land.W, among)); }
        int Gold() { int r = 0; if (looks.Count > 0 && View.GoldenTrees != null) foreach (var g in View.GoldenTrees.Group) r = r * 31 + g.C + 1; return r; }
        // each tree to those of its look
        void Sort(Dictionary<string, List<Flora.Inst>> all)
        {
            foreach (var (tree, (keys, of)) in looks) { if (!all.TryGetValue(tree, out var trees)) continue; foreach (string key in keys) all[key] = new List<Flora.Inst>(); foreach (var p in trees) all[of(p.Cell)].Add(p); }
        }

        // step U770: how high the drawn crowns reach (Core/Canopy)
        Canopy Reach(LandShape land)
        {
            var r = new Canopy(land) { Named = (c, kind) => looks.TryGetValue(kind, out var l) ? l.of(c) : null, Grown = c => View.Folk != null ? View.Folk.GrowS[c] : 1 }; var all = new List<string> { "meadow", "birch", "fir", "snow", "rock", "sand", "jungle", "blossom", Acacias.Key(0), Acacias.Key(1) }; for (int look = 0; look < Palms.LOOKS; look++) if (!all.Contains(Palms.Key(look))) all.Add(Palms.Key(look));
            foreach (string key in all)
            {
                if (!kinds.TryGetValue(key, out var k) || k.Mesh == null) continue; var v = k.Mesh.vertices; var pos = new float[v.Length * 3]; for (int q = 0; q < v.Length; q++) { pos[q * 3] = v[q].x; pos[q * 3 + 1] = v[q].y; pos[q * 3 + 2] = -v[q].z; }
                r.Add(key, pos, k.Mesh.triangles);
            }
            return r;
        }

        // step U1009: the trunks as they are drawn (Core/Boles), for whoever sits on them, and the bands of lime round them (Core/Whitewash)
        void Stems(bool gamma)
        {
            var r = new Boles(View.Land); foreach (string key in new[] { "meadow", "birch", "fir", "snow", "rock", "sand", "jungle", "blossom", Acacias.Key(0), Acacias.Key(1) })
            {
                if (!kinds.TryGetValue(key, out var k) || k.Mesh == null) continue; var v = k.Mesh.vertices; var pos = new float[v.Length * 3]; for (int q = 0; q < v.Length; q++) { pos[q * 3] = v[q].x; pos[q * 3 + 1] = v[q].y; pos[q * 3 + 2] = -v[q].z; } var tri = k.Mesh.triangles; for (int q = 0; q + 2 < tri.Length; q += 3) (tri[q], tri[q + 1]) = (tri[q + 1], tri[q]); r.Add(key, pos, tri);
            }
            View.Land.Boles = r; var hens = View.GetComponent<HenView>(); if (hens == null) return;
            foreach (string kind in Whitewash.TREES) for (int k = 0; k < Whitewash.STAGES; k++) { var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); if (r.Band(kind, Whitewash.HIGH * (k + 1) / Whitewash.STAGES, m, Whitewash.LIME)) hens.Own(Whitewash.Coat(kind, k), BuildingView.Made("", m.Pos, m.Nor, m.Col, m.Tri, gamma)); }
        }

        // step U970: how high the large stones are, those of the map and of the garden (Core/Scree)
        static readonly string[] HEAPS = { "boulder", "graniteBoulder", "snowBoulder" };
        void Heaps(HeadlandArt art)
        {
            var r = new Scree(View.Land); void Add(string key, Mesh m) { if (m == null) return; var v = m.vertices; var pos = new float[v.Length * 3]; for (int q = 0; q < v.Length; q++) { pos[q * 3] = v[q].x; pos[q * 3 + 1] = v[q].y; pos[q * 3 + 2] = -v[q].z; } r.Add(key, pos, m.triangles); }
            foreach (string key in HEAPS) if (kinds.TryGetValue(key, out var k)) Add(key, k.Mesh); foreach (var kv in art.Meshes) if (Boulders.Is(kv.Key)) Add(kv.Key, kv.Value); View.Land.Scree = r;
        }

        static Mesh Fir(string kind, bool far, bool gamma)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var twig = new List<float>(); Firs.Make(kind, far, pos, nor, col, tri, twig); return Carded(kind + (far ? "__lod" : ""), pos, nor, col, tri, twig, gamma);
        }
        // some of its faces are cards with pictures on them
        static Mesh Carded(string name, List<double> pos, List<double> nor, List<double> col, List<int> tri, List<float> twig, bool gamma)
        {
            float[] Of(List<double> l) { var f = new float[l.Count]; for (int k = 0; k < f.Length; k++) f[k] = (float)l[k]; return f; }
            return ToMesh(new MeshData { name = name, n = pos.Count / 3, pos = Of(pos), nor = Of(nor), col = Of(col), twig = twig.ToArray(), idx = tri.ToArray() }, gamma);
        }
        // step U1006: the picture on their trunks (Core/Barks); barked: the trees wear it
        static bool barked; static MeshData Worn(MeshData d, bool far) => !barked ? d : Sprigs.Crown(Barks.Wear(d, far), far);
        // step U1020: a palm's frond and its wood (Core/Pinnate) in the places of a fir's bough and of the other trees' bark
        static Material Palmy(Material foliage)
        {
            if (!barked) return foliage; var m = new Material(foliage); m.SetTexture("_Needles", Paints.Of("Frond")); m.SetTexture("_Bark", Paints.Of("Palm")); m.SetFloat("_Frond", 1); return m;
        }
        static Mesh Acacia(int look, bool far, bool gamma) { var g = Acacias.Make(look, far); return Carded(Acacias.Key(look) + (far ? "__lod" : ""), g.Pos, g.Nor, g.Col, g.Tri, Acacias.Twig(g), gamma); }
        static Mesh Shrub(string kind, bool gamma)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var twig = new List<float>(); Shrubs.Make(kind, pos, nor, col, tri, twig); return Carded("Building " + kind, pos, nor, col, tri, twig, gamma);
        }
        Mesh Palm(int seed, bool far, bool gamma, int look)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var twig = barked && !far ? new List<float>() : null; Palms.Make(seed, far, pos, nor, col, tri, look, twig); var m = BuildingView.Made("palm" + seed + look + (far ? "__lod" : ""), pos, nor, col, tri, gamma);
            if (twig != null) { var card = new List<Vector4>(); for (int k = 0; k + 2 < twig.Count; k += 3) card.Add(new Vector4(twig[k], twig[k + 1], twig[k + 2], 0)); m.SetUVs(1, card); } return m;
        }

        // step U526: the boulder as it is drawn, back in the prototype's space (z mirrored again, each triangle turned back to
        // three.js's winding): every three vertices one triangle; null before the meshes are loaded
        public float[] BoulderTris()
        {
            if (!kinds.TryGetValue("boulder", out var k) || k.Mesh == null) return null;
            var v = k.Mesh.vertices; var tri = k.Mesh.triangles; var r = new float[tri.Length * 3];
            for (int t = 0; t + 2 < tri.Length; t += 3)
                for (int n = 0; n < 3; n++)
                {
                    var p = v[tri[t + (n == 0 ? 0 : n == 1 ? 2 : 1)]];
                    r[(t + n) * 3] = p.x; r[(t + n) * 3 + 1] = p.y; r[(t + n) * 3 + 2] = -p.z;
                }
            return r;
        }

        // three.js geometry -> Unity mesh: z is mirrored (see LandView.ToWorld), so the triangle order turns round
        public static Mesh ToMesh(MeshData d, bool gamma)
        {
            int n = d.n;
            var v = new Vector3[n]; var nr = new Vector3[n]; var col = new Color[n]; var tw = new List<Vector4>(n);
            bool hasNor = d.nor != null && d.nor.Length == n * 3, hasCol = d.col != null && d.col.Length == n * 3, hasTwig = d.twig != null && d.twig.Length == n * 3, hasOwn = d.own != null && d.own.Length == n;
            for (int k = 0; k < n; k++)
            {
                v[k] = new Vector3(d.pos[k * 3], d.pos[k * 3 + 1], -d.pos[k * 3 + 2]);
                if (hasNor) nr[k] = new Vector3(d.nor[k * 3], d.nor[k * 3 + 1], -d.nor[k * 3 + 2]);
                var c = hasCol ? new Color(d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2], hasOwn ? 1 - d.own[k] : 1) : Color.white;
                col[k] = gamma ? c.gamma : c;
                tw.Add(hasTwig ? new Vector4(d.twig[k * 3], d.twig[k * 3 + 1], d.twig[k * 3 + 2], 0) : Vector4.zero);
            }
            var tri = new int[d.idx.Length];
            for (int t = 0; t + 2 < d.idx.Length; t += 3) { tri[t] = d.idx[t]; tri[t + 1] = d.idx[t + 2]; tri[t + 2] = d.idx[t + 1]; }
            var m = new Mesh { name = "Flora " + d.name };
            if (n > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.colors = col; m.SetUVs(1, tw); m.triangles = tri;
            if (hasNor) m.normals = nr; else m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        // Unity matrix for a placed object: the prototype's rotation.y turns the other way once z is mirrored
        public static Matrix4x4 ToMatrix(Flora.Inst p) =>
            Slanted(LandView.ToWorld(p.X, p.Y, p.Z), p.Rot, p.Scale, p.A, p.B);
        // step U1108: what lies on a slope rises with it, by a along x and by b along z
        public static Matrix4x4 Slanted(Vector3 at, double rot, double size, double a, double b)
        {
            var m = Matrix4x4.TRS(at, Quaternion.Euler(0, -(float)(rot * Mathf.Rad2Deg), 0), Vector3.one * (float)size); if (a == 0 && b == 0) return m; float u = (float)a, v = -(float)b;
            m.m10 += u * m.m00 + v * m.m20; m.m11 += u * m.m01 + v * m.m21; m.m12 += u * m.m02 + v * m.m22; return m;
        }

        // step U683: what stands on the land, for ViewLine; a crown begins a third of the way up
        public int Placed { get; private set; }
        public void Into(ViewLine sight)
        {
            foreach (var kv in kinds)
            {
                if (kv.Value.Mesh == null) continue;
                var b = kv.Value.Mesh.bounds; bool low = b.max.y < 1; float r = (b.extents.x + b.extents.z) * .5f * (low ? 1f : .9f);
                foreach (var m in kv.Value.Mats)
                {
                    Vector3 at = m.MultiplyPoint3x4(new Vector3(b.center.x, 0, b.center.z)); float size = ((Vector3)m.GetColumn(1)).magnitude; if (size < .3f) continue;
                    sight.Add(at.x, -at.z, r * size, at.y + (low ? 0 : b.max.y * .33f * size), at.y + b.max.y * size);
                }
            }
        }

        void Place()
        {
            uint stand = 0; int built = View.Sites?.Version ?? 0; bool moved = View.GroundVersion != placedOn || built != builtOn; placedOn = View.GroundVersion; builtOn = built;
            var all = Flora.Build(View.Land, View.Lands, null, View.Folk.GrowS); saplings.Clear(); gold = Gold(); Sort(all);
            foreach (var kv in all)
            {
                if (!kinds.TryGetValue(kv.Key, out var k)) continue;
                if (k.Mats.Length != kv.Value.Count) k.Mats = new Matrix4x4[kv.Value.Count];
                for (int q = 0; q < kv.Value.Count; q++) { int c = kv.Value[q].Cell; unchecked { uint h = (uint)c * 2654435761u; stand += (h ^ h >> 15) * 2246822519u; } k.Mats[q] = ToMatrix(kv.Value[q]); if (View.Land.Obj[c] == Flora.T_TREE && View.Folk.GrowS[c] < 1) saplings.Add((k, q, c)); }
            }
            if (View.Land.Scree != null) { heap.Clear(); foreach (string key in HEAPS) if (all.TryGetValue(key, out var l)) foreach (var p in l) heap.Add(new Scree.Stone { Kind = key, X = p.X, Y = p.Y, Z = p.Z, Rot = p.Rot, Size = p.Scale, A = p.A, B = p.B }); View.Land.Scree.Lay(0, heap); }
            if (moved || stand != standing || Placed == 0) { standing = stand; Placed++; }      // step U938: a bush with berries is as high as one without: nobody has to look again at what hides what
        }

        // step U832: only the young trees have changed
        void Grow()
        {
            for (int n = saplings.Count - 1; n >= 0; n--)
            {
                var (k, at, c) = saplings[n]; float grown = View.Folk.GrowS[c]; k.Mats[at] = ToMatrix(Flora.Sapling(View.Land, c, grown)); if (grown >= 1) { saplings.RemoveAt(n); Placed++; }
            }
        }

        void LateUpdate()
        {
            if (stone750 != null && !climate) { climate = View.Climate(stone750); var carved = View.GetComponent<HeadlandArt>()?.Carved; if (climate && carved != null) View.Climate(carved); }
            int open = View.Lands.VisibilityMask();
            if (View.GroundVersion != groundSeen || open != openSeen || View.Land.ObjVersion != objSeen || (View.Sites?.Version ?? 0) != builtOn || gold != Gold())      // step U970: beside a new house they leave room
            { groundSeen = View.GroundVersion; openSeen = open; objSeen = View.Land.ObjVersion; growSeen = View.Land.GrowVersion; Place(); }
            else if (View.Land.GrowVersion != growSeen) { growSeen = View.Land.GrowVersion; Grow(); }
            Shader.SetGlobalFloat(BreezeId, Time.time * .9f);   // breeze118 = waterTime * .9
            var camera = Camera.main;
            Vector3 eye = camera != null ? camera.transform.position : Vector3.zero;
            var planes = camera != null ? edges : null; if (camera != null) GeometryUtility.CalculateFrustumPlanes(camera, edges);
            float limit = Fine > 0 ? Fine : IslandQuality.High ? 42f : 30f;
            foreach (var k in kinds.Values)
                for(int pass=0;pass<(k.LowMesh!=null?2:1);pass++)
                {
                    int n=0;
                    for(int a=0;a<k.Mats.Length;a++)
                    {
                        Vector3 at=k.Mats[a].GetColumn(3);
                        if(planes != null && !GeometryUtility.TestPlanesAABB(planes,new Bounds(at+Vector3.up,Vector3.one*6f))) continue;
                        bool far=k.LowMesh!=null && (at-eye).sqrMagnitude>limit*limit;
                        if((pass==1)!=far) continue;
                        batch[n++]=k.Mats[a];
                        if(n==batch.Length) { Draw(k,pass,n); n=0; }
                    }
                    if(n>0) Draw(k,pass,n);
                }
            foreach (var d in View.Folk.DyingList)   // shrinking away
                if (Flora.Falling(View.Land, d, out var at) is string falls && kinds.TryGetValue(looks.TryGetValue(falls, out var own) ? own.of(d.C) : falls, out var k)) { one[0] = ToMatrix(at); Draws.Instanced(k.Mesh, 0, k.Mat, one, 1, null, ShadowCastingMode.On, true); }
        }
        void Draw(Kind k,int pass,int count)
        {
            // step U869: the coarse trees too stand in the sun; from where the camera usually looks, on a phone nearly every tree is a coarse one
            Draws.Instanced(pass==1?k.LowMesh:k.Mesh,0,k.Mat,batch,count,null,
                pass==1&&!IslandQuality.Shades?ShadowCastingMode.Off:ShadowCastingMode.On,true);
        }

    }
}
