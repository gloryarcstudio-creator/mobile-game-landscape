// How long things take in the campaign (step U700): the first buildings are ready in minutes, the shores are explored by the clock, which goes on with
// the game closed, and coins or an ad shorten it as they do at a building site.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PaceTests
    {
        long now; Construction town; Voyage voyage;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); now = 1000000; town.NowSeconds = () => now; voyage = new Voyage(land, lands, town, town.Stock, null);
            town.Campaign.Stage = 2; town.Stock.Coins = 100; town.Stock.Food = 50; town.Stock.Wood = 60;
            town.List.Add(new Building { T = "lumber", I = 1, J = 1, Done = true });
            Assert.IsTrue(town.SuggestSpot("pier", out int i, out int j)); var pier = town.Place(i, j, "pier"); Assert.IsNotNull(pier); pier.Done = true; town.IndexBuildings();
        }

        void Sail(double seconds) { for (double t = 0; t < seconds; t += .1) voyage.Update(.1); }

        [Test]
        public void TheShoreIsExploredByTheClock()
        {
            int k = voyage.NextLand(), trip = Pace.Trip(k, true); Assert.AreEqual(600, trip); Assert.AreEqual(300, Pace.Trip(k, false), "the shipyard's ship");
            Assert.AreEqual("", voyage.SendCharter(k)); Assert.AreEqual(600, voyage.LeftSeconds); Assert.IsTrue(voyage.Exploring);
            StringAssert.Contains("осталось 10 мин", voyage.BoatLine()); StringAssert.Contains("осталось 10 мин", voyage.TripLine());
            Sail(400); Assert.AreEqual("out", voyage.St); Assert.IsFalse(town.Lands.LandOpen(k)); StringAssert.StartsWith("Разведчики изучают берег", voyage.BoatLine());
            now += 599; Sail(1); Assert.IsFalse(town.Lands.LandOpen(k));
            now += 1; Sail(.2); Assert.IsTrue(town.Lands.LandOpen(k)); Assert.IsFalse(voyage.Exploring); Assert.AreEqual("", voyage.TripLine());
            Sail(500); Assert.AreEqual("none", voyage.St);
        }

        [Test]
        public void CoinsAndAdsShortenIt()
        {
            int k = voyage.NextLand(); voyage.SendCharter(k); town.Stock.Coins = 19; Assert.AreEqual(20, voyage.SkipCost); Assert.IsFalse(voyage.Skip());
            town.Stock.Coins = 20; Assert.IsTrue(voyage.Skip()); Assert.AreEqual(0, town.Stock.Coins); Sail(.2); Assert.IsTrue(town.Lands.LandOpen(k)); Sail(600); Assert.AreEqual("none", voyage.St);
            for (int n = 0; n < 2; n++) { town.Lands.Open[Voyage.ORDER[n]] = true; } town.Stock.Coins = 100; k = voyage.NextLand(); Assert.AreEqual("", voyage.SendCharter(k)); int left = voyage.LeftSeconds; Assert.AreEqual(3600, left); Assert.AreEqual(120, voyage.SkipCost);
            int ads = town.AdsLeft; Assert.IsTrue(voyage.AdBoost()); Assert.AreEqual(left - 1800, voyage.LeftSeconds); Assert.AreEqual(ads - 1, town.AdsLeft);
            Assert.IsTrue(voyage.AdBoost()); Sail(.2); Assert.IsTrue(town.Lands.LandOpen(k)); Assert.IsFalse(voyage.AdBoost(), "nothing to shorten"); Assert.AreEqual(ads - 2, town.AdsLeft);
        }

        // the game is closed while the explorers are away
        [Test]
        public void GoesOnWithTheGameClosed([Values(60, 6000)] int away)
        {
            int k = voyage.NextLand(); voyage.SendCharter(k); Sail(5); long due = voyage.Due; int kept = voyage.SaveK; Assert.AreEqual(k, kept);
            now += away; voyage = new Voyage(town.Land, town.Lands, town, town.Stock, null) { Charter = true, Pend = kept, Due = due }; int coins = town.Stock.Coins;
            Assert.IsTrue(voyage.Exploring); Sail(4); Assert.AreEqual(away >= 600, town.Lands.LandOpen(k)); Assert.AreEqual(coins, town.Stock.Coins, "paid once");
            now += 600; Sail(2); Assert.IsTrue(town.Lands.LandOpen(k));
        }

        // a voyage in a save from before: the land opens when the ship arrives
        [Test]
        public void AnOlderSave()
        {
            int k = voyage.NextLand(); voyage.Charter = true; voyage.Pend = k; Assert.IsFalse(voyage.Exploring); Sail(300); Assert.IsTrue(town.Lands.LandOpen(k));
        }

        [Test]
        public void TheFirstBuildingsAreQuick()
        {
            town.List.RemoveAll(b => b.T == "lumber" || b.T == "house"); Assert.AreEqual(60, town.NextTimer("house")); Assert.AreEqual(60, town.NextTimer("bayForest")); Assert.AreEqual(Construction.TimerSeconds("house"), town.NextTimer("bayForest2"));
            Assert.AreEqual(120, town.NextTimer("lumber")); Assert.AreEqual(Construction.TimerSeconds("school"), town.NextTimer("school"));
            var a = new Building { T = "house", I = 5, J = 5 }; var c = new Building { T = "house", I = 9, J = 5 }; town.List.Add(a); Assert.AreEqual(1200, town.NextTimer("house")); town.List.Add(c);
            Assert.AreEqual(60, town.LeftSeconds(a)); Assert.AreEqual(1200, town.LeftSeconds(c)); town.AddWork(a, .1); town.AddWork(c, .1); now += 60; town.TickClocks(); Assert.IsTrue(a.Done); Assert.IsFalse(c.Done); Assert.AreEqual(1140, town.LeftSeconds(c));
            a.Lvl = 2; a.Done = false; a.BuildSince = 0; a.Prog = 0; Assert.AreEqual(1200, town.LeftSeconds(a), "a second floor takes its time");
        }
    }
}
