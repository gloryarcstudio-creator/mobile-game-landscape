// Checks the market (step U38) against the running prototype: B.market, its lock (a store and a sawmill), suggestSpot's
// place for it in a new game, the trades of openTrade (TRADES, and TRADES2 once a market of level 2 is finished), what a
// trade takes and gives (addR, no cap), the panel line, the upgrade (8 planks, 6 stone, «Рынок расширен» when it is done)
// and GEO.market / GEO.market2.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MarketTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; List<string> said;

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
            said = new List<string>();
            sites.Toast += (m, bad) => said.Add(m);
        }

        [Test]
        public void ItNeedsAStoreAndASawmill()
        {
            var d = Construction.Kinds["market"];
            Assert.AreEqual("Рынок", d.Name);
            CollectionAssert.AreEqual(new[] { 0, 4, 2, 0 }, new[] { d.Wood, d.Planks, d.Stone, d.Max });
            Assert.AreEqual(6, d.Time);
            Assert.AreEqual("Обмен излишков на то, чего не хватает.", d.Desc);
            CollectionAssert.Contains(Construction.Menu, "market");
            Assert.IsTrue(sites.SuggestSpot("market", out int i, out int j));
            Assert.AreEqual(new[] { 15, 13 }, new[] { i, j }, "suggestSpot('market') in a new game");
            Assert.AreEqual("Нужны склад и лесопилка", sites.LockReason("market"));
            sites.List.Add(new Building { T = "store", I = 8, J = 20, Done = true, Prog = 1 });
            Assert.AreEqual("Нужны склад и лесопилка", sites.LockReason("market"));
            sites.List.Add(new Building { T = "sawmill", I = 10, J = 20, Prog = .5 });
            Assert.AreEqual("Нужны склад и лесопилка", sites.LockReason("market"), "a sawmill still being built");
            sites.List.Last().Done = true;
            Assert.AreEqual("", sites.LockReason("market"));
        }

        [Test]
        public void TheTrades()
        {
            var offers = Market.Offers(sites.List);
            CollectionAssert.AreEqual(new[] { "6 дерева → 3 камня", "6 камня → 3 дерева", "6 еды → 2 доски", "3 доски → 5 еды" }, offers.Select(t => t.Text).ToArray());
            var st = works.Stock;
            st.Wood = 7; st.Stone = 0; st.Food = 6; st.Planks = 0;
            Assert.IsTrue(Market.CanDo(st, offers[0]));
            Assert.IsTrue(Market.Do(st, offers[0]));
            CollectionAssert.AreEqual(new[] { 1, 3, 6, 0 }, new[] { st.Wood, st.Stone, st.Food, st.Planks });
            Assert.IsFalse(Market.CanDo(st, offers[0]), "1 wood is not 6");
            Assert.IsFalse(Market.Do(st, offers[0]));
            CollectionAssert.AreEqual(new[] { 1, 3, 6, 0 }, new[] { st.Wood, st.Stone, st.Food, st.Planks }, "nothing changes");
            Assert.IsTrue(Market.Do(st, offers[2]));
            CollectionAssert.AreEqual(new[] { 1, 3, 0, 2 }, new[] { st.Wood, st.Stone, st.Food, st.Planks });
            st.Wood = 40; st.Stone = 39;
            Assert.IsTrue(Market.Do(st, offers[0]));
            Assert.AreEqual(42, st.Stone, "the store's cap does not stop a trade");
        }

        [Test]
        public void TheUpgradeBringsThreeNewTrades()
        {
            var b = new Building { T = "market", I = 15, J = 13 };
            sites.List.Add(b); sites.IndexBuildings();
            sites.Finish(b);
            CollectionAssert.IsEmpty(said, "a new market says nothing");
            Assert.AreEqual("Торговец меняет излишки", sites.Info(b));
            Assert.AreEqual(0, Construction.MaxW(b));
            CollectionAssert.AreEqual(new[] { 0, 8, 6 }, Construction.UpCost(b));
            Assert.AreEqual("bld_market", Construction.MeshName("market", 15, 13, 1));

            var st = works.Stock;
            st.Planks = 8; st.Stone = 6;
            Assert.IsTrue(sites.Upgrade(b));
            Assert.AreEqual("Перестройка начата", said.Last());
            CollectionAssert.AreEqual(new[] { 0, 0 }, new[] { st.Planks, st.Stone });
            Assert.AreEqual(4, Market.Offers(sites.List).Count, "not while it is being rebuilt");
            sites.Finish(b);
            Assert.AreEqual("Рынок расширен: у торговца новые обмены", said.Last());
            var offers = Market.Offers(sites.List);
            CollectionAssert.AreEqual(new[] { "6 дерева → 3 камня", "6 камня → 3 дерева", "6 еды → 2 доски", "3 доски → 5 еды", "4 доски → 7 камня", "8 еды → 5 дерева", "8 камня → 3 доски" },
                                      offers.Select(t => t.Text).ToArray());
            st.Planks = 4;
            Assert.IsTrue(Market.Do(st, offers[4]));
            CollectionAssert.AreEqual(new[] { 0, 7 }, new[] { st.Planks, st.Stone });
            Assert.IsNull(Construction.UpCost(b));
            Assert.AreEqual(0, Construction.MaxW(b), "no worker comes with it");
            Assert.AreEqual("bld_market2", Construction.MeshName("market", 15, 13, 2));
            var set = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text);
            Assert.AreEqual(720, set.meshes.First(m => m.name == "bld_market").n);
            Assert.AreEqual(972, set.meshes.First(m => m.name == "bld_market2").n);
        }
    }
}
