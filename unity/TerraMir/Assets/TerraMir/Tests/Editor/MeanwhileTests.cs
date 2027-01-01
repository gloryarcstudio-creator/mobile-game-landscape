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

        // step U895: when no goal of the journal can be worked at, the settlement's deeds: only those that are open and paid for
        [Test]
        public void TheSettlementsDeedsWhenTheGoalsAreDone()
        {
            for (int n = 0; n < 3; n++) Done("house"); foreach (string t in new[] { "lumber", "gather", "songcourt", "ringyard" }) Done(t); var J = town.Folk.Journal ??= new Journal(town.Land, lands, town.Works, town, town.Folk);
            m.Journal = J; for (int k = 0; k < J.GDone.Length; k++) J.GDone[k] = true; Poor(); var seen = new HashSet<int>();
            for (int n = 0; n < 40; n++) { m.Update(n * (Meanwhile.TURN + 1), "campaign"); if (m.Now != Meanwhile.What.Deed) continue; seen.Add(m.K); Assert.IsFalse(J.DDone[m.K]); Assert.AreEqual(J.Deeds[m.K].T, m.Line); StringAssert.EndsWith("ИЗ " + J.Deeds[m.K].N, m.Label); Assert.AreEqual(Journal.DEED_PIC[m.K], m.Picture); }
            Assert.Greater(seen.Count, 2, "by turns"); Assert.IsFalse(seen.Contains(0), "a house cannot be paid for"); Assert.IsFalse(seen.Contains(15), "time passes by itself");
            Rich(); town.Stock.Coins = 0; for (int n = 41; n < 90; n++) { m.Update(n * (Meanwhile.TURN + 1), "campaign"); if (m.Now == Meanwhile.What.Deed) seen.Add(m.K); } Assert.IsTrue(seen.Contains(0), "now it can");
            int had = -1; for (int n = 90; had < 0 && n < 99; n++) { m.Update(n * (Meanwhile.TURN + 1), "campaign"); if (m.Now == Meanwhile.What.Deed) had = m.K; } Assert.AreNotEqual(-1, had); J.DDone[had] = true; J.Version++; m.Update(99 * (Meanwhile.TURN + 1) - 60, "campaign"); Assert.IsFalse(m.Now == Meanwhile.What.Deed && m.K == had, "one that is done goes");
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

        // step U1199: a room the player has never looked into, until they have
        [Test]
        public void ARoomNobodyHasSeen()
        {
            for (int n = 0; n < 3; n++) Done("house"); m.Peeks = new Peeks("hall") { Inside = b => b.Done && !b.Ruin ? Peeks.Kind(b, false) : null }; double t = 0; void Until(string kind) { for (int n = 0; n < 12; n++) { m.Update(t += Meanwhile.TURN + 1, "campaign"); if (m.Now == Meanwhile.What.Peek && m.At.T == kind) return; } Assert.Fail("nobody offers " + kind); }
            Until("house"); Assert.AreEqual("Заглянуть в жилой дом", m.Line); Assert.AreEqual("house", m.Picture); Assert.AreEqual("ПОКА ЖДЁТЕ", m.Label); var first = m.At; m.Update(t + 1, "campaign"); Assert.AreSame(first, m.At, "it stays"); m.Peeks.Note("house");
            for (int n = 0; n < 24; n++) { m.Update(t += Meanwhile.TURN + 1, "campaign"); Assert.IsFalse(m.Now == Meanwhile.What.Peek && (m.At.T == "house" || m.At.T == "hall"), "they were seen"); }
        }

        // step U1214: a party comes before everything else, it does not wait
        [Test]
        public void APartyIsNow()
        {
            string on = null; m.Party = () => on; Rich(); Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); var b = town.Place(i, j, "house"); b.BuildSince = now; Rich(); m.Update(0, "house"); Assert.AreEqual(Meanwhile.What.Build, m.Now); on = "День рождения: Савва"; m.Update(1, "house"); Assert.AreEqual(Meanwhile.What.Party, m.Now); Assert.AreEqual(on, m.Line); Assert.AreEqual("bunting", m.Picture);
            on = null; m.Update(2, "house"); Assert.AreEqual(Meanwhile.What.Build, m.Now); on = "x"; b.BuildSince = 0; m.Update(3, "house"); Assert.AreEqual(Meanwhile.What.None, m.Now, "the card's own step can be done");
        }

        // step U1236: what the player can do with own hands: first what was never tried, and not twice a day
        [Test]
        public void ATripACastAPotAndTheTelescope()
        {
            for (int n = 0; n < 3; n++) Done("house"); int day = 40, wheel = -1, met = 0; bool seen = false; var plays = m.Plays = new Amusements(town) { Day = () => day, Wheel = () => wheel, Met = () => met, Seen = kind => seen }; double t = 0; var did = new HashSet<Amusements.Do>();
            HashSet<Amusements.Do> Offered() { var all = new HashSet<Amusements.Do>(); for (int n = 0; n < 40; n++) { m.Update(t += Meanwhile.TURN + 1, "campaign"); if (m.Now == Meanwhile.What.Play) { var it = (Amusements.Do)m.K; all.Add(it); Assert.AreEqual(plays.Line(it), m.Line); Assert.AreEqual(plays.Picture(it), m.Picture); Assert.AreSame(plays.Where(it), m.At); plays.Done(it); did.Add(it); } } return all; }
            Assert.AreEqual(0, Offered().Count, "nothing of it is there"); wheel = 7; CollectionAssert.AreEqual(new[] { Amusements.Do.Clay }, Offered()); var hut = new Building { T = "fisher", I = 11, J = 20, Done = true, Prog = 1 }; town.List.Add(hut); Assert.AreEqual(0, Offered().Count, "the place itself is shown first"); seen = true; CollectionAssert.AreEqual(new[] { Amusements.Do.Fish }, Offered()); Assert.AreEqual(0, Offered().Count, "all of it was done today");
            day++; Assert.AreEqual(2, Offered().Count, "the next day again"); day++; wheel = -1; town.List.Remove(hut); Assert.AreEqual(0, Offered().Count, "the hut is gone and the wheel as well");
        }

        [Test]
        public void WhatIsKeptOfThem()
        {
            int day = 5, met = 0; var a = new Amusements(town) { Day = () => day, Wheel = () => 3, Met = () => met }; Assert.IsFalse(a.Tried(Amusements.Do.Clay)); string first = a.Line(Amusements.Do.Clay); Assert.IsTrue(a.Done(Amusements.Do.Clay)); Assert.IsFalse(a.Done(Amusements.Do.Clay), "once a day is enough to keep"); Assert.IsFalse(a.Can(Amusements.Do.Clay)); Assert.AreNotEqual(first, a.Line(Amusements.Do.Clay));
            var b = new Amusements(town, a.Saved) { Day = () => day, Wheel = () => 3 }; Assert.IsTrue(b.Tried(Amusements.Do.Clay)); Assert.IsFalse(b.Can(Amusements.Do.Clay)); day = 6; Assert.IsTrue(b.Can(Amusements.Do.Clay)); foreach (string bad in new[] { null, "", "x,,-4", "1,2,3,4,5,6,7" }) Assert.AreEqual(Amusements.ALL, new Amusements(town, bad).Saved.Split(',').Length);
            var hut = new Building { T = "fisher", I = 11, J = 20, Done = true, Prog = 1 }; town.List.Add(hut); CollectionAssert.AreEqual(new[] { Amusements.Do.Fish, Amusements.Do.Clay }, a.Offers(), "what was never tried comes first"); string none = a.Line(Amusements.Do.Fish); met = 5; StringAssert.Contains("5 из " + Catch.Of, a.Line(Amusements.Do.Fish)); met = Catch.Of; Assert.AreEqual(none, a.Line(Amusements.Do.Fish)); hut.Ruin = true; Assert.IsFalse(a.Can(Amusements.Do.Fish));
            for (int k = 0; k < Amusements.ALL; k++) { Assert.Less(a.Line((Amusements.Do)k).Length, 34); Assert.IsNotEmpty(a.Picture((Amusements.Do)k)); }
        }
    }
}
