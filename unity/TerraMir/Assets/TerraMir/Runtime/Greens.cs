// Step U1111 (Core/Greenery): the twigs of a building's or a decoration's trees and bushes are a model of their own, drawn wherever that building is drawn, in the shader of the woods.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public static partial class Draws
    {
        static Material twigs; public static Material Twigs      // what they are drawn with
        {
            get { if (twigs != null) return twigs; var s = Shader.Find("TerraMir/Foliage"); if (s == null) return null; twigs = new Material(s) { name = "Twigs", enableInstancing = true, hideFlags = HideFlags.HideAndDontSave }; twigs.SetTexture("_Corolla", Paints.Of("Corolla")); twigs.SetTexture("_Bark", Paints.Of("Bark")); return twigs; }
        }
        static readonly Dictionary<Mesh, Mesh> greens = new Dictionary<Mesh, Mesh>(); static readonly HashSet<Mesh> worn = new HashSet<Mesh>();

        // the twigs that go with this model, or null
        public static Mesh Green(Mesh of) => greens.Count > 0 && of != null && greens.TryGetValue(of, out var g) ? g : null;
        internal static void Wear(Mesh of, Sheet green) { greens.TryGetValue(of, out var old); if (green != null) greens[of] = green.Build(); else greens.Remove(of); if (old != null) Bare(old); }
        // a copy of the model has the same twigs
        internal static void Wear(Mesh copy, Mesh of) { if (Green(of) is Mesh g) greens[copy] = g; }
        static void Bare(Mesh old) { foreach (var g in greens.Values) if (ReferenceEquals(g, old)) return; Object.Destroy(old); }
        // the twigs of models that are gone (Sweep)
        static void Prune() { worn.Clear(); foreach (var g in greens.Values) worn.Add(g); Sweep(greens); foreach (var g in greens.Values) worn.Remove(g); foreach (var g in worn) if (g != null) Object.Destroy(g); worn.Clear(); Mow(); }
        // step U1112 (Core/Sods): the lawn of a model, drawn with the land's own material; set by LandView
        public static Material Turf; static readonly Dictionary<Mesh, Mesh> lawns = new Dictionary<Mesh, Mesh>();
        public static Mesh Lawn(Mesh of) => lawns.Count > 0 && of != null && lawns.TryGetValue(of, out var g) ? g : null;
        internal static void Lay(Mesh of, Sheet lawn) { if (lawns.TryGetValue(of, out var old)) { lawns.Remove(of); if (old != null) Object.Destroy(old); } if (lawn != null) lawns[of] = lawn.Build(); }
        static readonly List<Mesh> bare = new List<Mesh>(); static void Mow() { bare.Clear(); foreach (var kv in lawns) if (kv.Key == null) bare.Add(kv.Key); foreach (var k in bare) { if (lawns[k] != null) Object.Destroy(lawns[k]); lawns.Remove(k); } bare.Clear(); }
        static Mesh Turfed(Mesh of, Material mat) => lawns.Count == 0 || Turf == null || mat == null || mat.renderQueue >= 3000 ? null : Lawn(of);
        // whatever is see-through, a building that is only being placed, is drawn without them
        static Mesh Twigged(Mesh of, Material mat) => greens.Count == 0 || mat == null || mat.renderQueue >= 3000 || Twigs == null ? null : Green(of);
    }

    public sealed partial class Sheet
    {
        internal Sheet Green, Lawn;                             // its twigs; its sod
        // a sheet that the land's shader takes for level ground without a mark or a path on it
        internal void Turf(List<double> at)
        {
            int n = at.Count / 3; var v = new Vector3[n]; var up = new Vector3[n]; var tri = new int[n]; for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(at[k * 3], at[k * 3 + 1], at[k * 3 + 2]); up[k] = Vector3.up; tri[k] = k % 3 == 0 ? k : k % 3 == 1 ? k + 1 : k - 1; }
            Lawn = new Sheet { name = "Trodden lawn of " + name, vertices = v, normals = up, colors = new Color[n], uv = new Vector2[n], triangles = tri };
        }
        // the twigs of these bushes join those that are there
        internal void Grow(Greenery g)
        {
            if (g == null || !g.Any) return; Green ??= new Sheet { name = "Sprigs of " + name }; var s = Green; int first = s.vertexCount, n = g.Pos.Count / 3; var v = new List<Vector3>(s.vertices); var nr = new List<Vector3>(s.normals); var col = new List<Color>(s.colors); var card = new List<Vector4>(); s.GetOn(card); var tri = new List<int>(s.triangles);
            for (int k = 0; k < n; k++) { v.Add(LandView.ToWorld(g.Pos[k * 3], g.Pos[k * 3 + 1], g.Pos[k * 3 + 2])); nr.Add(LandView.ToWorld(g.Nor[k * 3], g.Nor[k * 3 + 1], g.Nor[k * 3 + 2])); col.Add(new Color((float)g.Col[k * 3], (float)g.Col[k * 3 + 1], (float)g.Col[k * 3 + 2], 1)); card.Add(Vector4.zero); }
            for (int k = 0; k < g.Bark.At.Count; k++) card[first + g.Bark.At[k]] = new Vector4((float)g.Bark.U[k], (float)g.Bark.V[k], Barks.CARD, 0);      // step U1118
            for (int k = 0; k < g.Card.At.Count; k++) card[first + g.Card.At[k]] = new Vector4((float)g.Card.U[k], (float)g.Card.V[k], Corollas.CARD, 0); for (int t = 0; t + 2 < g.Tri.Count; t += 3) { tri.Add(first + g.Tri[t]); tri.Add(first + g.Tri[t + 2]); tri.Add(first + g.Tri[t + 1]); }
            s.SetVertices(v); s.SetNormals(nr); s.SetColors(col); s.SetOn(card); s.SetTriangles(tri); Trim();
        }
        // without the corners that no triangle has
        void Trim()
        {
            int n = vertices.Length; var to = new int[n]; foreach (int k in triangles) to[k] = 1; int m = 0; for (int k = 0; k < n; k++) to[k] = to[k] == 1 ? m++ : -1; if (m == n) return;
            T[] Kept<T>(T[] a) { if (a == null || a.Length != n) return a; var r = new T[m]; for (int k = 0; k < n; k++) if (to[k] >= 0) r[to[k]] = a[k]; return r; } vertices = Kept(vertices); normals = Kept(normals); colors = Kept(colors); uv = Kept(uv); on = Kept(on); snow = Kept(snow); triangles = System.Array.ConvertAll(triangles, k => to[k]);
        }
        // the same twigs in the snowy lands: white where they look up
        internal Sheet Frosted()
        {
            var c = (Color[])colors.Clone(); var frost = new Color(1.02f, 1.10f, 1.20f); for (int k = 0; k < c.Length; k++) { float up = Mathf.Clamp01((normals[k].normalized.y - .12f) / .5f); up = up * up * (3 - 2 * up); c[k] = Color.Lerp(c[k], frost, up * .92f); } var s = new Sheet { name = name, vertices = vertices, normals = normals, colors = c, triangles = triangles }; s.on = on; return s;
        }
        // of the twigs those that hang wholly below this height, for a building that is still going up
        internal Sheet Below(float high) { var tri = new List<int>(); for (int t = 0; t + 5 < triangles.Length; t += 6) { bool up = false; for (int q = 0; q < 6; q++) up |= vertices[triangles[t + q]].y > high; if (!up) for (int q = 0; q < 6; q++) tri.Add(triangles[t + q]); } if (tri.Count == 0) return null; var s = new Sheet { name = name, vertices = vertices, normals = normals, colors = colors, triangles = tri.ToArray() }; s.on = on; s.Trim(); return s; }
    }
}
