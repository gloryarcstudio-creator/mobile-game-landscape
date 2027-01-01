// Step U1253: the scarves that the player has given away, round the shoulders of those who wear them (Core/Wardrobe.Scarf, shape: Core/Neckscarf). Each pattern is painted once, one in a frame, and shared by all who wear it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    static class Scarves
    {
        const float FAR = 42; const int MANY = 40; static readonly Dictionary<string, Vatcloths.Skin> skins = new Dictionary<string, Vatcloths.Skin>(); static Mesh mesh; static int painted = -1;
        static void Shape(List<double> p, List<double> n, List<double> w, List<int> t, int around, int down) => Herds.Neckscarf(p, n, w, t, around, down);

        // body: where the figure's body is drawn
        public static void Tied(string scarf, in Matrix4x4 body)
        {
            var eye = Camera.main; if (eye == null || (new Vector3(body.m03, body.m13, body.m23) - eye.transform.position).sqrMagnitude > FAR * FAR) return; if (!skins.TryGetValue(scarf, out var s) || s.Picture == null)
            {
                if (painted == Time.frameCount) return; painted = Time.frameCount; if (skins.Count >= MANY) { foreach (var q in skins.Values) q.Destroy(); skins.Clear(); } s = null; if (!(Knotdye.From(scarf) is Knotdye c) || !Vatcloths.Paint(ref s, c)) return; skins[scarf] = s;
            }
            if (mesh == null) { var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); Shape(p, n, w, t, 40, 9); mesh = Vatcloths.Shaped("Scarf worn", p, n, w, t); }
            s.Mat.SetVector("_Color", new Vector4(1, Mathf.Lerp(.10f, .06f, (float)EveningView.Eve), 0, 0)); Draws.One(mesh, body, s.Mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }
        // for a picture of the whole figure (Figures.Whole): the same with the colours at its corners
        public static void Add(string scarf, List<Vector3> v, List<Vector3> nr, List<Color> col, List<int> tri)
        {
            if (!(Knotdye.From(scarf) is Knotdye c)) return; var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); Shape(p, n, w, t, 96, 26); int at = v.Count; for (int k = 0; k < p.Count / 3; k++)
            {
                v.Add(new Vector3((float)p[k * 3], (float)p[k * 3 + 1], -(float)p[k * 3 + 2])); nr.Add(new Vector3((float)n[k * 3], (float)n[k * 3 + 1], -(float)n[k * 3 + 2])); var o = c.At(w[k * 2] * 2 - 1, w[k * 2 + 1] * 2 - 1); var q = new Color((float)o[0], (float)o[1], (float)o[2]).linear; q.a = 1; col.Add(q);
            }
            for (int k = 0; k < t.Count; k += 3) { tri.Add(at + t[k]); tri.Add(at + t[k + 2]); tri.Add(at + t[k + 1]); }
        }
    }
}
