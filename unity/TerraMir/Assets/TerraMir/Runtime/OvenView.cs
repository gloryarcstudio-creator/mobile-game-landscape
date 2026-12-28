// Draws the outdoor oven (step U65) with Core/Oven, from ovenmesh.bytes: the peel in each baker's hands sliding in and
// out (peelM), the glowing mouth of a hot oven (ovenGlow: added light, flickering, brighter in the evening) and the
// loaves cooling on its table (loafM). It runs the ovens on each frame; the baker's part is in Oven.OvenFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class OvenView : MonoBehaviour
    {
        public LandView View;

        Mesh peel, glow, loaf;
        Material mat, glowMat;
        readonly Matrix4x4[] peelM = new Matrix4x4[12], glowM = new Matrix4x4[60], loafM = new Matrix4x4[180];
        readonly Vector4[] glowC = new Vector4[60];
        MaterialPropertyBlock glowProps;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            glowProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/ovenmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var spark = Shader.Find("TerraMir/Spark");
            if (bytes == null || smooth == null || spark == null) { Debug.LogError("TerraMir: ovenmesh.bytes or the Smooth/Spark shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "peel") peel = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "glow") glow = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "loaf") loaf = BuildingView.ToMesh(b, gamma);
            }
            if (peel == null || glow == null || loaf == null) { Debug.LogError("TerraMir: ovenmesh.bytes lacks the peel, the glow or the loaf"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            glowMat = new Material(spark) { enableInstancing = true, renderQueue = 3001 };
        }

        static Matrix4x4 Base(Decor decor, int c)
        {
            decor.Pose(c, out double x, out double y, out double z, out double rot);
            return Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), Vector3.one);
        }

        void LateUpdate()
        {
            var folk = View.Folk; var ov = View.Oven; var decor = View.Decor;
            if (folk == null || ov == null || decor == null) return;
            ov.Update(Mathf.Min(Time.deltaTime, .05f));
            double t = Time.time;

            int g = 0, l = 0;
            foreach (int c in folk.CellsOf(Folk.T_OVEN))
            {
                if (View.Lands.Hidden(c)) continue;
                var w = Base(decor, c);
                double h = ov.Heat(c);
                if (h > .02 && g < glowM.Length)
                {
                    glowM[g] = w * Matrix4x4.Translate(new Vector3(0, .235f, -.205f));
                    Oven.Glow(h, EveningView.Eve, t, c, out double r, out double gg, out double bb);
                    glowC[g++] = new Vector4((float)r, (float)gg, (float)bb, 1);
                }
                int n = ov.Loaves(c);
                for (int k = 0; k < n && l < loafM.Length; k++)
                {
                    var s = Oven.LOAF_SLOT[k];
                    loafM[l++] = w * Matrix4x4.Translate(new Vector3((float)s[0], (float)s[1], (float)-s[2]));
                }
            }
            int p = 0;
            foreach (var f in folk.People)
                if (f.Rest && f.Oven && p < peelM.Length)
                    peelM[p++] = Handwork.On(View.Land) ? FolkView.InHand(f, Handwork.Peel(f, t)) : FolkView.Body(f) * Matrix4x4.Translate(new Vector3(.09f, .24f, -(float)(.08 + Oven.PeelIn(t, f.Ph))));

            if (g > 0) { glowProps.Clear(); glowProps.SetVectorArray(ColorId, glowC); Draws.Instanced(glow, 0, glowMat, glowM, g, glowProps, ShadowCastingMode.Off, false); }
            if (l > 0) Draws.Instanced(loaf, 0, mat, loafM, l, null, ShadowCastingMode.On, true);
            if (p > 0) Draws.Instanced(peel, 0, mat, peelM, p, null, ShadowCastingMode.On, true);
        }
    }
}
