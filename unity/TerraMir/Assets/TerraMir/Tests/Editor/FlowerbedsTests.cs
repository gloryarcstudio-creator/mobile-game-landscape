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
    }
}
