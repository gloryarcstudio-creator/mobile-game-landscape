// Step U672: the island U455 has no lagoon in its atoll, so the reef lies in the cove by the Smoking Hill (CoralReef.Bay). The game's own
// place, not the prototype's: the cells, the corals under water, and room for the animals that look for the most space.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ReefCoveTests
    {
        LandShape land; Lands lands; long seed;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); lands.Open[8] = true; seed = 672;
        }

        double Lehmer() { seed = seed * 16807 % 2147483647; return (seed - 1) / 2147483646.0; }

        CoralReef Reef(bool cove)
        {
            var kr = new CoralReef(land, lands) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            if (cove) kr.Bay = c => CoralReef.Cove(land, c);
            kr.Update(.05, 90);
            return kr;
        }

        [Test]
        public void TheAtollOfThisIslandHasNoLagoon()
        {
            Assert.Less(Reef(false).Cells.Count, 5);
        }

        [Test]
        public void TheReefLiesInTheCove()
        {
            var kr = Reef(true);
            Assert.AreEqual(89, kr.Cells.Count); Assert.IsTrue(kr.CoralsShown); Assert.AreEqual(2, kr.S.Count);
            var left = new HashSet<int>(kr.Cells); var next = new Queue<int>(); next.Enqueue(kr.Cells[0]); left.Remove(kr.Cells[0]);
            while (next.Count > 0) { int c = next.Dequeue(); foreach (int o in new[] { c - 1, c + 1, c - land.W, c + land.W }) if (left.Remove(o)) next.Enqueue(o); }
            Assert.AreEqual(0, left.Count, "one piece of water");
            for (int kd = 0; kd < 3; kd++) Assert.Greater(kr.NCoral[kd], 10, "corals of kind " + kd);
            foreach (int c in kr.Cells) Assert.Less(land.SampleY(c % land.W + .5, c / land.W + .5), LandShape.WATER, "under water: " + c % land.W + "," + c / land.W);
        }

        [Test]
        public void TheReefsAnimalsFindAPlace()
        {
            var kr = Reef(true);
            var ak = new ReefShark(land, kr) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            var pf = new Parrotfish(land, kr, ak) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            var cp = new Cassiopea(land, kr, ak, pf, null, null, null, null, null, null, null, null, null, null, null, null) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            var lg = new SpinyLobsters(land, kr, ak, pf, cp, null, null, null, null, null, null, null, null, null, null, null, null, null) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            var er = new EagleRay(land, kr, ak, pf, cp, lg) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            var cu = new SeaCucumber(land, kr, ak, pf, cp, lg, er) { Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            var sh = new SeaHare(land, kr, ak, pf, cp, lg, er, cu) { Narrow = true, Rand = Lehmer, CamX = () => 43, CamZ = () => 123, CamDist = () => 13, ChronOnce = k => true };
            for (int q = 0; q < 200; q++)
            {
                double t = 90.05 + q * .05;
                kr.Update(.05, t); ak.Update(.05, t); pf.Update(.05, t); cp.Update(.05, t); lg.Update(.05, t); er.Update(.05, t); cu.Update(.05, t); sh.Update(.05, t);
            }
            Assert.IsTrue(pf.C.Any(c => LandShape.WATER - c.Y > .3), "corals"); Assert.IsTrue(cp.Init, "jellyfish"); Assert.IsTrue(lg.Init, "lobsters");
            Assert.IsTrue(er.Init, "eagle ray"); Assert.IsTrue(cu.Init, "sea cucumber"); Assert.IsTrue(sh.Init, "sea hare");
        }
    }
}
