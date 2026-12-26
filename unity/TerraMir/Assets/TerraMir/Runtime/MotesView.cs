// Step U940: draws what drifts in the air (Core/Motes, Shaders/Motes): one mesh for all of it, which nobody touches again; each frame only says where the middle is and how far the wind has come.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class MotesView : MonoBehaviour
    {
        public LandView View; public CameraRig Rig;

        Material mat; Mesh mesh; Texture2D places, below; Color32[] px; Camera cam; int mask = -1, ground = -1; float next; readonly double[] way = new double[2]; 
        static readonly int MiddleId = Shader.PropertyToID("_Middle"), BoxId = Shader.PropertyToID("_Box"), DriftId = Shader.PropertyToID("_Drift"), TowardId = Shader.PropertyToID("_Toward");
        static readonly int[] KindId = { Shader.PropertyToID("_Sand"), Shader.PropertyToID("_Jungle"), Shader.PropertyToID("_Snow"), Shader.PropertyToID("_Meadow") };

        void Start()
        {
            if (View.Land.ArtRevision < 455) { enabled = false; return; }
            var sh = Shader.Find("TerraMir/Motes"); if (sh == null) { Debug.LogError("TerraMir: the Motes shader is missing"); enabled = false; return; }
            mat = new Material(sh); mesh = Make(); cam = Rig.GetComponent<Camera>();
        }

        static Mesh Make()
        {
            int all = 0; foreach (int each in Motes.EACH) all += each; var v = new Vector3[all * 4]; var uv = new Vector2[v.Length]; var col = new Color[v.Length]; var tri = new int[all * 6];
            for (int k = 0, kind = 0, left = Motes.EACH[0]; k < all; k++, left--)
            {
                if (left == 0) left = Motes.EACH[++kind]; int a = k * 4, t = k * 6; var at = new Vector3((float)TerraMath.Hash(k, 13), (float)TerraMath.Hash(k, 7), (float)TerraMath.Hash(k, 22)); var c = new Color(kind == 0 ? 1 : 0, kind == 1 ? 1 : 0, kind == 2 ? 1 : 0, kind == 3 ? 1 : 0);
                for (int q = 0; q < 4; q++) { v[a + q] = at; uv[a + q] = new Vector2((q & 1) * 2 - 1, (q >> 1) * 2 - 1); col[a + q] = c; }
                tri[t] = a; tri[t + 1] = a + 2; tri[t + 2] = a + 1; tri[t + 3] = a + 1; tri[t + 4] = a + 2; tri[t + 5] = a + 3;
            }
            var m = new Mesh { name = "Motes" }; m.vertices = v; m.uv = uv; m.colors = col; m.triangles = tri; m.bounds = new Bounds(Vector3.zero, Vector3.one * 1000); return m;
        }

        // the picture of the map is made anew when a land comes out of the clouds or the ground has changed
        void Map()
        {
            int open = View.Lands.VisibilityMask(); if (places != null && (mask == open && ground == View.GroundVersion || Time.unscaledTime < next)) return; mask = open; ground = View.GroundVersion; next = Time.unscaledTime + 3;
            var land = View.Land; var b = Motes.Places(land, View.Lands.Hidden); if (px == null) px = new Color32[land.N]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(b[k * 4], b[k * 4 + 1], b[k * 4 + 2], b[k * 4 + 3]);
            Onto(ref places, "_Places"); var g = Motes.Ground(land); for (int k = 0; k < px.Length; k++) px[k] = new Color32(g[k], g[k], g[k], 255); Onto(ref below, "_Ground");
        }
        void Onto(ref Texture2D picture, string name)
        {
            if (picture == null) { picture = new Texture2D(View.Land.W, View.Land.H, TextureFormat.RGBA32, false, true) { name = "Motes", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; mat.SetTexture(name, picture); } picture.SetPixels32(px); picture.Apply(false, false);
        }

        void LateUpdate()
        {
            var weather = View.Weather; var wind = View.Tables.Wind; double e = EveningView.Eve, wet = weather.Cur == "rain" || weather.Cur == "storm" ? weather.K : 0; Motes.Drift(way, wind.A, wind.S, Time.deltaTime); float walk = Rig.WalkK; double much = Motes.Much(wet, Rig.dist, walk); if (much < .01) return; Map();
            bool near = walk > .5f; Vector4 middle = near ? cam.transform.position + cam.transform.forward * (float)Motes.AHEAD : LandView.ToWorld(Rig.tx, 0, Rig.tz); middle.w = (float)Motes.TALL; float side = (float)(near ? Motes.WALK_SIDE : Motes.SIDE); bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; var h = Dusk.Hemi(e); double light = Dusk.HemiK(e);
            for (int k = 0; k < Motes.KINDS; k++) { var p = Motes.PAINT[k]; double s = light * Motes.Shine((Motes.Kind)k, e); var c = new Color((float)(p[0] * h[0] * s), (float)(p[1] * h[1] * s), (float)(p[2] * h[2] * s), 1); if (!gamma) c = c.linear; c.a = (float)(p[3] * much * Motes.Left((Motes.Kind)k, e)); mat.SetVector(KindId[k], c); }
            mat.SetVector(MiddleId, middle); mat.SetVector(BoxId, new Vector4(side, (float)(near ? Motes.WALK_HIGH : Motes.HIGH), 1f / View.Land.W, 1f / View.Land.H));
            mat.SetVector(DriftId, new Vector4((float)way[0], -(float)way[1], Time.time, 1.1f * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height)));
            var to = Draws.Sun != null ? -Draws.Sun.forward : Vector3.up; mat.SetVector(TowardId, new Vector4(to.x, to.y, to.z, (float)(1 - Evening.Sstep(.5, .8, e))));
            Draws.One(mesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
