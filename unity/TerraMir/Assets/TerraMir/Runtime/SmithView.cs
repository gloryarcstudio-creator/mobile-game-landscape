// Draws the anvil and the grindstone (step U55) with Core/Smithy, from smithmesh.bytes: the forge's glowing coals on each
// hot anvil (anvGlow: an additive box, brighter in the evening), the horseshoe on the anvil while someone hammers it
// (shoeM, unlit, from glowing orange to iron grey), the hammer in each smith's hand (hamM) swinging, each grindstone's
// wheel turning (grWheelM) with the axe in the grinder's hands (grAxeM), and the sparks of both (sparkP: points .16
// across, about .046 world units under the 32° view, fading orange). It moves the stones and the sparks on each frame;
// the residents' work is in Smithy.SmithFolk and GrindFolk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class SmithView : MonoBehaviour
    {
        public LandView View;
        public Camera Cam;

        Mesh hammer, shoe, forge, stone, blade, spark; DecorView wares; bool told;
        Material mat, shoeMat, glowMat, sparkMat;
        Vector4 hot, cold;
        readonly Matrix4x4[] glowM = new Matrix4x4[60], hamM = new Matrix4x4[12], stoneM = new Matrix4x4[60], pedalM = new Matrix4x4[60], rodM = new Matrix4x4[60], bladeM = new Matrix4x4[12], sparkM = new Matrix4x4[Smithy.SPK];
        readonly Vector4[] glowC = new Vector4[60], sparkC = new Vector4[Smithy.SPK];
        MaterialPropertyBlock glowProps, sparkProps, shoeProps;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            glowProps = new MaterialPropertyBlock();
            sparkProps = new MaterialPropertyBlock();
            shoeProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/smithmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var unlit = Shader.Find("TerraMir/Unlit"); var sparkShader = Shader.Find("TerraMir/Spark");
            if (bytes == null || smooth == null || unlit == null || sparkShader == null) { Debug.LogError("TerraMir: smithmesh.bytes or the Smooth/Unlit/Spark shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "hammer") hammer = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "shoe") shoe = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "forge") forge = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stone") { stone = BuildingView.ToMesh(b, gamma); stone.name = "Building grindstone"; }   // a name of its own (step U642, Core/Notebook)
                else if (b.Type == "blade") blade = BuildingView.ToMesh(b, gamma);
            }
            if (hammer == null || shoe == null || forge == null || stone == null || blade == null) { Debug.LogError("TerraMir: smithmesh.bytes lacks a part of the anvil or the grindstone"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            shoeMat = new Material(unlit);
            glowMat = new Material(sparkShader) { enableInstancing = true, renderQueue = 3004 };
            sparkMat = new Material(sparkShader) { enableInstancing = true, renderQueue = 3004 };
            spark = FireView.Disc(.0229f, 6);
            var h = Evening.Lin(Smithy.SHOE_HOT); var c0 = Evening.Lin(Smithy.SHOE_COLD);
            hot = new Vector4((float)h[0], (float)h[1], (float)h[2], 1); cold = new Vector4((float)c0[0], (float)c0[1], (float)c0[2], 1);
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        void LateUpdate()
        {
            var folk = View.Folk; var sm = View.Smithy; var decor = View.Decor;
            if (folk == null || sm == null || decor == null) return;
            double t = Time.time, eve = EveningView.Eve;
            sm.Update(Mathf.Min(Time.deltaTime, .05f));

            int g = 0; bool held = Handwork.On(View.Land); if (held && wares == null) wares = View.GetComponent<DecorView>(); Mesh coals = null, iron = null, mallet = null; Material forged = null; bool made = held && wares != null && wares.Moving("forgecoals", out coals, out _) && wares.Moving("horseshoe", out iron, out _) && wares.Moving("forgehammer", out mallet, out forged);      // step U1030: Core/Craftworks
            if (made && !told) { told = true; mallet.name = hammer.name; }      // the notebook knows it by the page's name
            foreach (int c in folk.CellsOf(Folk.T_ANVIL))
            {
                if (View.Lands.Hidden(c) || !sm.AnvS.TryGetValue(c, out var A)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                double x, y, z;
                if (A.Heat > .02 && g < glowM.Length)
                {
                    decor.Local(c, .4, .218, .14, out x, out y, out z);
                    glowM[g] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
                    float k = (float)Smithy.GlowK(A.Heat, eve, t, c);
                    glowC[g++] = new Vector4(k, k * .38f, k * .08f, 1);
                    if (made && A.Heat > .3 && Draws.Flames != null) { decor.Local(c, Herds.FORGE_X, Herds.FORGE_Y, Herds.FORGE_Z, out x, out y, out z); Draws.Flames.Burn(LandView.ToWorld(x, y, z), .110f, .085f * (float)A.Heat); }
                }
                if (sm.SmithBusy(c))
                {
                    decor.Local(c, -.02, .31, 0, out x, out y, out z);
                    shoeProps.Clear(); shoeProps.SetVector(ColorId, Vector4.Lerp(cold, hot, (float)Smithy.ShoeHot(A.Shoe)));
                    Draws.One(made ? iron : shoe, Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one), shoeMat, 0, null, 0, shoeProps, ShadowCastingMode.Off, true);
                }
            }
            if (g > 0) { glowProps.Clear(); glowProps.SetVectorArray(ColorId, glowC); Draws.Instanced(made ? coals : forge, 0, glowMat, glowM, g, glowProps, ShadowCastingMode.Off, false); }

            int n = 0, s = 0, b = 0;
            foreach (var f in folk.People)
            {
                if (!f.Rest || !f.Smith || f.RestC < 0 || n >= hamM.Length) continue;
                hamM[n++] = held ? FolkView.InHand(f, Handwork.Hammer(f, t)) : FolkView.Body(f) * Matrix4x4.TRS(new Vector3(.07f, .33f, -.09f), AboutX(Smithy.HamAngle(f, t)), Vector3.one);
                if (!held) continue;      // step U1027: the horseshoe in the tongs
                if (wares != null && wares.Moving("tongs", out var tongs, out var steel)) Draws.One(tongs, FolkView.InHand(f, Handwork.Tongs), steel, 0);
            }
            if (n > 0) Draws.Instanced(made ? mallet : hammer, 0, made ? forged : mat, hamM, n, null, ShadowCastingMode.On, true);

            Mesh wheel = null, pedal = null, rod = null, axe = null; Material wood = null; bool turned = held && wares != null && wares.Moving("grindwheel", out wheel, out wood) && wares.Moving("grindtreadle", out pedal, out _) && wares.Moving("grindrod", out rod, out _) && wares.Moving("chopaxe", out axe, out _);      // step U1033: Core/Toolyard
            if (turned && wheel.name != stone.name) wheel.name = stone.name;      // the notebook knows it by the page's name
            foreach (int c in folk.CellsOf(Folk.T_GRIND))
            {
                if (View.Lands.Hidden(c) || s >= stoneM.Length || !sm.GrS.TryGetValue(c, out var S)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                decor.Local(c, 0, .33, .08, out double x, out double y, out double z);
                if (turned)
                {
                    Toolyard.Treadle(S.A, out double tilt, out double fy, out double fz, out double py, out double pz); decor.Pose(c, out double ox, out double oy, out double oz, out _); var at = Matrix4x4.TRS(LandView.ToWorld(ox, oy, oz), Turn(rot), Vector3.one); Vector3 foot = new Vector3((float)Toolyard.PEDAL_X, (float)fy, -(float)fz), up = new Vector3(0, (float)(py - fy), -(float)(pz - fz));
                    pedalM[s] = at * Matrix4x4.TRS(new Vector3((float)Toolyard.PEDAL_X, (float)Toolyard.PIVOT_Y, -(float)Toolyard.PIVOT_Z), AboutX(-tilt), Vector3.one); rodM[s] = at * Matrix4x4.TRS(foot, Quaternion.AngleAxis(Mathf.Atan2(up.z, up.y) * Mathf.Rad2Deg, Vector3.right), new Vector3(1, up.magnitude / (float)Toolyard.ROD, 1));
                }
                stoneM[s++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * AboutX(-S.A), Vector3.one);
                var P = sm.Grinder(c);
                if (P != null && b < bladeM.Length)
                    bladeM[b++] = held ? FolkView.InHand(P, Handwork.Blade(P)) : FolkView.Body(P) * Matrix4x4.TRS(new Vector3(.03f, .27f, -.12f), AboutX(P.GrOn ? .35 : -.2), Vector3.one);
            }
            if (s > 0) Draws.Instanced(turned ? wheel : stone, 0, turned ? wood : mat, stoneM, s, null, ShadowCastingMode.On, true);
            if (s > 0 && turned) { Draws.Instanced(pedal, 0, wood, pedalM, s, null, ShadowCastingMode.On, true); Draws.Instanced(rod, 0, wood, rodM, s, null, ShadowCastingMode.Off, true); }
            if (b > 0) Draws.Instanced(turned ? axe : blade, 0, turned ? wood : mat, bladeM, b, null, ShadowCastingMode.Off, true);

            var face = Cam != null ? Cam.transform.rotation : Quaternion.identity;
            int q = 0;
            foreach (var p in sm.Sparks)
            {
                if (q >= sparkM.Length) break;
                float k = (float)(1 - p.T / p.L);
                sparkM[q] = Matrix4x4.TRS(LandView.ToWorld(p.X, p.Y, p.Z), face, Vector3.one);
                sparkC[q++] = new Vector4(k, k * .66f, k * .22f, 1);
            }
            if (q > 0) { sparkProps.Clear(); sparkProps.SetVectorArray(ColorId, sparkC); Draws.Instanced(spark, 0, sparkMat, sparkM, q, sparkProps, ShadowCastingMode.Off, false); }
        }
    }
}
