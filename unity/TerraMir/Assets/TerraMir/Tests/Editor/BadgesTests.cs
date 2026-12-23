// The signs over the buildings (step U711): clocks of the sites, coins of the tills, seals of the bank.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BadgesTests
    {
        Construction town; long now; readonly List<Badge> list = new List<Badge>();

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))) { NowSeconds = () => now }; now = 1000000; town.Campaign.Stage = 1;
            System.Array.Fill(lands.Open, true);
        }
        Building Add(string kind, bool done, long since) { var b = new Building { T = kind, I = 10, J = 10, Done = done, Prog = done ? 1 : 0, BuildSince = done ? 0 : since, VenueSince = done ? since : 0 }; town.List.Add(b); return b; }
        List<Badge> Signs() { Badges.Fill(town, list); return list; }

        [Test]
        public void SitesShowTheirClock()
        {
            var house = Add("house", false, now); int all = town.LeftSeconds(house); var s = Signs(); Assert.AreEqual(1, s.Count); Assert.AreSame(house, s[0].B); Assert.AreEqual(Badge.Of.Site, s[0].Kind); Assert.AreEqual(Construction.LeftText(all), s[0].Text);
            house.BuildSince = 0; Assert.AreEqual("ждёт", Signs()[0].Text); Assert.AreEqual(Badge.Of.Waits, list[0].Kind); house.Nb = 1; Assert.AreEqual("строят", Signs()[0].Text);
            house.Done = true; house.Prog = 1; Assert.IsEmpty(Signs(), "a finished house has nothing to tell"); Add("lumber", false, now).Ruin = true; Assert.IsEmpty(Signs(), "nor has a ruin");
        }

        [Test]
        public void CoinsComeFirstAndMatchWhatIsTaken()
        {
            Add("house", false, now); var court = Add("songcourt", true, now); Assert.AreEqual(1, Signs().Count, "nothing in the till yet"); now += 2 * 60 * IslandCampaign.Venue("songcourt").Minutes + 5;
            var s = Signs(); Assert.AreEqual(2, s.Count); Assert.AreSame(court, s[0].B); Assert.AreEqual(Badge.Of.Coins, s[0].Kind); int had = town.Stock.Coins, got = town.Campaign.Collect(court); Assert.Greater(got, 0); Assert.AreEqual("+" + got, s[0].Text); Assert.AreEqual(had + got, town.Stock.Coins);
            Assert.AreEqual(1, Signs().Count, "the sign goes with the coins"); court.Lvl = 2; now += 3600 * 24; Assert.AreEqual("+" + 6 * IslandCampaign.Venue("songcourt").Coins, Signs()[0].Text, "three festivals at the most"); Assert.AreEqual(1, list[0].Part, 1e-9);
        }

        [Test]
        public void TheOneWhoAsksAndTheShipAtThePier()
        {
            var farm = Add("farm", true, 0); farm.I = farm.J = 14; Add("house", false, now); var folk = new Folk(town.Land, town.Lands, 10, 10, 3, town.Stock); while (folk.People.Count < 3) folk.People.Add(new Folk.Person());
            var wish = new Wish { bt = "farm", i = 14, j = 14, who = Folk.Name(2), dk = "hay" }; Badges.Fill(town, list, wish, folk); Assert.AreEqual(2, list.Count); Assert.AreEqual(Badge.Of.Wish, list[0].Kind); Assert.AreSame(farm, list[0].B); Assert.AreEqual(2, list[0].Who);
            wish.who = "Никто"; Badges.Fill(town, list, wish, folk); Assert.AreEqual(-1, list[0].Who, "that resident has left"); Assert.AreEqual("hay", list[0].Pic); wish.dk = ""; Badges.Fill(town, list, wish, folk); Assert.AreEqual("mailbox", list[0].Pic);
            wish.bt = ""; Badges.Fill(town, list, wish, folk); Assert.AreEqual(1, list.Count, "a wish for no one building"); wish.bt = "farm"; wish.i = 3; Badges.Fill(town, list, wish, folk); Assert.AreEqual(1, list.Count, "its building is gone");
            var ship = new TradeShip(town.Land, town.Lands, town, town.Stock, null, folk) { St = "dock", X = 20.5, Z = 20.5, Off = new TradeShip.Offer { K = "vase" } }; Badges.Fill(town, list, null, folk, ship); Assert.AreEqual(2, list.Count);
            Assert.AreEqual(Badge.Of.Ship, list[0].Kind); Assert.AreEqual("vase", list[0].Pic); Assert.IsNull(list[0].B); ship.St = "in"; Badges.Fill(town, list, null, folk, ship); Assert.AreEqual(1, list.Count, "still on its way");
        }

        [Test]
        public void SealsOfTheBankAndNothingOutsideTheCampaign()
        {
            var bank = Add("portbank", true, 0); town.BankSince = now; Assert.IsTrue(town.WorksAs("portbank")); now += Construction.SealInterval * 2; var s = Signs(); Assert.AreEqual(1, s.Count);
            Assert.AreEqual(Badge.Of.Seals, s[0].Kind); Assert.AreSame(bank, s[0].B); Assert.AreEqual("+2 марки", s[0].Text); Assert.AreEqual(2, town.CollectSeals()); Assert.IsEmpty(Signs());
            Add("house", false, now); Assert.AreEqual(1, Signs().Count); town.Land.ArtRevision = 454; Assert.IsEmpty(Signs(), "the page's own game stays as it was");
        }
    }
}
