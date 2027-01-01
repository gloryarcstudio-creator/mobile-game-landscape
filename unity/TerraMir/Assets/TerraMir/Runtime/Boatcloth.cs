// Step U1256: what is painted of the player's boat (Core/Ownboat): the large sail, the small one and the pennant from one picture, the two boards with the name from another. Both are made beside the game and anew when the player chooses
// something else; the new sail is hung when the old one is down (Core/Boatberth). The same pictures sail with the newcomers' boat (Core/Landfall) and with the trip (Core/Cruise). Also the small pictures for the buttons.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class Boatcloth
    {
        // one painting: what it shows, what is being painted
        sealed class Sheet
        {
            readonly string name; readonly int wide, high; readonly Shader shader; Task<byte[]> work; string has, comes, ready; byte[] next; Texture2D tex; public Material Mat;
            public Sheet(Shader shader, string name, int wide, int high) { this.shader = shader; this.name = name; this.wide = wide; this.high = high; }
            public void Want(string key, Func<int, int, byte[]> paint)
            {
                if (work != null && work.IsCompleted) { if (work.Status == TaskStatus.RanToCompletion) { next = work.Result; ready = comes; } else { Debug.LogError("TerraMir: " + name + " was not painted: " + work.Exception?.InnerException?.Message); ready = comes; } work = null; }
                if (work == null && key != has && key != ready) { comes = key; int w = wide, h = high; work = Distant.Beside ? Task.Run(() => paint(w, h)) : Task.FromResult(paint(w, h)); }
            }
            public bool Is(string key) => ready == key || has == key; public bool Hangs => tex != null;
            public void Show(string key)
            {
                if (has == key || ready != key || next == null) return; if (tex == null) { tex = new Texture2D(wide, high, TextureFormat.RGBA32, true, true) { name = name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; Mat = new Material(shader) { mainTexture = tex }; } tex.SetPixels32(Pixels(next)); tex.Apply(true, false); has = key; next = null;
            }
        }
        const int SMALL = 64, TALL = 70; readonly Shader shader = Shader.Find("TerraMir/Canvas"); readonly Sheet sail, board; readonly Sheet[] sails = new Sheet[2], plates = new Sheet[2]; Mesh large, small, boards; readonly Dictionary<int, Texture2D> pictures = new Dictionary<int, Texture2D>();
        public Boatcloth() { sail = new Sheet(shader, "Boat sail", 300, 328); board = new Sheet(shader, "Boat name", 448, 70); for (int k = 0; k < 2; k++) { sails[k] = new Sheet(shader, "Race sail " + k, 200, 219); plates[k] = new Sheet(shader, "Race name " + k, 320, 50); } }

        static Color32[] Pixels(byte[] from) { var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); return px; }
        public bool Ready(string cloth) => shader == null || sail.Is(cloth);

        public void Draw(LandView view)
        {
            var craft = view.Ownboat; if (shader == null || craft == null) return; int hue = craft.Hue, motif = craft.Motif, hull = craft.Hull; string name = craft.Name; sail.Want(craft.Sailcloth, (w, h) => Ownboat.Picture(hue, motif, w, h, false)); board.Want(craft.Board, (w, h) => Ownboat.Nameboard(name, hull, w, h));
            var berth = view.Boatberth; bool lies = berth != null && berth.Hull.N > 0; sail.Show(lies ? berth.Cloth : craft.Sailcloth); board.Show(craft.Board); craft.Dressed = sail.Hangs && board.Hangs; if (!craft.Dressed) return;
            if (large == null) { large = Made("Boat sail", Ownboat.Sail); small = Made("Boat small sail", Ownboat.Small); boards = Made("Boat boards", Ownboat.Boards); } float glow = Mathf.Lerp(.30f, .10f, (float)EveningView.Eve); sail.Mat.SetVector("_Color", new Vector4(1, glow, 0, 0)); board.Mat.SetVector("_Color", new Vector4(1, .04f, 0, 0));
            if (lies) Hang(berth.Hull, berth.Sail, (float)berth.Hoist, sail.Mat, board.Mat); if (view.Landfall != null) Hang(view.Landfall.Hull, view.Landfall.Sail, 1, sail.Mat, board.Mat); if (view.Cruise != null) Hang(view.Cruise.Hull, view.Cruise.Sail, 1, sail.Mat, board.Mat);
            // step U1257: the three boats of the regatta; the neighbours' sails are painted for the race
            if (view.Freesail != null) Hang(view.Freesail.Me.Hull, view.Freesail.Me.Sail, 1, sail.Mat, board.Mat); var race = view.Regatta; if (race == null || !race.On) return; Hang(race.Me.Hull, race.Me.Sail, 1, sail.Mat, board.Mat); for (int k = 0; k < 2; k++) { var c = race.All[k + 1].Craft; int rh = c.Hue, rm = c.Motif, rs = c.Hull; string rn = c.Name; sails[k].Want(c.Sailcloth, (w, h) => Ownboat.Picture(rh, rm, w, h, false)); plates[k].Want(c.Board, (w, h) => Ownboat.Nameboard(rn, rs, w, h)); sails[k].Show(c.Sailcloth); plates[k].Show(c.Board); if (!sails[k].Hangs || !plates[k].Hangs) continue; sails[k].Mat.SetVector("_Color", new Vector4(1, glow, 0, 0)); plates[k].Mat.SetVector("_Color", new Vector4(1, .04f, 0, 0)); Hang(race.All[k + 1].Hull, race.All[k + 1].Sail, 1, sails[k].Mat, plates[k].Mat); }
        }
        void Hang(ResidentScene.Part hull, ResidentScene.Part mast, float up, Material cloth, Material name)
        {
            if (hull.N == 0 || mast.N == 0) return; var m = ThreeM(hull.M[0]); const float LOW = (float)Ownboat.LOW; Draws.One(small, m, cloth, 0, null, 0, null, ShadowCastingMode.On, false); Draws.One(boards, m, name, 0, null, 0, null, ShadowCastingMode.Off, false);
            Draws.One(large, ThreeM(mast.M[0]) * Matrix4x4.Translate(new Vector3(0, LOW, 0)) * Matrix4x4.Scale(new Vector3(1, up, 1)) * Matrix4x4.Translate(new Vector3(0, -LOW, 0)), cloth, 0, null, 0, null, ShadowCastingMode.On, false);
        }
        internal static Matrix4x4 ThreeM(double[] s)
        {
            var m = Matrix4x4.identity; m.m00 = (float)s[0]; m.m10 = (float)s[1]; m.m20 = -(float)s[2]; m.m01 = (float)s[4]; m.m11 = (float)s[5]; m.m21 = -(float)s[6]; m.m02 = -(float)s[8]; m.m12 = -(float)s[9]; m.m22 = (float)s[10]; m.m03 = (float)s[12]; m.m13 = (float)s[13]; m.m23 = -(float)s[14]; return m;
        }
        static Mesh Made(string name, Action<List<double>, List<double>, List<double>, List<int>> by)
        {
            var p = new List<double>(); var n = new List<double>(); var w = new List<double>(); var t = new List<int>(); by(p, n, w, t); var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); for (int k = 0; k < p.Count / 3; k++) { pos.Add(new Vector3((float)p[k * 3], (float)p[k * 3 + 1], -(float)p[k * 3 + 2])); nor.Add(new Vector3((float)n[k * 3], (float)n[k * 3 + 1], -(float)n[k * 3 + 2])); uv.Add(new Vector2((float)w[k * 2], (float)w[k * 2 + 1])); }
            for (int k = 0; k < t.Count; k += 3) { int a = t[k + 1]; t[k + 1] = t[k + 2]; t[k + 2] = a; } var m = new Mesh { name = name }; m.SetVertices(pos); m.SetNormals(nor); m.SetUVs(0, uv); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        // a small picture of such a sail for a button
        public Texture Small(int hue, int motif)
        {
            int key = hue * 100 + motif; if (pictures.TryGetValue(key, out var t)) return t; t = new Texture2D(SMALL, TALL, TextureFormat.RGBA32, false) { name = "Sail " + key, wrapMode = TextureWrapMode.Clamp }; t.SetPixels32(Pixels(Ownboat.Picture(hue, motif, SMALL, TALL, true))); t.Apply(false, true); pictures[key] = t; return t;
        }
        public void Forget() { foreach (var t in pictures.Values) UnityEngine.Object.Destroy(t); pictures.Clear(); }
    }
}
