// Draws and moves the children's soap bubbles (step U102) with Core/Bubbles, as the prototype's bubM: a small ball
// (SphereGeometry(.05, 12, 8)) for each bubble in its colour (BUB_COL), see-through and shiny (Shaders/Bubble), growing in,
// wobbling and shrinking away as Bubbles.Look has it. updateBubbles runs here each frame.
// Step U1175: in this game's own picture each is a quad with a film of soap on it (Shaders/Soap), a little larger.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BubbleView : MonoBehaviour
    {
        public LandView View;

        Mesh ball;
        Material mat; bool soap; const float LARGER = 1.3f;
        readonly Matrix4x4[] mats = new Matrix4x4[Bubbles.MAX];
        readonly Vector4[] cols = new Vector4[Bubbles.MAX];
        MaterialPropertyBlock props;
        static readonly int ColorId = Shader.PropertyToID("_Color");

        // Unity native objects must be allocated on the main thread, not in field initializers.
        void Awake()
        {
            props = new MaterialPropertyBlock();
        }

        void Start()
        {
            var film = View != null && View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Soap") : null;
            if (film != null)
            {
                soap = true; mat = new Material(film) { enableInstancing = true }; float r = .05f * LARGER; ball = new Mesh { name = "Soap film" }; ball.vertices = new[] { new Vector3(-r, -r, 0), new Vector3(r, -r, 0), new Vector3(-r, r, 0), new Vector3(r, r, 0) };
                ball.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }; ball.triangles = new[] { 0, 2, 1, 2, 3, 1 }; ball.RecalculateBounds(); return;
            }
            var sh = Shader.Find("TerraMir/Bubble");
            if (sh == null) { Debug.LogError("TerraMir: the Bubble shader is missing"); enabled = false; return; }
            ball = Ball(.05f, 12, 8);
            mat = new Material(sh) { enableInstancing = true };
            mat.SetVector("_Glow", Lin(0x34404c));
            mat.SetVector("_SpecColor", new Vector4(1, 1, 1, 1));
        }

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        // SphereGeometry(r, w, h) with its normals: z mirrored and each triangle turned round, as SiteView.TriMesh does
        static Mesh Ball(float r, int w, int h)
        {
            var v = new List<Vector3>(); var nor = new List<Vector3>(); var tri = new List<int>();
            for (int iy = 0; iy <= h; iy++)
                for (int ix = 0; ix <= w; ix++)
                {
                    float u = (float)ix / w, q = (float)iy / h;
                    var p = new Vector3(-Mathf.Cos(u * 2 * Mathf.PI) * Mathf.Sin(q * Mathf.PI), Mathf.Cos(q * Mathf.PI), -Mathf.Sin(u * 2 * Mathf.PI) * Mathf.Sin(q * Mathf.PI));
                    v.Add(p * r); nor.Add(p);
                }
            for (int iy = 0; iy < h; iy++)
                for (int ix = 0; ix < w; ix++)
                {
                    int a = iy * (w + 1) + ix + 1, b = iy * (w + 1) + ix, c = (iy + 1) * (w + 1) + ix, d = (iy + 1) * (w + 1) + ix + 1;
                    if (iy != 0) { tri.Add(a); tri.Add(d); tri.Add(b); }
                    if (iy != h - 1) { tri.Add(b); tri.Add(d); tri.Add(c); }
                }
            var m = new Mesh { name = "Soap bubble" };
            m.SetVertices(v); m.SetNormals(nor); m.SetTriangles(tri, 0);
            m.RecalculateBounds();
            return m;
        }

        void LateUpdate()
        {
            var bs = View != null ? View.Bubbles : null;
            if (bs == null || ball == null) return;
            bs.Update(Mathf.Min(Time.deltaTime, .05f));
            double t = Time.time;
            int n = 0; var eye = soap ? Camera.main : null; var turn = eye != null ? eye.transform.rotation : Quaternion.identity;
            foreach (var b in bs.List)
            {
                if (n >= Bubbles.MAX) break;
                if (!Bubbles.Look(b, t, out double x, out double y, out double z, out double sx, out double s)) continue;
                mats[n] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), turn, new Vector3((float)sx, (float)s, soap ? 1 + (float)b.Ph : (float)s));
                cols[n] = Lin(Bubbles.COL[b.Col]);
                n++;
            }
            if (n == 0) return;
            props.Clear(); props.SetVectorArray(ColorId, cols);
            Draws.Instanced(ball, 0, mat, mats, n, props, ShadowCastingMode.Off, false);
        }
    }
}
