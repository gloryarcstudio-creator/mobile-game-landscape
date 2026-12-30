// Step U823: the people outside the village's list and what they stand by (Core/Wayfarers) are whole, and as large as the page's, so they sit, row and ride as before.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WayfarersTests
    {
        [TestCase("bk_fig", 7000)] [TestCase("bk_arm", 400)] [TestCase("bk_glove", 400)] [TestCase("bk_smoker", 1600)] [TestCase("bk_frame", 1600)] [TestCase("bk_roof", 1600)] [TestCase("or_fig", 7000)] [TestCase("or_arm", 400)]
        [TestCase("or_hand", 400)] [TestCase("or_tel", 1600)] [TestCase("plt_man", 7500)] [TestCase("plt_pole", 900)] [TestCase("plt_raft", 3700)] [TestCase("rgt_rower", 7000)] [TestCase("rs_ri_rider", 13800)] [TestCase("rs_bh_horse", 12800)]
        [TestCase("rs_pg_horse", 8500)] [TestCase("rs_bh_leg", 1300)] [TestCase("bzr_pies", 12700)] [TestCase("bzr_toys", 11000)] [TestCase("bzr_honey", 12500)] [TestCase("bl_balloon", 18500)] [TestCase("lv_can", 1800)] [TestCase("grb_stump", 3700)]
        [TestCase("grb_rack", 900)] [TestCase("grb_mush", 500)] [TestCase("rs_kup_head", 3600)] [TestCase("gmk_cloth", 3600)]
        // step U824 (Core/Haunts): where the animals live and sit, and what grows by the water
        [TestCase("lily", 1700)] [TestCase("jcn_pad", 600)] [TestCase("jcn_flower", 700)] [TestCase("lotus_pad", 800)] [TestCase("lotus_cup", 1000)] [TestCase("lotus_petal", 300)] [TestCase("lotus_pod", 1550)] [TestCase("reed", 800)] [TestCase("thistle", 700)]
        [TestCase("thistle_head", 1000)] [TestCase("thistle_seed", 1000)] [TestCase("kingfisher_twig", 500)] [TestCase("lgk_twig", 300)] [TestCase("sov_branch", 400)] [TestCase("slv_branch", 700)] [TestCase("beaver_branch", 700)] [TestCase("turtle_log", 2400)] [TestCase("brd_stump", 1800)] [TestCase("hpy_nest", 1700)]
        [TestCase("gr_nest", 900)] [TestCase("ftn_nest", 1000)] [TestCase("cmp_nest", 900)] [TestCase("hmk_nest", 2100)] [TestCase("lct_nest", 3200)] [TestCase("wvr_nest", 1700)] [TestCase("beaver_lodge", 2800)] [TestCase("gey_rim", 1000)] [TestCase("rs_thr_straw", 1600)]
        [TestCase("krl_branch", 700)] [TestCase("shk_tree", 900)] [TestCase("bao_tree", 4600)] [TestCase("bao_flower", 1400)] [TestCase("hedgehog_apple", 500)] [TestCase("kpc_anvil", 900)]
        public void EachIsWholeAndAsLargeAsBefore(string type, int most)
        {
            var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); double[] lo = { 9, 9, 9 }, hi = { -9, -9, -9 }; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); double[] v = { x, y, z }; for (int i = 0; i < 3; i++) { lo[i] = Math.Min(lo[i], v[i]); hi[i] = Math.Max(hi[i], v[i]); } }
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, t)); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, most, type);
            foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1); foreach (int k in t) Assert.IsTrue(k >= 0 && k < all); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6);
            double size = Enumerable.Range(0, 3).Max(i => hi[i] - lo[i]), far = Math.Max(.006, .085 * size); for (int i = 0; i < 3; i++) { double now0 = Enumerable.Range(0, all).Min(k => p[k * 3 + i]), now1 = Enumerable.Range(0, all).Max(k => p[k * 3 + i]); Assert.AreEqual(lo[i], now0, far, type + " from " + i); Assert.AreEqual(hi[i], now1, far, type + " to " + i); }
            int astray = 0; for (int k = 0; k < t.Count; k += 3)
            {
                int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                if (x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]) < -1e-12) astray++;
            }
            Assert.LessOrEqual(astray, 6, type);
        }
    }
}
