// Step U796 (Core/Coarse): draws what is small in the picture with fewer triangles. The copies are made beside the game when a model is first small, a few in each frame.
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using TerraMir.Core;

namespace TerraMir
{
    public static class Distant
    {
        public static TimeSpan Spent; public static int Made;      // how long the copies took, for the stand
        public static bool Works = true, Beside = true;      // Beside false: at once (pictures of the stand)
        const int A_FRAME = 2, LIMB = 120, CORNERS = 4000;      // LIMB: step U861, an arm or a hand is light, but a hundred residents have two hundred of each
        public sealed class Copies
        {
            internal Mesh M; internal int Corners, Whole; internal bool Never, Asked, Ready; internal readonly Mesh[] Level = new Mesh[Coarse.CELLS.Length]; internal readonly int[] Many = new int[Coarse.CELLS.Length];
            // which copy there is for one that needs no finer than k: -1, the model itself
            public int Real(int k) { if (!Ready) return -1; while (k >= 0 && Level[k] == null) k--; return k; }
            public Mesh At(int k) => k < 0 ? M : Level[k];
            public int Triangles(int k) => k < 0 ? Whole : Many[k];
        }
        sealed class Work { public Copies Of; public int Corners; public Vector3[] V, N; public Color[] C; public List<Vector4> U0 = new List<Vector4>(), U1 = new List<Vector4>(); public int[][] Tri; public float Long; public Coarse.Copy[] Made; public Exception Fault; }
        static readonly Dictionary<Mesh, Copies> known = new Dictionary<Mesh, Copies>(); static readonly Queue<Work> done = new Queue<Work>(); static readonly object gate = new object(); static int frame = -1, begun; static Task last;
        static readonly string[] NOT = { "Meadow ", "Land ", "Sea ", "Lap", "Drop", "Decoration picture", "Field ", "Trodden ", "Mist ", "Sprigs of " };

        public static void Forget() { foreach (var c in known.Values) Drop(c); known.Clear(); lock (gate) done.Clear(); }
        public static void Forget(Mesh m) { if (known.TryGetValue(m, out var c)) { Drop(c); known.Remove(m); } }      // step U856: it is about to be destroyed
        public static void Sweep() { foreach (var kv in known) if (kv.Key == null) Drop(kv.Value); Draws.Sweep(known); }      // step U864
        static void Drop(Copies c) { for (int k = 0; k < c.Level.Length; k++) if (c.Level[k] != null) { UnityEngine.Object.Destroy(c.Level[k]); c.Level[k] = null; } }

        // the copies of a mesh, or null: it has none (yet); wanted: one of its places is small enough for the copy k
        public static Copies Find(Mesh mesh, int k)
        {
            if (!Works || mesh == null) return null; if (!known.TryGetValue(mesh, out var c)) { known[mesh] = c = new Copies { M = mesh, Corners = mesh.vertexCount }; c.Never = !Fit(c); Slim.Later(mesh); } if (c.Never || k < 0) return null;
            if (c.Corners != mesh.vertexCount) { Drop(c); c.Corners = mesh.vertexCount; c.Asked = c.Ready = false; Slim.Later(mesh); if (!Fit(c)) { c.Never = true; return null; } }     // it was made anew (its skin came later)
            if (Time.frameCount != frame) { frame = Time.frameCount; begun = 0; Take(); }
            if (!c.Asked) { if (Beside && begun >= A_FRAME) return null; begun++; Ask(c); if (!Beside) Take(); } return c.Ready ? c : null;
        }
        // the mesh to draw for one that is so many points long in the picture
        public static Mesh Of(Mesh mesh, float points) { int k = Coarse.Level(points); var c = Find(mesh, k); return c == null ? mesh : c.At(c.Real(k)); }
        static bool Fit(Copies c)
        {
            var m = c.M; if (!m.isReadable) return false; foreach (string n in NOT) if (m.name.StartsWith(n, StringComparison.Ordinal)) return false; long all = 0; for (int s = 0; s < m.subMeshCount; s++) { if (m.GetTopology(s) != MeshTopology.Triangles) return false; all += m.GetIndexCount(s) / 3; } c.Whole = (int)all; return all >= (m.name.StartsWith("Flora figure_", StringComparison.Ordinal) ? LIMB : Coarse.WORTH);
        }

