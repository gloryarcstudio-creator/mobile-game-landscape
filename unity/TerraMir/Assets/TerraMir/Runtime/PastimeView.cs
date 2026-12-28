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
        Material mat; public Mesh Tube => tube; DecorView wares; bool told;
        readonly Matrix4x4[] billetM = new Matrix4x4[12], halfM = new Matrix4x4[24], yokeM = new Matrix4x4[60];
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

            // step U1033: Core/Toolyard's axe, billet and telescope
            bool held = Handwork.On(View.Land); if (held && wares == null) wares = View.GetComponent<DecorView>(); Mesh hatchet = null, billet = null, half = null, glass = null, yoke = null; Material wood = null;
            bool made = held && wares != null && wares.Moving("chopaxe", out hatchet, out wood) && wares.Moving("choplog", out billet, out _) && wares.Moving("chophalf", out half, out _) && wares.Moving("spyglass", out glass, out _) && wares.Moving("scopeyoke", out yoke, out _);
            if (made && !told) { told = true; hatchet.name = axe.name; glass.name = tube.name; }      // the notebook knows them by the page's names

            int n = 0, whole = 0, split = 0;
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.Chop || f.RestC < 0 || n >= axeM.Length) continue;
                double v = Pastimes.ChopV(t, f.Ct), ang = Pastimes.Swing(v);
                if (made)
                {
                    decor.Pose(f.RestC, out double x, out double y, out double z, out double rot); var at = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one); float k = (float)Toolyard.Billet(v);
                    if (k > .01f) billetM[whole++] = at * Matrix4x4.TRS(new Vector3(0, (float)(Toolyard.BLOCK + Toolyard.LOG_HIGH / 2 * k), -(float)Toolyard.LOG_Z), Quaternion.identity, new Vector3(k, k, k));
                    foreach (int s in new[] { -1, 1 })
                    {
                        Toolyard.Half(v, s, out double hx, out double hy, out double turn, out double big); if (big < .01) continue;
                        halfM[split++] = at * Matrix4x4.TRS(new Vector3((float)hx, (float)hy, -(float)Toolyard.LOG_Z), Quaternion.AngleAxis((float)(turn * Mathf.Rad2Deg), Vector3.forward) * Quaternion.AngleAxis(s < 0 ? 180 : 0, Vector3.up), new Vector3((float)big, (float)big, (float)big));
                    }
                }
                axeM[n++] = Handwork.On(View.Land) ? FolkView.InHand(f, Handwork.Axe(f, t)) : FolkView.Body(f) * Matrix4x4.TRS(new Vector3(.07f, .3f, -.05f), Quaternion.AngleAxis(-(float)(ang * Mathf.Rad2Deg), Vector3.right), Vector3.one);
            }
            if (n > 0) Draws.Instanced(made ? hatchet : axe, 0, made ? wood : mat, axeM, n, null, ShadowCastingMode.On, true);
            if (whole > 0) Draws.Instanced(billet, 0, wood, billetM, whole, null, ShadowCastingMode.On, true); if (split > 0) Draws.Instanced(half, 0, wood, halfM, split, null, ShadowCastingMode.On, true);

            int a = 0;
            foreach (int c in folk.CellsOf(Folk.T_CHOP))
            {
                if (View.Lands.Hidden(c) || pt.Busy(c) || a >= stuckM.Length) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                stuckM[a] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
                if (made) stuckM[a] *= Matrix4x4.TRS(new Vector3((float)Herds.STUCK[0], (float)Herds.STUCK[1], -(float)Herds.STUCK[2]), Quaternion.AngleAxis(-(float)(Herds.STUCK[3] * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(180, Vector3.forward), Vector3.one);
                a++;
            }
            if (a > 0) Draws.Instanced(made ? hatchet : stuck, 0, made ? wood : mat, stuckM, a, null, ShadowCastingMode.On, true);

            int m = 0;
            foreach (int c in folk.CellsOf(Folk.T_TELESCOPE))
            {
                if (View.Lands.Hidden(c) || m >= tubeM.Length) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                double p = -.3, yw = 0;
                if (pt.TelA.TryGetValue(c, out var ta)) { p = ta[0]; yw = ta[1]; }
                var hinge = Matrix4x4.TRS(new Vector3(0, .37f, 0), Turn(yw) * Quaternion.AngleAxis(-(float)(p * Mathf.Rad2Deg), Vector3.right), Vector3.one);
                var stand = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one); yokeM[m] = stand * Matrix4x4.TRS(new Vector3(0, .37f, 0), Turn(yw), Vector3.one);
                tubeM[m++] = stand * hinge;
            }
            if (m > 0) Draws.Instanced(made ? glass : tube, 0, made ? wood : mat, tubeM, m, null, ShadowCastingMode.On, true);
            if (m > 0 && made) Draws.Instanced(yoke, 0, wood, yokeM, m, null, ShadowCastingMode.On, true);
        }
    }
}
