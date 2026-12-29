using System; using System.Collections.Generic; using System.Globalization; using System.Linq; using UnityEngine;

// PICK=X,Y[;X,Y…] (step U1101): what is seen at a place of the picture (0 to 1 from its upper left corner): the models that lie there one behind the other, with their names, shaders and where they are on the map.
// For "what is that brown thing?": the triangles are looked at, not only the boxes round them. The vertex shaders' own movements (wind, legs) are not in it.
static class Pick
{
    public static void Tell(Camera cam)
    {
        // FIND=lct_strip,sng_trail (step U1104): where on the map the models with these names are drawn in this frame
        string find = Environment.GetEnvironmentVariable("FIND"); if (!string.IsNullOrEmpty(find)) foreach (string name in find.Split(',')) { var at = new List<string>(); foreach (var q in Rec.Draws) if (q.mesh?.name != null && q.mesh.name.Contains(name)) for (int k = 0; k < q.n; k++) at.Add($"{q.at[k].m03:0.00},{-q.at[k].m23:0.00}"); if (at.Count > 0) Console.WriteLine($"FIND {name}: {at.Count}  {string.Join("  ", at.Distinct().Take(4))}"); }
        // OFFS=.1 (step U1118): the solid models at least so large that are drawn without a shadow, the largest first
        if (float.TryParse(Environment.GetEnvironmentVariable("OFFS"), NumberStyles.Float, CultureInfo.InvariantCulture, out float least)) { var off = new Dictionary<string, (float size, int n)>(); int own = 0; foreach (var q in Rec.Draws) for (int k = 0; k < q.n; k++) { if (q.mesh?.V == null || q.mat.renderQueue >= 3000) continue; var b = q.mesh.bounds; float size = Mathf.Max(b.extents.x * q.at[k].MultiplyVector(Vector3.right).magnitude, Mathf.Max(b.extents.y * q.at[k].MultiplyVector(Vector3.up).magnitude, b.extents.z * q.at[k].MultiplyVector(Vector3.forward).magnitude)) * 2; if (size < least) continue; if (q.cast) { own++; continue; } string name = $"{q.mesh.name} [{q.mat.shader?.name}]"; off.TryGetValue(name, out var was); off[name] = (Mathf.Max(was.size, size), was.n + 1); } Console.WriteLine($"OFFS: {own} with a shadow, {off.Values.Sum(v => v.n)} without"); foreach (var kv in off.OrderByDescending(v => v.Value.size).Take(70)) Console.WriteLine($"  {kv.Value.size:0.00}  {kv.Value.n}  {kv.Key}"); }
        string say = Environment.GetEnvironmentVariable("PICK"); if (string.IsNullOrEmpty(say) || cam == null) return; var t = cam.transform; float up = Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad), wide = up * cam.aspect;
        foreach (var at in say.Split(';'))
        {
            var p = at.Split(',').Select(q => float.Parse(q, CultureInfo.InvariantCulture)).ToArray(); var o = t.position; var d = (t.forward + t.right * (wide * (2 * p[0] - 1)) + t.up * (up * (1 - 2 * p[1]))).normalized; var hits = new List<(float far, string what)>();
            void Try(Mesh m, Matrix4x4 a, string more)
            {
                if (m == null || m.V == null) return; var b = m.bounds; var mid = a.MultiplyPoint3x4(b.center); float size = Mathf.Sqrt(Math.Max(a.m00 * a.m00 + a.m10 * a.m10 + a.m20 * a.m20, Math.Max(a.m01 * a.m01 + a.m11 * a.m11 + a.m21 * a.m21, a.m02 * a.m02 + a.m12 * a.m12 + a.m22 * a.m22))), r = b.extents.magnitude * size * 1.05f + .01f;
                var to = mid - o; float along = Vector3.Dot(to, d); if ((to - d * along).sqrMagnitude > r * r || along < -r) return; float best = 1e9f;
                for (int s = 0; s < m.subMeshCount; s++) { var tri = m.GetTriangles(s); for (int k = 0; k + 2 < tri.Length; k += 3) { float f = Hit(o, d, a.MultiplyPoint3x4(m.V[tri[k]]), a.MultiplyPoint3x4(m.V[tri[k + 1]]), a.MultiplyPoint3x4(m.V[tri[k + 2]])); if (f > 0 && f < best) best = f; } }
                if (best < 1e8f) { var h = o + d * best; hits.Add((best, $"{m.name}  {more}  hit at {h.x:0.000},{h.y:0.000},{-h.z:0.000} (ground {TerraMir.Carpets.Ground?.Invoke(h.x, -h.z):0.000}), the model stands at {a.m03:0.00},{a.m13:0.00},{-a.m23:0.00}")); }
            }
            foreach (var q in Rec.Draws) for (int k = 0; k < q.n; k++) Try(q.mesh, q.at[k], $"[{k} of {q.n}] {q.mat?.shader?.name}");
            foreach (var q in Engine.All.OfType<MeshRenderer>().ToArray()) if (!q.dead && q.enabled && q.gameObject.activeInHierarchy && q.sharedMaterial != null) Try(q.GetComponent<MeshFilter>()?.sharedMesh, q.transform.localToWorldMatrix, $"({q.gameObject.name}) {q.sharedMaterial.shader?.name}");
            Console.WriteLine($"PICK {at}:"); foreach (var (far, what) in hits.OrderBy(h => h.far).Take(7)) Console.WriteLine($"  {far:0.00}  {what}");
        }
    }

    static float Hit(Vector3 o, Vector3 d, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 e = b - a, f = c - a, p = Vector3.Cross(d, f); float det = Vector3.Dot(e, p); if (Math.Abs(det) < 1e-9f) return -1; var s = o - a; float u = Vector3.Dot(s, p) / det; if (u < 0 || u > 1) return -1; var q = Vector3.Cross(s, e); float v = Vector3.Dot(d, q) / det; return v < 0 || u + v > 1 ? -1 : Vector3.Dot(f, q) / det;
    }
}
