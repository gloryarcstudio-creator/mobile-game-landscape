using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U801: horses, bison and moose drawn anew (Core/Herds); step U802: cow, sheep, deer, bear, boar (Core/Pasture); step U803: dogs, cat, goat, hare, fox (Core/Pets); step U804: zebra, impala, gazelle, roe (Core/Savanna); step U805: the birds of the farmyard (Core/Poultry); step U806: the stately birds (Core/Longlegs); step U807: the small beasts of the wood (Core/Woodland); step U808: the great beasts of the warm land (Core/Giants); step U809: the beasts of bush and river (Core/Bushland); step U810: baboons, tapirs, the anteater and others (Core/Wildfolk); step U811: who lives by the forest lake (Core/Treetops); step U812: the birds of the village (Core/Songbirds)
    public class HerdsTests
    {
        static float[] Was(string type) { var b = BuildingMesh.Heads(Resources.Load<TextAsset>(type.StartsWith("goat") || type.StartsWith("rabbit") ? "TerraMir/penmesh" : "TerraMir/critters").bytes).First(x => x.Type == type); var w = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); w[k * 3] = (float)x; w[k * 3 + 1] = (float)y; w[k * 3 + 2] = (float)z; } return w; }

        [TestCase("rs_hrs_body")] [TestCase("rs_hrs_head")] [TestCase("rs_bis_body")] [TestCase("rs_bis_head")] [TestCase("rs_elk_body")] [TestCase("rs_elk_head")] [TestCase("swim_moose")] [TestCase("swim_moose_head")]
        [TestCase("cow")] [TestCase("cow_tail")] [TestCase("sheep")] [TestCase("rs_sh_sheep")] [TestCase("deer")] [TestCase("bear")] [TestCase("boar_sow")] [TestCase("boar_pig")] [TestCase("clf_body")] [TestCase("clf_tail")] [TestCase("der_body")] [TestCase("der_head")]
        [TestCase("dog")] [TestCase("stick_dog")] [TestCase("cat")] [TestCase("cat_tail")] [TestCase("dog_tail")] [TestCase("stick_dog_tail")] [TestCase("hare")] [TestCase("fox")] [TestCase("lsy_vixen")] [TestCase("lsy_cub")] [TestCase("goatbody")] [TestCase("goathead")] [TestCase("rabbit0")] [TestCase("rabbit3")]
        [TestCase("zbr_body")] [TestCase("zbr_head")] [TestCase("zbr_leg")] [TestCase("zbr_tail")] [TestCase("imp_body")] [TestCase("imp_neck")] [TestCase("imp_leg")] [TestCase("imp_horns")] [TestCase("gzl_body")] [TestCase("gzl_neck")] [TestCase("gzl_horns")] [TestCase("roe_doe")] [TestCase("roe_fawn")] [TestCase("roe_neck")] [TestCase("roe_head")] [TestCase("roe_leg")]
        [TestCase("hen")] [TestCase("nh_hen")] [TestCase("rooster")] [TestCase("rooster_wing")] [TestCase("ptb_black")] [TestCase("ptb_wing")] [TestCase("turkey")] [TestCase("turkey_fan")] [TestCase("turkey_wing")] [TestCase("duck")] [TestCase("rs_gs_goose")]
        [TestCase("stork")] [TestCase("heron")] [TestCase("rs_crn_body")] [TestCase("rs_crn_neck")] [TestCase("swan")] [TestCase("peacock")] [TestCase("peacock_feather")] [TestCase("peahen")] [TestCase("peahen_head")] [TestCase("pheasant")] [TestCase("ost_body_m")] [TestCase("ost_neck_m")] [TestCase("ost_leg_m")] [TestCase("ost_wing_m")] [TestCase("ost_body_f")] [TestCase("ost_leg_f")]
        [TestCase("hedgehog")] [TestCase("squirrel")] [TestCase("badger")] [TestCase("raccoon")] [TestCase("raccoon_head")] [TestCase("raccoon_tail")] [TestCase("raccoon_leg")] [TestCase("lynx")] [TestCase("lynx_leg")] [TestCase("otter")] [TestCase("beaver")]
        [TestCase("grf_body")] [TestCase("grf_neck")] [TestCase("grf_leg")] [TestCase("ele_body")] [TestCase("ele_ear")] [TestCase("ele_leg")] [TestCase("ele_trunk")] [TestCase("ele_tusk")] [TestCase("rhn_body")] [TestCase("rhn_head")] [TestCase("rhn_leg")] [TestCase("wtg_body")] [TestCase("wtg_head")] [TestCase("wtg_leg")] [TestCase("wtg_tail")] [TestCase("lns_body")] [TestCase("lns_head")] [TestCase("lns_jaw")] [TestCase("lns_tail")] [TestCase("lnc_body")] [TestCase("lnc_leg")]
        [TestCase("kdu_body")] [TestCase("kdu_head")] [TestCase("kdu_horn")] [TestCase("kdu_tail")] [TestCase("kdu_leg")] [TestCase("bgm_body")] [TestCase("bgm_head")] [TestCase("bgm_jaw")] [TestCase("okp_body")] [TestCase("okp_head")] [TestCase("okp_leg")] [TestCase("okp_tongue")] [TestCase("jgr_body")] [TestCase("jgr_head")] [TestCase("jgr_tail")] [TestCase("jgr_leg")] [TestCase("leo_body")] [TestCase("leo_leg")] [TestCase("leo_tail")] [TestCase("leo_jaw")] [TestCase("hyn_body")] [TestCase("hyn_head")] [TestCase("hyn_leg")] [TestCase("lcn_body")] [TestCase("lcn_head")] [TestCase("lcn_tail")] [TestCase("lcn_leg")] [TestCase("srv_body")]
        [TestCase("bbn_body")] [TestCase("bbn_head")] [TestCase("bbn_tail")] [TestCase("bbn_limb")] [TestCase("kln_body")] [TestCase("otc_body")] [TestCase("otc_head")] [TestCase("otc_leg")] [TestCase("capybara")] [TestCase("capybara_head")] [TestCase("tpr_mother")] [TestCase("tpr_calf")] [TestCase("tpr_leg")] [TestCase("atr_body")] [TestCase("atr_leg_f")] [TestCase("atr_leg_h")] [TestCase("atr_tail")] [TestCase("mfl_body")] [TestCase("mfl_head")] [TestCase("mfl_horn")] [TestCase("dkd_body")] [TestCase("dkd_head")] [TestCase("dkd_horns")] [TestCase("dkd_leg")] [TestCase("rs_osl_body")] [TestCase("rs_osl_head")] [TestCase("rs_osl_leg")] [TestCase("rs_osl_tail")] [TestCase("mng_body")] [TestCase("arm_body")] [TestCase("arm_ball")]
        [TestCase("kvl_tuft")] [TestCase("ibs_body")] [TestCase("ibs_fly")] [TestCase("ibs_neck")] [TestCase("ibs_head")] [TestCase("rhea")] [TestCase("rhea_leg")] [TestCase("rhea_chick")] [TestCase("vrn_body")] [TestCase("vrn_head")] [TestCase("vrn_tail")] [TestCase("vrn_leg")] [TestCase("kpc_body")] [TestCase("kpc_head")] [TestCase("kpc_arm")] [TestCase("hwl_body")] [TestCase("hwl_head")] [TestCase("hwl_jaw")] [TestCase("hwl_tail")] [TestCase("tcn_body")] [TestCase("tcn_head")] [TestCase("slv_body")] [TestCase("slv_head")]
        [TestCase("gull")] [TestCase("cuckoo")] [TestCase("lark")] [TestCase("kestrel")] [TestCase("blackbird")] [TestCase("oriole")] [TestCase("nightingale")] [TestCase("magpie")] [TestCase("sparrow")] [TestCase("hunt_sparrow")] [TestCase("crow")] [TestCase("rs_pg_rook")] [TestCase("gr_body")] [TestCase("mob_crow")] [TestCase("kry_crow")] [TestCase("hoopoe")] [TestCase("hoopoe_crest")] [TestCase("lapwing")] [TestCase("goldfinch")] [TestCase("kingfisher")] [TestCase("wagtail")] [TestCase("wagtail_tail")] [TestCase("jy_body")] [TestCase("rs_fks_dove")] [TestCase("woodpecker")] [TestCase("owl")] [TestCase("cygnet")] [TestCase("duckling")]
        [TestCase("ppz_body")] [TestCase("kz_body")] [TestCase("sdp_body")] [TestCase("bgv_body")] [TestCase("ggl_body")] [TestCase("pfn_body")] [TestCase("sf_body")] [TestCase("bittern_body")] [TestCase("bittern_neck")] [TestCase("bittern_legs")] [TestCase("glh_body")] [TestCase("glh_head")]
        [TestCase("ff_body")] [TestCase("gal_body")] [TestCase("hmb_body")] [TestCase("mcw_body")] [TestCase("mcw_fold")] [TestCase("hpy_body")] [TestCase("hpy_head")] [TestCase("hpy_chick")] [TestCase("hpy_chick_head")] [TestCase("sku_body")] [TestCase("prg_body")] [TestCase("woodcock")]
        [TestCase("albatross")] [TestCase("bustard")] [TestCase("capybara_bird")] [TestCase("grebe")] [TestCase("grebe_head")] [TestCase("loon")] [TestCase("loon_head")] [TestCase("sov_body")] [TestCase("sov_head")] [TestCase("syc_body")] [TestCase("syc_head")] [TestCase("fil_body")]
        [TestCase("fil_head")] [TestCase("jcn_leg")] [TestCase("rfh_leg")] [TestCase("jcn_body")] [TestCase("jcn_chick")] [TestCase("orl_body")] [TestCase("orl_head")] [TestCase("klo_body")] [TestCase("trk_body")] [TestCase("brv_body")] [TestCase("lvb_body")] [TestCase("egr_body")]
        [TestCase("drg_body")] [TestCase("oxp_body")] [TestCase("rfh_body")] [TestCase("rfh_neck")] [TestCase("rfh_head")] [TestCase("nod_body")] [TestCase("pgz_body")] [TestCase("frb_body")] [TestCase("npg_body")] [TestCase("npg_head")] [TestCase("msb_body")] [TestCase("rbk_body")]
        [TestCase("rbk_head")] [TestCase("hmk_body")]
        [TestCase("souslik")] [TestCase("brd_body")] [TestCase("brd_head")] [TestCase("brd_tail")] [TestCase("ltg_body")] [TestCase("pka_body")] [TestCase("gsl_seal")] [TestCase("mns_fin")] [TestCase("cht_body")] [TestCase("cht_mantle")] [TestCase("krk_body")] [TestCase("klp_body")]
        [TestCase("klp_horns")] [TestCase("cmp_body")] [TestCase("klb_body")] [TestCase("klb_tail")] [TestCase("pgl_body")] [TestCase("pgl_ball")] [TestCase("pgl_badger")] [TestCase("ory_body")] [TestCase("dkb_body")] [TestCase("dkb_quills")] [TestCase("dkb_jackal")] [TestCase("dmn_body")]
        [TestCase("srk_body")] [TestCase("xrs_body")] [TestCase("xrs_tail")] [TestCase("xrs_tail2")] [TestCase("sng_body")] [TestCase("mns_body")] [TestCase("dkb_leg")] [TestCase("pgl_leg")]
        [TestCase("hk_body")] [TestCase("tt_male")] [TestCase("tt_hen")] [TestCase("kkn_chick")] [TestCase("rs_og_parrot")] [TestCase("gnt_body")] [TestCase("olp_body")] [TestCase("krn_father")] [TestCase("krn_chick")] [TestCase("coot")] [TestCase("cormorant")] [TestCase("tern")]
        [TestCase("osprey")] [TestCase("bcl_body")] [TestCase("eid_drake")] [TestCase("eid_duck")] [TestCase("eid_duckling")] [TestCase("ggl_duckling")] [TestCase("nh_chick")] [TestCase("png_body")] [TestCase("frg_male")] [TestCase("frg_female")] [TestCase("lgk_duck")] [TestCase("stork_flying")]
        [TestCase("bustard_puff")] [TestCase("csr_body")] [TestCase("drm_body")] [TestCase("gyp_body")] [TestCase("rks_body")] [TestCase("lrk_body")] [TestCase("srp_body")] [TestCase("wvr_bird")] [TestCase("shk_bird")] [TestCase("qla_body")] [TestCase("rhn_bird")] [TestCase("psk_bird")]
        [TestCase("wtn_body")] [TestCase("ftn_body")] [TestCase("ftn_chick")] [TestCase("kms_body")] [TestCase("mol_gull")] [TestCase("dmn_eagle")]
        [TestCase("dolphin")] [TestCase("kas_body")] [TestCase("kas_fin")] [TestCase("kt_body")] [TestCase("flying_fish")] [TestCase("flying_fish_fin")] [TestCase("manta")] [TestCase("hvk_cover")] [TestCase("manta_fin")] [TestCase("frt_fish")] [TestCase("cormorant_fish")] [TestCase("osprey_fish")] [TestCase("vrt_body")]
        [TestCase("grn_body")] [TestCase("grn_tail")] [TestCase("grn_fin")] [TestCase("dgn_body")] [TestCase("dgn_tail")] [TestCase("mol_body")] [TestCase("hmr_body")] [TestCase("hmr_tail")] [TestCase("tun_body")] [TestCase("slf_body")] [TestCase("slf_sail")] [TestCase("brc_fish")]
        [TestCase("npl_body")] [TestCase("npl_tail")] [TestCase("prf_body")] [TestCase("prf_fin")] [TestCase("chs_grouper")] [TestCase("chs_jaw")] [TestCase("chs_wrasse")] [TestCase("amf_fish")] [TestCase("kzv_body")] [TestCase("kzv_tail")] [TestCase("fgu_body")] [TestCase("lnf_body")]
        [TestCase("lnf_spines")] [TestCase("lnf_fan")] [TestCase("lnf_tail")] [TestCase("gby_goby")] [TestCase("mdk_body")] [TestCase("mdk_fin")] [TestCase("rmr_body")] [TestCase("srg_body")] [TestCase("kon_body")] [TestCase("aet_body")] [TestCase("aet_wing")] [TestCase("hvk_body")]
        [TestCase("hvk_fin")] [TestCase("sqd_jack")] [TestCase("tng_fish")] [TestCase("trd_fish")] [TestCase("apl_fish")] [TestCase("brc_sardine")] [TestCase("tun_bait")] [TestCase("cpl_fish")] [TestCase("ftn_fish")] [TestCase("frb_fish")] [TestCase("lnf_prey")] [TestCase("npl_follower")]
        [TestCase("turtle")] [TestCase("turtle_head")] [TestCase("turtle_leg")] [TestCase("tts_shell")] [TestCase("tts_head")] [TestCase("tts_leg")] [TestCase("igu_body")] [TestCase("frog")] [TestCase("lgk_frog")] [TestCase("snake_bead")] [TestCase("snake_head")] [TestCase("bat")]
        [TestCase("crab")] [TestCase("crab_claw")] [TestCase("pgf_body")] [TestCase("nsh_body")] [TestCase("nsh_head")] [TestCase("nsh_tail")] [TestCase("nsh_leg")] [TestCase("yg_body")] [TestCase("yg_tail")] [TestCase("ltr_body")] [TestCase("ltr_head")] [TestCase("ltr_legs")]
        [TestCase("trt_body")] [TestCase("trt_front")] [TestCase("trt_rear")] [TestCase("htc_body")] [TestCase("agm_body")] [TestCase("agm_head")] [TestCase("gko_body")] [TestCase("chm_body")] [TestCase("chm_eye")] [TestCase("glg_body")] [TestCase("fbt_body")] [TestCase("fbt_cloak")]
        [TestCase("fbt_wing_l")] [TestCase("fbt_wing_r")] [TestCase("bao_bat")] [TestCase("bao_wing")] [TestCase("kkr_body")] [TestCase("kkr_claw")] [TestCase("ghc_body")] [TestCase("skr_body_m")] [TestCase("skr_body_f")] [TestCase("skr_legs")] [TestCase("skr_claw")] [TestCase("skr_pincer")]
        [TestCase("skt_body")] [TestCase("skt_head")] [TestCase("skt_leg")]
        [TestCase("octopus")] [TestCase("octopus_arm")] [TestCase("wsh_front")] [TestCase("wsh_jaw")] [TestCase("wsh_rear")] [TestCase("wsh_tail")] [TestCase("wsh_pilot")] [TestCase("ots_shell")] [TestCase("ots_body")] [TestCase("ots_tail")] [TestCase("snail")] [TestCase("bee")]
        [TestCase("starfish")] [TestCase("mdz_bell")] [TestCase("mdz_arm")] [TestCase("csp_bell")] [TestCase("amf_column")] [TestCase("amf_tentacle")] [TestCase("trd_valve")] [TestCase("chafer")] [TestCase("dragonfly")] [TestCase("dragonfly_wings")] [TestCase("ccd_adult")] [TestCase("ccd_skin")]
        [TestCase("spn_urchin")] [TestCase("cpl_canopy")] [TestCase("scb_ball")] [TestCase("akl_body")] [TestCase("akl_tail")] [TestCase("mrn_head")] [TestCase("mrn_jaw")] [TestCase("mrn_neck")] [TestCase("krt_head")] [TestCase("krt_body")] [TestCase("krt_tentacle")] [TestCase("krt_fin")]
        [TestCase("sqd_body")] [TestCase("lng_body")] [TestCase("apl_body")] [TestCase("apl_wing")] [TestCase("gby_shrimp")] [TestCase("rkb_body")] [TestCase("rkb_eye")] [TestCase("rkb_club")] [TestCase("spn_body")] [TestCase("spn_tail")] [TestCase("spn_fin")] [TestCase("nkt_male")]
        [TestCase("nkt_female")] [TestCase("cpl_body")] [TestCase("cpl_head")] [TestCase("trb_body")] [TestCase("trb_tail")] [TestCase("grasshopper")] [TestCase("scb_body")] [TestCase("trd_mantle")]
        [TestCase("swallow")]
        public void EachIsWholeAndAsLargeAsBefore(string type)
        {
            var was = Was(type); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, t)); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, 6000, type); 
            foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1); foreach (int k in t) Assert.IsTrue(k >= 0 && k < all); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6);
            for (int i = 0; i < 3; i++)
            {
                double was0 = Enumerable.Range(0, was.Length / 3).Min(k => was[k * 3 + i]), was1 = Enumerable.Range(0, was.Length / 3).Max(k => was[k * 3 + i]), now0 = Enumerable.Range(0, all).Min(k => p[k * 3 + i]), now1 = Enumerable.Range(0, all).Max(k => p[k * 3 + i]); double far = type.EndsWith("head") ? .085 : .07;
                Assert.AreEqual(was0, now0, far, type + " " + i); Assert.AreEqual(was1, now1, far, type + " " + i);
            }
            int astray = 0; for (int k = 0; k < t.Count; k += 3)      // (a few inside the neck, where the head begins, may look the other way)
            {
                int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                if (x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]) < -1e-12) astray++;
            }
            Assert.LessOrEqual(astray, type.EndsWith("head") ? 12 : 6, type);
        }

        // the legs stand where the page's stood, so Core/Gait, which knows those, moves them: down to the ground, each hoof whole
        [TestCase("rs_hrs_body")] [TestCase("rs_bis_body")] [TestCase("rs_elk_body")] [TestCase("cow")] [TestCase("sheep")] [TestCase("rs_sh_sheep")] [TestCase("deer")] [TestCase("bear")] [TestCase("boar_sow")] [TestCase("boar_pig")] [TestCase("clf_body")] [TestCase("der_body")] [TestCase("dog")] [TestCase("stick_dog")] [TestCase("cat")] [TestCase("fox")] [TestCase("lsy_cub")] [TestCase("goatbody")] [TestCase("badger")]
        public void TheirLegsWalk(string type)
        {
            var g = Gait.Of(type, Was(type)); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(type, p, n, c, t); Assert.IsNotNull(g);
            for (int k = 0; k < p.Count / 3; k++) if (p[k * 3 + 1] < .25 * g.Long) { double w = g.Mark(p[k * 3], p[k * 3 + 1], p[k * 3 + 2], out _); Assert.Greater(w, .72, type + $" at {p[k * 3]:F3}, {p[k * 3 + 1]:F3}, {p[k * 3 + 2]:F3}"); }
            foreach (var l in g.Legs) Assert.IsTrue(Enumerable.Range(0, p.Count / 3).Any(k => Math.Abs(p[k * 3 + 1]) < 1e-9 && Math.Abs(p[k * 3] - l.X) < .02 && Math.Abs(p[k * 3 + 2] - l.Z) < .03));
            // and its trunk stays as it is
            for (int k = 0; k < p.Count / 3; k++) if (Math.Abs(p[k * 3]) < .012 && p[k * 3 + 1] > .3 * g.Long) Assert.Less(g.Mark(p[k * 3], p[k * 3 + 1], p[k * 3 + 2], out _), .45, type);
        }

        // step U802: the antlers grow out of the deer's head and are its largest part; they stand well apart
        [Test]
        public void TheStagCarriesItsAntlers()
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape("deer_antlers", p, n, c, t); var q = new List<double>(); Herds.Shape("deer", q, new List<double>(), new List<double>(), new List<int>()); int all = p.Count / 3;
            double low = Enumerable.Range(0, all).Min(k => p[k * 3 + 1]), high = Enumerable.Range(0, all).Max(k => p[k * 3 + 1]), wide = Enumerable.Range(0, all).Max(k => p[k * 3]), skull = Enumerable.Range(0, q.Count / 3).Where(k => Math.Abs(q[k * 3]) < .012 && Math.Abs(q[k * 3 + 2] - .197) < .02).Max(k => q[k * 3 + 1]);
            Assert.Less(low, skull); Assert.Greater(low, skull - .03); Assert.That(high, Is.InRange(.74, .82)); Assert.That(wide, Is.InRange(.08, .12)); Assert.Less(t.Count / 3, 1200);
            Assert.AreEqual(0, Enumerable.Range(0, all).Count(k => Math.Abs(p[k * 3]) < .004 && p[k * 3 + 1] > .63), "nothing between them");
        }
    }
}
