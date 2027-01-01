// Step U1239: the sail of the player's kite (Core/Kitecraft, Core/Kiteflight): its mesh, its painting, which is made beside the game and anew when the colours or the picture are changed, and the small pictures for the buttons.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class Kitepaper
    {
        const int WIDE = 256, HIGH = 316, SMALL = 58, TALL = 72; readonly Shader shader = Shader.Find("TerraMir/Canvas"); Mesh mesh; Material mat; Texture2D sail; Task<byte[]> work; string has = "", comes = ""; readonly Dictionary<int, Texture2D> small = new Dictionary<int, Texture2D>();

        static Task<byte[]> Painted(int hue, int motif, int wide, int high, bool cut) => Distant.Beside ? Task.Run(() => Kitecraft.Picture(hue, motif, wide, high, cut)) : Task.FromResult(Kitecraft.Picture(hue, motif, wide, high, cut));
        public void Draw(Kiteflight kite)
        {
            if (shader == null || !kite.On) return; string now = kite.Craft.Saved; if (work != null && work.IsCompleted) { if (work.Status == TaskStatus.RanToCompletion) { Lay(work.Result); has = comes; } else { Debug.LogError("TerraMir: the kite was not painted: " + work.Exception?.InnerException?.Message); has = comes; } work = null; }
            if (work == null && now != has) { comes = now; work = Painted(kite.Craft.Hue, kite.Craft.Motif, WIDE, HIGH, false); } if (sail == null) return; if (mesh == null) mesh = Cloth(); mat.SetVector("_Color", new Vector4(1, Mathf.Lerp(.55f, .24f, (float)EveningView.Eve), 0, 0)); var s = kite.Sail; var m = Matrix4x4.identity;
            m.m00 = (float)s[0]; m.m10 = (float)s[1]; m.m20 = -(float)s[2]; m.m01 = (float)s[4]; m.m11 = (float)s[5]; m.m21 = -(float)s[6]; m.m02 = -(float)s[8]; m.m12 = -(float)s[9]; m.m22 = (float)s[10]; m.m03 = (float)s[12]; m.m13 = (float)s[13]; m.m23 = -(float)s[14]; Draws.One(mesh, m, mat, 0, null, 0, null, ShadowCastingMode.On, false);
        }
        void Lay(byte[] from)
        {
            if (sail == null) { sail = new Texture2D(WIDE, HIGH, TextureFormat.RGBA32, true, true) { name = "Kite", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; mat = new Material(shader) { mainTexture = sail }; } sail.SetPixels32(Pixels(from)); sail.Apply(true, false);
        }
        static Color32[] Pixels(byte[] from) { var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); return px; }
        static Mesh Cloth()
        {
            var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); Kitecraft.Sail(p, n, w, t); var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); for (int k = 0; k < p.Count / 3; k++) { pos.Add(new Vector3((float)p[k * 3], (float)p[k * 3 + 1], -(float)p[k * 3 + 2])); nor.Add(new Vector3((float)n[k * 3], (float)n[k * 3 + 1], -(float)n[k * 3 + 2])); uv.Add(new Vector2((float)w[k * 2], (float)w[k * 2 + 1])); }
            for (int k = 0; k < t.Count; k += 3) { int a = t[k + 1]; t[k + 1] = t[k + 2]; t[k + 2] = a; } var m = new Mesh { name = "Kite sail" }; m.SetVertices(pos); m.SetNormals(nor); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        // a small picture of such a kite for a button
        public Texture Small(int hue, int motif)
        {
            int key = hue * 100 + motif; if (small.TryGetValue(key, out var t)) return t; t = new Texture2D(SMALL, TALL, TextureFormat.RGBA32, false) { name = "Kite " + key, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(Pixels(Kitecraft.Picture(hue, motif, SMALL, TALL, true))); t.Apply(false, true); small[key] = t; return t;
        }
        public void Forget() { foreach (var t in small.Values) Object.Destroy(t); small.Clear(); }
    }
}
