// The line «Пока ждёте» under the next-step card (step U702): it speaks only while the card's own step waits for a clock, offers first what the
// campaign needs and can be paid for, and then by turns what else there is.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MeanwhileTests
    {
        long now; Construction town; Meanwhile m; Lands lands;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); now = 1000000; town.NowSeconds = () => now;
            town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; m = new Meanwhile(town); town.Campaign.Stage = 1;
        }

        void Poor() { var s = town.Stock; s.Wood = s.Stone = s.Food = s.Planks = s.Coins = s.Seals = 0; }
        void Rich() { var s = town.Stock; s.Wood = s.Stone = s.Food = s.Planks = 60; s.Coins = 100; }
        Building Done(string kind) { Assert.IsTrue(town.SuggestSpot(kind, out int i, out int j)); Rich(); var b = town.Place(i, j, kind); Assert.IsNotNull(b, kind); b.Done = true; b.Prog = 1; Poor(); return b; }

        [Test]
        public void OnlyWhileTheStepWaits()
        {
            Rich(); m.Update(0, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now, "the card's own step can be done");
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); var b = town.Place(i, j, "house"); m.Update(1, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now, "nobody has begun it");
            b.BuildSince = now; Rich(); m.Update(2, "house"); Assert.AreEqual(Meanwhile.What.Build, m.Now); Assert.AreEqual("house", m.Kind); Assert.AreEqual("Построить ещё один дом", m.Line);
            string trip = ""; town.TripInfo = () => trip; Assert.IsFalse(Meanwhile.Waits(town, "archipelago")); trip = "Лесной остров"; Assert.IsTrue(Meanwhile.Waits(town, "archipelago"));
        }

        [Test]
        public void WhatTheCampaignNeedsComesFirst()
        {
            for (int n = 0; n < 3; n++) Done("house"); Rich(); m.Update(0, "campaign"); Assert.AreEqual(Meanwhile.What.Build, m.Now); Assert.IsNotNull(IslandCampaign.Venue(m.Kind), "the houses are there: a venue");
            Poor(); m.Update(1, "campaign"); Assert.AreNotEqual(Meanwhile.What.Build, m.Now, "it cannot be paid for");
        }

        // step U860: a building whose goods are short is offered as well when the coins are there, and the next expedition's are not touched
        [Test]
        public void WhatIsMissingMayBeBought()
        {
            Poor(); m.Update(0, "campaign"); Assert.AreNotEqual(Meanwhile.What.Build, m.Now); int coins = Purchase.Missing(town, Construction.Kinds["house"].Wood, 0, 0); Assert.Greater(coins, 0); town.Stock.Coins = coins; m.Update(1, "campaign"); Assert.AreEqual(Meanwhile.What.Build, m.Now); Assert.AreEqual("house", m.Kind); Assert.AreEqual("house", m.Picture);
            m.Keep = () => coins; m.Update(2, "campaign"); Assert.AreNotEqual(Meanwhile.What.Build, m.Now);
        }

        // step U886: a workplace without people is offered while somebody is free, and not when its store is full or nothing is left to explore
        [Test]
        public void AnEmptyWorkplaceIsGivenAWorker()
        {
            for (int n = 0; n < 3; n++) Done("house"); Done("songcourt"); Done("ringyard"); var hut = Done("lumber"); m.Update(0, "campaign"); Assert.AreNotEqual(Meanwhile.What.Staff, m.Now, "nobody is free"); town.Folk.Spawn(2);
            m.Update(200, "campaign"); Assert.AreEqual(Meanwhile.What.Staff, m.Now); Assert.AreSame(hut, m.At); Assert.AreEqual("lumber", m.Picture); town.Stock.Wood = town.StoreCap(); m.Update(400, "campaign"); Assert.AreNotEqual(Meanwhile.What.Staff, m.Now, "the store is full");
            town.Stock.Wood = 0; m.Update(600, "campaign"); Assert.AreEqual(Meanwhile.What.Staff, m.Now); Assert.IsTrue(town.Folk.AddWorker(hut, 2)); m.Update(800, "campaign"); Assert.AreNotEqual(Meanwhile.What.Staff, m.Now);
        }

        [Test]
        public void ByTurnsWhenThereIsNoHurry()
        {
            for (int n = 0; n < 3; n++) Done("house"); Done("lumber"); Done("gather"); var hall = Done("songcourt"); Done("ringyard"); town.Folk.Journal ??= new Journal(town.Land, lands, town.Works, town, town.Folk);
            m.Journal = town.Folk.Journal; town.Stock.Coins = 20; int keep = 0; m.Keep = () => keep;
            m.Update(0, "campaign"); Assert.AreEqual(Meanwhile.What.Improve, m.Now); Assert.AreEqual(1, m.At.Lvl); m.Update(Meanwhile.TURN - 1, "campaign"); Assert.AreEqual(Meanwhile.What.Improve, m.Now, "it stays for its turn");
            m.Update(Meanwhile.TURN, "campaign"); Assert.AreEqual(Meanwhile.What.Goal, m.Now); Assert.AreEqual(4, m.K); Assert.AreEqual("Проложите путь к острову за облаками", m.Line);
            m.Update(2 * Meanwhile.TURN, "campaign"); Assert.AreEqual(Meanwhile.What.Improve, m.Now, "round again");
            keep = 10; m.Update(2 * Meanwhile.TURN + 1, "campaign"); Assert.AreEqual(Meanwhile.What.Goal, m.Now, "the coins are for the expedition");
        }

        // the till on a venue's card (step U705)
        [Test]
        public void TheTillFillsAsTheClockGoes()
        {
            var b = Done("songcourt"); var c = town.Campaign; b.VenueSince = now; Assert.AreEqual(0, c.Filled(b, now)); Assert.AreEqual(.5, c.Filled(b, now + 60), 1e-9); Assert.AreEqual(0, c.Batches(b, now + 60));
            Assert.AreEqual(2.25, c.Filled(b, now + 270), 1e-9); Assert.AreEqual(2, c.Batches(b, now + 270)); Assert.AreEqual(3, c.Filled(b, now + 9999)); b.Done = false; Assert.AreEqual(0, c.Filled(b, now + 270));
        }

        [Test]
        public void AThingToLookAtUntilItIsNoted()
        {
            m.Book = new Notebook(new SightSet { groups = new[] { "a" }, list = new[] { new Sight { k = "ants", n = "Муравейник" }, new Sight { k = "dew", n = "Роса" } } }) { OnScreen = (x, y, z) => new[] { 0, 0, .5 } };
            for (int n = 0; n < 8; n++) { m.Book.CamX = 100; Spot("ants", 5); Spot("dew", 9); m.Book.Update(.5); }
            Poor(); for (int n = 0; n < 3; n++) Done("house"); m.Update(0, "campaign"); Assert.AreEqual("Посмотреть: Муравейник", m.Line);
            m.Book.CamX = 5; Spot("ants", 5); m.Update(1, "campaign"); Assert.AreEqual("Посмотреть: Роса", m.Line);
            void Spot(string k, double x) => m.Book.See(k, x, 0, 0);
        }
    }
}
