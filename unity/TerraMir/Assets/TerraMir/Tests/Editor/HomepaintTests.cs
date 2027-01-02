// Step U1293: the settlement in the light of the hour, and what a neighbour says to the one who comes back.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HomepaintTests
    {
        const int W = 400, H = 92;
        static double Mean(byte[] p) { double s = 0; for (int o = 0; o < p.Length; o += 4) s += p[o] + p[o + 1] + p[o + 2]; return s / (p.Length / 4 * 3); }

        [Test]
        public void TheHoursOfTheClock()
        {
            var at = Enumerable.Range(0, 24).Select(Vista.HourOf).ToArray(); Assert.AreEqual(Vista.HOURS, at.Distinct().Count()); Assert.AreEqual(Vista.NIGHT, at[0]); Assert.AreEqual(Vista.MORNING, at[8]); Assert.AreEqual(Vista.DAY, at[13]); Assert.AreEqual(Vista.EVENING, at[19]); Assert.AreEqual(Vista.NIGHT, at[23]);
            Assert.AreEqual(Vista.HOURS, Enumerable.Range(0, Vista.HOURS).Select(Vista.Greeting).Distinct().Count());
        }

        [Test]
        public void TheLightGoesWithTheHourAndWindowsAreLitAtNight([Values(0, 1, 2, 3, 4)] int stage)
        {
            var light = new double[Vista.HOURS]; byte[] night = null; for (int k = 0; k < Vista.HOURS; k++) { var p = Vista.Home(stage, k, stage > 0, W, H, 5); Assert.AreEqual(W * H * 4, p.Length); Assert.AreEqual(0, p[(H - 1) * W * 4 + 3], "a round upper corner"); Assert.AreEqual(255, p[3]); light[k] = Mean(p); if (k == Vista.NIGHT) night = p; }
            Assert.Less(light[Vista.NIGHT], light[Vista.DAY] * .55); Assert.Less(light[Vista.EVENING], light[Vista.DAY]); Assert.Less(light[Vista.MORNING], light[Vista.DAY] * 1.1); int lit = 0; for (int o = 0; o < night.Length; o += 4) if (night[o] > 235 && night[o + 1] > 205 && night[o + 2] < 190) lit++; Assert.Greater(lit, 6, "lit windows");
        }

        [Test]
        public void ANeighbourHasWordsForEveryReturn()
        {
            var all = Greetings.All().ToArray(); Assert.AreEqual(all.Length, all.Distinct().Count()); foreach (string s in all) { Assert.That(s.Length, Is.InRange(12, 58), s); Assert.IsTrue(s.EndsWith(".") || s.EndsWith("!") || s.EndsWith("?"), s); }
            var said = new HashSet<string>(); for (int hour = 0; hour < Vista.HOURS; hour++) for (int seed = 0; seed < 200; seed++) foreach (long gone in new[] { 3600L, 5 * 86400L }) for (int built = 0; built < 2; built++) { string w = Greetings.Words(hour, gone, built, seed); said.Add(w); CollectionAssert.Contains(all, w); Assert.AreEqual(w, Greetings.Words(hour, gone, built, seed)); }
            CollectionAssert.AreEquivalent(all, said, "every word is said some day");
        }
    }
}
