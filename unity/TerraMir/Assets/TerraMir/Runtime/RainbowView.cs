// Draws the rainbow after the rain (step U82) with Core/Rainbow: half a ring (RingGeometry(5.4, 7, 56, 7, 0, PI)) in its
// seven bands with their own alpha, see-through at .85 of how far it has faded in, both faces, no fog, turned with the
// camera 3 cells beyond the point it looks at. The rainbow comes and goes here each frame, by the weather. On the campaign's
// island it is Core/Bow instead (step U902): light over the whole view, and far away in the sky on a walk.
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
        static readonly int OpacityId = Shader.PropertyToID("_Opacity"), DepthId = Shader.PropertyToID("_ZTest"), PaintId = Shader.PropertyToID("_Paint");
        Mesh bow; Material light; Camera cam; bool walks; Vector3 way;      // step U902

        void Start()
        {
            var sh = Shader.Find("TerraMir/Rainbow");
            if (sh == null) { Debug.LogError("TerraMir: the Rainbow shader is missing"); enabled = false; return; }
            mat = new Material(sh) { renderQueue = 3004 };   // rbMesh.renderOrder 4
            ring = Ring();
            var lit = Shader.Find("TerraMir/Bow"); if (lit != null) { light = new Material(lit) { renderQueue = 3004 }; bow = Bows(); }
        }

        // Core/Bow's light on half a ring, the outer rim of the bow at 1
        static Mesh Bows()
        {
            int wide = Bow.SEG + 1, n = wide * (Bow.RINGS + 1); var v = new Vector3[n]; var col = new Color[n]; var tri = new int[Bow.SEG * Bow.RINGS * 6]; int k = 0, t = 0;
            for (int j = 0; j <= Bow.RINGS; j++)
                for (int i = 0; i < wide; i++, k++)
                {
                    double r = Bow.GLOW + (Bow.LAST - Bow.GLOW) * j / Bow.RINGS, a = System.Math.PI * i / Bow.SEG; var c = Bow.Light(r, a);
                    v[k] = new Vector3((float)(r * System.Math.Cos(a)), (float)(r * System.Math.Sin(a)), 0); col[k] = new Color((float)c[0], (float)c[1], (float)c[2], 1);
                    if (i == Bow.SEG || j == Bow.RINGS) continue;
                    tri[t++] = k; tri[t++] = k + wide; tri[t++] = k + 1; tri[t++] = k + wide; tri[t++] = k + wide + 1; tri[t++] = k + 1;
                }
            var m = new Mesh { name = "Bow" }; m.vertices = v; m.colors = col; m.triangles = tri; m.bounds = new Bounds(Vector3.zero, new Vector3(9, 9, 9)); return m;
        }

        // step U902
        void Shine(Rainbow rb, double a)
        {
            if (cam == null) cam = Rig.GetComponent<Camera>(); var eye = cam.transform.position; var turn = cam.transform.rotation; float size; Vector3 middle, up = turn * Vector3.up;
            if (Rig.Walk != null)
            {
                if (!walks) { way = cam.transform.forward; way.y = 0; way = way.normalized; }      // where the eye looks as the walk or the rainbow begins; there it stays
                size = (float)(Bow.FAR * System.Math.Tan(Bow.WIDE)); up = Vector3.up; middle = eye + way * (float)Bow.FAR + up * (float)(Bow.FAR * System.Math.Tan(Bow.TOP) - size); turn = Quaternion.LookRotation(way, up);
            }
            else
            {
                var place = LandView.ToWorld(rb.X, 1.2, rb.Z); float far = Vector3.Dot(place - eye, turn * Vector3.forward); if (far < 1) return;
                Bow.Span(System.Math.Tan(cam.fieldOfView * .5 * Mathf.Deg2Rad), cam.aspect, out double radius, out double mid); size = (float)radius * far; middle = place + up * ((float)mid * far);
            }
            walks = Rig.Walk != null; var top = middle + up * size; if (rb.Top == null) rb.Top = new double[3]; rb.Top[0] = top.x; rb.Top[1] = top.y; rb.Top[2] = -top.z;
            light.SetFloat(DepthId, walks ? 4 : 8); light.SetFloat(OpacityId, (float)(a * (walks ? Bow.SKY : Bow.STRENGTH))); light.SetFloat(PaintId, (float)(walks ? 1 : Bow.PAINT));
            Draws.One(bow, Matrix4x4.TRS(middle, turn, Vector3.one * size), light, 0, null, 0, null, ShadowCastingMode.Off, false);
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
            if (!rb.On) { walks = false; return; }
            double a = Rainbow.Fade(rb.T, eve);
            if (a <= .01) return;
            if (light != null && View.Land.ArtRevision >= 455) { Shine(rb, a); return; }
            mat.SetFloat(OpacityId, (float)(a * .85));
            rb.Place(Rig.yaw, out double x, out double y, out double z);
            var rot = Quaternion.AngleAxis(-(float)(Rig.yaw * Mathf.Rad2Deg), Vector3.up);   // rotation.y = cam.yaw
            Draws.One(ring, Matrix4x4.TRS(LandView.ToWorld(x, y, z), rot, Vector3.one), mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
