// Step U891: draws the mountain brook of the Far land with its bed (Core/BrookBed): the water, one strip with Shaders/Stream, and the stones and grass along it, one model. HenView asks for it from ArtRevision 455 in place
// of the page's ribbon, its white balls of froth and the round lid of the spring.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class BrookView
    {
        const float ROUND = 1000;                               // the seconds of the flow begin again: noise far from its beginning grows coarse
        readonly Material stream; Mesh water, banks; int made = -1, lanes = -1; long known; List<double[]> way;
        public Springhead Spring { get; private set; }          // step U1104: the works at its source
        public BrookView(Shader shader) { stream = new Material(shader) { renderQueue = 3002 }; }

        public void Draw(LandView view, Material mat)
        {
            var br = view.Brook; if (made != br.MeshV || !ReferenceEquals(way, br.Way) || lanes != view.Land.LaneVersion) { made = br.MeshV; way = br.Way; lanes = view.Land.LaneVersion; Make(view.Land); } if (water.vertexCount == 0) return;
            stream.SetFloat("_Flow", Mathf.Repeat(Time.time, ROUND)); Draws.One(banks, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.On, true); Draws.One(water, Matrix4x4.identity, stream, 0, null, 0, null, ShadowCastingMode.Off, false);
        }

        static Mesh Fresh(ref Mesh mesh, string name) { if (mesh == null) { mesh = new Mesh { name = name }; mesh.MarkDynamic(); } mesh.Clear(); return mesh; }

        void Make(LandShape land)
        {
            bool In(double x, double z, out int cell) { int i = (int)System.Math.Floor(x), j = (int)System.Math.Floor(z); cell = land.Inb(i, j) ? land.Idx(i, j) : -1; return cell >= 0; }
            bool Free(double x, double z) => In(x, z, out int q) && land.Bld[q] == 0 && land.Path[q] == 0;
            // the brook is laid out again with every change of the world; mostly it runs where it ran, and then nothing is made
            var rows = BrookBed.Rows(way, land.SampleY); long sum = rows.Count; unchecked { foreach (var r in rows) sum = sum * 1000003 + (long)(r.X * 4096) * 31 + (long)(r.Z * 4096) * 7 + (long)(r.Y * 4096) + (Free(r.X + r.Sx * .3, r.Z + r.Sz * .3) ? 1 << 20 : 0) + (Free(r.X - r.Sx * .3, r.Z - r.Sz * .3) ? 1 << 21 : 0); }
            var spring = new Springhead(rows, land.SampleY, Free); unchecked { sum = sum * 1000003 + spring.Key(Free); }
            if (water != null && sum == known) return; known = sum; Spring = spring; var fall = spring.Shown ? LandView.ToWorld(spring.Fall[0], 0, spring.Fall[2]) : Vector3.zero; stream.SetVector("_Fall", new Vector4(fall.x, fall.z, spring.Shown ? 1 : 0, 0)); land.Stream = new BrookBed.Wets(land, rows);
            var pos = new List<double>(); var uv = new List<double>(); var more = new List<double>(); var tri = new List<int>(); BrookBed.Water(rows, land.SampleY, pos, uv, more, tri); spring.Water(pos, uv, more, tri);
            int n = pos.Count / 3; var v = new Vector3[n]; var t = new Vector2[n]; var c = new Color[n];
            for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); t[k] = new Vector2((float)uv[k * 2], (float)uv[k * 2 + 1]); c[k] = new Color((float)more[k * 4], (float)more[k * 4 + 1], (float)more[k * 4 + 2], (float)more[k * 4 + 3]); }
            Fresh(ref water, "brook water"); if (n > 0) { water.vertices = v; water.uv = t; water.colors = c; water.triangles = Turned(tri); water.RecalculateNormals(); water.RecalculateBounds(); }

            var nor = new List<double>(); var col = new List<double>(); pos = new List<double>(); tri = new List<int>();
            BrookBed.Banks(rows, land.SampleY, (x, z) => In(x, z, out int q) && land.Green(q) && land.Heights[q] >= 2, Free, new Sculpt(pos, nor, col, tri)); spring.Works(new Sculpt(pos, nor, col, tri), Free);
            n = pos.Count / 3; v = new Vector3[n]; var w = new Vector3[n]; c = new Color[n];
            for (int k = 0; k < n; k++) { v[k] = LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2]); w[k] = new Vector3((float)nor[k * 3], (float)nor[k * 3 + 1], -(float)nor[k * 3 + 2]); c[k] = new Color((float)col[k * 3], (float)col[k * 3 + 1], (float)col[k * 3 + 2], 1); }
            Fresh(ref banks, "brook banks"); if (n > 0) { banks.indexFormat = IndexFormat.UInt32; banks.vertices = v; banks.normals = w; banks.colors = c; banks.triangles = Turned(tri); banks.RecalculateBounds(); }
        }
        // the space is mirrored: each face the other way round
        static int[] Turned(List<int> tri) { var r = tri.ToArray(); for (int k = 0; k + 2 < r.Length; k += 3) (r[k + 1], r[k + 2]) = (r[k + 2], r[k + 1]); return r; }
    }
}
