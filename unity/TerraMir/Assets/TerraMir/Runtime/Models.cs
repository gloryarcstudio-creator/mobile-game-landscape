using TerraMir.Core;
using UnityEngine;

namespace TerraMir
{
    // Step U863: Resources/TerraMir/meshes.bytes, asked for by eight views when the scene is put together, is read once and let go in the first frame (PaceView).
    public static class Models
    {
        static MeshSet all;
        // null: the file is missing
        public static MeshSet All() { if (all != null) return all; var file = Resources.Load<TextAsset>("TerraMir/meshes"); return file == null ? null : all = MeshSet.Read(file.bytes); }
        public static void Forget() => all = null;
    }
}
