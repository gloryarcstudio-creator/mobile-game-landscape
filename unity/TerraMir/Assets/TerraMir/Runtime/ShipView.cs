// Draws the shipyard's ship (step U87) with Core/Voyage, from shipmesh.bytes (the prototype's voyMesh): while a voyage is
// under way it floats on the water at the ship's place, 1.35 times its size, turned the way it sails, bobbing and
// rocking a little. Step U91: the trade ship (shipMesh, 1.25 times its size) with Core/TradeShip, bobbing and rocking on
// its own clocks, and while it waits at the pier the yellow marker (wishMesh, 1.2) turning slowly and bobbing 1.95
// above the water. Step U749: both ships are built of planks and sails (Core/Vessels). The voyage and the trade ship run here each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class ShipView : MonoBehaviour
    {
        public LandView View;

        Mesh ship, trade, mark;
        Material mat;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/shipmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: shipmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "ship") ship = BuildingView.Vessel(b.Type, gamma) ?? BuildingView.ToMesh(b, gamma);
                else if (b.Type == "trade") trade = BuildingView.Vessel(b.Type, gamma) ?? BuildingView.ToMesh(b, gamma);
                else if (b.Type == "mark") mark = BuildingView.ToMesh(b, gamma);
            }
            if (ship == null) { Debug.LogError("TerraMir: shipmesh.bytes lacks the ship"); enabled = false; return; }
            mat = new Material(smooth);
        }

        void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, .1f);
            double t = Time.time;
            var v = View.Voyage;
            if (v != null)
            {
                v.Update(dt);
                if (v.St != "none")
                {
                    // rotation.set(roll, rot, pitch) in three.js's XYZ order, mirrored in z
                    var q = Quaternion.AngleAxis(-(float)(Voyage.Roll(t) * Mathf.Rad2Deg), Vector3.right)
                          * Quaternion.AngleAxis(-(float)(v.Rot * Mathf.Rad2Deg), Vector3.up)
                          * Quaternion.AngleAxis((float)(Voyage.Pitch(t) * Mathf.Rad2Deg), Vector3.forward);
                    var m = Matrix4x4.TRS(LandView.ToWorld(v.X, Voyage.Bob(t), v.Z), q, Vector3.one * (float)Voyage.SCALE);
                    Draws.One(ship, m, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                }
            }

            // updateShip: the trade ship at its warped place, and the marker over it while it waits at the pier
            var s = View.Ship;
            if (s == null) return;
            s.Update(dt);
            if (trade == null || !s.Seen()) return;
            double px = s.X + TerraMath.Wdx(s.X, s.Z), pz = s.Z + TerraMath.Wdz(s.X, s.Z);
            var qs = Quaternion.AngleAxis(-(float)(TradeShip.Roll(t) * Mathf.Rad2Deg), Vector3.right)
                   * Quaternion.AngleAxis(-(float)(s.Rot * Mathf.Rad2Deg), Vector3.up)
                   * Quaternion.AngleAxis((float)(TradeShip.Pitch(t) * Mathf.Rad2Deg), Vector3.forward);
            Draws.One(trade, Matrix4x4.TRS(LandView.ToWorld(px, TradeShip.Bob(t), pz), qs, Vector3.one * (float)TradeShip.SCALE), mat, 0, null, 0, null, ShadowCastingMode.On, true);
            if (s.St == "dock" && mark != null && !View.Photo && !View.Quiet && !View.Signs)
            {
                var qm = Quaternion.AngleAxis(-(float)(t * .8 * Mathf.Rad2Deg), Vector3.up);
                Draws.One(mark, Matrix4x4.TRS(LandView.ToWorld(px, LandShape.WATER + 1.95 + System.Math.Sin(t * 2.2) * .08, pz), qm, Vector3.one * 1.2f), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }
    }
}
