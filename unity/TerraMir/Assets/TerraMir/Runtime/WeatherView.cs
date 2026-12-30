// Moves the weather on and draws the rain (step U79) with Core/Weather: every frame the rain or the fog comes or goes and
// the wind turns (the steam, the drying fish and the wind chimes feel it); in the rain 420 streaks (LineSegments,
// 0xeaf6fa at opacity .5 k, no depth writes, drawn after the other see-through things) fall round the point the camera
// looks at. The sky, the fog and the light follow the weather in EveningView.
// Step U1136: a sun shower (Core/SunShower) is this rain too, with the sun flashing in it, and the small cloud that passes by (Core/PassingShower) has rain of its own under it and leaves a wet way behind.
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
        static readonly int ColorId = Shader.PropertyToID("_Color"), WetId = Shader.PropertyToID("_Wet"), MiddleId = Shader.PropertyToID("_Middle"), BoxId = Shader.PropertyToID("_Box"), FallenId = Shader.PropertyToID("_Fallen"), WayId = Shader.PropertyToID("_Way"), RoundId = Shader.PropertyToID("_Round"), ShowerId = Shader.PropertyToID("_Shower"), TrailId = Shader.PropertyToID("_Trail");
        public readonly Rainfall Falls = new Rainfall(), Local = new Rainfall(1136); Downpour over, under; Camera cam; Rainfall.Falls where; Vector2 been; float trail; Vector4 patch; Material woolly; Mesh cloud; static readonly int LitId = Shader.PropertyToID("_Lit"), DimId = Shader.PropertyToID("_Dim"), ClockId = Shader.PropertyToID("_Clock");

        void Start()
        {
            Shader.SetGlobalVector(WetId, Vector4.zero); Shader.SetGlobalVector(TrailId, Vector4.zero); if (View != null && View.Land.ArtRevision >= 455 && Pour()) return;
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
            if (over != null) { Pouring(w, (float)dt); return; }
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
            over = new Downpour(a, b, "Rain", Rainfall.STREAKS, Rainfall.DROPS); under = new Downpour(a, b, "Shower", Rainfall.UNDER, Rainfall.UNDER_DROPS); cam = Rig.GetComponent<Camera>(); where = Where;
            var c = Shader.Find("TerraMir/Cloudlet"); if (c != null) woolly = new Material(c) { renderQueue = 3007 }; else Debug.LogError("TerraMir: the Cloudlet shader is missing"); return true;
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
            double e = EveningView.Eve, sun = View.SunShower != null ? View.SunShower.K : 0, rain = System.Math.Max(w.IsRain ? w.K : 0, Rainfall.SUNNY * sun); var storm = View.Thunderstorm; var wind = View.Tables != null ? View.Tables.Wind : null; double a = wind != null ? wind.A : 0, s = wind != null ? wind.S : .4;
            bool walk = Rig.WalkK > .5f; Vector3 middle = walk ? cam.transform.position + cam.transform.forward * 4 : LandView.ToWorld(Rig.tx, 0, Rig.tz); double dist = walk ? 5 : Rig.dist; if (w.IsRain) sun = 0; sun *= 1 - e;
            Falls.Update(dt, rain, storm != null ? storm.Sk : 0, a, s, middle.x, -middle.z, dist, where); Shader.SetGlobalVector(WetId, new Vector4((float)Falls.Wet, (float)Falls.Much, Time.time % 3600, (float)sun));
            Passing(dt, a, s, dist, e); if (Falls.Much < .01) return;
            double ground = View.Land.Underfoot(middle.x, -middle.z); middle.y = (float)(walk ? cam.transform.position.y - Falls.High * .5 : ground - 1);
            over.Draw(Falls, middle, e, cam, (float)(.26 + Falls.Side * .011), 0, (float)sun);
        }

        // the small cloud: rain between its underside and the ground, and the way it came stays wet for a while
        void Passing(float dt, double a, double s, double dist, double e)
        {
            var sh = View.PassingShower; bool on = sh != null && sh.CloudShown; double much = on ? (double)sh.NStreaks / PassingShower.N : 0; float round = (float)PassingShower.RAD * 1.12f;
            if (on) { var c = sh.CloudAt; var at = LandView.ToWorld(c[0], c[1], c[2]); var here = new Vector2(at.x, at.z); if (trail < .004f) been = here; been += (here - been) * Mathf.Min(1, dt / 9); if (much > .2) trail = Mathf.Min(1, trail + dt / 4); else trail = Mathf.Max(0, trail - dt / 30);
                Drift(at, (float)c[3], (float)c[4], e);
                double low = 99; for (int k = 0; k < 9; k++) { double x = c[0] + (k == 0 ? 0 : System.Math.Cos(k * .785) * round), z = c[2] + (k == 0 ? 0 : System.Math.Sin(k * .785) * round); low = System.Math.Min(low, Where(x, z, out double y, out _) ? y : LandShape.WATER); }
                low -= .1; Local.Under(dt, much, a, s * .5, c[0], c[2], round, c[1] - low, dist, where); patch = new Vector4(here.x, here.y, round, (float)much); if (much > .01) under.Draw(Local, new Vector3(here.x, (float)low, here.y), e, cam, .34f, 1, (float)(.6 * (1 - e)));
            }
            else if (trail <= 0) return; else { trail = Mathf.Max(0, trail - dt / 30); patch.w = 0; }
            Shader.SetGlobalVector(ShowerId, patch); Shader.SetGlobalVector(TrailId, new Vector4(been.x, been.y, on ? Mathf.SmoothStep(0, 1, ((float)sh.CloudAt[4] - .4f) / .5f) : 0, trail));
        }

        // the cloud itself: it comes out of thin air and goes back into it (size: .4 to 1)
        void Drift(Vector3 at, float turn, float size, double e)
        {
            if (woolly == null) return;
            if (cloud == null)
            {
                System.Collections.Generic.List<double> pos = new System.Collections.Generic.List<double>(), nor = new System.Collections.Generic.List<double>(); var tri = new System.Collections.Generic.List<int>(); var open = new System.Collections.Generic.List<double>(); Cloudlet.Shape(pos, nor, tri, open); var uv = new Vector2[open.Count]; for (int k = 0; k < uv.Length; k++) uv[k] = new Vector2((float)open[k], 0); var v = new Vector3[pos.Count / 3]; var n = new Vector3[v.Length];
                for (int k = 0; k < v.Length; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); n[k] = LandView.ToWorld(nor[k * 3], nor[k * 3 + 1], nor[k * 3 + 2]); }
                tri.Reverse(); cloud = new Mesh { name = "Cloudlet", vertices = v, normals = n, uv = uv, triangles = tri.ToArray() }; cloud.RecalculateBounds();
            }
            var h = Dusk.Hemi(e); float light = (float)Dusk.HemiK(e) * 1.05f, there = Mathf.SmoothStep(0, 1, (size - .4f) / .45f) * Mathf.Lerp(.25f, 1, ((at - cam.transform.position).magnitude - 3) / 4);
            Vector4 Of(double r, double g, double b, float a) { var c = new Color((float)(r * h[0] * light), (float)(g * h[1] * light), (float)(b * h[2] * light), 1); if (QualitySettings.activeColorSpace != ColorSpace.Gamma) c = c.linear; return new Vector4(c.r, c.g, c.b, a); }
            woolly.SetVector(LitId, Of(.95, .96, .98, there)); woolly.SetVector(DimId, Of(.45, .53, .66, 1)); woolly.SetFloat(ClockId, Time.time % 3600);
            Draws.One(cloud, Matrix4x4.TRS(at, Quaternion.AngleAxis(-turn * Mathf.Rad2Deg + 90, Vector3.up), Vector3.one * (.45f + .42f * size)), woolly, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        // the streaks (each corner is a throw of the dice, Shaders/Rain) and the drops that burst below (Shaders/Splash)
        sealed class Downpour
        {
            readonly Material streaks, bursts; readonly Mesh curtain, drops; readonly Vector3[] at; readonly Color[] how; readonly int n;
            public Downpour(Shader rain, Shader splash, string name, int many, int bursting)
            {
                streaks = new Material(rain) { renderQueue = 3006 }; bursts = new Material(splash) { renderQueue = 3004 }; var v = new Vector3[many * 4]; var uv = new Vector2[many * 4];
                for (int k = 0; k < many; k++) { var dice = new Vector3((float)TerraMath.Hash(k, 31), (float)TerraMath.Hash(k, 5), (float)TerraMath.Hash(k, 17)); for (int q = 0; q < 4; q++) { v[k * 4 + q] = dice; uv[k * 4 + q] = new Vector2((q & 1) * 2 - 1, q >> 1); } }
                curtain = new Mesh { name = name, vertices = v, uv = uv, triangles = Squares(many), bounds = new Bounds(Vector3.zero, Vector3.one * 1000) };
                n = bursting; at = new Vector3[n * 4]; how = new Color[n * 4]; uv = new Vector2[n * 4]; for (int k = 0; k < uv.Length; k++) uv[k] = new Vector2((k & 1) * 2 - 1, (k >> 1 & 1) * 2 - 1);
                drops = new Mesh { name = name + "drops" }; drops.MarkDynamic(); drops.vertices = at; drops.uv = uv; drops.colors = how; drops.triangles = Squares(n); drops.bounds = new Bounds(Vector3.zero, Vector3.one * 1000);
            }

            // floor: the middle of the box's lower side; round: 1 for a round box; sun: how brightly it shines in the drops
            public void Draw(Rainfall f, Vector3 floor, double e, Camera cam, float tall, float round, float sun)
            {
                var h = Dusk.Hemi(e); double light = Dusk.HemiK(e) * 1.05; bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; Color Of(double r, double g, double b, double a) { var c = new Color((float)(r * h[0] * light), (float)(g * h[1] * light), (float)(b * h[2] * light), 1); if (!gamma) c = c.linear; c.a = (float)a; return c; }
                var way = LandView.ToWorld(f.Way[0], f.Way[1], f.Way[2]); var fallen = LandView.ToWorld(f.Fallen[0], f.Fallen[1], f.Fallen[2]); float dot = 1.3f * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) / Mathf.Max(1, Screen.height);
                streaks.SetVector(ColorId, Of(.95, .98, 1, .55 + .12 * sun + .15 * round)); streaks.SetVector(MiddleId, floor); streaks.SetVector(BoxId, new Vector4((float)f.Side, (float)f.High, tall, round > 0 ? .0042f : .0032f)); streaks.SetVector(FallenId, new Vector4(fallen.x, fallen.y, fallen.z, dot)); streaks.SetVector(WayId, new Vector4(way.x, way.y, way.z, (float)f.Much));
                streaks.SetVector(RoundId, new Vector4(round, sun, 0, 0)); Draws.One(curtain, Matrix4x4.identity, streaks, 0, null, 0, null, ShadowCastingMode.Off, false); if (f.Count == 0) return;
                for (int k = 0; k < n; k++)
                {
                    ref var d = ref f.Drops[k]; bool on = k < f.Count && d.Life > 0; var p = on ? LandView.ToWorld(d.X, d.Y, d.Z) : Vector3.zero; var c = on ? new Color(Mathf.Clamp01((float)(d.T / d.Life)), d.Water ? 1 : 0, (float)d.Size, (float)d.Dice) : new Color(1, 0, 0, 0); for (int q = 0; q < 4; q++) { at[k * 4 + q] = p; how[k * 4 + q] = c; }
                }
                drops.vertices = at; drops.colors = how; bursts.SetVector(ColorId, Of(.93, .97, 1, .62)); Draws.One(drops, Matrix4x4.identity, bursts, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }
    }
}
