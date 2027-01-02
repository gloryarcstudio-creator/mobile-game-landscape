// Step U1289: the wreaths that the player has woven, on the heads of those who wear them (Core/Wardrobe.Crown, shape: Core/Garlandware). From some steps away each flower is a handful of petals, near by all of it is there.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    static class Garlands
    {
        const float FAR = 46, NEAR = 3.4f; const int MANY = 24; static readonly Dictionary<string, Mesh> near = new Dictionary<string, Mesh>(), far = new Dictionary<string, Mesh>(); static Material mat; static int shaped = -1;
        static Mesh Of(string code, bool close)
        {
            var all = close ? near : far; if (all.TryGetValue(code, out var mesh) && mesh != null) return mesh; if (shaped == Time.frameCount) return null; shaped = Time.frameCount; if (all.Count >= (close ? MANY : MANY * 6)) { foreach (var q in all.Values) Object.Destroy(q); all.Clear(); }
            return all[code] = HeadlandArt.Shape("wreath", QualitySettings.activeColorSpace == ColorSpace.Gamma, (p, n, c, t) => { Herds.Garlanded(code, close, p, n, c, t); return true; });
        }
        // top: where the head is drawn
        public static void Worn(string code, in Matrix4x4 top)
        {
            var eye = Camera.main; if (eye == null) return; float off = (new Vector3(top.m03, top.m13, top.m23) - eye.transform.position).sqrMagnitude; if (off > FAR * FAR) return; bool close = off < NEAR * NEAR; var mesh = Of(code, close) ?? Of(code, !close); if (mesh == null) return;
            if (mat == null) { var s = Shader.Find("TerraMir/SmoothTint"); if (s == null) return; mat = new Material(s) { enableInstancing = true, color = Color.white }; mat.SetFloat("_Cull", 0); } Draws.One(mesh, top * Seat, mat, 0, null, 0, null, close ? ShadowCastingMode.On : ShadowCastingMode.Off, true);
        }
        static readonly Matrix4x4 Seat = Matrix4x4.TRS(new Vector3(0, .4300f, -.003f), Quaternion.Euler(-3.2f, 0, 0), Vector3.one);      // lower at the brow
        // for a picture of the whole figure (Figures.Whole); top: its head
        public static void Add(string code, in Matrix4x4 top, List<Vector3> v, List<Vector3> nr, List<Color> col, List<int> tri)
        {
            var m = Herds.Garlanded(code, true); if (m == null) return; int at = v.Count; var w = top * Seat; for (int k = 0; k < m.Count; k++) { v.Add(w.MultiplyPoint3x4(new Vector3((float)m.Pos[k * 3], (float)m.Pos[k * 3 + 1], -(float)m.Pos[k * 3 + 2]))); nr.Add(w.MultiplyVector(new Vector3((float)m.Nor[k * 3], (float)m.Nor[k * 3 + 1], -(float)m.Nor[k * 3 + 2])).normalized); col.Add(new Color((float)m.Col[k * 3], (float)m.Col[k * 3 + 1], (float)m.Col[k * 3 + 2], 1)); }
            for (int k = 0; k < m.Tri.Count; k += 3) { tri.Add(at + m.Tri[k]); tri.Add(at + m.Tri[k + 2]); tri.Add(at + m.Tri[k + 1]); }
        }
    }
}
