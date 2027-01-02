// Draws the calm evening (step U30) with Core/Evening: every frame the sky, the fog, the sun and the sky light follow
// eveAt(time); while the evening lasts the lit windows (PlaneGeometry(.2, .2), MeshBasicMaterial 0xffd88a), the warm
// pools before the doors (CircleGeometry(1.5, 24), additive, warm at the centre) and the restored lighthouse's beam
// (an open cone .55 × 3.4 pointing out from the lamp, 0xfff0b0, turning) are drawn. The windows are found again once
// a second, as refreshWindows did. Step U44: each lantern's glow ball (SphereGeometry(.15, 10, 8), additive, front
// faces only) and its pool, placed again when the objects or the ground change. Step U79: the sky, the fog (its colour
// and how near it closes in, by the camera's distance), the sun and the sky light follow the weather too (Core/Weather).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public class EveningView : MonoBehaviour
    {
        public LandView View;
        public Light Sun;
        public Camera Cam;
        public CameraRig Rig;   // cam.dist: how near the fog closes in
        public static bool Moves = true;      // step U870: the sun goes over the sky; false: it stands still
        public static bool Keeps;             // step U1277: an evening at the lighthouse: the moon leaves the sea dark for the beam
        public static double Hold = -1;       // step U842: the light a photograph is taken in, 0 the day … 1 the evening; −1: as the hour has it
        double held;
        public static double Eve;   // eve: how far the evening has come, 0..1

        Mesh soft; Material softMat, flameMat, starMat; Mesh strip; static readonly int StreakId = Shader.PropertyToID("_Streak"); readonly Matrix4x4[] shineM = new Matrix4x4[Evening.LAMP_MAX], coreM = new Matrix4x4[Evening.LAMP_MAX];
        SiteView lodge; Building bared; Evening eve; public static Evening Lights { get; private set; }      // for LamplightView
        Mesh quad, pool, cone, ball, lens;
        Material winMat, poolMat, beamMat, lampMat, lensMat;
        Mesh heatMesh; Material heatMat;   // step U541: the heat lightning's sprite
        Mesh stmBox; Material stmBoltMat, stmGlowMat, stmSprMat;   // step U542: the storm's bolts, their glow and flash
        Mesh cmGlow, cmTail, cmStrip; Material cmMat, cmSea; static readonly int BrightId = Shader.PropertyToID("_Bright"); MaterialPropertyBlock cmHeadP, cmCoreP; readonly Vector3[] cmV = new Vector3[12]; readonly Color[] cmC = new Color[12];   // step U551: the comet
        Mesh moonDisc, moonHalo, moonGlint; Material moonMat, moonGlowMat, moonGlintMat; MaterialPropertyBlock moonProps;   // step U545: the moon path
        readonly Matrix4x4[] moonM = new Matrix4x4[MoonPath.N]; readonly Vector4[] moonC = new Vector4[MoonPath.N];
        float winT; HeavenView heaven; bool walked;
        readonly List<Matrix4x4> winM = new List<Matrix4x4>(), doorM = new List<Matrix4x4>();
        readonly List<Matrix4x4> lampM = new List<Matrix4x4>(), lampP = new List<Matrix4x4>();   // glowMesh, poolMesh
        int lampSeen = -1, lampGround = -1, lampLift = -2, lampLit = 0;
        static readonly int ColorId = Shader.PropertyToID("_Color");
        // the light from below, as the ground throws it back (step U1140: as bright as the page's .31, .40, .38, whose green made olive walls and grey faces in the shade)
        static readonly Color BOUNCE = new Color(.40f, .372f, .345f);
        static readonly int HemiSkyId = Shader.PropertyToID("_HemiSky"), HemiGroundId = Shader.PropertyToID("_HemiGround"), NightId = Shader.PropertyToID("_Night"), MoonlitId = Shader.PropertyToID("_Moonlit"), SeaDayId = Shader.PropertyToID("_SeaDay"), CloudLitId = Shader.PropertyToID("_CloudLit"), CloudDimId = Shader.PropertyToID("_CloudDim"), LampsId = Shader.PropertyToID("_Lamps");

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/evening");
            var blob = Shader.Find("TerraMir/Blob");
            var glow = Shader.Find("TerraMir/Glow");
            if (json == null || blob == null || glow == null) Debug.LogError("TerraMir: evening.json or the Blob/Glow shaders are missing; the evening has light but no windows");
            Lights = eve = new Evening(json != null ? JsonUtility.FromJson<EveningSet>(json.text) : null);
            if (blob != null)
            {
                winMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 };    // winMesh.renderOrder 3
                beamMat = new Material(blob) { renderQueue = 3004 };                            // beamMesh.renderOrder 4
                lensMat = new Material(blob) { renderQueue = 3000 };                            // obsLens
            }
            if (glow != null)
            {
                poolMat = new Material(glow) { enableInstancing = true, renderQueue = 3002 };   // doorPool 2
                lampMat = new Material(glow) { enableInstancing = true, renderQueue = 3004 };   // glowMesh.renderOrder 4
                lampMat.SetFloat("_Cull", (float)CullMode.Back);
            }
            quad = Quad(.2f); pool = Pool(1.5f, 24); cone = Cone(.55f, 3.4f, 10); ball = Ball(.15f, 10, 8); lens = Ball(.075f, 8, 6);
            var flash = Shader.Find("TerraMir/Flash");   // step U541
            if (flash != null) { heatMat = new Material(flash) { renderQueue = 3001 }; heatMesh = HeatSprite(); }
            if (flash != null) { stmBoltMat = new Material(flash) { renderQueue = 3002 }; stmGlowMat = new Material(flash) { renderQueue = 3002 }; stmSprMat = new Material(flash) { renderQueue = 3001 }; stmBox = WhiteBox(); }   // step U542 (renderOrder 2 and 1)
            var sprite = Shader.Find("TerraMir/Sprite"); var spark = Shader.Find("TerraMir/Spark");   // step U545: the moon (renderOrder 3)
            if (sprite != null) { moonMat = new Material(sprite) { renderQueue = 3003 }; moonDisc = Grid(64, 64); }
            if (flash != null) { moonGlowMat = new Material(flash) { renderQueue = 3003 }; moonHalo = Grid(32, 32); var hc = new List<Color>(); var hv = new List<Vector3>(); moonHalo.GetVertices(hv);
                foreach (var p in hv) { float g = (float)MoonPath.Glow(Mathf.Sqrt(p.x * p.x + p.y * p.y) * 2); hc.Add(new Color(g, g * .93f, g * .76f, 1)); } moonHalo.SetColors(hc); }
            if (spark != null) { moonGlintMat = new Material(spark) { enableInstancing = true, renderQueue = 3003 }; moonGlint = Glint(); moonProps = new MaterialPropertyBlock(); }
            if (sprite != null)   // step U551: the comet over everything (renderOrder 9, depthTest off)
            {
                cmMat = new Material(sprite) { renderQueue = 3009 }; cmMat.SetFloat("_ZTest", (float)CompareFunction.Always);
                cmGlow = Grid(16, 16); var gv = new List<Vector3>(); cmGlow.GetVertices(gv); var gc = new List<Color>();
                foreach (var p in gv) gc.Add(new Color(1, 1, 1, (float)Comet.Glow(Mathf.Sqrt(p.x * p.x + p.y * p.y) * 2)));
                cmGlow.SetColors(gc);
                cmTail = new Mesh { name = "Comet tails" }; cmTail.MarkDynamic(); cmTail.vertices = cmV; cmTail.colors = cmC;
                cmTail.SetTriangles(new[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }, 0);
                cmHeadP = new MaterialPropertyBlock(); cmCoreP = new MaterialPropertyBlock();
            }
        }

        // heatSpr's picture on a 1 × 1 square facing the camera: a 32 × 16 grid whose vertex colours carry heatTex's brightness
        static Mesh HeatSprite()
        {
            const int nx = 32, ny = 16;
            var v = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
            for (int iy = 0; iy <= ny; iy++)
                for (int ix = 0; ix <= nx; ix++)
                {
                    float u = ix / (float)nx, w = iy / (float)ny, a = (float)HeatLightning.TexAlpha(u * 128, (1 - w) * 64);
                    v.Add(new Vector3(u - .5f, w - .5f, 0)); col.Add(new Color(a, a, a, 1));
                }
            for (int iy = 0; iy < ny; iy++)
                for (int ix = 0; ix < nx; ix++)
                {
                    int a = iy * (nx + 1) + ix, b = a + 1, c = a + nx + 1, d = c + 1;
                    tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(b); tri.Add(c); tri.Add(d);
                }
            var m = new Mesh { name = "Heat lightning" };
            m.SetVertices(v); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds();
            return m;
        }

        // a 1 × 1 square facing the camera split into nx × ny cells, white
        static Mesh Grid(int nx, int ny)
        {
            var v = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
            for (int iy = 0; iy <= ny; iy++)
                for (int ix = 0; ix <= nx; ix++) { v.Add(new Vector3(ix / (float)nx - .5f, iy / (float)ny - .5f, 0)); col.Add(Color.white); }
            for (int iy = 0; iy < ny; iy++)
                for (int ix = 0; ix < nx; ix++)
                {
                    int a = iy * (nx + 1) + ix, b = a + 1, c = a + nx + 1, d = c + 1;
                    tri.Add(a); tri.Add(c); tri.Add(b); tri.Add(b); tri.Add(c); tri.Add(d);
                }
            var m = new Mesh { name = "Sprite grid" };
            if (v.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(v); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds();
            return m;
        }

        // moonDraw on the disc's vertex colours (the picture's top row is the square's top)
        void MoonColours(double p)
        {
            var v = new List<Vector3>(); moonDisc.GetVertices(v);
            var col = new Color[v.Count]; var o = new double[4];
            for (int k = 0; k < v.Count; k++)
            {
                MoonPath.Pixel(p, (v[k].x + .5) * 64 - .5, (.5 - v[k].y) * 64 - .5, o);
                col[k] = new Color((float)o[0], (float)o[1], (float)o[2], (float)o[3]);
            }
            moonDisc.colors = col;
        }

        // cmRay: the point at distance d from the camera through the screen point (nx, ny) (−1..1)
        Vector3 CmRay(double nx, double ny, float d)
        {
            var r = Cam.ViewportPointToRay(new Vector3((float)(nx + 1) / 2, (float)(ny + 1) / 2, 0));
            return Cam.transform.position + r.direction.normalized * d;
        }

        // the point of the still sea seen at (nx, ny) of the screen; d far along the ray where it meets no sea
        Vector3 OnSea(double nx, double ny, float d)
        {
            var o = Cam.transform.position; var r = (CmRay(nx, ny, 1) - o).normalized; float y = (float)LandShape.WATER + .04f;
            return r.y < -.02f && o.y > y ? o + r * ((y - o.y) / r.y) : o + r * d;
        }

        // the comet's head (two glow points, sizes .9 and .3 × d / 7) and its two tails (camera-facing quads, alpha k at the head).
        // On the island U455 (step U678) no sky is in view, and it would hang over the roofs: there the sea mirrors it, tails downwards
        void CometDraw(Comet cm)
        {
            bool sea = View.Land.ArtRevision >= 455; float d = (float)(View.Comet.CamDist() * .5), down = sea ? -1 : 1;
            Vector3 At(double nx, double ny) => sea ? OnSea(nx, ny, d) : CmRay(nx, ny, d);
            Vector3 h = At(cm.Nx, Comet.NY), fw = Cam.transform.forward; var rot = Cam.transform.rotation; var size = Vector3.one;
            if (sea) { d = (h - Cam.transform.position).magnitude; fw.y = 0; rot = Quaternion.LookRotation(Vector3.down, fw); fw = Vector3.down; size.y = 1.4f; }
            if (sea)      // step U1168
            {
                if (cmSea == null) { var sh = Shader.Find("TerraMir/Comet"); if (sh != null) { cmSea = new Material(sh) { renderQueue = 3009 }; cmStrip = new Mesh { name = "Comet on the sea", vertices = new[] { new Vector3(-.3f, -.5f, 0), new Vector3(1.05f, -.5f, 0), new Vector3(-.3f, .5f, 0), new Vector3(1.05f, .5f, 0) }, triangles = new[] { 0, 2, 1, 1, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 4) }; } }
                if (cmSea != null) { Vector3 tail = At(cm.Nx + .34 * cm.Sx, Comet.NY - .30) - h; var at = Matrix4x4.identity; at.SetColumn(0, tail); at.SetColumn(1, Vector3.Cross(tail, Vector3.up) * cm.Sx); at.SetColumn(2, Vector3.up); Vector4 o = h; o.w = 1; at.SetColumn(3, o); cmSea.SetFloat(BrightId, (float)cm.K); Draws.One(cmStrip, at, cmSea, 0, null, 0, null, ShadowCastingMode.Off, false); return; }
            }
            cmMat.SetFloat("_ZTest", (float)(sea ? CompareFunction.LessEqual : CompareFunction.Always));
            var hc = C(Evening.Lin(Comet.HEAD)); hc.a = (float)cm.HeadOp; cmHeadP.SetVector(ColorId, hc);
            cmCoreP.SetVector(ColorId, new Vector4(1, 1, 1, (float)cm.CoreOp));
            Draws.One(cmGlow, Matrix4x4.TRS(h, rot, size * (.9f * d / 7)), cmMat, 0, null, 0, cmHeadP, ShadowCastingMode.Off, false);
            Draws.One(cmGlow, Matrix4x4.TRS(h, rot, size * (.3f * d / 7)), cmMat, 0, null, 0, cmCoreP, ShadowCastingMode.Off, false);
            CmQuad(0, h, At(cm.Nx + .36 * cm.Sx, Comet.NY + .26 * down), .004f * d, .022f * d, Comet.ION, (float)(cm.K * .85), fw);
            CmQuad(6, h, At(cm.Nx + .24 * cm.Sx, Comet.NY + .22 * down), .007f * d, .045f * d, Comet.DUST, (float)(cm.K * .6), fw);
            cmTail.vertices = cmV; cmTail.colors = cmC; cmTail.RecalculateBounds();
            Draws.One(cmTail, Matrix4x4.identity, cmMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // cmQuad: a band from the head H (half width wh, alpha k) to the tail end T (half width wt, alpha 0), across the view
        void CmQuad(int o, Vector3 hd, Vector3 tl, float wh, float wt, int hex, float k, Vector3 fw)
        {
            var n = Vector3.Cross(tl - hd, fw).normalized;
            var col = new Color(((hex >> 16) & 255) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f, 1);
            Vector3[] q = { hd, hd, tl, hd, tl, tl }; float[] w = { wh, -wh, wt, -wh, -wt, wt };
            for (int e = 0; e < 6; e++) { cmV[o + e] = q[e] + n * w[e]; var c = col; c.a = e == 0 || e == 1 || e == 3 ? k : 0; cmC[o + e] = c; }
        }

        // eclDraw on the disc's vertex colours: the full moon in the Earth's shadow at x (step U549)
        void EclipseColours(double x)
        {
            var v = new List<Vector3>(); moonDisc.GetVertices(v);
            var col = new Color[v.Count]; var o = new double[4];
            for (int k = 0; k < v.Count; k++)
            {
                LunarEclipse.Picture(x, (v[k].x + .5) * 64 - .5, (.5 - v[k].y) * 64 - .5, o);
                col[k] = new Color((float)(o[0] / 255), (float)(o[1] / 255), (float)(o[2] / 255), (float)(o[3] / 255));
            }
            moonDisc.colors = col;
        }

        // a glint: PlaneGeometry(1, .16) laid flat, white
        static Mesh Glint()
        {
            var m = new Mesh { name = "Moon glint" };
            if (BuildingView.Soft)                     // step U749: bright in the middle and gone at its edge, thinner toward its ends, as light on a small wave
            {
                const int N = 14; var v = new List<Vector3> { Vector3.zero }; var c = new List<Color> { Color.white }; var t = new List<int>();
                for (int r = 1; r < 4; r++) for (int k = 0; k < N; k++) { float w = Mathf.PI * 2 * k / N, x = Mathf.Cos(w), y = Mathf.Sin(w), far = r == 1 ? .3f : r == 2 ? .62f : 1, light = r == 1 ? .8f : r == 2 ? .26f : 0; v.Add(new Vector3(x * .72f * far, 0, y * .2f * far * (1 - .45f * x * x))); c.Add(new Color(light, light, light, 1)); }
                for (int k = 0; k < N; k++) { int j = (k + 1) % N; t.Add(0); t.Add(1 + j); t.Add(1 + k); for (int r = 0; r < 2; r++) { int p = 1 + r * N + k, q = 1 + r * N + j; t.Add(p); t.Add(q); t.Add(p + N); t.Add(q); t.Add(q + N); t.Add(p + N); } }
                m.SetVertices(v); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
            }
            m.SetVertices(new List<Vector3> { new Vector3(-.5f, 0, -.08f), new Vector3(.5f, 0, -.08f), new Vector3(.5f, 0, .08f), new Vector3(-.5f, 0, .08f) });
            m.SetColors(new List<Color> { Color.white, Color.white, Color.white, Color.white });
            m.SetTriangles(new List<int> { 0, 2, 1, 0, 3, 2 }, 0); m.RecalculateBounds();
            return m;
        }

        // a 1 × 1 × 1 box with white vertex colours (BoxGeometry(1, 1, 1) for the storm's strokes)
        static Mesh WhiteBox()
        {
            var v = new List<Vector3>(); var tri = new List<int>();
            Vector3[] n = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            foreach (var f in n)
            {
                Vector3 a = new Vector3(f.y, f.z, f.x), b = Vector3.Cross(f, a); int o = v.Count;
                v.Add((f - a - b) * .5f); v.Add((f + a - b) * .5f); v.Add((f + a + b) * .5f); v.Add((f - a + b) * .5f);
                tri.Add(o); tri.Add(o + 1); tri.Add(o + 2); tri.Add(o); tri.Add(o + 2); tri.Add(o + 3);
            }
            var col = new List<Color>(); for (int k = 0; k < v.Count; k++) col.Add(Color.white);
            var m = new Mesh { name = "Storm stroke" };
            m.SetVertices(v); m.SetColors(col); m.SetTriangles(tri, 0); m.RecalculateBounds();
            return m;
        }

        // a three.js matrix (column-major, z toward the viewer) to Unity (z mirrored)
        static Matrix4x4 ThreeM(double[] e)
        {
            var m = new Matrix4x4();
            m.m00 = (float)e[0]; m.m01 = (float)e[4]; m.m02 = -(float)e[8]; m.m03 = (float)e[12];
            m.m10 = (float)e[1]; m.m11 = (float)e[5]; m.m12 = -(float)e[9]; m.m13 = (float)e[13];
            m.m20 = -(float)e[2]; m.m21 = -(float)e[6]; m.m22 = (float)e[10]; m.m23 = -(float)e[14];
            m.m33 = 1;
            return m;
        }

        static Color C(double[] lin) => new Color((float)lin[0], (float)lin[1], (float)lin[2], 1);

        // PlaneGeometry(s, s) in the XY plane, both faces
        static Mesh Quad(float s)
        {
            float h = s / 2;
            var m = new Mesh { name = "Window" };
            m.vertices = new[] { new Vector3(-h, -h, 0), new Vector3(h, -h, 0), new Vector3(-h, h, 0), new Vector3(h, h, 0) };
            m.triangles = new[] { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2 };
            m.RecalculateBounds();
            return m;
        }

        // CircleGeometry(r, n).rotateX(-PI/2) with the colour (1, .78, .42) at the centre and black at the rim
        static Mesh Pool(float r, int n)
        {
            var v = new Vector3[n + 2]; var col = new Color[n + 2]; var tri = new int[n * 3];
            v[0] = Vector3.zero; col[0] = new Color(1, .78f, .42f, 1);
            for (int k = 0; k <= n; k++)
            {
                float a = 2 * Mathf.PI * k / n;
                v[k + 1] = new Vector3(r * Mathf.Cos(a), 0, r * Mathf.Sin(a)); col[k + 1] = Color.black;
            }
            for (int k = 0; k < n; k++) { tri[k * 3] = 0; tri[k * 3 + 1] = k + 2; tri[k * 3 + 2] = k + 1; }
            var m = new Mesh { name = "Door pool" };
            m.vertices = v; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        // ConeGeometry(r, len, n, 1, true).translate(0, -len/2, 0).rotateZ(PI/2): the tip at the lamp, the open end
        // len along +x; both faces (DoubleSide)
        static Mesh Cone(float r, float len, int n)
        {
            var v = new Vector3[n + 2]; var tri = new List<int>();
            v[0] = Vector3.zero;
            for (int k = 0; k <= n; k++)
            {
                float a = 2 * Mathf.PI * k / n;
                v[k + 1] = new Vector3(len, r * Mathf.Cos(a), r * Mathf.Sin(a));
            }
            for (int k = 1; k <= n; k++) { tri.Add(0); tri.Add(k); tri.Add(k + 1); tri.Add(0); tri.Add(k + 1); tri.Add(k); }
            var m = new Mesh { name = "Lighthouse beam" };
            m.vertices = v; m.SetTriangles(tri, 0);
            m.RecalculateBounds();
            return m;
        }

        // SphereGeometry(r, w, h): white, so the glow takes the material's colour
        static Mesh Ball(float r, int w, int h)
        {
            var v = new List<Vector3>(); var tri = new List<int>();
            for (int iy = 0; iy <= h; iy++)
                for (int ix = 0; ix <= w; ix++)
                {
                    float u = (float)ix / w, q = (float)iy / h;
                    v.Add(new Vector3(-r * Mathf.Cos(u * 2 * Mathf.PI) * Mathf.Sin(q * Mathf.PI), r * Mathf.Cos(q * Mathf.PI), r * Mathf.Sin(u * 2 * Mathf.PI) * Mathf.Sin(q * Mathf.PI)));
                }
            for (int iy = 0; iy < h; iy++)
                for (int ix = 0; ix < w; ix++)
                {
                    int a = iy * (w + 1) + ix + 1, b = iy * (w + 1) + ix, c = (iy + 1) * (w + 1) + ix, d = (iy + 1) * (w + 1) + ix + 1;
                    if (iy != 0) { tri.Add(a); tri.Add(b); tri.Add(d); }
                    if (iy != h - 1) { tri.Add(b); tri.Add(c); tri.Add(d); }
                }
            var m = new Mesh { name = "Lantern glow" };
            m.SetVertices(v); m.SetTriangles(tri, 0);
            var col = new Color[v.Count];
            for (int k = 0; k < col.Length; k++) col[k] = Color.white;
            m.colors = col;
            m.RecalculateBounds();
            return m;
        }

        // the way to the sun or the moon. While the light of a photograph is chosen it stands as that light has it, and it goes there and back within a moment (step U904)
        Vector3 toward; bool aside;
        // step U1137: a falling star (Core/FallingStars) as one thread of light with a bright head
        void Starfall()
        {
            var sky = View.FallingStars; var star = sky != null ? sky.S : null; if (star == null || star.T >= 1 || !sky.Lights[0].On || Cam == null || View.Land.ArtRevision < 455) return;
            if (starMat == null)
            {
                var sh = Shader.Find("TerraMir/Starfall"); if (sh == null) return; starMat = new Material(sh) { renderQueue = 3010 };
                strip = new Mesh { name = "Falling star", vertices = new[] { new Vector3(0, -1, 0), new Vector3(1, -1, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0) }, triangles = new[] { 0, 2, 1, 1, 2, 3 }, bounds = new Bounds(Vector3.zero, Vector3.one * 4) };
            }
            Vector3 At(double u) { var p = FallingStars.Head(star, u); return LandView.ToWorld(p[0], p[1], p[2]); }
            Vector3 head = At(star.T), look = head - Cam.transform.position, way = head - At(star.T - .50), across = Vector3.Cross(way, look).normalized; float half = look.magnitude * .050f; way = way.normalized * Mathf.Max(half, way.magnitude * Mathf.Min(1, (float)star.T * 4));
            var m = Matrix4x4.identity; m.SetColumn(0, way); m.SetColumn(1, across * half); m.SetColumn(2, Vector3.Cross(way, across).normalized * half); Vector4 end = head - way; end.w = 1; m.SetColumn(3, end);
            starMat.SetVector(StreakId, new Vector4(way.magnitude / half, (float)sky.Lights[0].Alpha * 1.25f, (float)star.T, 0)); Draws.One(strip, m, starMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        Vector3 Toward(double t)
        {
            var a = SunPath.At(Hold < 0 ? t : SunPath.When(Hold)); var to = new Vector3((float)a[0], (float)a[1], (float)a[2]); aside |= Hold >= 0; if (!aside || toward == Vector3.zero) return toward = to;
            toward = Vector3.Lerp(toward, to, 1 - Mathf.Exp(-4 * Mathf.Min(Time.unscaledDeltaTime, .1f))).normalized; if (Hold < 0 && Vector3.Dot(toward, to) > .99999f) aside = false; return toward;
        }

        void Update()
        {
            if (View == null || View.Sites == null) return;
            double t = Time.time, e = Evening.At(t); held += System.Math.Max(-Time.unscaledDeltaTime / 1.1, System.Math.Min(Time.unscaledDeltaTime / 1.1, (Hold < 0 ? 0 : Hold - e) - held)); e = System.Math.Max(0, System.Math.Min(1, e + held));
            Eve = e;

            // updateWeather: sky and fog, sun and sky light (colours blend in linear light, the camera takes sRGB)
            var wea = View.Weather; string cur = wea != null ? wea.Cur : "clear"; double k = wea != null ? wea.K : 0;
            var hl = View.HeatLightning; double heat = 0;   // step U541: the heat lightning lights the sky
            if (hl != null) { hl.Update(Mathf.Min(Time.deltaTime, .1f), t); heat = hl.Glow; }
            var stm = View.Thunderstorm;   // step U542: the storm darkens the sky, its bolts light it
            if (stm != null) stm.Update(Mathf.Min(Time.deltaTime, .1f), t);
            var skyLin = HeatLightning.Tint(Weather.Sky(e, cur, k), heat);
            if (stm != null) skyLin = stm.Tint(skyLin);
            var sky = C(skyLin).gamma; bool dusk = View.Land.ArtRevision >= 455;   // step U678: a dusk of its own
            if (dusk) { var a = Dusk.Sky(new double[] { sky.r, sky.g, sky.b }, e); sky = new Color((float)a[0], (float)a[1], (float)a[2], 1); }
            double rain = cur == "rain" || cur == "storm" ? k : 0, murk = cur == "fog" ? k : 0; bool walk = dusk && Rig != null && Rig.WalkK > 0;      // step U903: a walk has a sky, and its evening mist is warm
            if (walk) { var a = Heaven.Haze(new double[] { sky.r, sky.g, sky.b }, e, rain, murk); sky = Color.Lerp(sky, new Color((float)a[0], (float)a[1], (float)a[2], 1), Rig.WalkK); }
            if (Cam != null) Cam.backgroundColor = sky;
            RenderSettings.fogColor = sky;
            double dist = Rig != null ? Rig.dist : 35;
            RenderSettings.fogStartDistance = (float)(dusk ? Weather.MistNear(dist, cur, k) : Weather.FogNear(dist, cur, k)) + 22f * (1f - (float)k); RenderSettings.fogEndDistance = (float)(dusk ? Weather.MistFar(dist, cur, k) : Weather.FogFar(dist, cur, k)) + 45f * (1f - (float)k);
            if (Rig != null && Rig.WalkK > 0) { float a = Rig.WalkK, wet = 1 - .45f * (float)k; RenderSettings.fogStartDistance = Mathf.Lerp(RenderSettings.fogStartDistance, 14 * wet, a); RenderSettings.fogEndDistance = Mathf.Lerp(RenderSettings.fogEndDistance, 88 * wet, a); }      // step U875: on a walk the far shores and the sea melt into the sky
            var way = Toward(t); if (walk) (heaven ??= new HeavenView()).Draw(Cam, e, sky, rain, murk, t, way, Rig.WalkK, View.Comet); else if (walked) HeavenView.Leave(); walked = walk;
            if (Sun != null) { Sun.color = Color.Lerp(new Color(1f,.96f,.86f), C(Evening.Sun(e)).gamma, (float)e); Sun.intensity = (float)(Weather.SunK(e, cur, k) / System.Math.PI) * 1.08f * (stm != null ? (float)stm.SunK : 1f); }
            float hk = (float)(Weather.HemiK(e, cur, k) / System.Math.PI) * (float)(1 + heat * HeatLightning.SKY_K) * (stm != null ? (float)stm.HemiK : 1f);
            Shader.SetGlobalVector(HemiSkyId, (Vector4)(C(Evening.Hemi(e)) * hk * 1.04f));
            Shader.SetGlobalVector(HemiGroundId, (Vector4)(BOUNCE * hk));
            if (dusk)
            {
                Color Of(double[] v) => new Color((float)v[0], (float)v[1], (float)v[2], 1);
                if (Sun != null) { Sun.color = Of(Dusk.Sun(e)); Sun.intensity *= (float)(Dusk.SunK(e) / (1 - .2 * e)); }   // the page's own fifth taken back
                if (Sun != null) { float dull = (float)(rain + .9 * murk); Sun.intensity *= 1 - .30f * dull; Sun.color = Color.Lerp(Sun.color, new Color(.86f, .93f, 1f), .75f * dull); Sun.shadowStrength = Mathf.Lerp(.78f, .34f, dull); }      // step U1134: under the clouds the light is even and cool
                if (Sun != null && Moves) { Sun.transform.rotation = Quaternion.LookRotation(-way); Sun.intensity *= (float)SunPath.Over(way.y); }   // step U870
                hk *= (float)(Dusk.HemiK(e) / (1 - .1 * e)); var h = Of(Dusk.Hemi(e)).linear; h *= Color.Lerp(Color.white, new Color(.90f, .97f, 1.06f), (float)rain);
                Shader.SetGlobalVector(HemiSkyId, (Vector4)(h * hk * 1.04f)); Shader.SetGlobalVector(HemiGroundId, (Vector4)(BOUNCE * h * hk));
                Shader.SetGlobalFloat(LampsId, (float)e);   // the windows of the island's own buildings (step U679)
                var n = Dusk.Night(e); Shader.SetGlobalVector(NightId, new Vector4((float)n[0], (float)n[1], (float)n[2], 0)); n = Dusk.Moon(e); Shader.SetGlobalVector(MoonlitId, new Vector4((float)n[0], (float)n[1], (float)n[2], (float)n[3]));
                Shader.SetGlobalVector(SeaDayId, new Vector4(way.x, way.y, way.z, (float)((1 - e) * (1 - rain) * (1 - murk)) * (1f - (Rig != null ? Rig.WalkK : 0))));      // step U976: the wind's lanes and the sun's glitter on the open sea; a walk has its own path of light
                Shader.SetGlobalVector(CloudLitId, HeavenView.Of(Heaven.Lit(e, rain), Heaven.LowK(e, rain))); Shader.SetGlobalVector(CloudDimId, HeavenView.Of(Heaven.Dim(e, rain)));      // step U908
            }

            if (hl != null && hl.Visible && heatMat != null && Cam != null)
            {
                var hc = C(Evening.Lin(HeatLightning.COL)); hc.a = (float)hl.Opacity;
                heatMat.SetVector(ColorId, hc);
                Draws.One(heatMesh, Matrix4x4.TRS(LandView.ToWorld(hl.X, hl.Y, hl.Z), Cam.transform.rotation, new Vector3((float)hl.Sx, (float)hl.Sy, 1)), heatMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }

            if (stm != null && stm.Visible && stmBoltMat != null && Cam != null)
            {
                var stmBc = C(Evening.Lin(Thunderstorm.BOLT)); stmBc.a = (float)stm.BoltOp; stmBoltMat.SetVector(ColorId, stmBc);
                var stmGc = C(Evening.Lin(Thunderstorm.GLOW)); stmGc.a = (float)stm.GlowOp; stmGlowMat.SetVector(ColorId, stmGc);
                var stmSc = C(Evening.Lin(Thunderstorm.SPRITE)); stmSc.a = (float)stm.SprOp; stmSprMat.SetVector(ColorId, stmSc);
                for (int sg = 0; sg < stm.Count; sg++)
                {
                    Draws.One(stmBox, ThreeM(stm.M[sg]), stmBoltMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                    Draws.One(stmBox, ThreeM(stm.G[sg]), stmGlowMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                }
                Draws.One(heatMesh, Matrix4x4.TRS(LandView.ToWorld(stm.X, stm.Y, stm.Z), Cam.transform.rotation, new Vector3((float)stm.Sx, (float)stm.Sy, 1)), stmSprMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }

            Starfall();
            var mp = View.MoonPath;   // step U545: the moon path on the sea
            if (mp != null && Cam != null)
            {
                mp.Update(Mathf.Min(Time.deltaTime, .1f), t);
                var ecl = View.LunarEclipse;   // step U549: the lunar eclipse, after the moon
                if (ecl != null) ecl.Update(Mathf.Min(Time.deltaTime, .1f), t);
                bool lying = View.Land.ArtRevision >= 455 && MoonSea.Ready; if (lying) { if (mp.Changed) { mp.Changed = false; double ph = mp.Ph / 8.0; MoonSea.Paint((x, y, o) => MoonPath.Pixel(ph, x, y, o)); } if (ecl != null && ecl.Redraw) { ecl.Redraw = false; double sx = ecl.X; MoonSea.Paint((x, y, o) => { LunarEclipse.Picture(sx, x, y, o); for (int k = 0; k < 4; k++) o[k] /= 255; }); } MoonSea.Draw(mp); }      // step U798
                if (mp.Changed && moonDisc != null) { mp.Changed = false; MoonColours(mp.Ph / 8.0); }
                if (ecl != null && ecl.Redraw && moonDisc != null) { ecl.Redraw = false; EclipseColours(ecl.X); }
                var mrot = Cam.transform.rotation;
                if (mp.On && moonMat != null && !lying)
                {
                    moonMat.SetVector(ColorId, new Vector4(1, 1, 1, (float)mp.SpOp));
                    Draws.One(moonDisc, Matrix4x4.TRS(LandView.ToWorld(mp.SpX, mp.SpY, mp.SpZ), mrot, new Vector3((float)mp.SpSx, (float)mp.SpSy, 1)), moonMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                    if (moonGlowMat != null)
                    {
                        moonGlowMat.SetVector(ColorId, new Vector4((float)mp.GlR, (float)mp.GlG, (float)mp.GlB, (float)mp.GlOp));
                        Draws.One(moonHalo, Matrix4x4.TRS(LandView.ToWorld(mp.SpX, mp.SpY, mp.SpZ), mrot, new Vector3((float)mp.GlSx, (float)mp.GlSy, 1)), moonGlowMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                    }
                }
                if (mp.Count > 0 && moonGlintMat != null)
                {
                    float mo = (float)mp.Opacity * (lying ? .55f : 1);
                    for (int g = 0; g < mp.Count; g++) { moonM[g] = ThreeM(mp.M[g]); var cl = mp.Col[g]; moonC[g] = new Vector4((float)cl[0] * mo, (float)cl[1] * mo, (float)cl[2] * mo, 1); }
                    moonProps.Clear(); moonProps.SetVectorArray(ColorId, moonC);
                    Draws.Instanced(moonGlint, 0, moonGlintMat, moonM, mp.Count, moonProps, ShadowCastingMode.Off, false);
                }
            }

            var cm = View.Comet;   // step U551: the comet, placed on the screen at half the camera's distance
            if (cm != null && Cam != null)
            {
                cm.Update(Mathf.Min(Time.deltaTime, .1f), t);
                if (cm.Vis && cmMat != null && !(walk && Rig.WalkK > .4f)) CometDraw(cm);   // step U1168: a walk has it in its sky (HeavenView); it had lain flat in the air before the camera there
            }

            // the lit windows and the door pools, found again once a second
            if (Evening.LightsOn(e))
            {
                if (lodge != null && lodge.Opened != bared) { bared = lodge.Opened; winT = 0; }      // a house whose roof goes off has no light behind its panes (step U1190)
                if ((winT -= Time.deltaTime) <= 0)
                {
                    winT = 1;
                    if (eve.Own == null && dusk) { var houses = View.GetComponent<SiteView>(); if (houses != null) { eve.Own = houses.Lamps; eve.More = houses.Panes; lodge = houses; eve.Bared = b => b == lodge.Opened; } }
                    eve.Refresh(View.Sites, View.Land, View.Lands);
                    winM.Clear(); doorM.Clear();
                    for (int wi = 0; wi < eve.Windows.Count; wi++)
                    {
                        var w = eve.Windows[wi];
                        winM.Add(Matrix4x4.TRS(LandView.ToWorld(w[0], w[1], w[2]), Quaternion.Euler(0, -(float)(eve.WinTurn[wi] * Mathf.Rad2Deg), 0), w.Length > 4 ? new Vector3((float)w[3] / .2f, (float)w[4] / .2f, 1) : Vector3.one));
                    }
                    foreach (var d in eve.Doors) doorM.Add(Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, new Vector3(.62f, 1, .5f)));
                }
                if (winMat != null && winM.Count > 0)
                {
                    var wc = C(Evening.Lin(Evening.WIN)); wc.a = (float)Evening.WinOpacity(e);
                    winMat.SetVector(ColorId, wc);   // already linear: SetColor would convert it again
                    Draws.Instanced(quad, 0, winMat, winM, null, ShadowCastingMode.Off, false);
                }
                if (poolMat != null && doorM.Count > 0 && !LamplightView.On)
                {
                    poolMat.SetVector(ColorId, new Vector4(1, 1, 1, (float)Evening.PoolOpacity(e, t)));
                    Draws.Instanced(pool, 0, poolMat, doorM, null, ShadowCastingMode.Off, false);
                }
            }
            else winT = 0;

            // the lanterns' glow and pools (placeGlow; glowMesh.visible = poolMesh.visible = eve > .02)
            if (Evening.LightsOn(e))
            {
                int lifted = View.Decor != null ? View.Decor.Lifted : -1;
                int lit = View.LampLighter != null ? View.LampLighter.Version : 0;   // step U604
                if (View.Land.SetVersion != lampSeen || View.GroundVersion != lampGround || lifted != lampLift || lit != lampLit)
                {
                    lampSeen = View.Land.SetVersion; lampGround = View.GroundVersion; lampLift = lifted; lampLit = lit;
                    lampM.Clear(); lampP.Clear();
                    foreach (var l in Evening.Lamps(View.Land, lifted))
                    {
                        var size = Vector3.one * (View.LampLighter != null ? (float)View.LampLighter.Glow((int)l[4]) : 1f);
                        lampM.Add(Matrix4x4.TRS(LandView.ToWorld(l[0], l[1], l[2]), Quaternion.identity, size));
                        lampP.Add(Matrix4x4.TRS(LandView.ToWorld(l[0], l[3], l[2]), Quaternion.identity, size));
                    }
                }
                if (LamplightView.On && lampM.Count + LamplightView.Quay.Count > 0 && Cam != null)      // step U792: a soft shine round the lantern and a bright flame in it, not a flat ball
                {
                    if (softMat == null) { var spark = Shader.Find("TerraMir/Spark"); if (spark != null) { softMat = new Material(spark) { enableInstancing = true, renderQueue = 3004 }; flameMat = new Material(softMat); soft = NightLightsView.Soft(); } }
                    int n = Mathf.Min(lampM.Count, shineM.Length); float a = (float)Evening.LampOpacity(e, t); var turn = Cam.transform.rotation; var eye = Cam.transform.position;
                    for (int q = 0; q < n; q++) { var m = lampM[q]; Vector3 at = m.GetColumn(3); at += (eye - at).normalized * .5f; shineM[q] = Matrix4x4.TRS(at, turn, Vector3.one * 1.9f * m.m00); coreM[q] = Matrix4x4.TRS(at, turn, Vector3.one * .42f * m.m00); }
                    foreach (var l in LamplightView.Quay) { if (n >= shineM.Length) break; Vector3 at = LandView.ToWorld(l.X, l.Y, l.Z); at += (eye - at).normalized * .4f; float size = Mathf.Clamp((float)l.Size * 11, .7f, 1.25f); shineM[n] = Matrix4x4.TRS(at, turn, Vector3.one * 1.8f * size); coreM[n++] = Matrix4x4.TRS(at, turn, Vector3.one * .36f * size); }      // step U797: the lanterns of the pier and the quay
                    if (softMat != null)      // step U1137: a material for each. One colour in a property block reaches only the first of many instances in Unity: all lanterns but one were white and glaring
                    {
                        softMat.SetVector(ColorId, new Vector4(.62f * a, .34f * a, .11f * a, 1)); Draws.Instanced(soft, 0, softMat, shineM, n, null, ShadowCastingMode.Off, false);
                        flameMat.SetVector(ColorId, new Vector4(1.5f * a, 1.05f * a, .50f * a, 1)); Draws.Instanced(soft, 0, flameMat, coreM, n, null, ShadowCastingMode.Off, false);
                    }
                }
                else if (lampMat != null && lampM.Count > 0)
                {
                    var lc = C(Evening.Lin(Evening.LAMP)); lc.a = (float)Evening.LampOpacity(e, t);
                    lampMat.SetVector(ColorId, lc);
                    Draws.Instanced(ball, 0, lampMat, lampM, null, ShadowCastingMode.Off, false);
                }
                if (poolMat != null && lampP.Count > 0 && !LamplightView.On)
                {
                    poolMat.SetVector(ColorId, new Vector4(1, 1, 1, (float)Evening.PoolOpacity(e, t)));
                    Draws.Instanced(pool, 0, poolMat, lampP, null, ShadowCastingMode.Off, false);
                }
            }

            // updateBeam: the restored lighthouse turns its beam (rotation.y = time × .7)
            var lamp = View.Land.ArtRevision >= 455 ? null : Evening.Beam(View.Sites, View.Land, e);   // from step U689 NightLightsView draws the U455 island's
            if (lamp != null && beamMat != null)
            {
                var bc = C(Evening.Lin(Evening.BEAM)); bc.a = (float)Evening.BeamOpacity(e);
                beamMat.SetVector(ColorId, bc);
                var rot = Quaternion.Euler(0, -(float)(Evening.BeamYaw(t) * Mathf.Rad2Deg), 0);
                Draws.One(cone, Matrix4x4.TRS(LandView.ToWorld(lamp[0], lamp[1], lamp[2]), rot, Vector3.one), beamMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
            // updateObsLens: the restored observatory's lens (step U668)
            var glass = Evening.Lens(View.Sites, View.Land, e);
            if (glass != null && lensMat != null)
            {
                var gc = C(Evening.Lin(Evening.BEAM)); gc.a = (float)Evening.LensOpacity(e, t); lensMat.SetVector(ColorId, gc);
                Draws.One(lens, Matrix4x4.TRS(LandView.ToWorld(glass[0], glass[1], glass[2]), Quaternion.identity, Vector3.one), lensMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }
    }
}
