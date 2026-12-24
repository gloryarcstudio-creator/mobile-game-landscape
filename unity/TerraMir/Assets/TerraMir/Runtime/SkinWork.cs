using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    // Step U747: the skins of the animals (Core/Skins) take about a millisecond each and there are hundreds, so they are made beside the game: an animal is there at once, put together
    // of its parts, and gets its skin a moment later, while the camera still comes down to the island.
    public static class SkinWork
    {
        public static bool Beside = true;              // false: at once (pictures of the stand, tests)
        const int A_FRAME = 6;                         // so many get theirs in one frame

        sealed class Work { public Mesh M; public float[] C; public double Share, Skin; public List<float> Out; public List<int> Tri; public Exception Fault; public readonly List<(Vector3[], Vector3[], Color[], int[])> More = new List<(Vector3[], Vector3[], Color[], int[])>(); }
        static readonly Queue<Work> todo = new Queue<Work>(), done = new Queue<Work>(); static readonly Dictionary<Mesh, Work> open = new Dictionary<Mesh, Work>(); static bool busy;
        public static int Left { get { lock (todo) return open.Count; } }

        // c: the model corner after corner, as Curves.Shape takes it
        public static void Add(Mesh m, float[] c, double share, double skin)
        {
            var w = new Work { M = m, C = c, Share = share, Skin = skin }; lock (todo) { open[m] = w; todo.Enqueue(w); if (busy) return; busy = true; } Task.Run(Run);
        }
        // fins or wings that were joined to the model m
        public static void Also(Mesh m, Mesh part) { lock (todo) if (open.TryGetValue(m, out var w)) w.More.Add((part.vertices, part.normals, part.colors, part.triangles)); }

        static void Run()
        {
            while (true)
            {
                Work w; lock (todo) { if (todo.Count == 0) { busy = false; return; } w = todo.Dequeue(); }
                try { var into = new List<float>(); var tri = new List<int>(); if (Curves.Shape(new List<float>(w.C), 9, w.Share, -1, into, tri, -1, w.Skin)) { w.Out = into; w.Tri = tri; } } catch (Exception e) { w.Fault = e; w.Out = null; }
                w.C = null; lock (todo) done.Enqueue(w);
            }
        }

        // every frame
        public static void Take()
        {
            for (int n = 0; n < A_FRAME;)
            {
                Work w; lock (todo) { if (done.Count == 0) return; w = done.Dequeue(); if (open.TryGetValue(w.M, out var last) && last == w) open.Remove(w.M); }
                if (w.Fault != null) Debug.LogError("skin: " + w.Fault); if (w.Out == null || w.M == null) continue; n++;
                int k = w.Out.Count / 9, all = k; foreach (var (p, _, _, _) in w.More) all += p.Length; var v = new Vector3[all]; var nr = new Vector3[all]; var col = new Color[all]; Fill(w.Out, k, v, nr, col); var tri = w.Tri;
                foreach (var (p, q, c, t) in w.More) { p.CopyTo(v, k); q.CopyTo(nr, k); c.CopyTo(col, k); foreach (int i in t) tri.Add(k + i); k += p.Length; }
                w.M.Clear(); if (all > 65535) w.M.indexFormat = IndexFormat.UInt32; w.M.vertices = v; w.M.normals = nr; w.M.colors = col; w.M.SetTriangles(tri, 0); w.M.RecalculateBounds(); Gaits.Mark(w.M);
            }
        }

        internal static void Fill(List<float> c, int n, Vector3[] v, Vector3[] nr, Color[] col)
        {
            for (int k = 0, a = 0; k < n; k++, a += 9) { v[k] = new Vector3(c[a], c[a + 1], c[a + 2]); nr[k] = new Vector3(c[a + 3], c[a + 4], c[a + 5]); col[k] = new Color(c[a + 6], c[a + 7], c[a + 8], 1); }
        }
    }
}
