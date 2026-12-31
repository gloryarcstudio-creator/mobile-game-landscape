// Step U1206: what a new land has in store, for the page that is opened when the player has seen its shore: whom one may meet there (entries of the notebook of sightings; that they do live on that land was looked up in the
// game itself, unity/tools/headless/Dwellers.cs) and the old building that waits for a master.
using System;

namespace TerraMir.Core
{
    public static class Newfound
    {
        public const int MET = 6;
        // by the lands of Core/Voyage: the southern one, the mountain, the forest and the big island, the far land, the island of birds, the warm land, the atoll
        public static readonly string[][] DWELLERS =
        {
            null,
            new[] { "horse", "morpho", "hoopoe194", "kingfisher130", "squirrel", "crab182" },
            new[] { "eagles", "ibex", "bear84", "kestrel148", "ptarmigan", "chip253" },
            new[] { "moose", "boar91", "pheasant227", "hoopoe194", "otter118", "anthill163" },
            new[] { "bison", "reindeer", "crane", "dogsled", "marmot", "deer" },
            new[] { "tcn397", "slv407", "jgr402", "cpb389", "tpr399", "ibs396" },
            new[] { "png385", "gnt361", "igu383", "gsl358", "frg391", "kas367" },
            new[] { "ele424", "grf426", "zbr425", "rhn430", "cht485", "chm417" },
            new[] { "amf427", "dgn431", "trt521", "lnf444", "kkr436", "npg518" },
        };

        // the building in ruins on that land, or null: none, or it has been restored
        public static Building Ruin(Construction sites, int k)
        {
            if (sites == null || k < 1 || k > Construction.NewRuins.Length) return null; string t = Construction.NewRuins[k - 1]; return sites.List.Find(b => b.T == t && b.Ruin);
        }
        // whether somebody can walk there from the hall already: then no bridge is wanted
        public static bool Joined(Construction sites, int k)
        {
            var land = sites.Land; var r = sites.Reach(); for (int c = 0; c < land.N; c++) if (r[c] == 1 && land.Region[c] == k && land.Heights[c] >= 2) return true; return false;
        }
    }
}
