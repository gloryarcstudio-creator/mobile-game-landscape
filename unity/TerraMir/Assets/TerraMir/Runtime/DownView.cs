// Step U1013: draws the dandelions' clocks and what flies off them as pictures that face the camera (Core/Downs, Shaders/Down).
using System.Collections.Generic;
using TerraMir.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace TerraMir
{
    sealed class DownView
    {
        Material mat; Mesh clock, seed; Texture2D picture; bool none; readonly Matrix4x4[] at = new Matrix4x4[Dandelions.N];

        // the part's own places, in the engine's world; false: it is to be drawn as it is
        public bool Draw(string mesh, Matrix4x4[] own, int n)
        {
            var cam = Camera.main; if (none || cam == null || !Downs.Is(mesh)) return false; if (mat == null && !Make()) { none = true; return false; }
            bool head = mesh == Blooms.CLOCK; var turn = cam.transform.rotation; float t = Time.time; n = Mathf.Min(n, at.Length);
            for (int k = 0; k < n; k++)
            {
                var m = own[k]; float size = new Vector3(m.m00, m.m10, m.m20).magnitude; var middle = m.MultiplyPoint3x4(new Vector3(0, head ? (float)Blooms.TOP : (float)Downs.UP, 0)); float roll = head ? Mathf.Repeat(m.m03 * 57 + m.m23 * 31, 360) : 14 * Mathf.Sin(t * 1.1f + k * 1.7f);
                at[k] = Matrix4x4.TRS(middle, turn * Quaternion.AngleAxis(roll, Vector3.forward), Vector3.one * (size * (float)(head ? Downs.CLOCK : Downs.SEED)));
            }
            Draws.Instanced(head ? clock : seed, 0, mat, at, n, null, ShadowCastingMode.Off, false); return true;
        }

        bool Make()
        {
            var shader = Shader.Find("TerraMir/Down"); if (shader == null) return false; var from = Downs.Picture(); var px = new Color32[from.Length / 4]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], from[k * 4 + 3]);
            picture = new Texture2D(Downs.SIDE * 2, Downs.SIDE, TextureFormat.RGBA32, true, true) { name = "Down", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear }; picture.SetPixels32(px); picture.Apply(true, true);
            mat = new Material(shader) { enableInstancing = true, mainTexture = picture }; clock = Square(Blooms.CLOCK, 0); seed = Square(Blooms.SEED, .5f); return true;
        }

        // two by two, with its half of the picture; it has the name of the page's mesh, by which the notebook knows it
        static Mesh Square(string name, float half)
        {
            var m = new Mesh { name = name }; m.SetVertices(new List<Vector3> { new Vector3(-1, -1, 0), new Vector3(1, -1, 0), new Vector3(1, 1, 0), new Vector3(-1, 1, 0) }); m.SetUVs(0, new List<Vector4> { new Vector4(half, 0, 0, 0), new Vector4(half + .5f, 0, 0, 0), new Vector4(half + .5f, 1, 0, 0), new Vector4(half, 1, 0, 0) }); m.SetTriangles(new List<int> { 0, 2, 1, 0, 3, 2 }, 0); m.RecalculateBounds(); return m;
        }
    }
}
