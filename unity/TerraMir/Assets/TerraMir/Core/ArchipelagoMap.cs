// The map of the archipelago (step U704) for the campaign's «Острова» tab, which was a list of thirty like buttons. It is painted from the land as it
// is now: the sea by its depth, beaches, meadows, jungle, rock and snow as the island is coloured (LandSurface.BayRegion), hills lit from the
// north-west, roofs, paths and trees; what nobody has seen yet lies under clouds, only guessed at. North is up. A touch gives the land it is on.
using System;

namespace TerraMir.Core
{
    public static class ArchipelagoMap
    {
        public const int S = 8;                 // pixels a cell
        internal static int Biome(int x, int z, int art) { switch (LandSurface.BayRegion(x + .5, z + .5, art)) { case "sand": return 1; case "jungle": return 2; case "rock": return 3; case "snow": return 4; default: return 0; } }

        // the picture (Core/ChartArt), W·S wide and H·S high, four bytes a pixel, the southern row first, as textures lie
        public static byte[] Paint(LandShape land, Lands lands) => new ChartArt().Take(land, lands).Paint();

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
