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
            Shader.SetGlobalTexture(Id, Paints.Of("Pelts"));
        }
    }
}
