// Checks the carpenter's and the weaver's (step U41) by the prototype's B.carpenter, B.weaver, PROC.carpenter and the
// weave job: the carpenter takes 2 planks while the store keeps 4, crafts 6 s and brings 1 furniture; the weaver, while
// a farm works, weaves 7 s by the workshop and brings 1 cloth; both stop at goodsCap (2 a finished house). Furniture and
// cloth add to comfort (up to 2 a house each), show in the panels and are saved as fu and cl.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GoodsTests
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
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Workshop(string kind)
        {
            var b = new Building { T = kind, I = 15, J = 13 };
            sites.List.Add(b); sites.IndexBuildings();
            sites.Finish(b);
            return b;
        }

        void AHouse() => sites.List.Add(new Building { T = "house", I = 8, J = 20, Done = true, Prog = 1, Style = "cottage" });

        [Test]
        public void TheWorkshopsAndTheirLocks()
        {
            var c = Construction.Kinds["carpenter"];
            Assert.AreEqual("Столярная", c.Name);
            CollectionAssert.AreEqual(new[] { 5, 3, 0, 1 }, new[] { c.Wood, c.Planks, c.Stone, c.Max });
            Assert.AreEqual(5, c.Time); Assert.IsTrue(c.One);
            Assert.AreEqual("Столяр делает мебель из 2 досок. Каждая мебель добавляет уют, до 2 на дом.", c.Desc);
            Assert.AreEqual("Дерево 5 · Доски 3", Construction.CostText("carpenter"));
            var v = Construction.Kinds["weaver"];
            Assert.AreEqual("Ткацкая мастерская", v.Name);
            CollectionAssert.AreEqual(new[] { 5, 2, 0, 1 }, new[] { v.Wood, v.Planks, v.Stone, v.Max });
            Assert.AreEqual(5, v.Time); Assert.IsTrue(v.One);
            Assert.AreEqual("Ткач делает ткань изо льна с фермы. Каждая ткань добавляет уют, до 2 на дом.", v.Desc);
            CollectionAssert.Contains(Construction.Menu, "carpenter");
            CollectionAssert.Contains(Construction.Menu, "weaver");
            foreach (var k in new[] { "carpenter", "weaver" })
            {
                Assert.IsTrue(sites.SuggestSpot(k, out int i, out int j), k);
                Assert.AreEqual(new[] { 15, 13 }, new[] { i, j }, "suggestSpot('" + k + "') in a new game");
            }

            Assert.AreEqual("Нужны лесопилка и жилой дом", sites.LockReason("carpenter"));
            sites.List.Add(new Building { T = "sawmill", I = 10, J = 20, Done = true, Prog = 1 });
            Assert.AreEqual("Нужны лесопилка и жилой дом", sites.LockReason("carpenter"));
            AHouse();
            Assert.AreEqual("", sites.LockReason("carpenter"));
            Assert.AreEqual("Нужна ферма: лён растёт на её поле", sites.LockReason("weaver"));
            sites.List.Add(new Building { T = "farm", I = 12, J = 20, Done = true, Prog = 1 });
            Assert.AreEqual("", sites.LockReason("weaver"));

            var b = Workshop("carpenter");
            Assert.AreEqual("Уже построено", sites.LockReason("carpenter"));
            Assert.IsNull(Construction.UpCost(b), "no upgrade");
            Assert.AreEqual("bld_carpenter", Construction.MeshName("carpenter", 15, 13, 1));
            Assert.AreEqual("bld_weaver", Construction.MeshName("weaver", 15, 13, 1));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(684, set.meshes.First(m => m.name == "bld_carpenter").n);
            Assert.AreEqual(696, set.meshes.First(m => m.name == "bld_weaver").n);
        }

        [Test]
        public void TheCarpenterMakesFurniture()
        {
            var st = works.Stock;
            st.Planks = 4;
            var b = Workshop("carpenter");
            var f = folk.People.First(x => x.Role == b);
            Assert.IsFalse(Run(() => f.Load || f.JobKind == "take", 10), "no house: nowhere to put furniture");
            AHouse();
            Assert.AreEqual(2, sites.GoodsCap());
            Assert.IsTrue(Run(() => f.Load, 30), "the carpenter takes the planks");
            Assert.AreEqual(2, st.Planks);
            Assert.IsTrue(Run(() => f.State == "work", 30), "and crafts by the workshop");
            Assert.AreEqual("craft", f.JobKind);
            Assert.IsFalse(Run(() => f.CarryR == "furn", 5.8), "6 s of work");
            Assert.IsTrue(Run(() => f.CarryR == "furn", .5));
            Assert.AreEqual(1, f.CarryN);
            Assert.IsTrue(Run(() => f.CarryR == null, 30), "to the store");
            Assert.AreEqual(1, st.Furn);
            StringAssert.Contains(" · мебель 1 из 2", sites.Info(b));
            Assert.AreEqual(1, sites.Comfort());

            st.Planks = 3;
            Assert.IsFalse(Run(() => f.Load || f.JobKind == "take", 20), "under 4 planks it waits");
            st.Planks = 10; st.Furn = 2;
            Assert.IsFalse(Run(() => f.Load || f.JobKind == "take", 20), "2 a house is enough");
            StringAssert.Contains(" · мебель 2 из 2", sites.Info(b));
            st.Furn = 1;
            Assert.IsTrue(Run(() => f.Load, 30));
        }

        [Test]
        public void TheWeaverNeedsAFarm()
        {
            AHouse();
            var b = Workshop("weaver");
            var f = folk.People.First(x => x.Role == b);
            Assert.IsFalse(Run(() => f.JobKind == "weave", 15), "no flax without a farm");
            sites.List.Add(new Building { T = "farm", I = 12, J = 20, Done = true, Prog = 1 });
            Assert.IsTrue(Run(() => f.JobKind == "weave" && f.State == "work", 40), "to the workshop");
            Assert.IsTrue(sites.InRing(f.JobC, b));
            Assert.AreEqual(f.JobC, folk.CellOf(f), "the weaver stands on the place");
            Assert.IsFalse(Run(() => f.CarryR == "cloth", 6.8), "7 s of weaving");
            Assert.IsTrue(Run(() => f.CarryR == "cloth", .5));
            Assert.AreEqual(1, f.CarryN);
            Assert.IsTrue(Run(() => f.CarryR == null, 30));
            Assert.AreEqual(1, works.Stock.Cloth);
            StringAssert.Contains(" · ткань 1 из 2", sites.Info(b));
            works.Stock.Cloth = 2;
            Assert.IsFalse(Run(() => f.JobKind == "weave", 20), "2 a house is enough");
        }

        [Test]
        public void GoodsAddComfortAndAreSaved()
        {
            var st = works.Stock;
            st.Furn = 5; st.Cloth = 1;
            Assert.AreEqual(0, sites.Comfort(), "no house, no comfort");
            AHouse();
            int price = sites.FolkPrice();
            Assert.AreEqual(3, sites.Comfort(), "furniture counts up to 2 a house");
            StringAssert.Contains("уют 3 из 2", sites.Info(sites.Hall));
            st.Furn = 0; st.Cloth = 0;
            Assert.AreEqual(price + 1, sites.FolkPrice(), "comfort 2 of 2 made a resident cheaper");
            st.Furn = 5; st.Cloth = 1;

            var s = SaveGame.Capture(land, lands, works, sites, folk);
            string json = JsonUtility.ToJson(s);
            StringAssert.Contains("\"fu\":5,\"cl\":1", json);
            st.Furn = 0; st.Cloth = 0;
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land, lands, works, sites, folk));
            Assert.AreEqual(5, st.Furn); Assert.AreEqual(1, st.Cloth);

            // a store full of furniture says nothing about it: it has no chip
            var said = new List<string>();
            folk.Toast += (m, bad) => said.Add(m);
            st.Furn = 100;
            var f = folk.People[0];
            f.CarryR = "furn"; f.CarryN = 1;
            Assert.IsTrue(Run(() => f.CarryR == null, 30));
            Assert.AreEqual(101, st.Furn);
            Assert.IsFalse(said.Any(m => m.StartsWith("Склад полон")), "no «Склад полон» for furniture");
        }
    }
}
