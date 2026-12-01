// Draws the decorations (step U42) as refreshObjects places them: each one's whole look from decormesh.bytes (exported from
// the prototype's DECOR_MESH; the parts that move there stand still here for now) on its cell at the ground's height,
// turned by decRot; a fence is a post with a rail to each neighbouring fence. Flat shaded like matFlat, GPU instanced.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class DecorView : MonoBehaviour
    {
        public LandView View;

        sealed class Kind { public Mesh Mesh; public readonly List<Matrix4x4> Mats = new List<Matrix4x4>(); }
        readonly Dictionary<int, Kind> kinds = new Dictionary<int, Kind>();   // by obj type, and -1 for the fence's rail
        readonly Matrix4x4[] batch = new Matrix4x4[1023];
        Material mat;
        int objSeen = -1, groundSeen = -1;

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            var bytes = Resources.Load<TextAsset>("TerraMir/decormesh");
            if (shader == null || bytes == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth or Resources/TerraMir/decormesh.bytes is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                int t = b.Type == "dec_rail" ? -1 : int.TryParse(b.Type.Substring(4), out int v) ? v : 0;
                if (t != 0) kinds[t] = new Kind { Mesh = BuildingView.ToMesh(b, gamma) };
            }
        }

        static Matrix4x4 At(double x, double y, double z, double rot, Vector3 scale) =>
            Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.Euler(0, -(float)(rot * Mathf.Rad2Deg), 0), scale);

        void Place()
        {
            foreach (var k in kinds.Values) k.Mats.Clear();
            var land = View.Land; var decor = View.Decor;
            kinds.TryGetValue(-1, out var rail);
            for (int c = 0; c < land.N; c++)
            {
                int t = land.Obj[c];
                if (t < 10 || !kinds.TryGetValue(t, out var k)) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                if (t == 14)
                {
                    k.Mats.Add(At(x, y, z, 0, Vector3.one));
                    if (rail != null) foreach (var r in decor.Rails(c)) rail.Mats.Add(At(x, y, z, r[0], new Vector3((float)r[1], 1, 1)));
                }
                else k.Mats.Add(At(x, y, z, rot, Vector3.one));
            }
        }

        void LateUpdate()
        {
            if (View.Land.ObjVersion != objSeen || View.GroundVersion != groundSeen)
            { objSeen = View.Land.ObjVersion; groundSeen = View.GroundVersion; Place(); }
            foreach (var k in kinds.Values)
                for (int a = 0; a < k.Mats.Count; a += batch.Length)
                {
                    int m = Mathf.Min(batch.Length, k.Mats.Count - a);
                    k.Mats.CopyTo(a, batch, 0, m);
                    Graphics.DrawMeshInstanced(k.Mesh, 0, mat, batch, m, null, ShadowCastingMode.On, true);
                }
        }
    }
}
