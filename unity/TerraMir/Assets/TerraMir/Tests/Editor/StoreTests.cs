// Checks the store (step U37) against the running prototype: B.store, its lock (a house first), suggestSpot's place
// for it in a new game, storeCap() (40 and 30 a store, 60 once upgraded, 30 while being upgraded), fullOf with it, the
// cells where residents hand in what they carry (nearStorage), and the panel lines of the store and the hall.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StoreTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk;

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
        }

        [Test]
        public void ItNeedsAHouse()
        {
            var d = Construction.Kinds["store"];
            Assert.AreEqual("Склад", d.Name);
            CollectionAssert.AreEqual(new[] { 5, 0, 3, 0 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(5, d.Time);
            Assert.AreEqual("Сюда тоже несут ресурсы, путь короче. Каждый склад вмещает ещё 30 каждого ресурса.", d.Desc);
            CollectionAssert.Contains(Construction.Menu, "store");
            Assert.IsTrue(sites.SuggestSpot("store", out int i, out int j));
            Assert.AreEqual(new[] { 15, 13 }, new[] { i, j }, "suggestSpot('store') in a new game");
            Assert.AreEqual("Нужен жилой дом", sites.LockReason("store"));
            sites.List.Add(new Building { T = "house", I = 8, J = 20, Done = true, Prog = 1, Style = "cottage" });
            Assert.AreEqual("", sites.LockReason("store"));
        }

        [Test]
        public void EachStoreHoldsThirtyMore()
        {
            Assert.AreEqual(40, sites.StoreCap());
            var s = new Building { T = "store", I = 15, J = 13 };
            sites.List.Add(s); sites.IndexBuildings();
            Assert.AreEqual(40, sites.StoreCap(), "a building site holds nothing");
            sites.Finish(s);
            Assert.AreEqual(70, sites.StoreCap());
            Assert.AreEqual(70, folk.StoreCap());
            s.Lvl = 2; s.Done = false;
            Assert.AreEqual(70, sites.StoreCap(), "while it is being upgraded it keeps its 30");
            s.Done = true;
            Assert.AreEqual(100, sites.StoreCap());

            works.Stock.Stone = 70;
            Assert.IsFalse(folk.FullOf("quarry"));
            works.Stock.Stone = 100;
            Assert.IsTrue(folk.FullOf("quarry"));
            Assert.IsFalse(folk.FullOf("store"), "a store gathers nothing");
        }

        [Test]
        public void TheResidentsHandInAtTheStore()
        {
            var s = new Building { T = "store", I = 15, J = 13 };
            sites.List.Add(s); sites.IndexBuildings();
            int ring = land.Idx(17, 13), off = land.Idx(18, 13);
            Assert.IsFalse(folk.NearStorage(ring), "not before it is finished");
            sites.Finish(s);
            Assert.IsTrue(folk.NearStorage(ring));
            Assert.IsTrue(folk.NearStorage(land.Idx(14, 15)));
            Assert.IsFalse(folk.NearStorage(off));
            Assert.IsFalse(folk.NearStorage(land.Idx(15, 13)), "not on the store itself");
            Assert.IsTrue(folk.NearStorage(land.Idx(sites.Hall.I - 1, sites.Hall.J)), "the hall still takes everything");
        }

        [Test]
        public void ThePanels()
        {
            var s = new Building { T = "store", I = 15, J = 13 };
            sites.List.Add(s); sites.IndexBuildings();
            sites.Finish(s);
            Assert.AreEqual("Все склады вместе вмещают 70 каждого ресурса. Улучшение, ещё +30 вместимости: Доски 6 · Камень 6", sites.Info(s));
            StringAssert.StartsWith("Склад 70 · жителей 5", sites.Info(sites.Hall));
            s.Lvl = 2;
            Assert.AreEqual("Все склады вместе вмещают 100 каждого ресурса", sites.Info(s));
            Assert.AreEqual("bld_store2", Construction.MeshName("store", 15, 13, 2));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(180, set.meshes.First(m => m.name == "bld_store").n);
            Assert.AreEqual(432, set.meshes.First(m => m.name == "bld_store2").n);
        }
    }
}
