// Draws the stable's paddock horse (step U94) with Core/Stable, from meshes.json: the body and the head of the bay horse
// (hrsB and hrsH in the colour 0xb07040, stb_hb0 and stb_hh0), its head turning down to graze and up to look about
// (kid68 at HRS_PV), its soft shadow (blob70), and while it rolls the puffs of dust (hrlPf: an icosahedron, 0xd6c7a6 at
// 45 %). Step U95: the cart (GEO.crt70, its two wheels turning as it rolls, logs and stone or hay on it) with the dark
// horse in the shafts (0x5e3c26, stb_hb1 and stb_hh1), its head bobbing as it walks, and their shadows. The stable's
// life runs here each frame.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class StableView : MonoBehaviour
    {
        public LandView View;

        Mesh body, head, blob, puff, body1, head1, cart, wheel, load, hay;
        Material smoothMat, blobMat, puffMat;

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/meshes");
            var smooth = Shader.Find("TerraMir/Smooth");
            var blobShader = Shader.Find("TerraMir/Blob");
            if (json == null || smooth == null || blobShader == null) { Debug.LogError("TerraMir: meshes.json or the Smooth/Blob shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var d in JsonUtility.FromJson<MeshSet>(json.text).meshes)
            {
                if (d.name == "stb_hb0") body = SiteView.Flat(d, gamma);
                else if (d.name == "stb_hh0") head = SiteView.Flat(d, gamma);
                else if (d.name == "gst_blob") blob = FloraView.ToMesh(d, false);
                else if (d.name == "hrl_puff") puff = FloraView.ToMesh(d, false);
                else if (d.name == "stb_hb1") body1 = SiteView.Flat(d, gamma);
                else if (d.name == "stb_hh1") head1 = SiteView.Flat(d, gamma);
                else if (d.name == "crt_body") cart = SiteView.Flat(d, gamma);
                else if (d.name == "crt_wheel") wheel = SiteView.Flat(d, gamma);
                else if (d.name == "crt_load") load = SiteView.Flat(d, gamma);
                else if (d.name == "crt_hay") hay = SiteView.Flat(d, gamma);
            }
            if (body == null || head == null || blob == null || puff == null || body1 == null || head1 == null || cart == null || wheel == null || load == null || hay == null)
            { Debug.LogError("TerraMir: meshes.json has no stable horse or cart meshes"); enabled = false; return; }
            smoothMat = new Material(smooth);   // matNoSnow: vertex colours, flat
            blobMat = new Material(blobShader);
            var b = Lin(0x10201c); b.a = .2f; blobMat.SetVector("_Color", b);
            puffMat = new Material(blobShader) { renderQueue = 3004 };   // hrlPf.renderOrder = 4
            var c = Lin(Stable.PUFF_COL); c.a = (float)Stable.PUFF_A; puffMat.SetVector("_Color", c);
        }

        // three.js colours are linear; Unity's Color fields are used as they are by these shaders
        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        static Quaternion Euler(double ry, double rx, double rz) =>
            Quaternion.AngleAxis(-(float)(ry * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(rx * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis((float)(rz * Mathf.Rad2Deg), Vector3.forward);

        // the cart and its horse, as updateStable70 draws them
        void DrawCart(Cart c, double[] p, int own)
        {
            c.Rig(p, own, out double cx, out double cy, out double cz, out double pit, out double hx, out double hy, out double hz, out double sc);
            float t = Time.time, k = (float)c.K;
            bool mv = c.Mv && !View.Stable.Reduced;
            var cb = Matrix4x4.TRS(LandView.ToWorld(cx, cy, cz), Euler(c.A, pit, 0), Vector3.one * (float)sc);
            Graphics.DrawMesh(cart, cb, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
            for (int n = 0; n < 2; n++)   // kid68(crtWM, n, cb, [∓.25, .17, 0], spin)
            {
                var wm = cb * Matrix4x4.TRS(new Vector3(n == 0 ? -(float)Cart.WHEEL[0] : (float)Cart.WHEEL[0], (float)Cart.WHEEL[1], 0), Euler(0, c.Spin, 0), Vector3.one);
                Graphics.DrawMesh(wheel, wm, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
            }
            if (c.Load) Graphics.DrawMesh(c.Hay ? hay : load, cb, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
            Graphics.DrawMesh(blob, Matrix4x4.TRS(LandView.ToWorld(cx, cy - .015, cz), Quaternion.AngleAxis(-(float)(c.A * Mathf.Rad2Deg), Vector3.up), new Vector3(2.4f * k, 1, 2.6f * k)), blobMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            var hb = Matrix4x4.TRS(LandView.ToWorld(hx, hy + (mv ? Mathf.Abs(Mathf.Sin(t * 7)) * .012 : 0), hz), Euler(c.A, 0, 0), Vector3.one * (float)sc);
            Graphics.DrawMesh(body1, hb, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
            var hh = hb * Matrix4x4.TRS(new Vector3((float)Stable.HEAD[0], (float)Stable.HEAD[1], -(float)Stable.HEAD[2]), Euler(0, mv ? .08 + Mathf.Sin(t * 7) * .07 : .3, 0), Vector3.one);
            Graphics.DrawMesh(head1, hh, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
            Graphics.DrawMesh(blob, Matrix4x4.TRS(LandView.ToWorld(hx, hy - .015, hz), Quaternion.AngleAxis(-(float)(c.A * Mathf.Rad2Deg), Vector3.up), new Vector3(1.3f * k, 1, 2.3f * k)), blobMat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        void LateUpdate()
        {
            var st = View.Stable;
            if (st == null) return;
            float dt = Mathf.Min(Time.deltaTime, .1f);
            var s = st.Update(dt);
            if (s != null)
            {
                var p = Evening.Origin(View.Land, s.I, s.J);
                var h = st.H;
                st.Frame(p, out double x, out double y, out double z, out double rx, out double rz);
                // put68 (or hrlPut while it rolls): rotation (rx, a, rz) in the order YXZ, mirrored in z, scale 1.2
                var m = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Euler(h.A, rx, rz), Vector3.one * (float)Stable.SCALE);
                Graphics.DrawMesh(body, m, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
                // kid68(stbHH, 0, base, HRS_PV, hd): the head nods about its neck
                var hm = m * Matrix4x4.TRS(new Vector3((float)Stable.HEAD[0], (float)Stable.HEAD[1], -(float)Stable.HEAD[2]), Euler(0, h.Hd, 0), Vector3.one);
                Graphics.DrawMesh(head, hm, smoothMat, 0, null, 0, null, ShadowCastingMode.On, true);
                // blobAt70(blobS70, 0, …, a, 1.3, 2.3)
                var bm = Matrix4x4.TRS(LandView.ToWorld(p[0] + h.X, p[1] + .005, p[2] + h.Z), Quaternion.AngleAxis(-(float)(h.A * Mathf.Rad2Deg), Vector3.up), new Vector3((float)Stable.BLOB_X, 1, (float)Stable.BLOB_Z));
                Graphics.DrawMesh(blob, bm, blobMat, 0, null, 0, null, ShadowCastingMode.Off, false);
                DrawCart(st.Cart, p, View.Sites.List.IndexOf(s) + 1);
            }
            foreach (var f in st.Puffs)
            {
                float sc = (float)Stable.PuffSize(f);
                Graphics.DrawMesh(puff, Matrix4x4.TRS(LandView.ToWorld(f.X, f.Y, f.Z), Quaternion.identity, Vector3.one * sc), puffMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }
    }
}
