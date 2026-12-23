// Smoke, steam, dust, pollen, ink and spray (step U725): the page draws each of their puffs as a ball with facets. From ArtRevision 455 every mesh named here is
// drawn as a soft puff of the same place, size and colour instead (Runtime/SmokeView). A new mesh of this kind goes in this list.
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Hazes
    {
        // the mesh: how thick a puff is in its middle, 0..1
        public static readonly Dictionary<string, double> THICK = new Dictionary<string, double>
        {
            // smoke and steam
            ["bk_puff"] = .7, ["rs_brt_puff"] = .7, ["rs_fg_smoke"] = .85, ["rs_fkl_smoke"] = .55, ["rs_smb_smoke"] = .65, ["rs_fks_puff"] = .9, ["kb_steam"] = .7, ["rs_uha_steam"] = .6, ["tkl_steam"] = .5,
            // dust, sand and pollen
            ["dkb_dust"] = .75, ["gby_puff"] = .75, ["hvk_puff"] = .75, ["imp_dust"] = .75, ["kzv_puff"] = .75, ["mfl_dust"] = .7, ["skt_dust"] = .75, ["spn_dust"] = .8, ["wtg_dust"] = .75, ["zbr_dust"] = .75,
            ["rs_pol_puff"] = .6, ["rs_slc_puff"] = .6, ["pyl_cloud"] = .5,
            // ink in the water
            ["apl_ink"] = .85, ["krt_ink"] = .85, ["octopus_ink"] = .9, ["sqd_ink"] = .9,
            // spray and breath of the sea's animals, the mist over a brook
            ["bto_puff"] = .8, ["dgn_puff"] = .8, ["dgn_spray"] = .8, ["kas_spout"] = .8, ["kt_spout"] = .8, ["vsm_spray"] = .7, ["spr_mist"] = .5,
        };

        // how thick the puffs of a mesh are, by the end of its name; 0: it is drawn as it is
        public static double Of(string mesh) => mesh != null && THICK.TryGetValue(mesh.Substring(mesh.LastIndexOf(' ') + 1), out double t) ? t : 0;
    }
}
