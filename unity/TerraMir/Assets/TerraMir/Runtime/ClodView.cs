// Draws the clods and splashes (steps U83, U84) with Core/Clods: small cubes (.13 across) each in its own colour, like the
// prototype's clodMesh (MeshLambertMaterial with a colour per instance), tumbling and shrinking as they fall. The new
// ground's thumps after «Готово» and the clods' flight run here each frame.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class ClodView : MonoBehaviour
    {
        public LandView View;

        Mesh cube; Mesh[] bits; Material shaded; readonly int[] many = new int[Scatter.KINDS]; Matrix4x4[][] at; Vector4[][] tint;      // step U1081 (Core/Scatter)
        Material mat;
        MaterialPropertyBlock props;
        readonly Matrix4x4[] m = new Matrix4x4[Clods.CLOD_N];
        readonly Vector4[] col = new Vector4[Clods.CLOD_N];
        readonly Dictionary<int, Vector4> lin = new Dictionary<int, Vector4>();

        void Start()
        {
            var tinted = Shader.Find("TerraMir/Tinted");
            if (tinted == null) { Debug.LogError("TerraMir: the Tinted shader is missing"); enabled = false; return; }
            mat = new Material(tinted) { enableInstancing = true };
            props = new MaterialPropertyBlock();
            cube = Box((float)Clods.SIZE);
        }

        // BoxGeometry(s, s, s): four corners and a normal for each side, wound clockwise seen from outside
        static Mesh Box(float s)
        {
            float h = s / 2;
            var v = new List<Vector3>(); var nrm = new List<Vector3>(); var tri = new List<int>();
            void Side(Vector3 n, Vector3 b)
            {
                Vector3 a = Vector3.Cross(n, b), c = n * h;
                int o = v.Count;
                v.Add(c - a * h - b * h); v.Add(c + a * h - b * h); v.Add(c + a * h + b * h); v.Add(c - a * h + b * h);
                for (int k = 0; k < 4; k++) nrm.Add(n);
                tri.Add(o); tri.Add(o + 2); tri.Add(o + 1); tri.Add(o); tri.Add(o + 3); tri.Add(o + 2);
            }
            Side(Vector3.up, Vector3.forward); Side(Vector3.down, Vector3.forward);
            Side(Vector3.right, Vector3.up); Side(Vector3.left, Vector3.up); Side(Vector3.forward, Vector3.up); Side(Vector3.back, Vector3.up);
            var mesh = new Mesh { name = "Clod" };
            mesh.SetVertices(v); mesh.SetNormals(nrm); mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        Vector4 Lin(int hex)
        {
            if (!lin.TryGetValue(hex, out var c)) { var l = Evening.Lin(hex); c = new Vector4((float)l[0], (float)l[1], (float)l[2], 1); lin[hex] = c; }
            return c;
        }

        // step U1081: lumps, blades, drops and splinters, each kind with its own shape; a drop turns the way it flies
        void Bits(Clods cl)
        {
            if (bits == null)
            {
                bits = new Mesh[Scatter.KINDS]; at = new Matrix4x4[Scatter.KINDS][]; tint = new Vector4[Scatter.KINDS][]; bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma; shaded = new Material(Shader.Find("TerraMir/Person")) { enableInstancing = true };
                for (int k = 0; k < Scatter.KINDS; k++) { int kind = k; bits[k] = HeadlandArt.Shape("bit" + k, gamma, (p, n, c, t) => { Scatter.Shape(kind, p, n, c, t); return true; }); at[k] = new Matrix4x4[Clods.CLOD_N]; tint[k] = new Vector4[Clods.CLOD_N]; }
            }
            for (int k = 0; k < Scatter.KINDS; k++) many[k] = 0;
            foreach (var pt in cl.P)
            {
                if (pt.Sc <= 0) continue; int k = Scatter.Kind(pt.Col); var way = new Vector3((float)pt.Vx, (float)pt.Vy, -(float)pt.Vz);
                var q = k == Scatter.DROP ? Quaternion.FromToRotation(Vector3.up, way.sqrMagnitude > .0001f ? way.normalized : Vector3.down) : Quaternion.AngleAxis(-(float)(pt.A * 7 * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(-(float)(pt.A * 5 * Mathf.Rad2Deg) + (float)(pt.L * 9000 % 360), Vector3.up);
                at[k][many[k]] = Matrix4x4.TRS(LandView.ToWorld(pt.X, pt.Y, pt.Z), q, Vector3.one * (float)pt.Sc); tint[k][many[k]++] = Lin(pt.Col);
            }
            for (int k = 0; k < Scatter.KINDS; k++) if (many[k] > 0) { props.SetVectorArray("_Color", tint[k]); Draws.Instanced(bits[k], 0, shaded, at[k], many[k], props, ShadowCastingMode.Off, true); }
        }

        void LateUpdate()
        {
            var cl = View.Clods;
            if (cl == null) return;
            float dt = Mathf.Min(Time.deltaTime, .1f);
            View.Works?.UpdateThumps(dt);
            if (!cl.Update(dt)) return;
            if (View.Land != null && View.Land.ArtRevision >= 455) { Bits(cl); return; }
            int n = 0;
            foreach (var pt in cl.P)
            {
                if (pt.Sc <= 0) continue;
                var q = Quaternion.AngleAxis(-(float)(pt.A * 7 * Mathf.Rad2Deg), Vector3.right) * Quaternion.AngleAxis(-(float)(pt.A * 5 * Mathf.Rad2Deg), Vector3.up);   // rotation.set(a*7, a*5, 0)
                m[n] = Matrix4x4.TRS(LandView.ToWorld(pt.X, pt.Y, pt.Z), q, Vector3.one * (float)pt.Sc);
                col[n] = Lin(pt.Col);
                n++;
            }
            if (n == 0) return;
            props.SetVectorArray("_Color", col);
            Draws.Instanced(cube, 0, mat, m, n, props, ShadowCastingMode.Off, true);
        }
    }
}
