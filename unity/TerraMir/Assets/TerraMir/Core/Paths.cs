// Laying paths (step U23), the prototype's path tool («Построить» → «Дороги и инструменты» → «Дорожка»): a finger
// drawn over the ground lays a path on every cell it crosses (pathCell), free of charge; a stroke that starts on a
// path takes paths away instead. A path goes only on dry open land: not on water or the shallows (level under 2),
// not under a building, a tree, a bush or a boulder, and not under the clouds. A tap lays nothing: the first cell
// waits until the finger has moved 6 dp (toolDown / toolMove). Residents already walk half as fast again on a path
// and prefer it on their way (Folk), and the ground shows it (LandSurface).
using System;

namespace TerraMir.Core
{
    public sealed class PathStroke
    {
        public const string Hint = "Ведите пальцем по земле: по дорожке жители ходят в полтора раза быстрее. Начните на дорожке, чтобы стереть её.";

        public const string HintKinds = "Ведите пальцем по земле: по дорожке жители ходят в полтора раза быстрее. Проведите по готовой, чтобы сменить её вид.", HintRub = "Ведите пальцем по дорожке, чтобы стереть её.";

        readonly LandShape land; readonly Lands lands; readonly LandSurface surface;
        public bool Active, Erase;
        public int Kind;             // step U857: what is laid (Core/Lanes); a path of another kind that is crossed becomes one of this
        public bool? Rub;            // step U857: the finger takes paths away, or lays them wherever it starts; null: as in the prototype
        int li, lj, first = -1;
        public int Changed;   // cells laid or taken away (for tests and the save)

        public PathStroke(LandShape land, Lands lands, LandSurface surface) { this.land = land; this.lands = lands; this.surface = surface; }

        // toolDown: stroke = {path, erase: pathM[c] === 1, li, lj, first: c}
        public void Begin(int i, int j)
        {
            if (!land.Inb(i, j)) return;
            int c = land.Idx(i, j);
            Active = true; Erase = Rub ?? land.Path[c] == 1; li = i; lj = j; first = c;
        }

        // toolMove: the first cell once the finger has moved 6 dp, then every cell on the grid line to the finger
        public void Move(int i, int j, double moved)
        {
            if (!Active) return;
            if (first >= 0) { if (moved < 6) return; Cell(first); first = -1; }
            int n = Math.Max(Math.Abs(i - li), Math.Abs(j - lj));
            for (int k = 1; k <= n; k++)
            {
                int ci = (int)Math.Floor(li + (i - li) * (double)k / n + .5), cj = (int)Math.Floor(lj + (j - lj) * (double)k / n + .5);
                if (land.Inb(ci, cj)) Cell(land.Idx(ci, cj));
            }
            li = i; lj = j;
        }

        public void End() { Active = false; first = -1; }

        // pathCell(c)
        public void Cell(int c)
        {
            if (Erase)
            {
                if (land.Path[c] != 0) { land.Path[c] = 0; Changed++; surface?.Activate(c); }
                return;
            }
            if (Rub != null && land.Path[c] != 0 && land.Lane[c] != Kind && !lands.Hidden(c)) { land.Lane[c] = (byte)Kind; land.LaneVersion++; Changed++; return; }
            if (!CanLay(land, lands, c)) return;
            land.Path[c] = 1; land.Lane[c] = (byte)Kind; land.LaneVersion++; Changed++; surface?.Activate(c);
        }

        public static bool CanLay(LandShape land, Lands lands, int c) =>
            !land.NeighbourAt(c) && land.Path[c] == 0 && land.Heights[c] >= 2 && land.Bld[c] == 0 && land.Obj[c] == 0 && !lands.Hidden(c);
    }
}
