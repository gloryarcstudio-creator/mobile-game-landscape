// Step U1146: the things of the scenes that are made of wood: boats, benches, ladders, racks, boxes. They are drawn with the animals' material, not with that of the buildings, so nobody had listened for
// their boards (Core/Planks): from a step away a boat at the pier was as smooth as a toy of plastic beside the pier's own planks. A list by name, because a deer's leg is a brown stick, too.
using System;
using System.Collections.Generic;
using System.Linq;

namespace TerraMir.Core
{
    public static class Carpentry
    {
        static readonly HashSet<string> THINGS = new HashSet<string>
        {
            "own_smb_rim", "rs_smb_trestle", "own_dsg_sled", "own_crt_body", "shp_goods", "shp_helm", "shp_helm2",
            "rs_psd_bench", "rs_rzb_stool", "rs_rzb_block", "rs_vz_stool", "rs_pol_rack", "rs_vnk_rack", "rs_nts_rack", "grb_rack", "rs_kra_frame", "rs_app_ladder", "rs_cs_ladder", "rs_lm_pole", "rs_fg_tripod", "rs_uha_tripod",
            "rs_nb_box", "rs_og_box", "rs_brt_board", "bk_roof", "bk_frame", "rs_bee_frame", "bk_smoker", "bzr_toys", "bzr_honey", "bzr_pies", "rs_pg_plough", "rs_lw_brush", "rs_pht_stump", "brd_stump",
        };
        // what is turned or coopered has no boards that could tell where they lie: tubs, churns, mallets, stools. There the fibres are laid from the three sides (Shaders/Fibres.cginc) over whatever is brown
        static readonly HashSet<string> TURNED = new HashSet<string>
        {
            "rs_bnd_lid", "rs_bnd_mallet", "rs_wt_mallet", "rs_brt_tub", "rs_pht_churn", "rs_pht_lid", "rs_pht_dash", "rs_mk_stool", "rs_pl_horse", "rs_rsw_bar", "rs_uha_seat", "rs_vdr_barrel", "rs_wn_bkt", "rs_kd_half", "rs_ws_paddle", "rs_thr_beater", "rs_thr_handle",
            "plt_raft", "own_crt_wheel", "own_crt_shaft",
        };
        public static bool Is(string type) => type == "ship" || type == "trade" || THINGS.Contains(type) || Skiffs.Is(type) || TURNED.Contains(type) || type.StartsWith("own_sy_", StringComparison.Ordinal) && !(type is "own_sy_sail" or "own_sy_stripes" or "own_sy_pennant");
        public static IEnumerable<string> Things => THINGS.Concat(TURNED);
        public static bool Turned(string type) => TURNED.Contains(type);

        // which way its fibres run: 0 along x, 1 upwards, 2 along z; what is no longer than it is high stands
        public static int Way(List<double> pos)
        {
            var lo = new[] { 9d, 9, 9 }; var hi = new[] { -9d, -9, -9 }; for (int k = 0; k < pos.Count; k++) { lo[k % 3] = Math.Min(lo[k % 3], pos[k]); hi[k % 3] = Math.Max(hi[k % 3], pos[k]); }
            double x = hi[0] - lo[0], y = hi[1] - lo[1], z = hi[2] - lo[2]; return x > y * LONG && x > z * 1.05 ? 0 : z > y * LONG ? 2 : 1;
        }
        const double LONG = 1.6;
    }
}
