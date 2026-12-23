// Draws the puppet theatre (step U64) with Core/Puppets, from puppetmesh.bytes: Petrushka (pupAM) and the bear (pupBM)
// over the booth's screen, risen while someone plays and sinking after, as Puppets.Pose places them for the scene. It
// runs the shows on each frame; the player's and the watchers' part is in Puppets.PupFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class PuppetView : MonoBehaviour
    {
        public LandView View;

        Mesh petrushka, bear;
        Material mat;
        readonly Matrix4x4[] aM = new Matrix4x4[60], bM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/puppetmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: puppetmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "petrushka") petrushka = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "bear") { bear = BuildingView.ToMesh(b, gamma); bear.name = "Building puppet_bear"; }   // a name of its own (step U642, Core/Notebook)
            }
            if (petrushka == null || bear == null) { Debug.LogError("TerraMir: puppetmesh.bytes lacks Petrushka or the bear"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        // put61: a point on the booth, turned (yaw) and nodding (pitch)
        static Matrix4x4 On(Matrix4x4 w, double x, double y, double yaw, double pitch) =>
            w * Matrix4x4.TRS(new Vector3((float)x, (float)y, 0), Turn(yaw) * AboutX(pitch), Vector3.one);

        void LateUpdate()
        {
            var folk = View.Folk; var pp = View.Puppets; var decor = View.Decor;
            if (folk == null || pp == null || decor == null) return;
            pp.Update(Mathf.Min(Time.deltaTime, .05f));
            double t = Time.time;

            int n = 0;
            foreach (int c in folk.CellsOf(Folk.T_PUPPETS))
            {
                if (View.Lands.Hidden(c) || n >= aM.Length || !pp.PupS.TryGetValue(c, out var S) || S.Up <= .001) continue;
                decor.Pose(c, out double px, out double py, out double pz, out double rot);
                var w = Matrix4x4.TRS(LandView.ToWorld(px, py, pz), Turn(rot), Vector3.one);
                Puppets.Pose(S, t, out double xa, out double ya, out double ra, out double pa, out double xb, out double yb, out double rb, out double pb, out double lift);
                aM[n] = On(w, xa, lift + ya, ra, pa); bM[n] = On(w, xb, lift + yb, rb, pb); n++;
            }
            if (n > 0)
            {
                Draws.Instanced(petrushka, 0, mat, aM, n, null, ShadowCastingMode.On, true);
                Draws.Instanced(bear, 0, mat, bM, n, null, ShadowCastingMode.On, true);
            }
        }
    }
}
