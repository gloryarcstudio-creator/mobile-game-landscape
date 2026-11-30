// Checks taking a building down (step U27) by the prototype's demolishAsk and demolish: the hall and the old places
// stay; any other building gives back half of each part of its price (rounded down); its builders stop, its workers
// go free (raw stuff on the way back to the store), the cells under it are free again and the later buildings keep
// their cells; the pier's boat goes home, or stays at the cape once the boardwalk is mended.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DemolishTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t; string said;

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
            sites.Toast += (m, bad) => said = m;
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

        [Test]
        public void TheHallAndTheOldPlacesStay()
        {
            Assert.AreEqual("Дом управления разобрать нельзя", Construction.DemolishRefusal(sites.Hall));
            var mill = sites.List.First(b => b.T == "mill");
            Assert.AreEqual("Старые места разбирать нельзя", Construction.DemolishRefusal(mill));
            mill.Ruin = false;
            Assert.AreEqual("Старые места разбирать нельзя", Construction.DemolishRefusal(mill), "restored too");
            int n = sites.List.Count;
            Assert.IsFalse(sites.Demolish(sites.Hall));
            Assert.IsFalse(sites.Demolish(mill));
            Assert.AreEqual(n, sites.List.Count);
        }

        [Test]
        public void HalfThePriceComesBack()
        {
            var h = new Building { T = "house" };
            CollectionAssert.AreEqual(new[] { 2, 0, 0 }, Construction.DemolishBack(h));
            CollectionAssert.AreEqual(new[] { 1, 0, 0 }, Construction.DemolishBack(new Building { T = "lumber" }));
            CollectionAssert.AreEqual(new[] { 4, 0, 0 }, Construction.DemolishBack(new Building { T = "pier" }));
            CollectionAssert.AreEqual(new[] { 3, 0, 1 }, Construction.DemolishBack(new Building { T = "sawmill" }));
            Assert.AreEqual("", Construction.DemolishRefusal(h));

            var g = Finished("gather");
            int wood = works.Stock.Wood;
            var cells = sites.Cells(g.T, g.I, g.J);
            Assert.IsTrue(cells.All(c => land.Bld[c] != 0));
            Assert.IsTrue(sites.Demolish(g));
            Assert.AreEqual("Здание разобрано", said);
            Assert.AreEqual(wood + 1, works.Stock.Wood);
            Assert.IsFalse(sites.List.Contains(g));
            Assert.IsTrue(cells.All(c => land.Bld[c] == 0), "the place is free again");
            Assert.IsFalse(sites.Demolish(g), "once");
        }

        [Test]
        public void TheWorkersGoFreeAndTheLaterBuildingsKeepTheirCells()
        {
            var l = Finished("lumber");
            var g = Finished("gather");
            var worker = folk.People.First(f => f.Role == l);
            Assert.IsTrue(sites.Demolish(l));
            Assert.IsNull(worker.Role);
            Assert.AreEqual(0, folk.WorkersOf(l));
            int k = sites.List.IndexOf(g);
            Assert.IsTrue(sites.Cells(g.T, g.I, g.J).All(c => land.Bld[c] == k + 1), "bld holds the new number + 1");
            Assert.AreEqual(1, folk.WorkersOf(g));
        }

        [Test]
        public void TheBuildersOfASiteStop()
        {
            Assert.IsTrue(sites.SuggestSpot("house", out int i, out int j));
            var h = sites.Place(i, j, "house");
            Assert.IsTrue(Run(() => folk.People.Count(f => f.JobB == h) == 2, 10), "two builders take it");
            Assert.IsTrue(sites.Demolish(h));
            Assert.AreEqual(0, folk.People.Count(f => f.JobB == h || f.JobKind == "build"));
            Assert.AreEqual(0, h.Nb);
            Assert.AreEqual(40 - 4 + 2, works.Stock.Wood, "a site gives back half its price too");
            Run(() => false, 5);
            Assert.IsFalse(h.Done, "nobody builds it any more");
        }

        [Test]
        public void TheSawmillsWoodGoesBack()
        {
            var l = Finished("lumber");
            while (folk.WorkersOf(l) > 0) Assert.IsTrue(folk.RemoveWorker(l));
            folk.Spawn(7);
            var s = Finished("sawmill");
            var f = folk.People.First(x => x.Role == s);
            Assert.IsTrue(Run(() => f.Load, 30));
            int wood = works.Stock.Wood, stone = works.Stock.Stone;
            Assert.IsTrue(sites.Demolish(s));
            Assert.IsFalse(f.Load);
            Assert.AreEqual(wood + 2 + 3, works.Stock.Wood, "the load and half the price");
            Assert.AreEqual(stone + 1, works.Stock.Stone);
        }

        [Test]
        public void ThePiersBoatGoesHome()
        {
            var bay = new Bay(land, sites, works.Stock) { Folk = folk };
            folk.Bay = bay;
            var p = new Building { T = "pier", I = 20, J = 16, Done = true, Prog = 1 };
            sites.List.Add(p); sites.IndexBuildings();
            bay.Phase = "docked"; bay.Route.Add(land.Idx(22, 16)); bay.Cargo = 2;
            Assert.IsTrue(sites.Demolish(p));
            Assert.AreEqual("home", bay.Phase);
            Assert.AreEqual(0, bay.Cargo);
            Assert.AreEqual(0, bay.Route.Count);
            Assert.IsNull(bay.Port());

            var q = new Building { T = "pier", I = 20, J = 16, Done = true, Prog = 1 };
            sites.List.Add(q); sites.IndexBuildings();
            bay.StiltPlan = true; bay.Phase = "home";
            Assert.IsTrue(sites.Demolish(q));
            Assert.AreEqual("visit", bay.Phase, "the boardwalk is mended: the boat waits at the cape");
        }
    }
}
