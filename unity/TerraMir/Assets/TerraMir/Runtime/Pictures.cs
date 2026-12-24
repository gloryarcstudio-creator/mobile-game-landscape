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
        public const int SIZE = 128; readonly int side;
        readonly Dictionary<string, RenderTexture> done = new Dictionary<string, RenderTexture>();
        readonly List<string> asked = new List<string>();
        readonly Func<string, (Mesh mesh, Material mat)> what; readonly float turn, down; RenderTexture sheet;
        public Pictures(Func<string, (Mesh mesh, Material mat)> what, float turn = 150, float down = 24, int side = SIZE) { this.side = side; this.what = what; this.turn = turn; this.down = down; }   // turn: from which side; down: how much from above, degrees; side: how many points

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

        // step U498: a phone can drop render textures' contents while the game sits in the background, so the pictures are drawn again when it comes back
        public void Again() { foreach (var p in done) if (p.Value != null && !asked.Contains(p.Key)) asked.Add(p.Key); }

        public void Update()
        {
            for (int n = 0; n < 3 && asked.Count > 0; n++)
            {
                string key = asked[0]; asked.RemoveAt(0);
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
            var rot = Quaternion.Euler(down, turn, 0);
            // step U671: as near as the thing's own corners allow (before, the ball round it left it half as large)
            Vector3 lo = Vector3.one * 1e9f, hi = -lo; var back = Quaternion.Inverse(rot);
            for (int k = 0; k < 8; k++) { var c = back * Vector3.Scale(bounds.extents, new Vector3((k & 1) * 2 - 1, (k >> 1 & 1) * 2 - 1, (k >> 2) * 2 - 1)); lo = Vector3.Min(lo, c); hi = Vector3.Max(hi, c); }
            var pos = bounds.center - rot * Vector3.forward * (Mathf.Max(hi.x, hi.y) * .92f / Mathf.Tan(15 * Mathf.Deg2Rad) + hi.z * .5f);
            var view = Matrix4x4.TRS(pos, rot, new Vector3(1, 1, -1)).inverse;
            var proj = Matrix4x4.Perspective(30, 1, r * .1f, r * 12 + 10);
            var cmd = new CommandBuffer { name = "TerraMir preview" };
            cmd.SetRenderTarget(sheet);
            cmd.ClearRenderTarget(true, true, new Color(0, 0, 0, 0));
            cmd.SetViewProjectionMatrices(view, proj);
            cmd.DrawMesh(mesh, Matrix4x4.identity, mat, 0, 0);
            Graphics.ExecuteCommandBuffer(cmd);
            cmd.Release();
            var rt = new RenderTexture(side, side, 0, RenderTextureFormat.ARGB32) { name = "Preview " + key };
            rt.Create(); var was = RenderTexture.active; Graphics.Blit(sheet, rt); RenderTexture.active = was;
            return rt;
        }

        // the materials of the pictures: painted as the island's houses are, laid on by Core/Cladding, or in plain colours
        public static Material Paint(Texture surface, bool clad)
        {
            var shader = Shader.Find("TerraMir/Preview"); if (shader == null) { Debug.LogError("TerraMir: the Preview shader is missing"); return null; }
            var m = new Material(shader); if (surface != null) { m.mainTexture = surface; m.SetFloat("_Clad", clad ? 1 : 0); } return m;
        }

        public void Destroy()
        {
            foreach (var p in done.Values) if (p != null) { p.Release(); UnityEngine.Object.Destroy(p); }
            done.Clear(); asked.Clear(); if (sheet != null) { sheet.Release(); UnityEngine.Object.Destroy(sheet); sheet = null; }
        }
    }
}
