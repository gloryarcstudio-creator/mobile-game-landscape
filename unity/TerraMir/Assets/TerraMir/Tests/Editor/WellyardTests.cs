using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1032: the well, the rain barrel, the fish rack and the wind chimes (Core/Wellyard)
    public class WellyardTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            // the corners within a box
            public int In(double x0, double x1, double y0, double y1, double z0, double z1) { int n = 0; for (int k = 0; k < P.Count; k += 3) if (P[k] >= x0 && P[k] <= x1 && P[k + 1] >= y0 && P[k + 1] <= y1 && P[k + 2] >= z0 && P[k + 2] <= z1) n++; return n; }
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_64", 3600)] [TestCase("bare_64", 2600)] [TestCase("dec_71", 6500)] [TestCase("dec_73", 13500)] [TestCase("bare_73", 9500)] [TestCase("dec_76", 12500)] [TestCase("bare_76", 9500)]
        [TestCase("wellsweep", 1500)] [TestCase("wellrope", 2200)] [TestCase("barrelwater", 400)] [TestCase("rackfish", 520)] [TestCase("rackloop", 160)] [TestCase("chimetube", 250)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.LessOrEqual(s.T.Count / 3, most, type);
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type);
            if (type[3] != '_' && type[4] != '_') return; Assert.GreaterOrEqual(s.Low(1), -.05, "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .46); if (type != "dec_76") Assert.Less(Math.Max(s.High(2), -s.Low(2)), .52);
        }

        [Test]
        public void ThePailGoesDownIntoTheWell()
        {
            var well = Of("bare_76"); var rope = Of("wellrope"); double wide = Math.Max(rope.High(0), rope.High(2)), low = 9;
            for (double th = Sweep.SH_DOWN; th <= Sweep.SH_UP; th += .02)
            {
                Sweep.Tip(th, out double y, out double z); if (y - .48 > .310) continue; low = Math.Min(low, y - .48); int hit = 0; for (int k = 0; k < well.P.Count; k += 3) if (well.P[k + 1] > Math.Max(y - .48, .215) && well.P[k + 1] < y - .30 && Math.Abs(well.P[k]) < wide && Math.Abs(well.P[k + 2] - z) < wide) hit++;
                Assert.AreEqual(0, hit, "between the planks at " + th.ToString("F2"));
            }
            Assert.Less(low, .200, "as far as the water"); Assert.Greater(well.In(-.08, .08, Sweep.SH_PIV[1], Sweep.SH_PIV[1] + .02, -.33, -.31), 0, "a pin where the pole turns"); var pole = Of("wellsweep"); Assert.AreEqual(Sweep.SH_LONG, pole.High(2), .03, "as long as the page's"); Assert.Less(pole.Low(1), -.10, "a stone below its short end");
        }

        [Test]
        public void TheBarrelHoldsTheWater()
        {
            var s = Of("dec_71"); foreach (double lv in new[] { 0.0, .3, 1 }) { double y = Core.RainBarrel.SurfaceY(lv); Assert.Less(y, .345, "below the rim"); Assert.Greater(y, .038, "over the floor"); Assert.AreEqual(0, s.In(-.075, .075, y + .006, .44, -.075, .075), "nothing in the way of it"); } Assert.Less(Of("barrelwater").High(0), .1330);
            Assert.Greater(s.In(-.075, .005, .445, .500, -.075, .005), 0, "the hollowed log ends where the drops fall from");
        }

        [Test]
        public void TheFishHangOnTheRods()
        {
            var s = Of("bare_73"); foreach (var at in FishRacks.SLOT) { bool Rod(double x) => s.In(x - .30, x + .30, at[1] - .014, at[1] + .012, at[2] - .011, at[2] + .011) > 0; Assert.IsTrue(Rod(at[0])); Assert.AreEqual(0, s.In(at[0] - .040, at[0] + .040, at[1] - .165, at[1] - .020, at[2] - .015, at[2] + .015), "and nothing else there"); }
            var fish = Of("rackfish"); Assert.Less(fish.Low(1), -.150); Assert.Less(fish.High(1), .003); double Back(int side) => Enumerable.Range(0, fish.P.Count / 3).Where(k => fish.P[k * 3] * side > .015 && fish.P[k * 3 + 1] < -.05 && fish.P[k * 3 + 1] > -.14).Average(k => fish.C[k * 3 + 1]); Assert.Greater(Back(-1), Back(1) + .2, "a dark back and a white belly");
        }

        [Test]
        public void TheChimesHangClearAndTheirSailSways()
        {
            var s = Of("bare_64"); foreach (var at in FishRacks.TUBE) Assert.AreEqual(0, s.In(at[0] - .006, at[0] + .006, at[1] - at[3], at[1] - .004, at[2] - .006, at[2] + .006), "room for every tube"); Assert.Greater(Dooryard.Sway("bare_64", .17, .30, 0), .10); Assert.AreEqual(0, Dooryard.Sway("bare_64", 0, .30, 0)); Assert.AreEqual(0, Dooryard.Sway("bare_64", .17, .56, 0)); Assert.AreEqual(0, Dooryard.Sway("dec_71", .17, .30, 0));
        }
    }
}
