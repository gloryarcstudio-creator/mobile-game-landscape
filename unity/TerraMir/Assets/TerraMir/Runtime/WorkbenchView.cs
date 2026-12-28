// Draws the workbench (step U56) with Core/Workbench, from benchmesh.bytes: the plane on each bench (planeM), sliding
// along the board as the resident pushes it and lifted a little on the way back, and the curly shavings (shavM) flying
// off and lying under the bench. It moves the planes and the shavings on each frame; the resident's work is in
// Workbench.WbFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class WorkbenchView : MonoBehaviour
    {
        public LandView View;

        Mesh plane, shaving;
        Material mat;
        readonly Matrix4x4[] planeM = new Matrix4x4[60], shavM = new Matrix4x4[Workbench.MAX_SHAV];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/benchmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: benchmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "plane") plane = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shaving") shaving = BuildingView.ToMesh(b, gamma);
            }
            if (plane == null || shaving == null) { Debug.LogError("TerraMir: benchmesh.bytes lacks the plane or the shaving"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        DecorView wares; bool told;
        void LateUpdate()
        {
            var folk = View.Folk; var wb = View.Workbench; var decor = View.Decor;
            if (folk == null || wb == null || decor == null) return;
            wb.Update(Mathf.Min(Time.deltaTime, .05f)); bool held = Handwork.On(View.Land);      // step U1027
            if (held && wares == null) wares = View.GetComponent<DecorView>(); Mesh tool = null, curl = null; Material wood = null; bool made = held && wares != null && wares.Moving("benchplane", out tool, out wood) && wares.Moving("shavingcurl", out curl, out _); if (made && !told) { told = true; tool.name = plane.name; curl.name = shaving.name; }      // step U1031: Core/Distaff

            int n = 0;
            foreach (int c in folk.CellsOf(Folk.T_BENCHWORK))
            {
                if (View.Lands.Hidden(c) || n >= planeM.Length) continue;
                var P = wb.Get(c);
                decor.Pose(c, out _, out _, out _, out double rot);
                decor.Local(c, P.Px, (held ? Handwork.BENCH : .4925) + P.Py, held ? Handwork.PLANE_Z : .02, out double x, out double y, out double z);
                planeM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
            }
            if (n > 0) Draws.Instanced(made ? tool : plane, 0, made ? wood : mat, planeM, n, null, ShadowCastingMode.On, true);

            int k = 0;
            foreach (var p in wb.Shav)
            {
                if (k >= shavM.Length) break;
                shavM[k++] = Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), AboutX(p.Rx) * Turn(p.Ry), Vector3.one);   // Euler XYZ
            }
            if (k > 0) Draws.Instanced(made ? curl : shaving, 0, made ? wood : mat, shavM, k, null, ShadowCastingMode.Off, true);
        }
    }
}
