// Draws the moon that lies on the sea, and its path (step U798: Core/Moonlight, Shaders/Moonlight), for EveningView.
using System;
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public static class MoonSea
    {
        static readonly int SizeId = Shader.PropertyToID("_Size"), ColorId = Shader.PropertyToID("_Color"), GlowId = Shader.PropertyToID("_Glow"); static Material mat; static Mesh mesh; static Texture2D picture; static byte[] px; static bool none;
        static readonly List<Vector3> v = new List<Vector3>(); static readonly List<Vector2> uv = new List<Vector2>();

        public static bool Ready
        {
            get
            {
                if (mat != null && mesh != null && picture != null) return true; if (none) return false; var shader = Shader.Find("TerraMir/Moonlight"); if (shader == null) { none = true; return false; }
                mat = new Material(shader) { renderQueue = 3002 }; mesh = new Mesh { name = "Lap of the moon" }; mesh.MarkDynamic(); picture = new Texture2D(Moonlight.SIDE, Moonlight.SIDE, TextureFormat.RGBA32, false, true) { name = "Moon", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; px = new byte[Moonlight.SIDE * Moonlight.SIDE * 4]; mat.SetTexture("_Moon", picture); return true;
            }
        }
        public static void Paint(Action<double, double, double[]> pixel) { Moonlight.Draw(pixel, px); picture.LoadRawTextureData(px); picture.Apply(false); }

        public static void Draw(MoonPath mp)
        {
            if (mp.K < .01 || mp.Count == 0 && !mp.On) return; Moonlight.Strip(mp.High, mp.Steep, mp.Far, mp.Low, out double across, out double along, out double beyond, out double toward, out double wide);
            v.Clear(); uv.Clear(); double tx = -mp.WayX, tz = -mp.WayZ, sx = -tz, sz = tx, y = LandShape.WATER + .035; for (int k = 0; k < 4; k++) { double e = k % 2 == 0 ? -wide : wide, s = k < 2 ? -beyond : toward; v.Add(LandView.ToWorld(mp.At[0] + tx * s + sx * e, y, mp.At[2] + tz * s + sz * e)); uv.Add(new Vector2((float)e, (float)s)); }
            mesh.Clear(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(new[] { 0, 1, 2, 1, 3, 2 }, 0); mesh.RecalculateBounds(); double full = .5 - .5 * Math.Cos(mp.Ph / 8.0 * 6.283);
            mat.SetVector(SizeId, new Vector4((float)across, (float)along, (float)toward, 0)); mat.SetVector(ColorId, new Vector4(1, .93f, .72f, (float)(mp.K * (.25 + .60 * full)))); mat.SetVector(GlowId, new Vector4((float)mp.GlR, (float)mp.GlG, (float)mp.GlB, (float)(mp.On ? mp.SpOp : 0)));
            Graphics.DrawMesh(mesh, Matrix4x4.identity, mat, 0, null, 0, null, ShadowCastingMode.Off, false);
        }
    }
}
