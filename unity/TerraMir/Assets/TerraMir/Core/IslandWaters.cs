// Waters of the island U455 for animals whose lake there is only a few cells large (step U673): the northern cove of the warm land, with
// a shallow shelf along its sand, for the jacanas and the black heron, and the bay of the Far land for the pink dolphins. The page's
// lakes stay the default of these classes; LandView gives them the waters below when the island is the newer one.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class IslandWaters
    {
        // the cells of a region's water from (i0, j0) to (i1, j1), lower than top
        static List<int> Cells(LandShape land, int region, int i0, int j0, int i1, int j1, int top)
        {
            var a = new List<int>();
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++)
                {
                    if (!land.Inb(i, j)) continue;
                    int c = land.Idx(i, j);
                    if (land.Region[c] == region && land.Heights[c] < top && land.BridgeAt[c] == 0) a.Add(c);
                }
            return a;
        }

        public static List<int> WarmCove(LandShape land) => Cells(land, 7, 28, 104, 38, 110, 2);

        public static Capybaras.Lake FarBay(LandShape land)
        {
            var a = Cells(land, 5, 33, 90, 43, 95, 0);
            return a.Count == 0 ? null : new Capybaras.Lake { Cells = a, Set = new HashSet<int>(a), Cx = 38, Cz = 93 };
        }
    }
}
