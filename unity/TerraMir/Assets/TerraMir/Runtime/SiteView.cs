// Draws the buildings the player adds (step U11) and their upgraded levels (U16): a building site rises from the ground as the residents work
// (scale y .1 + .9 × progress, with the scaffold around it), and gives a little jump when it is finished (pops).
// Also the see-through green or red outline of the place being chosen (ghostHouse). The meshes are the
// prototype's own (GEO.bay_cottage1_v0..2, GEO.lumber, GEO.gather, GEO.pier, scaffoldGeo), flat shaded like matFlat.
// The pier (U18) turns to the open water beside it, as pierLayout() turns it (rotation.y, mirrored here).
// The hall and the ruins of a new game are drawn by BuildingView.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SiteView : MonoBehaviour
    {
        public LandView View;
        readonly Dictionary<string, Mesh> meshes = new Dictionary<string, Mesh>();
        Material mat, ghostMat;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // the place being chosen; Kind is null when there is none
        public string GhostKind; public int GhostI, GhostJ; public bool GhostOk;

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/meshes");
            var smooth = Shader.Find("TerraMir/Smooth");
            var blob = Shader.Find("TerraMir/Blob");
            if (json == null || smooth == null || blob == null) { Debug.LogError("TerraMir: meshes.json or the Smooth/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in JsonUtility.FromJson<MeshSet>(json.text).meshes)
                if (d.name.StartsWith("bld_") || d.name == "scaffold") meshes[d.name] = Flat(d, gamma);
            foreach (var n in new[] { "bld_house_v0", "bld_house_v1", "bld_house_v2", "bld_house2_v0", "bld_house2_v1", "bld_house2_v2", "bld_lumber", "bld_gather", "bld_lumber2", "bld_gather2", "bld_pier", "scaffold" })
                if (!meshes.ContainsKey(n)) { Debug.LogError("TerraMir: meshes.json has no mesh " + n); enabled = false; return; }
            mat = new Material(smooth);
            ghostMat = new Material(blob);   // MeshBasicMaterial, transparent, opacity .62, no depth writes
        }

        // a non-indexed three.js mesh -> Unity, z mirrored, one normal per triangle (flatShading)
        static Mesh Flat(MeshData d, bool gamma)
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
            var m = new Mesh { name = "Site " + d.name };
            if (n > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.colors = col; m.normals = nr; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        static string MeshName(string t, int i, int j, int lvl = 1) => Construction.MeshName(t, i, j, lvl);

        // bldWorld(i, j, h)
        static Vector3 Corner(int i, int j, double level)
        {
            double x = i + 1, z = j + 1;
            return LandView.ToWorld(x + TerraMath.Wdx(x, z), level * LandShape.STEP, z + TerraMath.Wdz(x, z));   // levelY(h)
        }

        void Update()
        {
            var sites = View.Sites; var land = View.Land;
            float dt = Mathf.Min(Time.deltaTime, .05f);
            for (int q = View.StartBuildings; q < sites.List.Count; q++)
            {
                var b = sites.List[q];
                if (!meshes.TryGetValue(MeshName(b.T, b.I, b.J, b.Lvl), out var mesh) && !meshes.TryGetValue(MeshName(b.T, b.I, b.J), out mesh)) continue;
                var at = Corner(b.I, b.J, land.Heights[land.Idx(b.I, b.J)]);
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
                Graphics.DrawMesh(mesh, Matrix4x4.TRS(at, Turn(b.T, b.I, b.J), scale), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (!b.Done)
                {
                    var sc = Construction.Big(b.T) ? new Vector3(2.1f, 1.4f, 2.6f) : Vector3.one;
                    Graphics.DrawMesh(meshes["scaffold"], Matrix4x4.TRS(at, Quaternion.identity, sc), mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
            }

            // setHouse: the outline stands at the highest of its four cells, at least 1.6 levels up
            if (GhostKind != null && meshes.TryGetValue(MeshName(GhostKind, GhostI, GhostJ), out var gm))
            {
                int i = GhostI, j = GhostJ;
                double h = System.Math.Max(System.Math.Max(land.Heights[land.Idx(i, j)], land.Heights[land.Idx(i + 1, j)]),
                                           System.Math.Max(land.Heights[land.Idx(i, j + 1)], land.Heights[land.Idx(i + 1, j + 1)]));
                h = System.Math.Max(h, 1.6);
                var c = Lin(GhostOk ? 0x8be28a : 0xff7d63); c.a = .62f;
                ghostMat.SetVector(ColorId, c);
                Graphics.DrawMesh(gm, Matrix4x4.TRS(Corner(i, j, h), Turn(GhostKind, i, j), Vector3.one), ghostMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }

        // m.rotation.y = pierLayout(b).angle for the pier; three.js turns the other way round once z is mirrored
        Quaternion Turn(string t, int i, int j)
        {
            if (t != "pier") return Quaternion.identity;
            View.Sites.PierBerth(i, j, out double a);
            return Quaternion.Euler(0, -(float)(a * Mathf.Rad2Deg), 0);
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;
    }
}
