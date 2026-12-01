// Draws the butterfly nets of step U106 (Core/Nets) as the prototype's updateNets: the net in each playing child's hand
// (netM from netmesh.bytes, tipped by how far it is swung), and the butterfly it chases (nbM: two wing triangles, both
// sides, unlit, in the colour of the order it is drawn in), its wings beating. The net's swing eases here each frame.
// Step U107: updateJRope's jump rope too (jrM: four at most, no shadow), turning about the line through the hands.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class NetView : MonoBehaviour
    {
        public LandView View;

        Mesh net, wings, rope;
        Material mat, wingMat;
        readonly Matrix4x4[] netM = new Matrix4x4[Nets.MAX], flyM = new Matrix4x4[Nets.MAX], ropeM = new Matrix4x4[4];
        readonly Vector4[] flyC = new Vector4[Nets.MAX];
        readonly MaterialPropertyBlock props = new MaterialPropertyBlock();
        static readonly int ColorId = Shader.PropertyToID("_Color");

        static Color Lin(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f).linear;

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/netmesh");
            var smooth = Shader.Find("TerraMir/Smooth"); var wing = Shader.Find("TerraMir/Wing");
            if (bytes == null || smooth == null || wing == null) { Debug.LogError("TerraMir: netmesh.bytes or the Smooth/Wing shaders are missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
            {
                if (b.Type == "net") net = BuildingView.ToMesh(b, gamma);
                else if (b.Type == "jrope") rope = BuildingView.ToMesh(b, gamma);
            }
            if (net == null || rope == null) { Debug.LogError("TerraMir: netmesh.bytes lacks the net or the jump rope"); enabled = false; return; }
            // nbGeo: two wing triangles (z mirrored)
            wings = new Mesh { name = "Butterfly" };
            wings.vertices = new[] { Vector3.zero, new Vector3(-.1f, 0, -.06f), new Vector3(-.09f, 0, .05f), Vector3.zero, new Vector3(.1f, 0, -.06f), new Vector3(.09f, 0, .05f) };
            wings.triangles = new[] { 0, 2, 1, 3, 5, 4 };
            wings.RecalculateBounds();
            mat = new Material(smooth) { enableInstancing = true };
            wingMat = new Material(wing) { enableInstancing = true };
            for (int k = 0; k < Nets.MAX; k++) flyC[k] = Lin(Nets.FLY_COL[k % 4]);
        }

        void LateUpdate()
        {
            var kids = View != null ? View.Kids : null;
            if (kids == null || mat == null) return;
            double dt = Mathf.Min(Time.deltaTime, .05f), t = Time.time;
            int n = 0, b = 0;
            foreach (var h in kids.List)
            {
                if (n >= Nets.MAX) break;
                if (!(h.Pk == Kids.PK_NET && h.St == "play" && h.Grow > .5)) continue;
                Nets.Ease(h, dt, t);
                Nets.NetAt(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(h.Np * Mathf.Rad2Deg), Vector3.right);
                netM[n++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, new Vector3(1.05f, 1.05f, 1.05f));
                if (b < Nets.MAX && Nets.FlyLook(h.Nb, t, h.Ph, out double fx, out double fy, out double fz, out double ry, out double sx, out double s))
                    flyM[b++] = Matrix4x4.TRS(LandView.ToWorld(fx, fy, fz), Quaternion.AngleAxis(-(float)(ry * Mathf.Rad2Deg), Vector3.up), new Vector3((float)sx, (float)s, (float)s));
            }
            int r = 0;
            foreach (var h in kids.List)
            {
                if (r >= ropeM.Length) break;
                if (!(h.Pk == Kids.PK_ROPE && h.St == "play" && h.Grow > .5)) continue;
                Nets.RopeAt(h, out double x, out double y, out double z);
                var q = Quaternion.AngleAxis(-(float)(h.Rot * Mathf.Rad2Deg), Vector3.up) * Quaternion.AngleAxis(-(float)(h.Jp * Mathf.Rad2Deg), Vector3.right);
                ropeM[r++] = Matrix4x4.TRS(LandView.ToWorld(x, y, z), q, Vector3.one * (float)h.Grow);
            }
            if (r > 0) Graphics.DrawMeshInstanced(rope, 0, mat, ropeM, r, null, ShadowCastingMode.Off, true);
            if (n > 0) Graphics.DrawMeshInstanced(net, 0, mat, netM, n, null, ShadowCastingMode.Off, true);
            if (b > 0) { props.Clear(); props.SetVectorArray(ColorId, flyC); Graphics.DrawMeshInstanced(wings, 0, wingMat, flyM, b, props, ShadowCastingMode.Off, false); }
        }
    }
}
