// Step U1265: what of the jam (Core/Jamlife) is not one of the scene's models: the jam in the pan with its ripples and streaks (Core/Jamsurface), the glass of the jars, the fire under the pan and the steam over it.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    // the clear glass of a jar: its far side, then the near one
    sealed class Jarglass
    {
        Mesh near, far; Material clear; bool none;
        public void Draw(Matrix4x4 at)
        {
            if (none) return; if (clear == null) { var jar = Shader.Find("TerraMir/Jar"); near = jar == null ? null : Blown(false); far = near == null ? null : Blown(true); if (far == null) { none = true; return; } clear = new Material(jar) { hideFlags = HideFlags.HideAndDontSave }; } clear.renderQueue = 3060; Draws.One(far, at, clear, 0, null, 0, null, ShadowCastingMode.Off, false); Draws.One(near, at, clear, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
        static Mesh Blown(bool inner)
        {
            var p = new List<double>(); var q = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape("own_jm_glass", p, q, c, t); if (p.Count == 0) return null; float s = inner ? -1 : 1; var pos = new List<Vector3>(); var nor = new List<Vector3>(); for (int k = 0; k < p.Count; k += 3) { pos.Add(new Vector3((float)p[k], (float)p[k + 1], -(float)p[k + 2])); nor.Add(new Vector3((float)q[k], (float)q[k + 1], -(float)q[k + 2]) * s); }
            if (!inner) for (int k = 0; k < t.Count; k += 3) { int a = t[k + 1]; t[k + 1] = t[k + 2]; t[k + 2] = a; } var m = new Mesh { name = inner ? "Jar within" : "Jar", hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(pos); m.SetNormals(nor); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
        }
        public void Destroy() { foreach (var o in new Object[] { near, far, clear }) if (o != null) Object.Destroy(o); near = far = null; clear = null; }
    }

    sealed class JamView
    {
        readonly float[] at = new float[Jamsurface.CORNERS * 3], normal = new float[Jamsurface.CORNERS * 3], place = new float[Jamsurface.CORNERS * 2]; readonly Vector3[] v = new Vector3[Jamsurface.CORNERS], n = new Vector3[Jamsurface.CORNERS]; readonly Vector2[] w = new Vector2[Jamsurface.CORNERS]; readonly Jarglass jars = new Jarglass(); Mesh sheet; Material jam; Texture2D picture; int has = -1;

        public void Draw(Jamlife life)
        {
            if (!life.On) { has = -1; return; } var p = life.Play; var home = Boatcloth.ThreeM(life.Home); const float WIDE = (float)Herds.JAMPAN; float top = (float)(Herds.JAMFLOOR + .012 + .050 * p.Level);
            if (jam == null) { var glaze = Shader.Find("TerraMir/Glaze"); if (glaze == null) return; jam = new Material(glaze) { hideFlags = HideFlags.HideAndDontSave }; sheet = new Mesh { name = "Jam in the pan", hideFlags = HideFlags.HideAndDontSave }; sheet.MarkDynamic(); }
            if (p.St != "pour" && p.St != "sugar" || p.Level > .12)
            {
                int now = p.Kind * 10000 + (int)(p.Juice * 12) * 100 + (int)(p.Done * 24); if (now != has) { has = now; var px = Jamsurface.Paint(p.Jam, p.Juice, p.Done, Jamsurface.SIDE); if (picture == null) picture = new Texture2D(Jamsurface.SIDE, Jamsurface.SIDE, TextureFormat.RGBA32, true) { name = "Jam", hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; var c = new Color32[px.Length / 4]; for (int k = 0; k < c.Length; k++) c[k] = new Color32(px[k * 4], px[k * 4 + 1], px[k * 4 + 2], px[k * 4 + 3]); picture.SetPixels32(c); picture.Apply(true, false); jam.SetTexture("_MainTex", picture); }
                Jamsurface.Form(p, Time.time, life.Reduced, at, normal, place); for (int k = 0; k < v.Length; k++) { v[k] = new Vector3(at[k * 3], at[k * 3 + 1], -at[k * 3 + 2]); n[k] = new Vector3(normal[k * 3], normal[k * 3 + 1], -normal[k * 3 + 2]); w[k] = new Vector2(place[k * 2], place[k * 2 + 1]); } sheet.vertices = v; sheet.normals = n; sheet.uv = w;
                if (sheet.triangles.Length == 0) { var t = Jamsurface.Faces(); for (int k = 0; k < t.Length; k += 3) { int b = t[k + 1]; t[k + 1] = t[k + 2]; t[k + 2] = b; } sheet.triangles = t; sheet.bounds = new Bounds(Vector3.zero, new Vector3(2.1f, .5f, 2.1f)); } float wide = WIDE * (float)(.94 + .06 * Mathf.Clamp01((top - (float)Herds.JAMFLOOR) / .06f)) * .985f; jam.SetFloat("_Sheen", .7f); jam.SetFloat("_Heat", 0);
                Draws.One(sheet, home * Matrix4x4.TRS(LandView.ToWorld(0, top, Jamlife.PANV), Quaternion.identity, new Vector3(wide, WIDE * .8f, wide)), jam, 0, null, 0, null, ShadowCastingMode.Off, true);
            }
            Glass(home); if (Draws.Flames != null) { float hot = (float)life.Fire, t = Time.time; for (int k = 0; k < 7; k++) { float a = k * 1.0472f + .25f, r = k == 0 ? 0 : .098f, flick = life.Reduced ? 1 : 1 + .16f * Mathf.Sin(t * (6.1f + k) + k * 2.1f); Draws.Flames.Burn(home.MultiplyPoint3x4(LandView.ToWorld(r * Mathf.Cos(a), .034, Jamlife.PANV + r * Mathf.Sin(a))), .088f * (.7f + .3f * hot), .105f * (.5f + .5f * hot) * flick, true); } }
            float fumes = (float)life.Steam; if (fumes > .02f && Draws.Puffs != null) for (int k = 0; k < 9; k++) { float t = Mathf.Repeat(Time.time * .30f + k / 9f, 1), a = k * 2.4f, r = WIDE * .62f * Mathf.Sqrt((k + .5f) / 9), sway = Mathf.Sin(Time.time * .9f + k * 1.7f) * .022f * t; var q = home.MultiplyPoint3x4(LandView.ToWorld(r * Mathf.Cos(a) + sway, top + .01f + .24f * t, Jamlife.PANV + r * Mathf.Sin(a) * .8f - .03f * t)); Draws.Puffs.Soft(q.x, q.y, -q.z, .016f + .045f * t, t, new Color(.97f, .96f, .95f), .17f * fumes * Mathf.Min(1, t * 5) * (1 - t), 1400 + k); }
        }
        void Glass(Matrix4x4 home) { for (int k = 0; k < Jamming.JARS; k++) jars.Draw(home * Matrix4x4.Translate(LandView.ToWorld(Jamlife.JARU[k], Herds.JAMBOARD, Jamlife.JARV))); }
        public void Destroy() { jars.Destroy(); foreach (var o in new Object[] { sheet, jam, picture }) if (o != null) Object.Destroy(o); }
    }
}
