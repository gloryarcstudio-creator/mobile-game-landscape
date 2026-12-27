using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U780: the heads of the meadow's flowers
    public class WildflowersTests
    {
        static void Sound(Sculpt m, string what)
        {
            Assert.Greater(m.Tri.Count, 0, what); Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count); foreach (int k in m.Tri) Assert.IsTrue(k >= 0 && k < m.Count, what);
            foreach (double x in m.Pos.Concat(m.Nor).Concat(m.Col)) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), what); for (int k = 0; k < m.Nor.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(m.Nor[k] * m.Nor[k] + m.Nor[k + 1] * m.Nor[k + 1] + m.Nor[k + 2] * m.Nor[k + 2]), .001, what);
        }

        [TestCase(Lawn.DAISY, 45)]
        [TestCase(Lawn.BUTTERCUP, 40)]
        [TestCase(Lawn.CLOVER, 50)]
        [TestCase(Lawn.BELL, 120)]
        [TestCase(Lawn.POPPY, 30)]
        [TestCase(Lawn.CORNFLOWER, 40)]
        public void AHeadIsAboutOneUnitWide(int kind, int most)
        {
            var m = Wildflowers.Head(kind); Sound(m, "kind " + kind); Assert.LessOrEqual(m.Tri.Count / 3, most); Assert.AreSame(m, Wildflowers.Head(kind), "made once");
            for (int k = 0; k < m.Pos.Count; k += 3) { double r = Math.Sqrt(m.Pos[k] * m.Pos[k] + m.Pos[k + 2] * m.Pos[k + 2]); Assert.Less(r, kind == Lawn.BELL ? 2 : 1.15); Assert.IsTrue(m.Pos[k + 1] > -.4 && m.Pos[k + 1] < 1.1); }
        }

        [Test]
        public void TheDaisyIsWhiteRoundAYellowHeart()
        {
            var m = Wildflowers.Head(Lawn.DAISY); for (int k = 0; k < m.Count; k++) { double r = Math.Sqrt(m.Pos[k * 3] * m.Pos[k * 3] + m.Pos[k * 3 + 2] * m.Pos[k * 3 + 2]); if (r > .5) Assert.Greater(m.Col[k * 3 + 2], .7); if (r < .1) Assert.Less(m.Col[k * 3 + 2], .2); }
        }

        [Test]
        public void ThePoppyIsRedAndTheCornflowerBlue()
        {
            foreach (var (kind, most, least) in new[] { (Lawn.POPPY, 0, 2), (Lawn.CORNFLOWER, 2, 0) })
            {
                var m = Wildflowers.Head(kind); int far = 0; for (int k = 0; k < m.Count; k++) { double r = Math.Sqrt(m.Pos[k * 3] * m.Pos[k * 3] + m.Pos[k * 3 + 2] * m.Pos[k * 3 + 2]); if (r < .8) continue; far++; Assert.Greater(m.Col[k * 3 + most], .7); Assert.Less(m.Col[k * 3 + least], .2); } Assert.Greater(far, 7);
            }
        }

        [Test]
        public void GrassHasNoHeadAndTheCloverThreeLeaves() { Assert.IsNull(Wildflowers.Head(Lawn.GRASS)); Sound(Wildflowers.Trefoil, "trefoil"); Assert.AreEqual(12, Wildflowers.Trefoil.Tri.Count / 3); }

        [Test]
        public void APatchFullOfFlowersFitsInOneMesh()
        {
            // the most a patch can hold (LawnTests: 18 plants a cell, at most 7 of them flowers), each flower twice with its stalk and the clover's leaves
            int head = new[] { Lawn.DAISY, Lawn.BUTTERCUP, Lawn.CLOVER, Lawn.BELL }.Max(k => Wildflowers.Head(k).Count); Assert.Less(Lawn.SIDE * Lawn.SIDE * (7 * (2 * (head + 3) + 6 + 2 * Wildflowers.Trefoil.Count) + 11 * 15), 65000);
            // step U983: a patch in the middle of a field, with a daisy here and there
            int full = new[] { Lawn.DAISY, Lawn.POPPY, Lawn.CORNFLOWER }.Max(k => Wildflowers.Head(k).Count); Assert.Less(Lawn.SIDE * Lawn.SIDE * (Lawn.MANY * (2 * (full + 3) + 6) + 13 * 15), 65000);
        }
    }
}
