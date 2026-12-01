// Checks the trade ship of step U91 against the running prototype with a pier at 12,17 (where suggestSpot puts it in
// the start world): boatDock, shipBerth and shipAnchor (golden routes), makeOffer with a fixed Math.random (golden), the
// ship waiting for the island, sailing in frame by frame to its berth and docking (golden positions), the price and what
// is short, buying (the rare decoration into the store, the ship out the way it came, then away for 150..210 s), the
// rare decoration placed from the store and taken back into it, and the offers a save may keep.
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TradeShipTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; TradeShip ship;
        readonly List<string> toasts = new List<string>();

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
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites);
            ship = new TradeShip(land, lands, sites, works.Stock, decor, folk);
            toasts.Clear();
            ship.Toast += (m, bad) => toasts.Add(m);
            decor.Toast += (m, bad) => toasts.Add(m);
        }

        void Pier() { sites.List.Add(new Building { T = "pier", I = 12, J = 17, Done = true, Prog = 1 }); sites.IndexBuildings(); }
        string Cells(List<int> p) => p == null ? "null" : string.Join(" ", p.Select(c => c % land.W + "," + c / land.W));
        static string F(double v) => v.ToString("F6", CultureInfo.InvariantCulture);
        static string Offer(TradeShip.Offer o) => o.K + ":" + string.Join("+", o.R.Select((r, q) => r + o.N[q]));
        void Seq(params double[] r) { int qi = 0; ship.Rand = () => r[qi++ % r.Length]; }

        [Test]
        public void TheRoutesAreThePrototypes()
        {
            Assert.AreEqual(-1, ship.Dock(), "no pier yet");
            Assert.IsNull(ship.Route());
            Pier();
            Assert.AreEqual("14,19", Cells(new List<int> { ship.Dock() }));
            Assert.AreEqual("23,1 23,2 23,3 23,4 23,5 23,6 23,7 23,8 23,9 23,10 23,11 23,12 23,13 23,14 23,15 23,16 23,17 23,18 23,19 22,19 21,19 20,19 19,19 18,19 17,19 16,19", Cells(ship.Berth(ship.Dock())));
            Assert.AreEqual("23,1 23,2 23,3 23,4 23,5 23,6 23,7 22,7 22,8 22,9 22,10 22,11 22,12 22,13 22,14 21,14 21,15 21,16 20,16 20,17 19,17 19,18 18,18 17,18 17,19 16,19 15,19 14,19", Cells(ship.Anchor()));
            Assert.AreEqual(Cells(ship.Berth(ship.Dock())), Cells(ship.Route()), "the berth first");
        }

        [Test]
        public void TheOffers()
        {
            Seq(.1, .5, .7, .3, .95, .05, .6, .42);
            var got = new List<string>();
            for (int q = 0; q < 3; q++) got.Add(Offer(ship.MakeOffer()));
            Assert.AreEqual("statue:food25+stone20 sundial:planks12+wood20 vane:stone20+food25", string.Join(" ", got));
            // one owned or standing anywhere is offered only when every one is
            decor.RareN["statue"] = 1;
            land.Obj[land.Idx(20, 20)] = (byte)decor.Kinds["sundial"].t;
            Seq(0, 0, 0);
            Assert.AreEqual("birdhouse", ship.MakeOffer().K);
            foreach (var k in TradeShip.RARE) decor.RareN[k] = 1;
            Seq(.99, 0, 0);
            Assert.AreEqual("vase", ship.MakeOffer().K);

            var o = new TradeShip.Offer { K = "statue", R = new[] { "food", "stone" }, N = new[] { 25, 20 } };
            Assert.AreEqual("еда 25 и камень 20", TradeShip.PriceText(o));
            Assert.IsTrue(TradeShip.OfferOk(o));
            Assert.IsFalse(TradeShip.OfferOk(new TradeShip.Offer { K = "bench", R = o.R, N = o.N }), "not a rare one");
            Assert.IsFalse(TradeShip.OfferOk(new TradeShip.Offer { K = "statue", R = new[] { "food" }, N = new[] { 41 } }), "too dear");
            Assert.IsFalse(TradeShip.OfferOk(new TradeShip.Offer { K = "statue", R = new string[0], N = new int[0] }), "nothing asked");
            Assert.IsFalse(TradeShip.OfferOk(new TradeShip.Offer { K = "", R = null, N = null }), "what an empty save holds");
        }

        [Test]
        public void SailingInAndDocking()
        {
            Pier();
            ship.Update(100);
            Assert.AreEqual("away", ship.St); Assert.AreEqual(90, ship.T, 1e-9, "it waits for the island");
            lands.Found = true;
            Seq(.1, .5, .7);
            ship.T = 1;
            // updateShip(.5) in the prototype: the step, state, x, z, rot, pi every ten steps and when the state changes
            var log = new List<string>();
            for (int s = 0; s < 400; s++)
            {
                string was = ship.St;
                ship.Update(.5);
                if (s % 10 == 0 || ship.St != was) log.Add(s + ":" + ship.St + "," + F(ship.X) + "," + F(ship.Z) + "," + F(ship.Rot) + "," + ship.Pi);
                if (ship.St == "dock") break;
            }
            Assert.AreEqual("0:away,0.000000,0.000000,0.000000,0 | 1:in,23.500000,1.850000,0.000000,1 | 10:in,23.500000,4.850000,0.000000,4 | 20:in,23.500000,8.200000,0.000000,7 | 30:in,23.500000,11.500000,0.000000,11 | 40:in,23.500000,14.850000,0.000000,14 | 50:in,23.500000,18.200000,0.000000,17 | 60:in,21.500000,19.500000,-1.570796,21 | 70:in,18.150000,19.500000,-1.570796,24 | 75:dock,16.500000,19.500000,-1.570796,26",
                            string.Join(" | ", log).Replace("-0.000000", "0.000000"));
            Assert.AreEqual("statue:food25+stone20", Offer(ship.Off));
            CollectionAssert.Contains(toasts, TradeShip.DOCKED);
            Assert.IsTrue(folk.ChronKeys.Contains("ship"));
            Assert.IsTrue(ship.Seen());
            ship.Update(30);
            Assert.AreEqual("dock", ship.St, "it waits as long as it takes");
        }

        [Test]
        public void BuyingAndPlacingTheRareOne()
        {
            Pier(); lands.Found = true;
            Seq(.1, .5, .7, .5);
            ship.T = 0;
            for (int s = 0; s < 400 && ship.St != "dock"; s++) ship.Update(.5);
            Assert.AreEqual("dock", ship.St);
            works.Stock.Food = 6; works.Stock.Stone = 0;
            Assert.AreEqual("Не хватает еды: нужно 25, есть 6", ship.Lack());
            Assert.IsNull(ship.Buy());
            works.Stock.Food = 30;
            Assert.AreEqual("Не хватает камня: нужно 20, есть 0", ship.Lack());
            works.Stock.Stone = 25;
            Assert.AreEqual("", ship.Lack());
            Assert.AreEqual("еда 30 и камень 25", ship.HaveText());
            Assert.AreEqual("В запасе этого нет: диковины привозит торговый корабль", decor.Lack("statue"));

            Assert.AreEqual("statue", ship.Buy());
            Assert.AreEqual(5, works.Stock.Food); Assert.AreEqual(5, works.Stock.Stone);
            Assert.AreEqual(1, decor.Rare("statue"));
            Assert.AreEqual("out", ship.St); Assert.IsNull(ship.Off);
            Assert.IsTrue(folk.ChronKeys.Contains("rare1"));
            Assert.AreEqual("16,19", Cells(new List<int> { ship.Path[0] }), "back from the berth");
            Assert.AreEqual("23,1", Cells(new List<int> { ship.Path[ship.Path.Count - 1] }));
            for (int s = 0; s < 400 && ship.St != "away"; s++) ship.Update(.5);
            Assert.AreEqual("away", ship.St);
            Assert.AreEqual(180, ship.T, 1e-9, "150 + .5·60: the fourth number");

            // the store's rare one: placed, then taken back into the store
            Assert.AreEqual("", decor.Lack("statue"));
            int c = -1;
            for (int q = 0; q < land.N && c < 0; q++) if (decor.Spot(q, decor.Kinds["statue"].t).Length == 0) c = q;
            Assert.GreaterOrEqual(c, 0);
            Assert.IsTrue(decor.Place(c, "statue"));
            Assert.AreEqual(0, decor.Rare("statue")); Assert.IsFalse(decor.RareN.ContainsKey("statue"));
            Assert.AreEqual(5, works.Stock.Food, "it costs nothing more");
            Assert.IsTrue(decor.Remove(c));
            Assert.AreEqual(1, decor.Rare("statue"));
            CollectionAssert.Contains(toasts, Decor.RARE_BACK);
        }

        [Test]
        public void TheFortHalvesTheWaitAndThePierGoing()
        {
            Pier(); lands.Found = true;
            sites.List.Add(new Building { T = "fort", I = 59, J = 17, Done = true, Prog = 1 });
            Seq(0);
            ship.T = 0;
            for (int s = 0; s < 400 && ship.St != "dock"; s++) ship.Update(.5);
            Assert.AreEqual("dock", ship.St);
            sites.List.RemoveAll(b => b.T == "pier");   // the pier is gone: the ship sails
            ship.Update(.5);
            Assert.AreEqual("out", ship.St);
            for (int s = 0; s < 400 && ship.St != "away"; s++) ship.Update(.5);
            Assert.AreEqual(75, ship.T, 1e-9, "(150 + 0·60)·.5 with the fort restored");
        }
    }
}
