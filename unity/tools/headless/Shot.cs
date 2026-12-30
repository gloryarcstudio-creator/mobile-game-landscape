// Writes down everything the last frame asked to be drawn (meshes, materials, matrices, pictures, light, buttons), for shot/shot.js to draw it.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text.Json; using UnityEngine;
static class Shot
{
    sealed class Out { public BinaryWriter w; public long at; public object F(IEnumerable<float> a) { long o = at; int n = 0; foreach (float f in a) { w.Write(f); n++; } at += n * 4L; return new { o, n }; } public object I(int[] a) { long o = at; foreach (int k in a) w.Write(k); at += a.Length * 4L; return new { o, n = a.Length }; } public object B(byte[] a) { long o = at; w.Write(a); int pad = (4 - a.Length % 4) % 4; w.Write(new byte[pad]); at += a.Length + pad; return new { o, n = a.Length }; } }
    static float[] V(Vector4 v) => new[] { v.x, v.y, v.z, v.w }; static float[] C(Color c) => new[] { c.r, c.g, c.b, c.a }; static float[] R(Rect r) => new[] { r.x, r.y, r.width, r.height };
    static IEnumerable<float> Rows(Matrix4x4 m) => new[] { m.m00, m.m01, m.m02, m.m03, m.m10, m.m11, m.m12, m.m13, m.m20, m.m21, m.m22, m.m23 };
    public static void Write(string dir, Camera by = null)   // by: the album's camera, whose picture is square and has no interface over it
    {
        Directory.CreateDirectory(dir); using var file = File.Create(Path.Combine(dir, "shot.bin")); var o = new Out { w = new BinaryWriter(file) };
        var meshes = new List<object>(); var meshId = new Dictionary<Mesh, int>(); var mats = new List<object>(); var texs = new List<object>(); var texId = new Dictionary<Texture, int>(); var draws = new List<object>();
        int Tex(Texture t)
        {
            if (t is null) return -1; if (texId.TryGetValue(t, out int k)) return k; k = texId[t] = texs.Count; if (t is RenderTexture) texs.Add(null); var p = t as Texture2D; object px = null; if (p?.Px != null) px = o.B(p.Px.SelectMany(c => new[] { c.r, c.g, c.b, c.a }).ToArray());
            object rt = null; if (t is RenderTexture q && q.Drawn != null) { var c = q.Drawn; rt = new { vp = Rows(c.Proj * c.View).Concat(new[] { (c.Proj * c.View).m30, (c.Proj * c.View).m31, (c.Proj * c.View).m32, (c.Proj * c.View).m33 }).ToArray(), draws = c.Items.Select(i => One(i.mesh, 0, i.mat, new[] { i.at }, 1, null, false, false)).ToArray() }; }
            var made = new { rt, t.name, t.width, t.height, file = p?.File, px, linear = p != null && p.Lin, clamp = t.wrapMode == TextureWrapMode.Clamp, point = t.filterMode == FilterMode.Point }; if (t is RenderTexture) texs[k] = made; else texs.Add(made); return k;
        }
        int Me(Mesh m)
        {
            if (meshId.TryGetValue(m, out int k)) return k; k = meshId[m] = meshes.Count; var u0 = m.U4[0];
            meshes.Add(new { m.name, v = o.F(m.V.SelectMany(p => new[] { p.x, p.y, p.z })), n = m.N == null ? null : o.F(m.N.SelectMany(p => new[] { p.x, p.y, p.z })), c = m.C == null ? null : o.F(m.C.SelectMany(C)), uv = u0 != null ? o.F(u0.SelectMany(V)) : m.UV == null ? null : o.F(m.UV.SelectMany(p => new[] { p.x, p.y, 0, 1 })), uv1 = m.U4[1] == null ? null : o.F(m.U4[1].SelectMany(V)), sub = m.Sub.Select(o.I).ToArray(), lines = m.Top == MeshTopology.Lines }); return k;
        }
        object Values(Dictionary<int, Vector4> p) => p.ToDictionary(x => Shader.Names[x.Key], x => V(x.Value));
        void Add(Mesh m, int part, Material a, Matrix4x4[] at, int n, MaterialPropertyBlock p, bool cast, bool receive) => draws.Add(One(m, part, a, at, n, p, cast, receive));
        object One(Mesh m, int part, Material a, Matrix4x4[] at, int n, MaterialPropertyBlock p, bool cast, bool receive)
        {
            mats.Add(new { shader = a.shader.name, queue = a.renderQueue, p = Values(a.P), t = a.Tx.Where(x => !(x.Value is null)).ToDictionary(x => x.Key, x => Tex(x.Value)), off = new[] { a.mainTextureOffset.x, a.mainTextureOffset.y } });
            object ic = null; int kc = Shader.PropertyToID("_Color"); if (p != null && p.A.TryGetValue(kc, out var arr)) ic = o.F(arr.Take(n).SelectMany(V)); object st = null; if (p != null && p.A.TryGetValue(Shader.PropertyToID("_Step"), out var steps)) st = o.F(steps.Take(n).SelectMany(V));
            var b = m.bounds.center; var mid = Vector3.zero; for (int k = 0; k < n; k++) mid += at[k].MultiplyPoint3x4(b); return new { mesh = Me(m), part, n, mat = mats.Count - 1, at = o.F(at.Take(n).SelectMany(Rows)), ic, st, p = p == null ? null : Values(p.P), cast, receive, mid = new[] { mid.x / n, mid.y / n, mid.z / n } };
        }
        foreach (var d in Rec.Draws) Add(d.mesh, d.part, d.mat, d.at, d.n, d.props, d.cast, d.receive);
        foreach (var q in Engine.All.OfType<MeshRenderer>().ToArray())
        {
            if (q.dead || !q.enabled || !q.gameObject.activeInHierarchy || q.sharedMaterial == null) continue; var f = q.GetComponent<MeshFilter>(); if (f == null || f.sharedMesh == null) continue;
            for (int s = 0; s < f.sharedMesh.subMeshCount; s++) Add(f.sharedMesh, s, q.sharedMaterial, new[] { q.transform.localToWorldMatrix }, 1, null, q.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off, q.receiveShadows);
        }
        var cam = by ?? Camera.main; if (by == null) { Pick.Tell(cam); if (Environment.GetEnvironmentVariable("UNSEEN") is { Length: > 0 } un) Unseen.Tell(un == "all"); } var ct = cam.transform; var sun = Engine.All.OfType<Light>().First(l => !l.dead && l.type == LightType.Directional); var sc = sun.color.linear * sun.intensity;
        var gui = GUI.Out.Where(i => by == null).Select(i => new { i.kind, i.text, r = R(i.r), clip = R(i.clip), tex = Tex(i.tex), color = C(i.color), back = C(i.back), i.on, mode = (int)i.mode, st = i.st == null ? null : new { bg = Tex(i.st.normal.background), fg = C(i.st.normal.textColor), size = i.st.Size, face = i.st.Face?.name, bold = (i.st.fontStyle & FontStyle.Bold) != 0, italic = (i.st.fontStyle & FontStyle.Italic) != 0, align = i.st.alignment.ToString(), i.st.wordWrap, i.st.richText, clipText = i.st.clipping == TextClipping.Clip, pad = new[] { i.st.padding.left, i.st.padding.right, i.st.padding.top, i.st.padding.bottom }, border = new[] { i.st.border.left, i.st.border.right, i.st.border.top, i.st.border.bottom }, beyond = new[] { i.st.overflow.left, i.st.overflow.right, i.st.overflow.top, i.st.overflow.bottom } } }).ToArray();
        var fonts = GUI.Out.Where(i => i.st?.Face != null).Select(i => i.st.Face).Distinct().ToDictionary(f => f.name, f => Path.GetFullPath(f.File)); var all = new { fonts, w = by == null ? Screen.width : by.targetTexture.width, h = by == null ? Screen.height : by.targetTexture.height, time = Time.time, cam = new { p = new[] { ct.position.x, ct.position.y, ct.position.z }, m = Rows(ct.localToWorldMatrix).ToArray(), fov = cam.fieldOfView, near = cam.nearClipPlane, far = cam.farClipPlane, sky = C(cam.backgroundColor) }, sun = new { c = new[] { sc.r, sc.g, sc.b }, d = new[] { -sun.transform.forward.x, -sun.transform.forward.y, -sun.transform.forward.z }, strength = sun.shadowStrength, reach = QualitySettings.shadowDistance }, fog = new { on = RenderSettings.fog, c = C(RenderSettings.fogColor), a = RenderSettings.fogStartDistance, b = RenderSettings.fogEndDistance }, sky = C(RenderSettings.ambientSkyColor), ground = C(RenderSettings.ambientGroundColor), globals = Shader.Globals.ToDictionary(x => x.Key, x => V(x.Value)).Concat(Shader.Lists.ToDictionary(x => x.Key, x => x.Value.SelectMany(q => V(q)).ToArray())).ToDictionary(x => x.Key, x => x.Value), pictures = Shader.Pictures.Where(x => !(x.Value is null)).ToDictionary(x => x.Key, x => Tex(x.Value)), meshes, mats, texs, draws, gui };
        File.WriteAllText(Path.Combine(dir, "shot.json"), JsonSerializer.Serialize(all, new JsonSerializerOptions { NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals })); Console.WriteLine($"shot: {draws.Count} draws, {meshes.Count} meshes, {texs.Count} pictures, {gui.Length} pieces of the interface, {o.at >> 20} MB in {dir}");
    }
}
