// Step U889: the animals of a scene stand and go beside each other and not in each other. A scene keeps its animals where the page has them, and there two sheep may graze in one place and a cock may walk
// through another. Here each is a bar as long and as thick as its body, and one that would lie in another is drawn a step aside: the one that walks goes round the one that stands, two that stand give way to
// each other by half, and once nobody is near it comes back to its own place. A scene says where each is (At), draws it where At puts it, with everything that belongs to it, and has them part at the end
// of its frame (Part). Only in Glory's valley: in the world of the page's tests nobody is moved.
using System;

namespace TerraMir.Core
{
    public sealed class Berths
    {
        const double SPEED = 2.2, SOFT = 7, HOME = .6, BANK = .08;      // lengths a second at most; how quickly it gives way and how quickly it comes back; a step higher than BANK is none
        readonly LandShape land; readonly double half, thick, pace, most; readonly bool wet; readonly double[] px, pz, x, z, sin, cos, size; readonly bool[] down, walks, known; bool any;
        public readonly double[] DX, DZ;                                // how far the k-th is drawn from its own place

        // n animals at most, each so long and so thick; wet: on the water, which has no banks; most: no further from its own place than this (0: its own length)
        public Berths(LandShape land, int n, double length, double thick, bool wet = false, double most = 0)
        {
            this.land = land; this.thick = thick; this.wet = wet; this.most = most > 0 ? most : length; half = Math.Max(0, length - thick) / 2; pace = length * SPEED;
            px = new double[n]; pz = new double[n]; x = new double[n]; z = new double[n]; sin = new double[n]; cos = new double[n]; size = new double[n]; down = new bool[n]; walks = new bool[n]; known = new bool[n]; DX = new double[n]; DZ = new double[n];
        }

        public bool On => land.ArtRevision >= 455;

        // the k-th is at ax, az, facing ry; down: it stands, goes or swims (in the air it needs no room); walking: it is on its way; large: how much larger than the others. ax, az become the place it is drawn at; what comes back is how much higher the ground is there
        public double At(int k, ref double ax, ref double az, double ry, bool standing = true, bool walking = false, double large = 1)
        {
            if (!On || k >= DX.Length) return 0; known[k] = true; any = true; x[k] = ax; z[k] = az; sin[k] = Math.Sin(ry); cos[k] = Math.Cos(ry); down[k] = standing; walks[k] = walking; size[k] = large;
            if (DX[k] == 0 && DZ[k] == 0) return 0; double from = wet ? 0 : land.StandY(ax, az); ax += DX[k]; az += DZ[k]; return wet ? 0 : land.StandY(ax, az) - from;
        }

        // whoever was not told of since the last time is gone and forgotten
        public void Part(double dt)
        {
            if (!any) return; any = false; int n = DX.Length; Array.Clear(px, 0, n); Array.Clear(pz, 0, n);
            for (int a = 0; a < n; a++)
            {
                if (!known[a] || !down[a]) continue;
                for (int b = a + 1; b < n; b++)
                {
                    if (!known[b] || !down[b]) continue; double ux = x[a] + DX[a] - x[b] - DX[b], uz = z[a] + DZ[a] - z[b] - DZ[b], room = thick * (size[a] + size[b]) / 2, reach = half * (size[a] + size[b]) + room; if (ux > reach || ux < -reach || uz > reach || uz < -reach) continue;
                    double d = Between(a, b, ux, uz, out double nx, out double nz); if (d >= room) continue; double push = room - d;
                    // one that comes straight at another would only be held up: it is sent to a side
                    if (walks[a] != walks[b]) { int w = walks[a] ? a : b; double s = w == a ? 1 : -1, side = (sin[w] * nz - cos[w] * nx) * s >= 0 ? 1 : -1; if ((sin[w] * nx + cos[w] * nz) * s < -.7) { nx -= side * s * cos[w]; nz += side * s * sin[w]; } }
                    double mine = walks[a] == walks[b] ? .5 : walks[a] ? .9 : .1; px[a] += nx * push * mine; pz[a] += nz * push * mine; px[b] -= nx * push * (1 - mine); pz[b] -= nz * push * (1 - mine);
                }
            }
            double go = Math.Min(.5, dt * SOFT);
            for (int k = 0; k < n; k++)
            {
                if (!known[k]) { DX[k] = DZ[k] = 0; continue; } known[k] = false; bool free = px[k] == 0 && pz[k] == 0; if (free && DX[k] == 0 && DZ[k] == 0) continue;
                double back = free ? Math.Max(0, 1 - dt * (down[k] ? HOME : 3)) : 1, ax = (DX[k] + px[k] * go) * back, az = (DZ[k] + pz[k] * go) * back, sx = ax - DX[k], sz = az - DZ[k], s = Math.Sqrt(sx * sx + sz * sz), l;
                if (s > pace * dt) { ax = DX[k] + sx * pace * dt / s; az = DZ[k] + sz * pace * dt / s; } l = Math.Sqrt(ax * ax + az * az); if (l > most) { ax *= most / l; az *= most / l; } if (free && l < .002) ax = az = 0;
                if (down[k] && !Free(k, ax, az)) { double q = Math.Max(0, 1 - dt * 6); ax = DX[k] * q; az = DZ[k] * q; if (!Free(k, ax, az)) ax = az = 0; }
                DX[k] = ax; DZ[k] = az;
            }
        }

