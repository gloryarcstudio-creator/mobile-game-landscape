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
            ["puff"] = .6,      // step U1036: over a samovar
            // dust, sand and pollen
            ["dkb_dust"] = .75, ["gby_puff"] = .75, ["hvk_puff"] = .75, ["imp_dust"] = .75, ["kzv_puff"] = .75, ["mfl_dust"] = .7, ["skt_dust"] = .75, ["spn_dust"] = .8, ["wtg_dust"] = .75, ["zbr_dust"] = .75, ["sparrow_puff"] = .75, ["prf_sand"] = .8, ["ghc_sand"] = .8, ["trt_sand"] = .8, ["mns_sand"] = .8, ["xrs_sand"] = .8, ["aet_sand"] = .8,   // the last seven: step U757
            ["rs_pol_puff"] = .6, ["rs_slc_puff"] = .6, ["pyl_cloud"] = .5,
            // ink in the water
            ["apl_ink"] = .85, ["krt_ink"] = .85, ["octopus_ink"] = .9, ["sqd_ink"] = .9,
            // clouds, see CLOUDS
            ["vsm_cloud"] = .8, ["tch_cloud"] = .85,
            // spray and breath of the sea's animals, the mist over a brook
            ["bto_puff"] = .8, ["dgn_puff"] = .8, ["dgn_spray"] = .8, ["kas_spout"] = .8, ["kt_spout"] = .8, ["vsm_spray"] = .7, ["spr_mist"] = .5,
        };

        // a cloud (step U743): the mesh is a ball or a heap of balls, and so many puffs lie on its rounding, darker below
        public static readonly Dictionary<string, int> CLOUDS = new Dictionary<string, int> { ["vsm_cloud"] = 7, ["tch_cloud"] = 34 };
        public struct Billow { public double X, Y, Z, R, Tone; }   // its place and size for a cloud of half size 1, how light it is
        public static Billow[] Billows(int n)
        {
            var l = new Billow[n];
            for (int k = 0; k < n; k++)
            {
                double y = 1 - 2 * (k + .5) / n, flat = System.Math.Sqrt(1 - y * y), a = k * 2.399963, own = .5 + .5 * System.Math.Sin(k * 12.9898), far = .42 + .2 * own;
                l[k] = new Billow { X = System.Math.Cos(a) * flat * far, Y = (y < 0 ? y * .55 : y) * far, Z = System.Math.Sin(a) * flat * far, R = (.62 - .012 * System.Math.Min(n, 20)) * (.85 + .3 * own), Tone = .72 + .42 * (y * .5 + .5) };
            }
            return l;
        }

        // how thick the puffs of a mesh are, by the end of its name; 0: it is drawn as it is
        public static double Of(string mesh) => mesh != null && THICK.TryGetValue(mesh.Substring(mesh.LastIndexOf(' ') + 1), out double t) ? t : 0;
    }
}
