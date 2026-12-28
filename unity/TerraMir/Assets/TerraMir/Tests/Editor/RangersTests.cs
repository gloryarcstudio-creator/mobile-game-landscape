using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1051: the ranger's lodge and the bird station (Core/Rangers)
    public class RangersTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static readonly Dictionary<string, Shape> MADE = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (MADE.TryGetValue(type, out var s)) return s; var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == type && !q.Ruin); s = new Shape { Page = (float[])b.Pos.Clone() }; Hips.Straighten(type, s.Page); Assert.IsTrue(Fittings.Strip(type, s.Page, b.Col, s.Rest, s.P, s.N, s.C, s.T), type); return MADE[type] = s; }
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));

        [TestCase("lodge")]
        [TestCase("birdst")]
        public void Shapes(string type)
        {
            var s = Of(type); Assert.That(s.T.Count / 3, Is.InRange(9000, 26000)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            foreach (var p in s.All) if (Math.Abs(p[0]) > 2.1 || Math.Abs(p[2]) > 2.1 || p[1] < (type == "birdst" ? -.20 : -.05) || p[1] > 3.15) Assert.Fail(Told(p));
        }

        // no wedge of the page is left under the shingles, and both slopes reach as far
        [TestCase("lodge", 1.50, -.55, -1.5, .6, .9)]
        [TestCase("birdst", 1.315, -1.0, -.1, 1.5, .82)]
        public void TheRoofIsLaidWhereItWas(string type, double top, double mid, double x0, double x1, double eave)
        {
            var s = Of(type); Assert.IsFalse(s.Rest.Any(k => s.Page[k * 3] > x0 && s.Page[k * 3] < x1 && s.Page[k * 3 + 1] > eave + .08 && s.Page[k * 3 + 2] < mid + .7), "a wedge of the page");
            var up = Enumerable.Range(0, s.Count).Where(k => s.N[k * 3 + 1] > .5 && s.N[k * 3 + 1] < .95 && s.P[k * 3] > x0 + .1 && s.P[k * 3] < (type == "lodge" ? -1.0 : x1 - .1) && s.P[k * 3 + 1] > eave - .1 && s.P[k * 3 + 2] < mid + .9 && Math.Abs(s.P[k * 3 + 2] - mid) > .5).Select(s.At).ToList(); Assert.Greater(up.Count, 120); Assert.AreEqual(mid - up.Min(p => p[2]), up.Max(p => p[2]) - mid, .03); Assert.AreEqual(top, s.All.Where(p => Math.Abs(p[2] - mid) < .02 && p[0] > x0 + .1 && p[0] < x1 - .1 && p[1] < top + .06).Max(p => p[1]), .04);
        }

        // moss grows on the ranger's shingles near the eaves, not along the ridge; there is none on the station's tiles
        [Test]
        public void MossGrowsNearTheEaves()
        {
            double Green(Shape s, double y0, double y1, double z0, double z1, double x0, double x1) { var on = Enumerable.Range(0, s.Count).Where(k => s.N[k * 3 + 1] > .5 && s.N[k * 3 + 1] < .95 && s.P[k * 3 + 1] > y0 && s.P[k * 3 + 1] < y1 && s.P[k * 3 + 2] > z0 && s.P[k * 3 + 2] < z1 && s.P[k * 3] > x0 && s.P[k * 3] < x1).ToList(); Assert.Greater(on.Count, 100); return on.Count(k => s.C[k * 3 + 1] > s.C[k * 3] * 1.1) / (double)on.Count; }
            var lodge = Of("lodge"); double low = Green(lodge, .86, 1.05, -1.40, .3, -1.5, .6), high = Green(lodge, 1.36, 1.52, -1.40, .3, -1.5, .6); Assert.That(low, Is.InRange(.12, .75)); Assert.Less(high, low * .4); Assert.AreEqual(0, Green(Of("birdst"), .8, 1.35, -1.7, -.3, -.1, 1.5));
        }

        [Test]
        public void OneWalksInThroughThePorch()
        {
            var s = Of("lodge"); foreach (var p in s.All) if (Math.Abs(p[0] + .45) < .20 && p[2] > .19 && p[2] < .80 && p[1] > .18 && p[1] < .70) Assert.Fail("in the way: " + Told(p));
            Assert.AreEqual(2, new[] { -1, 1 }.Count(a => s.All.Any(p => Math.Abs(p[0] + .45 - a * .33) < .04 && Math.Abs(p[2] - .54) < .04 && p[1] > .70))); var glow = Evening.Lin(Quayside.Lamp("lodge")); Assert.IsTrue(Enumerable.Range(0, s.Count).Any(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - glow[i]) < 1e-6) && Math.Abs(s.P[k * 3 + 2] - .54) < .05), "the lantern beside the porch");
        }

        // Core/BirdWatcher climbs before the rungs, through the gap of the rail and stands on the boards
        [Test]
        public void TheWatcherFindsHisWayUp()
        {
            var s = Of("birdst"); double Man(double y) => .88 - .24 * y; var rungs = s.All.Where(p => Math.Abs(p[0] + 1.05) < .135 && p[1] > .06 && p[1] < 1.90 && p[2] > .33 && p[2] < .90).ToList(); Assert.Greater(rungs.Select(p => Math.Round(p[1] / .125)).Distinct().Count(), 12); foreach (var p in rungs) Assert.That(Man(p[1]) - p[2], Is.InRange(.05, .22), Told(p));
            foreach (var p in s.All) if (Math.Abs(p[0] + 1.05) < .10 && p[2] > .16 && p[2] < .50 && p[1] > 2.06 && p[1] < 2.44) Assert.Fail("in the gap: " + Told(p)); foreach (var p in s.All) if (Math.Abs(p[0] + 1.05) < .12 && Math.Abs(p[2] + .30) < .10 && p[1] > 2.06 && p[1] < 2.46) Assert.Fail("where he stands: " + Told(p));
            Assert.AreEqual(2.03, s.All.Where(p => Math.Abs(p[0] + 1.05) < .5 && Math.Abs(p[2] + .30) < .10 && p[1] > 1.9 && p[1] < 2.06).Max(p => p[1]), .012, "the boards");
        }

        // the towers stand: their posts reach from the ground to the floor, four of them, on stones
        [TestCase("lodge", 1.25, .97, .245, 1.50)]
        [TestCase("birdst", -1.05, -.15, .30, 2.005)]
        public void TheTowersStand(string type, double x, double z, double half, double floor)
        {
            var s = Of(type); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { Assert.IsTrue(s.All.Any(p => Math.Abs(p[0] - x - a * (half + .05)) < .07 && Math.Abs(p[2] - z - b * (half + .05)) < .07 && p[1] < .03)); Assert.IsTrue(s.All.Any(p => Math.Abs(p[0] - x - a * half) < .05 && Math.Abs(p[2] - z - b * half) < .05 && Math.Abs(p[1] - floor + .06) < .03)); }
            Assert.IsFalse(s.Rest.Any(k => Math.Abs(s.Page[k * 3] - x) < .5 && Math.Abs(s.Page[k * 3 + 2] - z) < .5 && s.Page[k * 3 + 1] > .2 && (type == "lodge" || s.Page[k * 3 + 1] < 2.9)), "the page's sticks are gone");
        }

        [Test]
        public void TheSockSwellsInTheWind()
        {
            Assert.AreEqual(0, Fittings.Sway("birdst", 1.62, 1.16, -.15)); Assert.Greater(Fittings.Sway("birdst", 1.96, 1.12, -.15), .5); Assert.Greater(Fittings.Sway("birdst", 1.96, 1.12, -.15), Fittings.Sway("birdst", 1.80, 1.15, -.15)); Assert.AreEqual(0, Fittings.Sway("lodge", 1.96, 1.12, -.15));
            var s = Of("birdst"); var cloth = s.All.Where(p => p[0] > 1.69 && Math.Abs(p[2] + .15) < .10 && p[1] > 1.02 && p[1] < 1.26).ToList(); Assert.Greater(cloth.Count, 300); double Wide(double a, double b) => cloth.Where(p => p[0] > a && p[0] < b).Max(p => Math.Abs(p[2] + .15)); Assert.Less(Wide(1.94, 2), Wide(1.69, 1.76) * .7);
        }
    }
}
