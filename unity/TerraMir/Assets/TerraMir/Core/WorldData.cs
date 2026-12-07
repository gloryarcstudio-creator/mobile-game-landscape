// The starting world, exported from the HTML5 prototype by unity/tools/export-world.js.
// Loaded with UnityEngine.JsonUtility in the runtime layer; this class stays free of Unity types.
using System;

namespace TerraMir.Core
{
    [Serializable]
    public sealed class NeighbourSite
    {
        public int i, j;
        public float angle;
        public string mesh;
    }

    [Serializable]
    public class WorldData
    {
        public int artRevision;
        public int[] previousCells, coastObjects;
        public NeighbourSite[] neighbourSites;
        public float[] headlandResidual;
        public int[] protectedCells;
        public int version;      // prototype version the world was exported from
        public int w;            // cells along x (70)
        public int h;            // cells along z (130)
        public int[] heights;    // height level per cell, -4..14 (index = j*w + i)
        public int[] rock;       // 1 where bare rock shows through
        public int[] region;     // land number 0..8 (regionX in the prototype)
        public int[] open;       // 1 for each land 0..8 that is open (not under clouds) in a new game
        public int[] baseH;      // the land before the player reshaped it (equals heights in a new game)
        public int[] rb, rc, rd; // 1 on the old-garden island, the east land and the far shore (regionB/C/D)
        public int found, foundC, foundD; // 1 when those are already uncovered
        // Cloud puffs from buildClouds(): x, y, z, size, phase, group, bank (7 numbers each);
        // landC: the centre x, z of each land 0..8 (LANDS[k].cx/cz), where its clouds part from.
        public double[] puffs, landC;
        // Objects (obj: trees, boulders, bushes...), paths (pathM) and buried caches (secret) as cell, value pairs;
        // only the cells that are set.
        public int[] obj, path, secret;
        // bld: cells under a building (building number + 1), as cell, value pairs
        public int[] bld;
        // Reference heights from the prototype's sampleY at fixed points: x, z, y repeated.
        // The edit-mode tests compare LandShape.SampleY with them.
        public double[] golden;
        // The prototype's own answers for the start world: hidden(c) and nearCoast73(c) per cell, and
        // earthCost73(a,b) for every pair of levels MINL..MAXL (row a, column b).
        public int[] goldenHidden, goldenNear, goldenCost;
        // Ground colours from the prototype's rebuild() at fixed vertices: vertex index, r, g, b (linear) repeated.
        public double[] goldenCol;
        public float camX, camZ, camYaw, camPitch, camDist;
    }
}
