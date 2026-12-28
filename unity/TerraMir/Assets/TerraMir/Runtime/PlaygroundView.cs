// Draws the playground's moving parts (step U74) from playmesh.bytes: the carousel's top with its four horses turning on
// the post (updateCarousels: carAng) and the seesaw's beam on its stand, tipped as Kids.UpdateSeesaws has it.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class PlaygroundView : MonoBehaviour
    {
        public LandView View;

        Mesh top, beam; DecorView looks;
        Material mat;
        internal Mesh Top => top; internal Mesh Beam => beam;   // for the catalogue's pictures (step U697)
        readonly Matrix4x4[] topM = new Matrix4x4[60], beamM = new Matrix4x4[60];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/playmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: playmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "cartop") { BuildingView.Living = true; top = BuildingView.ToMesh(b, gamma); BuildingView.Living = false; }   // step U779 (Core/Trinkets)
                else if (b.Type == "sawbeam") beam = BuildingView.ToMesh(b, gamma);
            }
            if (top == null || beam == null) { Debug.LogError("TerraMir: playmesh.bytes lacks the carousel top or the seesaw beam"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);        // three.js rotation.y
        static Quaternion AboutZ(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg), Vector3.forward);  // three.js rotation.z

        void LateUpdate()
        {
            var folk = View.Folk; var kids = View.Kids; var decor = View.Decor;
            if (folk == null || kids == null || decor == null) return;
            double t = Time.time;
            int n = 0;
            foreach (int c in folk.CellsOf(Kids.T_CAROUSEL))
            {
                if (n >= topM.Length) break;
                decor.Pose(c, out double x, out double y, out double z, out double _);
                topM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(Kids.CarAng(c, View.Land.W, t)), Vector3.one);
            }
            if (n > 0) Draws.Instanced(top, 0, mat, topM, n, null, ShadowCastingMode.On, true);
            n = 0;
            foreach (int c in folk.CellsOf(Kids.T_SEESAW))
            {
                if (n >= beamM.Length) break;
                if (View.Lands.Hidden(c)) continue;
                decor.Pose(c, out double x, out double y, out double z, out double rot);
                double th = kids.SawTh.TryGetValue(c, out double v) ? v : 0;
                beamM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y + .22, z), Turn(rot) * AboutZ(th), Vector3.one);
            }
            if (n == 0) return; if (looks == null) looks = View.GetComponent<DecorView>();
            Mesh plank = null; Material with = null; if (looks == null || !looks.Moving("sawplank", out plank, out with)) { plank = beam; with = mat; }      // step U1024
            Draws.Instanced(plank, 0, with, beamM, n, null, ShadowCastingMode.On, true);
        }
    }
}
