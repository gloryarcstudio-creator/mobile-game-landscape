// Draws the edge of a small wave on the sand (step U761: Core/Laps, Shaders/Lap) for HenView's sandpipers and sanderlings.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class LapView
    {
        static readonly int ColorId = Shader.PropertyToID("_Color"), FilmId = Shader.PropertyToID("_Film"), OwnId = Shader.PropertyToID("_Own");
        readonly Material mat; readonly Mesh mesh; readonly MaterialPropertyBlock props = new MaterialPropertyBlock(); readonly List<double> pos = new List<double>(), way = new List<double>(); readonly List<int> tri = new List<int>(); readonly List<Vector3> v = new List<Vector3>(); readonly List<Vector4> uv = new List<Vector4>(); int corners, was;

        public Vector4 Foam = new Vector4(1, 1, 1, .95f), Film = new Vector4(.55f, .84f, .86f, .32f); public float Own;      // colour and opacity of the lace and of the film behind it; how far it shines by itself (step U765)

        // null: not on this island, or without the shader
        public static LapView For(LandView view) { var shader = view.Land.ArtRevision >= 455 ? Shader.Find("TerraMir/Lap") : null; return shader == null ? null : new LapView(shader); }
        LapView(Shader shader) { mat = new Material(shader) { renderQueue = 3003 }; mesh = new Mesh { name = "Lap" }; mesh.MarkDynamic(); }

        public void Draw(IList<double[]> at, int n, Func<int, double> back, double wx, double wz, Func<double, double, double> ground, float alpha)
        {
            if (alpha >= .02f && Laps.Strip(at, n, back, wx, wz, ground, pos, way, tri)) Draw(pos, way, tri, alpha, 0);
        }

        public void Draw(List<double> pos, List<double> way, List<int> tri, float alpha, int kind)           // kind: another one when the triangles change
        {
            if (tri.Count == 0) return; v.Clear(); uv.Clear(); for (int k = 0; k < pos.Count / 3; k++) { v.Add(LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2])); uv.Add(new Vector4((float)way[k * 4], (float)way[k * 4 + 1], (float)way[k * 4 + 2], (float)way[k * 4 + 3])); }
            if (corners != v.Count || was != kind) { mesh.Clear(); corners = v.Count; was = kind; mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); } else { mesh.SetVertices(v); mesh.SetUVs(0, uv); } mesh.RecalculateBounds();
            props.Clear(); props.SetVector(ColorId, new Vector4(Foam.x, Foam.y, Foam.z, Foam.w * alpha)); props.SetVector(FilmId, new Vector4(Film.x, Film.y, Film.z, Film.w * alpha)); props.SetFloat(OwnId, Own); Graphics.DrawMesh(mesh, Matrix4x4.identity, mat, 0, null, 0, props, ShadowCastingMode.Off, false);
        }
    }
}
