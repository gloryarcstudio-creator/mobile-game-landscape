// Draws the moving parts of the pastimes (step U51) with Core/Pastimes, from pastimemesh.bytes: the axe in each chopper's
// hands (axeM: on the resident's matrix, .3 up, .07 to the side, .05 forward, turned about x by its swing), the axe stuck
// in each chopping block no one uses (axeStuck), and each telescope's tube (telM: .37 above the stand, turned round and
// tilted up as telA says). Flat shaded like matFlat, GPU instanced.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class PastimeView : MonoBehaviour
    {
        public LandView View;

        Mesh axe, stuck, tube;
        Material mat; public Mesh Tube => tube;
        readonly Matrix4x4[] axeM = new Matrix4x4[12], stuckM = new Matrix4x4[60], tubeM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/pastimemesh");
            var shader = Shader.Find("TerraMir/Smooth");
            if (bytes == null || shader == null) { Debug.LogError("TerraMir: pastimemesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "axe") axe = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "axe_stuck") stuck = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "tube") { BuildingView.Living = true; tube = BuildingView.ToMesh(b, gamma); BuildingView.Living = false; }   // step U778 (Core/Ornaments)
            }
            if (axe == null || stuck == null || tube == null) { Debug.LogError("TerraMir: pastimemesh.bytes lacks the axe or the tube"); enabled = false; return; }
            mat = new Material(shader) { enableInstancing = true };
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);

        void LateUpdate()
        {
            var folk = View.Folk; var pt = View.Pastimes; var decor = View.Decor;
            if (folk == null || pt == null || decor == null) return;
            double t = Time.time;
            pt.UpdateChops(t);
            pt.UpdateTelescopes(Mathf.Min(Time.deltaTime, .05f), t, EveningView.Eve);

            int n = 0;
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.Chop || f.RestC < 0 || n >= axeM.Length) continue;
                double ang = Pastimes.Swing(Pastimes.ChopV(t, f.Ct));
                axeM[n++] = Handwork.On(View.Land) ? FolkView.InHand(f, Handwork.Axe(f, t)) : FolkView.Body(f) * Matrix4x4.TRS(new Vector3(.07f, .3f, -.05f), Quaternion.AngleAxis(-(float)(ang * Mathf.Rad2Deg), Vector3.right), Vector3.one);
            }
            if (n > 0) Draws.Instanced(axe, 0, mat, axeM, n, null, ShadowCastingMode.On, true);

            int a = 0;
            foreach (int c in folk.CellsOf(Folk.T_CHOP))
            {
                if (View.Lands.Hidden(c) || pt.Busy(c) || a >= stuckM.Length) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                stuckM[a++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
            }
            if (a > 0) Draws.Instanced(stuck, 0, mat, stuckM, a, null, ShadowCastingMode.On, true);

            int m = 0;
            foreach (int c in folk.CellsOf(Folk.T_TELESCOPE))
            {
                if (View.Lands.Hidden(c) || m >= tubeM.Length) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                double p = -.3, yw = 0;
                if (pt.TelA.TryGetValue(c, out var ta)) { p = ta[0]; yw = ta[1]; }
                var hinge = Matrix4x4.TRS(new Vector3(0, .37f, 0), Turn(yw) * Quaternion.AngleAxis(-(float)(p * Mathf.Rad2Deg), Vector3.right), Vector3.one);
                tubeM[m++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one) * hinge;
            }
            if (m > 0) Draws.Instanced(tube, 0, mat, tubeM, m, null, ShadowCastingMode.On, true);
        }
    }
}
