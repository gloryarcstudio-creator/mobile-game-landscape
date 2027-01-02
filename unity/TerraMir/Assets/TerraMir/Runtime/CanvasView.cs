// Step U1029: the pictures on the easels (Core/Canvases, Shaders/Canvas). A picture is painted beside the game when an easel first wants it, one texture for each subject; how far a painter is goes with each easel.
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class CanvasView
    {
        const int MOST = 24;
        sealed class Sort { public Task<byte[]> Work; public Material Mat; public MaterialPropertyBlock Props; public readonly Matrix4x4[] At = new Matrix4x4[MOST]; public readonly Vector4[] Done = new Vector4[MOST]; public int N, Wide = Canvases.ACROSS, High = Canvases.HIGH; }
        static readonly int DoneId = Shader.PropertyToID("_Color"); readonly Sort[] all = new Sort[Canvases.NAME.Length]; readonly Shader shader = Shader.Find("TerraMir/Canvas"); Mesh mesh;
        public bool On => shader != null;

        public void Begin() { foreach (var s in all) if (s != null) s.N = 0; foreach (var s in mine.Values) s.N = 0; }

        // step U1283: a picture of the player's
        readonly Dictionary<int, Sort> mine = new Dictionary<int, Sort>(); bool told;
        public void Own(LandView view, Matrix4x4 at, Artbook.Picture p)
        {
            if (!told) { told = true; view.ArtNew += q => { if (mine.TryGetValue(q.Id, out var old)) { if (old.Mat != null) { Object.Destroy(old.Mat.mainTexture); Object.Destroy(old.Mat); } mine.Remove(q.Id); } }; }
            if (!mine.TryGetValue(p.Id, out var s)) { mine[p.Id] = s = new Sort(); int sheet = p.Sheet; string deeds = p.Deeds; byte[] Made() { var w = Watercolour.Of(sheet, 320, deeds); return Artware.Canvas(w.Px); } s.Wide = 320; s.High = 263; s.Work = Distant.Beside ? Task.Run(Made) : Task.FromResult(Made()); } if (s.N == MOST) return; s.At[s.N] = at; s.Done[s.N++] = new Vector4(1, 0, 0, 0);
        }
        // done: 0..1; `at` is StudioView.CanvasAt
        public void Add(Matrix4x4 at, int which, double done)
        {
            var s = all[which]; if (s == null) { all[which] = s = new Sort(); s.Work = Distant.Beside ? Task.Run(() => Canvases.Picture(which)) : Task.FromResult(Canvases.Picture(which)); } if (s.N == MOST) return;
            s.At[s.N] = at; s.Done[s.N++] = new Vector4((float)(done * Canvases.WHOLE), 0, 0, 0);
        }
        public void Draw()
        {
            foreach (var s in System.Linq.Enumerable.Concat(all, mine.Values))
            {
                if (s == null || s.N == 0 || s.Mat == null && !Ready(s)) continue; for (int k = s.N; k < MOST; k++) s.Done[k] = Vector4.zero; s.Props.Clear(); s.Props.SetVectorArray(DoneId, s.Done); Draws.Instanced(mesh, 0, s.Mat, s.At, s.N, s.Props, ShadowCastingMode.Off, true);
            }
        }

        bool Ready(Sort s)
        {
            if (s.Work == null || !s.Work.IsCompleted) return false; if (s.Work.Status != TaskStatus.RanToCompletion) { Debug.LogError("TerraMir: a picture for the easel was not painted: " + s.Work.Exception?.InnerException?.Message); s.Work = null; return false; } var from = s.Work.Result; s.Work = null; mesh ??= Face();
            var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]); var t = new Texture2D(s.Wide, s.High, TextureFormat.RGBA32, true, true) { name = "Canvas", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; t.SetPixels32(px); t.Apply(true, true);
            s.Mat = new Material(shader) { enableInstancing = true, mainTexture = t }; s.Props = new MaterialPropertyBlock(); return true;
        }

        // the painted part of the canvas in the space of StudioView.CanvasAt: its lower edge at 0, looking to -z
        static Mesh Face()
        {
            const float W = .172f, LOW = -.005f, TOP = .281f; var m = new Mesh { name = "canvas picture" }; m.SetVertices(new List<Vector3> { new Vector3(-W, LOW, 0), new Vector3(W, LOW, 0), new Vector3(W, TOP, 0), new Vector3(-W, TOP, 0) }); var n = new Vector3(0, 0, -1); m.SetNormals(new List<Vector3> { n, n, n, n });
            m.SetUVs(0, new List<Vector2> { new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1) }); m.SetTriangles(new List<int> { 0, 2, 1, 0, 3, 2 }, 0); m.RecalculateBounds(); return m;
        }
    }
}
