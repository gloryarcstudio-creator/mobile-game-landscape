// Step U1234: the pots the player has made (Core/Claypot, Core/Pottery) as Unity's meshes and pictures: the one on the wheel, which changes its form under the finger, and those on the shelf.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class Potware
    {
        const string PICTURE = "_MainTex", HEAT = "_Heat"; static int[] faces; static Vector2[] places;
        readonly float[] at = new float[Claypot.Corners * 3], normal = new float[Claypot.Corners * 3]; readonly Vector3[] v = new Vector3[Claypot.Corners], n = new Vector3[Claypot.Corners];
        sealed class Ware { public Mesh Form; public Material Skin; public Texture2D Picture; public void Destroy() { if (Form != null) Object.Destroy(Form); if (Skin != null) Object.Destroy(Skin); if (Picture != null) Object.Destroy(Picture); } }
        readonly Dictionary<string, Ware> shelf = new Dictionary<string, Ware>(); Ware wheel; Texture2D wet; int shape = -1; string skin = ""; static Shader glaze;

        static Texture2D Pictured(byte[] px, int wide, int high)
        {
            var t = new Texture2D(wide, high, TextureFormat.RGBA32, true) { name = "Pot", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear }; var c = new Color32[wide * high]; for (int k = 0; k < c.Length; k++) c[k] = new Color32(px[k * 4], px[k * 4 + 1], px[k * 4 + 2], px[k * 4 + 3]); t.SetPixels32(c); t.Apply(true, false); return t;
        }
        void Shaped(Mesh m, Claypot p, bool first)
        {
            p.Form(at, normal); for (int k = 0; k < v.Length; k++) { v[k] = new Vector3(at[k * 3], at[k * 3 + 1], at[k * 3 + 2]); n[k] = new Vector3(normal[k * 3], normal[k * 3 + 1], normal[k * 3 + 2]); } m.vertices = v; m.normals = n;
            if (first) { if (faces == null) { faces = Claypot.Faces(); var q = Claypot.Places(); places = new Vector2[Claypot.Corners]; for (int k = 0; k < places.Length; k++) places[k] = new Vector2(q[k * 2], q[k * 2 + 1]); } m.uv = places; m.triangles = faces; } m.bounds = new Bounds(new Vector3(0, .09f, 0), new Vector3(.2f, .2f, .2f));
        }
        static Ware New(string name) { if (glaze == null) glaze = Shader.Find("TerraMir/Glaze"); if (glaze == null) return null; return new Ware { Form = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }, Skin = new Material(glaze) { hideFlags = HideFlags.HideAndDontSave } }; }

        // the one on the wheel as it is just now
        public bool Wheel(Pottery p, out Mesh form, out Material with)
        {
            form = null; with = null; if (!p.On) return false; if (wheel == null) { wheel = New("Pot on the wheel"); if (wheel == null) return false; shape = -1; skin = ""; } if (shape != p.Shape) { Shaped(wheel.Form, p.Now, shape < 0); shape = p.Shape; }
            string now = p.St == Pottery.Stage.Shape ? "wet" : (p.Fired ? "+" : "-") + p.Now.Glaze + "." + p.Now.Motif + "." + p.Shape; if (now != skin)
            {
                skin = now; if (wheel.Picture != null && wheel.Picture != wet) Object.Destroy(wheel.Picture); if (now == "wet") { if (wet == null) wet = Pictured(Claypot.Wet(128, 256), 128, 256); wheel.Picture = wet; } else wheel.Picture = Pictured(p.Now.Skin(512, 256, p.Fired), 512, 256); wheel.Skin.SetTexture(PICTURE, wheel.Picture);
            }
            wheel.Skin.SetFloat(HEAT, (float)p.Heat); form = wheel.Form; with = wheel.Skin; return true;
        }
        // one that is finished
        public bool Fired(Claypot p, out Mesh form, out Material with)
        {
            string key = p.Saved; if (!shelf.TryGetValue(key, out var w)) { w = New("Pot " + key); if (w != null) { Shaped(w.Form, p, true); w.Picture = Pictured(p.Skin(256, 128, true), 256, 128); w.Skin.SetTexture(PICTURE, w.Picture); } shelf[key] = w; } form = w?.Form; with = w?.Skin; return w != null;
        }
        // those nobody has any more
        public void Keep(Pottery p) { var gone = new List<string>(); foreach (var q in shelf) if (!p.Made.Exists(m => m.Saved == q.Key)) gone.Add(q.Key); foreach (string key in gone) { shelf[key]?.Destroy(); shelf.Remove(key); } }
        public void Leave() { if (wheel == null) return; if (wheel.Picture == wet) wheel.Picture = null; wheel.Destroy(); wheel = null; if (wet != null) Object.Destroy(wet); wet = null; }
        public void Destroy() { Leave(); foreach (var q in shelf.Values) q?.Destroy(); shelf.Clear(); }
    }
}
