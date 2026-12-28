// Draws the ring toss's rings (step U78) with Core/RingToss, from ringmesh.bytes: each ring in its colour, flying in its
// arc and spinning, or lying on a peg or beside it (decW58 · T(x, y, z) · Ry(yaw) · Rx(pitch)). Kids.Update moves them.
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class RingTossView : MonoBehaviour
    {
        public LandView View;

        readonly Mesh[] ring = new Mesh[5];
        Material mat; DecorView wares; bool told; static readonly string[] ROPES = { "ropering0", "ropering1", "ropering2", "ropering3", "ropering4" };
        readonly Matrix4x4[][] ringM = { new Matrix4x4[240], new Matrix4x4[240], new Matrix4x4[240], new Matrix4x4[240], new Matrix4x4[240] };
        readonly int[] ringN = new int[5];

        void Start()
        {
            var bytes = Resources.Load<TextAsset>("TerraMir/ringmesh");
            var smooth = Shader.Find("TerraMir/Smooth");
            if (bytes == null || smooth == null) { Debug.LogError("TerraMir: ringmesh.bytes or the Smooth shader is missing"); enabled = false; return; }
            bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            foreach (var b in BuildingMesh.Read(bytes.bytes))
                if (b.Type.Length == 5 && b.Type.StartsWith("ring")) { int k = b.Type[4] - '0'; if (k >= 0 && k < 5) ring[k] = BuildingView.ToMesh(b, gamma); }
            for (int k = 0; k < 5; k++) if (ring[k] == null) { Debug.LogError("TerraMir: ringmesh.bytes lacks a ring"); enabled = false; return; }
            mat = new Material(smooth) { enableInstancing = true };
        }

        static Quaternion Turn(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.up);        // three.js rotation.y
        static Quaternion AboutX(double a) => Quaternion.AngleAxis(-(float)(a * Mathf.Rad2Deg), Vector3.right);   // three.js rotation.x

        Kids.Kid Kid(int c, int turn) { if (View.Kids != null) foreach (var h in View.Kids.List) if (h.St == "play" && h.Pk == RingToss.T_RINGTOSS && h.Play == c && h.Slot % 2 == turn) return h; return null; }

        void LateUpdate()
        {
            var folk = View.Folk; var rt = View.RingToss; var decor = View.Decor;
            if (folk == null || rt == null || decor == null) return;
            for (int k = 0; k < 5; k++) ringN[k] = 0;
            int n = 0; bool made = Handwork.On(View.Land) && (wares ??= View.GetComponent<DecorView>()) != null && wares.Moving(ROPES[0], out _, out _);      // step U1035: rings of rope; the next one in the hands of whoever throws
            foreach (int c in folk.CellsOf(RingToss.T_RINGTOSS))
            {
                if (View.Lands.Hidden(c) || !rt.Boards.TryGetValue(c, out var s)) continue; var thrower = made && Yardgames.Held(s) ? Kid(c, s.Turn) : null; if (s.Rings.Count == 0 && thrower == null) continue;
                decor.Pose(c, out double x0, out double y0, out double z0, out double rot);
                var w = Matrix4x4.TRS(LandView.ToWorld(x0, y0, z0), Turn(rot), Vector3.one);
                if (thrower != null && n < 240) { int next = Yardgames.Next(s); ringM[next][ringN[next]++] = w * Matrix4x4.TRS(new Vector3(s.Turn == 1 ? .12f : -.12f, .175f, .315f), AboutX(1.25), Vector3.one); n++; }
                foreach (var r in s.Rings)
                {
                    if (n >= 240) break;
                    RingToss.Pose(r, out double x, out double y, out double z, out double pitch, out double yaw);
                    ringM[r.Col][ringN[r.Col]++] = w * Matrix4x4.TRS(new Vector3((float)x, (float)y, (float)-z), Turn(yaw) * AboutX(pitch), Vector3.one);
                    n++;
                }
            }
            for (int k = 0; k < 5 && made; k++) if (wares.Moving(ROPES[k], out var rope, out var wood)) { if (!told) rope.name = ring[k].name; if (ringN[k] > 0) Draws.Instanced(rope, 0, wood, ringM[k], ringN[k], null, ShadowCastingMode.On, true); }
            told |= made; if (made) return;
            for (int k = 0; k < 5; k++) if (ringN[k] > 0) Draws.Instanced(ring[k], 0, mat, ringM[k], ringN[k], null, ShadowCastingMode.On, true);
        }
    }
}
