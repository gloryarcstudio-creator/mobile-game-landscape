// Draws the hens by the farm (step U45): henMesh's look from critters.bytes (exported from the prototype), flat shaded
// like matFlat, GPU instanced, casting shadows. Each frame it moves them (Core/Hens, updateHens) and places each one as
// the prototype does: on the ground plus its hop, turned by rotation.y and bent forward by its peck (rotation.x).
// Step U46: the rooster at each of those farms (Core/Roosters), 1.15 times the size, without shadows, with its two
// wings hinged at its shoulders; it crows at dawn and now and then by day, toward the camera.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class HenView : MonoBehaviour
    {
        public LandView View;
        public CameraRig Rig;   // where the view is (cam.tx, cam.tz, cam.dist): the rooster nearest it crows

        Mesh mesh, roMesh, wingMesh;
        Material mat;
        readonly Matrix4x4[] mats = new Matrix4x4[Hens.N], roM = new Matrix4x4[Roosters.N], wingM = new Matrix4x4[2 * Roosters.N];

        void Start()
        {
            var shader = Shader.Find("TerraMir/Smooth");
            var bytes = Resources.Load<TextAsset>("TerraMir/critters");
            if (shader == null || bytes == null) { Debug.LogError("TerraMir: shader TerraMir/Smooth or Resources/TerraMir/critters.bytes is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "hen") mesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rooster") roMesh = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rooster_wing") wingMesh = BuildingView.ToMesh(b, gamma);
            }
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
            Roost();
        }

        // updateRooster102's drawing: rotation (.6 pitch, rot, 0), scale 1.15; each wing = body × (±.08, .165, -.005) × rotZ(±wing)
        void Roost()
        {
            var roos = View.Roosters;
            if (roos == null || roMesh == null || Rig == null) return;
            roos.Update(Mathf.Min(Time.deltaTime, .1f), Time.time, EveningView.Eve, Rig.tx, Rig.tz, Rig.dist);
            int r = 0, wn = 0;
            foreach (var h in roos.List)
            {
                if (h.B == null || !h.Ok) continue;
                roos.Pose(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)(h.Pitch * .6) * Mathf.Rad2Deg, Vector3.right) * Quaternion.AngleAxis(-(float)h.Rot * Mathf.Rad2Deg, Vector3.up);
                var body = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)Roosters.SCALE);
                roM[r++] = body;
                for (int sg = 1; sg >= -1; sg -= 2)   // z mirrored: the hinge's -.005 becomes +.005; rotation.z stays
                    wingM[wn++] = body * Matrix4x4.TRS(new Vector3(sg * .08f, .165f, .005f), Quaternion.AngleAxis(sg * (float)h.Wing * Mathf.Rad2Deg, Vector3.forward), Vector3.one);
            }
            if (r == 0) return;
            Graphics.DrawMeshInstanced(roMesh, 0, mat, roM, r, null, ShadowCastingMode.Off, true);
            if (wingMesh != null) Graphics.DrawMeshInstanced(wingMesh, 0, mat, wingM, wn, null, ShadowCastingMode.Off, true);
        }
    }
}
