// Step U918: the ground is made level under a decoration. A decoration stands level at the height of its cell, but the ground there is level only far from an edge: beside a terrace the bank comes half a cell into it, and
// round Glory's headland the ground has a shape of its own. In a dense village more than half of all decorations were half buried in a bank or had a corner in the air. Under each of them the ground now lies as
// high as the cell, and the bank stands steep at the edge of the cell, where its neighbour begins. The ways, the animals and the grass ask LandShape.SampleY and find the same ground.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Pads
    {
        public const double HALF = .36;                 // so far from the middle of the cell it is level: just over two and a half squares of the net (LandSurface.S = 7), so the bank is one square wide
        readonly LandShape land; readonly bool[] on; int seen = -1;
        public readonly List<int> Changed = new List<int>();        // the cells whose ground is another one since the last look
        public Pads(LandShape land) { this.land = land; on = new bool[land.N]; }
        public bool this[int c] => on[c];

        // those by the water stand on piles or lie on the beach as it is
        bool Wants(int c) => land.Obj[c] >= 10 && !Decor.Shore(land.Obj[c]) && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.BridgeEnd[c] == 0;

        // after a decoration has been set up, moved or taken away; true: some ground is to be drawn anew
        public bool Look()
        {
            if (seen == land.ObjVersion) return false; seen = land.ObjVersion; Changed.Clear(); for (int c = 0; c < on.Length; c++) { bool want = Wants(c); if (want != on[c]) { on[c] = want; Changed.Add(c); } } return Changed.Count > 0;
        }

        static double Edge(double off) { off = Math.Abs(off); if (off <= HALF) return 1; double k = Math.Max(0, (.5 - off) / (.5 - HALF)); return k * k * (3 - 2 * k); }
        // two that stand side by side on one level have one ground, without a bank between them
        bool Joins(int i, int j, double flat) => land.Inb(i, j) && on[land.Idx(i, j)] && land.CurY[land.Idx(i, j)] == flat;

        // the ground at a point of the map, y without the pads; layer: the same in levels
        public double Level(double x, double z, double y, ref double layer)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return y; int c = land.Idx(i, j); if (!on[c]) return y; double dx = x - i - .5, dz = z - j - .5, flat = land.CurY[c], a = Edge(dx), b = Edge(dz), k;
            int u = i + (dx < 0 ? -1 : 1), v = j + (dz < 0 ? -1 : 1); bool beside = Joins(u, j, flat), before = Joins(i, v, flat); k = beside && before ? Joins(u, v, flat) ? 1 : Math.Max(a, b) : beside ? b : before ? a : Math.Min(a, b);
            layer += (flat / LandShape.STEP - layer) * k; return y + (flat - y) * k;
        }
    }
}
