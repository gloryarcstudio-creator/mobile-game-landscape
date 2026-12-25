// Step U868: a model in fewer bytes. The engine keeps every number it is given as a float: a corner with a colour takes 40 bytes, with boards or legs 56 to 64, once for the chip and once more for whoever
// reads the model again. Here the corners are laid out anew: the place stays as it is, the normal takes 4 bytes instead of 12, the colour 8 instead of 16, the rest what it needs (Core/Tight). A model that is
// written again (its skin came later) is as large as before and goes through here once more. A few in each frame, so that no frame waits for it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public static class Slim
    {
        const int A_FRAME = 40000; const MeshUpdateFlags QUIET = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
        static readonly Queue<Mesh> waiting = new Queue<Mesh>(); static List<Vector3> pos, nor; static List<Color> col; static List<Vector4> first, second; static uint[] data; static readonly List<VertexAttributeDescriptor> plan = new List<VertexAttributeDescriptor>();
        public static bool Works = true; public static int Done { get; private set; }

        public static void Later(Mesh m) { if (Works && m != null) waiting.Enqueue(m); }
        public static void Step()
        {
            for (int left = A_FRAME; left > 0 && waiting.Count > 0;) { var m = waiting.Dequeue(); if (m == null) continue; if (Down(m)) left -= m.vertexCount; else left -= 50; }
            if (waiting.Count == 0 && data != null) { pos = nor = null; col = null; first = second = null; data = null; }      // the bench is cleared
        }

        // false: there was nothing to win, or it holds what this does not know
        public static bool Down(Mesh m)
        {
            if (!Works || m == null || !m.isReadable) return false; int n = m.vertexCount; if (n == 0) return false;
            bool hasN = m.HasVertexAttribute(VertexAttribute.Normal), hasC = m.HasVertexAttribute(VertexAttribute.Color), has0 = m.HasVertexAttribute(VertexAttribute.TexCoord0), has1 = m.HasVertexAttribute(VertexAttribute.TexCoord1);
            if (!(hasN && Wide(m, VertexAttribute.Normal)) && !(hasC && Wide(m, VertexAttribute.Color)) || !Wide(m, VertexAttribute.Position)) return false; if (m.vertexAttributeCount != 1 + (hasN ? 1 : 0) + (hasC ? 1 : 0) + (has0 ? 1 : 0) + (has1 ? 1 : 0)) return false;
            if (data == null) { pos = new List<Vector3>(); nor = new List<Vector3>(); col = new List<Color>(); first = new List<Vector4>(); second = new List<Vector4>(); data = new uint[0]; }
            m.GetVertices(pos); plan.Clear(); plan.Add(new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3)); int size = 3, atN = 0, atC = 0, at0 = 0, at1 = 0; bool bytes = false;
            if (hasN) { m.GetNormals(nor); atN = size; size++; plan.Add(new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4)); }
            if (hasC) { bytes = !Wide(m, VertexAttribute.Color); m.GetColors(col); atC = size; size += bytes ? 1 : 2; plan.Add(new VertexAttributeDescriptor(VertexAttribute.Color, bytes ? VertexAttributeFormat.UNorm8 : VertexAttributeFormat.Float16, 4)); }
            int d0 = 0, d1 = 0; VertexAttributeFormat f0 = default, f1 = default; if (has0) { m.GetUVs(0, first); at0 = size; size += Need(m, VertexAttribute.TexCoord0, first, out d0, out f0); } if (has1) { m.GetUVs(1, second); at1 = size; size += Need(m, VertexAttribute.TexCoord1, second, out d1, out f1); }
            if (data.Length < n * size) data = new uint[n * size * 5 / 4]; var to = data;
            for (int k = 0, a = 0; k < n; k++, a += size)
            {
                var p = pos[k]; to[a] = Bits(p.x); to[a + 1] = Bits(p.y); to[a + 2] = Bits(p.z); if (hasN) { var d = nor[k]; to[a + atN] = Tight.Way(d.x, d.y, d.z); }
                if (hasC) { var c = col[k]; if (bytes) { Color32 q = c; to[a + atC] = (uint)(q.r | q.g << 8 | q.b << 16 | q.a << 24); } else { to[a + atC] = Tight.Pair(Tight.Half(c.r), Tight.Half(c.g)); to[a + atC + 1] = Tight.Pair(Tight.Half(c.b), Tight.Half(c.a)); } }
                if (has0) Put(to, a + at0, first[k], d0, f0); if (has1) Put(to, a + at1, second[k], d1, f1);
            }
            var bounds = m.bounds; long was = m.GetIndexCount(0); m.SetVertexBufferParams(n, plan.ToArray()); m.SetVertexBufferData(to, 0, 0, n * size, 0, QUIET); m.bounds = bounds; Done++;
            if (m.GetIndexCount(0) != was) Debug.LogError("Slim: " + m.name + " has lost its triangles"); return true;
        }

        static bool Wide(Mesh m, VertexAttribute a) => m.GetVertexAttributeFormat(a) == VertexAttributeFormat.Float32;
        static uint Bits(float x) => (uint)System.BitConverter.SingleToInt32Bits(x);

        // what a pair or a four of numbers needs: a place in a picture two times 16 bits; small numbers (the marks of the legs) 16 bits each; anything else as it was. In words of 32 bits
        static int Need(Mesh m, VertexAttribute a, List<Vector4> of, out int wide, out VertexAttributeFormat format)
        {
            wide = m.GetVertexAttributeDimension(a); float least = 0, most = 0; foreach (var q in of) { least = Mathf.Min(least, Mathf.Min(Mathf.Min(q.x, q.y), Mathf.Min(q.z, q.w))); most = Mathf.Max(most, Mathf.Max(Mathf.Max(q.x, q.y), Mathf.Max(q.z, q.w))); }
            format = wide == 2 && least >= 0 && most <= 1 ? VertexAttributeFormat.UNorm16 : wide == 4 && least >= -2 && most <= 2 ? VertexAttributeFormat.Float16 : VertexAttributeFormat.Float32; plan.Add(new VertexAttributeDescriptor(a, format, wide)); return format == VertexAttributeFormat.Float32 ? wide : wide / 2;
        }
        static void Put(uint[] to, int at, Vector4 q, int wide, VertexAttributeFormat format)
        {
            if (format == VertexAttributeFormat.UNorm16) { to[at] = Tight.Pair(Tight.Share(q.x), Tight.Share(q.y)); return; } if (format == VertexAttributeFormat.Float16) { to[at] = Tight.Pair(Tight.Half(q.x), Tight.Half(q.y)); to[at + 1] = Tight.Pair(Tight.Half(q.z), Tight.Half(q.w)); return; }
            to[at] = Bits(q.x); if (wide > 1) to[at + 1] = Bits(q.y); if (wide > 2) to[at + 2] = Bits(q.z); if (wide > 3) to[at + 3] = Bits(q.w);
        }
    }
}
