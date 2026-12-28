// Draws the fire pits in the evening (step U50) as updateFirePits does, with Core/FirePits: on each lit pit the flames
// (FP_FL from firemesh.bytes, unlit vertex colours) turning and flickering, a warm glow over it (fpGlow: an additive disc
// .69 across facing the camera, as a 2.4 point of glowTex shows under the prototype's 32° view; brighter as the
// evening deepens) and four sparks rising (fpSpark, .037 across); and the accordion (accM) in each player's hands,
// squeezing in and out. The residents' part (the places, the sway) is in Core/Folk.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FireView : MonoBehaviour
    {
        public LandView View;
        public Camera Cam;

        const int FPG_N = 60, FPS_N = 240; const float HEAP = .42f, HEAP_UP = .45f;      // how wide and high the flame of a pit is
        Mesh flame, blaze, coals, accordion, glow, spark; readonly Matrix4x4[] coalM = new Matrix4x4[FPG_N];
        Material flameMat, accMat, glowMat, sparkMat;
        readonly Matrix4x4[] flameM = new Matrix4x4[FPG_N], glowM = new Matrix4x4[FPG_N], sparkM = new Matrix4x4[FPS_N], accM = new Matrix4x4[FirePits.MAX_PLAYERS];
        readonly Vector4[] glowC = new Vector4[FPG_N], sparkC = new Vector4[FPS_N];
        MaterialPropertyBlock glowProps, sparkProps;   // one array length each
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            glowProps = new MaterialPropertyBlock();
            sparkProps = new MaterialPropertyBlock();
        }

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/firemesh");
            var flameShader = Shader.Find("TerraMir/Flame"); var smooth = Shader.Find("TerraMir/Smooth"); var sparkShader = Shader.Find("TerraMir/Spark");
            if (bytes == null || flameShader == null || smooth == null || sparkShader == null) { Debug.LogError("TerraMir: firemesh.bytes or the Flame/Smooth/Spark shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "flame") flame = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "accordion") accordion = BuildingView.ToMesh(b, gamma);
            }
            if (flame == null || accordion == null) { Debug.LogError("TerraMir: firemesh.bytes has no flame or accordion"); enabled = false; return; }
            flameMat = new Material(flameShader) { enableInstancing = true };
            accMat = new Material(smooth) { enableInstancing = true };
            glowMat = new Material(sparkShader) { enableInstancing = true, renderQueue = 3004 };
            sparkMat = new Material(sparkShader) { enableInstancing = true, renderQueue = 3004 };
            glow = Disc(.344f, 16); spark = Disc(.0186f, 6);
        }

        // glowTex as a disc in the XY plane: white at the centre, .6 at three tenths out, nothing at the rim
        internal static Mesh Disc(float r, int n)
        {
            var v = new Vector3[1 + 2 * n]; var col = new Color[v.Length]; var tri = new int[n * 9];
            v[0] = Vector3.zero; col[0] = Color.white;
            for (int k = 0; k < n; k++)
            {
                float a = 2 * Mathf.PI * k / n, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                v[1 + k] = new Vector3(cs * r * .3f, sn * r * .3f, 0); col[1 + k] = new Color(.6f, .6f, .6f, 1);
                v[1 + n + k] = new Vector3(cs * r, sn * r, 0); col[1 + n + k] = Color.black;
            }
            for (int k = 0; k < n; k++)
            {
                int a = 1 + k, b = 1 + (k + 1) % n, c = 1 + n + k, d = 1 + n + (k + 1) % n, o = k * 9;
                tri[o] = 0; tri[o + 1] = b; tri[o + 2] = a;
                tri[o + 3] = a; tri[o + 4] = b; tri[o + 5] = d;
                tri[o + 6] = a; tri[o + 7] = d; tri[o + 8] = c;
            }
            var m = new Mesh { name = "Fire glow" };
            m.vertices = v; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        void LateUpdate()
        {
            var land = View.Land; var folk = View.Folk; var pits = View.FirePits;
            if (land == null || folk == null || pits == null) return;
            double t = Time.time, eve = EveningView.Eve;
            pits.Update(Mathf.Min(Time.deltaTime, .05f), eve);
            var face = Cam != null ? Cam.transform.rotation : Quaternion.identity;
            float op = (float)(.3 + .7 * eve);
            int n = 0, s = 0;
            foreach (int c in folk.FireCells())
            {
                if (View.Lands.Hidden(c) || n >= FPG_N) continue;
                double k = pits.K.TryGetValue(c, out double v) ? v : 0;
                if (k < .02) continue;
                int i = c % land.W, j = c / land.W;
                double x = i + .5 + TerraMath.Wdx(i + .5, j + .5), z = j + .5 + TerraMath.Wdz(i + .5, j + .5), y = land.CurY[c];
                FirePits.Flame(i, j, k, t, out double rot, out double sx, out double sy, out double sz);
                flameM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), new Vector3((float)sx, (float)sy, (float)sz));
                float b = (float)FirePits.Glow(i, j, k, t);
                glowM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y + .3, z), face, Vector3.one);
                glowC[n] = new Vector4(b, b * .55f, b * .2f, 1) * op;
                n++;
                for (int q = 0; q < 4 && s < FPS_N; q++)
                {
                    FirePits.Spark(i, j, q, k, t, out double dx, out double dy, out double dz, out double e);
                    sparkM[s] = Matrix4x4.TRS(LandView.ToWorld(x + dx, y + dy, z + dz), face, Vector3.one);
                    sparkC[s] = new Vector4((float)e, (float)e * .6f, (float)e * .2f, 1);
                    s++;
                }
            }
            if (blaze != null || Draws.Flames != null && land.ArtRevision >= 455) Draws.Seen(flame, flameM, n);      // step U901: since U841 the notebook's «Костёр» could not be noted: the page's flame was no longer drawn
            var old = View.Sites?.Campaign?.Places;      // step U841: the bowl of the settlers' circle and the basket of the beacon
            for (int k = 0; old != null && k < Mysteries.LIST.Length && n < FPG_N; k++)
            {
                if (old.Stage[k] < Mysteries.READY || !old.Open(k)) continue; double size = Monuments.Hearth(Mysteries.LIST[k].Key, out double up); if (size <= 0) continue;
                int i = old.Cell[k] % land.W, j = old.Cell[k] / land.W; double x = i + .5, z = j + .5, y = land.SampleY(x, z) + up, live = .8 + .2 * eve; (x, z) = (x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z));
                FirePits.Flame(i, j, size * live, t, out double rot, out double sx, out double sy, out double sz); flameM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Quaternion.AngleAxis(-(float)(rot * .5 * Mathf.Rad2Deg), Vector3.up), new Vector3((float)sx, (float)sy, (float)sz));
                float b = (float)FirePits.Glow(i, j, 1, t); glowM[n] = Matrix4x4.TRS(LandView.ToWorld(x, y + .22 * size, z), face, Vector3.one * (float)size); glowC[n] = new Vector4(b, b * .55f, b * .2f, 1) * op; n++;
                for (int q = 0; q < 4 && s < FPS_N; q++) { FirePits.Spark(i, j, q, 1, t, out double dx, out double dy, out double dz, out double e); sparkM[s] = Matrix4x4.TRS(LandView.ToWorld(x + dx * size, y + dy * size, z + dz * size), face, Vector3.one * (float)(.5 + .5 * size)); sparkC[s] = new Vector4((float)e, (float)e * .6f, (float)e * .2f, 1); s++; }
            }
            if (View.Villagers != null) foreach (var o in View.Villagers.Fires)      // step U988: the fires of the neighbouring villages
            {
                if (o.K < .02 || n >= FPG_N) continue; FirePits.Flame(o.I, o.J, o.K, t, out double rot, out double sx, out double sy, out double sz); flameM[n] = Matrix4x4.TRS(LandView.ToWorld(o.X, o.Y, o.Z), Quaternion.AngleAxis(-(float)(rot * Mathf.Rad2Deg), Vector3.up), new Vector3((float)sx, (float)sy, (float)sz));
                float b = (float)FirePits.Glow(o.I, o.J, o.K, t); glowM[n] = Matrix4x4.TRS(LandView.ToWorld(o.X, o.Y + .3, o.Z), face, Vector3.one); glowC[n] = new Vector4(b, b * .55f, b * .2f, 1) * op; n++;
                for (int q = 0; q < 4 && s < FPS_N; q++) { FirePits.Spark(o.I, o.J, q, o.K, t, out double dx, out double dy, out double dz, out double e); sparkM[s] = Matrix4x4.TRS(LandView.ToWorld(o.X + dx, o.Y + dy, o.Z + dz), face, Vector3.one); sparkC[s] = new Vector4((float)e, (float)e * .6f, (float)e * .2f, 1); s++; }
            }
            if (n > 0)
            {
                if (Draws.Flames != null && land.ArtRevision >= 455)      // step U1028: living flames in place of the tongues of step U841
                {
                    if (coals == null) coals = HeadlandArt.Shape("Coals", QualitySettings.activeColorSpace == ColorSpace.Gamma, Blaze.Coals);
                    for (int k = 0; k < n; k++)
                    {
                        Vector3 foot = flameM[k].GetColumn(3); float size = ((Vector3)flameM[k].GetColumn(0)).magnitude; coalM[k] = Matrix4x4.TRS(foot, Quaternion.identity, Vector3.one * size);
                        Draws.Flames.Heap(foot + Vector3.up * ((float)Blaze.LOW * size), HEAP * size, HEAP_UP * size);
                    }
                    Draws.Instanced(coals, 0, flameMat, coalM, n, null, ShadowCastingMode.Off, false);
                }
                else
                {
                    if (blaze == null && land.ArtRevision >= 455) blaze = HeadlandArt.Shape("Blaze", QualitySettings.activeColorSpace == ColorSpace.Gamma, Blaze.Make);      // step U841: one flame for all fires
                    Draws.Instanced(blaze != null ? blaze : flame, 0, flameMat, flameM, n, null, ShadowCastingMode.Off, false);
                }
                glowProps.SetVectorArray(ColorId, glowC);
                Draws.Instanced(glow, 0, glowMat, glowM, n, glowProps, ShadowCastingMode.Off, false);
            }
            if (s > 0)
            {
                sparkProps.SetVectorArray(ColorId, sparkC);
                Draws.Instanced(spark, 0, sparkMat, sparkM, s, sparkProps, ShadowCastingMode.Off, false);
            }
            // the accordion: on the player's matrix, .22 up and .13 forward, squeezing along x
            int m = 0;
            foreach (var p in pits.Players)
            {
                if (m >= accM.Length) break;
                accM[m++] = FolkView.Body(p) * Matrix4x4.TRS(new Vector3(0, .22f, -.13f), Quaternion.identity, new Vector3((float)FirePits.Squeeze(t, p.Ph), 1, 1));
            }
            if (m > 0) Draws.Instanced(accordion, 0, accMat, accM, m, null, ShadowCastingMode.On, true);
        }
    }
}
