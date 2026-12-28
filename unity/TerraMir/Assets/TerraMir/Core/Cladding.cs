// Step U692: what the plain buildings of the page are faced with on the U455 island: roof tiles, thatch, boards, plaster and stone from the picture that
// the island's own houses use, woven by unity/tools/textures/cladding.py so that each tile closes on itself (VillageCladding, step U786: four tiles across and down). A face is judged by its colour, its slope and its size, and the
// picture is laid over it by its own place, so that the two triangles of a wall agree; the building keeps its colours (Cladding.shader multiplies them
// by the picture divided by its mean).
using System;

namespace TerraMir.Core
{
    public static class Cladding
    {
        public const int NONE = 0, THATCH = 1, TILES = 2, BOARDS = 3, SIDING = 4, PLASTER = 5, STONE = 6, FLAGS = 7, LEAVES = 8, PAINTED = 9, CLOTH = 10, BARK = 11, BIRCH = 12, LEAF = 13;
        public struct Stuff { public int Col, Row; public double Size, Strength; }   // its tile, how many cells the tile covers, how much of it is seen
        public static readonly Stuff[] STUFF =
        {
            new Stuff { Col = 3, Row = 3, Size = 1, Strength = 0 }, new Stuff { Col = 0, Row = 0, Size = .556, Strength = .8 }, new Stuff { Col = 1, Row = 0, Size = .801, Strength = .62 }, new Stuff { Col = 2, Row = 0, Size = .725, Strength = .6 },
            new Stuff { Col = 3, Row = 0, Size = .53, Strength = 1 }, new Stuff { Col = 0, Row = 1, Size = .69, Strength = 1 }, new Stuff { Col = 1, Row = 1, Size = .542, Strength = 1 }, new Stuff { Col = 2, Row = 1, Size = .732, Strength = .8 }, new Stuff { Col = 3, Row = 1, Size = .399, Strength = .6 },
            new Stuff { Col = 0, Row = 2, Size = .687, Strength = .62 }, new Stuff { Col = 1, Row = 2, Size = .839, Strength = .7 },   // stone painted over, as a lighthouse is; linen
            new Stuff { Col = 2, Row = 2, Size = 1, Strength = 1 }, new Stuff { Col = 3, Row = 2, Size = 1, Strength = 1 },   // step U1007: bark, only on trunks made by Core/Barks, which know their places in the picture themselves
            new Stuff { Col = 0, Row = 3, Size = 1, Strength = .9 },   // step U1021: a single leaf from its foot to its tip (Core/Leafage)
        };

        // step U1022: yellow is straw only where there is straw (the feeder, the haystack, the hive, the target, the baskets), and a green flag or a painted picture is no foliage. name: what a decoration's model is called
        static readonly string[] STRAW = { "dec_29", "dec_30", "dec_41", "dec_80", "bare_80", "dec_84", "bare_84" }, NOLEAF = { "dec_34", "dec_57", "bare_57" };
        public static int Suits(string name, int what) { bool One(string[] of) => Array.IndexOf(of, name.Substring(name.LastIndexOf(' ') + 1)) >= 0; return what == THATCH && !One(STRAW) || what == LEAVES && One(NOLEAF) ? NONE : what; }

        // r, g, b as painted (sRGB, 0..1); up: how far the face looks up, −1..1; wide, high: its size along and across; little: a decoration, whose green is a
        // tree's crown and whose white is paper or linen (step U695)
        public static int Of(double r, double g, double b, double up, double wide, double high, bool little = false)
        {
            double big = Math.Max(wide, high), small = Math.Min(wide, high); if (big < .12 || small < .04) return NONE;
            double v = Math.Max(r, Math.Max(g, b)), d = v - Math.Min(r, Math.Min(g, b)), s = v > 0 ? d / v : 0, h = d <= 0 ? 0 : v == r ? 60 * ((g - b) / d) : v == g ? 60 * ((b - r) / d + 2) : 60 * ((r - g) / d + 4); if (h < 0) h += 360;
            bool wood = h >= 4 && h <= 46 && s > .27 && v < (h < 18 ? .7 : .92), straw = h > 38 && h < 64 && s > .46 && v > .7, leaf = h >= 62 && h <= 118 && s > .42, grey = s < .2 && v < .82, warm = h > 25 && h < 80;
            if ((big < .2 || small < .065) && !leaf) return NONE;   // the crown of a little tree has small faces
            if (little) { if (h >= 62 && h <= 172 && s > .25) return LEAVES; if (s < .14 && v > .72) return NONE; }
            if (up < -.25) return NONE;
            if (up > .93) return straw ? THATCH : leaf ? big > 1.3 ? NONE : LEAVES : wood && !(big > 1.8 && v > .6 && small > .2) ? BOARDS : s < .36 && (v < .8 || !little && warm && s > .12 && v < .92 && big > .5) ? FLAGS : NONE;
            if (up > .2) return straw ? THATCH : leaf ? LEAVES : s < .3 && v > .75 && warm ? big > .9 ? CLOTH : NONE : grey && (warm || s < .05) ? FLAGS : wood && (v > .75 || small < .3 || s > .6 && h > 20 || up < .4) ? BOARDS : TILES;   // a tent; sawn boards, steps, ramps and props
            return straw ? THATCH : leaf ? LEAVES : wood ? BOARDS : grey && s < .12 ? STONE : h > 170 && h < 230 && s < .3 ? SIDING : h > 230 && h < 330 || s > .35 && !(h < 18 && v < .82) ? CLOTH : s < .12 || h < 18 && s > .5 ? PAINTED : PLASTER;
        }

