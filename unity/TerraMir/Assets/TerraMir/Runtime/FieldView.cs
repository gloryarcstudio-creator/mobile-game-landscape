// Step U900: draws the ploughed field (Core/Ploughing, Core/Sower, Core/Reaping) from ArtRevision 455: each furrow a model of its own (Core/Tilth) whose soil comes up behind the plough, on it a row of rye that grows in
// Shaders/Rye. The grass under it lies down (Core/Spreads). HenView calls it after the scenes have moved.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class FieldView
    {
        sealed class Row { public Ploughing.Furrow Of; public Mesh Soil, Rye; public List<double> Along = new List<double>(), Low = new List<double>(); public List<Vector3> High = new List<Vector3>(), Now = new List<Vector3>(); public double Shown = -1, Length; public MaterialPropertyBlock Props; }
        readonly List<Row> rows = new List<Row>(); readonly Material rye;
        static readonly int SownId = Shader.PropertyToID("_Sown"), GrowsId = Shader.PropertyToID("_Grows"), TurnsId = Shader.PropertyToID("_Turns"), StubId = Shader.PropertyToID("_Stub");

        public FieldView()
        {
            var shader = Shader.Find("TerraMir/Rye"); if (shader == null) return; rye = new Material(shader);
            rye.SetVector(GrowsId, new Vector4((float)Tilth.SPROUT, (float)Tilth.LEAF, (float)Tilth.STALK, (float)Tilth.HIGH)); rye.SetVector(TurnsId, new Vector4((float)Tilth.TURN, (float)(Tilth.RIPE - Tilth.SCATTER), (float)Tilth.SCATTER, .3f)); rye.SetFloat(StubId, (float)Tilth.STUB);
        }

        public void Draw(LandView view, Ploughing field, Material mat)
        {
            for (int k = rows.Count - 1; k >= 0; k--) if (!field.Furrows.Contains(rows[k].Of)) { Drop(rows[k]); rows.RemoveAt(k); }
            if (field.Furrows.Count == 0) return; double sunk = field.Fallow; var down = Matrix4x4.Translate(new Vector3(0, (float)(-.085 * sunk), 0)); int whole = 0;
            for (int k = 0; k < field.Furrows.Count; k++)
            {
                var q = field.Furrows[k]; var row = rows.Find(r => r.Of == q); if (row == null) rows.Add(row = Make(view.Land, field, q, k)); double at = q.A1 == field.To(k) ? 1e6 : System.Math.Abs(q.A1 - q.A0); if (at > 1e5) whole++;
                if (at != row.Shown) Raise(row, at); if (sunk < 1) Draws.One(row.Soil, down, mat, 0, null, 0, null, ShadowCastingMode.On, true);
                if (rye == null || !q.Sown) continue; if (row.Rye == null) row.Rye = Grown(view.Land, field, q, k, row.Length);
                row.Props ??= new MaterialPropertyBlock(); row.Props.SetVector(SownId, new Vector4((float)(Time.time - q.Ts), (float)Tilth.PACE, (float)System.Math.Abs(q.S1 - q.S0), q.Cut > 0 ? (float)q.Cut : -1)); Draws.One(row.Rye, down, rye, 0, null, 0, row.Props, ShadowCastingMode.On, true);
            }
            if (Draws.Spread == null || sunk > .5) return;                 // no grass where the soil is: the whole furrows as one piece, and the one that is being ploughed
            void Bare(double a0, double a1, double o0, double o1) { var p = field.On((a0 + a1) / 2, (o0 + o1) / 2); Draws.Spread.Tell(p[0] + TerraMath.Wdx(p[0], p[1]), field.Gy, p[1] + TerraMath.Wdz(p[0], p[1]), field.Ax, field.Az, (a1 - a0) / 2 + .02, (o1 - o0) / 2, false); }
            if (whole > 0) Bare(System.Math.Min(field.From(0), field.To(0)), System.Math.Max(field.From(0), field.To(0)), Ploughing.Across(0) - .19, Ploughing.Across(whole - 1) + .19);
            if (whole < field.Furrows.Count) { var q = field.Furrows[whole]; Bare(System.Math.Min(q.A0, q.A1), System.Math.Max(q.A0, q.A1), q.O - .19, q.O + .19); }
        }

        static System.Func<double, double, double[]> On(Ploughing field, Ploughing.Furrow q, int k) { double from = field.From(k), way = System.Math.Sign(field.To(k) - from); return (s, u) => field.On(from + way * s, q.O + u); }

        static Row Make(LandShape land, Ploughing field, Ploughing.Furrow q, int k)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var row = new Row { Of = q, Length = System.Math.Abs(field.To(k) - field.From(k)) };
            Tilth.Furrow(k, row.Length, On(field, q, k), (x, z) => LavaBed.Drawn(land.SampleY, x, z), new Sculpt(pos, nor, col, tri), row.Along, row.Low);
            row.Soil = new Mesh { name = "Field furrow" }; row.Soil.MarkDynamic(); Fill(row.Soil, pos, nor, col, tri, row.High); row.Now.AddRange(row.High); return row;
        }
        static void Fill(Mesh mesh, List<double> pos, List<double> nor, List<double> col, List<int> tri, List<Vector3> at)
        {
            int n = pos.Count / 3; var w = new Vector3[n]; var c = new Color[n]; bool gamma = QualitySettings.activeColorSpace == ColorSpace.Gamma;
            for (int k = 0; k < n; k++) { at.Add(LandView.ToWorld(pos[k * 3], pos[k * 3 + 1], pos[k * 3 + 2])); w[k] = new Vector3((float)nor[k * 3], (float)nor[k * 3 + 1], -(float)nor[k * 3 + 2]); c[k] = new Color((float)col[k * 3], (float)col[k * 3 + 1], (float)col[k * 3 + 2], 1); if (gamma) c[k] = c[k].gamma; }
            var t = tri.ToArray(); for (int k = 0; k + 2 < t.Length; k += 3) (t[k + 1], t[k + 2]) = (t[k + 2], t[k + 1]);      // the space is mirrored
            mesh.SetVertices(at); mesh.normals = w; mesh.colors = c; mesh.triangles = t; mesh.RecalculateBounds();
        }
        // the soil up to `at` lies as it stays; what the share has not come to is under the ground
        static void Raise(Row row, double at)
        {
            row.Shown = at; for (int k = 0; k < row.Now.Count; k++) { var p = row.High[k]; double up = Tilth.Up(row.Along[k], at); p.y = (float)Tilth.Lift(p.y, row.Low[k], up); row.Now[k] = p; } row.Soil.SetVertices(row.Now);
        }
        static Mesh Grown(LandShape land, Ploughing field, Ploughing.Furrow q, int k, double length)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var root = new List<double>(); var more = new List<double>(); var tri = new List<int>();
            Tilth.Rye(k, length, On(field, q, k), (x, z) => LavaBed.Drawn(land.SampleY, x, z), pos, nor, col, root, more, tri); var mesh = new Mesh { name = "Field rye", indexFormat = IndexFormat.UInt32 }; Fill(mesh, pos, nor, col, tri, new List<Vector3>());
            var stands = new List<Vector4>(); var own = new List<Vector4>(); for (int c = 0; c < pos.Count / 3; c++) { var p = LandView.ToWorld(root[c * 4], root[c * 4 + 1], root[c * 4 + 2]); stands.Add(new Vector4(p.x, p.y, p.z, (float)root[c * 4 + 3])); own.Add(new Vector4((float)more[c * 4], (float)more[c * 4 + 1], (float)more[c * 4 + 2], (float)more[c * 4 + 3])); }
            mesh.SetUVs(0, stands); mesh.SetUVs(1, own); mesh.UploadMeshData(true); return mesh;
        }
        static void Drop(Row row) { Object.Destroy(row.Soil); if (row.Rye != null) Object.Destroy(row.Rye); }
    }
}
