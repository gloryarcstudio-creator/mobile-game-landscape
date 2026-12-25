using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    // Step U863: a model as numbers alone. Any thread can make it; only the last step, the engine's own mesh, belongs to the main one.
    public sealed class Draft
    {
        public string Name; public Vector3[] V, N; public Color[] C; public int[] T;
        public float[] Loose; public double Share, Skin;                       // put together of its parts, when its skin is made beside the game (SkinWork)
        List<(Vector3[], Vector3[], Color[], int[])> more; Gait gait;

        // with wings, fins or a tail joined to it
        public Draft With(Draft w, string type)
        {
            if (Loose != null) (more ??= new List<(Vector3[], Vector3[], Color[], int[])>()).Add((w.V, w.N, w.C, w.T));
            int n = V.Length, t = T.Length; V = Both(V, w.V); N = Both(N, w.N); C = Both(C, w.C); T = Both(T, w.T); for (int k = t; k < T.Length; k++) T[k] += n; Name = "Building " + type; return this;
        }
        static X[] Both<X>(X[] a, X[] b) { var all = new X[a.Length + b.Length]; a.CopyTo(all, 0); b.CopyTo(all, a.Length); return all; }

        // step U800: the legs it walks on
        public void Learn(BuildingMesh b)
        {
            if (gait != null) return; var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            gait = Gait.Of(b.Type, p);
        }

        public Mesh Build()
        {
            var m = new Mesh { name = Name }; if (V.Length > 65535) m.indexFormat = IndexFormat.UInt32; m.vertices = V; m.normals = N; m.colors = C; m.triangles = T; m.RecalculateBounds();
            if (Loose != null) { SkinWork.Add(m, Loose, Share, Skin); if (more != null) foreach (var part in more) SkinWork.Also(m, part); }
            if (gait != null) Gaits.Learn(m, gait); if (Loose == null) Slim.Later(m); return m;
        }
    }
}
