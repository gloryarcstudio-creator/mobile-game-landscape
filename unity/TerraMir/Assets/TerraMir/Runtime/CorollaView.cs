// Step U1015: the picture of a blossom and a leaf (Core/Corollas), and the golden trees' trumpets drawn with it (Core/GoldenTrees says where they are).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class CorollaView
    {
        Material mat; Mesh bunch; bool none;
        // false: they are to be drawn as they were
        public bool Draw(Matrix4x4[] at, int n)
        {
            if (none) return false; if (mat == null) { var shader = Shader.Find("TerraMir/Foliage"); if (shader == null) { none = true; return false; } mat = new Material(shader) { enableInstancing = true }; mat.SetTexture("_Corolla", Paints.Of("Corolla")); bunch = Bunch(); }
            Draws.Instanced(bunch, 0, mat, at, n, null, ShadowCastingMode.Off, true); return true;
        }

        static Mesh Bunch()
        {
            Corollas.Bunch(out var pos, out var nor, out var col, out var uv, out var tri); var m = BuildingView.Made(Blooms.IPE, pos, nor, col, tri, QualitySettings.activeColorSpace == ColorSpace.Gamma);
            var card = new List<Vector4>(); for (int k = 0; k + 1 < uv.Count; k += 2) card.Add(new Vector4((float)uv[k], (float)uv[k + 1], Corollas.CARD, 0)); m.SetUVs(1, card); return m;
        }
    }
}
