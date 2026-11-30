// Import settings for the pictures exported from the prototype. The twig atlas and the leaf surface are data
// for the foliage shader (three.js used them without colour conversion), so they are imported as linear,
// uncompressed textures: the twig cards clamped at the edges, the leaf surface repeating.
using UnityEditor;
using UnityEngine;

namespace TerraMir.Setup
{
    sealed class TerraMirTextures : AssetPostprocessor
    {
        public override uint GetVersion() => 1;

        void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').Contains("/Resources/TerraMir/Textures/")) return;
            string name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (name != "twig" && name != "leaf") return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = false;
            ti.mipmapEnabled = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.wrapMode = name == "leaf" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.filterMode = FilterMode.Trilinear;
            ti.alphaSource = name == "twig" ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
            ti.alphaIsTransparency = name == "twig";
        }
    }
}
