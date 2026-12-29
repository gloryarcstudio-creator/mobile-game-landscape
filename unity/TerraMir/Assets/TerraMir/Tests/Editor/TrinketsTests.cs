using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U779: the small decorations made anew
    public class TrinketsTests
    {
        static Dictionary<string, (float[] p, float[] c)> all;
        static (float[] p, float[] c) Of(string type)
        {
            if (all == null) { all = new Dictionary<string, (float[], float[])>(); foreach (string file in new[] { "decormesh", "raremesh", "playmesh", "critters" }) foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/" + file).bytes)) if (Trinkets.Is(b.Type) || b.Type == "dec_12") all[b.Type] = (b.Pos, b.Col); }
            return all[type];
        }

        // how many corners give way, how many triangles come at most, how far beyond the old model's box
        [TestCase("dec_11", 12 * 3 * 3, 700, .075)]
        [TestCase("dec_19", 12 * 3, 200, .02)]
        [TestCase("dec_21", (64 + 32 + 4 * 20) * 3, 3400, .13)]   // step U1066: with its flowers
        [TestCase("dec_24", 372 * 3, 3600, .09)]   // two hoops instead of one
        [TestCase("dec_29", (80 + 80 + 20 + 2 * 12) * 3, 1800, .13)]   // stalks lie further round it
        [TestCase("dec_30", (160 + 3 * 20 + 3 * 12) * 3, 1800, .07)]
        [TestCase("dec_37", 3 * 12 * 3, 1200, .06)]
        [TestCase("dec_39", 4 * 12 * 3, 800, .02)]
        [TestCase("dec_40", 12 * 3, 200, .03)]
        [TestCase("dec_42", 152 * 3, 1900, .07)]   // the ends of the twigs
        [TestCase("dec_43", 84 * 3, 1700, .055)]
        [TestCase("dec_44", 6 * 12 * 3, 2200, .08)]
        [TestCase("dec_49", 3 * 12 * 3, 700, .02)]
        [TestCase("dec_55", 252 * 3, 3400, .16)]
        [TestCase("dec_61", (3 * 14 + 2 * 12) * 3, 1500, .07)]
        [TestCase("rs_wnd_stem", 132, 900, .16)]   // larger leaves, and all round the stalk: up to .21 from it
        [TestCase("rs_wnd_head", 576, 2600, .06)]
        [TestCase("rs_wnd_pin", 204, 1400, .06)]      // step U1036: eight sheets
        [TestCase("rs_wnd_vane", 2 * 12 * 3, 1300, .10)]
        [TestCase("cartop", 1308 - (64 + 20) * 3, 9000, .06)]
        public void TheNewStandsWhereTheOldStood(string type, int gone, int most, double beyond)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Trinkets.Strip(type, p, c, rest, pos, nor, col, tri), type);
            Assert.AreEqual(gone, p.Length / 3 - rest.Count, type); Assert.Greater(tri.Count, 0); Assert.LessOrEqual(tri.Count / 3, most, type); Assert.AreEqual(0, rest.Count % 3); Assert.AreEqual(rest.Count, rest.Distinct().Count());
            Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); foreach (int k in tri) Assert.IsTrue(k >= 0 && k < pos.Count / 3); foreach (var l in new[] { pos, nor, col }) foreach (double x in l) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), type); foreach (double x in col) Assert.IsTrue(x >= 0 && x <= 1);
            for (int d = 0; d < 3; d++)
            {
                double lo = double.MaxValue, hi = double.MinValue; for (int k = d; k < p.Length; k += 3) { lo = Math.Min(lo, p[k]); hi = Math.Max(hi, p[k]); }
                for (int k = d; k < pos.Count; k += 3) Assert.IsTrue(pos[k] > lo - beyond && pos[k] < hi + beyond, type + " " + d + ": " + pos[k] + " out of " + lo + ".." + hi);
            }
        }

        [Test]
        public void OthersStandAsTheyAre()
        {
            var (p, c) = Of("dec_12"); var none = new List<double>(); Assert.IsFalse(Trinkets.Strip("dec_12", p, c, new List<int>(), none, none, none, new List<int>())); Assert.IsEmpty(none);
            foreach (int kind in new[] { 11, 19, 21, 24, 29, 30, 37, 39, 40, 42, 43, 44, 49, 55, 61 }) Assert.IsFalse(Ornaments.Is("dec_" + kind) || Fittings.Is("dec_" + kind), "in one list only: " + kind);
        }

        // step U781
        [Test]
        public void TheHayIsOneHeapRoundItsPole()
        {
            var (p, c) = Of("dec_29"); var rest = new List<int>(); var pos = new List<double>(); var none = new List<double>(); Trinkets.Strip("dec_29", p, c, rest, pos, new List<double>(), new List<double>(), new List<int>());
            Assert.AreEqual(20 * 3, rest.Count, "the pole stays"); double Far(double low, double high) { double r = 0; for (int k = 0; k < pos.Count; k += 3) if (pos[k + 1] >= low && pos[k + 1] < high) r = Math.Max(r, Math.Sqrt(pos[k] * pos[k] + pos[k + 2] * pos[k + 2])); return r; }
            for (double y = .1; y < .55; y += .1) Assert.Greater(Far(y, y + .1) + .012, Far(y + .1, y + .2), "narrower toward the top, at " + y);
        }

        // step U1066: the paint of the barrow and the vase is found by its hue (Core/Dyes): no flower may be of it
        [TestCase("dec_55", 55, .16)] [TestCase("dec_21", 21, .40)]
        public void TheFlowersAreNotPaintedWithTheBarrow(string type, int kind, double under)
        {
            var (p, c) = Of(type); var pos = new List<double>(); var col = new List<double>(); Assert.IsTrue(Trinkets.Strip(type, p, c, new List<int>(), pos, new List<double>(), col, new List<int>())); int painted = 0;
            float Shown(double x) => (float)(x <= .0031308 ? 12.92 * x : 1.055 * Math.Pow(x, 1 / 2.4) - .055);
            for (int k = 0; k < pos.Count; k += 3) { float r = Shown(col[k]), g = Shown(col[k + 1]), b = Shown(col[k + 2]); if (!Dyes.New(kind, 3, ref r, ref g, ref b)) continue; painted++; Assert.Less(pos[k + 1], under + .10, type); }
            Assert.Greater(painted, 100, type);
        }

        [Test]
        public void TheBarrowStandsOnItsWheelAndTwoLegs()
        {
            var (p, c) = Of("dec_55"); var pos = new List<double>(); Trinkets.Strip("dec_55", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()); bool At(Func<double, double, bool> there) { for (int k = 0; k < pos.Count; k += 3) if (pos[k + 1] < .012 && there(pos[k], pos[k + 2])) return true; return false; }
            Assert.IsTrue(At((x, z) => Math.Abs(x) < .02 && z > .18), "the wheel"); Assert.IsTrue(At((x, z) => x > .09 && z < -.08), "a leg"); Assert.IsTrue(At((x, z) => x < -.09 && z < -.08), "the other leg");
            for (int k = 1; k < pos.Count; k += 3) Assert.Greater(pos[k], -.012);
        }

        // step U782
        [Test]
        public void TheStorksStandInTheirNest()
        {
            var (p, c) = Of("dec_42"); var pos = new List<double>(); var none = new List<double>(); Trinkets.Strip("dec_42", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>());
            double top = 0, rim = 0; for (int k = 0; k < pos.Count; k += 3) { double r = Math.Sqrt(pos[k] * pos[k] + pos[k + 2] * pos[k + 2]); if (r < .1) top = Math.Max(top, pos[k + 1]); if (r > .17) rim = Math.Max(rim, pos[k + 1]); }
            Assert.AreEqual(1.40, top, .02, "as high as the page's"); Assert.Greater(rim, top + .005);
        }

        [Test]
        public void OneCanWalkThroughTheArch()
        {
            var (p, c) = Of("dec_24"); var pos = new List<double>(); Trinkets.Strip("dec_24", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>());
            for (int k = 0; k < pos.Count; k += 3) if (Math.Abs(pos[k]) < .17) Assert.Greater(pos[k + 1], .62, "nothing hangs in the way");
        }

        [Test]
        public void SomeoneLiesInTheHammockNotUnderIt()
        {
            var (p, c) = Of("dec_44"); var pos = new List<double>(); var none = new List<double>(); Trinkets.Strip("dec_44", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>());
            for (int k = 0; k < pos.Count; k += 3) if (Math.Abs(pos[k]) < .06 && Math.Abs(pos[k + 2]) < .04) Assert.Less(pos[k + 1], .29, "the middle of the cloth is where the page's boards lay");
        }
    }
}
