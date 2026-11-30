// Draws the calm evening (step U30) with Core/Evening: every frame the sky, the fog, the sun and the sky light follow
// eveAt(time); while the evening lasts the lit windows (PlaneGeometry(.2, .2), MeshBasicMaterial 0xffd88a), the warm
// pools before the doors (CircleGeometry(1.5, 24), additive, warm at the centre) and the restored lighthouse's beam
// (an open cone .55 × 3.4 pointing out from the lamp, 0xfff0b0, turning) are drawn. The windows are found again once
// a second, as refreshWindows did.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public class EveningView : MonoBehaviour
    {
        public LandView View;
        public Light Sun;
        public Camera Cam;
        public static double Eve;   // eve: how far the evening has come, 0..1

        Evening eve;
        Mesh quad, pool, cone;
        Material winMat, poolMat, beamMat;
        float winT;
        readonly List<Matrix4x4> winM = new List<Matrix4x4>(), doorM = new List<Matrix4x4>();
        static readonly int ColorId = Shader.PropertyToID("_Color");
        static readonly int HemiSkyId = Shader.PropertyToID("_HemiSky"), HemiGroundId = Shader.PropertyToID("_HemiGround");

        void Start()
        {
            var json = Resources.Load<TextAsset>("TerraMir/evening");
            var blob = Shader.Find("TerraMir/Blob");
            var glow = Shader.Find("TerraMir/Glow");
            if (json == null || blob == null || glow == null) Debug.LogError("TerraMir: evening.json or the Blob/Glow shaders are missing; the evening has light but no windows");
            eve = new Evening(json != null ? JsonUtility.FromJson<EveningSet>(json.text) : null);
            if (blob != null)
            {
                winMat = new Material(blob) { enableInstancing = true, renderQueue = 3003 };    // winMesh.renderOrder 3
                beamMat = new Material(blob) { renderQueue = 3004 };                            // beamMesh.renderOrder 4
            }
            if (glow != null) poolMat = new Material(glow) { enableInstancing = true, renderQueue = 3002 };   // doorPool 2
            quad = Quad(.2f); pool = Pool(1.5f, 24); cone = Cone(.55f, 3.4f, 10);
        }

        static Color C(double[] lin) => new Color((float)lin[0], (float)lin[1], (float)lin[2], 1);

        // PlaneGeometry(s, s) in the XY plane, both faces
        static Mesh Quad(float s)
        {
            float h = s / 2;
            var m = new Mesh { name = "Window" };
            m.vertices = new[] { new Vector3(-h, -h, 0), new Vector3(h, -h, 0), new Vector3(-h, h, 0), new Vector3(h, h, 0) };
            m.triangles = new[] { 0, 2, 1, 1, 2, 3, 0, 1, 2, 1, 3, 2 };
            m.RecalculateBounds();
            return m;
        }

        // CircleGeometry(r, n).rotateX(-PI/2) with the colour (1, .78, .42) at the centre and black at the rim
        static Mesh Pool(float r, int n)
        {
            var v = new Vector3[n + 2]; var col = new Color[n + 2]; var tri = new int[n * 3];
            v[0] = Vector3.zero; col[0] = new Color(1, .78f, .42f, 1);
            for (int k = 0; k <= n; k++)
            {
                float a = 2 * Mathf.PI * k / n;
                v[k + 1] = new Vector3(r * Mathf.Cos(a), 0, r * Mathf.Sin(a)); col[k + 1] = Color.black;
            }
            for (int k = 0; k < n; k++) { tri[k * 3] = 0; tri[k * 3 + 1] = k + 2; tri[k * 3 + 2] = k + 1; }
            var m = new Mesh { name = "Door pool" };
            m.vertices = v; m.colors = col; m.triangles = tri;
            m.RecalculateBounds();
            return m;
        }

        // ConeGeometry(r, len, n, 1, true).translate(0, -len/2, 0).rotateZ(PI/2): the tip at the lamp, the open end
        // len along +x; both faces (DoubleSide)
        static Mesh Cone(float r, float len, int n)
        {
            var v = new Vector3[n + 2]; var tri = new List<int>();
            v[0] = Vector3.zero;
            for (int k = 0; k <= n; k++)
            {
                float a = 2 * Mathf.PI * k / n;
                v[k + 1] = new Vector3(len, r * Mathf.Cos(a), r * Mathf.Sin(a));
            }
            for (int k = 1; k <= n; k++) { tri.Add(0); tri.Add(k); tri.Add(k + 1); tri.Add(0); tri.Add(k + 1); tri.Add(k); }
            var m = new Mesh { name = "Lighthouse beam" };
            m.vertices = v; m.SetTriangles(tri, 0);
            m.RecalculateBounds();
            return m;
        }

        void Update()
        {
            if (View == null || View.Sites == null) return;
            double t = Time.time, e = Evening.At(t);
            Eve = e;

            // updateWeather: sky and fog, sun and sky light (colours blend in linear light, the camera takes sRGB)
            var sky = C(Evening.Sky(e)).gamma;
            if (Cam != null) Cam.backgroundColor = sky;
            RenderSettings.fogColor = sky;
            if (Sun != null) { Sun.color = C(Evening.Sun(e)).gamma; Sun.intensity = (float)(Evening.SunK(e) / System.Math.PI); }
            float hk = (float)(Evening.HemiK(e) / System.Math.PI);
            Shader.SetGlobalVector(HemiSkyId, (Vector4)(C(Evening.Hemi(e)) * hk));
            Shader.SetGlobalVector(HemiGroundId, (Vector4)(C(Evening.Lin(Evening.GROUND)) * hk));

            // the lit windows and the door pools, found again once a second
            if (Evening.LightsOn(e))
            {
                if ((winT -= Time.deltaTime) <= 0)
                {
                    winT = 1;
                    eve.Refresh(View.Sites, View.Land, View.Lands);
                    winM.Clear(); doorM.Clear();
                    foreach (var w in eve.Windows) winM.Add(Matrix4x4.TRS(LandView.ToWorld(w[0], w[1], w[2]), Quaternion.identity, Vector3.one));
                    foreach (var d in eve.Doors) doorM.Add(Matrix4x4.TRS(LandView.ToWorld(d[0], d[1], d[2]), Quaternion.identity, new Vector3(.62f, 1, .5f)));
                }
                if (winMat != null && winM.Count > 0)
                {
                    var wc = C(Evening.Lin(Evening.WIN)); wc.a = (float)Evening.WinOpacity(e);
                    winMat.SetVector(ColorId, wc);   // already linear: SetColor would convert it again
                    Graphics.DrawMeshInstanced(quad, 0, winMat, winM, null, ShadowCastingMode.Off, false);
                }
                if (poolMat != null && doorM.Count > 0)
                {
                    poolMat.SetVector(ColorId, new Vector4(1, 1, 1, (float)Evening.PoolOpacity(e, t)));
                    Graphics.DrawMeshInstanced(pool, 0, poolMat, doorM, null, ShadowCastingMode.Off, false);
                }
            }
            else winT = 0;

            // updateBeam: the restored lighthouse turns its beam (rotation.y = time × .7)
            var lamp = Evening.Beam(View.Sites, View.Land, e);
            if (lamp != null && beamMat != null)
            {
                var bc = C(Evening.Lin(Evening.BEAM)); bc.a = (float)Evening.BeamOpacity(e);
                beamMat.SetVector(ColorId, bc);
                var rot = Quaternion.Euler(0, -(float)(Evening.BeamYaw(t) * Mathf.Rad2Deg), 0);
                Graphics.DrawMesh(cone, Matrix4x4.TRS(LandView.ToWorld(lamp[0], lamp[1], lamp[2]), rot, Vector3.one), beamMat, 0, null, 0, null, ShadowCastingMode.Off, false);
            }
        }
    }
}
