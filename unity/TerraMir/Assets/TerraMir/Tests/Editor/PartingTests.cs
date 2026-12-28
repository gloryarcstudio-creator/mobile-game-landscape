// The tall plants give way to whoever is among them (step U1012), rise again behind them, and the shader works with the same numbers.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PartingTests
    {
        const int JUNGLE = 30, SAND = 60, MEADOW = 90;
        static LandShape Land()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455;
            for (int c = 0; c < land.N; c++) land.Climate[c] = (byte)(c / land.W < SAND ? Dweller.JUNGLE : c / land.W < MEADOW ? Dweller.SAND : 0); return land;
        }
        static int Frames(LandShape land, Parting p, int n, System.Action stand, double z = JUNGLE)
        {
            int told = 0; for (int k = 0; k < n; k++) { stand?.Invoke(); land.Around.Next(); told = p.Step(20, z, 26, .05, (q, b) => { }); } return told;
        }

        [Test]
        public void PlantsGiveWayAlongAWholeBodyAndRiseBehindIt()
        {
            var land = Land(); var p = new Parting(land); System.Action rhino = () => land.Around.Tell(null, 20, 1, JUNGLE, .6, .8, .5, .4); Assert.AreEqual(0, p.At(20, JUNGLE)); Assert.AreEqual(1, Frames(land, p, 12, rhino));
            foreach (double s in new[] { -.5, 0, .5 }) Assert.AreEqual(1, p.At(20 + s * .6, JUNGLE + s * .8), 1e-9, "at " + s); Assert.AreEqual(1, p.At(20 + .19 * .8, JUNGLE - .19 * .6), 1e-9, "its side"); Assert.That(p.At(20 + .38 * .8, JUNGLE - .38 * .6), Is.InRange(.3, .7), "beside it");
            Assert.AreEqual(0, p.At(20 + .57 * .8, JUNGLE - .57 * .6), 1e-9, "a step away"); Frames(land, p, 16, null); Assert.That(p.At(20, JUNGLE), Is.InRange(.2, .8), "they rise"); Frames(land, p, 40, null); Assert.AreEqual(0, p.Count); Assert.AreEqual(0, p.At(20, JUNGLE));
        }

        [Test]
        public void WhoeverWalksIsOneAllTheWay()
        {
            var land = Land(); var p = new Parting(land); for (int k = 0; k < 100; k++) { double x = 18 + k * .04; Assert.AreEqual(1, Frames(land, p, 1, () => land.Around.Tell(null, x, 1, JUNGLE, 1, 0, .2, .2)), "at " + x); if (k > 10) Assert.AreEqual(1, p.At(x, JUNGLE), 1e-9); }
        }

        [Test]
        public void OnlyInTheWarmLandsAndNotForALizard()
        {
            var land = Land(); var p = new Parting(land); Assert.AreEqual(1, Frames(land, p, 3, () => land.Around.Tell(null, 20, 1, SAND + 5, 1, 0, .2, .2), SAND)); Assert.AreEqual(0, Frames(land, new Parting(land), 3, () => land.Around.Tell(null, 20, 1, MEADOW + 5, 1, 0, .2, .2), MEADOW), "a meadow");
            Assert.AreEqual(0, Frames(land, new Parting(land), 3, () => land.Around.Tell(null, 20, 1, JUNGLE, 1, 0, .05, .04)), "a lizard"); Assert.AreEqual(0, Frames(land, new Parting(land), 3, () => land.Around.Tell(null, 50, 1, JUNGLE, 1, 0, .2, .2)), "far away"); land.ArtRevision = 0; Assert.AreEqual(0, Frames(land, new Parting(land), 3, () => land.Around.Tell(null, 20, 1, JUNGLE, 1, 0, .2, .2)), "an old map");
        }

        [Test]
        public void ACrowdIsNoMoreThanTheShaderCanTake()
        {
            var land = Land(); var p = new Parting(land); var seen = new List<double>(); for (int f = 0; f < 3; f++) { for (int k = 0; k < 30; k++) land.Around.Tell(null, 20 + k * .5, 1, JUNGLE, 1, 0, .1, .1); land.Around.Next(); seen.Clear(); Assert.AreEqual(Parting.MOST, p.Step(20, JUNGLE, 26, .05, (q, b) => { Assert.AreEqual(seen.Count, q); seen.Add(b.X); })); }
            foreach (double x in seen) Assert.Less(x, 20 + Parting.MOST * .5, "the nearest");
        }

        [Test]
        public void TheShaderUsesTheSameNumbers()
        {
            string s = File.ReadAllText(Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders/Lawn.shader")); string N(double v) => v.ToString("0.00", CultureInfo.InvariantCulture).TrimStart('0');
            StringAssert.Contains("_PartAt[" + Parting.MOST + "], _PartBy[" + Parting.MOST + "]", s); StringAssert.Contains("q < " + Parting.MOST, s); StringAssert.Contains("_PartBy[q].y + " + N(Parting.SOFT), s); StringAssert.Contains("1 - " + N(Parting.LOW) + " * low", s); StringAssert.Contains("aside * (" + N(Parting.AWAY), s); StringAssert.Contains(N(Parting.ASIDE) + " * big", s);
        }
    }
}
