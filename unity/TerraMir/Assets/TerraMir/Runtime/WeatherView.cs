// Moves the weather on and draws the rain (step U79) with Core/Weather: every frame the rain or the fog comes or goes and
// the wind turns (the steam, the drying fish and the wind chimes feel it); in the rain 420 streaks (LineSegments,
// 0xeaf6fa at opacity .5 k, no depth writes, drawn after the other see-through things) fall round the point the camera
// looks at. The sky, the fog and the light follow the weather in EveningView.
// Step U1134: in the island's own world the streaks are Core/Rainfall's, thrown by the card itself (Shaders/Rain), and drops burst on the ground and draw rings on the water (Shaders/Splash).
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class WeatherView : MonoBehaviour
    {
        public LandView View;
        public CameraRig Rig;   // cam.tx, cam.tz: the rain falls round them

        Mesh mesh;
        Material mat;
        readonly Vector3[] v = new Vector3[Weather.RAIN_N * 2];
        static readonly int ColorId = Shader.PropertyToID("_Color"), WetId = Shader.PropertyToID("_Wet"), MiddleId = Shader.PropertyToID("_Middle"), BoxId = Shader.PropertyToID("_Box"), FallenId = Shader.PropertyToID("_Fallen"), WayId = Shader.PropertyToID("_Way");
        public readonly Rainfall Falls = new Rainfall(); Material streaks, bursts; Mesh curtain, drops; Camera cam; Vector3[] at; Color[] how; Rainfall.Falls where;

        void Start()
        {
            Shader.SetGlobalVector(WetId, Vector4.zero); if (View != null && View.Land.ArtRevision >= 455 && Pour()) return;
            var blob = Shader.Find("TerraMir/Blob");
            if (blob == null) Debug.LogError("TerraMir: the Blob shader is missing; the weather comes without its rain");
            else mat = new Material(blob) { renderQueue = 3005 };   // rain.renderOrder 5
            mesh = new Mesh { name = "Rain" };
            mesh.MarkDynamic();
            mesh.vertices = v;
            var ix = new int[v.Length];
            for (int q = 0; q < ix.Length; q++) ix[q] = q;
            mesh.SetIndices(ix, MeshTopology.Lines, 0);
        }

        void Update()
        {
            var w = View != null ? View.Weather : null;
            if (w == null) return;
            double dt = Mathf.Min(Time.deltaTime, .1f), t = Time.time;
            w.Update(dt);
            if (View.Tables != null) w.UpdateWind(dt, View.Tables.Wind);
            if (streaks != null) { Pouring(w, (float)dt); return; }
            if (!w.RainShown || mat == null || Rig == null) return;
            for (int q = 0; q < Weather.RAIN_N; q++)
            {
                w.Drop(q, t, Rig.tx, Rig.tz, out double x, out double y, out double z);
                v[q * 2] = LandView.ToWorld(x, y, z);
                v[q * 2 + 1] = LandView.ToWorld(x + .045, y + .38, z);
            }
            mesh.vertices = v;
            mesh.bounds = new Bounds(LandView.ToWorld(Rig.tx, 7, Rig.tz), new Vector3(42, 17, 42));   // frustumCulled = false there
            var lin = Evening.Lin(Weather.RAIN);
            mat.SetVector(ColorId, new Vector4((float)lin[0], (float)lin[1], (float)lin[2], (float)w.RainOpacity));   // already linear
            Draws.One(mesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        bool Pour()
        {
            var a = Shader.Find("TerraMir/Rain"); var b = Shader.Find("TerraMir/Splash"); if (a == null || b == null || Rig == null) { Debug.LogError("TerraMir: the Rain or the Splash shader is missing"); return false; }
            streaks = new Material(a) { renderQueue = 3006 }; bursts = new Material(b) { renderQueue = 3004 }; cam = Rig.GetComponent<Camera>(); int n = Rainfall.STREAKS; var v = new Vector3[n * 4]; var uv = new Vector2[n * 4];
            for (int k = 0; k < n; k++) { var dice = new Vector3((float)TerraMath.Hash(k, 31), (float)TerraMath.Hash(k, 5), (float)TerraMath.Hash(k, 17)); for (int q = 0; q < 4; q++) { v[k * 4 + q] = dice; uv[k * 4 + q] = new Vector2((q & 1) * 2 - 1, q >> 1); } }
            curtain = new Mesh { name = "Rain", vertices = v, uv = uv, triangles = Squares(n), bounds = new Bounds(Vector3.zero, Vector3.one * 1000) };
            n = Rainfall.DROPS; at = new Vector3[n * 4]; how = new Color[n * 4]; uv = new Vector2[n * 4]; for (int k = 0; k < uv.Length; k++) uv[k] = new Vector2((k & 1) * 2 - 1, (k >> 1 & 1) * 2 - 1);
            drops = new Mesh { name = "Raindrops" }; drops.MarkDynamic(); drops.vertices = at; drops.uv = uv; drops.colors = how; drops.triangles = Squares(n); drops.bounds = new Bounds(Vector3.zero, Vector3.one * 1000); where = Where; return true;
        }
        static int[] Squares(int n) { var tri = new int[n * 6]; for (int k = 0; k < n; k++) { int a = k * 4, t = k * 6; tri[t] = a; tri[t + 1] = a + 2; tri[t + 2] = a + 1; tri[t + 3] = a + 1; tri[t + 4] = a + 2; tri[t + 5] = a + 3; } return tri; }

        // where a drop comes down: not in the clouds that still hide a land, nor under a roof
        bool Where(double x, double z, out double y, out bool water)
        {
            var land = View.Land; y = 0; water = false; TerraMath.Unwarp(x, z, out double gx, out double gz); int i = (int)System.Math.Floor(gx), j = (int)System.Math.Floor(gz); if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (land.Bld[c] != 0 || View.Lands.Hidden(c)) return false;
            y = land.StandY(gx, gz); water = y < LandShape.WATER; if (water) y = LandShape.WATER + .02; else y += .015; return true;
        }

        void Pouring(Weather w, float dt)
        {
            double rain = w.IsRain ? w.K : 0, e = EveningView.Eve; var storm = View.Thunderstorm; var wind = View.Tables != null ? View.Tables.Wind : null; bool walk = Rig.WalkK > .5f; Vector3 middle = walk ? cam.transform.position + cam.transform.forward * 4 : LandView.ToWorld(Rig.tx, 0, Rig.tz); double dist = walk ? 5 : Rig.dist;
            Falls.Update(dt, rain, storm != null ? storm.Sk : 0, wind != null ? wind.A : 0, wind != null ? wind.S : .4, middle.x, -middle.z, dist, where); Shader.SetGlobalVector(WetId, new Vector4((float)Falls.Wet, (float)Falls.Much, Time.time % 3600, 0)); if (Falls.Much < .01) return;
            var h = Dusk.Hemi(e); double light = Dusk.HemiK(e) * 1.05; bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; Color Of(double r, double g, double b, double a) { var c = new Color((float)(r * h[0] * light), (float)(g * h[1] * light), (float)(b * h[2] * light), 1); if (!gamma) c = c.linear; c.a = (float)a; return c; }
            double ground = View.Land.Underfoot(middle.x, -middle.z); middle.y = (float)(walk ? cam.transform.position.y - Falls.High * .5 : ground - 1); var way = LandView.ToWorld(Falls.Way[0], Falls.Way[1], Falls.Way[2]); var fallen = LandView.ToWorld(Falls.Fallen[0], Falls.Fallen[1], Falls.Fallen[2]);
            float dot = 1.3f * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height);
            streaks.SetVector(ColorId, Of(.95, .98, 1, .55)); streaks.SetVector(MiddleId, middle); streaks.SetVector(BoxId, new Vector4((float)Falls.Side, (float)Falls.High, (float)(.26 + Falls.Side * .011), .0032f)); streaks.SetVector(FallenId, new Vector4(fallen.x, fallen.y, fallen.z, dot)); streaks.SetVector(WayId, new Vector4(way.x, way.y, way.z, (float)Falls.Much));
            Draws.One(curtain, Matrix4x4.identity, streaks, 0, null, 0, null, ShadowCastingMode.Off, false); if (Falls.Count == 0) return;
            for (int k = 0; k < Rainfall.DROPS; k++)
            {
                ref var d = ref Falls.Drops[k]; bool on = k < Falls.Count && d.Life > 0; var p = on ? LandView.ToWorld(d.X, d.Y, d.Z) : Vector3.zero; var c = on ? new Color(Mathf.Clamp01((float)(d.T / d.Life)), d.Water ? 1 : 0, (float)d.Size, (float)d.Dice) : new Color(1, 0, 0, 0); for (int q = 0; q < 4; q++) { at[k * 4 + q] = p; how[k * 4 + q] = c; }
            }
            drops.vertices = at; drops.colors = how; bursts.SetVector(ColorId, Of(.93, .97, 1, .62)); Draws.One(drops, Matrix4x4.identity, bursts, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
