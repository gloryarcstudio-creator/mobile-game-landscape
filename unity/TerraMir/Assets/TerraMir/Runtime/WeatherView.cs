// Moves the weather on and draws the rain (step U79) with Core/Weather: every frame the rain or the fog comes or goes and
// the wind turns (the steam, the drying fish and the wind chimes feel it); in the rain 420 streaks (LineSegments,
// 0xeaf6fa at opacity .5 k, no depth writes, drawn after the other see-through things) fall round the point the camera
// looks at. The sky, the fog and the light follow the weather in EveningView.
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
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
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
            Graphics.DrawMesh(mesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
