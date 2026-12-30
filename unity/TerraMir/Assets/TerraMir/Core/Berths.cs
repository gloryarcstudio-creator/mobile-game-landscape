// Step U889: the animals of a scene stand and go beside each other and not in each other. A scene keeps its animals where the page has them, and there two sheep may graze in one place and a cock may walk
// through another. Here each is a bar as long and as thick as its body, and one that would lie in another is drawn a step aside: the one that walks goes round the one that stands, two that stand give way to
// each other by half, and once nobody is near it comes back to its own place. A scene says where each is (At), draws it where At puts it, with everything that belongs to it, and has them part at the end
// of its frame (Part). Animals of other scenes and residents are gone round as well (step U890, Core/Bystanders). Only in Glory's valley: in the world of the page's tests nobody is moved.
using System;

namespace TerraMir.Core
{
    public sealed class Berths
    {
        const double SPEED = 2.2, SOFT = 7, HOME = .6, BANK = .08, AIR = 1.12, WIDE = .8;      // lengths a second at most; how quickly it gives way and how quickly it comes back; a step higher than BANK is none; so much more than their thickness between two; the furthest they go aside for a bed
        readonly LandShape land; readonly double half, thick, pace, most; readonly bool wet; readonly double[] px, pz, x, z, sin, cos, size; readonly bool[] down, walks, known; bool any; readonly Bankside.Stand[] foot; readonly bool[] wall, off;      // wall: it stands close to a bank now; off: its own place lies in one, and it came from there
        public readonly double[] DX, DZ;                                // how far the k-th is drawn from its own place

        // step U1007: some scenes of the warm lands reckon in the picture, not on the map (their y is land.Underfoot): their places are not moved with the drawn ground once more
        public bool Seen;
        // step U1133: they pass beside the flower beds, further from their own way than they give way to one another
        public bool Beds;
        double Ground(double ax, double az) => Seen ? land.Underfoot(ax, az) : land.StandY(ax, az);

        // n animals at most, each so long and so thick; wet: on the water, which has no banks; most: no further from its own place than this (0: its own length)
        public Berths(LandShape land, int n, double length, double thick, bool wet = false, double most = 0)
        {
            this.land = land; this.thick = thick; this.wet = wet; this.most = most > 0 ? most : length; half = Math.Max(0, length - thick) / 2; pace = length * SPEED;
            px = new double[n]; pz = new double[n]; x = new double[n]; z = new double[n]; sin = new double[n]; cos = new double[n]; size = new double[n]; down = new bool[n]; walks = new bool[n]; known = new bool[n]; DX = new double[n]; DZ = new double[n]; foot = new Bankside.Stand[n]; wall = new bool[n]; off = new bool[n];
        }

        public bool On => land.ArtRevision >= 455;

