// Checks the fishers' hut (step U35) against the running prototype: B.fisher, its lock (6 residents), the rule that
// water lies within 2 cells, suggestSpot's place for it in a new game, the shore cells where the fishers stand
// (isShore), their job (WORK_T.fish 4.8 s, 2 food a trip and 1 more once the pier works), and its upgrade.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FisherTests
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
        public void ItNeedsSixResidentsAndWater()
        {
            var d = Construction.Kinds["fisher"];
            Assert.AreEqual("Рыбацкая хижина", d.Name);
            CollectionAssert.AreEqual(new[] { 4, 0, 0, 2 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(4, d.Time);
            Assert.AreEqual("Рыбаки ловят рыбу у берега и приносят еду. Ставится у воды.", d.Desc);
            CollectionAssert.Contains(Construction.Menu, "fisher");
            Assert.AreEqual("Нужно 6 жителей", sites.LockReason("fisher"));
            folk.Spawn(6);
            Assert.AreEqual("", sites.LockReason("fisher"));

            Assert.AreEqual("", sites.PlaceCheck(15, 9, "house"));
            Assert.AreEqual("Рыбацкую хижину ставят у воды", sites.PlaceCheck(15, 9, "fisher"));
            Assert.IsTrue(sites.SuggestSpot("fisher", out int i, out int j));
            Assert.AreEqual(new[] { 12, 16 }, new[] { i, j }, "suggestSpot('fisher') in a new game");
            Assert.AreEqual(957, Enumerable.Range(0, land.N).Count(folk.IsShore), "isShore in a new game");
        }

        [Test]
        public void TheFishersBringFood()
        {
            var b = new Building { T = "fisher", I = 12, J = 16 };
            sites.List.Add(b); sites.IndexBuildings();
            sites.Finish(b);
            Assert.AreEqual(1, folk.WorkersOf(b));
            var f = folk.People.First(p => p.Role == b);
            Assert.IsTrue(Run(() => f.JobKind == "fish" && f.State == "work", 40), "to the shore");
            int c = f.JobC;
            Assert.IsTrue(folk.IsShore(c));
            Assert.LessOrEqual(System.Math.Max(System.Math.Abs(c % land.W - b.I), System.Math.Abs(c / land.W - b.J)), 7);
            Assert.AreEqual(c, folk.CellOf(f), "the fisher stands on the shore");
            Assert.IsFalse(Run(() => f.CarryR == "food", 4.6), "4.8 s of fishing");
            Assert.IsTrue(Run(() => f.CarryR == "food", .5));
            Assert.AreEqual(2, f.CarryN);
            Assert.IsTrue(Run(() => f.CarryR == null, 40), "to the store");

            // a working pier: one fish more
            sites.List.Add(new Building { T = "pier", I = 2, J = 2, Done = true, Prog = 1 });
            Assert.IsTrue(sites.WorksAs("pier"));
            Assert.IsTrue(Run(() => f.CarryR == "food", 40));
            Assert.AreEqual(3, f.CarryN);
        }

        [Test]
        public void TheUpgrade()
        {
            var b = new Building { T = "fisher", I = 12, J = 16, Done = true, Prog = 1 };
            CollectionAssert.AreEqual(new[] { 4, 5, 0 }, Construction.UpCost(b));
            b.Lvl = 2;
            Assert.AreEqual(3, Construction.MaxW(b));
            Assert.AreEqual("bld_fisher2", Construction.MeshName("fisher", 12, 16, 2));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(360, set.meshes.First(m => m.name == "bld_fisher").n);
            Assert.AreEqual(612, set.meshes.First(m => m.name == "bld_fisher2").n);
        }
    }
}
