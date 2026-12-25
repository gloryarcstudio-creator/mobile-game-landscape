// Goods for coins (step U859): what is sold when, for how much, and that what is missing for a building can be bought at once.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PurchaseTests
    {
        Construction town; Stock st;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works); town.Campaign.Stage = 2;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; st = town.Stock; st.Wood = st.Stone = st.Planks = st.Food = 0; st.Coins = 1000;
        }
        Building Add(string kind, bool done = true) { var b = new Building { T = kind, I = 10, J = 10, Done = done, Prog = done ? 1 : .5, Lvl = 1 }; town.List.Add(b); return b; }

        // the first buildings teach where stone and boards come from
        [Test]
        public void AGoodIsSoldOnceTheSettlementMakesIt()
        {
            foreach (var (res, kind) in new[] { ("stone", "quarry"), ("planks", "sawmill"), ("food", "farm") })
            {
                town.List.RemoveAll(b => Supplies.From(b.T) == res); Assert.IsFalse(Purchase.Sold(town, res), res); Assert.AreNotEqual("", Purchase.Why(town, res, 5), res); Assert.IsFalse(Purchase.Buy(town, res, 5), res); Assert.AreEqual(1000, st.Coins);
                var site = Add(kind, false); Assert.IsFalse(Purchase.Sold(town, res), res + ": a site brings nothing yet"); site.Done = true; Assert.IsTrue(Purchase.Sold(town, res), res); Assert.AreEqual("", Purchase.Why(town, res, 5), res);
            }
            Assert.IsTrue(Purchase.Sold(town, "wood"), "as always"); town.Campaign.Stage = 0; Assert.IsTrue(Purchase.Sold(town, "wood"));
        }

        [Test]
        public void ALotCostsWhatItSaysAndMustFindRoom()
        {
            Add("quarry"); Add("sawmill"); Add("farm");
            foreach (var (res, n) in Purchase.LOTS)
            {
                int coins = st.Coins, price = Purchase.Price(res, n); Assert.Greater(price, 0); Assert.IsTrue(Purchase.Buy(town, res, n), res); Assert.AreEqual(n, st.Get(res), res); Assert.AreEqual(coins - price, st.Coins, res);
                st.Coins = price - 1; Assert.AreEqual("Не хватает монет", Purchase.Why(town, res, n)); Assert.IsFalse(Purchase.Buy(town, res, n), res); st.Coins = coins;
                st.Add(res, town.StoreCap() - st.Get(res) - n + 1); Assert.AreEqual("На складе нет места", Purchase.Why(town, res, n)); Assert.IsFalse(Purchase.Buy(town, res, n), res); Assert.AreEqual(coins, st.Coins);
            }
            Assert.AreEqual(5, Purchase.Price("wood", 5), "as the button of the sheet had it"); Assert.AreEqual(0, Purchase.Price("wood", 0));
        }

        [Test]
        public void WhatIsMissingIsBoughtAtOnce()
        {
            Assert.AreEqual(0, Purchase.Missing(town, 0, 0, 0)); Assert.AreEqual(7, Purchase.Missing(town, 7, 0, 0)); town.List.RemoveAll(b => b.T == "quarry" || b.T == "sawmill"); Assert.AreEqual(-1, Purchase.Missing(town, 7, 0, 2), "no quarry"); Assert.AreEqual("", Purchase.BuyMissing(town, 7, 0, 2)); Assert.AreEqual(0, st.Wood);
            Add("quarry"); Add("sawmill"); st.Wood = 3; Assert.AreEqual(4 + 3 * 3 + 2 * 2, Purchase.Missing(town, 7, 3, 2)); Assert.AreEqual(-1, Purchase.Missing(town, town.StoreCap() + 1, 0, 0), "it finds no room");
            st.Coins = 16; Assert.AreEqual("", Purchase.BuyMissing(town, 7, 3, 2), "too few coins"); Assert.AreEqual(3, st.Wood); st.Coins = 20; int version = town.Version;
            Assert.AreEqual("Куплено за 17 монет: дерево +4, доски +3, камень +2", Purchase.BuyMissing(town, 7, 3, 2)); Assert.AreEqual(3, st.Coins); Assert.AreEqual("", town.Lack(7, 3, 2)); Assert.AreEqual(0, Purchase.Missing(town, 7, 3, 2)); Assert.AreNotEqual(version, town.Version);
            st.Wood = 6; Assert.AreEqual("Куплено за 1 монету: дерево +1", Purchase.BuyMissing(town, 7, 3, 2)); st.Wood = 5; Assert.AreEqual("Куплено за 2 монеты: дерево +2", Purchase.BuyMissing(town, 7, 3, 2));
        }

        // the card of a building: «Докупить» stands beside the upgrade or the repair only while something is missing
        [Test]
        public void TheCardOffersWhatIsMissing()
        {
            Add("sawmill"); var b = Add("quarry"); var up = Construction.UpCost(b); BuildingCard.Act? Offer(Building q) { var c = BuildingCard.Of(q, town); if (!c.Acts.Any(a => a.What == BuildingCard.Do.Buy)) return null; Assert.IsNotNull(c.Cost); return c.Acts.Single(a => a.What == BuildingCard.Do.Buy); }
            int coins = Purchase.Missing(town, up[0], up[1], up[2]); Assert.Greater(coins, 0); var act = Offer(b); Assert.IsNotNull(act); Assert.IsTrue(act.Value.Can); Assert.AreEqual("Докупить", act.Value.Word); Assert.AreEqual(coins.ToString(), act.Value.Price.Single().Text); Assert.AreEqual("coin", act.Value.Price.Single().Glyph);
            st.Coins = coins - 1; act = Offer(b); Assert.IsFalse(act.Value.Can); Assert.IsTrue(act.Value.Price.Single().Lack); st.Coins = coins; Assert.AreNotEqual("", Purchase.BuyMissing(town, up[0], up[1], up[2])); Assert.IsNull(Offer(b), "nothing is missing any more"); Assert.IsTrue(town.Upgrade(b));
        }

        // step U860: an old place of the archipelago too
        [Test]
        public void AnOldPlaceOffersWhatIsMissing()
        {
            Add("sawmill"); Add("quarry"); Add("store"); var all = town.Campaign.Places = new Mysteries(town); all.Settle(); int k = System.Array.FindIndex(Mysteries.LIST, q => q.Land == 0); Assert.GreaterOrEqual(k, 0); Assert.GreaterOrEqual(all.Cell[k], 0); all.Stage[k] = Mysteries.KNOWN; var p = Mysteries.LIST[k];
            PlaceCard Card() => PlaceCard.Of(all.Cell[k], town.Land, town.Folk, null, town); int coins = Purchase.Missing(town, p.Wood, p.Planks, p.Stone); Assert.Greater(coins, 0); var buy = Card().Acts.Single(a => a.What == PlaceCard.Do.Buy); Assert.AreEqual("Докупить за " + Purchase.Coins(coins), buy.Text);
            st.Coins = coins - 1; Assert.IsFalse(Card().Acts.Any(a => a.What == PlaceCard.Do.Buy)); st.Coins = coins; Assert.AreNotEqual("", Purchase.BuyMissing(town, p.Wood, p.Planks, p.Stone)); Assert.IsFalse(Card().Acts.Any(a => a.What == PlaceCard.Do.Buy)); Assert.AreEqual("", all.Lack(k));
        }

        // outside the campaign nothing is sold: the frozen world and its cards stay as they are
        [Test]
        public void OnlyInTheCampaign()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var old = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land)));
            Assert.IsFalse(old.Campaign.Active); old.Stock.Wood = 0; old.Stock.Coins = 100; Assert.IsFalse(Purchase.Sold(old, "wood")); Assert.AreEqual(-1, Purchase.Missing(old, 5, 0, 0)); Assert.AreEqual("", Purchase.BuyMissing(old, 5, 0, 0));
        }
    }
}
