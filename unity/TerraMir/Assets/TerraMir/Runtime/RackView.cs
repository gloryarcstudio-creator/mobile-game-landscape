// Draws the drying fish and the wind chimes (step U53) with Core/FishRacks, from rackmesh.bytes: on each fish rack not
// under the clouds its fish (fishM: the fish tinted from silver to golden as it dries, like setColorAt, and its string)
// swaying on their hooks with the wind, and on each wind chime its five tubes (chimeM) swinging. It dries the fish on
// each frame; the residents' part (the place, reaching up) is in Core/Folk and FishRacks.Tend.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class RackView : MonoBehaviour
    {
        public LandView View;

        Mesh fish, line, tube;
        Material fishMat, mat;
        Vector4 fresh, dry;
        readonly Matrix4x4[] fishM = new Matrix4x4[FishRacks.MAX_FISH], tubeM = new Matrix4x4[FishRacks.MAX_TUBES];
        readonly Vector4[] fishC = new Vector4[FishRacks.MAX_FISH];
        MaterialPropertyBlock props;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/rackmesh");
            var tinted = Shader.Find("TerraMir/Tinted"); var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || tinted == null || smooth == null) { Debug.LogError("TerraMir: rackmesh.bytes or the Tinted/Smooth shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "fish") fish = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "fish_string") line = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "chime") tube = BuildingView.ToMesh(b, gamma);
            }
            if (fish == null || line == null || tube == null) { Debug.LogError("TerraMir: rackmesh.bytes lacks the fish or the chime"); enabled = false; return; }
            fishMat = new Material(tinted) { enableInstancing = true };
            mat = new Material(smooth) { enableInstancing = true };
            var f = Evening.Lin(FishRacks.FRESH); var d = Evening.Lin(FishRacks.DRY);
            fresh = new Vector4((float)f[0], (float)f[1], (float)f[2], 1); dry = new Vector4((float)d[0], (float)d[1], (float)d[2], 1);
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);

        DecorView wares; bool told; Material scaly;
        void LateUpdate()
        {
            var folk = View.Folk; var fr = View.FishRacks; var decor = View.Decor;
            if (folk == null || fr == null || decor == null) return;
            double t = Time.time;
            fr.Update(Mathf.Min(Time.deltaTime, .05f));

            int n = 0; if (Handwork.On(View.Land) && wares == null) wares = View.GetComponent<DecorView>(); Mesh caught = null, loop = null, pipe = null; Material wood = null; bool made = wares != null && wares.Moving("rackfish", out caught, out _) && wares.Moving("rackloop", out loop, out wood) && wares.Moving("chimetube", out pipe, out _);      // step U1032: Core/Wellyard
            if (made && !told) { told = true; scaly = new Material(Shader.Find("TerraMir/SmoothTint")) { enableInstancing = true }; caught.name = fish.name; loop.name = line.name; pipe.name = tube.name; }      // the notebook knows them by the page's names
            foreach (int c in folk.CellsOf(Folk.T_RACK))
            {
                if (View.Lands.Hidden(c) || !fr.S.TryGetValue(c, out var R)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                for (int q = 0; q < R.Length && n < fishM.Length; q++)
                {
                    if (R[q] < 0) continue;
                    fr.Fish(c, q, t, out double x, out double y, out double z, out double sw);
                    fishM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * Quaternion.AngleAxis(-(float)(sw * Mathf.Rad2Deg), Vector3.right), Vector3.one);
                    fishC[n] = Vector4.Lerp(fresh, dry, (float)FishRacks.Dried(R[q]));
                    n++;
                }
            }
            if (n > 0)
            {
                props.Clear(); props.SetVectorArray(ColorId, fishC);
                Draws.Instanced(made ? caught : fish, 0, made ? scaly : fishMat, fishM, n, props, ShadowCastingMode.On, true);
                Draws.Instanced(made ? loop : line, 0, made ? wood : mat, fishM, n, null, ShadowCastingMode.On, true);
            }

            int m = 0;
            double amp = FishRacks.ChimeAmp(fr.Wind.S);
            foreach (int c in folk.CellsOf(Folk.T_CHIMES))
            {
                if (View.Lands.Hidden(c)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                for (int k = 0; k < 5 && m < tubeM.Length; k++)
                {
                    var P = FishRacks.TUBE[k];
                    decor.Local(c, P[0], P[1], P[2], out double x, out double y, out double z);
                    FishRacks.Chime(c, k, t, amp, out double ax, out double az);
                    var turn = Turn(rot) * Quaternion.AngleAxis(-(float)(ax * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis((float)(az * Mathf.Rad2Deg), Vector3.forward);
                    tubeM[m++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), turn, new Vector3(1, (float)P[3], 1));
                }
            }
            if (m > 0) Draws.Instanced(made ? pipe : tube, 0, made ? wood : mat, tubeM, m, null, ShadowCastingMode.On, true);
        }
    }
}
