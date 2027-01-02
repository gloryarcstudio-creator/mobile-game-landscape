// The sky of a walk (step U903): Core/Heaven's colours, clouds, sun, moon and stars on half a ball round the camera, at the edge of what it sees. Runtime/EveningView draws it each frame while the view is
// that of a walk (CameraRig.WalkK); from above no sky is in the picture and nothing is drawn. The picture of the clouds is painted beside the game when the first walk begins.
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class HeavenView
    {
        const int COLS = 48, ROWS = 14;
        static readonly int LowId = Shader.PropertyToID("_Low"), HighId = Shader.PropertyToID("_High"), GlowId = Shader.PropertyToID("_Glow"), LitId = Shader.PropertyToID("_Lit"), DimId = Shader.PropertyToID("_Dim"),
            DiscId = Shader.PropertyToID("_Disc"), WayId = Shader.PropertyToID("_Way"), BiteId = Shader.PropertyToID("_Bite"), CometId = Shader.PropertyToID("_Comet"), TailId = Shader.PropertyToID("_CometTail"), CoverId = Shader.PropertyToID("_Cover"), OpacityId = Shader.PropertyToID("_Opacity"), PaintId = Shader.PropertyToID("_Paint"), BehindId = Shader.PropertyToID("_Behind"), SeaSkyId = Shader.PropertyToID("_SeaSky"), SeaSunId = Shader.PropertyToID("_SeaSun"), SeaTintId = Shader.PropertyToID("_SeaTint"), DepthId = Shader.PropertyToID("_ZTest");
        Material mat; readonly Material[] starMat = new Material[Heaven.GROUPS]; readonly Mesh[] stars = new Mesh[Heaven.GROUPS]; Mesh dome; Texture2D picture; Task<byte[]> painting; bool none; float shown;

        // half a ball and a little below the horizon; the third number of the second set: how much cloud there may be
        static Mesh Dome()
        {
            int wide = COLS + 1, high = ROWS + 4, n = wide * high; var v = new Vector3[n]; var uv = new Vector4[n]; var tri = new int[COLS * (high - 1) * 6]; int k = 0, t = 0;
            for (int j = 0; j < high; j++)
            {
                double row = System.Math.Max(0, System.Math.Min(1, (j - 1) / (double)ROWS)), up = (j == 0 ? -12 : j <= ROWS + 1 ? Heaven.DegreesOf(row) : j == ROWS + 2 ? 75 : 90) * System.Math.PI / 180, clouds = 1 - Evening.Sstep(.86, 1, row);
                for (int i = 0; i < wide; i++, k++)
                {
                    double a = 2 * System.Math.PI * i / COLS, r = System.Math.Cos(up); v[k] = new Vector3((float)(System.Math.Sin(a) * r), (float)System.Math.Sin(up), (float)(System.Math.Cos(a) * r)); uv[k] = new Vector4((float)i / COLS, (float)row, (float)clouds, 0);
                    if (i == COLS || j == high - 1) continue;
                    tri[t++] = k; tri[t++] = k + wide; tri[t++] = k + 1; tri[t++] = k + wide; tri[t++] = k + wide + 1; tri[t++] = k + 1;
                }
            }
            var m = new Mesh { name = "Heaven" }; m.vertices = v; m.SetUVs(0, new System.Collections.Generic.List<Vector4>(uv)); m.triangles = tri; m.bounds = new Bounds(Vector3.zero, Vector3.one * 3); return m;
        }

        // a star is four corners without light round a bright middle
        static Mesh Lights(double[][] all, int group)
        {
            int n = 0; for (int k = group; k < all.Length; k += Heaven.GROUPS) n++;
            var v = new Vector3[n * 5]; var col = new Color[n * 5]; var tri = new int[n * 12]; int c = 0, t = 0;
            for (int k = group; k < all.Length; k += Heaven.GROUPS, c += 5)
            {
                var s = all[k]; var to = new Vector3((float)s[0], (float)s[1], (float)s[2]); var side = Vector3.Cross(Vector3.up, to).normalized * (float)s[3]; var up = Vector3.Cross(to, side.normalized) * (float)s[3]; float lit = (float)s[4];
                v[c] = to; v[c + 1] = to + side; v[c + 2] = to + up; v[c + 3] = to - side; v[c + 4] = to - up;
                col[c] = k % 7 == 0 ? new Color(lit, lit * .82f, lit * .62f, 1) : k % 5 == 0 ? new Color(lit * .72f, lit * .85f, lit, 1) : new Color(lit, lit, lit * .94f, 1); for (int q = 1; q < 5; q++) { col[c + q] = new Color(0, 0, 0, 1); tri[t++] = c; tri[t++] = c + q; tri[t++] = c + q % 4 + 1; }
            }
            var m = new Mesh { name = "Stars" }; m.vertices = v; m.colors = col; m.triangles = tri; m.bounds = new Bounds(Vector3.zero, Vector3.one * 3); return m;
        }

        void Begin()
        {
            var sky = Shader.Find("TerraMir/Heaven"); if (sky == null) { none = true; return; }
            mat = new Material(sky); dome = Dome(); painting = Distant.Beside ? Task.Run(() => Heaven.Clouds()) : Task.FromResult(Heaven.Clouds());
        }
        void Painted()
        {
            if (painting == null || !painting.IsCompleted) return; var of = painting; painting = null; if (of.IsFaulted) { Debug.LogError("TerraMir: no clouds: " + of.Exception); return; }
            picture = new Texture2D(Heaven.W, Heaven.H, TextureFormat.RGBA32, false, true) { name = "Clouds", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            picture.LoadRawTextureData(of.Result); picture.Apply(false, true); mat.mainTexture = picture;
            var lit = Shader.Find("TerraMir/Bow"); if (lit == null) return; var all = Heaven.Stars(of.Result);
            for (int k = 0; k < Heaven.GROUPS; k++) { stars[k] = Lights(all, k); starMat[k] = new Material(lit) { renderQueue = 2481 }; starMat[k].SetFloat(PaintId, 0); starMat[k].SetFloat(DepthId, 4); }
        }

        static Vector3 Along(double way, double up) => new Vector3((float)(-System.Math.Sin(way) * System.Math.Cos(up)), (float)System.Math.Sin(up), (float)(System.Math.Cos(way) * System.Math.Cos(up)));
        internal static Vector4 Of(double[] c, double w = 0) { var l = new Color((float)c[0], (float)c[1], (float)c[2], 1).linear; return new Vector4(l.r, l.g, l.b, (float)w); }

        // from above the sea gives back no sky
        public static void Leave() { Shader.SetGlobalVector(SeaSkyId, Vector4.zero); Shader.SetGlobalVector(SeaSunId, Vector4.zero); }

        // e: how far the evening has come; mist: the colour of the mist as the screen has it; wet, fog: how much of a rain and of a fog there is; light: the way to the sun or the moon; walk: how far the view is that of a walk
        // comet, how bright it is, or none (step U1168): it stands over the side of the land that the map was looked at to when it came
        public void Draw(Camera cam, double e, Color mist, double wet, double fog, double now, Vector3 light, float walk, Comet comet = null)
        {
            if (none || cam == null) return; if (mat == null) { Begin(); if (none) return; } if (picture == null) Painted(); else shown = Mathf.Min(1, shown + Mathf.Min(Time.deltaTime, .1f));
            var low = new double[] { mist.r, mist.g, mist.b }; var way = Heaven.Way(new double[] { light.x, light.y, light.z }, e); var cover = Heaven.Cover(wet, fog); double round = now * Heaven.DRIFT % 1;
            mat.SetVector(LowId, Of(low)); mat.SetVector(HighId, Of(Heaven.High(e, low, wet, fog))); mat.SetVector(GlowId, Of(Heaven.Glow(e), Heaven.GlowK(e, wet, fog))); mat.SetVector(LitId, Of(Heaven.Lit(e, wet))); mat.SetVector(DimId, Of(Heaven.Dim(e, wet)));
            mat.SetVector(DiscId, Of(Heaven.DiscColour(e), Heaven.Disc(e, wet, fog))); mat.SetVector(WayId, new Vector4((float)way[0], (float)way[1], (float)way[2], Heaven.Moon(e) ? 1 : 0)); var side = new Vector3(-(float)way[2], 0, (float)way[0]).normalized; mat.SetVector(BiteId, new Vector4(side.x * .021f, .013f, side.z * .021f, 0));
            mat.SetVector(CoverId, new Vector4((float)(cover[0] + (1 - shown) * .6), (float)cover[1], (float)cover[2] * shown, (float)round));
            var head = Vector3.zero; var tail = Vector3.zero; double bright = comet == null ? 0 : comet.K; if (bright > .01) { head = Along(comet.Az, .20); tail = (Along(comet.Az - .30 * comet.Sx, .42) - head).normalized; tail = (tail - head * Vector3.Dot(tail, head)).normalized; }
            mat.SetVector(CometId, new Vector4(head.x, head.y, head.z, (float)(bright > .01 ? bright : 0))); mat.SetVector(TailId, new Vector4(tail.x, tail.y, tail.z, .46f));
            // step U905: the sea under it (Shaders/Water)
            var over = Of(Heaven.Mix(Heaven.High(e, low, wet, fog), low, .55)); over.w = walk; Shader.SetGlobalVector(SeaSkyId, over); Shader.SetGlobalVector(SeaTintId, Of(Heaven.DiscColour(e)));
            Shader.SetGlobalVector(SeaSunId, new Vector4((float)way[0], (float)way[1], (float)way[2], (float)(Heaven.PathK(e, way[1], wet, fog) * walk * Heaven.Near(cam.transform.position.y)) * (EveningView.Keeps ? .30f : 1)));
            float far = cam.farClipPlane * .94f; var eye = cam.transform.position; Draws.One(dome, Matrix4x4.TRS(eye, Quaternion.identity, Vector3.one * far), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
            double k = Heaven.StarsK(e, wet, fog) * shown; if (k < .01 || stars[0] == null) return;
            var turn = Matrix4x4.TRS(eye, Quaternion.AngleAxis(-(float)round * 360, Vector3.up), Vector3.one * far * .995f);
            var behind = Heaven.Moon(e) ? new Vector4((float)way[0], (float)way[1], (float)way[2], .9986f) : Vector4.zero;   // step U912: three degrees round the moon
            for (int g = 0; g < Heaven.GROUPS; g++) { starMat[g].SetFloat(OpacityId, (float)(k * (.8 + .2 * System.Math.Sin(now * (1.1 + .37 * g) + g * 2.1)))); starMat[g].SetVector(BehindId, behind); Draws.One(stars[g], turn, starMat[g], 0, null, 0, null, ShadowCastingMode.Off, false); }
        }
    }
}
