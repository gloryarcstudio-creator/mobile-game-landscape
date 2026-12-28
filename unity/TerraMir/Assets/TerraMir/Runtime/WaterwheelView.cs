// Draws the water wheel (step U68) with Core/Waterwheel, from wheelmesh.bytes: the wheel turning about its hub at 0, .08,
// .62 on the decoration (wwM), and near the camera the drops falling from its paddles into the water (wwDropM: pale
// blue, without light, stretching as they fall). It turns the wheels on each frame; the watcher's part is in Core/Folk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class WaterwheelView : MonoBehaviour
    {
        public LandView View;

        Mesh wheel, drop;
        Material mat, dropMat;
        DecorView wares; bool told;
        readonly Matrix4x4[] wheelM = new Matrix4x4[60], dropM = new Matrix4x4[48];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/wheelmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var unlit = Shader.Find("TerraMir/Unlit");
            if (bytes == null || smooth == null || unlit == null) { Debug.LogError("TerraMir: wheelmesh.bytes or the Smooth/Unlit shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "wheel") wheel = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "drop") drop = BuildingView.ToMesh(b, gamma);
            }
            if (wheel == null || drop == null) { Debug.LogError("TerraMir: wheelmesh.bytes lacks the wheel or the drop"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            dropMat = new Material(unlit) { enableInstancing = true };
            var l = Evening.Lin(0xdff4ff);
            dropMat.SetVector("_Color", new Vector4((float)l[0], (float)l[1], (float)l[2], 1));
        }

        static Quaternion AboutZ(double a) => Quaternion.AngleAxis((float)(a * Mathf.Rad2Deg), Vector3.forward);  // three.js rotation.z

        static Matrix4x4 Base(Decor decor, int c)
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), Vector3.one);
        }

        void LateUpdate()
        {
            var folk = View.Folk; var ww = View.Waterwheel; var decor = View.Decor;
            if (folk == null || ww == null || decor == null) return;
            ww.Update(Mathf.Min(Time.deltaTime, .05f));
            double t = Time.time, wy = Waterwheel.WaterY(t);
            int n = 0, nd = 0;
            foreach (int c in folk.CellsOf(Folk.T_WATERWHEEL))
            {
                if (View.Lands.Hidden(c) || n >= wheelM.Length) continue;
                var B = Base(decor, c);
                wheelM[n++] = B * Matrix4x4.TRS(new Vector3(0, (float)Waterwheel.HUB_Y, -(float)Waterwheel.HUB_Z), AboutZ(ww.Get(c).Ang), Vector3.one);
                if (!ww.Drips(c)) continue;
                double wl = wy - View.Land.CurY[c];
                for (int k = 0; k < 8 && nd < dropM.Length; k++)
                {
                    if (!Waterwheel.Drop(k, t, wl, out double x, out double y, out double z, out double p)) continue;
                    dropM[nd++] = B * Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.identity, new Vector3((float)(1 - p * .5), (float)(1 + p), (float)(1 - p * .5)));
                }
            }
            // step U1037: the wheel of Core/Farmyard, under the name of the page's for the notebook
            Mesh made = null; Material wood = null; bool own = n > 0 && View.Land.ArtRevision >= 455 && (wares != null || (wares = View.GetComponent<DecorView>()) != null) && wares.Moving("millwheel", out made, out wood); if (own && !told) { told = true; made.name = wheel.name; }
            if (n > 0) Draws.Instanced(own ? made : wheel, 0, own ? wood : mat, wheelM, n, null, ShadowCastingMode.On, true);
            if (nd > 0) Draws.Instanced(drop, 0, dropMat, dropM, nd, null, ShadowCastingMode.Off, false);
        }
    }
}
