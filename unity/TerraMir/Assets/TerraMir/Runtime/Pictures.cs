// The small pictures of the menus: buildings (step U482) and decorations (step U697). Get(key) gives a picture once it is drawn and asks for it otherwise;
// Update draws the asked ones, outside OnGUI, with the Preview shader and a fixed three-quarter view. All are drawn on one large sheet with smooth edges
// and depth and copied from it, so that a picture in store is 64 KB and not eight times as much.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public sealed class Pictures
    {
        public const int SIZE = 128; readonly int side; readonly bool stands;
        readonly Dictionary<string, RenderTexture> done = new Dictionary<string, RenderTexture>();
        readonly List<string> asked = new List<string>();
        readonly Func<string, (Mesh mesh, Material mat)> what; readonly float down; float turn; RenderTexture sheet;
        // step U854: a thing that is turned round: from which side it is seen just now (the key must tell the sides apart), and as large from every side
        public float Turn { set => turn = value; } public bool Steady; public bool Floor; public bool Busy => asked.Count > 0;      // step U1270: Floor: a low thing stands at the lower edge of its picture, not in the middle
        public Func<string, bool> Ready; const int AHEAD = 6;     // step U1082: false: what it shows is being made, the picture waits for it, and the next ones do not; for so many at a time
        public bool Boxed;     // only what is in the box round the mesh need be seen: a face, not all of the person (step U854, so it was before U834)
        public Pictures(Func<string, (Mesh mesh, Material mat)> what, float turn = 150, float down = 24, int side = SIZE, bool stands = true) { all.Add(this); this.stands = stands; this.side = side; this.what = what; this.turn = turn; this.down = down; }   // turn: from which side; down: how much from above, degrees; stands: it throws a shadow on the ground; side: how many points

        public Texture Get(string key)
        {
            if (done.TryGetValue(key, out var rt))
            {
                if (rt == null || rt.IsCreated()) return rt;
                done.Remove(key); rt.Release(); UnityEngine.Object.Destroy(rt);
            }
            if (!asked.Contains(key)) asked.Add(key);
            return null;
        }

        // step U854: gives up all the pictures but this one
        public void Only(string key) { if (done.Count < 2) return; var gone = new List<string>(); foreach (var p in done) if (p.Key != key) { gone.Add(p.Key); if (p.Value != null) { p.Value.Release(); UnityEngine.Object.Destroy(p.Value); } } foreach (var k in gone) done.Remove(k); }

        // step U498: a phone can drop render textures' contents while the game sits in the background. Step U864: so all the pictures are given up when it goes there, which also makes it lighter and
        // less likely to be closed, and when the phone runs short of memory (PaceView); a sheet that is open asks for its own again
        static readonly List<Pictures> all = new List<Pictures>();
        public static void Lighten() { foreach (var p in all) p.Empty(); }
        void Empty()
        {
            foreach (var p in done.Values) if (p != null) { p.Release(); UnityEngine.Object.Destroy(p); }
            done.Clear(); asked.Clear(); if (sheet != null) { sheet.Release(); UnityEngine.Object.Destroy(sheet); sheet = null; }
        }

        public void Update()
        {
            for (int n = 0, k = 0; n < 3 && k < asked.Count && k < AHEAD; n++)
            {
                string key = asked[k]; if (Ready != null && !Ready(key)) { k++; n--; continue; } asked.RemoveAt(k);
                if (done.TryGetValue(key, out var old) && old != null) { old.Release(); UnityEngine.Object.Destroy(old); }
                done[key] = Draw(key);
            }
            if (asked.Count == 0 && sheet != null) { sheet.Release(); UnityEngine.Object.Destroy(sheet); sheet = null; }
        }

        RenderTexture Draw(string key)
        {
            var (mesh, mat) = what(key); if (mesh == null || mat == null) return null;
            if (sheet == null) sheet = new RenderTexture(side, side, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4, name = "Preview sheet" };
            if (!sheet.IsCreated()) sheet.Create();
            var bounds = mesh.bounds;
            float r = Mathf.Max(.05f, bounds.extents.magnitude);
            var rot = Quaternion.Euler(down, turn, 0); var shade = stands ? Shade(bounds) : Matrix4x4.identity;
            var view = Matrix4x4.TRS(Stand(mesh, bounds, rot, shade, Steady, Boxed, Floor), rot, new Vector3(1, 1, -1)).inverse;
            var proj = Matrix4x4.Perspective(FIELD, 1, r * .1f, r * 12 + 10);
            var cmd = new CommandBuffer { name = "TerraMir preview" };
            cmd.SetRenderTarget(sheet);
            cmd.ClearRenderTarget(true, true, new Color(0, 0, 0, 0));
            cmd.SetViewProjectionMatrices(view, proj);
            if (stands && dark == null) { dark = new Material(mat); dark.SetFloat("_Shade", .2f); }
            if (stands) cmd.DrawMesh(mesh, shade, dark, 0, 0);
            cmd.DrawMesh(mesh, Matrix4x4.identity, mat, 0, 0); if (Draws.Green(mesh) is Mesh twigs && Draws.Twigs != null) cmd.DrawMesh(twigs, Matrix4x4.identity, Draws.Twigs, 0, 0);      // step U1111
            Graphics.ExecuteCommandBuffer(cmd);
            cmd.Release();
            var rt = new RenderTexture(side, side, 0, RenderTextureFormat.ARGB32) { name = "Preview " + key };
            rt.Create(); var was = RenderTexture.active; Graphics.Blit(sheet, rt); RenderTexture.active = was;
            return rt;
        }

        // Step U834: the thing's shadow on the ground it stands on: every corner slid down along the light. A thing that hangs in the water or stands on
        // posts throws it from its lowest point.
        const float FIELD = 30, ASIDE = .34f, BEHIND = .16f; Material dark;
        static Matrix4x4 Shade(Bounds b)
        {
            float low = b.min.y; var m = Matrix4x4.identity; m.m01 = ASIDE; m.m03 = -ASIDE * low; m.m11 = 0; m.m13 = low; m.m21 = BEHIND; m.m23 = -BEHIND * low; return m;
        }

        // Step U834: where to look from, so that the thing and its shadow just fill the picture: by its own corners, not by the box round it
        static Vector3 Stand(Mesh mesh, Bounds b, Quaternion rot, Matrix4x4 shade, bool steady, bool boxed, bool floor)
        {
            const float FULL = .95f; float tan = Mathf.Tan(FIELD * .5f * Mathf.Deg2Rad) * FULL; var back = Quaternion.Inverse(rot); Vector3[] all = mesh.isReadable && !steady && !boxed ? mesh.vertices : null; if (all != null && Draws.Green(mesh) is Mesh twigs) { int n = all.Length; var more = twigs.vertices; System.Array.Resize(ref all, n + more.Length); more.CopyTo(all, n); }
            if (steady) { all = new Vector3[32]; float wide = Mathf.Max(b.extents.x, b.extents.z); for (int k = 0; k < 32; k++) all[k] = new Vector3(b.center.x + wide * Mathf.Cos(k * Mathf.PI / 8), k < 16 ? b.min.y : b.max.y, b.center.z + wide * Mathf.Sin(k * Mathf.PI / 8)); }
            if (all == null || all.Length == 0) { all = new Vector3[8]; for (int k = 0; k < 8; k++) all[k] = b.center + Vector3.Scale(b.extents, new Vector3((k & 1) * 2 - 1, (k >> 1 & 1) * 2 - 1, (k >> 2) * 2 - 1)); }
            // a corner at x, z of the view is inside when |x − cx| ≤ (z − cz) tan: the four edges of the picture, each pushed out to the farthest corner
            float right = -1e9f, left = -1e9f, up = -1e9f, under = -1e9f;
            for (int k = 0; k < all.Length; k++)
                for (int s = 0; s < 2; s++)
                {
                    var p = back * ((s == 0 ? all[k] : shade.MultiplyPoint3x4(all[k])) - b.center); float t = p.z * tan;
                    right = Mathf.Max(right, p.x - t); left = Mathf.Max(left, -p.x - t); up = Mathf.Max(up, p.y - t); under = Mathf.Max(under, -p.y - t);
                }
            float away = Mathf.Max(right + left, up + under) * .5f / tan;
            return b.center + rot * new Vector3((right - left) * .5f, floor ? away * tan - under : (up - under) * .5f, -away);
        }

        // the materials of the pictures: painted as the island's houses are, laid on by Core/Cladding, or in plain colours
        public static Material Paint(Texture surface, bool clad)
        {
            var shader = Shader.Find("TerraMir/Preview"); if (shader == null) { Debug.LogError("TerraMir: the Preview shader is missing"); return null; }
            var m = new Material(shader); if (surface != null) { m.mainTexture = surface; m.SetFloat("_Clad", clad ? 1 : 0); } return m;
        }

        public void Destroy()
        {
            Empty(); all.Remove(this); if (dark != null) UnityEngine.Object.Destroy(dark); dark = null;
        }
    }
}
