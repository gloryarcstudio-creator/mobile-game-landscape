// The water lilies on the ponds (step U156), the prototype's updateLilies: every second it looks again for the cells of small
// enclosed ponds (pondCells: water at level 1 or below that does not reach the map's edge, 80 cells at most, out of the fog,
// without a bridge) whose water is still at level 1 (not being dug or filled); on about six in ten of them (by the cell's hash)
// a lily pad floats, up to 90 in all, each with its own place in the cell, turn and size. They turn a little to and fro on the
// water. The frogs (step U157) sit on them. The start world has no such ponds: they come when a pond is dug. Looks only.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lily
    {
        public double X, Z, A, S;               // where, its turn, its size
    }

    public sealed class Lilies
    {
        public const int N = 90;                // LILY_N
        public readonly List<Lily> List = new List<Lily>();   // lilies
        public Func<int, bool> Water;           // waterAt(c)
        public double LilyT;                    // lilyT: seconds to the next look
        readonly LandShape land; readonly Lands lands;
        readonly bool[] pond; readonly bool[] seen; readonly List<int> comp = new List<int>();
        static readonly int[] DX = { 1, -1, 0, 0 }, DZ = { 0, 0, 1, -1 };   // DIRS

        public Lilies(LandShape land, Lands lands)
        {
            this.land = land; this.lands = lands;
            pond = new bool[land.N]; seen = new bool[land.N];
        }

        // pondCells(), kept as a mask
        public void Ponds()
        {
            Array.Clear(pond, 0, pond.Length); Array.Clear(seen, 0, seen.Length);
            for (int c0 = 0; c0 < land.N; c0++)
            {
                if (seen[c0] || land.Heights[c0] > 1) continue;
                comp.Clear(); comp.Add(c0); seen[c0] = true; bool edge = false;
                for (int q = 0; q < comp.Count; q++)
                {
                    int c = comp[q], i = c % land.W, j = c / land.W;
                    if (i == 0 || j == 0 || i == land.W - 1 || j == land.H - 1) edge = true;
                    for (int k = 0; k < 4; k++)
                    {
                        int x = i + DX[k], y = j + DZ[k];
                        if (!land.Inb(x, y)) continue;
                        int e = land.Idx(x, y);
                        if (!seen[e] && land.Heights[e] <= 1) { seen[e] = true; comp.Add(e); }
                    }
                }
                if (!edge && comp.Count <= 80) foreach (int c in comp) if (!lands.Hidden(c) && land.BridgeAt[c] == 0) pond[c] = true;
            }
        }

        // enclosedWater120(c)
        public bool Enclosed(int c) => c >= 0 && Water != null && Water(c) && !lands.Hidden(c) && pond[c];

        // updateLilies(dt): the look every second (winter, which hides them, the port has not)
        public void Update(double dt)
        {
            if ((LilyT -= dt) > 0) return;
            LilyT = 1; List.Clear();
            Ponds();
            double lv = LandShape.LevelY(1);
            for (int c = 0; c < land.N && List.Count < N; c++)
            {
                if (land.Heights[c] != 1 || !Enclosed(c) || Math.Abs(land.CurY[c] - lv) > .05) continue;
                int i = c % land.W, j = c / land.W;
                double r = TerraMath.Hash(i * 3.1 + 2, j * 2.7 + 5);
                if (r > .62) continue;
                List.Add(new Lily { X = i + .3 + TerraMath.Hash(i + 9, j + 4) * .4, Z = j + .3 + TerraMath.Hash(i + 2, j + 11) * .4, A = r * 10, S = .8 + TerraMath.Hash(j + 1, i + 6) * .5 });
            }
        }

        // where the prototype places lily k on water at height wy: x, y, z and its turn about y (its scale is S)
        public void Pose(int k, double t, double wy, out double x, out double y, out double z, out double rot)
        {
            var q = List[k];
            x = q.X + TerraMath.Wdx(q.X, q.Z); y = wy + .012; z = q.Z + TerraMath.Wdz(q.X, q.Z); rot = q.A + Math.Sin(t * .4 + q.A) * .25;
        }
    }
}
