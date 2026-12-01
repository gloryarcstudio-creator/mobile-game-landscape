// Draws step U132's sunbeams (Core/KidsSun, updateZay242's zaySp and zayMr): the spot, a soft warm glow on the grass (the
// prototype's PlaneGeometry(1, 1) laid flat with a radial canvas, added light: here a disc with the canvas's gradient in its
// vertex colours, alpha folded in, Shaders/Glow) at .2 × .26 and flickering, turned toward the holder; and the pocket mirror
// in the holder's hand (BoxGeometry .05 × .004 × .04 of glass e9f6ff on a .056 × .006 × .046 frame 8a6a48 just under it,
// without light as MeshBasicMaterial; turned YXZ).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class ZayView : MonoBehaviour
    {
        public LandView View;

        Mesh spot, glass, frame;
        Material spotMat, glassMat, frameMat;
        readonly Matrix4x4[] spotM = new Matrix4x4[1], mirM = new Matrix4x4[1];
        static readonly int ColorId = Shader.PropertyToID("_Color");

        void Start()
        {
            var glow = Shader.Find("TerraMir/Glow"); var unlit = Shader.Find("TerraMir/Unlit");
            if (glow == null || unlit == null) { Debug.LogError("TerraMir: the Glow or Unlit shader is missing; the sunbeam is not drawn"); enabled = false; return; }
            spotMat = new Material(glow) { enableInstancing = true, renderQueue = 3002 };   // zaySp.renderOrder 2
            spotMat.SetVector(ColorId, new Vector4(1, 1, 1, 1));
            glassMat = new Material(unlit) { enableInstancing = true }; glassMat.SetVector(ColorId, Lin(0xe9f6ff));
            frameMat = new Material(unlit) { enableInstancing = true }; frameMat.SetVector(ColorId, Lin(0x8a6a48));
            spot = Spot(24);
            glass = Box(.05f, .004f, .04f, 0); frame = Box(.056f, .006f, .046f, -.004f);
        }

        static Vector4 Lin(int hex) { var l = Evening.Lin(hex); return new Vector4((float)l[0], (float)l[1], (float)l[2], 1); }

        // the canvas's gradient (stops 0, .4, .6, 1 of the radius .5: 255,255,230 at 1; 255,240,160 at .95; 255,205,90 at .5;
        // 255,180,60 at 0), each colour times its alpha, on rings of a flat disc
        static Mesh Spot(int n)
        {
            float[] rr = { 0, .2f, .3f, .5f };
            var cc = new[] { new Color(1, 1, .9f) * 1, new Color(1, .94f, .63f) * .95f, new Color(1, .8f, .35f) * .5f, Color.black };
            var v = new List<Vector3>(); var col = new List<Color>(); var tri = new List<int>();
            v.Add(Vector3.zero); col.Add(cc[0]);
            for (int r = 1; r < 4; r++)
                for (int k = 0; k < n; k++)
                {
                    float a = 2 * Mathf.PI * k / n;
                    v.Add(new Vector3(rr[r] * Mathf.Cos(a), 0, rr[r] * Mathf.Sin(a))); col.Add(cc[r]);
                }
            for (int k = 0; k < n; k++) { int k1 = (k + 1) % n; tri.Add(0); tri.Add(1 + k1); tri.Add(1 + k); }
            for (int r = 1; r < 3; r++)
            {
                int a0 = 1 + (r - 1) * n, b0 = 1 + r * n;
                for (int k = 0; k < n; k++)
                {
                    int k1 = (k + 1) % n;
                    tri.Add(a0 + k); tri.Add(a0 + k1); tri.Add(b0 + k1);
                    tri.Add(a0 + k); tri.Add(b0 + k1); tri.Add(b0 + k);
                }
            }
            var m = new Mesh { name = "Sunbeam" };
            m.SetVertices(v); m.SetColors(col); m.SetTriangles(tri, 0);
            m.RecalculateBounds();
            return m;
        }

        // BoxGeometry(w, h, d) raised by y: four corners for each side, wound clockwise seen from outside
        static Mesh Box(float w, float h, float d, float y)
        {
            var v = new List<Vector3>(); var nrm = new List<Vector3>(); var tri = new List<int>();
            var s = new Vector3(w / 2, h / 2, d / 2);
            void Side(Vector3 nv, Vector3 b)
            {
                Vector3 a = Vector3.Cross(nv, b);
                int o = v.Count;
                foreach (var p in new[] { nv - a - b, nv + a - b, nv + a + b, nv - a + b }) v.Add(Vector3.Scale(p, s) + new Vector3(0, y, 0));
                for (int k = 0; k < 4; k++) nrm.Add(nv);
                tri.Add(o); tri.Add(o + 2); tri.Add(o + 1); tri.Add(o); tri.Add(o + 3); tri.Add(o + 2);
            }
            Side(Vector3.up, Vector3.forward); Side(Vector3.down, Vector3.forward);
            Side(Vector3.right, Vector3.up); Side(Vector3.left, Vector3.up); Side(Vector3.forward, Vector3.up); Side(Vector3.back, Vector3.up);
            var mesh = new Mesh { name = "Mirror" };
            mesh.SetVertices(v); mesh.SetNormals(nrm); mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        void LateUpdate()
        {
            var kids = View != null ? View.Kids : null;
            if (kids == null || spot == null) return;
            int w = View.Land.W;
            foreach (var kv in kids.ZAY)
            {
                var S = kv.Value; if (!S.Drawn) continue;
                double cx = kv.Key % w + .5, cz = kv.Key / w + .5, ox = TerraMath.Wdx(cx, cz), oz = TerraMath.Wdz(cx, cz);
                float fl = (float)S.Fl;
                spotM[0] = Matrix4x4.TRS(LandView.ToWorld(S.Jx + ox, S.Jy, S.Jz + oz), Quaternion.AngleAxis(-(float)(S.Ry * Mathf.Rad2Deg), Vector3.up), new Vector3(.2f * fl, 1, .26f * fl));
                Graphics.DrawMeshInstanced(spot, 0, spotMat, spotM, 1, null, ShadowCastingMode.Off, false);
                var q = Quaternion.AngleAxis(-(float)(S.Mry * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(S.Mrx * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis((float)(S.Mrz * Mathf.Rad2Deg), Vector3.forward);
                mirM[0] = Matrix4x4.TRS(LandView.ToWorld(S.Mx + ox, S.My, S.Mz + oz), q, Vector3.one * (float)S.Ms);
                Graphics.DrawMeshInstanced(glass, 0, glassMat, mirM, 1, null, ShadowCastingMode.Off, false);
                Graphics.DrawMeshInstanced(frame, 0, frameMat, mirM, 1, null, ShadowCastingMode.Off, false);
            }
        }
    }
}