        // step U915: a post, a brace or a single board is one piece of timber: its grain runs along it and no joint crosses it. PLANKS: the middles of the
        // wide planks on the tile; each piece is cut from one of them
        public static readonly double[] PLANKS = { .727, .399, .17 };
        static bool Timber(double[] p, double r, double g, double b, double up, double[] uv, double fine)
        {
            for (int k = 0; k < 3; k++)
            {
                // o: the corner with the right angle; the long side goes from it to m, the short one to n
                int o = k, m = (k + 1) % 3, n = (k + 2) % 3; double lng = Far(p, o, m), small = Far(p, o, n); if (lng < small) { (m, n) = (n, m); (lng, small) = (small, lng); }
                double ex = p[m * 3] - p[o * 3], ey = p[m * 3 + 1] - p[o * 3 + 1], ez = p[m * 3 + 2] - p[o * 3 + 2], fx = p[n * 3] - p[o * 3], fy = p[n * 3 + 1] - p[o * 3 + 1], fz = p[n * 3 + 2] - p[o * 3 + 2];
                if (Math.Abs(ex * fx + ey * fy + ez * fz) > .02 * lng * small) continue;
                double wide = small / fine; if (wide < .04 || wide > .15 || lng < small * 2.2 || Of(r, g, b, up, lng / fine, Math.Max(wide, .07), fine < 1) != BOARDS) return false;
                // the other triangle of the face has its right angle at the other end and shares the middle: both reckon along the same way
                double size = STUFF[BOARDS].Size * fine, mx = p[m * 3] + p[n * 3], my = p[m * 3 + 1] + p[n * 3 + 1], mz = p[m * 3 + 2] + p[n * 3 + 2], cut = Math.Abs(mx * 3.7 + my * 5.3 + mz * 7.9); int way = ey > 1e-6 || ey > -1e-6 && (ex > 1e-6 || ex > -1e-6 && ez > 0) ? 1 : -1;
                double from = way * (p[o * 3] * ex + p[o * 3 + 1] * ey + p[o * 3 + 2] * ez) / lng / size + 8, half = way * small / 2 / size, plank = 8 + PLANKS[(int)(cut * 10) % PLANKS.Length];
                uv[o * 2] = uv[n * 2] = from; uv[m * 2] = from + way * lng / size; uv[o * 2 + 1] = uv[m * 2 + 1] = plank - half; uv[n * 2 + 1] = plank + half; return true;
            }
            return false;
        }
        static double Far(double[] p, int a, int b) { double x = p[a * 3] - p[b * 3], y = p[a * 3 + 1] - p[b * 3 + 1], z = p[a * 3 + 2] - p[b * 3 + 2]; return Math.Sqrt(x * x + y * y + z * z); }

        // the face of three points (x, y, z each, y up): what it is faced with, and where its corners lie on the picture, in tiles; uv: six numbers; fine:
        // how much smaller the thing is than a building (step U695: the decorations, .5), and the boards and stones of it with it
        // given: what it is faced with, when that is known (step U786)
        public static int Face(double[] p, double r, double g, double b, double[] uv, double fine = 1, int given = -1)
        {
            double ax = p[3] - p[0], ay = p[4] - p[1], az = p[5] - p[2], bx = p[6] - p[0], by = p[7] - p[1], bz = p[8] - p[2], nx = ay * bz - az * by, ny = az * bx - ax * bz, nz = ax * by - ay * bx, l = Math.Sqrt(nx * nx + ny * ny + nz * nz);
            Array.Clear(uv, 0, 6); if (l < 1e-9) return NONE; nx /= l; ny /= l; nz /= l; if (given < 0 && Timber(p, r, g, b, ny, uv, fine)) return BOARDS;
            // along: level; across: up the slope
            double tx = nz, tz = -nx, t = Math.Sqrt(tx * tx + tz * tz); if (t < .3) { tx = 1; tz = 0; double q = nx * tx; tx -= q * nx; double ty0 = -q * ny; tz -= q * nz; t = Math.Sqrt(tx * tx + tz * tz + ty0 * ty0); }
            tx /= t; tz /= t; double cx = ny * tz, cy = nz * tx - nx * tz, cz = -ny * tx; if (cy < 0) { cx = -cx; cy = -cy; cz = -cz; }
            double u0 = 1e9, u1 = -1e9, v0 = 1e9, v1 = -1e9; for (int k = 0; k < 3; k++) { double u = p[k * 3] * tx + p[k * 3 + 2] * tz, v = p[k * 3] * cx + p[k * 3 + 1] * cy + p[k * 3 + 2] * cz; uv[k * 2] = u; uv[k * 2 + 1] = v; u0 = Math.Min(u0, u); u1 = Math.Max(u1, u); v0 = Math.Min(v0, v); v1 = Math.Max(v1, v); }
            int what = given >= 0 ? given : Of(r, g, b, ny, (u1 - u0) / fine, (v1 - v0) / fine, fine < 1); double size = STUFF[what].Size * fine; for (int k = 0; k < 6; k++) uv[k] = uv[k] / size + 8;
            return what;
        }
    }
}
