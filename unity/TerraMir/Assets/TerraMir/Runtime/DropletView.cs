// The drops of water and the glints of Core/Droplets.cs (step U729): Draws hands each of their places over, and a clear drop or a soft star is drawn there (Shaders/Drop). FlameView, which
// runs after every view, has them drawn at the end of the frame.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class DropletView : MonoBehaviour
    {
        public LandView View;
        const int MOST = 1000; const float ROUND = 2.3f, RAYS = 3.2f;   // the quad for a ball's radius: a drop with its soft rim, a star with its thin rays
        sealed class Look { public int Kind; public bool Tinted; public Color Own; public Vector3 Half, Mid; }
        readonly Dictionary<Mesh, Look> looks = new Dictionary<Mesh, Look>(); static readonly int ColorId = Shader.PropertyToID("_Color");
        internal void Sweep() => Draws.Sweep(looks);
        readonly Matrix4x4[] at = new Matrix4x4[MOST]; readonly Vector4[] paint = new Vector4[MOST]; int n, frame = -1; Mesh quad; Material mat; MaterialPropertyBlock props; Look look; Vector4 now; Quaternion turn; Vector3 right, up, on;
        public int Drawn { get; private set; }

        void Start()
        {
            var shader = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Drop") : null; if (shader == null) { enabled = false; return; } mat = new Material(shader) { enableInstancing = true }; props = new MaterialPropertyBlock();
            quad = new Mesh { name = "Drop quad" }; quad.vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0) };
            quad.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }; quad.triangles = new[] { 0, 2, 1, 2, 3, 1 }; quad.RecalculateBounds(); Draws.Drops = this;
        }

        public bool Takes(Mesh mesh, Material was)
        {
            if (mesh == null) return false;
            if (!looks.TryGetValue(mesh, out look))
            {
                int kind = Droplets.Of(mesh.name); if (kind != Droplets.NONE && !Forge.Up(mesh)) return true; looks[mesh] = look = new Look { Kind = kind, Own = Color.white, Half = mesh.bounds.extents, Mid = mesh.bounds.center }; if (look.Kind == Droplets.NONE) return false;
                var c = mesh.colors; if (c.Length > 0) { float r = 0, g = 0, b = 0; foreach (var q in c) { r += q.r; g += q.g; b += q.b; } look.Own = new Color(r / c.Length, g / c.Length, b / c.Length); } look.Tinted = was != null && was.HasProperty(ColorId);
            }
            if (look.Kind == Droplets.NONE) return false; now = new Vector4(look.Own.r, look.Own.g, look.Own.b, 1); if (look.Tinted) { var t = was.GetVector(ColorId); now = new Vector4(now.x * t.x, now.y * t.y, now.z * t.z, t.w); } return true;
        }

        public void Add(in Matrix4x4 m)
        {
            if (look == null || n >= MOST) return; if (frame != Time.frameCount) { frame = Time.frameCount; var cam = Camera.main; if (cam == null) return; turn = cam.transform.rotation; right = turn * Vector3.right; up = turn * Vector3.up; on = turn * Vector3.forward; }
            float w = SmokeView.Reach(m, right, look.Half), h = SmokeView.Reach(m, up, look.Half); if (w < .001f || h < .001f) return; var mid = m.MultiplyPoint3x4(look.Mid) - on * w; bool star = look.Kind == Droplets.STAR; float s = star ? RAYS : ROUND; if (star) w = h = Mathf.Max(w, h);
            at[n] = Matrix4x4.TRS(mid, turn, new Vector3(w * s, h * s, look.Kind)); paint[n++] = now;
        }

        public void Draw() { Drawn = n; if (n == 0) return; props.Clear(); props.SetVectorArray(ColorId, paint); Graphics.DrawMeshInstanced(quad, 0, mat, at, n, props, ShadowCastingMode.Off, false); n = 0; }
        void OnDestroy() { if (Draws.Drops == this) Draws.Drops = null; }
    }
}
