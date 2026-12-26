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
    }
}
