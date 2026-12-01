// Draws the hens by the farm (step U45): henMesh's look from critters.bytes (exported from the prototype), flat shaded
// like matFlat, GPU instanced, casting shadows. Each frame it moves them (Core/Hens, updateHens) and places each one as
// the prototype does: on the ground plus its hop, turned by rotation.y and bent forward by its peck (rotation.x).
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class HenView : MonoBehaviour
    {
        public LandView View;

        Mesh mesh;
        Material mat;
        readonly Matrix4x4[] mats = new Matrix4x4[Hens.N];

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            var bytes = Resources.Load<TextAsset>("TerraMir/critters");
            if (shader == null || bytes == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth or Resources/TerraMir/critters.bytes is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
                if (b.Type == "hen") mesh = BuildingView.ToMesh(b, gamma);
            if (mesh == null) { Debug.LogError("TerraMir: critters.bytes has no hen"); enabled = false; }
        }

        void Update()
        {
            var hens = View.Hens;
            if (hens == null) return;
            hens.Update(Mathf.Min(Time.deltaTime, .1f), Time.time);
            int n = 0;
            foreach (var h in hens.List)
            {
                if (h.B == null || !h.Ok) continue;
                hens.Pose(h, out double x, out double y, out double z);
                // three.js rotation (peck .7, rot, 0) in XYZ order; Unity's z is mirrored, so x and y turn the other way
                var q = Quaternion.AngleAxis(-(float)(h.Peck * .7) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)h.Rot * Mathf.Rad2Deg, Vector3.up);
                mats[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one);
            }
            if (n > 0) Graphics.DrawMeshInstanced(mesh, 0, mat, mats, n, null, ShadowCastingMode.On, true);
        }
    }
}
