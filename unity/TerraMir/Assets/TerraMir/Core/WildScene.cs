// What the wild animals of the first islands share (step U637), the prototype's helpers of versions 68 and 71: the wild ground of an island (lifeGround68), a
// clear walk over it (walk68, line71), the best spot of thirty tries (spot68), the ways round the trees and the rocks (bfs68, way68) and the poses (put68,
// kid68). They live by themselves: no resident is called, and the scene's state stays "off".
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public abstract class WildScene : ResidentScene
    {
        // LANDS: the middle of each island and how far it goes: the Southern land, the Mountain, the Forest and the Big island
        static readonly double[][] LANDS = { null, new[] { 22, 33.6, 18.6, 6.7 }, new[] { 60.6, 11, 6.1, 8.1 }, new[] { 59.4, 33.4, 7.4, 6.4 }, new[] { 35, 53.2, 28, 6.2 } };
        protected override string Hook => "wild";
        protected readonly int Isle; protected readonly double Lx, Lz, Rx, Rz;
        public double Fade;                             // hrsK, elkK, bisK, crnK, eglK: how far the animals have come into sight, 0..1
        readonly int[] back, steps;                     // p68p, p68d

        protected WildScene(LandShape land, Lands lands, Construction sites, Folk folk, int seed, int isle) : base(land, lands, sites, folk, seed)
        {
            Isle = isle; var l = LANDS[isle] ?? new double[4]; Lx = l[0]; Lz = l[1]; Rx = l[2]; Rz = l[3]; back = new int[land.N]; steps = new int[land.N];
        }

        protected virtual bool Mine(int c) => land.Region[c] == Isle;      // is it of the land they live in

        // lifeGround68
        protected bool Life(int c, bool trees = false)
        {
            int o = land.Obj[c];
            return Mine(c) && !land.Thorny(c) && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Rock[c] == 0 && land.Path[c] == 0
                && (o == 0 || land.ArtRevision < 455 && (o == Flora.T_BUSH || o == Flora.T_BUSH_EMPTY) || trees && o == Flora.T_TREE)   // round the bushes, not through them (step U867)
                && land.Protected[c] == 0          // nor between the stones of a monument (step U950)
                && !land.Taken(c)                  // nor among those who dance (step U1244)
                && !(land.Acre != null && land.Acre.Contains(c))   // nor through the rye of a ploughed field (step U921)
                && !lands.Hidden(c) && !land.Drowned(c);
        }
        protected virtual bool Step(int a, int b) => Math.Abs(land.Heights[a] - land.Heights[b]) <= 1;

        // walk68
        protected bool Walk(double x0, double z0, double x1, double z1, bool trees = false)
        {
            int n = (int)Math.Ceiling(Hyp(x1 - x0, z1 - z0) * 2), was = CellAt(x0, z0); if (!land.Inb((int)Math.Floor(x1), (int)Math.Floor(z1))) return false;
            for (int q = 1; q <= n; q++)
            {
                int c = CellAt(x0 + (x1 - x0) * q / n, z0 + (z1 - z0) * q / n); if (!Life(c, trees) || !Step(c, was)) return false;
                was = c;
            }
            return (!trees || land.Obj[CellAt(x1, z1)] != Flora.T_TREE) && land.DryWay(x0, z0, x1, z1);      // step U1165
        }

        // line71: every cell the straight line crosses
        protected bool Straight(double x0, double z0, double x1, double z1)
        {
            double dx = x1 - x0, dz = z1 - z0, ex = dx != 0 ? 1 / Math.Abs(dx) : 2, ez = dz != 0 ? 1 / Math.Abs(dz) : 2; int si = dx > 0 ? 1 : -1, sj = dz > 0 ? 1 : -1;
            int i = (int)Math.Floor(x0), j = (int)Math.Floor(z0), was = land.Idx(i, j);
            double tx = dx != 0 ? ((dx > 0 ? i + 1 : i) - x0) / dx : 2, tz = dz != 0 ? ((dz > 0 ? j + 1 : j) - z0) / dz : 2;
            while (Math.Min(tx, tz) < 1)
            {
                if (tx < tz) { i += si; tx += ex; } else { j += sj; tz += ez; }
                if (!land.Inb(i, j)) return false; int c = land.Idx(i, j); if (!Life(c) || !Step(c, was)) return false;
                was = c;
            }
            return land.DryWay(x0, z0, x1, z1);
        }

        // spot68 near the view, kept so far inside the island: of thirty cells the one with the most wild ground round it, near the middle
        protected int Spot(double inX, double inZ, double r)
        {
            double cx = TerraMath.Clamp(CamX(), Lx - Rx + inX, Lx + Rx - inX), cz = TerraMath.Clamp(CamZ(), Lz - Rz + inZ, Lz + Rz - inZ), bs = -1e9; int best = -1;
            for (int n = 0; n < 30; n++)
            {
                int i = (int)Math.Floor(cx + (Rand() - .5) * 2 * r), j = (int)Math.Floor(cz + (Rand() - .5) * 2 * r); if (!land.Inb(i, j)) continue;
                int c = land.Idx(i, j), o = 0; if (!Life(c)) continue;
                for (int y = j - 2; y <= j + 2; y++) for (int x = i - 2; x <= i + 2; x++) if (land.Inb(x, y) && Life(land.Idx(x, y))) o++;
                double sc = o - Hyp(i + .5 - cx, j + .5 - cz) * .6; if (sc > bs) { bs = sc; best = c; }
            }
            return best;
        }

        // bfs68: the cells within so many steps over the wild ground, the nearest first; Steps and Way tell of the last search
        protected List<int> Around(int from, int most)
        {
            for (int c = 0; c < back.Length; c++) back[c] = -2;
            back[from] = -1; steps[from] = 0; var all = new List<int> { from };
            for (int q = 0; q < all.Count; q++)
            {
                int c = all[q]; if (steps[c] >= most) continue;
                foreach (var d in DIRS)
                {
                    int x = c % land.W + d[0], y = c / land.W + d[1]; if (!land.Inb(x, y)) continue;
                    int e = land.Idx(x, y); if (back[e] != -2 || !Life(e) || !Step(e, c) || !land.DryWay(c % land.W + .5, c / land.W + .5, x + .5, y + .5)) continue;
                    back[e] = c; steps[e] = steps[c] + 1; all.Add(e);
                }
            }
            return all;
        }
        protected int Steps(int c) => steps[c];
        protected int Back(int c) => back[c];
        protected List<int> Way(int to)   // way68
        {
            var p = new List<int>(); for (int c = to; c >= 0 && back[c] >= 0; c = back[c]) p.Add(c);
            p.Reverse(); return p;
        }

        protected bool NearIsle(double f) => Hyp((CamX() - Lx) / Rx, (CamZ() - Lz) / Rz) < f;   // nearLand68
        protected bool NearBy(double x, double z, double r) => Hyp(x - CamX(), z - CamZ()) < r && CamDist() < 45;   // nearBy58
        protected static double Swing(double da) { while (da > Math.PI) da -= 6.283; while (da < -Math.PI) da += 6.283; return da; }   // as the page turns: a full turn is 6.283

        // put68 on the ground at a grid point, so much above it; kid68: a part turned about its joint on the body
        protected double[] Stand(double x, double z, double up, double turn, double pitch, double roll, double size) =>
            M4.Yxz(x + TerraMath.Wdx(x, z), land.StandY(x, z) + up, z + TerraMath.Wdz(x, z), pitch, turn, roll, size);
        protected static double[] Joint(double[] body, double x, double y, double z, double pitch, double roll = 0) => M4.Mul(body, M4.T(x, y, z), M4.RX(pitch), M4.RZ(roll));
    }
}
