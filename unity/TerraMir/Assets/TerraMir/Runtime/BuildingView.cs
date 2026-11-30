// Draws the buildings of a new game (step U6): the hall and the old ruins, with the prototype's own meshes,
// and the harbour from Glory's Terra-Mir file (step U7: quays, fishing huts, boats where they rest at start).
// They are flat shaded like matFlat: every triangle gets its own face normal. A ruin on one of the lands 1..8
// stays hidden until that land opens, as in the prototype (the other ruins are simply under the clouds).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BuildingView : MonoBehaviour
    {
        public LandView View;
        readonly List<(BuildingMesh b, GameObject go)> shown = new List<(BuildingMesh, GameObject)>();
        public readonly List<BuildingMesh> Buildings = new List<BuildingMesh>();   // the hall and the ruins, without the harbour

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            if (shader == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth not found"); enabled = false; return; }
            var mat = new Material(shader);
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            var all = new List<BuildingMesh>();
            foreach (var file in new[] { "buildings", "harbour" })
            {
                var bytes = Resources.Load<TextAsset>("TerraMir/" + file);
                if (bytes == null) { Debug.LogError("TerraMir: Resources/TerraMir/" + file + ".bytes is missing"); continue; }
                all.AddRange(BuildingMesh.Read(bytes.bytes));
            }
            foreach (var b in all) if (b.I >= 0) Buildings.Add(b);
            foreach (var b in all)
            {
                var go = new GameObject("Building " + b.Type);
                go.transform.SetParent(transform, false);
                go.AddComponent<MeshFilter>().sharedMesh = ToMesh(b, gamma);
                var mr = go.AddComponent<MeshRenderer>();
                mr.sharedMaterial = mat; mr.shadowCastingMode = ShadowCastingMode.On; mr.receiveShadows = true;
                shown.Add((b, go));
            }
            UpdateVisible();
        }

        // world positions baked in, z mirrored, triangle order turned round, one normal per triangle
        public static Mesh ToMesh(BuildingMesh b, bool gamma)
        {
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
            var m = new Mesh { name = "Building " + b.Type };
            if (n > 65535) m.indexFormat = IndexFormat.UInt32;
            m.vertices = v; m.normals = nr; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        void UpdateVisible()
        {
            foreach (var (b, go) in shown)
            {
                bool on = BuildingMesh.Shown(View.Land, View.Lands, b);
                if (go.activeSelf != on) go.SetActive(on);
            }
        }

        void Update() => UpdateVisible();
    }
}
