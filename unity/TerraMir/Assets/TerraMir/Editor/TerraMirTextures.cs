// Import settings for the pictures exported from the prototype. The twig atlas and the leaf surface are data
// for the foliage shader (three.js used them without colour conversion), so they are imported as linear,
// uncompressed textures: the twig cards clamped at the edges, the leaf surface repeating.
using UnityEditor;
using UnityEngine;

namespace TerraMir.Setup
{
    sealed class TerraMirTextures : AssetPostprocessor
    {
        public override uint GetVersion() => 6;

        // step U735: the icons and the sign are written into the package as they are, the picture at the start is a sprite
        void Branded(TextureImporter t)
        {
            bool start = assetPath.EndsWith("start.png"); t.textureType = start ? TextureImporterType.Sprite : TextureImporterType.Default; if (start) t.spriteImportMode = SpriteImportMode.Single;
            t.sRGBTexture = true; t.mipmapEnabled = false; t.npotScale = TextureImporterNPOTScale.None; t.maxTextureSize = 2048; t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear; t.isReadable = !start;
            t.alphaSource = start ? TextureImporterAlphaSource.None : TextureImporterAlphaSource.FromInput; t.alphaIsTransparency = !start; t.textureCompression = start ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        }

        void OnPreprocessTexture()
        {
            if (assetPath.Replace('\\', '/').StartsWith(Brand.Dir)) { Branded((TextureImporter)assetImporter); return; }
            if (!assetPath.Replace('\\', '/').Contains("/Resources/TerraMir/Textures/")) return;
            string name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            if (name.StartsWith("Living"))
            {
                var living = (TextureImporter)assetImporter;
                living.textureType = TextureImporterType.Default;
                living.sRGBTexture = true;
                living.mipmapEnabled = true;
                living.filterMode = FilterMode.Trilinear;
                living.wrapMode = TextureWrapMode.Repeat;
                living.anisoLevel = 4;
                living.maxTextureSize = 1024;
                living.alphaSource = TextureImporterAlphaSource.None;
                living.textureCompression = TextureImporterCompression.CompressedHQ;
                return;
            }
            if (name.StartsWith("Headland") || name == "VillageSurfaces" || name == "VillageCladding" || name == "VillageCanopy" || name == "Lanes")   // Lanes: step U857, the kinds of path
            {
                bool leaves = name == "HeadlandBough";
                var painted = (TextureImporter)assetImporter;
                painted.textureType = TextureImporterType.Default;
                painted.sRGBTexture = name != "HeadlandWater";
                painted.mipmapEnabled = true;
                painted.anisoLevel = leaves ? 2 : 8;
                painted.filterMode = FilterMode.Trilinear;
                painted.wrapMode = leaves || name == "VillageSurfaces" || name == "VillageCladding" || name == "Lanes" ? TextureWrapMode.Clamp : TextureWrapMode.Repeat;
                painted.alphaSource = leaves ? TextureImporterAlphaSource.FromInput : TextureImporterAlphaSource.None;
                painted.alphaIsTransparency = leaves;
                painted.mipMapsPreserveCoverage = leaves;
                if (leaves) painted.alphaTestReferenceValue = .4f;
                painted.maxTextureSize = name == "VillageSurfaces" ? 4096 : name == "VillageCladding" ? 2048 : name == "Lanes" ? 1024 : 512;
                return;
            }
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
            ti.mipMapsPreserveCoverage = name == "twig";
            if (name == "twig") ti.alphaTestReferenceValue = .38f;
        }
    }
}
