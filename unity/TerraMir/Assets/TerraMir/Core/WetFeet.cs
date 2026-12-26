// Step U901: trees in the sea. A tree stands on a cell of land, but the ground is drawn round: a single cell of beach on a point, or one whose neighbours were dug away, lies under the water, and a green
// tree grew out of the waves there (four of them in every new valley of the campaign). Such a tree is gone, and none of the wood comes up on such a place. Bushes and the old orchards are not touched.
namespace TerraMir.Core
{
    public sealed partial class Folk
    {
        // whether a tree on that cell would have its foot in the sea
        public bool Soaked(int c) => Climbs && Flora.Place(land, c, 1).Y < LandShape.WATER + .02;

        // the trees whose foot the sea has reached go; at once, or as felled ones do. Returns how many
        public int Drown(bool atOnce)
        {
            if (!Climbs) return 0; int n = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Obj[c] != Flora.T_TREE || !Soaked(c)) continue; n++; Reserved.Remove(c); Called.Remove(c); RegrowT[c] = 0;
                if (atOnce) { land.Obj[c] = 0; Mark[c] = 0; land.ObjVersion++; } else RemoveObj(c);
            }
            return n;
        }
    }
}
