// Step U996: the picture with the grain of the animals' coats (Core/Pelts), one for all, for Shaders/Pelt.cginc. Laid before the first of them is shaped.
using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    public static class PeltView
    {
        static Texture2D grain; static readonly int Id = Shader.PropertyToID("_Pelts");
        public static void Lay()
        {
            if (grain == null)
            {
                var from = Pelts.Grain(); var px = new Color32[Pelts.SIDE * Pelts.SIDE]; for (int k = 0; k < px.Length; k++) px[k] = new Color32(from[k * 4], from[k * 4 + 1], from[k * 4 + 2], 255);
                grain = new Texture2D(Pelts.SIDE, Pelts.SIDE, TextureFormat.RGBA32, true, true) { name = "Pelts", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Trilinear }; grain.SetPixels32(px); grain.Apply(true, true);
            }
            Shader.SetGlobalTexture(Id, grain);
        }
    }
}
