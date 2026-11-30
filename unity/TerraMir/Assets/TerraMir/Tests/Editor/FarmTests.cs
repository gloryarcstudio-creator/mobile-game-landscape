// Checks the farm (step U36) against the running prototype: B.farm, its lock (8 residents), suggestSpot's place for it
// in a new game, the farmers' job on the field around it (inRing, WORK_T.farm 5 s), 3 food a harvest, one more with a
// well near (wellNear) and one more once upgraded (6 planks, 3 stone, «+1 еда с урожая», no third worker).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FarmTests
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
            works.Stock.Wood = 30; works.Stock.Food = 0;
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        [Test]
        public void ItNeedsEightResidents()
        {
            var d = Construction.Kinds["farm"];
            Assert.AreEqual("Ферма", d.Name);
            CollectionAssert.AreEqual(new[] { 5, 0, 0, 2 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(5, d.Time);
            CollectionAssert.Contains(Construction.Menu, "farm");
            Assert.AreEqual("Нужно 8 жителей", sites.LockReason("farm"));
            folk.Spawn(8);
            Assert.AreEqual("", sites.LockReason("farm"));
            Assert.IsTrue(sites.SuggestSpot("farm", out int i, out int j));
            Assert.AreEqual(new[] { 15, 13 }, new[] { i, j }, "suggestSpot('farm') in a new game");
        }

        [Test]
        public void TheFarmersHarvest()
        {
            var b = new Building { T = "farm", I = 15, J = 13 };
            sites.List.Add(b); sites.IndexBuildings();
            sites.Finish(b);
            Assert.AreEqual(1, folk.WorkersOf(b));
            var f = folk.People.First(p => p.Role == b);
            Assert.IsTrue(Run(() => f.JobKind == "farm" && f.State == "work", 40), "to the field");
            Assert.IsTrue(sites.InRing(f.JobC, b), "the field around the farm");
            Assert.AreEqual(f.JobC, folk.CellOf(f), "the farmer stands on it");
            Assert.IsFalse(Run(() => f.CarryR == "food", 4.8), "5 s of work");
            Assert.IsTrue(Run(() => f.CarryR == "food", .5));
            Assert.AreEqual(3, f.CarryN);
            Assert.IsTrue(Run(() => f.CarryR == null, 40));

            // a well within 4 cells, then the upgrade
            Assert.IsFalse(folk.WellNear(b));
            land.Obj[land.Idx(b.I - 4, b.J + 5)] = 13;
            Assert.IsTrue(folk.WellNear(b));
            Assert.IsTrue(Run(() => f.CarryR == "food", 40));
            Assert.AreEqual(4, f.CarryN);
            Assert.IsTrue(Run(() => f.CarryR == null, 40));
            b.Lvl = 2;
            Assert.IsTrue(Run(() => f.CarryR == "food", 40));
            Assert.AreEqual(5, f.CarryN);
        }

        [Test]
        public void TheUpgradeGivesFood()
        {
            var b = new Building { T = "farm", I = 15, J = 13, Done = true, Prog = 1 };
            sites.List.Add(b); sites.IndexBuildings();
            CollectionAssert.AreEqual(new[] { 0, 6, 3 }, Construction.UpCost(b));
            StringAssert.Contains("Улучшение, +1 еда с урожая: Доски 6 · Камень 3", sites.Info(b));
            b.Lvl = 2;
            Assert.AreEqual(2, Construction.MaxW(b), "no third farmer");
            Assert.AreEqual("bld_farm2", Construction.MeshName("farm", 15, 13, 2));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(546, set.meshes.First(m => m.name == "bld_farm").n);
            Assert.AreEqual(894, set.meshes.First(m => m.name == "bld_farm2").n);
        }
    }
}
