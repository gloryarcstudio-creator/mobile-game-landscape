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

        void Awake()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/village455");
            var shader = Shader.Find("TerraMir/Village");
            var atlas = Resources.Load<Texture2D>("TerraMir/Textures/VillageSurfaces");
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
                    int indexCount = indexed ? rd.ReadInt32() : n;
                    var pos = new Vector3[n]; var normals = new Vector3[n]; var uv = new Vector2[n];
                    var colors = new Color[n]; var triangles = new int[indexCount];
                    for (int j = 0; j < n; j++)
                    {
                        pos[j] = new Vector3(rd.ReadSingle(), rd.ReadSingle(), -rd.ReadSingle());
                        normals[j] = new Vector3(rd.ReadSingle(), rd.ReadSingle(), -rd.ReadSingle());
                        uv[j] = new Vector2(rd.ReadSingle(), rd.ReadSingle());
                        var rgb = new Color(rd.ReadSingle(), rd.ReadSingle(), rd.ReadSingle(), 1);
                        bool glass = Evening.Glass(rgb.r, rgb.g, rgb.b);
                        colors[j] = QualitySettings.activeColorSpace == ColorSpace.Linear ? rgb.linear : rgb;
                        if (glass) colors[j].a = 0;   // Village.shader lights the panes in the evening (step U679)
                    }
                    for (int j = 0; j < indexCount; j += 3)
                    {
                        triangles[j] = indexed ? rd.ReadUInt16() : j;
                        triangles[j + 2] = indexed ? rd.ReadUInt16() : j + 1;
                        triangles[j + 1] = indexed ? rd.ReadUInt16() : j + 2;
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
            if (Surface != null) Destroy(Surface);
        }
    }
}
