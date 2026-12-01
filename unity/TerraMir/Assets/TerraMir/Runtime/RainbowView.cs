// Draws the rainbow after the rain (step U82) with Core/Rainbow: half a ring (RingGeometry(5.4, 7, 56, 7, 0, PI)) in its
// seven bands with their own alpha, see-through at .85 of how far it has faded in, both faces, no fog, turned with the
// camera 3 cells beyond the point it looks at. The rainbow comes and goes here each frame, by the weather.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class RainbowView : MonoBehaviour
    {
        public LandView View;
        public CameraRig Rig;

        Mesh ring;
        Material mat;
        static readonly int OpacityId = Shader.PropertyToID("_Opacity");

        void Start()
        {
            var sh = Shader.Find("TerraMir/Rainbow");
            if (sh == null) { Debug.LogError("TerraMir: the Rainbow shader is missing"); enabled = false; return; }
            mat = new Material(sh) { renderQueue = 3004 };   // rbMesh.renderOrder 4
            ring = Ring();
        }

        // RingGeometry(R0, R1, SEG, RINGS, 0, PI) in the XY plane, coloured by Rainbow.Color
        static Mesh Ring()
        {
            int n = (Rainbow.SEG + 1) * (Rainbow.RINGS + 1);
            var v = new Vector3[n]; var col = new Color[n]; var tri = new int[Rainbow.SEG * Rainbow.RINGS * 6];
            int k = 0;
            for (int j = 0; j <= Rainbow.RINGS; j++)
            {
                double r = Rainbow.R0 + j * (Rainbow.R1 - Rainbow.R0) / Rainbow.RINGS;
                for (int i = 0; i <= Rainbow.SEG; i++, k++)
                {
                    double a = (double)i / Rainbow.SEG * System.Math.PI;
                    float x = (float)(r * System.Math.Cos(a)), y = (float)(r * System.Math.Sin(a));
                    v[k] = new Vector3(x, y, 0);
                    var c = Rainbow.Color(x, y);   // from the float position, as rbGeo's attribute holds it
                    col[k] = new Color((float)c[0], (float)c[1], (float)c[2], (float)c[3]);   // linear: the shader takes it as it is
                }
            }
            int t = 0;
            for (int j = 0; j < Rainbow.RINGS; j++)
                for (int i = 0; i < Rainbow.SEG; i++)
                {
                    int s = i + j * (Rainbow.SEG + 1), b = s + Rainbow.SEG + 1, c2 = s + Rainbow.SEG + 2, d = s + 1;
                    tri[t++] = s; tri[t++] = b; tri[t++] = d; tri[t++] = b; tri[t++] = c2; tri[t++] = d;
                }
            var m = new Mesh { name = "Rainbow" };
            m.vertices = v; m.colors = col; m.triangles = tri;
            m.bounds = new Bounds(Vector3.zero, new Vector3(40, 40, 40));   // frustumCulled = false
            return m;
        }

        void Update()
        {
            var w = View != null ? View.Weather : null; var rb = View != null ? View.Rainbow : null;
            if (w == null || rb == null || Rig == null) return;
            double eve = EveningView.Eve;
            rb.Update(Mathf.Min(Time.deltaTime, .1f), w, eve, Rig.tx, Rig.tz);
            if (!rb.On) return;
            double a = Rainbow.Fade(rb.T, eve);
            if (a <= .01) return;
            mat.SetFloat(OpacityId, (float)(a * .85));
            rb.Place(Rig.yaw, out double x, out double y, out double z);
            var rot = Quaternion.AngleAxis(-(float)(Rig.yaw * Mathf.Rad2Deg), Vector3.up);   // rotation.y = cam.yaw
            Graphics.DrawMesh(ring, Matrix4x4.TRS(LandView.ToWorld(x, y, z), rot, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
