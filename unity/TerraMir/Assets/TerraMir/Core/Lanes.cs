// Step U857: what a path is of. The prototype has one kind, drawn as flagstones; four more can be chosen while a path is laid, and a finger drawn along one that lies there already changes
// it. The kind is only for the eyes: residents walk on all of them alike. Land.shader draws the ground of a cell by the picture this fills: what kind, and which way its planks lie.
namespace TerraMir.Core
{
    public static class Lanes
    {
        public const int FLAGS = 0, BRICK = 1, PLANKS = 2, COBBLES = 3, GRAVEL = 4;
        public static readonly string[] NAMES = { "Плиты", "Кирпич", "Доски", "Булыжник", "Гравий" };
        public static int Known(int kind) => kind > 0 && kind < NAMES.Length ? kind : FLAGS;

        // kind and across of every cell. A cell beside a path has that path's, for the path's soft edge lies half on it. Planks lie across the way: across is 1 where it goes along i
        public static void Fill(LandShape land, byte[] kind, byte[] across)
        {
            int w = land.W, h = land.H; for (int c = 0; c < land.N; c++) { kind[c] = across[c] = 0; if (land.Path[c] == 0) continue; kind[c] = land.Lane[c]; if (kind[c] == PLANKS && Run(land, c, 1) > Run(land, c, w)) across[c] = 1; }
            for (int j = 0; j < h; j++) for (int i = 0; i < w; i++)
            {
                int c = j * w + i; if (land.Path[c] != 0) continue;
                foreach (var (x, y) in ROUND) { int a = i + x, b = j + y; if (a < 0 || b < 0 || a >= w || b >= h || land.Path[b * w + a] == 0) continue; kind[c] = land.Lane[b * w + a]; if (kind[c] == PLANKS && Run(land, b * w + a, 1) > Run(land, b * w + a, w)) across[c] = 1; break; }
            }
        }
        static readonly (int, int)[] ROUND = { (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (-1, 1), (1, -1), (-1, -1) };

        // how many cells of the path lie in one line with this one, both ways, five at most each
        static int Run(LandShape land, int c, int step)
        {
            int n = 0; for (int way = -1; way <= 1; way += 2) for (int k = 1; k <= 5; k++) { int q = c + way * step * k; if (q < 0 || q >= land.N || step == 1 && q / land.W != c / land.W || land.Path[q] == 0 || land.Lane[q] != PLANKS) break; n++; } return n;
        }
    }
}
