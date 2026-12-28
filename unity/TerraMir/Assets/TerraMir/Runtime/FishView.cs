// Draws the jumping fish and the splash rings (step U69) with Core/FishJumps, from fishmesh.bytes: each fish in the air
// along its arc, heading where it goes and tipping with it (fjMesh), and each ring on the water spreading and fading
// (ripples: white, see-through, no depth writes); the rod in the hands of each resident fishing from a jetty (rodMesh,
// step U70). It runs the fish on each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FishView : MonoBehaviour
    {
        public LandView View;

        Mesh fish, ring, rod;
        Material mat, ringMat;
        readonly Matrix4x4[] fishM = new Matrix4x4[FishJumps.FJ_N], rodM = new Matrix4x4[12];
        readonly System.Collections.Generic.List<Folk.Person> fishers = new System.Collections.Generic.List<Folk.Person>();
        MaterialPropertyBlock ringProps;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            ringProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/fishmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var blob = Shader.Find("TerraMir/Blob");
            if (bytes == null || smooth == null || blob == null) { Debug.LogError("TerraMir: fishmesh.bytes or the Smooth/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "fish") fish = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "ring") ring = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "rod") rod = BuildingView.ToMesh(b, gamma);
            }
            if (fish == null || ring == null || rod == null) { Debug.LogError("TerraMir: fishmesh.bytes lacks the fish, the ring or the rod"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            ringMat = new Material(blob) { renderQueue = 3002 };
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);       // three.js rotation.y
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        void LateUpdate()
        {
            var fj = View.FishJumps;
            if (fj == null) return;
            fj.Update(Mathf.Min(Time.deltaTime, .05f), Time.time);
            int n = 0;
            foreach (var q in fj.FishJ)
            {
                if (n >= fishM.Length) break;
                FishJumps.Pose(q, out double x, out double y, out double z, out double yaw, out double pitch);
                fishM[n++] = Matrix4x4.TRS(LandView.ToWorld(x + TerraMath.Wdx(x, z), y, z + TerraMath.Wdz(x, z)), Turn(yaw) * AboutX(pitch), Vector3.one);
            }
            if (n > 0) Draws.Instanced(fish, 0, mat, fishM, n, null, ShadowCastingMode.Off, false);
            if (View.Jetty != null)
            {
                View.Jetty.Fishers(fishers);
                for (int k = 0; k < fishers.Count; k++) rodM[k] = Handwork.On(View.Land) ? FolkView.InHand(fishers[k], Handwork.Rod) : FolkView.Body(fishers[k]);
                if (fishers.Count > 0 && !Lines(fishers.Count)) Draws.Instanced(rod, 0, mat, rodM, fishers.Count, null, ShadowCastingMode.On, true);
            }
            foreach (var r in fj.Ripples)
            {
                if (r.T >= FishJumps.RING_T) continue;
                ringProps.SetVector(ColorId, new Vector4(1, 1, 1, (float)FishJumps.RingAlpha(r)));
                Draws.One(ring, Matrix4x4.TRS(LandView.ToWorld(r.X, r.Y, r.Z), Quaternion.identity, Vector3.one * (float)FishJumps.RingScale(r)), ringMat, 0, null, 0, ringProps, ShadowCastingMode.Off, false);
            }
        }

        // step U1034: a rod with rings, its line down to a float that lies on the water and dips when a fish bites; false: the page's rod
        DecorView wares; readonly Matrix4x4[] lineM = new Matrix4x4[12], floatM = new Matrix4x4[12];
        bool Lines(int n)
        {
            if (!Handwork.On(View.Land) || (wares ??= View.GetComponent<DecorView>()) == null || !wares.Moving("fishrod", out var pole, out var wood) || !wares.Moving("fishline", out var line, out _) || !wares.Moving("fishfloat", out var cork, out _)) return false;
            for (int k = 0; k < n; k++)
            {
                Vector3 tip = rodM[k].MultiplyPoint3x4(new Vector3((float)Herds.ROD_TIP[0], (float)Herds.ROD_TIP[1], -(float)Herds.ROD_TIP[2])), at = rodM[k].MultiplyPoint3x4(new Vector3((float)Herds.ROD_TIP[0], 0, -(float)Jetty.AHEAD));
                at.y = (float)Jetty.Float(fishers[k], Time.time); var way = tip - at; float l = Mathf.Max(way.magnitude, 1e-4f); lineM[k] = Matrix4x4.TRS(at, Quaternion.FromToRotation(Vector3.up, way / l), new Vector3(1, l, 1)); floatM[k] = Matrix4x4.TRS(at, Quaternion.identity, Vector3.one);
            }
            Draws.Instanced(pole, 0, wood, rodM, n, null, ShadowCastingMode.On, true); Draws.Instanced(line, 0, wood, lineM, n, null, ShadowCastingMode.Off, true); Draws.Instanced(cork, 0, wood, floatM, n, null, ShadowCastingMode.On, true); return true;
        }
    }
}
