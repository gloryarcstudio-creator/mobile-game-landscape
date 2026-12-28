// Step U1015: the picture of a blossom and a leaf (Core/Corollas), and the golden trees' trumpets drawn with it (Core/GoldenTrees says where they are).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class CorollaView
    {
        static Texture2D picture;
        public static Texture2D Picture
        {
            get
            {
                if (picture != null) return picture; var from = Corollas.Picture(); var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]);
                picture = new Texture2D(Corollas.SIDE * 2, Corollas.SIDE, TextureFormat.RGBA32, true, true) { name = "Corolla", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; picture.SetPixels32(px); picture.Apply(true, true); return picture;
            }
        }

        Material mat; Mesh bunch; bool none;
        // false: they are to be drawn as they were
        public bool Draw(Matrix4x4[] at, int n)
        {
            if (none) return false; if (mat == null) { var shader = Shader.Find("TerraMir/Foliage"); if (shader == null) { none = true; return false; } mat = new Material(shader) { enableInstancing = true }; mat.SetTexture("_Corolla", Picture); bunch = Bunch(); }
            Draws.Instanced(bunch, 0, mat, at, n, null, ShadowCastingMode.Off, true); return true;
        }

        static Mesh Bunch()
        {
            Corollas.Bunch(out var pos, out var nor, out var col, out var uv, out var tri); var m = BuildingView.Made(Blooms.IPE, pos, nor, col, tri, QualitySettings.activeColorSpace == ColorSpace.Gamma);
            var card = new List<Vector4>(); for (int k = 0; k + 1 < uv.Count; k += 2) card.Add(new Vector4((float)uv[k], (float)uv[k + 1], Corollas.CARD, 0)); m.SetUVs(1, card); return m;
        }
    }
}
