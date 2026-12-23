// Draws the salute over the hall (step U636, Core/Salute) as the prototype's fwPts: every light an additive disc facing the camera, as large as a point of
// size .42 with glowTex shows under the prototype's 32° view, in its own colour and brightness, over everything but what stands nearer.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SaluteView : MonoBehaviour
    {
        public LandView View;
        public Camera Cam;

        Mesh light; Material mat; MaterialPropertyBlock props; Vector4[] cols;
        readonly Matrix4x4[] lights = new Matrix4x4[Salute.N]; readonly Vector4[] tint = new Vector4[Salute.N];
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
            var shader = Shader.Find("TerraMir/Spark");
            if (shader == null) { Debug.LogError("TerraMir: the Spark shader is missing"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true, renderQueue = 3006 }; props = new MaterialPropertyBlock();   // fwPts.renderOrder 6
            light = FireView.Disc((float)Salute.SIZE * .1434f, 8);
            cols = new Vector4[Salute.Cols.Length];
            for (int k = 0; k < cols.Length; k++) { var c = Evening.Lin(Salute.Cols[k]); cols[k] = new Vector4((float)c[0], (float)c[1], (float)c[2], 1); }
        }

        void LateUpdate()
        {
            var s = View.Salute; var hall = View.Sites.Hall; var land = View.Land;
            if (s == null) return;
            double x = 0, y = 0, z = 0; bool up = hall != null && !View.Lands.Hidden(land.Idx(hall.I, hall.J));
            if (up) { x = hall.I + 1; z = hall.J + 1; x += TerraMath.Wdx(x, z); z += TerraMath.Wdz(hall.I + 1, z); y = LandShape.LevelY(land.Heights[land.Idx(hall.I, hall.J)]) + 1.9; }
            s.Update(Mathf.Min(Time.deltaTime, .05f), up, x, y, z);
            int n = Mathf.Min(s.Lights.Count, Salute.N); if (n == 0) return;
            var face = Cam != null ? Cam.transform.rotation : Quaternion.identity; double t = Time.time;
            for (int k = 0; k < n; k++)
            {
                var q = s.Lights[k]; lights[k] = Matrix4x4.TRS(LandView.ToWorld(q.X, q.Y, q.Z), face, Vector3.one); tint[k] = cols[q.C] * (float)s.Bright(k, t);
            }
            props.SetVectorArray(ColorId, tint);
            Graphics.DrawMeshInstanced(light, 0, mat, lights, n, props, ShadowCastingMode.Off, false);
        }
    }
}
