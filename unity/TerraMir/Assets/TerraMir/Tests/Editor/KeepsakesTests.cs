// Step U837: every find of the journal has a model of its own for its picture (Core/Keepsakes): whole, about one unit large, standing on the ground, unlike the others.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class KeepsakesTests
    {
        [Test]
        public void EveryFindHasItsModel([Range(0, 19)] int find)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Keepsake(find / 4, find % 4, p, n, c, t); int all = p.Count / 3; string name = Journal.FINDS[find / 4].Items[find % 4];
            Assert.Greater(t.Count, 300, name); Assert.Less(t.Count, 3 * 40000, name); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(0, t.Count % 3); Assert.IsTrue(t.All(k => k >= 0 && k < all), name);
            Assert.IsTrue(p.All(v => !double.IsNaN(v) && !double.IsInfinity(v)), name); Assert.IsTrue(c.All(v => v >= 0 && v <= 1), name); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6, name);
            double[] lo = new double[3], hi = new double[3]; for (int i = 0; i < 3; i++) { lo[i] = Enumerable.Range(0, all).Min(k => p[k * 3 + i]); hi[i] = Enumerable.Range(0, all).Max(k => p[k * 3 + i]); }
            double size = Math.Max(hi[0] - lo[0], hi[1] - lo[1]); Assert.IsTrue(size > .7 && size < 1.35, name + " is " + size + " large"); Assert.IsTrue(lo[1] > -.10 && lo[1] < .16, name + " begins at " + lo[1]); Assert.IsTrue(Math.Abs(hi[0] + lo[0]) < .5, name + " stands aside");
        }

        [Test]
        public void TheFindsAreFiveTimesFour() { Assert.AreEqual(5, Journal.FINDS.Length); foreach (var f in Journal.FINDS) Assert.AreEqual(4, f.Items.Length); Assert.AreEqual(20, Journal.FINDS.SelectMany(f => f.Items).Distinct().Count()); }
    }
}
