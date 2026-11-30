// The starting world, exported from the HTML5 prototype by unity/tools/export-world.js.
// Loaded with UnityEngine.JsonUtility in the runtime layer; this class stays free of Unity types.
using System;

namespace TerraMir.Core
{
    [Serializable]
    public class WorldData
    {
        public int version;      // prototype version the world was exported from
        public int w;            // cells along x (70)
        public int h;            // cells along z (130)
        public int[] heights;    // height level per cell, -4..14 (index = j*w + i)
        public int[] rock;       // 1 where bare rock shows through
        public int[] region;     // land number 0..8 (regionX in the prototype)
        public int[] open;       // 1 for each land 0..8 that is open (not under clouds) in a new game
        // Reference heights from the prototype's sampleY at fixed points: x, z, y repeated.
        // The edit-mode tests compare LandShape.SampleY with them.
        public double[] golden;
        public float camX, camZ, camYaw, camPitch, camDist;
    }
}
