// Drops of water and glints (step U729): the page draws a drop as a ball of twenty white triangles and a glint as a cut-out star. From ArtRevision 455 the meshes that this
// knows are drawn as a clear drop with a bright spot, or as a soft star, of the same place, size and colour (Runtime/DropletView). A new mesh whose name ends in "drop" is one by itself.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Droplets
    {
        public const int NONE = 0, DROP = 1, STAR = 2;
        static readonly Dictionary<string, int> OTHERS = new Dictionary<string, int> { ["dew_bead"] = DROP, ["grn_splash"] = DROP, ["dew_glint"] = STAR, ["lv_glint"] = STAR, ["lum_glint"] = STAR, ["rs_wn_glint"] = STAR, ["magpie_spark"] = STAR, ["rs_fks_spark"] = STAR };
        public static IEnumerable<string> Named => OTHERS.Keys;

        // what a mesh is, by the end of its name
        public static int Of(string mesh)
        {
            if (mesh == null) return NONE; string n = mesh.Substring(mesh.LastIndexOf(' ') + 1); return OTHERS.TryGetValue(n, out int k) ? k : n.EndsWith("drop", System.StringComparison.Ordinal) ? DROP : NONE;
        }
    }
}