        // the k-th is at ax, az, facing ry; down: it stands, goes or swims (in the air it needs no room); walking: it is on its way; large: how much larger than the others. ax, az become the place it is drawn at; what comes back is how much higher the ground is there
        public double At(int k, ref double ax, ref double az, double ry, bool standing = true, bool walking = false, double large = 1)
        {
            if (!On || k >= DX.Length) return 0; known[k] = true; any = true; x[k] = ax; z[k] = az; sin[k] = Math.Sin(ry); cos[k] = Math.Cos(ry); down[k] = standing; walks[k] = walking; size[k] = large;
            if (standing) { Drawn(k, out double qx, out double qy, out double qz); land.Around.Tell(this, qx, qy, qz, sin[k], cos[k], half * large, thick * large); } if (DX[k] == 0 && DZ[k] == 0) return 0; double from = wet ? 0 : Ground(ax, az); ax += DX[k]; az += DZ[k]; return wet ? 0 : Ground(ax, az) - from;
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
                    if (!known[b] || !down[b]) continue; double ux = x[a] + DX[a] - x[b] - DX[b], uz = z[a] + DZ[a] - z[b] - DZ[b], room = thick * (size[a] + size[b]) / 2 * AIR, reach = half * (size[a] + size[b]) + room; if (ux > reach || ux < -reach || uz > reach || uz < -reach) continue;
                    double d = Bystanders.Between(ux, uz, sin[a], cos[a], half * size[a], sin[b], cos[b], half * size[b], room, out double nx, out double nz); if (d >= room) continue; double push = room - d;
                    // one that comes straight at another would only be held up: it is sent to a side
                    if (walks[a] != walks[b]) { int w = walks[a] ? a : b; double s = w == a ? 1 : -1, side = (sin[w] * nz - cos[w] * nx) * s >= 0 ? 1 : -1; if ((sin[w] * nx + cos[w] * nz) * s < -.7) { nx -= side * s * cos[w]; nz += side * s * sin[w]; } }
                    double mine = walks[a] == walks[b] ? .5 : walks[a] ? .9 : .1; px[a] += nx * push * mine; pz[a] += nz * push * mine; px[b] -= nx * push * (1 - mine); pz[b] -= nz * push * (1 - mine);
                }
            }
            var round = land.Around;       // step U890: and whoever is in none of its own: those of other scenes, the farm's, the residents
            for (int a = 0; a < n; a++)
            {
                if (!known[a] || !down[a]) continue; Drawn(a, out double qx, out double qy, out double qz);
                for (int k = 0; k < round.Count; k++) { double deep = round.In(k, this, qx, qy, qz, sin[a], cos[a], half * size[a], thick * size[a], out double nx, out double nz, out double share); if (deep > 0) { px[a] += nx * deep * share; pz[a] += nz * deep * share; } }
                // step U1182: and out of the bank it stands at the foot of (Core/Bankside)
                if (!wet) { double l = foot[a].Away(land, qx, qz, Math.Atan2(sin[a], cos[a]), half * size[a], thick * size[a], out double bx, out double bz); wall[a] = l > 0; off[a] = wall[a] || off[a] && (DX[a] != 0 || DZ[a] != 0); if (l > Bankside.SPARE) { double q = (l - Bankside.SPARE / 2) / l; px[a] += bx * q; pz[a] += bz * q; } }
            }
            double go = Math.Min(.5, dt * SOFT); var beds = Beds && !wet && !Seen ? land.Kerbs : null;
            for (int k = 0; k < n; k++)
            {
                if (!known[k]) { DX[k] = DZ[k] = 0; foot[k].Forget(); wall[k] = off[k] = false; continue; } known[k] = false; double most = this.most; if (!down[k]) wall[k] = off[k] = false; if (wall[k]) most = Math.Max(most, Bankside.FURTHEST); if (beds != null && down[k])
                {
                    double tx = DX[k] + px[k], tz = DZ[k] + pz[k]; bool way = beds.Round(x[k], z[k], walks[k] ? sin[k] : 0, walks[k] ? cos[k] : 0, thick * size[k] / 2, DX[k], DZ[k], out double ox, out double oz); if (way) { if (ox != 0) tx = ox > 0 ? Math.Max(tx, ox) : Math.Min(tx, ox); if (oz != 0) tz = oz > 0 ? Math.Max(tz, oz) : Math.Min(tz, oz); }
                    if (beds.Leave(x[k] + tx, z[k] + tz, thick * size[k] * .3, out double ex, out double ez)) { tx += ex; tz += ez; way = true; } if (way) { px[k] = tx - DX[k]; pz[k] = tz - DZ[k]; most = Math.Max(most, WIDE); }
                }
                bool free = px[k] == 0 && pz[k] == 0; if (free && wall[k]) continue; if (free && DX[k] == 0 && DZ[k] == 0) continue;
                double back = free ? Math.Max(0, 1 - dt * (down[k] ? HOME : 3)) : 1, ax = (DX[k] + px[k] * go) * back, az = (DZ[k] + pz[k] * go) * back, sx = ax - DX[k], sz = az - DZ[k], s = Math.Sqrt(sx * sx + sz * sz), l;
                if (s > pace * dt) { ax = DX[k] + sx * pace * dt / s; az = DZ[k] + sz * pace * dt / s; } l = Math.Sqrt(ax * ax + az * az); if (l > most) { ax *= most / l; az *= most / l; } if (free && l < .002) ax = az = 0;
                if (down[k] && !Free(k, ax, az)) { double q = Math.Max(0, 1 - dt * 6); ax = DX[k] * q; az = DZ[k] * q; if (!Free(k, ax, az)) ax = az = 0; }
                DX[k] = ax; DZ[k] = az;
            }
        }

        // where the ground carries it in the picture (the drawn ground is moved sideways, TerraMath.Wdx)
        void Drawn(int k, out double qx, out double qy, out double qz) { double ax = x[k] + DX[k], az = z[k] + DZ[k]; qx = ax; qz = az; if (!Seen) { qx += TerraMath.Wdx(ax, az); qz += TerraMath.Wdz(ax, az); } qy = wet ? LandShape.WATER : Math.Max(LandShape.WATER, Ground(ax, az)); }

        // no step off a bank, into the water, into a tree or a wall; on the water none ashore
        bool Free(int k, double ax, double az)
        {
            double qx = x[k] + ax, qz = z[k] + az, x0 = x[k], z0 = z[k]; if (Seen) { TerraMath.Unwarp(qx, qz, out qx, out qz); TerraMath.Unwarp(x0, z0, out x0, out z0); } int i = (int)Math.Floor(qx), j = (int)Math.Floor(qz), i0 = (int)Math.Floor(x0), j0 = (int)Math.Floor(z0); if (!land.Inb(i, j) || !land.Inb(i0, j0)) return false; int c = land.Idx(i, j), c0 = land.Idx(i0, j0);
            if (wet) return c == c0 || land.Heights[c] <= land.Heights[c0]; if (c != c0 && (land.Obj[c] == Flora.T_TREE || land.Bld[c] != 0 && land.Bld[c] != land.Bld[c0])) return false; double up = land.StandY(qx, qz) - land.StandY(x0, z0); return off[k] ? Bankside.May(land, x0, z0, up) : up <= BANK && up >= -BANK;      // (its own place may lie on the swelling of the bank)
        }
    }
}
