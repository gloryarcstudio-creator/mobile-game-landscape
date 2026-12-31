// Step U1229: the map on the board of the travellers beside the explorers' tent (Core/Wayboard) is that of the sheet «Острова», painted from the land as it is now (Core/ChartArt) beside the game when somebody is near enough
// to see it, and painted anew when a land has been found or, at most once in a minute, when something has been built. What nobody has seen lies under clouds there, too.
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class TentView
    {
        const int EACH = 2, WIDE = Wayboard.ACROSS * ArchipelagoMap.S / EACH, HIGH = Wayboard.DOWN * ArchipelagoMap.S / EACH; const float NEAR = 13;
        readonly Shader shader = Shader.Find("TerraMir/Canvas"); Task<Color32[]> work; Texture2D picture; Material mat; Mesh mesh; string mask, coming; int built = -1; float at = -999;

        public void Draw(LandView view, Camplife camp)
        {
            var b = camp.Stand; if (b == null || shader == null || view.Land.W != Wayboard.ACROSS || view.Land.H != Wayboard.DOWN || Camera.main == null) return; var o = Evening.Origin(view.Land, b.I, b.J); var foot = LandView.ToWorld(o[0], o[1], o[2]); if ((Camera.main.transform.position - foot).sqrMagnitude > 48 * 48 || TerraMath.JsHypot(camp.CamX() - o[0], camp.CamZ() - o[2]) > NEAR) return;
            if (work != null && work.IsCompleted) { if (work.Status == TaskStatus.RanToCompletion) Lay(work.Result); else Debug.LogError("TerraMir: the travellers' map was not painted: " + work.Exception?.InnerException?.Message); work = null; }
            string now = view.Lands.VisibilityMask().ToString(); if (work == null && (now != coming || view.Sites.Version != built && Time.unscaledTime > at + 60)) { coming = now; built = view.Sites.Version; at = Time.unscaledTime; var art = new ChartArt().Take(view.Land, view.Lands); work = Distant.Beside ? Task.Run(() => Printed(art.Paint())) : Task.FromResult(Printed(art.Paint())); }
            if (picture != null) Draws.One(mesh, Matrix4x4.Translate(foot), mat, 0, null, 0, null, ShadowCastingMode.Off, true);
        }

        // half as large, and in the root of the linear colour, as Shaders/Canvas wants it
        static Color32[] Printed(byte[] from)
        {
            var light = new float[256]; for (int k = 0; k < 256; k++) { float c = k / 255f; light[k] = c <= .04045f ? c / 12.92f : Mathf.Pow((c + .055f) / 1.055f, 2.4f); } var px = new Color32[WIDE * HIGH]; int row = WIDE * EACH;
            for (int y = 0; y < HIGH; y++) for (int x = 0; x < WIDE; x++) { float r = 0, g = 0, b = 0; for (int e = 0; e < EACH; e++) for (int f = 0; f < EACH; f++) { int k = ((y * EACH + e) * row + x * EACH + f) * 4; r += light[from[k]]; g += light[from[k + 1]]; b += light[from[k + 2]]; } const float n = EACH * EACH; px[y * WIDE + x] = new Color32((byte)(Mathf.Sqrt(r / n) * 255 + .5f), (byte)(Mathf.Sqrt(g / n) * 255 + .5f), (byte)(Mathf.Sqrt(b / n) * 255 + .5f), 0); }
            return px;
        }
        void Lay(Color32[] px)
        {
            if (picture == null) { picture = new Texture2D(WIDE, HIGH, TextureFormat.RGBA32, true, true) { name = "Travellers' map", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; mat = new Material(shader) { mainTexture = picture }; mat.SetVector("_Color", new Vector4(1, 0, 0, 0)); mesh = Face(); }
            picture.SetPixels32(px); picture.Apply(true, false);
        }
        static Mesh Face()
        {
            const float X = (float)Wayboard.U, H = (float)Wayboard.HALF, LOW = (float)Wayboard.LOW, TOP = (float)Wayboard.HIGH, Z = -(float)(Wayboard.W + Wayboard.FACE + .0007); var n = new Vector3(0, 0, -1); var m = new Mesh { name = "travellers' map" };
            m.SetVertices(new System.Collections.Generic.List<Vector3> { new Vector3(X - H, LOW, Z), new Vector3(X + H, LOW, Z), new Vector3(X + H, TOP, Z), new Vector3(X - H, TOP, Z) }); m.SetNormals(new System.Collections.Generic.List<Vector3> { n, n, n, n }); m.SetUVs(0, new System.Collections.Generic.List<Vector2> { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) }); m.SetTriangles(new System.Collections.Generic.List<int> { 0, 2, 1, 0, 3, 2 }, 0); m.RecalculateBounds(); return m;
        }
    }
}
