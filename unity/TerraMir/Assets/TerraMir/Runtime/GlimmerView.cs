// Draws the paths of light on the sea under the evening's lamps (step U797: Core/Glimmer, Shaders/Glimmer), all of them in one mesh. LamplightView knows the lamps.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class GlimmerView : MonoBehaviour
    {
        public LandView View;
        public struct Flame { public long Name; public float X, Y, Z, Power, Nx, Nz; public int Own; }        // Nx, Nz: the way a pane looks, 0, 0 for what shines to all sides; Own: a colour of its own, 0xRRGGBB (step U935: the buoys)
        sealed class Path { public Flame Of; public double Want, Now; public bool Seen; }
        const int MOST = 100; const float OFTEN = .12f; readonly Dictionary<long, Path> paths = new Dictionary<long, Path>(); readonly List<long> gone = new List<long>(); readonly List<double[]> towers = new List<double[]>();
        readonly List<Vector3> v = new List<Vector3>(); readonly List<Vector4> uv = new List<Vector4>(); readonly List<Color> col = new List<Color>(); readonly List<int> tri = new List<int>(); Mesh mesh; Material mat; LamplightView lamps; float wait; System.Func<double, double, double> ground;

        void OnDestroy() { if (mesh != null) Destroy(mesh); }

        void Look(Vector3 eye, Vector3 mid, float reach)
        {
            foreach (var p in paths.Values) p.Seen = false; NightLights.Lighthouses(View.Sites, View.Land, View.Lands, EveningView.Eve, towers);
            foreach (var f in lamps.Flames) if (!Glimmer.Within(towers, f.X, f.Z)) See(f, eye, mid, reach);
            for (int k = 0; k < towers.Count; k++) See(new Flame { Name = -1 - k, X = (float)towers[k][0], Y = (float)towers[k][1], Z = (float)towers[k][2], Power = .9f }, eye, mid, reach);
            foreach (var p in paths.Values) if (!p.Seen) p.Want = 0;
        }
        void See(Flame f, Vector3 eye, Vector3 mid, float reach)
        {
            float dx = f.X - mid.x, dz = -f.Z - mid.z; if (f.Power < .05f || f.Y > Glimmer.SEA + 7 || dx * dx + dz * dz > reach * reach || !Glimmer.Spot(f.X, f.Y, f.Z, eye.x, eye.y, -eye.z, out double sx, out double sz, out double ux, out double uz)) return;
            double want = Glimmer.Facing(f.Nx, f.Nz, ux, uz); if (want > .02) want *= Glimmer.Carry(System.Math.Sqrt((sx - f.X) * (sx - f.X) + (sz - f.Z) * (sz - f.Z))) * Glimmer.Open(f.X, f.Y, f.Z, sx, sz, ux, uz, ground); bool had = paths.TryGetValue(f.Name, out var p); if (want < .02 && !had) return;
            if (!had) paths[f.Name] = p = new Path(); p.Of = f; p.Want = want * Mathf.Min(1.1f, .25f + .75f * f.Power); p.Seen = true;
        }

        void LateUpdate()
        {
            if (View == null || View.Land == null || View.Land.ArtRevision < 455 || View.Sites == null) return; float eve = (float)EveningView.Eve; var cam = Camera.main; if (eve < .08f || cam == null) { if (paths.Count > 0) paths.Clear(); return; }
            if (lamps == null) lamps = GetComponent<LamplightView>(); if (lamps == null) return; var land = View.Land; ground ??= (X, Z) => { TerraMath.Unwarp(X, Z, out double x, out double z); return land.SampleY(x, z); };
            if (mat == null) { var shader = Shader.Find("TerraMir/Glimmer"); if (shader == null) { enabled = false; return; } mat = new Material(shader) { renderQueue = 3002 }; mesh = new Mesh { name = "Lap of light" }; mesh.MarkDynamic(); }
            Vector3 eye = cam.transform.position, look = cam.transform.forward; float down = look.y < -.05f ? ((float)Glimmer.SEA - eye.y) / look.y : 0; if ((wait -= Time.deltaTime) <= 0) { wait = OFTEN; Look(eye, eye + look * down, 6 + down * 1.1f); }
            v.Clear(); uv.Clear(); col.Clear(); tri.Clear(); gone.Clear(); float step = Time.deltaTime * 2.2f; float y = (float)Glimmer.SEA + .03f, light = Mathf.Min(1, eve * 1.4f) * .95f;
            foreach (var pair in paths)
            {
                var p = pair.Value; p.Now = p.Now < p.Want ? System.Math.Min(p.Want, p.Now + step) : System.Math.Max(p.Want, p.Now - step); if (p.Now <= 0 && p.Want <= 0) { gone.Add(pair.Key); continue; }
                var f = p.Of; if (v.Count >= MOST * 4 || !Glimmer.Spot(f.X, f.Y, f.Z, eye.x, eye.y, -eye.z, out double sx, out double sz, out double ux, out double uz)) continue;
                double h = f.Y - Glimmer.SEA, far = Glimmer.Long(h), wide = Glimmer.Wide(h) * 1.7; float own = Mathf.Repeat(f.X * .37f + f.Z * .73f, 1); int o = v.Count; float a = (float)p.Now * light; var tone = f.Own == 0 ? new Color(1, .56f, .17f, a) : new Color((f.Own >> 16 & 255) / 255f, (f.Own >> 8 & 255) / 255f, (f.Own & 255) / 255f, a); tone = f.Own == 0 ? tone : new Color(tone.r * tone.r, tone.g * tone.g, tone.b * tone.b, a);
                for (int k = 0; k < 6; k++) { double e = k % 2 == 0 ? -1 : 1, s = k < 2 ? -Glimmer.BACK * far : k < 4 ? 0 : far; v.Add(new Vector3((float)(sx + ux * s - uz * e * wide), y, -(float)(sz + uz * s + ux * e * wide))); uv.Add(new Vector4((float)e, k < 2 ? -1 : k < 4 ? 0 : 1, (float)s, own)); col.Add(tone); }
                for (int k = 0; k < 2; k++) { int q = o + k * 2; tri.Add(q); tri.Add(q + 1); tri.Add(q + 2); tri.Add(q + 1); tri.Add(q + 3); tri.Add(q + 2); }
            }
            foreach (long k in gone) paths.Remove(k); if (tri.Count == 0) return;
            mesh.Clear(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetColors(col); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); Graphics.DrawMesh(mesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