        static void Ask(Copies c)
        {
            var m = c.M; c.Asked = true; var w = new Work { Of = c, Corners = c.Corners, V = m.vertices, N = m.normals, C = m.colors, Tri = new int[m.subMeshCount][], Long = m.bounds.size.magnitude }; m.GetUVs(0, w.U0); m.GetUVs(1, w.U1); for (int s = 0; s < w.Tri.Length; s++) w.Tri[s] = m.GetTriangles(s);
            if (!Beside) Make(w); else { last = last == null || last.IsCompleted ? Task.Run(() => Make(w)) : last.ContinueWith(_ => Make(w)); }
        }
        static void Make(Work w)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                int n = w.V.Length; var p = new float[n * 3]; for (int k = 0; k < n; k++) { p[k * 3] = w.V[k].x; p[k * 3 + 1] = w.V[k].y; p[k * 3 + 2] = w.V[k].z; }
                float[] d = null, c = null; int[] stuff = null; if (w.N.Length == n) { d = new float[n * 3]; for (int k = 0; k < n; k++) { d[k * 3] = w.N[k].x; d[k * 3 + 1] = w.N[k].y; d[k * 3 + 2] = w.N[k].z; } }
                if (w.C.Length == n) { c = new float[n * 4]; for (int k = 0; k < n; k++) { c[k * 4] = w.C[k].r; c[k * 4 + 1] = w.C[k].g; c[k * 4 + 2] = w.C[k].b; c[k * 4 + 3] = w.C[k].a; } }
                if (w.U0.Count == n || w.U1.Count == n) { stuff = new int[n]; for (int k = 0; k < n; k++) { var u = w.U0.Count == n ? w.U0[k] : Vector4.zero; stuff[k] = Coarse.Mark(w.U1.Count == n ? Mathf.RoundToInt(w.U1[k].z) : 0, u.x, u.y); } }
                float[] dots = null; if (w.U1.Count == n && w.U1.Count > 0) for (int k = 0; k < n; k++) if (w.U1[k].z > 8.5f && w.U1[k].z < 11 && (k > 0 && w.V[k] == w.V[k - 1] || k + 1 < n && w.V[k] == w.V[k + 1])) (dots ??= new float[n])[k] = w.U1[k].z % 1;      // step U1090: Foliage.shader
                int was = 0; foreach (var t in w.Tri) was += t.Length / 3; w.Made = new Coarse.Copy[Coarse.CELLS.Length];
                for (int k = 0; k < w.Made.Length; k++) { var o = Coarse.Make(p, d, c, stuff, w.Tri, w.Long / Coarse.CELLS[k], dots); if (o.Triangles == 0 || o.Triangles > was * Coarse.GAIN) continue; w.Made[k] = o; was = o.Triangles; }
            }
            catch (Exception e) { w.Fault = e; }
            lock (gate) { done.Enqueue(w); Spent += clock.Elapsed; Made++; }
        }
        static void Take()
        {
            // step U938: so many corners of finished copies go to the engine in one frame; six large models at once were a hitch, and nobody sees that a copy comes a frame later
            for (int left = CORNERS, n = 0; n < 6 && left > 0; n++)
            {
                Work w; lock (gate) { if (done.Count == 0) return; w = done.Dequeue(); } var c = w.Of; if (w.Fault != null) { Debug.LogError("coarse: " + w.Fault); c.Never = true; continue; } if (c.M == null || c.Corners != w.Corners) continue; Drop(c);
                for (int k = 0; k < w.Made.Length; k++) if (w.Made[k] != null) { c.Level[k] = Built(w, w.Made[k], c.M); c.Many[k] = w.Made[k].Triangles; left -= w.Made[k].From.Count; } c.Ready = true;
            }
        }
        static Vector4 Larger(Vector4 u, float more) { float whole = Mathf.Floor(u.z); u.z = whole + Mathf.Min(.45f, (u.z - whole) * more); return u; }
        static Mesh Built(Work w, Coarse.Copy o, Mesh of)
        {
            int n = o.From.Count; var m = new Mesh { name = of.name }; var v = new Vector3[n]; for (int k = 0; k < n; k++) v[k] = new Vector3(o.Pos[k * 3], o.Pos[k * 3 + 1], o.Pos[k * 3 + 2]); if (n > 65535) m.indexFormat = IndexFormat.UInt32; m.vertices = v; int all = w.V.Length;
            if (w.N.Length == all) { var d = new Vector3[n]; for (int k = 0; k < n; k++) d[k] = new Vector3(o.Nor[k * 3], o.Nor[k * 3 + 1], o.Nor[k * 3 + 2]); m.normals = d; }
            if (w.C.Length == all) { var c = new Color[n]; for (int k = 0; k < n; k++) c[k] = new Color(o.Col[k * 4], o.Col[k * 4 + 1], o.Col[k * 4 + 2], o.Col[k * 4 + 3]); m.colors = c; }
            for (int s = 0; s < 2; s++) { var u = s == 0 ? w.U0 : w.U1; if (u.Count != all) continue; var l = new List<Vector4>(n); for (int k = 0; k < n; k++) l.Add(s == 1 && o.Grown.TryGetValue(k, out float more) ? Larger(u[o.From[k]], more) : u[o.From[k]]); m.SetUVs(s, l); }
            m.subMeshCount = o.Tri.Count; for (int s = 0; s < o.Tri.Count; s++) m.SetTriangles(o.Tri[s], s); m.bounds = of.bounds; Slim.Down(m); m.UploadMeshData(true); return m;
        }
    }
}
