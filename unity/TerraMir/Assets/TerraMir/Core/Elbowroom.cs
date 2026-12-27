// Step U970: a tree, a bush or a stone stands a little beside the middle of its cell, by chance on any side. Next to a building that was too near: the stones of Glory's headland are nearly as wide as two
// cells and stuck out of a house through its roof, crowns stood in the walls. Next to a wall they stand on the far side of their cell, unless the next cell is lower, a way or built on as well.
using System;

namespace TerraMir.Core
{
    public static class Elbowroom
    {
        public const double FAR = .30, SOME = .18, LITTLE = .06;      // how far from the middle, away from a wall: where there is room, where there is none, and with only the corner of a building beside it

        // off: by how much it would stand beside the middle of the cell; the answer is where it does
        public static double X(LandShape land, int i, int j, double off) => land.Roomy ? Along(land, i, j, 1, 0, off) : off;
        public static double Z(LandShape land, int i, int j, double off) => land.Roomy ? Along(land, i, j, 0, 1, off) : off;

        // is there a wall in one of the eight cells round it
        public static bool Beside(LandShape land, int i, int j) { for (int k = 0; k < 9; k++) if (k != 4 && Wall(land, i + k % 3 - 1, j + k / 3 - 1)) return true; return false; }

        // step U977: does something so wide reach over a wall's cell
        public static bool Touches(LandShape land, double x, double z, double reach)
        {
            for (int k = 0; k < 8; k++) if (Wall(land, (int)Math.Floor(x + Math.Cos(k * Math.PI / 4) * reach), (int)Math.Floor(z + Math.Sin(k * Math.PI / 4) * reach))) return true; return false;
        }

        static double Along(LandShape land, int i, int j, int di, int dj, double off)
        {
            bool before = Wall(land, i - di, j - dj), after = Wall(land, i + di, j + dj); if (before && after) return 0;
            bool nearBefore = Wall(land, i - di - dj, j - dj - di) || Wall(land, i - di + dj, j - dj + di), nearAfter = Wall(land, i + di - dj, j + dj - di) || Wall(land, i + di + dj, j + dj + di);
            if (before) return Math.Max(off, !nearAfter && Room(land, i, j, i + di, j + dj) ? FAR : SOME);
            if (after) return Math.Min(off, !nearBefore && Room(land, i, j, i - di, j - dj) ? -FAR : -SOME);
            if (nearBefore) off = Math.Max(off, nearAfter ? -LITTLE : LITTLE); if (nearAfter) off = Math.Min(off, nearBefore ? LITTLE : -LITTLE); return off;
        }

        static bool Wall(LandShape land, int i, int j) { if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); return land.Bld[c] != 0 || land.NeighbourAt(c); }
        static bool Room(LandShape land, int i, int j, int i2, int j2)
        {
            if (!land.Inb(i2, j2)) return false; int a = land.Idx(i, j), b = land.Idx(i2, j2);
            return land.Heights[b] >= 2 && Math.Abs(land.Lvl(a) - land.Lvl(b)) < .01 && land.Path[b] == 0 && land.StairCell[b] == 0 && land.BridgeAt[b] == 0 && land.BridgeEnd[b] == 0;
        }
    }
}
