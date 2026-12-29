using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir
{
    // One texture atlas and material for the entire quarter, including roofs, shutters, stonework and plants.
    public sealed class HeadlandArt : MonoBehaviour
    {
        public readonly Dictionary<string, Mesh> Meshes = new Dictionary<string, Mesh>();
        public Material Surface { get; private set; }
        public static Texture2D Woven { get; private set; }      // step U786: the tiles of Core/Cladding, closed on themselves
        public Material Stone { get; private set; }   // boulders and crags (step U750), null: they are drawn with Surface as the page's

        public Material Of(string key) => trees.TryGetValue(key, out var tree) ? tree : Stone != null && Boulders.Is(key) ? Stone : leaves != null && leafy.Contains(key) ? leaves : Surface;

        // step U752: the palms of the harbour and of the slopes (Core/Palms), drawn as the trees of the woods are: they sway
        Material leaves; readonly HashSet<string> leafy = new HashSet<string>();
        public void Palms(Mesh harbour, Mesh slope, Material foliage) { Plant("palmFan", harbour, foliage); Plant("coastFan453", slope, foliage); }
        // step U774: and the shrubs (Core/Shrubs)
        public void Plant(string key, Mesh mesh, Material foliage) { leaves = foliage; leafy.Add(key); if (Meshes.TryGetValue(key, out var old)) Destroy(old); mesh.name = key; Meshes[key] = mesh; }

        // step U1006: and the two trees of its groves, the oak and the linden of the meadows with other leaves painted on them: now they are the same trees, with bark, and sway and fade as those do
        readonly Dictionary<string, Material> trees = new Dictionary<string, Material>();
        public void Stand(string key, Mesh mesh, Material tree) { trees[key] = tree; if (Meshes.TryGetValue(key, out var old)) Destroy(old); mesh.name = key; Meshes[key] = mesh; }

        // Step U750: every heap of stones and every crag gets hewn stones (Core/Boulders) and the rock of the slopes
        public void Hew()
        {
            var shader = Shader.Find("TerraMir/Stone"); if (Stone != null || shader == null) return;
            Stone = new Material(shader) { mainTexture = Resources.Load<Texture2D>("TerraMir/Textures/LivingRock"), enableInstancing = true }; int seed = 0; Draws.Rock = Stone; Outcrops.Painted = true;
            foreach (string key in new List<string>(Meshes.Keys))
            {
                if (!Boulders.Is(key)) continue;
                var mesh = Meshes[key]; var v = mesh.vertices; var c = mesh.colors; var from = new double[v.Length * 3]; for (int k = 0; k < v.Length; k++) { from[k * 3] = v[k].x; from[k * 3 + 1] = v[k].y; from[k * 3 + 2] = v[k].z; }
                var made = Boulders.Make(from, mesh.triangles, ++seed); int n = made.Shade.Count; var pos = new Vector3[n]; var nor = new Vector3[n]; var col = new Color[n];
                for (int k = 0; k < n; k++) { pos[k] = new Vector3((float)made.Pos[k * 3], (float)made.Pos[k * 3 + 1], (float)made.Pos[k * 3 + 2]); nor[k] = new Vector3((float)made.Nor[k * 3], (float)made.Nor[k * 3 + 1], (float)made.Nor[k * 3 + 2]); var t = Color.Lerp(c[made.Of[k]], Color.white, .55f) * (float)made.Shade[k]; t.a = 1; col[k] = t; }
                mesh.Clear(); mesh.vertices = pos; mesh.normals = nor; mesh.colors = col; mesh.triangles = made.Tri.ToArray(); mesh.RecalculateBounds();
            }
        }

        // step U790: the three monuments (Core/Monuments), of the same rock; what they were and are with their study drawn beside it by HeadlandGarden
        public readonly Dictionary<string, Mesh[]> Studied = new Dictionary<string, Mesh[]>();      // before: stones, other things; after: stones, other things
        public Material Carved { get; private set; }
        public void Raise(bool gamma)
        {
            if (Stone == null || Studied.Count > 0) return; faded = gamma; Carved = new Material(Stone); Carved.SetFloat("_Grey", .72f);
            foreach (string key in Monuments.KEYS)
            {
                if (!Meshes.TryGetValue(key, out var old)) continue; Mesh Of(Monuments.Of part) => Shape(key, gamma, (p, n, c, t) => { bool some = Monuments.Make(key, part, p, n, c, t); if (some) Crisp.Cut(p, n, c, t); return some; });      // step U1125: two paints meet in a line
                Destroy(old); Meshes[key] = Of(Monuments.Of.Stone); Studied[key] = new[] { Of(Monuments.Of.Fallen), Of(Monuments.Of.Wild), Of(Monuments.Of.Raised), Of(Monuments.Of.Restored) };
            }
            var cloth = Shader.Find("TerraMir/Cladding"); if (cloth != null && Meshes.TryGetValue("islandFlags", out var flags))      // step U791 (Core/Jubilee)
            {
                Destroy(flags); Meshes["islandFlags"] = Shape("islandFlags", gamma, (p, n, c, t) => { Jubilee.Masts(p, n, c, t); return true; }); Cloth = new Material(cloth) { mainTexture = Woven };
                var at = new List<double>(); Banners = Shape("banners", gamma, (p, n, c, t) => { Jubilee.Banners(p, n, c, t); at = p; return true; }); var on = new List<Vector4>(); for (int k = 0; k < at.Count; k += 3) on.Add(new Vector4(0, 0, Cladding.NONE, 1 + (float)Jubilee.Sway(at[k], at[k + 1], at[k + 2])));
                Banners.SetUVs(1, on); var paint = Banners.colors; for (int k = 0; k < paint.Length; k++) paint[k].a = 0; Banners.colors = paint;
            }
            foreach (var pair in Meshes) Settle(pair.Key, pair.Value, gamma);
        }
        public Material Cloth { get; private set; } public Mesh Banners { get; private set; }
        // step U793: a monument in one piece, as it stands once it was studied, for its picture on the «Острова» tab
        public Mesh Whole(int wonder)
        {
            if (wonders[wonder] == null && Studied.Count > 0) wonders[wonder] = Shape("monument", faded, (p, n, c, t) => 
            {
                foreach (var part in new[] { Monuments.Of.Stone, Monuments.Of.Raised }) Monuments.Make(Monuments.KEYS[wonder], part, p, n, c, t);
                for (int k = 0; k < c.Count; k += 3) { c[k] *= .60; c[k + 1] *= .57; c[k + 2] *= .50; }      // the picture has no painted rock over the stones' own tint
                Monuments.Make(Monuments.KEYS[wonder], Monuments.Of.Restored, p, n, c, t); Crisp.Cut(p, n, c, t); return true;
            });
            return wonders[wonder];
        }
        readonly Mesh[] wonders = new Mesh[Monuments.KEYS.Length]; bool faded;

        // Step U841: the old places of the archipelago (Core/Antiquities). Each part is made when it is first drawn, one in a frame; null: not yet
        const int PARTS = 5; readonly Mesh[] relics = new Mesh[Mysteries.LIST.Length * PARTS], sights = new Mesh[Mysteries.LIST.Length * 2]; Mesh camp; int madeAt = -1;
        sealed class Carving { public Hands.Job Job; public Sheet Of; public bool Landed; } readonly Dictionary<int, Carving> carving = new Dictionary<int, Carving>();
        public Mesh Relic(int place, Monuments.Of part)
        {
            // step U1082: each is made beside the game (Hands) and comes when it is ready; a picture that is being taken waits for it
            int at = place * PARTS + (int)part; if (relics[at] != null || Carved == null) return relics[at]; string key = Mysteries.LIST[place].Key; bool gamma = faded; if (!carving.TryGetValue(at, out var it)) { var c = it = new Carving(); c.Job = Hands.Begin(key, () => c.Of = Sketch(key, gamma, (p, n, l, t) => Monuments.Make(key, part, p, n, l, t))); carving[at] = c; }
            if (it.Landed || Forge.Beside && !Forge.Lens && (madeAt == Time.frameCount || !it.Job.Done)) return null; madeAt = Time.frameCount; it.Landed = true; if (Hands.Need(it.Job) && it.Of != null) relics[at] = it.Of.Build(); it.Of = null; return relics[at];
        }
        readonly Dictionary<string, Mesh> tools = new Dictionary<string, Mesh>(); public Mesh Tool(string key) { if (!tools.TryGetValue(key, out var m)) tools[key] = m = Shape(key, faded, (p, n, c, t) => Monuments.Tool(key, p, n, c, t)); return m; }      // step U843
        Mesh arch, roses; public Mesh Arch(bool stone) { ref Mesh m = ref stone ? ref arch : ref roses; if (m == null && Carved != null && madeAt != Time.frameCount) { madeAt = Time.frameCount; m = Shape(Monuments.ARCH, faded, (p, n, c, t) => Monuments.Make(Monuments.ARCH, stone ? Monuments.Of.Stone : Monuments.Of.Wild, p, n, c, t)); } return m; }      // step U939
        public Mesh Camp() { if (camp != null || madeAt == Time.frameCount) return camp; madeAt = Time.frameCount; return camp = Shape("camp", faded, Monuments.Camp); }
        // in one piece for its picture, as it is and as it will be
        public Mesh Sight(int place, bool restored)
        {
            int at = place * 2 + (restored ? 1 : 0); if (sights[at] != null || Carved == null) return sights[at]; string key = Mysteries.LIST[place].Key;
            return sights[at] = Shape("sight", faded, (p, n, c, t) =>
            {
                Monuments.Make(key, Monuments.Of.Stone, p, n, c, t); Monuments.Make(key, restored ? Monuments.Of.Raised : Monuments.Of.Fallen, p, n, c, t); for (int k = 0; k < c.Count; k += 3) { c[k] *= .60; c[k + 1] *= .57; c[k + 2] *= .50; } Monuments.Make(key, restored ? Monuments.Of.Restored : Monuments.Of.Wild, p, n, c, t); if (restored) Monuments.Fire(key, p, n, c, t); return true;
            });
        }

        internal delegate bool Shaping(List<double> pos, List<double> nor, List<double> col, List<int> tri);
        internal static Mesh Shape(string key, bool gamma, Shaping shape) => Sketch(key, gamma, shape)?.Build();
        static Sheet Sketch(string key, bool gamma, Shaping shape)      // on any thread
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); if (!shape(pos, nor, col, tri)) return null; int n = pos.Count / 3; var v = new Vector3[n]; var d = new Vector3[n]; var c = new Color[n]; var t = new int[tri.Count];
            for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); d[k] = LandView.ToWorld(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); c[k] = Paint(col, k * 3, gamma); }
            for (int k = 0; k < t.Length; k += 3) { t[k] = tri[k]; t[k + 1] = tri[k + 2]; t[k + 2] = tri[k + 1]; }      // the space is mirrored
            return new Sheet { name = key, vertices = v, normals = d, colors = c, uv = new Vector2[n], triangles = t };
        }
        static Color Paint(List<double> col, int k, bool gamma) { var q = new Color((float)col[k], (float)col[k + 1], (float)col[k + 2], 1); if (gamma) q = q.gamma; q.a = Festivities.Lit(col[k], col[k + 1], col[k + 2]) ? 0 : 1; return q; }

        // step U791 (Core/Stilts): the heads of the piles end inside the floor, with a pot of flowers over those at the front; the lowest step lies on the grass
        static void Settle(string key, Mesh m, bool gamma)
        {
            if (!Stilts.Own(key)) return; var v = m.vertices; var tri = m.triangles; var p = new float[tri.Length * 3]; for (int k = 0; k < tri.Length; k++) { var a = v[tri[k]]; p[k * 3] = a.x; p[k * 3 + 1] = a.y; p[k * 3 + 2] = -a.z; }
            var move = new List<(int corner, double up)>(); var feet = new List<double[]>(); Stilts.Find(p, move, feet); if (move.Count == 0) return; var moved = new HashSet<int>(); foreach (var (k, up) in move) if (moved.Add(tri[k])) v[tri[k]].y += (float)up; m.vertices = v; if (feet.Count == 0 || !Stilts.Pots(key)) return;
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var t = new List<int>(); int seed = key.Length + key[key.Length - 1]; foreach (var f in feet) if (f[2] > 0) Stilts.Pot(pos, nor, col, t, f[0], f[1], f[2], seed++);
            var at = new List<Vector3>(v); var light = new List<Vector3>(m.normals); var paint = new List<Color>(m.colors); var uv = new List<Vector2>(m.uv); var all = new List<int>(tri); int first = at.Count;
            for (int k = 0; k < pos.Count; k += 3) { at.Add(LandView.ToWorld(pos[k], pos[k + 1], pos[k + 2])); light.Add(LandView.ToWorld(nor[k], nor[k + 1], nor[k + 2])); paint.Add(Paint(col, k, gamma)); uv.Add(Vector2.zero); }
            for (int k = 0; k < t.Count; k += 3) { all.Add(first + t[k]); all.Add(first + t[k + 2]); all.Add(first + t[k + 1]); }
            m.Clear(); m.SetVertices(at); m.SetNormals(light); m.SetColors(paint); m.SetUVs(0, uv); m.SetTriangles(all, 0); m.RecalculateBounds();
        }

        void Awake()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/village455");
            var shader = Shader.Find("TerraMir/Village");
            if (Woven == null) Woven = Resources.Load<Texture2D>("TerraMir/Textures/VillageCladding"); var atlas = Resources.Load<Texture2D>("TerraMir/Textures/VillageSurfaces");
            if (bytes == null || shader == null || atlas == null) { Debug.LogError("Terra Mir: отсутствуют материалы Синего пролива."); return; }
            Surface = new Material(shader) { mainTexture = atlas, enableInstancing = true };
            using (var rd = new BinaryReader(new MemoryStream(bytes.bytes)))
            {
                string format = Encoding.ASCII.GetString(rd.ReadBytes(4));
                bool indexed = format == "V451";
                if (!indexed && format != "V448") throw new InvalidDataException("Unexpected village mesh format");
                int models = rd.ReadInt32();
                for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32()));
                    int n = rd.ReadInt32();
                    int indexCount = indexed ? rd.ReadInt32() : n, read = n, faces = indexCount;
                    var flue = Flues.Has(key) ? Flues.Build(key) : Topknot.Has(key) ? Topknot.Build(key) : null;   // its chimney (step U680), or the sheaf on top of its straw (step U980)
                    if (flue != null) { n += flue.Count * 4; indexCount += flue.Count * 6; }
                    var pos = new Vector3[n]; var normals = new Vector3[n]; var uv = new Vector2[n];
                    var colors = new Color[n]; var triangles = new int[indexCount];
                    for (int j = 0; j < read; j++)
                    {
                        pos[j] = new Vector3(rd.ReadSingle(), rd.ReadSingle(), -rd.ReadSingle());
                        normals[j] = new Vector3(rd.ReadSingle(), rd.ReadSingle(), -rd.ReadSingle());
                        uv[j] = new Vector2(rd.ReadSingle(), rd.ReadSingle());
                        var rgb = new Color(rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle(), 1);
                        bool glass = Evening.Glass(rgb.r, rgb.g, rgb.b);
                        colors[j] = QualitySettings.activeColorSpace == ColorSpace.Linear ? rgb.linear : rgb;
                        if (glass) colors[j].a = 0;   // Village.shader lights the panes in the evening (step U679)
                    }
                    for (int j = 0; j < faces; j += 3)
                    {
                        triangles[j] = indexed ? rd.ReadUInt16() : j;
                        triangles[j + 2] = indexed ? rd.ReadUInt16() : j + 1;
                        triangles[j + 1] = indexed ? rd.ReadUInt16() : j + 2;
                    }
                    for (int q = 0; flue != null && q < flue.Count; q++)
                    {
                        var f = flue[q]; int v0 = read + q * 4, t0 = faces + q * 6; var tint = new Color((float)f.C[0], (float)f.C[1], (float)f.C[2], 1);
                        for (int e = 0; e < 4; e++)
                        {
                            pos[v0 + e] = new Vector3((float)f.P[e][0], (float)f.P[e][1], -(float)f.P[e][2]); normals[v0 + e] = new Vector3((float)f.N[0], (float)f.N[1], -(float)f.N[2]);
                            uv[v0 + e] = new Vector2((float)f.Uv[e][0], (float)f.Uv[e][1]); colors[v0 + e] = QualitySettings.activeColorSpace == ColorSpace.Linear ? tint.linear : tint;
                        }
                        triangles[t0] = v0; triangles[t0 + 1] = v0 + 2; triangles[t0 + 2] = v0 + 1; triangles[t0 + 3] = v0; triangles[t0 + 4] = v0 + 3; triangles[t0 + 5] = v0 + 2;   // turned round with the mirrored z
                    }
                    var mesh = new Mesh { name = key };
                    mesh.vertices = pos; mesh.normals = normals; mesh.colors = colors; mesh.uv = uv; mesh.triangles = triangles;
                    mesh.RecalculateBounds(); Meshes.Add(key, mesh);
                }
            }
        }

        void OnDestroy()
        {
            foreach (var m in Meshes.Values) Destroy(m);
            foreach (var a in Studied.Values) foreach (var m in a) if (m != null) Destroy(m);
            foreach (var m in wonders) if (m != null) Destroy(m);
            foreach (var m in relics) if (m != null) Destroy(m); foreach (var m in sights) if (m != null) Destroy(m); if (camp != null) Destroy(camp); foreach (var m in tools.Values) if (m != null) Destroy(m);
            if (Surface != null) Destroy(Surface); if (Carved != null) Destroy(Carved); if (Cloth != null) Destroy(Cloth); if (Banners != null) Destroy(Banners);
            if (Stone != null) { if (Draws.Rock == Stone) { Draws.Rock = null; Outcrops.Painted = false; } Destroy(Stone); }
        }
    }
}
