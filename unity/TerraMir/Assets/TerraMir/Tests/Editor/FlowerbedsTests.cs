// Step U1066: the flower beds, the flower tub, the barrow and the vase
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FlowerbedsTests
    {
        static (List<double> pos, List<double> nor, List<double> col, List<int> tri) Made(string type)
        {
            var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Ornaments.Strip(type, new float[0], new float[0], rest, pos, nor, col, tri), type); Assert.IsEmpty(rest); return (pos, nor, col, tri);
        }

        [Test]
        public void ABedLiesInItsFrameAndAsHighAsFeetExpect()
        {
            for (int s = 0; s < Flowerbeds.SORTS; s++)
            {
                string type = Flowerbeds.Name(s); Assert.AreEqual(s, Flowerbeds.Sort(type)); var (pos, nor, col, tri) = Made(type); Assert.Greater(tri.Count / 3, 2000, type); Assert.Less(tri.Count / 3, 5200, type); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count);
                foreach (int k in tri) Assert.IsTrue(k >= 0 && k < pos.Count / 3); foreach (var l in new[] { pos, nor, col }) foreach (double x in l) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), type);
                for (int k = 0; k < pos.Count; k += 3) { Assert.Less(Math.Max(Math.Abs(pos[k]), Math.Abs(pos[k + 2])), Kerbs.HALF + .03, type); Assert.Greater(pos[k + 1], -.001, type); Assert.Less(pos[k + 1], .36, type); }
                // whoever walks through it walks on the earth: Core/Kerbs lifts the feet by HIGH
                double earth = 0; for (int k = 0; k < pos.Count; k += 3) if (col[k] < .14 && col[k + 1] < .075 && col[k + 2] < .04) earth = Math.Max(earth, pos[k + 1]); Assert.Greater(earth, Kerbs.HIGH - .05, type); Assert.Less(earth, Kerbs.HIGH + .02, type);
            }
            Assert.AreEqual(-1, Flowerbeds.Sort("dec_12"));
        }

        [Test]
        public void TheThreePlantingsAreOfOtherColoursAndNeighboursDiffer()
        {
            string Hues(string type) { var (_, _, col, _) = Made(type); int rose = 0, sun = 0, blue = 0, pale = 0; for (int k = 0; k < col.Count; k += 3) { double r = col[k], g = col[k + 1], b = col[k + 2]; if (r > .6 && g < .5 * r) rose++; else if (r > .6 && b < .3 * r) sun++; else if (b > .4 && b > 1.3 * r) blue++; else if (r > .7 && b > .6) pale++; } Assert.Greater(rose, 30, type); Assert.Greater(sun, 30, type); Assert.Greater(blue, 30, type); Assert.Greater(pale, 30, type); return $"{rose} {sun} {blue} {pale}"; }
            Assert.AreEqual(Flowerbeds.SORTS, Enumerable.Range(0, Flowerbeds.SORTS).Select(s => Hues(Flowerbeds.Name(s))).Distinct().Count());
            const int W = 70; var many = new int[Flowerbeds.SORTS]; int same = 0, all = 0; for (int c = 0; c < W * 60; c++) { many[Flowerbeds.At(c, W)]++; if (c % W < W - 1) { all++; if (Flowerbeds.At(c, W) == Flowerbeds.At(c + 1, W)) same++; } }
            foreach (int n in many) Assert.Greater(n, W * 60 / 5); Assert.Less(same, all * .35);
        }

        [Test]
        public void TheTubHasEarthAndFlowersOverIt()
        {
            var (pos, _, col, tri) = Made("dec_31"); Assert.Less(tri.Count / 3, 4200); double top = 0; for (int k = 0; k < pos.Count; k += 3) { top = Math.Max(top, pos[k + 1]); Assert.Less(Math.Sqrt(pos[k] * pos[k] + pos[k + 2] * pos[k + 2]), .26); Assert.Greater(pos[k + 1], -.02); } Assert.Greater(top, .44); Assert.Less(top, .62);
        }

        // step U1067 (Core/Allotment)
        [TestCase("dec_16", 5000, .46, 1.05)] [TestCase("dec_20", 2300, .20, .96)] [TestCase("dec_25", 3900, .34, .40)] [TestCase("dec_37", 2300, .39, .24)] [TestCase("dec_40", 1700, .34, .20)]
        public void TheOthersStandWithinTheirCell(string type, int most, double wide, double high)
        {
            var (pos, nor, col, tri) = Made(type); Assert.Less(tri.Count / 3, most, type); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); double top = 0;
            for (int k = 0; k < pos.Count; k += 3) { Assert.Less(Math.Max(Math.Abs(pos[k]), Math.Abs(pos[k + 2])), wide, type); Assert.Greater(pos[k + 1], -.06, type); top = Math.Max(top, pos[k + 1]); } Assert.Less(top, high, type); Assert.Greater(top, high * .6, type);
            foreach (var l in new[] { pos, nor, col }) foreach (double x in l) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), type);
        }

        // the cherry is painted by its blossoms' hue (Core/Dyes), its bark, leaves and the hearts of the flowers are not
        [Test]
        public void TheCherryIsPaintedByItsBlossoms()
        {
            var (_, _, col, _) = Made("dec_16"); float Shown(double x) => (float)(x <= .0031308 ? 12.92 * x : 1.055 * Math.Pow(Math.Min(1, x), 1 / 2.4) - .055); int pink = 0, painted = 0;
            for (int k = 0; k < col.Count; k += 3) { float r = Shown(col[k]), g = Shown(col[k + 1]), b = Shown(col[k + 2]); bool blossom = col[k] > .5 && col[k + 1] > .2 && col[k + 2] > col[k + 1]; if (blossom) pink++; if (Dyes.New(16, 2, ref r, ref g, ref b) && blossom) painted++; } Assert.Greater(pink, 1500); Assert.Greater(painted, pink * .97);
        }

        // where Core/PumpkinPatch lays its pumpkins there is earth, not a leaf on a stalk; and the sunflowers' stalks begin in it
        [Test]
        public void ThePumpkinsLieOnTheEarth()
        {
            double Earth(string type, double x, double z) { var (pos, _, col, _) = Made(type); double best = 9, y = 0; for (int k = 0; k < pos.Count; k += 3) if (col[k] < .16 && col[k + 1] < .085 && col[k + 2] < .045) { double d = Math.Abs(pos[k] - x) + Math.Abs(pos[k + 2] - z); if (d < best) { best = d; y = pos[k + 1]; } } return y; }
            foreach (var s in PumpkinPatch.SPOTS) Assert.AreEqual(.092, Earth("dec_37", s[0], s[1]), .016); foreach (var s in WindDecor.BED) Assert.AreEqual(.062, Earth("dec_40", s[0], s[1]), .014);
        }
    }
}
