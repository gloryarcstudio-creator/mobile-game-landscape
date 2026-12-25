// Checks the turkey (step U47) against the running prototype: one a farm for the hens' farms; the display step by step
// as updateTurkey144 draws it (a farm at 15,13, TK.cool held off, tkStart(0), steps of .05 s: the body's scale / 1.3,
// rotation.x / .6, the fan's x scale and its matrix element [5] on the body, the wing's place; the display ends after
// the step at 5.05 s); the first display near the view told once; a walking resident nearby, a rooster's crow and the
// day's cool-down start it; and its slower walk.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TurkeyTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Hens hens; Turkeys tks; List<string> said;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            hens = new Hens(land, lands, sites);
            var keys = new HashSet<string>();
            tks = new Turkeys(hens) { ChronOnce = keys.Add };
            said = new List<string>();
            tks.Toast += m => said.Add(m);
        }

        Building Farm(int i, int j)
        {
            var b = new Building { T = "farm", I = i, J = j, Done = true, Prog = 1 };
            sites.List.Add(b); sites.IndexBuildings();
            return b;
        }

        [Test]
        public void OneAFarm()
        {
            var a = Farm(15, 13);
            tks.Update(2.1, 0, 0, 0, 0, 60, 0);
            Assert.AreEqual(a, tks.List[0].B);
            Assert.IsTrue(tks.List[0].Ok);
            Assert.IsTrue(tks.List.Skip(1).All(h => h.B == null));
            Assert.AreEqual(1.0, tks.List[0].Rot, 1e-12, "rot k 1.9 + 1 while it stands");
        }

        [Test]
        public void TheDisplayStepByStep()
        {
            Farm(15, 13);
            tks.Cool = 1e9;
            tks.Update(2.1, 0, 0, 15.5, 16, 30, 0);
            Assert.IsTrue(tks.Start(0));
            // step, e, puff, pitch, fan scale x, fan element [5], wing x, wing y (the prototype's matrices)
            double[][] want = {
                new[] { 0, .05, 1.0028, -0.00336, .3196, .19112, .09042, .18916 },
                new[] { 10, .55, 1.1, -.12, 1, .99281, .105, .16 },
                new[] { 50, 2.55, 1.1, -.12, 1, .99281, .105, .16 },
                new[] { 90, 4.55, 1.084375, -.10125, .89062, .91449, .10266, .16469 },
                new[] { 95, 4.8, 1.025926, -0.031111, .48148, .41871, .09389, .18222 },
                new[] { 99, 5.0, 1.0, 0, .3, .16426, .09, .19 } };
            double t = 0; int got = 0, ended = -1;
            var h = tks.List[0];
            for (int k = 0; k < 110; k++)
            {
                t += .05; tks.Update(.05, t, 0, 15.5, 16, 30, 0);
                if (tks.Display != 0) { ended = k; break; }
                var row = want.FirstOrDefault(r => (int)r[0] == k);
                if (row == null) continue;
                string at = " at step " + k;
                Assert.AreEqual(row[1], tks.E, 1e-4, "e" + at);
                Assert.AreEqual(row[2], h.Puff, 1e-5, "puff" + at);
                Assert.AreEqual(row[3], h.Pitch, 1e-5, "pitch" + at);
                Assert.AreEqual(row[4], Turkeys.FanWide(h.Fan), 2e-5, "fan wide" + at);
                Assert.AreEqual(row[5], System.Math.Cos(Turkeys.FanTilt(h.Fan)) * Turkeys.FanTall(h.Fan), 2e-5, "fan [5]" + at);
                Assert.AreEqual(row[6], Turkeys.WingX(h.Wd), 2e-5, "wing x" + at);
                Assert.AreEqual(row[7], Turkeys.WingY(h.Wd), 2e-5, "wing y" + at);
                got++;
            }
            Assert.AreEqual(6, got);
            Assert.AreEqual(100, ended, "the display ends after the step at 5.05 s");
            CollectionAssert.AreEqual(new[] { Turkeys.SHOW_TOAST }, said, "told at .7 s, the view being near");
            Assert.IsTrue(tks.Said);
        }

        [Test]
        public void NotToldFarFromTheView()
        {
            Farm(15, 13);
            tks.Cool = 1e9;
            tks.Update(2.1, 0, 0, 60, 100, 30, 0);
            Assert.IsTrue(tks.Start(0));
            for (int k = 0; k < 110; k++) tks.Update(.05, k * .05, 0, 60, 100, 30, 0);
            Assert.AreEqual(0, said.Count);
            Assert.IsFalse(tks.Said);
        }

        [Test]
        public void WhatStartsIt()
        {
            Farm(15, 13);
            tks.Cool = 1e9;
            bool near = true;
            tks.Walker = (x, z) => near;
            tks.Update(2.1, 0, 0, 60, 100, 60, 0);
            tks.Update(2.1, 2.1, 0, 60, 100, 60, 0);
            Assert.AreEqual(0, tks.Display, "a resident walked by");
            Assert.AreEqual(20 - 2.1, tks.List[0].K, 1e-9, "then not again for 20 s");
            double t = 4.2;
            while (tks.Display >= 0) { t += .05; tks.Update(.05, t, 0, 60, 100, 60, 0); }
            tks.Update(2.1, t += 2.1, 0, 60, 100, 60, 0);
            Assert.AreEqual(-1, tks.Display, "the same turkey waits 20 s");

            near = false;
            var b = new Turkeys(hens);
            b.Cool = 1e9;
            b.Update(2.1, 0, 0, 15.5, 16, 30, 0);
            b.Update(.05, .05, 0, 15.5, 16, 30, 1);
            Assert.That(b.Ans, Is.InRange(1.4 - .05, 2.4 - .05), "answering the rooster's crow");
            double bt = .05;
            while (b.Display < 0 && bt < 3) { bt += .05; b.Update(.05, bt, 0, 15.5, 16, 30, 1); }
            Assert.AreEqual(0, b.Display);

            var c = new Turkeys(hens);
            c.Update(2.1, 0, 0, 15.5, 16, 30, 0);
            Assert.AreEqual(15 - 2.1, c.Cool, 1e-9);
            double ct = 0;
            while (c.Display < 0 && ct < 20) { ct += .05; c.Update(.05, ct, 0, 15.5, 16, 30, 0); }
            Assert.AreEqual(0, c.Display, "by day, near the view");
            Assert.That(c.Cool, Is.InRange(12.0, 25.0));
            var d = new Turkeys(hens);
            d.Update(2.1, 0, .7, 15.5, 16, 30, 0);
            for (int k = 0; k < 400; k++) d.Update(.05, k * .05, .7, 15.5, 16, 30, 0);
            Assert.AreEqual(-1, d.Display, "not in the evening");
        }

        [Test]
        public void ItWalksSlowly()
        {
            Farm(15, 13);
            tks.Cool = 1e9;
            double t = 0, dt = .05;
            tks.Update(dt, t, 0, 0, 0, 60, 0);
            var h = tks.List[0];
            double lx = h.X, lz = h.Z;
            bool walked = false;
            for (int s = 0; s < 1200; s++)
            {
                t += dt; tks.Update(dt, t, 0, 0, 0, 60, 0);
                double step = System.Math.Sqrt((h.X - lx) * (h.X - lx) + (h.Z - lz) * (h.Z - lz));
                bool again = h.X == h.Tx && h.Z == h.Tz && step > Turkeys.WALK * dt + 1e-9;
                if (!again) Assert.LessOrEqual(step, Turkeys.WALK * dt + 1e-9);
                if (step > 0) walked = true;
                Assert.IsTrue(h.Hop >= 0 && h.Hop <= .016 + 1e-12);
                Assert.IsTrue(h.Pitch >= 0 && h.Pitch <= .45);
                lx = h.X; lz = h.Z;
            }
            Assert.IsTrue(walked);
        }

        [Test]
        public void TheLook()
        {
            var list = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes);
            // then the hare (step U144), the deer and its antlers (U145), the cat and its tail (U146), the sheep (U147), the duck (U148), the dove (U149), the squirrel (U150), the swallow (U151), the heron and its wings (U152), the dragonfly and its wings (U153), the woodpecker and its wings (U154), the gull and its wings (U155), the water lily (U156), the frog (U157), the stork standing and flying (U158), the owl and its eyes (U159), the bat (U160)
            CollectionAssert.AreEqual(new[] { "hen", "rooster", "rooster_wing", "turkey", "turkey_fan", "turkey_wing", "hare", "deer", "deer_antlers", "cat", "cat_tail", "sheep", "duck", "dove", "squirrel", "swallow", "heron", "heron_wings", "dragonfly", "dragonfly_wings", "woodpecker", "woodpecker_wings", "gull", "gull_wings", "lily", "frog", "stork", "stork_flying", "owl", "owl_eyes", "bat", "hedgehog", "hedgehog_apple", "fox", "fox_mouse", "dog", "dog_tail", "grasshopper", "snail", "bee", "mushroom", "fly_agaric", "sky_bird", "feeder_bird", "duckling", "dolphin", "beaver", "beaver_branch", "beaver_lodge", "beaver_chip", "reed", "swan", "cygnet", "swan_fly", "swan_wing", "crow", "crow_wing", "bear", "boar_sow", "boar_pig", "boar_dirt", "boar_patch", "cow", "cow_tail", "cuckoo", "cuckoo_wing", "lark", "lark_wing", "magpie", "magpie_wing", "magpie_coin", "magpie_spark", "nightingale", "nightingale_throat", "nightingale_wing", "otter", "otter_fish", "kestrel", "kestrel_tail", "kestrel_wing_l", "kestrel_wing_r", "kestrel_vole", "blackbird", "blackbird_wing", "blackbird_worm", "kingfisher", "kingfisher_wing", "kingfisher_fish", "kingfisher_twig", "wagtail", "wagtail_tail", "wagtail_wing", "wagtail_midge", "oriole", "oriole_wing", "hoopoe", "hoopoe_crest", "hoopoe_wing", "hoopoe_grub", "crab", "crab_claw", "cormorant", "cormorant_wing", "cormorant_fish", "sparrow", "sparrow_wing", "sparrow_puff", "sparrow_patch", "lapwing", "lapwing_wing", "pheasant", "pheasant_wing", "strider", "tern", "tern_wing", "tern_fish", "tern_drop", "osprey", "osprey_wing", "osprey_feet", "osprey_fish", "osprey_drop", "puddler", "puddler_wing0", "puddler_wing1", "puddler_wing2", "puddler_wing3", "puddler_wing4", "puddler_wing5", "puddler_wing6", "puddler_wing7", "puddler_wing8", "puddler_wing9", "puddler_wing10", "raccoon", "raccoon_head", "raccoon_tail", "raccoon_leg", "raccoon_food", "raccoon_drop", "kite", "kite_wing", "mob_crow", "mob_crow_wing", "souslik", "souslik_mound", "hunt_sparrow", "hunt_sparrow_wing", "grebe", "grebe_head", "grebe_weed", "grebe_drop", "swim_moose", "swim_moose_head", "swim_moose_antlers", "swim_moose_drop", "swim_dog", "swim_dog_tail", "swim_dog_drop", "tease_magpie_wing", "tease_bone", "roe_doe", "roe_fawn", "roe_rump", "roe_neck", "roe_head", "roe_leg", "pelican", "pelican_head", "pelican_pouch", "pelican_wing", "pelican_fish", "pelican_drop", "dabble_feet", "dabble_drop", "loon", "loon_head", "loon_wing", "loon_drop", "coot", "coot_wing_r", "coot_wing_l", "coot_feet", "coot_drop", "turtle", "turtle_head", "turtle_leg", "turtle_log", "turtle_drop", "peacock", "peacock_feather", "peahen", "peahen_head", "stick_dog", "stick_dog_tail", "lgk_duck", "lgk_wing_r", "lgk_wing_l", "lgk_twig", "lgk_frog", "lgk_sac", "lgk_drop", "tch_cloud", "tch_streak", "tch_veil", "tch_ring", "pyl_cloud", "pyl_speck", "bog_core", "vsm_seg", "vsm_streak", "vsm_cloud", "vsm_spray", "vsm_ring", "mdz_bell", "mdz_arm", "tph_air", "tph_ground", "ppz_body", "ppz_wing", "ppz_seed", "ppz_flake", "kz_body", "kz_throat", "kz_wing", "kz_moth", "brd_body", "brd_head", "brd_cheek", "brd_tail", "brd_seed", "brd_stump", "brd_hole", "sov_body", "sov_head", "sov_branch", "sov_wing", "sov_prey", "bgv_hole", "bgv_body", "bgv_wing", "bgv_wing_l", "sdp_body", "sdp_wing", "sdp_foam", "ggl_body", "ggl_wing", "ggl_duckling", "ggl_hole", "pfn_body", "pfn_wing", "pfn_fish", "pfn_hole", "ltg_body", "ltg_wing", "ltg_hole", "sf_body", "woodcock", "woodcock_wing_l", "woodcock_wing_r", "chafer", "chafer_wing", "snake_bead", "snake_head", "snake_tongue", "bittern_legs", "bittern_body", "bittern_neck", "bittern_wing", "bittern_ring", "badger", "badger_sett", "lynx", "lynx_leg", "thistle", "thistle_head", "thistle_seed", "goldfinch", "goldfinch_wing_l", "goldfinch_wing_r", "goldfinch_down", "dew_bead", "dew_glint", "sun_streak", "monarch", "monarch_wing_r", "monarch_wing_l", "albatross", "albatross_wing", "surf_drop", "surf_foam", "manta", "manta_fin", "manta_drop", "flying_fish", "flying_fish_fin", "flying_fish_drop", "starfish", "anemone", "lotus_pad", "lotus_cup", "lotus_stalk", "lotus_petal", "lotus_pod", "lotus_drop", "capybara", "capybara_head", "capybara_bird", "capybara_wing_r", "capybara_wing_l", "bustard", "bustard_puff", "rhea", "rhea_leg", "rhea_chick", "octopus", "octopus_arm", "octopus_ink", "brook_foam", "gey_rim", "gey_col", "gey_drop", "gey_steam", "kvl_tuft", "tts_shell", "tts_head", "tts_leg", "igu_body", "igu_drop", "png_body", "png_flipper", "png_drop", "ccd_skin", "ccd_adult", "ccd_wing", "kas_body", "kas_fin", "kas_spout", "kt_body", "kt_spout", "hk_body", "hk_wing", "hk_feather", "hk_shadow", "pgf_body", "pgf_puddle", "pgf_mud", "cb_body", "cb_wl", "cb_wr", "ptb_black", "ptb_wing", "ptb_feather_r", "ptb_feather_k", "lsy_vixen", "lsy_cub", "lsy_den", "lsy_mouse", "kry_crow", "kry_wing", "kry_cheese", "kry_rock", "kkn_chick", "kkn_gape", "kkn_wing", "kkn_food", "glh_body", "glh_head", "glh_tail", "glh_wing", "hb_up", "hb_paw", "tt_male", "tt_hen", "tt_wing_m", "tt_wing_f", "jy_body", "jy_wing", "jy_acorn", "jy_leaf", "ff_body", "ff_wing", "gr_body", "gr_wing", "gr_twig", "gr_nest", "wf_body", "wf_head", "kl_seed", "vx_bit", "gal_body", "gal_wing_l", "gal_wing_r", "gls_speck", "gls_halo", "bl_balloon", "bl_flame", "sb_hull", "sb_sail", "plt_raft", "plt_man", "plt_pole", "rgt_boat", "rgt_stripe", "rgt_rower", "rgt_oar", "bzr_pies", "bzr_toys", "bzr_honey", "hl_stone", "grb_stump", "grb_rack", "grb_mush", "grb_line", "grb_needle", "gmk_cloth", "gmk_rope", "lv_can", "lv_drop", "lv_glint", "trp_rope", "trp_band", "trp_pole", "rs_scy", "rs_scy_stone", "rs_scy_bit", "rs_uha_stones", "rs_uha_logs", "rs_uha_tripod", "rs_uha_pot", "rs_uha_flame", "rs_uha_core", "rs_uha_steam", "rs_uha_ladle", "rs_uha_fish", "rs_uha_seat", "rs_kng_half", "rs_kng_page", "rs_kng_leaf", "rs_arb_half", "rs_arb_slice", "rs_arb_knife", "rs_arb_seed", "rs_mlk_saucer", "rs_mlk_milk", "rs_pol_rack", "rs_pol_rug", "rs_pol_beater", "rs_pol_puff", "rs_kra_frame", "rs_kra_dye", "rs_kra_cloth", "rs_kra_hump", "rs_kra_stack", "rs_kra_pole", "rs_kra_drop", "rs_kra_puddle", "rs_slc_bar", "rs_slc_bell", "rs_slc_arm", "rs_slc_puff", "rs_osl_body", "rs_osl_head", "rs_osl_leg", "rs_osl_tail", "rs_osl_rope", "rs_osl_carrot", "rs_fkl_torch", "rs_fkl_flame", "rs_fkl_core", "rs_fkl_spear", "rs_fkl_fish", "rs_fkl_basket", "rs_fkl_drop", "rs_fkl_smoke", "rs_zbk_body", "rs_zbk_neck", "rs_zbk_head", "rs_zbk_wing", "rs_fks_table", "rs_fks_hat", "rs_fks_wand", "rs_fks_scarf", "rs_fks_dove", "rs_fks_wingr", "rs_fks_wingl", "rs_fks_spark", "rs_fks_core", "rs_fks_puff", "rs_ork_trumpet", "rs_ork_tuba", "rs_ork_drum", "rs_ork_stick", "rs_ork_note", "rs_vdr_barrel", "rs_vdr_level", "rs_vdr_bucket", "rs_vdr_fill", "rs_vdr_stream", "rs_kn_rope", "rs_kn_ribbon", "rs_kn_line", "rs_shl_scallop", "rs_shl_cowrie", "rs_shl_spiral", "rs_shl_basket", "rs_pht_churn", "rs_pht_lid", "rs_pht_dash", "rs_pht_stump", "rs_pht_butter", "rs_pht_fleck", "rs_rzb_stool", "rs_rzb_block", "rs_rzb_spoon", "rs_rzb_knife", "rs_rzb_chip", "rs_nts_rack", "rs_nts_h", "rs_nts_v", "rs_nts_basket", "rs_nts_needle", "rs_bnd_stave", "rs_bnd_hoop", "rs_bnd_lid", "rs_bnd_mallet", "rs_pn_blanket", "rs_pn_roll", "rs_pn_basket", "rs_pn_bread", "rs_pn_cheese", "rs_pn_jug", "rs_pn_plate", "rs_pn_bite", "rs_vl_frame", "rs_vl_wheel", "rs_og_box", "rs_og_crank", "rs_og_parrot", "rs_wm_hat", "rs_wm_lamp", "rs_wm_core", "rs_wm_rattle", "rs_jg_ball", "rs_jg_arm", "rs_fg_tripod", "rs_fg_hat", "rs_fg_smoke", "rs_psd_bench", "rs_psd_b0", "rs_psd_b1", "rs_psd_b2", "rs_psd_b3", "rs_psd_b4", "rs_psd_b5", "rs_psd_b6", "rs_psd_b7", "rs_psd_b8", "rs_psd_b9", "rs_sbk_dog", "rs_sbk_tail", "rs_sbk_stick", "rs_ld_line", "rs_ld_item", "rs_ld_basket", "rs_vnk_broom", "rs_vnk_rack", "rs_vnk_twig", "rs_snv_float", "rs_snv_rope", "rs_snv_heap", "rs_snv_fish", "rs_by_leaf", "rs_by_berry", "rs_by_basket", "rs_by_fill", "rs_dk_bread", "rs_dk_crumb", "rs_dk_ring", "rs_yk_yoke", "rs_yk_water", "rs_ws_cloth", "rs_ws_paddle", "rs_ws_stone", "rs_ws_basket", "rs_ku_bowl", "rs_ku_grain", "rs_vz_stool", "rs_vz_knit", "rs_vz_scarf", "rs_vz_ball", "rs_vz_thread", "rs_wr_stem", "rs_wr_ring", "rs_wr_bloom", "rs_ht_hat", "rs_mk_pail", "rs_mk_milk", "rs_mk_stool", "rs_mk_stream", "rs_shp_horn", "rs_bm_rack", "rs_bm_shut", "rs_pm_pram", "rs_crf_bucket", "rs_crf_cray", "rs_brt_tub", "rs_brt_honey", "rs_brt_smoker", "rs_brt_board", "rs_brt_hole", "rs_brt_comb", "rs_brt_rope", "rs_brt_puff", "rs_brt_bee", "rs_bh_horse", "rs_bh_leg", "rs_bh_drop", "rs_ri_rider", "rs_wd_petal", "rs_wd_veil", "rs_wd_hat", "rs_wd_arch", "rs_lm_pole", "rs_lm_tip", "rs_kup_wreath", "rs_kup_head", "rs_kup_flame", "rs_hay_scythe", "rs_hay_row", "rs_roj_bee", "rs_roj_cluster", "rs_roj_box", "rs_roj_hat", "rs_bee_smoker", "rs_bee_frame", "rs_dn_stem", "rs_dn_yellow", "rs_dn_clock", "rs_dn_seed", "rs_bln_ball", "rs_bln_line", "rs_gs_goose", "rs_lu_puddle", "rs_lu_ring", "rs_lu_drop", "rs_pik_body", "rs_pik_tail", "rs_pik_fry", "rs_pik_drop", "rs_thr_canvas", "rs_thr_sheaf", "rs_thr_handle", "rs_thr_beater", "rs_thr_chaff", "rs_thr_grain", "rs_thr_straw", "rs_dec_fire", "rs_dec_flame", "rs_dec_flame2", "rs_dec_flame3", "rs_lan_paper", "rs_lan_rim", "rs_rsw_rope", "rs_rsw_bar", "rs_rsw_drop", "rs_mail_flag", "rs_mail_bag", "rs_jam_jar", "rs_jam_lid", "rs_jam_spoon", "rs_wnd_vane", "rs_wnd_pin", "rs_wnd_stem", "rs_wnd_head", "rs_wnd_jet", "rs_wnd_bell", "rs_ffl_spark", "rs_bfl_wings", "rs_hrs_body", "rs_hrs_head", "rs_elk_body", "rs_elk_head", "rs_elk_ant", "rs_bis_body", "rs_bis_head", "rs_crn_body", "rs_crn_neck", "rs_crn_wing_l", "rs_crn_wing_r", "rs_egl_body", "rs_egl_wing_l", "rs_egl_wing_r", "rs_hf_arm", "rs_hrb_bun", "rs_hrb_fl", "rs_hrb_line", "rs_hrb_tuft", "rs_hrb_bkt", "rs_hrb_fill", "rs_wn_bkt", "rs_wn_rag", "rs_wn_foam", "rs_wn_pane", "rs_wn_glint", "rs_ls_nest", "rs_ls_chick", "rs_nb_box", "rs_nb_ham", "rs_sl_body", "rs_sl_wing", "kb_pit", "kb_flame_a", "kb_flame_b", "kb_flame_c", "kb_steam", "kb_ember", "kb_potato", "kb_stick", "rs_app_crown", "rs_app_fruit_a", "rs_app_fruit_b", "rs_app_ladder", "rs_app_basket", "rs_app_apples", "rs_sh_sheep", "rs_sh_shears", "rs_sh_pile", "rs_sh_tuft", "rs_kd_block", "rs_kd_log", "rs_kd_half", "rs_kd_axe", "rs_cs_hat", "rs_cs_ladder", "rs_cs_brush", "rs_cs_rope", "rs_cs_soot", "rs_pl_horse", "rs_pl_log", "rs_pl_chock", "rs_pl_saw", "rs_wt_stake", "rs_wt_rod", "rs_wt_mallet", "rs_vk_soil", "rs_vk_sprout", "rs_vk_spade", "rs_vk_clod", "rs_kp_top", "rs_kp_soil", "rs_kp_tuber", "rs_kp_fork", "rs_kp_basket", "rs_kp_fill", "rs_pg_strip", "rs_pg_ridge", "rs_pg_plough", "rs_pg_horse", "rs_pg_rook", "rs_pg_rookwing", "rs_sv_seed", "rs_sv_shoot", "rs_sv_basket", "rs_hv_stick", "rs_hv_bundle", "rs_lw_band", "rs_lw_bucket", "rs_lw_brush", "rs_ml_hill", "rs_ml_mole", "rs_smb_box", "rs_smb_trestle", "rs_smb_fire", "rs_smb_flame", "rs_smb_brush", "rs_smb_smoke", "wish_mark", "wsh_front", "wsh_jaw", "wsh_rear", "wsh_tail", "wsh_pilot", "wsh_speck", "frg_male", "frg_female", "frg_pouch", "frg_wing_r", "frg_wing_l", "cnd_body", "cnd_shadow", "hmb_body", "arm_body", "arm_ball", "arm_hole", "arm_dirt", "atr_body", "atr_leg_f", "atr_leg_h", "atr_tail", "atr_tongue", "atr_mound", "atr_scar", "atr_bug", "ibs_body", "ibs_fly", "ibs_neck", "ibs_head", "ibs_wing", "tcn_body", "tcn_head", "tcn_wing", "tcn_berry", "kpc_body", "kpc_head", "kpc_arm", "kpc_stone", "kpc_anvil", "kpc_nut", "kpc_shell", "tpr_mother", "tpr_calf", "tpr_leg", "tpr_drop", "nsh_body", "nsh_head", "nsh_tail", "nsh_leg", "nsh_bit", "ipe_flower", "ipe_petal", "ipe_carpet", "jgr_body", "jgr_head", "jgr_tail", "jgr_leg", "jgr_drop", "lct_nest", "lct_strip", "lct_ant", "lct_leaf", "mcw_body", "mcw_fold", "mcw_wing_r", "mcw_wing_l", "mcw_crumb", "hwl_body", "hwl_head", "hwl_jaw", "hwl_tail", "bto_body", "bto_puff", "slv_body", "slv_head", "slv_branch", "syc_mound", "syc_body", "syc_head", "syc_wing", "hpy_nest", "hpy_body", "hpy_head", "hpy_wing", "hpy_chick", "hpy_chick_head", "hpy_chick_wing", "vlk_puff", "vlk_glow", "krl_branch", "krl_brain", "krl_fan", "krl_fish", "tkl_pool", "tkl_steam", "tkl_bubble", "ots_shell", "ots_body", "ots_tail", "lvr_crust", "lvr_glow", "lvr_spark", "chm_branch", "chm_body", "chm_eye", "chm_pupil", "chm_fly", "chm_tongue", "akl_body", "akl_tail", "akl_wake", "vlm_seg", "vlm_flash", "glm_stem", "glm_cap", "glm_glow", "glm_ring", "glm_spore", "fgu_body", "fgu_spikes", "bgm_body", "bgm_head", "bgm_jaw", "bgm_drop", "mrn_rock", "mrn_neck", "mrn_head", "mrn_jaw", "ele_body", "ele_ear", "ele_leg", "ele_trunk", "ele_tusk", "ele_drop", "zbr_body", "zbr_head", "zbr_leg", "zbr_tail", "zbr_dust", "grf_body", "grf_neck", "grf_leg", "grf_leaf", "amf_column", "amf_tentacle", "amf_fish", "srk_body", "srk_mound", "srk_dirt", "krt_body", "krt_stripe", "krt_fin", "krt_head", "krt_tentacle", "krt_ink", "rhn_body", "rhn_head", "rhn_leg", "rhn_pool", "rhn_bird", "rhn_drop", "dgn_body", "dgn_tail", "dgn_blade", "dgn_puff", "dgn_spray", "wtg_body", "wtg_head", "wtg_leg", "wtg_tail", "wtg_burrow", "wtg_dust", "wvr_bird", "wvr_wing", "wvr_nest", "wvr_grass", "wvr_fibre", "prf_body", "prf_fin", "prf_chip", "prf_sand", "scb_body", "scb_wing", "scb_ball", "scb_pat", "scb_speck", "kkr_palm", "kkr_body", "kkr_claw", "kkr_nut", "kkr_half", "kkr_rock", "kkr_bit", "lns_body", "lns_head", "lns_jaw", "lns_tail", "lnc_body", "lnc_leg", "gel_seg", "gel_head", "gel_speck", "imp_body", "imp_neck", "imp_leg", "imp_horns", "imp_dust", "gby_goby", "gby_shrimp", "gby_feeler", "gby_burrow", "gby_pile", "gby_ball", "gby_puff", "gby_bubble", "klo_body", "klo_wing", "klo_wall", "klo_bill", "klo_fig", "hvk_body", "hvk_fin", "hvk_cover", "hvk_puff", "skt_body", "skt_head", "skt_leg", "skt_wing", "skt_hopper", "skt_dust", "lnf_body", "lnf_spines", "lnf_fan", "lnf_tail", "lnf_prey", "shk_tree", "shk_bird", "shk_wing", "shk_bee", "rkb_burrow", "rkb_body", "rkb_eye", "rkb_club", "rkb_snail", "rkb_chip", "rkb_flash", "bbn_rock", "bbn_body", "bbn_head", "bbn_limb", "bbn_tail", "bbn_mouth", "fbt_body", "fbt_cloak", "fbt_wing_r", "fbt_wing_l", "orl_body", "orl_head", "orl_wing_r", "orl_wing_l", "orl_fish", "orl_drop", "skr_patch", "skr_burrow", "skr_body_m", "skr_body_f", "skr_legs", "skr_claw", "skr_pincer", "skr_pellet", "jcn_body", "jcn_wing", "jcn_chick", "jcn_leg", "jcn_pad", "jcn_flower", "spn_body", "spn_fin", "spn_tail", "spn_urchin", "spn_dust", "agm_rock", "agm_body", "agm_head", "agm_fly", "ftn_body", "ftn_wing_r", "ftn_wing_l", "ftn_tail", "ftn_chick", "ftn_nest", "ftn_fish", "ftn_drop", "nkt_shrub", "nkt_male", "nkt_female", "nkt_wing_r", "nkt_wing_l", "chs_grouper", "chs_jaw", "chs_wrasse", "dkb_body", "dkb_quills", "dkb_burrow", "dkb_jackal", "dkb_leg", "dkb_dust", "kon_body", "kon_fin", "kon_blade", "kon_fry", "pgl_body", "pgl_ball", "pgl_tongue", "pgl_mound", "pgl_termite", "pgl_badger", "pgl_leg", "trd_valve", "trd_mantle", "trd_fish", "trd_bubble", "leo_body", "leo_leg", "leo_tail", "leo_jaw", "leo_tree", "brc_fish", "brc_sardine", "cpl_body", "cpl_head", "cpl_canopy", "cpl_fish", "cpl_ripple", "plh_seg", "plh_head", "plh_tongue", "plh_rocks", "glg_body", "glg_eye", "glg_hollow", "glg_moth", "sqd_body", "sqd_jack", "sqd_ink", "dmn_body", "dmn_rocks", "dmn_eagle", "vrt_body", "vrt_ring", "vrt_drop", "okp_body", "okp_leg", "okp_head", "okp_tongue", "okp_leaf", "htc_body", "htc_nest", "htc_dimple", "htc_track", "trk_body", "trk_wing", "mol_body", "mol_gull", "mol_wing", "mol_ring", "klb_body", "klb_tail", "tun_body", "tun_bait", "tun_ring", "tun_drop", "klp_rock", "klp_body", "klp_horns", "brv_body", "brv_wing", "brv_ring", "brv_drop", "gyp_body", "gyp_wing", "slf_body", "slf_sail", "slf_ring", "slf_drop", "mng_mound", "mng_body", "ghc_body", "ghc_burrow", "ghc_sand", "ory_body", "ory_burrow", "ory_dirt", "lum_wave", "lum_glint", "srv_body", "srv_grass", "srv_mouse", "srv_bird", "tng_fish", "cht_body", "cht_mantle", "cht_rock", "knr_bundle", "knr_slick", "gzl_body", "gzl_neck", "gzl_horns", "fzl_float", "fzl_crest", "fzl_tentacles", "fzl_ring", "lvb_body", "lvb_wing", "npl_body", "npl_tail", "npl_follower", "npl_bit", "csr_body", "csr_wing", "hmr_body", "hmr_tail", "hmr_ring", "cmp_body", "cmp_nest", "cmp_fig", "mdk_body", "mdk_fin", "kms_body", "kms_wing", "kms_shell", "krk_body", "gko_body", "gko_tongue", "gko_fly", "ltr_body", "ltr_head", "ltr_legs", "wtn_body", "wtn_wing", "wtn_fish", "wtn_twig", "wtn_egg", "egr_body", "egr_wing", "drg_body", "drg_wing", "drg_stick", "drg_grub", "drm_body", "oxp_body", "oxp_wing", "rfh_body", "rfh_neck", "rfh_head", "rfh_leg", "rfh_fish", "rfh_ring", "otc_body", "otc_leg", "otc_head", "nod_body", "nod_wing", "nod_fish", "pgz_body", "pgz_wing", "pgz_fish", "pgz_stick", "pgz_ring", "rmr_body", "vrn_body", "vrn_head", "vrn_tail", "vrn_leg", "vrn_tongue", "vrn_dirt", "psk_bird", "psk_foam", "psk_water", "ost_body_m", "ost_neck_m", "ost_wing_m", "ost_leg_m", "ost_body_f", "ost_neck_f", "ost_wing_f", "ost_leg_f", "grn_body", "grn_fin", "grn_tail", "grn_splash", "grn_ring", "hyn_body", "hyn_head", "hyn_leg", "lrk_body", "lrk_wing", "dkd_body", "dkd_head", "dkd_horns", "dkd_leg", "frb_body", "frb_wr", "frb_wl", "frb_fish", "trm_body", "trm_wing", "npg_body", "npg_head", "npg_wing", "srp_body", "srp_tail", "srp_wing", "srp_prey", "srp_thorn", "trt_body", "trt_front", "trt_rear", "trt_egg", "trt_track", "trt_sand", "trt_patch", "bao_tree", "bao_flower", "bao_bud", "bao_bat", "bao_wing", "csp_bell", "csp_arms", "msb_body", "msb_tail", "msb_wing", "kzv_body", "kzv_tail", "kzv_fin", "kzv_puff", "rbk_body", "rbk_band", "rbk_head", "rbk_wing", "mns_body", "mns_fin", "mns_sand", "rks_body", "rks_tail", "rks_wing", "lng_body", "lng_ant", "xrs_body", "xrs_tail", "xrs_tail2", "xrs_mound", "xrs_hole", "xrs_sand", "aet_body", "aet_wing", "aet_sand", "hmk_body", "hmk_wing", "hmk_stick", "hmk_nest", "trb_body", "trb_tail", "trb_fish", "sng_body", "sng_snout", "sng_trail", "sng_leaf", "glt_body", "glt_fish", "glt_cast", "qla_body", "qla_wing", "srg_body", "srg_ring", "srg_drop", "kdu_body", "kdu_head", "kdu_tail", "kdu_leg", "kdu_shrub", "kdu_horn", "apl_body", "apl_wing", "apl_alga", "apl_fish", "apl_ink", "lcn_body", "lcn_head", "lcn_tail", "lcn_leg", "clf_body", "clf_tail", "bcl_body", "bcl_wing_l", "bcl_wing_r", "der_body", "der_head", "der_ant", "apb_bee", "bk_roof", "bk_fig", "bk_arm", "bk_glove", "bk_smoker", "bk_frame", "bk_puff", "or_tel", "or_fig", "or_arm", "or_hand", "frt_fish", "frt_drop", "drk_ring", "rdn_wood", "rdn_stone", "rdn_bub", "gsl_seal", "sku_body", "sku_wing", "sku_fish", "gnt_body", "gnt_wing", "gnt_splash", "eid_duck", "eid_drake", "eid_duckling", "krn_father", "krn_chick", "krn_wing", "spr_mist", "fil_body", "fil_head", "fil_eyes", "fil_throat", "fil_wing", "kln_body", "kln_stone", "mfl_body", "mfl_head", "mfl_horn", "mfl_dust", "prg_body", "prg_wing", "prg_prey", "pka_body", "pka_tuft", "pka_hay", "odp_stone", "olp_body", "olp_legs", "olp_wing", "olp_larva", "olp_drop", "olp_ring", "yg_body", "yg_tail", "nh_hen", "nh_chick", "ah_mound", "ah_ant", "ah_needle" },
                                      list.Select(m => m.Type).ToArray());
            CollectionAssert.AreEqual(new[] { 660, 1008, 36, 756, 648, 36, 648, 588, 144, 804, 36, 636, 552, 192, 1572, 324, 900, 72, 156, 144, 1032, 72, 552, 216, 312, 540, 552, 588, 948, 240, 204, 300, 240, 1521, 456, 876, 36, 216, 852, 168, 240, 480, 108, 264, 516, 768, 984, 216, 906, 36, 504, 360, 360, 180, 72, 288, 36, 504, 576, 576, 36, 24, 684, 72, 1164, 72, 828, 72, 936, 144, 120, 72, 912, 240, 72, 1554, 276, 900, 72, 108, 108, 96, 696, 72, 72, 324, 72, 72, 72, 1008, 108, 72, 60, 768, 144, 876, 360, 180, 324, 660, 132, 876, 144, 276, 1116, 72, 60, 240, 1188, 180, 1644, 180, 900, 849, 72, 60, 60, 1053, 108, 144, 276, 60, 72, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 12, 660, 846, 576, 72, 132, 60, 588, 72, 552, 36, 1008, 204, 900, 36, 720, 612, 108, 60, 432, 288, 288, 60, 1032, 72, 60, 72, 108, 960, 3840, 240, 72, 252, 72, 384, 456, 240, 108, 60, 60, 36, 48, 732, 492, 108, 60, 1104, 480, 480, 72, 60, 768, 456, 72, 612, 60, 2724, 612, 792, 624, 1032, 72, 1056, 108, 108, 168, 1236, 240, 60, 5616, 36, 108, 96, 240, 21, 240, 168, 36, 540, 60, 168, 1308, 432, 60, 60, 1416, 72, 120, 36, 1284, 240, 108, 108, 2304, 1770, 240, 480, 120, 900, 300, 672, 828, 120, 72, 276, 90, 480, 72, 72, 936, 144, 36, 1128, 72, 792, 432, 1080, 36, 108, 432, 1404, 12, 480, 306, 1032, 108, 108, 720, 12, 240, 1092, 108, 144, 660, 681, 144, 132, 504, 564, 1584, 72, 216, 144, 300, 1221, 108, 108, 60, 60, 204, 36, 108, 216, 216, 660, 108, 60, 240, 156, 6, 60, 624, 72, 60, 345, 528, 492, 456, 36, 480, 240, 240, 864, 252, 252, 72, 72, 1044, 2160, 1380, 108, 804, 672, 72, 240, 60, 288, 240, 60, 540, 285, 939, 420, 132, 1077, 60, 1008, 36, 60, 624, 552, 36, 1548, 36, 240, 1008, 360, 1116, 216, 72, 42, 840, 504, 60, 36, 108, 108, 1008, 36, 36, 36, 1521, 1641, 636, 348, 624, 36, 36, 3300, 1044, 126, 36, 36, 936, 420, 540, 36, 720, 36, 1368, 864, 72, 72, 912, 216, 336, 72, 396, 72, 288, 72, 36, 300, 324, 252, 132, 36, 945, 72, 72, 60, 240, 4428, 72, 684, 72, 828, 1272, 36, 216, 36, 1272, 72, 2298, 2010, 2778, 60, 1884, 144, 312, 36, 36, 504, 36, 444, 36, 108, 36, 72, 108, 324, 72, 36, 420, 144, 216, 840, 54, 54, 168, 252, 60, 120, 72, 36, 36, 1668, 732, 108, 36, 336, 168, 180, 360, 1212, 240, 1512, 42, 36, 192, 36, 60, 60, 42, 1416, 840, 72, 240, 1344, 648, 72, 72, 48, 126, 132, 54, 54, 180, 96, 576, 60, 168, 420, 36, 348, 36, 768, 570, 216, 6, 624, 72, 72, 12, 6, 240, 900, 1332, 888, 168, 42, 576, 36, 432, 24, 72, 72, 72, 36, 306, 306, 1509, 360, 528, 240, 204, 480, 240, 60, 180, 108, 516, 72, 126, 744, 36, 36, 552, 108, 36, 384, 144, 72, 720, 120, 1128, 72, 72, 624, 864, 240, 564, 684, 312, 72, 552, 474, 492, 36, 180, 240, 72, 372, 474, 240, 180, 438, 300, 426, 264, 369, 462, 342, 504, 654, 654, 1032, 72, 72, 108, 36, 408, 435, 180, 156, 108, 36, 330, 132, 444, 276, 1608, 420, 276, 60, 108, 324, 192, 72, 72, 60, 468, 600, 36, 180, 288, 144, 816, 48, 72, 384, 60, 456, 360, 120, 144, 36, 408, 600, 288, 852, 720, 540, 360, 120, 204, 108, 72, 72, 432, 60, 126, 2040, 72, 90, 2280, 12, 504, 456, 1296, 72, 240, 1008, 840, 54, 108, 240, 132, 840, 936, 384, 264, 108, 144, 120, 300, 108, 630, 36, 876, 216, 108, 60, 4860, 108, 312, 60, 108, 108, 36, 36, 36, 81, 240, 864, 54, 54, 45, 72, 72, 36, 36, 90, 72, 36, 96, 192, 96, 144, 204, 132, 576, 60, 1110, 240, 6, 396, 288, 432, 288, 288, 360, 360, 180, 216, 72, 72, 144, 108, 108, 72, 204, 60, 36, 204, 588, 330, 660, 36, 27, 6, 24, 711, 348, 288, 72, 1224, 72, 648, 54, 54, 54, 240, 108, 240, 36, 1440, 2400, 2400, 252, 768, 240, 516, 456, 360, 60, 216, 288, 132, 108, 624, 252, 96, 48, 240, 216, 288, 288, 144, 126, 36, 72, 144, 72, 144, 36, 435, 108, 300, 288, 864, 420, 36, 36, 252, 1632, 288, 36, 36, 108, 564, 108, 708, 96, 456, 72, 360, 372, 36, 216, 492, 54, 72, 240, 654, 3996, 108, 2268, 312, 180, 36, 768, 1008, 540, 108, 108, 1296, 48, 1104, 1668, 996, 54, 36, 1212, 108, 72, 480, 36, 867, 72, 36, 456, 348, 60, 408, 72, 624, 564, 72, 60, 672, 492, 72, 60, 480, 60, 36, 1044, 1872, 72, 36, 480, 600, 504, 72, 36, 240, 36, 36, 4320, 1548, 432, 108, 36, 588, 36, 108, 72, 804, 144, 108, 108, 36, 864, 588, 72, 432, 972, 240, 768, 660, 252, 588, 1140, 732, 72, 552, 1452, 660, 108, 240, 348, 36, 540, 672, 225, 240, 168, 87, 1140, 240, 240, 612, 468, 240, 36, 36, 60, 1500, 774, 240, 60, 132, 60, 678, 81, 72, 36, 504, 60, 168, 168, 48, 60, 1548, 504, 780, 2058, 348, 60, 540, 240, 1524, 420, 1536, 54, 132, 240, 90, 60, 1920, 2268, 144, 132, 60, 1176, 1908, 108, 60, 240, 120, 912, 1305, 270, 60, 240, 240, 36, 972, 96, 60, 996, 1140, 72, 480, 672, 60, 1200, 300, 36, 60, 60, 552, 1254, 72, 96, 480, 60, 921, 36, 684, 36, 36, 1464, 72, 60, 60, 828, 36, 360, 540, 60, 4032, 960, 312, 300, 336, 564, 36, 1140, 1086, 108, 96, 2292, 72, 72, 360, 60, 828, 1068, 72, 192, 60, 1548, 708, 36, 270, 960, 60, 60, 240, 1449, 72, 276, 45, 276, 1668, 420, 240, 60, 588, 1053, 108, 72, 72, 60, 1176, 288, 216, 72, 276, 300, 900, 72, 108, 510, 828, 336, 276, 162, 36, 240, 300, 516, 864, 72, 72, 108, 1056, 312, 108, 108, 660, 792, 72, 72, 276, 60, 720, 240, 240, 240, 480, 108, 72, 60, 780, 72, 552, 180, 336, 276, 1248, 36, 108, 840, 60, 216, 624, 360, 96, 813, 108, 108, 72, 636, 216, 276, 60, 1824, 1020, 912, 72, 72, 1620, 72, 672, 1089, 1872, 216, 1107, 36, 60, 2625, 36, 72, 60, 2604, 1638, 36, 582, 60, 1170, 36, 1140, 2580, 549, 60, 2532, 132, 240, 72, 1260, 897, 276, 669, 492, 840, 276, 384, 240, 600, 36, 720, 1944, 480, 480, 108, 1734, 1992, 240, 2124, 960, 741, 2010, 432, 60, 813, 180, 1524, 60, 36, 864, 480, 324, 36, 2118, 108, 2940, 1104, 108, 432, 2064, 300, 1284, 276, 384, 60, 564, 2484, 72, 1272, 144, 384, 60, 1344, 216, 1176, 396, 384, 60, 810, 1257, 1728, 336, 60, 1620, 588, 60, 1224, 60, 2412, 135, 276, 312, 900, 2640, 240, 564, 60, 84, 1380, 1824, 72, 480, 108, 192, 384, 1833, 72, 1656, 72, 267, 60, 2688, 216, 1176, 108, 384, 2760, 720, 240, 2028, 252, 1788, 72, 108, 2490, 1752, 36, 132, 1296, 960, 144, 1308, 72, 108, 108, 360, 1437, 72, 1380, 36, 156, 300, 1797, 2073, 72, 960, 240, 1005, 72, 276, 384, 1200, 72, 2214, 1308, 72, 36, 1845, 108, 276, 180, 384, 588, 708, 1476, 792, 72, 108, 60, 1668, 36, 36, 720, 672, 480, 312, 720, 672, 480, 312, 2400, 36, 480, 60, 144, 2880, 1140, 72, 1428, 72, 960, 2220, 72, 72, 984, 72, 72, 276, 120, 72, 1086, 456, 72, 1008, 108, 72, 372, 36, 2280, 36, 36, 240, 36, 60, 240, 2352, 516, 276, 792, 72, 864, 2460, 993, 72, 72, 1641, 72, 36, 60, 864, 72, 636, 72, 1212, 36, 60, 1188, 108, 72, 1434, 72, 1908, 240, 480, 240, 144, 60, 1188, 432, 60, 1065, 72, 72, 960, 864, 156, 336, 1812, 45, 36, 72, 1296, 360, 480, 552, 36, 744, 336, 60, 2880, 1356, 480, 108, 720, 2280, 960, 480, 180, 636, 240, 1680, 1176, 480, 108, 648, 72, 288, 108, 108, 432, 252, 360, 168, 72, 1320, 36, 36, 186, 108, 60, 192, 1200, 36, 36, 252, 60, 84, 468, 108, 72, 1500, 633, 72, 96, 669, 72, 108, 624, 1380, 588, 837, 828, 36, 240, 588, 588, 600, 240, 72, 1080, 96, 504, 252, 600, 60, 1008, 72, 96, 1452, 144, 237, 108, 1605, 72, 72, 60, 60, 96, 588, 36, 732, 660, 414, 108, 36 }, list.Select(m => m.N).ToArray());
        }
    }
}