        // no step off a bank, into the water, into a tree or a wall; on the water none ashore
        bool Free(int k, double ax, double az)
        {
            double qx = x[k] + ax, qz = z[k] + az; int i = (int)Math.Floor(qx), j = (int)Math.Floor(qz), i0 = (int)Math.Floor(x[k]), j0 = (int)Math.Floor(z[k]); if (!land.Inb(i, j) || !land.Inb(i0, j0)) return false; int c = land.Idx(i, j), c0 = land.Idx(i0, j0);
            if (wet) return c == c0 || land.Heights[c] <= land.Heights[c0]; if (c != c0 && (land.Obj[c] == Flora.T_TREE || land.Bld[c] != 0 && land.Bld[c] != land.Bld[c0])) return false; return Math.Abs(land.StandY(qx, qz) - land.StandY(x[k], z[k])) <= BANK;
        }

        // how near the middle lines of two bodies come, and the way from the second to the first there; where they cross or one lies along the other, the way to the side: along its length one would come out at the other end
        double Between(int a, int b, double ux, double uz, out double nx, out double nz)
        {
            double best = 1e9, bx = 0, bz = 0;
            for (int e = 0; e < 4; e++)      // the nearest place of two lines is at an end of one of them, unless they cross
            {
                int p = e < 2 ? a : b, q = e < 2 ? b : a; double s = e < 2 ? 1 : -1, end = ((e & 1) == 0 ? half : -half) * size[p], far = half * size[q], ex = ux * s + sin[p] * end, ez = uz * s + cos[p] * end, t = Math.Max(-far, Math.Min(far, ex * sin[q] + ez * cos[q])), wx = ex - sin[q] * t, wz = ez - cos[q] * t, d = wx * wx + wz * wz;
                if (d < best) { best = d; bx = wx * s; bz = wz * s; }
            }
            double cross = sin[a] * cos[b] - cos[a] * sin[b]; bool over = false; if (Math.Abs(cross) > 1e-6) { double t = (uz * sin[b] - ux * cos[b]) / cross, r = (uz * sin[a] - ux * cos[a]) / cross; over = Math.Abs(t) <= half * size[a] && Math.Abs(r) <= half * size[b]; }
            double l = Math.Sqrt(best); if (over || l < thick * .2)
            {
                double la = ux * cos[a] - uz * sin[a], lb = ux * cos[b] - uz * sin[b]; if (Math.Abs(lb) > Math.Abs(la) + .02) { double s = lb < 0 ? -1 : 1; nx = cos[b] * s; nz = -sin[b] * s; } else { double s = la < 0 ? -1 : 1; nx = cos[a] * s; nz = -sin[a] * s; } return over ? 0 : l;
            }
            nx = bx / l; nz = bz / l; return l;
        }
    }
}
