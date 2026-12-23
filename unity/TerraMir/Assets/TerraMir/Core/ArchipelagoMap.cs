// The map of the archipelago (step U704) for the campaign's «Острова» tab, which was a list of thirty like buttons. It is painted from the land as it
// is now: the sea by its depth, beaches, meadows, jungle, rock and snow as the island is coloured (LandSurface.BayRegion), hills lit from the
// north-west, roofs, paths and trees; what nobody has seen yet lies under clouds, only guessed at. North is up. A touch gives the land it is on.
using System;

namespace TerraMir.Core
{
    public static class ArchipelagoMap
    {
        public const int S = 3;                 // pixels a cell
        static readonly int[] SEA = { 0x2f74b8, 0x3681c0, 0x4192c9, 0x55a9d1, 0x6fc0d5, 0x93dad6 };       // −4 … 1
        static readonly int[][] LAND =
        {
            new[] { 0xeed6a0, 0x9bd763, 0x82c950, 0x6db945, 0x5da63e, 0x4f9338 },                         // meadow: the beach, then up the terraces
            new[] { 0xeed6a0, 0xe9c98c, 0xe2ba78, 0xd9aa68, 0xcd9b5c, 0xbf8b50 },                         // sand
            new[] { 0xeed6a0, 0x6fc75a, 0x57b34c, 0x459f42, 0x388a3a, 0x2d7633 },                         // jungle
            new[] { 0xe3cda0, 0xb9b07f, 0xada37c, 0x9f9476, 0x908570, 0x807668 },                         // rock
            new[] { 0xe9e6da, 0xf4f8fa, 0xe9f0f5, 0xdde7ef, 0xd0dde8, 0xc2d2e0 },                         // snow
        };
        const int CLOUD = 0xeef4f8, ROOF = 0xd8573a, PATH = 0xd9c08c, TREE = 0x2f7a37;

        static int Biome(int x, int z, int art) { switch (LandSurface.BayRegion(x + .5, z + .5, art)) { case "sand": return 1; case "jungle": return 2; case "rock": return 3; case "snow": return 4; default: return 0; } }

        // the picture, W·S wide and H·S high, four bytes a pixel, the southern row first, as textures lie
        public static byte[] Paint(LandShape land, Lands lands)
        {
            int W = land.W, H = land.H, w = W * S, h = H * S; var img = new byte[w * h * 4]; var kind = new byte[land.N]; var veil = new float[land.N]; var high = new float[land.N];
            for (int c = 0; c < land.N; c++) { if (land.Heights[c] >= 2) kind[c] = (byte)Biome(c % W, c / W, land.ArtRevision); high[c] = land.Heights[c]; }
            for (int c = 0; c < land.N; c++) if (land.Heights[c] >= 2 && lands.Hidden(c))   // over the unseen lands and two cells of the sea round them
                for (int q = -2; q <= 2; q++) for (int t = -2; t <= 2; t++) { int i = c % W + t, j = c / W + q; if (Math.Abs(q * t) < 4 && land.Inb(i, j)) veil[land.Idx(i, j)] = 1; }
            for (int py = 0; py < h; py++)
            {
                float z = (py + .5f) / S - .5f; int j = Math.Max(0, Math.Min(H - 2, (int)Math.Floor(z))); float fz = Math.Max(0, Math.Min(1, z - j)); int row = (h - 1 - py) * w * 4;
                for (int px = 0; px < w; px++)
                {
                    float x = (px + .5f) / S - .5f; int i = Math.Max(0, Math.Min(W - 2, (int)Math.Floor(x))); float fx = Math.Max(0, Math.Min(1, x - i)); int c = j * W + i, own = (py / S) * W + px / S;
                    float a = high[c], b = high[c + 1], d = high[c + W], e = high[c + W + 1], y = (a + (b - a) * fx) * (1 - fz) + (d + (e - d) * fx) * fz;
                    double r, g, bl; int col;
                    if (y < 1.5f)
                    {
                        float q = Math.Max(0, Math.Min(4.999f, y + 4)); Mix(SEA[(int)q], SEA[(int)q + 1], q - (int)q, out r, out g, out bl);
                        if (y > 1.22f) { r += 40; g += 30; bl += 24; }                                       // the surf
                    }
                    else
                    {
                        int near = land.Heights[own] >= 2 ? own : fx < .5f ? (land.Heights[c] >= 2 ? c : c + 1) : land.Heights[c + 1] >= 2 ? c + 1 : c; int up = Math.Max(0, Math.Min(5, (int)Math.Round(y) - 2));
                        col = LAND[kind[near]][up]; Rgb(col, out r, out g, out bl); double light = 1 + .055 * ((b + e - a - d) + (d + e - a - b)) * -.5; r *= light; g *= light; bl *= light;
                        int ob = land.Obj[own]; if (land.Bld[own] != 0) Rgb(ROOF, out r, out g, out bl); else if (land.Path[own] != 0) Rgb(PATH, out r, out g, out bl); else if (ob == Flora.T_TREE && (px % S != S - 1 && py % S != S - 1)) { Rgb(TREE, out double tr, out double tg, out double tb); r = r * .45 + tr * .55; g = g * .45 + tg * .55; bl = bl * .45 + tb * .55; }
                    }
                    float v = (veil[c] + (veil[c + 1] - veil[c]) * fx) * (1 - fz) + (veil[c + W] + (veil[c + W + 1] - veil[c + W]) * fx) * fz;
                    if (v > 0)
                    {
                        double puff = .5 + .25 * Math.Sin(x * .9 + 1.7 * Math.Sin(z * .5)) + .25 * Math.Sin(z * 1.1 + 1.3 * Math.Sin(x * .6)), k = v * (.8 + .14 * puff), lit = .94 + .08 * puff; Rgb(CLOUD, out double cr, out double cg, out double cb);
                        r += (cr * lit - r) * k; g += (cg * lit - g) * k; bl += (cb * lit - bl) * k;
                    }
                    int o = row + px * 4; img[o] = Byte(r); img[o + 1] = Byte(g); img[o + 2] = Byte(bl); img[o + 3] = 255;
                }
            }
            return img;
        }

