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

        public Material Of(string key) => Stone != null && Boulders.Is(key) ? Stone : leaves != null && leafy.Contains(key) ? leaves : Surface;

        // step U752: the palms of the harbour and of the slopes (Core/Palms), drawn as the trees of the woods are: they sway
        Material leaves; readonly HashSet<string> leafy = new HashSet<string>();
        public void Palms(Mesh harbour, Mesh slope, Material foliage) { Plant("palmFan", harbour, foliage); Plant("coastFan453", slope, foliage); }
        // step U774: and the shrubs (Core/Shrubs)
        public void Plant(string key, Mesh mesh, Material foliage) { leaves = foliage; leafy.Add(key); if (Meshes.TryGetValue(key, out var old)) Destroy(old); mesh.name = key; Meshes[key] = mesh; }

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
            if (Stone == null || Studied.Count > 0) return; Carved = new Material(Stone); Carved.SetFloat("_Grey", .72f);
            foreach (string key in Monuments.KEYS)
            {
                if (!Meshes.TryGetValue(key, out var old)) continue; Mesh Of(Monuments.Of part)
                {
                    var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); if (!Monuments.Make(key, part, pos, nor, col, tri)) return null; int n = pos.Count / 3; var v = new Vector3[n]; var d = new Vector3[n]; var c = new Color[n]; var t = new int[tri.Count];
                    for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); d[k] = LandView.ToWorld(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); var q = new Color((float)col[k * 3], (float)col[k * 3 + 1], (float)col[k * 3 + 2], 1); if (gamma) q = q.gamma; q.a = Festivities.Lit(col[k * 3], col[k * 3 + 1], col[k * 3 + 2]) ? 0 : 1; c[k] = q; }
                    for (int k = 0; k < t.Length; k += 3) { t[k] = tri[k]; t[k + 1] = tri[k + 2]; t[k + 2] = tri[k + 1]; }      // the space is mirrored
                    var m = new Mesh { name = key }; if (n > 65535) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; m.vertices = v; m.normals = d; m.colors = c; m.uv = new Vector2[n]; m.triangles = t; m.RecalculateBounds(); return m;
                }
                Destroy(old); Meshes[key] = Of(Monuments.Of.Stone); Studied[key] = new[] { Of(Monuments.Of.Fallen), Of(Monuments.Of.Wild), Of(Monuments.Of.Raised), Of(Monuments.Of.Restored) };
            }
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
                    var flue = Flues.Has(key) ? Flues.Build(key) : null;   // its chimney (step U680)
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
            if (Surface != null) Destroy(Surface); if (Carved != null) Destroy(Carved);
            if (Stone != null) { if (Draws.Rock == Stone) { Draws.Rock = null; Outcrops.Painted = false; } Destroy(Stone); }
        }
    }
}
