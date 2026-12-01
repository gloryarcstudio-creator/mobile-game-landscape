// Checks the bakery (step U39) by the prototype's B.bakery and PROC.bakery: it opens once the old mill is restored and
// stands once; its baker takes 2 food from the store while the store keeps at least 6, bakes it by the bakery for 4 s
// (WORK_T.bake) and brings 5 food, one more with the mill working (deposit); a full store stops the baking. No upgrade.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BakeryTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; double t; List<string> said;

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
            works.Stock.Food = 0;
            said = new List<string>();
            sites.Toast += (m, bad) => said.Add(m);
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        void MillWorks()
        {
            var mill = sites.List.First(b => b.T == "mill");
            Assert.IsTrue(mill.Ruin, "the mill is a ruin in a new game");
            mill.Ruin = false;
            Assert.IsTrue(sites.WorksAs("mill"));
        }

        Building Bakery()
        {
            var b = new Building { T = "bakery", I = 15, J = 13 };
            sites.List.Add(b); sites.IndexBuildings();
            sites.Finish(b);
            return b;
        }

        [Test]
        public void ItNeedsTheMillAndStandsOnce()
        {
            var d = Construction.Kinds["bakery"];
            Assert.AreEqual("Пекарня", d.Name);
            CollectionAssert.AreEqual(new[] { 4, 2, 3, 1 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(6, d.Time);
            Assert.IsTrue(d.One);
            Assert.AreEqual("Пекарь берёт 2 еды со склада и печёт из них 5. Работает, пока на складе не меньше 6 еды.", d.Desc);
            Assert.AreEqual("Дерево 4 · Доски 2 · Камень 3", Construction.CostText("bakery"));
            CollectionAssert.Contains(Construction.Menu, "bakery");
            Assert.AreEqual("Нужна восстановленная мельница", sites.LockReason("bakery"));
            Assert.IsTrue(sites.SuggestSpot("bakery", out int i, out int j));
            Assert.AreEqual(new[] { 15, 13 }, new[] { i, j }, "suggestSpot('bakery') in a new game");
            MillWorks();
            Assert.AreEqual("", sites.LockReason("bakery"));
            var b = Bakery();
            Assert.AreEqual("Готово: Пекарня. Работников: 1", said.Last());
            Assert.AreEqual("Уже построено", sites.LockReason("bakery"));
            Assert.IsNull(Construction.UpCost(b), "no upgrade");
            Assert.AreEqual(1, Construction.MaxW(b));
            Assert.AreEqual("bld_bakery", Construction.MeshName("bakery", 15, 13, 1));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(780, set.meshes.First(m => m.name == "bld_bakery").n);
        }

        [Test]
        public void TwoFoodBecomeFive()
        {
            MillWorks();
            works.Stock.Food = 6;
            var b = Bakery();
            var f = folk.People.First(x => x.Role == b);
            var got = new List<int>();
            folk.Gained += (p, r, n) => { if (p == f && r == "food") got.Add(n); };
            Assert.IsTrue(Run(() => f.Load, 30), "the baker takes the food");
            Assert.AreEqual(4, works.Stock.Food);
            Assert.IsTrue(Run(() => f.State == "work", 30), "and bakes it by the bakery");
            Assert.AreEqual("bake", f.JobKind);
            Assert.IsTrue(sites.InRing(folk.CellOf(f), b));
            Assert.IsFalse(Run(() => f.CarryR == "food", 3.8), "4 s of baking");
            Assert.IsTrue(Run(() => f.CarryR == "food", .5));
            Assert.IsFalse(f.Load);
            Assert.AreEqual(5, f.CarryN);
            Assert.IsTrue(Run(() => got.Count > 0, 30), "the bread goes to the store");
            Assert.AreEqual(6, got[0], "5 baked and 1 from the mill");
        }

        [Test]
        public void ItWaitsForSixFoodAndStopsWhenTheStoreIsFull()
        {
            MillWorks();
            var b = Bakery();
            works.Stock.Food = 5;
            Assert.IsFalse(Run(() => folk.People.Any(x => x.Load || x.JobKind == "take"), 20), "under 6 food nobody fetches it");
            works.Stock.Food = 40;
            Assert.IsTrue(folk.FullOf("bakery"));
            StringAssert.EndsWith(" · склад полон", sites.Info(b));
            Assert.IsFalse(Run(() => folk.People.Any(x => x.Load || x.JobKind == "take"), 20), "a full store: the baker rests");
            works.Stock.Food = 39;
            Assert.IsTrue(Run(() => folk.People.Any(x => x.Load), 30));
            Assert.AreEqual(37, works.Stock.Food);
        }
    }
}
