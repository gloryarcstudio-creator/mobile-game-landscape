// Step U1013: draws the dandelions' clocks and what flies off them as pictures that face the camera (Core/Downs, Shaders/Down). Step U1096: what the goldfinches pull out of the thistles too, under its own name.
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class DownView
    {
        Material mat; Mesh clock, seed, thistle; Texture2D picture; bool none; readonly Matrix4x4[] at = new Matrix4x4[Dandelions.N];

        public const string THISTLE = "goldfinch_down";
        // the part's own places, in the engine's world; false: it is to be drawn as it is
        public bool Draw(string mesh, Matrix4x4[] own, int n)
        {
            var cam = Camera.main; if (none || cam == null || !Downs.Is(mesh) && mesh != THISTLE) return false; if (mat == null && !Make()) { none = true; return false; }
            bool head = mesh == Blooms.CLOCK; var turn = cam.transform.rotation; float t = Time.time; n = Mathf.Min(n, at.Length);
            for (int k = 0; k < n; k++)
            {
                var m = own[k]; float size = new Vector3(m.m00, m.m10, m.m20).magnitude; var middle = m.MultiplyPoint3x4(new Vector3(0, head ? (float)Blooms.TOP : (float)Downs.UP, 0)); float roll = head ? Mathf.Repeat(m.m03 * 57 + m.m23 * 31, 360) : 14 * Mathf.Sin(t * 1.1f + k * 1.7f);
                at[k] = Matrix4x4.TRS(middle, turn * Quaternion.AngleAxis(roll, Vector3.forward), Vector3.one * (size * (float)(head ? Downs.CLOCK : Downs.SEED)));
            }
            Draws.Instanced(head ? clock : mesh == THISTLE ? thistle : seed, 0, mat, at, n, null, ShadowCastingMode.Off, false); return true;
        }

        bool Make()
        {
            var shader = Shader.Find("TerraMir/Down"); if (shader == null) return false; picture = Paints.Of("Down");
            mat = new Material(shader) { enableInstancing = true, mainTexture = picture }; clock = Square(Blooms.CLOCK, 0); seed = Square(Blooms.SEED, .5f); thistle = Square(THISTLE, .5f); return true;
        }

        // two by two, with its half of the picture; it has the name of the page's mesh, by which the notebook knows it
        static Mesh Square(string name, float half)
        {
            var m = new Mesh { name = name }; m.SetVertices(new List<Vector3> { new Vector3(-1, -1, 0), new Vector3(1, -1, 0), new Vector3(1, 1, 0), new Vector3(-1, 1, 0) }); m.SetUVs(0, new List<Vector4> { new Vector4(half, 0, 0, 0), new Vector4(half + .5f, 0, 0, 0), new Vector4(half + .5f, 1, 0, 0), new Vector4(half, 1, 0, 0) }); m.SetTriangles(new List<int> { 0, 2, 1, 0, 3, 2 }, 0); m.RecalculateBounds(); return m;
        }
    }
}
