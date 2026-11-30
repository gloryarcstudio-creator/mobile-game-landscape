// Checks the sawmill (step U25) by the prototype's PROC.sawmill, assignWork, arrive('take'), finishGather(j.pr) and
// unassign: it opens with a woodcutters' lodge and 7 residents; its worker takes 2 wood from the store while the store
// keeps at least 12 wood and under 20 planks, saws them by the sawmill for 5 s and brings 2 planks; raw wood on the
// way goes back to the store when the worker is taken off; the upgrade costs 6 planks and 6 stone for a second worker.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SawmillTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            works.Stock.Wood = 40; works.Stock.Stone = 10; works.Stock.Food = 0;
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Finished(string kind)
        {
            Assert.IsTrue(sites.SuggestSpot(kind, out int i, out int j), kind);
            var b = sites.Place(i, j, kind);
            Assert.IsNotNull(b, kind);
            b.Prog = 1; sites.Finish(b);
            return b;
        }

        // a lodge with nobody in it (so no wood comes in), 7 residents, and a finished sawmill with its first worker
        Building Sawmill()
        {
            var l = Finished("lumber");
            while (folk.WorkersOf(l) > 0) Assert.IsTrue(folk.RemoveWorker(l));
            folk.Spawn(7);
            var s = Finished("sawmill");
            Assert.AreEqual(1, folk.WorkersOf(s));
            return s;
        }

        [Test]
        public void ItOpensWithALodgeAndSevenResidents()
        {
            Assert.AreEqual("Нужны дом лесорубов и 7 жителей", sites.LockReason("sawmill"));
            Finished("lumber");
            Assert.AreEqual("Нужны дом лесорубов и 7 жителей", sites.LockReason("sawmill"), "5 residents");
            folk.Spawn(7);
            Assert.AreEqual("", sites.LockReason("sawmill"));
            var d = Construction.Kinds["sawmill"];
            Assert.AreEqual(new[] { 6, 0, 2 }, new[] { d.Wood, d.Planks, d.Stone });
            Assert.AreEqual("Дерево 6 · Камень 2", Construction.CostText("sawmill"));
        }

        [Test]
        public void TwoWoodBecomeTwoPlanks()
        {
            var s = Sawmill();
            int wood = works.Stock.Wood;
            var f = folk.People.First(x => x.Role == s);
            Assert.IsTrue(Run(() => f.Load, 30), "the worker takes the wood");
            Assert.AreEqual(wood - 2, works.Stock.Wood);
            Assert.IsTrue(Run(() => f.State == "work", 30), "and saws it by the sawmill");
            Assert.AreEqual("saw", f.JobKind);
            Assert.IsTrue(sites.InRing(folk.CellOf(f), s));
            Assert.IsTrue(Run(() => f.CarryR == "planks", 6), "5 s of sawing");
            Assert.IsFalse(f.Load);
            Assert.AreEqual(2, f.CarryN);
            Assert.IsTrue(Run(() => works.Stock.Planks == 2, 30), "the planks go to the store");
        }

        [Test]
        public void ItWaitsForTwelveWoodAndStopsAtTwentyPlanks()
        {
            var s = Sawmill();
            works.Stock.Wood = 11;
            Assert.IsFalse(Run(() => folk.People.Any(x => x.Load || x.JobKind == "take"), 20), "under 12 wood nobody fetches it");
            StringAssert.Contains(" · ждёт 12 дерева", sites.Info(s));
            works.Stock.Wood = 30; works.Stock.Planks = 20;
            Assert.IsFalse(Run(() => folk.People.Any(x => x.Load || x.JobKind == "take"), 20), "20 planks are enough");
            StringAssert.Contains(" · досок достаточно", sites.Info(s));
            works.Stock.Planks = 19;
            Assert.IsTrue(Run(() => folk.People.Any(x => x.Load), 30));
        }

        [Test]
        public void RawWoodGoesBackWhenTheWorkerLeaves()
        {
            var s = Sawmill();
            var f = folk.People.First(x => x.Role == s);
            Assert.IsTrue(Run(() => f.Load, 30));
            int wood = works.Stock.Wood;
            Assert.IsTrue(folk.RemoveWorker(s));
            Assert.IsFalse(f.Load);
            Assert.IsNull(f.Role);
            Assert.AreEqual(wood + 2, works.Stock.Wood);
        }

        [Test]
        public void TheUpgradeGivesASecondWorker()
        {
            var s = Sawmill();
            CollectionAssert.AreEqual(new[] { 0, 6, 6 }, Construction.UpCost(s));
            StringAssert.EndsWith(". Улучшение, +1 работник: Доски 6 · Камень 6", sites.Info(s));
            works.Stock.Planks = 6;
            Assert.IsTrue(sites.Upgrade(s));
            s.Prog = 1; sites.Finish(s);
            Assert.AreEqual(2, Construction.MaxW(s));
            Assert.AreEqual("bld_sawmill2", Construction.MeshName("sawmill", s.I, s.J, s.Lvl));
        }
    }
}
