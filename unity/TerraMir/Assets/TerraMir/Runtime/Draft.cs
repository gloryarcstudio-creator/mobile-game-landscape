using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    // Step U863: a model as numbers alone. Any thread can make it; only the last step, the engine's own mesh, belongs to the main one.
    public sealed class Draft
    {
        public string Name; public Vector3[] V, N; public Color[] C; public int[] T; public Vector4[] Wood;      // step U1146: where a corner lies on the picture of the boards, and how strong its fibres are; null: no wood in it
        Gait gait; internal Sheet Green;      // step U1118: the twigs and the wood of a tree (Core/Greenery), drawn along with it

        // with wings, fins or a tail joined to it
        public Draft With(Draft w, string type)
        {
            int n = V.Length, t = T.Length; if (Wood != null || w.Wood != null) Wood = Both(Wood ?? new Vector4[n], w.Wood ?? new Vector4[w.V.Length]); V = Both(V, w.V); N = Both(N, w.N); C = Both(C, w.C); T = Both(T, w.T); for (int k = t; k < T.Length; k++) T[k] += n; Name = "Building " + type; Green ??= w.Green; return this;
        }
        static X[] Both<X>(X[] a, X[] b) { var all = new X[a.Length + b.Length]; a.CopyTo(all, 0); b.CopyTo(all, a.Length); return all; }

        // step U800: the legs it walks on
        public void Learn(BuildingMesh b)
        {
            if (gait != null) return; var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; }
            gait = Gait.Of(b.Type, p);
        }

        public Mesh Build() { var m = new Mesh { name = Name }; Into(m); return m; }
        public void Into(Mesh m)
        {
            if (V.Length > 65535) m.indexFormat = IndexFormat.UInt32; m.vertices = V; m.normals = N; m.colors = C; if (Wood != null) m.SetUVs(0, new List<Vector4>(Wood)); m.triangles = T; m.RecalculateBounds(); if (Green != null) { Draws.Wear(m, Green); if (Draws.Green(m) is Mesh g) { var b = m.bounds; b.Encapsulate(g.bounds); m.bounds = b; } } if (gait != null) Gaits.Learn(m, gait); Slim.Later(m);
        }
    }
}