        static byte Byte(double v) => (byte)Math.Max(0, Math.Min(255, v));
        static void Rgb(int c, out double r, out double g, out double b) { r = c >> 16 & 255; g = c >> 8 & 255; b = c & 255; }
        static void Mix(int a, int c, double t, out double r, out double g, out double b) { Rgb(a, out r, out g, out b); Rgb(c, out double r2, out double g2, out double b2); r += (r2 - r) * t; g += (g2 - g) * t; b += (b2 - b) * t; }

        // what the lands are like, as the map shows them once they are open
        public static readonly string[] ABOUT =
        {
            "Здесь ратуша, первые дома и причал.", "Песчаный берег и рощи на холмах: место для второй деревни.", "Снежная гора над проливом.", "Песчаный остров с зелёными рощами.",
            "Снежные склоны на западе, скалы посередине, тёплые пески на востоке.", "Джунгли на холмах и длинная песчаная коса.", "Скалистый остров, где гнездятся птицы.",
            "Песчаные холмы, дымящаяся гора и большие джунгли на юге.", "Кольцо песка с рифами, а южнее снежный остров.",
        };
        static readonly string[] GOODS = { "дерево", "доски", "камень", "еда" };

        // what an expedition brings home from there
        public static string Gift(int k) { string s = ""; for (int q = 0; q < 4; q++) if (Voyage.VOY_GIFT[k][q] > 0) s += (s == "" ? "" : ", ") + GOODS[q] + " " + Voyage.VOY_GIFT[k][q]; return s; }

        // the middle of a land in cells, 0: the home island
        public static double X(int k) => k == 0 ? 11 : Voyage.LANDS[k].Cx;
        public static double Z(int k) => k == 0 ? 11 : Voyage.LANDS[k].Cz;
        const int HOME = 25;                    // the home island ends here to the east and to the south

        // the land at a place of the map, −1: open sea. Its shoals count, and a finger that has just missed it too
        public static int At(LandShape land, double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (!land.Inb(i, j)) return -1;
            int k = land.Region[land.Idx(i, j)]; if (k != 0) return k; if (i < HOME && j < HOME) return 0;
            int best = -1; double far = 13;
            for (int q = 0; q < Voyage.LANDS.Length; q++) { double d = Math.Sqrt((x - X(q)) * (x - X(q)) + (z - Z(q)) * (z - Z(q))); if (d < far) { far = d; best = q; } }
            return best;
        }
    }
}
