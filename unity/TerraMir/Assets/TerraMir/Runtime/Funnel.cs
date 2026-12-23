// The funnel of the waterspout in one piece (step U743): a ribbon that faces the camera, from the water or the tip up into the cloud, on which the shader turns the spinning wall of mist
// (Shaders/Funnel). It bends and swells as Core/Waterspout says.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class Funnel
    {
        const int ROWS = 30; const float WIDER = 1.5f;         // the mist round the wall
        readonly Material mat; readonly Mesh mesh; readonly Vector3[] v = new Vector3[ROWS * 2]; readonly Vector2[] uv = new Vector2[ROWS * 2]; readonly Vector3[] mid = new Vector3[ROWS]; readonly float[] wide = new float[ROWS];
        public bool Draws => mat != null;

        public Funnel()
        {
            var shader = Shader.Find("TerraMir/Funnel"); if (shader == null) return; mat = new Material(shader) { renderQueue = 3004 }; mesh = new Mesh { name = "Funnel" }; mesh.MarkDynamic(); mesh.vertices = v; var t = new int[(ROWS - 1) * 6];
            for (int k = 0; k < ROWS - 1; k++) { int a = k * 2, b = k * 6; t[b] = a; t[b + 1] = a + 2; t[b + 2] = a + 1; t[b + 3] = a + 1; t[b + 4] = a + 2; t[b + 5] = a + 3; } mesh.triangles = t;
        }

        public void Draw(Waterspout ws)
        {
            var cam = Camera.main; if (ws.Low >= .98 || ws.NSegs == 0 || cam == null) return; double low = ws.Low, sea = ws.WaterY();
            for (int k = 0; k < ROWS; k++)
            {
                double part = k / (ROWS - 1.0), h = low + (1.03 - low) * part; var a = ws.Axis(h, ws.T); double tip = low > .001 ? TerraMath.SStep(0, .3, part) : 1;
                mid[k] = LandView.ToWorld(a[0] + TerraMath.Wdx(a[0], a[1]), sea + h * Waterspout.HT, a[1] + TerraMath.Wdz(a[0], a[1])); wide[k] = (float)(Waterspout.Radius(h, ws.T) * ws.Thin * (.12 + .88 * tip)) * WIDER;
            }
            var eye = cam.transform.position;
            for (int k = 0; k < ROWS; k++)
            {
                var along = mid[Mathf.Min(ROWS - 1, k + 1)] - mid[Mathf.Max(0, k - 1)]; var side = Vector3.Cross(along, mid[k] - eye).normalized * wide[k]; float h = (mid[k].y - (float)sea) / (float)Waterspout.HT;
                v[k * 2] = mid[k] - side; v[k * 2 + 1] = mid[k] + side; uv[k * 2] = new Vector2(-WIDER, h); uv[k * 2 + 1] = new Vector2(WIDER, h);
            }
            mesh.vertices = v; mesh.uv = uv; mesh.RecalculateBounds(); mat.SetVector("_Turn", new Vector4((float)(ws.T % 1000), (float)low, 0, 0)); Graphics.DrawMesh(mesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
