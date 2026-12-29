// Step U1101 (Core/Carpet): blankets, puddles and patches follow the ground they lie on. A copy of the model is laid out for each place where one lies, and laid anew when it moves or grows; where the ground is
// level the model itself is drawn. Draws asks for it (Of) with every flat thing of Core/Spreads
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class Carpets
    {
        const float SAME = .004f, KEPT = 8; const int MOST = 1500;              // moved by less than this it lies still; seconds without being drawn; a model of more corners stays as it is
        public static System.Func<double, double, double> Ground; public static System.Func<double, double, double, double> Stand;               // the drawn ground, by places in the picture, and the one the scenes stand on; null in the world of the page's tests
        sealed class Cloth { public Sheet Flat; public List<double> Pos; public readonly List<Laid> At = new List<Laid>(); }
        sealed class Laid { public Matrix4x4 M; public Mesh Mesh; public bool Even; public float Last; public int Frame; }
        static readonly Dictionary<Mesh, Cloth> all = new Dictionary<Mesh, Cloth>(); static readonly double[] at = new double[12]; static float swept;

        public static int Count { get { int n = 0; foreach (var c in all.Values) if (c != null) foreach (var l in c.At) if (l.Mesh != null) n++; return n; } }
        public static void Clear() { foreach (var c in all.Values) if (c != null) foreach (var l in c.At) if (l.Mesh != null) Object.Destroy(l.Mesh); all.Clear(); }

        static Cloth Take(Mesh m)
        {
            if (all.TryGetValue(m, out var c)) return c; if (!m.isReadable || m.subMeshCount != 1 || m.vertexCount > MOST || m.vertexCount < 3) return all[m] = null; c = new Cloth { Flat = Sheet.Of(m) };
            c.Pos = new List<double>(); foreach (var v in c.Flat.vertices) { c.Pos.Add(v.x); c.Pos.Add(v.y); c.Pos.Add(v.z); } return all[m] = c;
        }

        // the model as it lies at this place
        public static Mesh Of(Mesh mesh, in Matrix4x4 m)
        {
            if (Ground == null || mesh == null || Forge.Sleeps(mesh)) return mesh; var c = Take(mesh); if (c == null) return mesh; if (Time.time > swept + 2) Sweep();
            Laid best = null; float near = .4f * .4f; foreach (var l in c.At) { if (l.Frame == Time.frameCount && !Same(l.M, m)) continue; float x = l.M.m03 - m.m03, z = l.M.m23 - m.m23, d = x * x + z * z; if (d <= near) { near = d; best = l; } }
            if (best == null) c.At.Add(best = new Laid { M = Matrix4x4.zero }); best.Last = Time.time; best.Frame = Time.frameCount; if (!Same(best.M, m)) { best.M = m; Lay(c, best, m); } return best.Even ? mesh : best.Mesh;
        }
        static bool Near(float a, float b) => Mathf.Abs(a - b) <= SAME;
        static bool Same(in Matrix4x4 a, in Matrix4x4 b) => Near(a.m03, b.m03) && Near(a.m13, b.m13) && Near(a.m23, b.m23) && Near(a.m00, b.m00) && Near(a.m02, b.m02) && Near(a.m20, b.m20) && Near(a.m22, b.m22) && Near(a.m11, b.m11) && Near(a.m01, b.m01) && Near(a.m21, b.m21);

        static void Lay(Cloth c, Laid l, in Matrix4x4 m)
        {
            at[0] = m.m00; at[1] = m.m01; at[2] = m.m02; at[3] = m.m03; at[4] = m.m10; at[5] = m.m11; at[6] = m.m12; at[7] = m.m13; at[8] = m.m20; at[9] = m.m21; at[10] = m.m22; at[11] = m.m23; l.Even = true; if (!Carpet.Upright(at) || !Carpet.Needed(c.Pos, at, Ground, Stand)) return; l.Even = false;
            var f = c.Flat; var pos = new List<double>(c.Pos); var tri = new List<int>(f.triangles); var halves = new List<(int, int)>(); Carpet.Cut(pos, tri, System.Math.Max(System.Math.Sqrt(at[0] * at[0] + at[8] * at[8]), System.Math.Sqrt(at[2] * at[2] + at[10] * at[10])), halves);
            int n = pos.Count / 3; double[] up = new double[n], dx = new double[n], dz = new double[n]; Carpet.Lay(pos, at, Ground, Stand, up, dx, dz); T[] More<T>(T[] a, System.Func<T, T, T> mix) { if (a.Length == 0) return a; int was = a.Length; var o = new T[n]; System.Array.Copy(a, o, was); for (int k = was; k < n; k++) { var (p, q) = halves[k - was]; o[k] = mix(o[p], o[q]); } return o; }
            var on = new List<Vector4>(); f.GetOn(on); var s = new Sheet { name = f.name, vertices = new Vector3[n], normals = More(f.normals, (p, q) => (p + q).normalized), colors = More(f.colors, (p, q) => Color.Lerp(p, q, .5f)), uv = More(f.uv, (p, q) => (p + q) * .5f), triangles = tri.ToArray() }; if (on.Count > 0) s.SetOn(new List<Vector4>(More(on.ToArray(), (p, q) => new Vector4((p.x + q.x) * .5f, (p.y + q.y) * .5f, (p.z + q.z) * .5f, (p.w + q.w) * .5f))));
            for (int k = 0; k < n; k++) { s.vertices[k] = new Vector3((float)pos[k * 3], (float)(pos[k * 3 + 1] + up[k]), (float)pos[k * 3 + 2]); if (s.normals.Length > 0) { var g = s.normals[k]; s.normals[k] = new Vector3((float)(g.x - g.y * dx[k]), g.y, (float)(g.z - g.y * dz[k])).normalized; } }
            if (l.Mesh == null) l.Mesh = new Mesh(); s.Into(l.Mesh); l.Mesh.name = f.name;
        }

        // what has not been drawn for a while goes
        static void Sweep()
        {
            swept = Time.time; List<Mesh> gone = null; foreach (var (mesh, c) in all) { if (mesh == null) (gone ??= new List<Mesh>()).Add(mesh); if (c == null) continue; for (int k = c.At.Count - 1; k >= 0; k--) if (mesh == null || Time.time > c.At[k].Last + KEPT) { if (c.At[k].Mesh != null) Object.Destroy(c.At[k].Mesh); c.At.RemoveAt(k); } }
            if (gone != null) foreach (var g in gone) all.Remove(g);
        }
    }
}
