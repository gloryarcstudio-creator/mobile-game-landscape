// Draws the rides (step U76) with Core/Rides, from ridemesh.bytes: the rocking horse rolling on its rockers about a point
// half a unit up (decW58 · T(0, .5, .5a) · Rx(a) · T(0, -.5, 0)) and the swing boat swinging from its bar .96 up
// (decW58 · T(0, .96, 0) · Rx(a)). Kids.Update moves them.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class RidesView : MonoBehaviour
    {
        public LandView View;

        DecorView looks; Mesh horse, boat; public Mesh Horse => horse;
        Material mat;
        readonly Matrix4x4[] horseM = new Matrix4x4[60], boatM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/ridemesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: ridemesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "horse") { b.Type = "rockhorse"; BuildingView.Living = true; horse = BuildingView.ToMesh(b, gamma); BuildingView.Living = false; }   // step U778 (Core/Ornaments)
                else if (b.Type == "boat") boat = BuildingView.ToMesh(b, gamma);
            }
            if (horse == null || boat == null) { Debug.LogError("TerraMir: ridemesh.bytes lacks the rocking horse or the swing boat"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);        // three.js rotation.y
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        static Matrix4x4 W58(Decor decor, int c)
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
        }

        void LateUpdate()
        {
            var folk = View.Folk; var rides = View.Rides; var decor = View.Decor;
            if (folk == null || rides == null || decor == null) return;
            int n = 0;
            foreach (int c in folk.CellsOf(Rides.T_HORSE))
            {
                if (n >= horseM.Length) break;
                if (View.Lands.Hidden(c) || !rides.Horses.TryGetValue(c, out var s)) continue;
                float a = (float)s.Ang;
                horseM[n++] = W58(decor, c) * Matrix4x4.TRS(new Vector3(0, .5f, -.5f * a), AboutX(a), Vector3.one) * Matrix4x4.Translate(new Vector3(0, -.5f, 0));
            }
            if (n > 0) Draws.Instanced(horse, 0, mat, horseM, n, null, ShadowCastingMode.On, true);
            n = 0;
            foreach (int c in folk.CellsOf(Rides.T_SWINGBOAT))
            {
                if (n >= boatM.Length) break;
                if (View.Lands.Hidden(c) || !rides.Boats.TryGetValue(c, out var s)) continue;
                boatM[n++] = W58(decor, c) * Matrix4x4.TRS(new Vector3(0, .96f, 0), AboutX(s.Ang), Vector3.one);
            }
            if (n == 0) return; if (looks == null) looks = View.GetComponent<DecorView>();
            Mesh made = null; Material with = null; if (looks == null || !looks.Moving("swingboat", out made, out with)) { made = boat; with = mat; }      // step U1024
            Draws.Instanced(made, 0, with, boatM, n, null, ShadowCastingMode.On, true);
        }
    }
}
