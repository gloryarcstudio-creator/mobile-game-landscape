// The rings on the water of Core/WaterRings.cs (step U742): Draws hands each of their places over, and small waves run there (Shaders/Ripple). FlameView, which runs after every view,
// has them drawn at the end of the frame.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class RippleView : MonoBehaviour
    {
        public LandView View;
        const float SPARE = 2.6f;                              // how many widths of a wave the quad reaches beyond the crest
        sealed class Look { public bool Water, Tinted; public int Kind; public float Crest; public Color Own; }
        readonly Dictionary<Mesh, Look> looks = new Dictionary<Mesh, Look>(); static readonly int ColorId = Shader.PropertyToID("_Color");
        int kinds;
        internal void Sweep() => Draws.Sweep(looks);
        readonly WaterRings.Pond pond = new WaterRings.Pond(); readonly Matrix4x4[] at = new Matrix4x4[WaterRings.MOST]; readonly Vector4[] paint = new Vector4[WaterRings.MOST];
        Mesh quad; Material mat; MaterialPropertyBlock props; Look look; Vector4 now;
        public int Drawn { get; private set; }

        void Start()
        {
            var shader = View.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Ripple") : null; if (shader == null) { enabled = false; return; } mat = new Material(shader) { enableInstancing = true }; props = new MaterialPropertyBlock();
            quad = new Mesh { name = "Ripple quad" }; quad.vertices = new[] { new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1) };
            quad.triangles = new[] { 0, 2, 1, 2, 3, 1 }; quad.RecalculateBounds(); Draws.Ripples = this;
        }

        public bool Takes(Mesh mesh, Material was, MaterialPropertyBlock own)
        {
            if (mesh == null) return false;
            if (!looks.TryGetValue(mesh, out look))
            {
                bool water = WaterRings.Is(mesh.name); if (water && !Forge.Up(mesh)) return true; looks[mesh] = look = new Look { Water = water, Kind = kinds++, Own = Color.white }; if (!look.Water) return false; look.Crest = mesh.bounds.extents.x * .92f;
                var c = mesh.colors; if (c.Length > 0) { float r = 0, g = 0, b = 0; foreach (var q in c) { r += q.r; g += q.g; b += q.b; } look.Own = new Color(r / c.Length, g / c.Length, b / c.Length); } look.Tinted = was != null && was.HasProperty(ColorId);
            }
            if (!look.Water) return false; var t = own != null ? own.GetVector(ColorId) : look.Tinted ? was.GetVector(ColorId) : new Vector4(1, 1, 1, .7f);
            now = new Vector4(look.Own.r * t.x, look.Own.g * t.y, look.Own.b * t.z, Mathf.Min(.8f, t.w)); return true;
        }

        public void Add(in Matrix4x4 m)
        {
            if (look == null) return; float size = Mathf.Sqrt(m.m00 * m.m00 + m.m10 * m.m10 + m.m20 * m.m20); pond.Tell(look.Kind, m.m03, m.m13, m.m23, size * look.Crest, now.w, now.x, now.y, now.z);
        }

        public void Draw()
        {
            pond.Step(Time.deltaTime); int n = 0;
            foreach (var r in pond.Rings)
            {
                float a = (float)r.Alpha; if (a < .01f) continue; float wide = Mathf.Clamp((float)r.R * .3f, .008f, .05f), half = (float)r.R + wide * SPARE;
                at[n] = Matrix4x4.TRS(new Vector3((float)r.X, (float)r.Y, (float)r.Z), Quaternion.identity, new Vector3(half, wide, half)); paint[n++] = new Vector4((float)r.Red, (float)r.Green, (float)r.Blue, a);
            }
            Drawn = n; if (n == 0) return; props.Clear(); props.SetVectorArray(ColorId, paint); Graphics.DrawMeshInstanced(quad, 0, mat, at, n, props, ShadowCastingMode.Off, false);
        }

        void OnDestroy() { if (Draws.Ripples == this) Draws.Ripples = null; }
    }
}
