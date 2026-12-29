// Step U1117 (Core/Shades): the solid models of the scenes have shadows, though the page draws them without.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    public static partial class Draws
    {
        static readonly Dictionary<Mesh, bool> shady = new Dictionary<Mesh, bool>();
        public static bool Shading;            // from revision 455 of the island (NotebookView)
        const string MODEL = "Building ";
        // whether a model that the page draws without a shadow is one of those that should have one
        static bool Shady(Mesh mesh, Material mat, ShadowCastingMode cast, bool receive)
        {
            if (cast != ShadowCastingMode.Off || !receive || !Shading || mesh == null || mat == null || mat.renderQueue >= 3000) return false;
            if (!shady.TryGetValue(mesh, out bool one)) { string n = mesh.name; shady[mesh] = one = n.StartsWith(MODEL, System.StringComparison.Ordinal) && Shades.Casts(n.Substring(MODEL.Length)); } return one;
        }
        static bool Large(Mesh mesh, in Matrix4x4 at)
        {
            var b = mesh.bounds; float round = b.extents.magnitude, a = at.m00 * at.m00 + at.m10 * at.m10 + at.m20 * at.m20; if (a * round * round < Shades.LEAST * Shades.LEAST || at.m13 < LandShape.WATER - Shades.UNDER) return false;
            if (looked != Time.frameCount) Aim(); return all || Points(at, b.center, round) >= Shades.POINTS;
        }
        static ShadowCastingMode Shade(Mesh mesh, Material mat, in Matrix4x4 at, ShadowCastingMode cast, bool receive) => Shady(mesh, mat, cast, receive) && Large(mesh, at) ? ShadowCastingMode.On : cast;
        static ShadowCastingMode Shade(Mesh mesh, Material mat, Matrix4x4[] at, int n, ShadowCastingMode cast, bool receive) { if (Shady(mesh, mat, cast, receive)) for (int k = 0; k < n; k++) if (Large(mesh, at[k])) return ShadowCastingMode.On; return cast; }
        static ShadowCastingMode Shade(Mesh mesh, Material mat, List<Matrix4x4> at, ShadowCastingMode cast, bool receive) { if (Shady(mesh, mat, cast, receive)) for (int k = 0; k < at.Count; k++) if (Large(mesh, at[k])) return ShadowCastingMode.On; return cast; }
    }
}
