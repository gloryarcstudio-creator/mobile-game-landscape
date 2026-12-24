// Step U761: the lapping wave of the sandpipers and the sanderlings (Core/Laps).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LapsTests
    {
        static double Ground(double x, double z) => Math.Max(.3, .5 - z);

        [Test]
        public void TheStripFollowsTheEdgeAndLiesOnTheGround()
        {
            var at = new List<double[]>(); for (int k = 0; k < 9; k++) at.Add(new[] { k * .1, .1 + .03 * Math.Sin(k) }); var pos = new List<double>(); var way = new List<double>(); var tri = new List<int>();
            Assert.IsTrue(Laps.Strip(at, 9, k => .2, 0, 2, Ground, pos, way, tri)); int rows = Laps.BACK.Length, all = 8 * Laps.FINE + 1; Assert.AreEqual(all * rows * 3, pos.Count); Assert.AreEqual(all * rows * 4, way.Count); Assert.AreEqual((all - 1) * (rows - 1) * 6, tri.Count);
            for (int k = 0; k < all * rows; k++) { double over = pos[k * 3 + 1] - Ground(pos[k * 3], pos[k * 3 + 2]); Assert.That(over, Is.InRange(.001, .02), "over the ground"); Assert.That(way[k * 4 + 2], Is.InRange(0, 1)); Assert.AreEqual(.2, way[k * 4 + 3], 1e-9); }
            for (int k = 0; k < 9; k++) { int a = k * Laps.FINE * rows; Assert.AreEqual(at[k][0], pos[a * 3], 1e-9); Assert.That(at[k][1] - pos[a * 3 + 2], Is.InRange(.001, .03), "the front lies just before the edge"); Assert.Greater(pos[(a + rows - 1) * 3 + 2], at[k][1] + .15, "the film runs back"); }
            for (int k = 1; k < all; k++) Assert.Greater(way[k * rows * 4], way[(k - 1) * rows * 4]); Assert.AreEqual(0, way[2]); Assert.AreEqual(1, way[all / 2 * rows * 4 + 2]); Assert.AreEqual(0, way[(all - 1) * rows * 4 + 2]);
            for (int t = 0; t < tri.Count; t += 3) { int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; Assert.Greater((pos[b + 2] - pos[a + 2]) * (pos[c] - pos[a]) - (pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]), 0, "seen from above"); }
        }

        [Test]
        public void TooShortAnEdgeHasNoWave()
        {
            var pos = new List<double>(); var way = new List<double>(); var tri = new List<int>(); var one = new List<double[]> { new[] { 0.0, 0 }, new[] { .1, 0.0 } };
            Assert.IsFalse(Laps.Strip(one, 1, k => .2, 0, 1, Ground, pos, way, tri)); Assert.IsFalse(Laps.Strip(one, 2, k => .2, 0, 0, Ground, pos, way, tri)); Assert.IsTrue(Laps.Strip(one, 2, k => 0, 0, 1, Ground, pos, way, tri)); foreach (double v in pos) Assert.IsFalse(double.IsNaN(v)); foreach (double v in way) Assert.That(v, Is.InRange(0, 1));
        }
    }
}
