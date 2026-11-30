// Checks the quarry (step U34) against the running prototype: B.quarry, its lock (a woodcutters' lodge first), the
// rule that it stands within 4 cells of a rock, suggestSpot's place for it in a new game, the rock sides where the
// stonecutters stand (isRockSide), their job (WORK_T.mine 8 s, 2 stone a trip, the old quarry's +1 on delivery), the
// full store, and its upgrade (8 stone, a third worker, GEO.quarry2).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class QuarryTests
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
            works.Stock.Wood = 30; works.Stock.Stone = 0;
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Quarry()
        {
            var b = new Building { T = "quarry", I = 15, J = 12 };
            sites.List.Add(b); sites.IndexBuildings();
            sites.Finish(b);
            return b;
        }

        [Test]
        public void ItNeedsTheWoodcuttersAndARock()
        {
            var d = Construction.Kinds["quarry"];
            Assert.AreEqual("Каменоломня", d.Name);
            CollectionAssert.AreEqual(new[] { 5, 0, 0, 2 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(5, d.Time);
            Assert.AreEqual("Каменотёсы добывают камень из скалы. Ставится рядом со скалой.", d.Desc);
            CollectionAssert.Contains(Construction.Menu, "quarry");
            Assert.AreEqual("Нужен дом лесорубов", sites.LockReason("quarry"));
            sites.List.Add(new Building { T = "lumber", I = 8, J = 20, Done = true, Prog = 1 });
            Assert.AreEqual("", sites.LockReason("quarry"));

            Assert.AreEqual("", sites.PlaceCheck(14, 13, "house"), "a free flat place by the hall");
            Assert.AreEqual("Каменоломню ставят рядом со скалой", sites.PlaceCheck(14, 13, "quarry"));
            Assert.IsTrue(sites.SuggestSpot("quarry", out int i, out int j));
            Assert.AreEqual(new[] { 15, 12 }, new[] { i, j }, "suggestSpot('quarry') in a new game");
            Assert.AreEqual("", sites.PlaceCheck(15, 12, "quarry"));
        }

        [Test]
        public void TheRockSides()
        {
            Assert.AreEqual(155, land.Rock.Count(r => r != 0));
            Assert.AreEqual(349, Enumerable.Range(0, land.N).Count(folk.IsRockSide), "isRockSide in a new game");
        }

        [Test]
        public void TheStonecuttersBringTwoStone()
        {
            var b = Quarry();
            Assert.AreEqual(1, folk.WorkersOf(b));
            var f = folk.People.First(p => p.Role == b);
            Assert.IsTrue(Run(() => f.JobKind == "mine" && f.State == "work", 40), "to the rock");
            int c = f.JobC;
            Assert.IsTrue(folk.IsRockSide(c));
            Assert.LessOrEqual(System.Math.Max(System.Math.Abs(c % land.W - b.I), System.Math.Abs(c / land.W - b.J)), 7, "within 7 of the quarry");
            Assert.AreEqual(c, folk.CellOf(f), "the stonecutter stands on the rock side");
            Assert.IsFalse(Run(() => f.CarryR == "stone", 7.8), "8 s of work");
            Assert.IsTrue(Run(() => f.CarryR == "stone", .5));
            Assert.AreEqual(2, f.CarryN);
            Assert.IsTrue(Run(() => f.CarryR == null, 40), "to the store");
            Assert.AreEqual(2, works.Stock.Stone);
            Assert.IsTrue(Run(() => works.Stock.Stone >= 4, 60), "and again");
        }

        [Test]
        public void AFullStoreAndTheUpgrade()
        {
            var b = Quarry();
            works.Stock.Stone = 40;
            Assert.IsTrue(folk.FullOf("quarry"));
            StringAssert.Contains("склад полон", sites.Info(b));
            CollectionAssert.AreEqual(new[] { 0, 0, 8 }, Construction.UpCost(b));
            StringAssert.Contains("Улучшение, +1 работник: Камень 8", sites.Info(b));
            Assert.AreEqual(2, Construction.MaxW(b));
            Assert.AreEqual("bld_quarry", Construction.MeshName("quarry", 15, 12, 1));
            b.Lvl = 2;
            Assert.AreEqual(3, Construction.MaxW(b));
            Assert.AreEqual("bld_quarry2", Construction.MeshName("quarry", 15, 12, 2));
            Assert.IsNull(Construction.UpCost(b));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(360, set.meshes.First(m => m.name == "bld_quarry").n);
            Assert.AreEqual(612, set.meshes.First(m => m.name == "bld_quarry2").n);
        }
    }
}
