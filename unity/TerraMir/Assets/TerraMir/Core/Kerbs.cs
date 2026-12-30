// Step U917: a bed of flowers of the campaign is a wooden frame with earth in it, two hands high. The page's bed was flat, so hens, cats and residents go straight through it, up to the belly in the boards.
// Here is how much higher than the ground feet are there: over the kerb they step up, on the earth they walk, and down again on the other side. The ground itself, for the ways and the scenes, stays.
using System;

namespace TerraMir.Core
{
    public sealed class Kerbs
    {
        public const int BED = 10; public const double HALF = .31, HIGH = .13, STEP = .13;      // its half width and how high its earth lies (dec_10 of decormesh); from so far away one lifts a foot
        public const int MORE = 14, LAST = 5;      // the farm's animals looked for a place ten or twelve times and took a bed as gladly as grass: with many beds round a farm all of them stood in the flowers. A bed is good enough only for the last tries
        public int Fire = -1; public const double HEARTH = .3;      // the cell of the summer bonfire, which is on no list of the map: the ways led through the flames; how wide its stones lie
        readonly LandShape land; public Kerbs(LandShape land) { this.land = land; }

        // at a point of the map, not of the picture
        public double Up(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); double most = 0; for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++)      // a bed reaches nearly to the edge of its cell
            {
                if (!land.Inb(i + a, j + b)) continue; double off = Math.Max(Math.Abs(x - i - a - .5), Math.Abs(z - j - b - .5)) - HALF; if (off >= STEP) continue; int c = land.Idx(i + a, j + b); if (land.Obj[c] != BED) continue;
                double k = off <= 0 ? 1 : 1 - off / STEP; most = Math.Max(most, HIGH * k * k * (3 - 2 * k));
            }
            return most;
        }

        // step U979: from x, z in a cell with a bed the nearest place in the lane beside it, on a side that is open if there is one. False: there is no bed. Who stands in a lane already stays
        public const double LANE = HALF + STEP;
        public bool Out(double x, double z, out double ox, out double oz)
        {
            ox = x; oz = z; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j) || land.Obj[land.Idx(i, j)] != BED) return false; double u = x - i - .5, v = z - j - .5, least = 9; if (Math.Max(Math.Abs(u), Math.Abs(v)) >= LANE - .01) return true;
            for (int k = 0; k < 4; k++)
            {
                int dx = k == 0 ? 1 : k == 1 ? -1 : 0, dz = k == 2 ? 1 : k == 3 ? -1 : 0; double way = LANE - u * dx - v * dz + (Open(i, j, dx, dz) ? 0 : 1); if (way >= least) continue; least = way; ox = dx != 0 ? i + .5 + dx * LANE : x; oz = dz != 0 ? j + .5 + dz * LANE : z;
            }
            return true;
        }

        // step U1133: how far an animal whose own way leads over a bed has to stand aside of that way. x, z: its place on the way, on the map; vx, vz: where it goes, cells a second (0, 0: it stands); m: how much room it
        // takes; dx, dz: how far aside it is now. It looks AHEAD along its way, passes a bed on the side it is on already, across its way, and one that stands goes to the lane that is nearest. False: no bed is in the way
        public const double AHEAD = .7, NARROW = .17, FAR = .62;      // NARROW: two beds in neighbouring cells leave .38 between them
        public bool Round(double x, double z, double vx, double vz, double m, double dx, double dz, out double tx, out double tz)
        {
            tx = tz = 0; double v = Math.Sqrt(vx * vx + vz * vz), room = HALF + Math.Min(m, NARROW); bool goes = v > .03; for (int n = 0; n <= (goes ? 7 : 0); n++)
            {
                double px = x + (goes ? vx / v * AHEAD * n / 7 : 0), pz = z + (goes ? vz / v * AHEAD * n / 7 : 0); int i = (int)Math.Floor(px), j = (int)Math.Floor(pz); if (!land.Inb(i, j) || land.Obj[land.Idx(i, j)] != BED) continue; double mx = i + .5, mz = j + .5; if (Math.Max(Math.Abs(px - mx), Math.Abs(pz - mz)) >= room) continue;
                if (goes) { if (Math.Abs(vx) >= Math.Abs(vz)) tz = Side(z + dz - mz, z - mz, pz - mz, room, Open(i, j, 0, 1), Open(i, j, 0, -1)); else tx = Side(x + dx - mx, x - mx, px - mx, room, Open(i, j, 1, 0), Open(i, j, -1, 0)); return true; }
                double a = Side(x + dx - mx, x - mx, x - mx, room, Open(i, j, 1, 0), Open(i, j, -1, 0)), b = Side(z + dz - mz, z - mz, z - mz, room, Open(i, j, 0, 1), Open(i, j, 0, -1)); if (Math.Abs(a - dx) + (Open(i, j, a > 0 ? 1 : -1, 0) ? 0 : 1) <= Math.Abs(b - dz) + (Open(i, j, 0, b > 0 ? 1 : -1) ? 0 : 1)) tx = a; else tz = b; return true;
            }
            return false;
        }
        // on: where it is now across the bed, own: where its way is, then: where its way comes to the bed; up, down: whether there is a lane on each side
        static double Side(double on, double own, double then, double room, bool up, bool down) { bool more = Math.Abs(on) > .04 ? on > 0 : then >= 0; if (more && !up && down) more = false; else if (!more && !down && up) more = true; if (Math.Abs((more ? room : -room) - then) > FAR && (more ? down : up)) more = !more; double to = (more ? room : -room) - then; return more ? Math.Max(0, to) : Math.Min(0, to); }

        // the shortest way out of a bed for one that needs so much room; false: it is in none
        public bool Leave(double x, double z, double m, out double ex, out double ez)
        {
            ex = ez = 0; int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j) || land.Obj[land.Idx(i, j)] != BED) return false; double u = x - i - .5, w = z - j - .5, room = HALF + Math.Min(m, NARROW), a = room - Math.Abs(u), b = room - Math.Abs(w); if (a <= 0 || b <= 0) return false;
            if (a + (Open(i, j, u < 0 ? -1 : 1, 0) ? 0 : .3) <= b + (Open(i, j, 0, w < 0 ? -1 : 1) ? 0 : .3)) ex = u < 0 ? -a : a; else ez = w < 0 ? -b : b; return true;
        }

        // whether the cell beside i, j on that side is as high and has no house on it
        public bool Open(int i, int j, int dx, int dz) { if (!land.Inb(i + dx, j + dz)) return false; int c = land.Idx(i + dx, j + dz); return land.Bld[c] == 0 && land.Heights[c] == land.Heights[land.Idx(i, j)]; }
    }
}
