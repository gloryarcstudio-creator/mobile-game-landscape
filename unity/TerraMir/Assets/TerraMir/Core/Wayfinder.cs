// Step U686: how the residents and the children go. On the page they walk from the middle of a cell to the middle of the next one, straight through
// the trees, and turn at right angles in the open meadow. In the game a way through a cell with a tree, a rock or a plant costs as much as two cells
// more, so they go round it when they can, and over open ground they walk straight to the farthest cell of their way they can see. A road is still
// followed cell by cell, and so are stairs and bridges.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Wayfinder
    {
        public const double AROUND = 11;               // what stepping into a cell with something in it costs more (a step costs 5, on a road 3)
        public const double STONE = 26;                // and into one with a large stone or a plant of the garden (step U970): nobody climbs where there is a way round of five cells
        const int LONG = 14;                           // cells of the way in one stride
        const double SIDE = .3, STEP = .2;             // the free width on each side of the line
        readonly LandShape land; readonly Lands lands;
        public readonly bool[] Solid;                  // the cells of the headland garden's rocks and trees, which are on no list of the map

        public Wayfinder(LandShape land, Lands lands) { this.land = land; this.lands = lands; Solid = new bool[land.N]; }

        public bool Free(int c) => land.Obj[c] == 0 && !Solid[c] && !land.Burns(c) && !land.Thorny(c);

        // what a step into the cell costs more
        // steps U1290–U1291: nobody goes through a place, or stays there, which somebody looks at from close by (Core/Gathering), if there is another way; for as long as land.Kept is the one that was there when it was said
        readonly List<double[]> hushed = new List<double[]>(); double[] with;
        public void Hush(double x, double z, double r) { if (with != land.Kept) hushed.Clear(); with = land.Kept; if (with != null) hushed.Add(new[] { x, z, r * r }); }
        public bool Quiet => land.Kept != null && land.Kept == with && hushed.Count > 0;
        public bool Hushed(int c) { if (land.Kept == null || land.Kept != with) return false; double x = c % land.W + .5, z = c / land.W + .5; foreach (var h in hushed) if ((x - h[0]) * (x - h[0]) + (z - h[1]) * (z - h[1]) < h[2]) return true; return false; }
        // whether the way of somebody at x, z goes through such a place; who is in one already goes on
        public bool Disturbs(double x, double z, List<int> way, int from)
        {
            if (!Quiet || way == null) return false; foreach (var h in hushed)
            {
                if ((x - h[0]) * (x - h[0]) + (z - h[1]) * (z - h[1]) < h[2]) continue; double px = x, pz = z; for (int k = Math.Max(0, from); k < way.Count; k++) { double a = way[k] % land.W + .5, b = way[k] / land.W + .5, dx = a - px, dz = b - pz, l = dx * dx + dz * dz, q = l < 1e-9 ? 0 : Math.Max(0, Math.Min(1, ((h[0] - px) * dx + (h[1] - pz) * dz) / l)), ex = px + dx * q - h[0], ez = pz + dz * q - h[1]; if (ex * ex + ez * ez < h[2]) return true; px = a; pz = b; }
            }
            return false;
        }
        public double Toll(int c) => Hushed(c) ? STONE : Free(c) ? 0 : land.Scree != null && (land.Obj[c] == Flora.T_BOULDER || Solid[c]) ? STONE : AROUND;

        // open ground
        bool Open(int c) => land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.BridgeEnd[c] == 0 && land.StairCell[c] == 0
                                       && !land.NeighbourAt(c) && !lands.Hidden(c);

        // whether one can walk straight from a point of cell a to a point of cell b; what stands in these two cells does not matter
        public bool Clear(double x0, double z0, int a, double x1, double z1, int b)
        {
            if (!Open(a) || !Open(b)) return false;
            double dx = x1 - x0, dz = z1 - z0, l = Math.Sqrt(dx * dx + dz * dz); if (l < 1e-6) return true;
            dx /= l; dz /= l; int n = (int)Math.Ceiling(l / STEP);
            for (int side = -1; side <= 1; side++)
                for (int k = 0, was = a; k <= n; k++)
                {
                    double s = l * k / n, x = x0 + dx * s - dz * SIDE * side, z = z0 + dz * s + dx * SIDE * side; int i = (int)Math.Floor(x), j = (int)Math.Floor(z);
                    if (!land.Inb(i, j)) return false;
                    int c = land.Idx(i, j); if (c == was) continue;
                    if (Math.Abs(land.Heights[c] - land.Heights[was]) > 1 || c != a && c != b && (!Open(c) || !Free(c) || land.Path[c] != 0)) return false;
                    was = c;
                }
            return true;
        }

        // the way p from the point x, z of cell a, without the cells one need not go to: ox, oz is where in a cell this one walks. The last cell stays the last
        public List<int> Pull(double x, double z, int a, List<int> p, double ox = 0, double oz = 0)
        {
            if (p.Count < 2) return p;
            var way = new List<int>(p.Count); int at = -1;
            while (at < p.Count - 1)
            {
                int far = at + 1, most = Math.Min(p.Count - 1, at + LONG);
                for (int k = at + 1; k < most && land.Path[p[k]] == 0; k++)      // a road is left or entered, not cut across
                    if (Clear(x, z, a, p[k + 1] % land.W + .5 + ox, p[k + 1] / land.W + .5 + oz, p[k + 1])) far = k + 1;
                at = far; a = p[at]; x = a % land.W + .5 + ox; z = a / land.W + .5 + oz; way.Add(a);
            }
            return way;
        }
    }
}
