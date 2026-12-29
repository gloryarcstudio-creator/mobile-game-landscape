// Step U1082: a model on the bench: the numbers of an engine's mesh without the engine, under the same names, so that the boards, leaves and round edges of a building (SiteView), a decoration (DecorView) or a
// piece of the harbour (BuildingView) can be made beside the game (Hands). Only the first step, Of, and the last, Into, belong to the main thread. The lists it gives are its own, not copies as the engine's are.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed partial class Sheet
    {
        public string name = "";
        public Vector3[] vertices = Array.Empty<Vector3>(), normals = Array.Empty<Vector3>(); public Color[] colors = Array.Empty<Color>(); public Vector2[] uv = Array.Empty<Vector2>(); public int[] triangles = Array.Empty<int>();
        Vector4[] on = Array.Empty<Vector4>(), snow;      // on: what lies on it (Core/Cladding); snow: its place in the picture and how much snow lies there (Core/Snowcaps), in the place of uv
        public int vertexCount => vertices.Length;

        public static Sheet Of(Mesh m)
        {
            var on = new List<Vector4>(); m.GetUVs(1, on); return new Sheet { name = m.name, vertices = m.vertices, normals = m.normals, colors = m.colors, uv = m.uv, triangles = m.triangles, on = on.ToArray() };
        }
        internal static Sheet Of(Draft d) => new Sheet { name = d.Name, vertices = d.V, normals = d.N, colors = d.C, triangles = d.T };

        public void Clear() { vertices = normals = Array.Empty<Vector3>(); colors = Array.Empty<Color>(); uv = Array.Empty<Vector2>(); triangles = Array.Empty<int>(); on = Array.Empty<Vector4>(); snow = null; }
        public void SetVertices(List<Vector3> l) => vertices = l.ToArray(); public void SetNormals(List<Vector3> l) => normals = l.ToArray(); public void SetColors(List<Color> l) => colors = l.ToArray(); public void SetTriangles(List<int> l) => triangles = l.ToArray();
        public void SetUVs(List<Vector2> l) => uv = l.ToArray(); public void SetOn(List<Vector4> l) => on = l.ToArray(); public void GetOn(List<Vector4> l) { l.Clear(); l.AddRange(on); } public void SetSnow(List<Vector4> l) => snow = l.ToArray();

        public Mesh Build() { var m = new Mesh { name = name }; Into(m); return m; }
        public void Into(Mesh m)
        {
            m.Clear(); m.indexFormat = vertices.Length > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16; m.vertices = vertices; if (normals.Length > 0) m.normals = normals; if (colors.Length > 0) m.colors = colors;
            if (snow != null) m.SetUVs(0, new List<Vector4>(snow)); else if (uv.Length > 0) m.uv = uv; if (on.Length > 0) m.SetUVs(1, new List<Vector4>(on)); m.triangles = triangles; m.RecalculateBounds(); Draws.Wear(m, Green); Draws.Lay(m, Lawn);
        }
    }
}
