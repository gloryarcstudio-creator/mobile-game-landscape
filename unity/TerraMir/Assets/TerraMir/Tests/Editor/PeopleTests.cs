// Checks how the village grows (step U13) by the prototype's tickWorld: a new resident every 12 s while a house
// has room and the store has the food (popCap, folkPrice), the hall's panel line, and forests spreading slowly.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PeopleTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; List<string> said;
        double t;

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
            said = new List<string>(); folk.Toast += (m, bad) => said.Add(m);
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        [Test]
        public void ANewGameHasNoRoom()
        {
            Assert.AreEqual(5, sites.PopCap());
            Assert.AreEqual(3, sites.FolkPrice());
            Assert.AreEqual("Склад 40 · жителей 5 из 5 · уют 0 из 2 · житель стоит 3 еды", sites.Info(sites.Hall));
            Run(() => false, 30);
            Assert.AreEqual(5, folk.People.Count, "nobody comes without a house");
            Assert.AreEqual(6, works.Stock.Food);
        }

        [Test]
        public void AHouseBringsTwoResidents()
        {
            var h = sites.Place(15, 13, "house");
            Assert.AreEqual(5, sites.PopCap(), "a site gives no room yet");
            Assert.IsTrue(Run(() => h.Done, 60));
            Assert.AreEqual(7, sites.PopCap());
            Assert.IsTrue(Run(() => folk.People.Count == 6, 13), "one comes within 12 s");
            CollectionAssert.Contains(said, "Пришёл новый житель");   // the housewarming may say something too (U17)
            Assert.AreEqual(3, works.Stock.Food, "6 - 3");
            var f = folk.People[5];
            Assert.AreEqual(Folk.Cols[5], f.Col);
            folk.HallSpot(16, out double x, out double z);   // hallSpot(folk.length * 3 + 1)
            Assert.AreEqual(x, f.X, 3.0, "near the hall"); Assert.AreEqual(z, f.Z, 3.0);
            Assert.AreEqual("Склад 40 · жителей 6 из 7 · уют 0 из 2 · житель стоит 3 еды. Уют 4 даст +1 место в каждом доме", sites.Info(sites.Hall));
            Assert.IsTrue(Run(() => folk.People.Count == 7, 13), "the second one");
            Assert.AreEqual(0, works.Stock.Food);
            Run(() => false, 30);
            Assert.AreEqual(7, folk.People.Count, "the house is full");
        }

        [Test]
        public void NoFoodNoNewcomer()
        {
            var h = sites.Place(15, 13, "house");
            works.Stock.Food = 2;
            Assert.IsTrue(Run(() => h.Done, 60));
            Run(() => false, 30);
            Assert.AreEqual(5, folk.People.Count);
            Assert.AreEqual(2, works.Stock.Food);
        }

        [Test]
        public void ThePriceGoesUpEveryFourNewcomers()
        {
            for (int k = 0; k < 4; k++) folk.People.Add(new Folk.Person());
            Assert.AreEqual(4, sites.FolkPrice(), "3 + floor(4 / 4)");
        }

        [Test]
        public void ForestsSpreadFromTheirEdges()
        {
            var before = new HashSet<int>(Enumerable.Range(0, land.N).Where(c => land.Obj[c] == Flora.T_TREE));
            Run(() => false, 130);   // ten tries
            var grown = Enumerable.Range(0, land.N).Where(c => land.Obj[c] == Flora.T_TREE && !before.Contains(c)).ToList();
            Assert.Greater(grown.Count, 0, "at least one sapling in ten tries");
            foreach (int c in grown)
            {
                int i = c % land.W, j = c / land.W;
                Assert.IsTrue(new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => land.Inb(i + d.Item1, j + d.Item2) && land.Obj[land.Idx(i + d.Item1, j + d.Item2)] == Flora.T_TREE), "next to a tree");
                Assert.IsFalse(lands.Hidden(c));
                Assert.IsTrue(sites.List.All(b => System.Math.Max(System.Math.Abs(i - b.I - .5), System.Math.Abs(j - b.J - .5)) >= 3.6), "not by a building");
                Assert.Less(folk.GrowS[c], 1f + 1e-6f);
            }
        }
    }
}
