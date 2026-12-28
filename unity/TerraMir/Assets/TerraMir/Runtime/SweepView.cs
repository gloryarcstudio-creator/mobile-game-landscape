// Draws the well sweep (step U58) with Core/Sweep, from sweepmesh.bytes: on each sweep the long pole with its
// counterweight (swM) tilting about the top of the post, and the rope with the bucket (swRopeM) hanging from the pole's
// end and swaying a little in the wind. It also lets the drops spilled from the bucket fall (Core/Drops) and draws them
// (rbDropP: light blue points .07 across, about .01 world units under the 32° view, nearly opaque), facing the camera.
// The resident's work is in Sweep.ShdFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SweepView : MonoBehaviour
    {
        public LandView View;
        public Camera Cam;

        Mesh pole, rope, drop;
        Material mat, dropMat;
        readonly Matrix4x4[] poleM = new Matrix4x4[60], ropeM = new Matrix4x4[60], dropM = new Matrix4x4[Drops.RBD];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/sweepmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var blob = Shader.Find("TerraMir/Blob");
            if (bytes == null || smooth == null || blob == null) { Debug.LogError("TerraMir: sweepmesh.bytes or the Smooth/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "pole") pole = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rope") rope = BuildingView.ToMesh(b, gamma);
            }
            if (pole == null || rope == null) { Debug.LogError("TerraMir: sweepmesh.bytes lacks the pole or the rope"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            dropMat = new Material(blob) { enableInstancing = true, renderQueue = 3004 };
            var l = Evening.Lin(Drops.COLOR);
            dropMat.SetVector("_Color", new Vector4((float)l[0], (float)l[1], (float)l[2], .9f));
            drop = FireView.Disc(.01f, 6);
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x
        static Quaternion AboutZ(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg), Vector3.forward);  // three.js rotation.z

        DecorView wares; bool told;
        void LateUpdate()
        {
            var folk = View.Folk; var sw = View.Sweep; var decor = View.Decor;
            if (folk == null || sw == null || decor == null) return;
            float dt = Mathf.Min(Time.deltaTime, .05f);
            double t = Time.time, wind = View.Tables != null ? View.Tables.Wind.S : .5;
            sw.Update(dt);
            View.Drops.Update(dt);

            int n = 0;
            foreach (int c in folk.CellsOf(Folk.T_SWEEP))
            {
                if (View.Lands.Hidden(c) || n >= poleM.Length) continue;
                var S = sw.Get(c);
                decor.Pose(c, out _, out _, out _, out double rot);
                decor.Local(c, Sweep.SH_PIV[0], Sweep.SH_PIV[1], Sweep.SH_PIV[2], out double x, out double y, out double z);
                poleM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * AboutX(-S.Th), Vector3.one);
                Sweep.Tip(S.Th, out double ty, out double tz);
                decor.Local(c, 0, ty, tz, out x, out y, out z);
                ropeM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * AboutZ(Sweep.RopeSway(t, c, wind)), Vector3.one);
            }
            if (Handwork.On(View.Land) && wares == null) wares = View.GetComponent<DecorView>(); Mesh beam = null, line = null; Material wood = null; bool made = wares != null && wares.Moving("wellsweep", out beam, out wood) && wares.Moving("wellrope", out line, out _); if (made && !told) { told = true; beam.name = pole.name; line.name = rope.name; }      // step U1032: Core/Wellyard
            if (n > 0)
            {
                Draws.Instanced(made ? beam : pole, 0, made ? wood : mat, poleM, n, null, ShadowCastingMode.On, true);
                Draws.Instanced(made ? line : rope, 0, made ? wood : mat, ropeM, n, null, ShadowCastingMode.On, true);
            }

            var face = Cam != null ? Cam.transform.rotation : Quaternion.identity;
            int k = 0;
            foreach (var p in View.Drops.List)
            {
                if (k >= dropM.Length) break;
                dropM[k++] = Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), face, Vector3.one);
            }
            if (k > 0) Draws.Instanced(drop, 0, dropMat, dropM, k, null, ShadowCastingMode.Off, false);
        }
    }
}
