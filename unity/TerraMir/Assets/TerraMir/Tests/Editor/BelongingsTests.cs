// Step U820: the things the residents hold and use (Core/Belongings) are whole, and as large as the page's, so they lie in the hands and in the scenes as before.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BelongingsTests
    {
        [TestCase("app_basket")] [TestCase("by_basket")] [TestCase("kp_basket")] [TestCase("hrb_bkt")] [TestCase("fkl_basket")] [TestCase("sv_basket")] [TestCase("pn_basket")] [TestCase("ws_basket")] [TestCase("ld_basket")] [TestCase("nts_basket")] [TestCase("shl_basket")]
        [TestCase("crf_bucket")] [TestCase("mk_pail")] [TestCase("vdr_bucket")] [TestCase("lw_bucket")] [TestCase("wn_bkt")] [TestCase("yk_yoke")] [TestCase("brt_tub")] [TestCase("vdr_barrel")] [TestCase("pht_churn")] [TestCase("pht_lid")] [TestCase("pht_dash")] [TestCase("pht_stump")]
        [TestCase("bnd_lid")] [TestCase("bnd_stave")] [TestCase("bnd_hoop")] [TestCase("mk_stool")] [TestCase("rzb_stool")] [TestCase("vz_stool")] [TestCase("psd_bench")] [TestCase("kd_block")] [TestCase("uha_seat")] [TestCase("kd_log")] [TestCase("kd_half")] [TestCase("pl_log")]
        [TestCase("pl_chock")] [TestCase("uha_logs")] [TestCase("hv_bundle")] [TestCase("kd_axe")] [TestCase("bnd_mallet")] [TestCase("wt_mallet")] [TestCase("nb_ham")] [TestCase("lw_brush")] [TestCase("smb_brush")] [TestCase("ws_paddle")] [TestCase("vk_spade")] [TestCase("kp_fork")]
        [TestCase("pl_saw")] [TestCase("rzb_knife")] [TestCase("arb_knife")] [TestCase("rzb_spoon")] [TestCase("rzb_block")] [TestCase("jam_spoon")] [TestCase("uha_ladle")] [TestCase("scy")] [TestCase("hay_scythe")] [TestCase("scy_stone")] [TestCase("sh_shears")] [TestCase("thr_handle")]
        [TestCase("thr_beater")] [TestCase("cs_brush")] [TestCase("wt_stake")] [TestCase("uha_pot")] [TestCase("uha_stones")] [TestCase("uha_tripod")] [TestCase("smb_fire")] [TestCase("smb_trestle")] [TestCase("dec_fire")] [TestCase("vz_ball")] [TestCase("vz_knit")] [TestCase("vz_scarf")]
        [TestCase("vnk_broom")] [TestCase("vnk_twig")] [TestCase("nb_box")] [TestCase("app_ladder")] [TestCase("cs_ladder")]
        [TestCase("app_apples")] [TestCase("by_berry")] [TestCase("by_fill")] [TestCase("jam_jar")] [TestCase("jam_lid")] [TestCase("dk_bread")] [TestCase("pn_bread")] [TestCase("pn_cheese")] [TestCase("pn_jug")] [TestCase("pn_plate")] [TestCase("pn_blanket")] [TestCase("arb_slice")]
        [TestCase("pht_butter")] [TestCase("kp_fill")] [TestCase("kp_tuber")] [TestCase("kp_top")] [TestCase("osl_carrot")] [TestCase("hrb_bun")] [TestCase("hrb_tuft")] [TestCase("hrb_fill")] [TestCase("thr_sheaf")] [TestCase("mlk_saucer")] [TestCase("ku_bowl")] [TestCase("brt_comb")]
        [TestCase("brt_board")] [TestCase("bee_frame")] [TestCase("fkl_fish")] [TestCase("uha_fish")] [TestCase("snv_fish")] [TestCase("crf_cray")] [TestCase("ork_drum")] [TestCase("ork_stick")] [TestCase("ork_trumpet")] [TestCase("ork_tuba")] [TestCase("shp_horn")] [TestCase("og_box")]
        [TestCase("og_crank")] [TestCase("ht_hat")] [TestCase("roj_hat")] [TestCase("cs_hat")] [TestCase("fg_hat")] [TestCase("fks_hat")] [TestCase("wd_hat")] [TestCase("wm_hat")] [TestCase("wd_veil")]
        [TestCase("fks_table")] [TestCase("fks_wand")] [TestCase("fg_tripod")] [TestCase("pm_pram")] [TestCase("vl_frame")] [TestCase("vl_wheel")] [TestCase("wm_lamp")] [TestCase("wm_rattle")] [TestCase("pol_beater")] [TestCase("pol_rack")] [TestCase("pol_rug")] [TestCase("kra_frame")] [TestCase("kra_stack")]
        [TestCase("mail_bag")] [TestCase("mail_flag")] [TestCase("kup_wreath")] [TestCase("ls_nest")] [TestCase("vk_soil")] [TestCase("vk_clod")] [TestCase("vk_sprout")] [TestCase("kp_soil")] [TestCase("sv_shoot")] [TestCase("wr_bloom")] [TestCase("wr_stem")] [TestCase("wr_ring")] [TestCase("ws_cloth")]
        [TestCase("ws_stone")] [TestCase("wd_arch")] [TestCase("lan_paper")] [TestCase("lan_rim")] [TestCase("bm_rack")] [TestCase("bm_shut")] [TestCase("bln_ball")] [TestCase("slc_bar")] [TestCase("slc_bell")] [TestCase("snv_heap")] [TestCase("snv_float")] [TestCase("roj_box")] [TestCase("roj_cluster")]
        [TestCase("shl_scallop")] [TestCase("shl_spiral")] [TestCase("shl_cowrie")] [TestCase("pg_plough")] [TestCase("nts_rack")] [TestCase("vnk_rack")] [TestCase("hv_stick")] [TestCase("ml_hill")] [TestCase("fkl_spear")] [TestCase("fkl_torch")] [TestCase("sh_pile")] [TestCase("sh_tuft")] [TestCase("rsw_bar")]
        // step U1095: Core/Oddments
        [TestCase("pl_horse")] [TestCase("thr_canvas")] [TestCase("thr_grain")] [TestCase("brt_hole")] [TestCase("brt_honey")] [TestCase("kra_cloth")] [TestCase("kra_hump")] [TestCase("kra_dye")] [TestCase("wn_rag")] [TestCase("kn_rope")] [TestCase("kn_line")] [TestCase("hrb_fl")] [TestCase("hrb_line")] [TestCase("jg_ball")] [TestCase("sbk_stick")] [TestCase("lm_pole")] [TestCase("pn_roll")] [TestCase("snv_rope")]
        public void EachIsWholeAndAsLargeAsBefore(string type)
        {
            type = "rs_" + type; var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); double[] lo = { 9, 9, 9 }, hi = { -9, -9, -9 }; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); double[] v = { x, y, z }; for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], v[i]); hi[i] = Math.Max(hi[i], v[i]); } }
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, t)); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, 3600, type);
            foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1); foreach (int k in t) Assert.IsTrue(k >= 0 && k < all); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6);
            double size = Enumerable.Range(0, 3).Max(i => hi[i] - lo[i]), far = Math.Max(.006, .085 * size); for (int i = 0; i < 3; i++) { double now0 = Enumerable.Range(0, all).Min(k => p[k * 3 + i]), now1 = Enumerable.Range(0, all).Max(k => p[k * 3 + i]); Assert.AreEqual(lo[i], now0, far, type + " from " + i); Assert.AreEqual(hi[i], now1, far, type + " to " + i); }
            int astray = 0; for (int k = 0; k < t.Count; k += 3)
            {
                int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                if (x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]) < -1e-12) astray++;
            }
            Assert.LessOrEqual(astray, 4, type);
        }

        // what is poured into a vessel shows in it: nothing of the vessel lies over its middle between its floor and its rim
        [TestCase("vdr_bucket", .076)] [TestCase("vdr_barrel", .040)] [TestCase("mk_pail", .020)] [TestCase("kp_basket", .020)] [TestCase("by_basket", .016)] [TestCase("app_basket", .0)] [TestCase("hrb_bkt", .050)] [TestCase("yk_yoke", .152)] [TestCase("roj_box", .0)]
        public void AVesselIsOpen(string type, double level)
        {
            var p = new List<double>(); var t = new List<int>(); Herds.Shape("rs_" + type, p, new List<double>(), new List<double>(), t); double at = type == "yk_yoke" ? .27 : 0, z0 = type == "yk_yoke" ? -.01 : 0; int over = 0;
            for (int k = 0; k < t.Count; k += 3) { double[] X(int i) => new[] { p[t[k + i] * 3] - at - .011, p[t[k + i] * 3 + 1], p[t[k + i] * 3 + 2] - z0 - .017 }; double[] a = X(0), b = X(1), c = X(2); double S(double[] u, double[] v) => u[0] * v[2] - u[2] * v[0]; double ab = S(a, b), bc = S(b, c), ca = S(c, a); if (!(ab > 0 && bc > 0 && ca > 0 || ab < 0 && bc < 0 && ca < 0)) continue; double y = (a[1] * bc + b[1] * ca + c[1] * ab) / (ab + bc + ca); if (y > level) over++; }
            Assert.AreEqual(0, over, type);
        }
    }
}
