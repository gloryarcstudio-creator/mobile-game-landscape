// Those who live in the cove, drawn anew in step U1106 (Core/Covefolk): as large as the page's, each skin seen from outside, not too heavy.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CovefolkTests
    {
        static double[] Bounds(IReadOnlyList<double> p) { var r = new double[6]; for (int i = 0; i < 3; i++) { r[i] = double.MaxValue; r[i + 3] = double.MinValue; for (int k = i; k < p.Count; k += 3) { r[i] = Math.Min(r[i], p[k]); r[i + 3] = Math.Max(r[i + 3], p[k]); } } return r; }
        static double[] Page(string type) { var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); var p = new List<double>(); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); } return Bounds(p); }

        [TestCase("anemone", 1000)] [TestCase("gel_seg", 150)] [TestCase("gel_head", 1300)] [TestCase("fzl_float", 2000)] [TestCase("fzl_crest", 700)] [TestCase("fzl_tentacles", 1100)] [TestCase("plh_seg", 260)] [TestCase("plh_head", 1500)]
        [TestCase("gby_ball", 200)] [TestCase("gby_pile", 2200)] [TestCase("htc_nest", 3000)] [TestCase("glt_cast", 600)] [TestCase("kms_shell", 1100)] [TestCase("kpc_shell", 400)] [TestCase("rkb_snail", 1900)] [TestCase("strider", 1700)] [TestCase("osprey_feet", 1000)] [TestCase("orl_fish", 1300)]
        public void AsLargeAsThePagesAndNotTooHeavy(string type, int most)
        {
            var pos = new List<double>(); var nor = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(type, pos, nor, new List<double>(), tri), type); double[] was = Page(type), now = Bounds(pos); double side = Math.Max(was[3] - was[0], Math.Max(was[4] - was[1], was[5] - was[2]));
            string all = type + " " + string.Join(" ", was.Select(v => Math.Round(v * 1000))) + " | " + string.Join(" ", now.Select(v => Math.Round(v * 1000))) + " | " + tri.Count / 3; for (int i = 0; i < 6; i++) Assert.AreEqual(was[i], now[i], .26 * side, all); Assert.Less(tri.Count / 3, most, all); Assert.AreEqual(pos.Count, nor.Count); foreach (double v in pos) Assert.IsFalse(double.IsNaN(v), all); foreach (double v in nor) Assert.IsFalse(double.IsNaN(v), all);
        }
    }
}
