// Step U673: on the island U455 the lakes of the prototype are only a few cells large, so four animals live in other waters there
// (IslandWaters): the pink dolphins in the bay of the Far land, the jacanas and the black heron in the northern cove of the warm land;
// the jaguar wades a deeper shelf. In the game the hippo and the elephants leave the jacanas no room in the lake.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class IslandWatersTests
    {
        LandShape land; Lands lands; Construction sites; long seed;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); for (int k = 5; k <= 8; k++) lands.Open[k] = true;
            sites = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))); seed = 673;
        }

        double Lehmer() { seed = seed * 16807 % 2147483647; return (seed - 1) / 2147483646.0; }

        [Test]
        public void TheWatersLieUnderTheSea()
        {
            var cove = IslandWaters.WarmCove(land); var bay = IslandWaters.FarBay(land);
            Assert.AreEqual(57, cove.Count); Assert.AreEqual(40, bay.Cells.Count); Assert.IsTrue(bay.Set.Contains(land.Idx((int)bay.Cx, (int)bay.Cz)));
            foreach (int c in bay.Cells) Assert.Less(land.SampleY(c % land.W + .5, c / land.W + .5), LandShape.WATER - .5);
        }

        [Test]
        public void ThePinkDolphinsLiveInTheBay()
        {
            var cb = new Capybaras(land, lands, sites); var lt = new Lotuses(land, lands, sites);
            var bt = new RiverDolphins(land, lands, cb, lt) { Rand = Lehmer, CamX = () => 38, CamZ = () => 93, CamDist = () => 14, ChronOnce = k => true };
            Assert.IsFalse(bt.Site()); Assert.AreEqual("small", bt.Why);
            bt.Water = () => IslandWaters.FarBay(land); bt.AtX = 38; bt.AtZ = 93;
            Assert.IsTrue(bt.Site()); Assert.IsTrue(bt.Ok()); Assert.AreEqual(2, bt.A.Count);
            for (int q = 0; q < 2400; q++) { bt.Update(.05, q * .05); Assert.IsTrue(bt.In(bt.X, bt.Z), "in the bay, frame " + q); }
            Assert.Greater(bt.Ups, 10); Assert.IsTrue(bt.Said);
        }

        [Test]
        public void TheJacanasAndTheBlackHeronLiveInTheCove()
        {
            var hp = new Hippo(land, lands) { Rand = Lehmer, CamX = () => 33, CamZ = () => 107, CamDist = () => 14 };
            var el = new Elephants(land, lands) { Rand = Lehmer, CamX = () => 33, CamZ = () => 107, CamDist = () => 14 };
            var jc = new Jacanas(land, lands, el, hp, null) { Rand = Lehmer, CamX = () => 33, CamZ = () => 107, CamDist = () => 14, ChronOnce = k => true };
            jc.Shallows = IslandWaters.WarmCove;
            Assert.IsTrue(jc.Site()); Assert.IsTrue(jc.Ok()); Assert.GreaterOrEqual(jc.P.Count, 8);
            foreach (var p in jc.P) { double dp = LandShape.WATER - land.SampleY(p.X, p.Z); Assert.IsTrue(dp > .05 && dp < .6, "a lily pad over " + dp); }
            var cp = new BlackHeron(land, lands, hp, el, jc) { Shallows = IslandWaters.WarmCove, Rand = Lehmer, CamX = () => 36, CamZ = () => 109, CamDist = () => 14, ChronOnce = k => true };
            for (int q = 0; q < 2400; q++) cp.Update(.05, q * .05);
            Assert.IsTrue(cp.Init); Assert.IsTrue(cp.Wet(cp.X, cp.Z)); Assert.Greater(cp.Canopies, 2); Assert.Greater(TerraMath.JsHypot(cp.X - jc.X, cp.Z - jc.Z), 1.8);
        }

        [Test]
        public void TheJaguarWadesTheShelf()
        {
            var br = new Bustards(land, lands); var cb = new Capybaras(land, lands, sites);
            var jg = new Jaguar(land, lands, sites, br, cb) { Rand = Lehmer, CamX = () => 28, CamZ = () => 97, CamDist = () => 14, ChronOnce = k => true };
            Assert.IsFalse(jg.Site()); Assert.AreEqual("noshelf", jg.Why);
            jg.Deeper = .3;
            Assert.IsTrue(jg.Site()); Assert.GreaterOrEqual(jg.P.Length, 8);
            double low = 9;
            for (int q = 0; q < 6000; q++) { jg.Update(.05, q * .05); if (jg.Shown) low = System.Math.Min(low, jg.Y); }
            Assert.Greater(jg.Pounces, 0); Assert.Greater(low, LandShape.WATER - .16, "its back stays above the water");
        }
    }
}
