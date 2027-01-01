// Draws the pottery wheel and the spinning wheel (step U54) with Core/Crafts, from craftmesh.bytes: on each pottery wheel
// not under the clouds its disc (turning while someone works it), the clay rising on it and the jugs on the shelf, each
// glazed (potDone.setColorAt); on each spinning wheel the wheel turning about its axle and the skein on the spindle,
// coloured by the cell. It moves the spinning wheels on each frame; the potter's work is in Crafts.PotFolk.
using System.Linq;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class CraftView : MonoBehaviour
    {
        public LandView View;

        Mesh disc, clay, jug, wheel, yarn;
        Material mat, tintMat, tintMat2;
        Vector4[] glaze, yarnCol;
        readonly Matrix4x4[] discM = new Matrix4x4[60], clayM = new Matrix4x4[60], jugM = new Matrix4x4[240], wheelM = new Matrix4x4[60], yarnM = new Matrix4x4[60];
        readonly Vector4[] jugC = new Vector4[240], yarnC = new Vector4[60];
        MaterialPropertyBlock jugProps, yarnProps;   // one array length each
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            jugProps = new MaterialPropertyBlock();
            yarnProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/craftmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var tinted = Shader.Find("TerraMir/Tinted");
            if (bytes == null || smooth == null || tinted == null) { Debug.LogError("TerraMir: craftmesh.bytes or the Smooth/Tinted shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "disc") disc = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "clay") clay = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jug") jug = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "wheel") wheel = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "yarn") yarn = BuildingView.ToMesh(b, gamma);
            }
            if (disc == null || clay == null || jug == null || wheel == null || yarn == null) { Debug.LogError("TerraMir: craftmesh.bytes lacks a part of the wheels"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
            tintMat = new Material(tinted) { enableInstancing = true };
            tintMat2 = new Material(tinted) { enableInstancing = true };
            glaze = Lin(Crafts.GLAZE); yarnCol = Lin(Crafts.YARN);
        }

        static Vector4[] Lin(int[] hex)
        {
            var v = new Vector4[hex.Length];
            for (int k = 0; k < hex.Length; k++) { var l = Evening.Lin(hex[k]); v[k] = new Vector4((float)l[0], (float)l[1], (float)l[2], 1); }
            return v;
        }

        static Quaternion Turn(double rot) => Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up);

        void Strung(Mesh line, Material with, Vector3 a, Vector3 b) => Draws.One(line, Matrix4x4.TRS((a + b) * .5f, Quaternion.LookRotation(b - a), new Vector3(1, 1, (b - a).magnitude)), with, gameObject.layer);
        DecorView wares; bool told, spun; Material yarnMat; static readonly string[] POT = Enumerable.Range(0, Herds.POTS).Select(g => "potjug" + g).ToArray(); readonly Matrix4x4[][] pots = Enumerable.Range(0, Herds.POTS).Select(g => new Matrix4x4[40]).ToArray(); readonly int[] potN = new int[Herds.POTS];
        // step U1234: what the player has made stands on the shelf; which places it takes
        int Shelved(int c, double rot)
        {
            var own = View.Crafts.Lesson; if (own == null || View.Potware == null) return 0; int taken = 0; foreach (var (pot, slot) in own.Shelf()) if (View.Potware.Fired(pot, out var form, out var with))
                {
                    taken |= 1 << slot; var s = Crafts.POT_SLOT[slot]; View.Decor.Local(c, s[0], s[1] + .0005, s[2], out double x, out double y, out double z); Draws.One(form, Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot + slot * 1.9), Vector3.one * (float)Pottery.Fits(pot)), with, gameObject.layer);
                }
            return taken;
        }
        void LateUpdate()
        {
            var folk = View.Folk; var cr = View.Crafts; var decor = View.Decor;
            if (folk == null || cr == null || decor == null) return;
            double t = Time.time;
            cr.UpdateSpin(Mathf.Min(Time.deltaTime, .05f));
            int W = View.Land.W;

            int a = 0, b = 0, d = 0; if (Handwork.On(View.Land) && wares == null) wares = View.GetComponent<DecorView>(); System.Array.Clear(potN, 0, potN.Length); Mesh head = null, wet = null; Material wood = null; bool made = wares != null && wares.Moving("potdisc", out head, out wood) && wares.Moving("potclay", out wet, out _);      // step U1030: Core/Craftworks
            if (made && !told) { told = true; wet.name = clay.name; }      // the notebook knows them by the page's names
            foreach (int c in folk.CellsOf(Folk.T_POTTER))
            {
                if (View.Lands.Hidden(c)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                bool busy = cr.PotBusy(c);
                cr.PotS.TryGetValue(c, out var q);
                bool lent = made && cr.Lent(c); var spun = Turn(rot + (lent ? cr.Lesson.Angle : Crafts.DiscTurn(busy, t)));
                double x, y, z;
                if (a < discM.Length) { decor.Local(c, 0, .2, .08, out x, out y, out z); discM[a++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), spun, Vector3.one); }
                if (lent && View.Potware.Wheel(cr.Lesson, out var pot1, out var skin1)) { decor.Local(c, 0, Pottery.HEAD, Pottery.MIDDLE, out x, out y, out z); Draws.One(pot1, Matrix4x4.TRS(LandView.ToWorld(x, y, z), spun, Vector3.one), skin1, gameObject.layer); }      // step U1234
                int taken = made ? Shelved(c, rot) : 0; if (q != null && busy && !lent && b < clayM.Length)
                {
                    double g = Crafts.ClayG(q.P);
                    decor.Local(c, 0, .21, .08, out x, out y, out z);
                    clayM[b++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), spun, new Vector3((float)(.9 + .1 * g), (float)g, (float)(.9 + .1 * g)));
                }
                if (q == null) continue;
                for (int k = 0; k < q.N && d < jugM.Length; k++)
                {
                    if ((taken >> k & 1) != 0) continue; var s = Crafts.POT_SLOT[k];
                    decor.Local(c, s[0], s[1], s[2], out x, out y, out z);
                    if (made) { int g = Crafts.GlazeOf(q, k, c); if (potN[g] < pots[g].Length) pots[g][potN[g]++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot + c * 1.7 + k * 2.1), Vector3.one); continue; }
                    jugM[d] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), Vector3.one);
                    jugC[d] = glaze[Crafts.GlazeOf(q, k, c)];
                    d++;
                }
            }
            if (a > 0) Draws.Instanced(made ? head : disc, 0, made ? wood : mat, discM, a, null, ShadowCastingMode.On, true);
            if (b > 0) Draws.Instanced(made ? wet : clay, 0, made ? wood : mat, clayM, b, null, ShadowCastingMode.On, true);
            for (int g = 0; g < potN.Length; g++) if (potN[g] > 0 && wares.Moving(POT[g], out var pot, out var fired)) Draws.Instanced(pot, 0, fired, pots[g], potN[g], null, ShadowCastingMode.On, true);
            if (d > 0) { jugProps.Clear(); jugProps.SetVectorArray(ColorId, jugC); Draws.Instanced(jug, 0, tintMat, jugM, d, jugProps, ShadowCastingMode.On, true); }

            int n = 0, m = 0; Mesh round = null, wound = null, line = null; made = wares != null && wares.Moving("spinwheel", out round, out wood) && wares.Moving("spinyarn", out wound, out _) && wares.Moving("spinthread", out line, out _); if (made && !spun) { spun = true; yarnMat = new Material(Shader.Find("TerraMir/SmoothTint")) { enableInstancing = true }; round.name = wheel.name; wound.name = yarn.name; }      // step U1031: Core/Distaff
            foreach (int c in folk.CellsOf(Folk.T_SPIN))
            {
                if (View.Lands.Hidden(c) || !cr.SpinS.TryGetValue(c, out var S)) continue;
                decor.Pose(c, out _, out _, out _, out double rot);
                double x, y, z;
                if (n < wheelM.Length)
                {
                    decor.Local(c, .1, .34, .12, out x, out y, out z);
                    wheelM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot) * Quaternion.AngleAxis(-(float)(S.A * Mathf.Rad2Deg), Vector3.right), Vector3.one);
                }
                if (S.Yarn > .02 && m < yarnM.Length)
                {
                    float k = (float)Crafts.YarnK(S.Yarn);
                    decor.Local(c, made ? Herds.BOBBIN_X : .1, .28, -.14, out x, out y, out z);
                    yarnM[m] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(rot), made ? new Vector3(1, k, k) : new Vector3(k, k * .8f, k * 1.4f));
                    yarnC[m] = yarnCol[Crafts.YarnOf(c % W, c / W)];
                    m++;
                }
            }
            if (made) foreach (var f in folk.People) if (f.Rest && f.Spin && f.RestC >= 0 && !View.Lands.Hidden(f.RestC))      // the thread from the wool through the fingers to the bobbin
                    {
                        var p = Handwork.Thread(f, Time.time); decor.Local(f.RestC, Herds.WOOL_X, Herds.WOOL_Y, Herds.WOOL_Z, out double x, out double y, out double z); var from = LandView.ToWorld(x, y, z); decor.Local(f.RestC, p[0], p[1], p[2], out x, out y, out z); var hand = LandView.ToWorld(x, y, z); decor.Local(f.RestC, Herds.BOBBIN_X - .040, Herds.BOBBIN_Y + .006, Herds.BOBBIN_Z, out x, out y, out z);
                        Strung(line, wood, from, hand); Strung(line, wood, hand, LandView.ToWorld(x, y, z));
                    }
            if (n > 0) Draws.Instanced(made ? round : wheel, 0, made ? wood : mat, wheelM, n, null, ShadowCastingMode.On, true);
            if (m > 0) { yarnProps.Clear(); yarnProps.SetVectorArray(ColorId, yarnC); Draws.Instanced(made ? wound : yarn, 0, made ? yarnMat : tintMat2, yarnM, m, yarnProps, ShadowCastingMode.On, true); }
        }
    }
}
