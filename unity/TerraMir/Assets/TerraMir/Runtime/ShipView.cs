// Draws the shipyard's ship (step U87) with Core/Voyage, from shipmesh.bytes (the prototype's voyMesh): while a voyage is
// under way it floats on the water at the ship's place, 1.35 times its size, turned the way it sails, bobbing and
// rocking a little. The voyage runs here each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class ShipView : MonoBehaviour
    {
        public LandView View;

        Mesh ship;
        Material mat;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/shipmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: shipmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes)) if (b.Type == "ship") ship = BuildingView.ToMesh(b, gamma);
            if (ship == null) { Debug.LogError("TerraMir: shipmesh.bytes lacks the ship"); enabled = false; return; }
            mat = new Material(smooth);
        }

        void LateUpdate()
        {
            var v = View.Voyage;
            if (v == null) return;
            v.Update(Mathf.Min(Time.deltaTime, .1f));
            if (v.St == "none") return;
            double t = Time.time;
            // rotation.set(roll, rot, pitch) in three.js's XYZ order, mirrored in z
            var q = Quaternion.AngleAxis(-(float)(Voyage.Roll(t) * Mathf.Rad2Deg), Vector3.right)
                  * Quaternion.AngleAxis(-(float)(v.Rot * Mathf.Rad2Deg), Vector3.up)
                  * Quaternion.AngleAxis((float)(Voyage.Pitch(t) * Mathf.Rad2Deg), Vector3.forward);
            var m = Matrix4x4.TRS(LandView.ToWorld(v.X, Voyage.Bob(t), v.Z), q, Vector3.one * (float)Voyage.SCALE);
            Graphics.DrawMesh(ship, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
        }
    }
}
