using System.Collections.Generic;

namespace TerraMir.Core
{
    // Step U1181: feathers, locks of hair, fins and blades of grass are sheets with one side. From the other side nothing of them was seen: beside a bird's tail hung five dark needles, the edges of
    // the feathers of its far wing, whose inner side was not there. These models have such sheets where one can look at them from behind (more than one hundredth of what is seen of them, from around
    // and from above); from close by they are drawn from both sides (Runtime/Draws, _Cull in Shaders/Smooth). UndersidesTests finds the ones that are missing here.
    public static class Undersides
    {
        public const double NEAR = 12;                       // from farther away nobody sees the difference
        const string THESE =
            "own_bd_flags own_home_leaf own_toy_bed own_fsh_1 own_fsh_2 own_fsh_3 own_fsh_5 own_fsh_6 own_fsh_8 "      // step U1232
            + "own_dg_eye0 own_dg_eye1 own_dg_eye2 own_dg_eye3 own_dg_eye4 own_dg_eye5 own_ps_eye0 own_ps_eye1 own_ps_eye2 own_ps_eye3 own_ps_eye4 own_ps_eye5 own_ps_lidu0 own_ps_lidu1 own_ps_lidu2 own_ps_lidu3 own_ps_lidu4 own_ps_lidu5 own_ps_lidd0 own_ps_lidd1 own_ps_lidd2 own_ps_lidd3 own_ps_lidd4 own_ps_lidd5 own_ps_pupil own_tr_13 own_hs_bush own_hs_show1 "      // step U1275: they lie on the ball of the eye
            + "own_hn_cell own_hn_lid "      // step U1273
            + "own_gd_vein own_gd_c0 own_gd_c1 own_gd_c2 own_gd_c3 own_gd_c4 own_gd_c5 own_gd_c6 own_gd_c7 own_gd_c8 own_gd_c9 own_gd_c10 own_gd_c11 own_gd_c12 own_gd_c13 own_gd_c14 "      // step U1269
            + "own_sy_c0 own_sy_c1 own_sy_c2 own_sy_c3 own_sy_c4 own_sy_c5 own_sy_c6 own_sy_c7 own_sy_c8 own_sy_c9 own_sy_d0 own_sy_d1 own_sy_d2 own_sy_p2 own_sy_sail own_sy_stripes own_sy_pennant own_rg_arrow own_fh_6 own_fsh_18 own_fsh_21 "      // step U1260
            + "own_ob_00 own_ob_01 own_ob_02 own_ob_03 own_ob_10 own_ob_11 own_ob_12 own_ob_13 own_ob_20 own_ob_21 own_ob_22 own_ob_23 own_ob_30 own_ob_31 own_ob_32 own_ob_33 own_ob_40 own_ob_41 own_ob_42 own_ob_43 own_ob_50 own_ob_51 own_ob_52 own_ob_53 own_ob_60 own_ob_61 own_ob_62 own_ob_63 own_ob_70 own_ob_71 own_ob_72 own_ob_73 "      // step U1238
            + "aet_body aet_wing agm_body agm_head albatross amf_fish apl_fish apl_wing arm_ball arm_body atr_body atr_leg_f atr_leg_h atr_tail badger bao_bat bao_tree bao_wing bat bbn_body bbn_head bcl_body bear beaver beaver_branch bgv_body bittern_body "
            + "bittern_neck bk_frame blackbird boar_sow brc_fish brc_sardine brd_tail brv_body bustard bustard_puff capybara capybara_bird chm_body chm_branch chm_fly chs_grouper chs_wrasse cht_mantle clf_tail cmp_nest coot cormorant cormorant_fish "
            + "cow_tail cpl_body cpl_canopy cpl_fish cpl_head crow csp_bell csr_body cuckoo cygnet deer der_head dkb_body dkb_jackal dkd_head dmn_eagle dog dog_tail dragonfly_wings drg_body drg_stick drm_body duck duckling egr_body eid_drake eid_duck "
            + "eid_duckling ele_ear fbt_body fbt_wing_l fbt_wing_r ff_body fgu_body fil_body fil_head flying_fish flying_fish_fin fox frb_body frb_fish frg_female frg_male frt_fish ftn_body ftn_chick ftn_fish gal_body gby_goby gel_seg ggl_body "
            + "ggl_duckling gko_fly glg_body glh_body glh_head glt_fish gnt_body goatbody goldfinch gr_body grebe grebe_head grf_neck grn_fin gull gyp_body hedgehog hen heron hk_body hmb_body hmk_body hoopoe hoopoe_crest hpy_body hpy_chick hpy_chick_head "
            + "hpy_head hunt_sparrow hvk_body hvk_fin hwl_body hwl_head hwl_jaw hwl_tail hyn_leg ibs_body ibs_fly ibs_neck jcn_body jcn_chick jy_body kdu_horn kdu_tail kestrel kingfisher kingfisher_fish kkn_chick kkr_nut klb_body klb_tail klo_body "
            + "kms_body kms_shell kpc_arm kpc_head kpc_shell kpc_stone krl_fish krn_chick krn_father krt_fin kry_crow kvl_tuft kz_body kzv_body kzv_tail lapwing lark lcn_body lcn_tail leo_tree lgk_duck lnf_body lnf_fan lnf_prey lnf_tail lns_tail loon "
            + "lrk_body lsy_cub lsy_vixen ltg_body lvb_body magpie manta_fin mcw_body mcw_fold mdk_body mdk_fin mdz_arm mdz_bell mfl_body mfl_head mns_fin mob_crow mol_body mol_gull mrn_rock msb_body nh_chick nh_hen nightingale nkt_female nkt_male "
            + "nkt_shrub nod_body nod_fish npg_body npl_body npl_follower npl_tail nsh_body nsh_head nsh_tail odp_stone olp_body oriole orl_body orl_fish orl_head osprey osprey_fish ost_body_f ost_body_m ost_leg_f ost_leg_m ost_wing_f ost_wing_m otc_body "
            + "otter_fish owl own_acc_bel own_clm_flag own_clm_lead own_clm_mate own_cml_jars own_cml_man own_cml_packs own_cml_rug own_cml_upfore own_crt_head own_dsg_grey own_dsg_red own_dsg_redtail own_dsg_tail own_ex_find1 own_ex_find6 own_ffl_wing own_flm_body own_flm_fly "
            + "own_flm_hand own_flm_wing own_frg_fly own_frg_he own_frg_head own_frg_left own_frg_right own_frg_she own_frg_show own_hw_bow own_hw_flowers own_hw_kitten own_hw_loaf own_hw_post own_hw_quilt own_hw_ribbon own_ibx_billy own_ibx_body own_jrb_foot own_ld_dress own_ld_shirt own_ld_trousers own_mph_left own_mph_right own_mrm_body "
            + "own_mrm_tail own_owl_fly own_owl_wing own_polly_0 own_polly_1 own_polly_2 own_pollybare_0 own_pollybare_1 own_pollybare_2 own_pollywings_0 own_pollywings_1 own_pollywings_2 own_pta_bird own_pta_fly own_pta_wing own_reef_0 own_reef_1 own_reef_2 own_reef_3 own_ship_shine own_smb_hull0 own_smb_hull1 own_smb_hull2 own_smb_hull3 own_smb_hull4 own_smb_rim own_stb_body own_stb_head oxp_body "
            + "peacock peacock_feather peahen peahen_head pelican_fish pfn_body pfn_fish pgl_badger pgl_ball pgl_body pgz_body pgz_fish pgz_stick pheasant pka_hay png_body ppz_body prf_body prf_fin prg_body prg_prey psk_bird ptb_black ptb_wing qla_body "
            + "raccoon raccoon_head raccoon_tail rbk_body rfh_body rfh_fish rfh_head rfh_neck rhea rhea_chick rhea_leg rhn_bird rkb_snail rks_body rmr_body roe_head rooster rooster_wing rs_arb_knife rs_bee_frame rs_bh_horse rs_bis_body rs_bis_head "
            + "rs_brt_comb rs_brt_hole rs_brt_honey rs_bsk_flowers rs_crn_body rs_elk_head rs_fkl_fish rs_fks_dove rs_fks_scarf rs_gs_goose rs_hrb_bun rs_hrb_fl rs_hrb_line rs_hrb_tuft rs_hrs_body rs_hrs_head rs_kd_half rs_kn_rope rs_kp_basket rs_kp_top "
            + "rs_kup_wreath rs_lan_paper rs_ld_basket rs_ls_chick rs_lw_brush rs_og_parrot rs_ork_drum rs_osl_carrot rs_osl_head rs_osl_tail rs_pg_horse rs_pg_rook rs_pmk_green rs_pmk_ripe rs_pn_roll rs_ri_rider rs_rzb_knife rs_sbk_tail rs_shl_spiral "
            + "rs_snv_fish rs_snv_rope rs_uha_fish rs_vnk_broom rs_vnk_twig rs_vz_scarf rs_wm_hat rs_wr_ring rs_wr_stem rs_ws_basket rs_zbk_body sdp_body sf_body shk_bird skt_body skt_head skt_leg sku_body sku_fish slf_sail slv_body slv_branch slv_head "
            + "snail souslik sov_body sov_head sparrow spn_body spn_fin spn_tail sqd_jack squirrel srg_body srp_body srp_prey srv_bird srv_body srv_grass stick_dog_tail stork stork_flying swallow swan swim_dog_tail swim_moose_head syc_body syc_head "
            + "tcn_body tcn_head tern tern_fish thistle_seed tkl_pool tng_fish trb_body trb_fish trb_tail trd_fish trd_mantle trd_valve trk_body trt_front trt_rear tt_hen tt_male tun_bait tun_body turkey turkey_fan turkey_wing turtle_leg umb0 umb1 umb2 "
            + "umb3 umb4 umb5 umb6 wagtail wagtail_tail wf_body wf_head woodcock woodpecker own_sd_lit0 own_sd_lit1 own_toy_garland own_tr_16 own_wr_basket own_wr_f0 own_wr_f1 own_wr_f2 own_wr_f3 own_wr_f4 own_wr_f5 own_wr_f6 own_wr_f7 own_wr_f8 own_wr_s0 own_wr_s1 own_wr_s2 own_wr_s3 own_wr_s4 own_wr_s5 own_wr_s6 own_wr_s7 own_wr_s8 own_wr_s9 own_wr_wing own_wr_wingl own_ws_torn wsh_pilot wsh_tail wtg_body wtg_head wtg_tail wtn_body wtn_fish wvr_bird xrs_tail xrs_tail2 zbr_head zbr_tail ";
        static readonly HashSet<string> OF = new HashSet<string>(THESE.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries));
        public static bool Seen(string type) => type != null && OF.Contains(type);
        public static IEnumerable<string> Names => OF;
    }
}
