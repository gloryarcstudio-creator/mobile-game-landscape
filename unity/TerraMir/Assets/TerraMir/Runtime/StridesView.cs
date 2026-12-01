// Draws the giant strides and the stilts (step U77) with Core/Strides, from stridemesh.bytes: the cap turning on top of
// the pole, its four ropes (each to its child's hands, or hanging down to the pole), and the pair of stilts under each
// child on them. Each rope and stilt is a unit box stretched from one end to the other (seg64). Kids.Update moves them.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class StridesView : MonoBehaviour
    {
        public LandView View;

        Mesh cap, rope, stilt;
        Material mat;
        readonly Matrix4x4[] capM = new Matrix4x4[60], ropeM = new Matrix4x4[240], stiltM = new Matrix4x4[96];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/stridemesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: stridemesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "gscap") cap = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "gsrope") rope = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "stilt") stilt = BuildingView.ToMesh(b, gamma);
            }
            if (cap == null || rope == null || stilt == null) { Debug.LogError("TerraMir: stridemesh.bytes lacks the cap, the rope or the stilt"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);   // three.js rotation.y

        // seg64: a unit box (y 0..1) from a to b, given in the prototype's coordinates
        static Matrix4x4 Seg(double ax, double ay, double az, double bx, double by, double bz)
        {
            Vector3 a = LandView.ToWorld(ax, ay, az), d = LandView.ToWorld(bx, by, bz) - a;
            float l = d.magnitude;
            var q = l < 1e-4f ? Quaternion.identity : Quaternion.FromToRotation(Vector3.up, d / l);
            return Matrix4x4.TRS(a, q, new Vector3(1, Mathf.Max(l, 1e-4f), 1));
        }

        void LateUpdate()
        {
            var folk = View.Folk; var kids = View.Kids; var st = View.Strides;
            if (folk == null || kids == null || st == null) return;
            int n = 0, nr = 0;
            foreach (int c in folk.CellsOf(Strides.T_GIANT))
            {
                if (n >= capM.Length) break;
                if (View.Lands.Hidden(c)) continue;
                st.Cap(c, out double x, out double y, out double z);
                capM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), Turn(st.GiantAt(c).Ang), Vector3.one);
                for (int q = 0; q < 4 && nr < ropeM.Length; q++)
                {
                    Kids.Kid h = null;
                    foreach (var o in kids.List) if (o.St == "play" && o.Pk == Strides.T_GIANT && o.Play == c && o.Slot == q) { h = o; break; }
                    st.Rope(c, q, h, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1);
                    ropeM[nr++] = Seg(x0, y0, z0, x1, y1, z1);
                }
            }
            if (n > 0) Graphics.DrawMeshInstanced(cap, 0, mat, capM, n, null, ShadowCastingMode.On, true);
            if (nr > 0) Graphics.DrawMeshInstanced(rope, 0, mat, ropeM, nr, null, ShadowCastingMode.On, true);
            int ns = 0;
            foreach (var h in kids.List)
            {
                if (h.St != "play" || h.Pk != Strides.T_STILTS || ns + 2 > stiltM.Length) continue;
                for (int k = 0; k < 2; k++)
                {
                    st.Stilt(h, k, out double x0, out double y0, out double z0, out double x1, out double y1, out double z1);
                    stiltM[ns++] = Seg(x0, y0, z0, x1, y1, z1);
                }
            }
            if (ns > 0) Graphics.DrawMeshInstanced(stilt, 0, mat, stiltM, ns, null, ShadowCastingMode.On, true);
        }
    }
}
