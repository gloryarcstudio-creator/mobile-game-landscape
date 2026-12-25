// The phone's clock put back (step U860): nothing takes longer than it did before, and nothing is given twice.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ClockBackTests
    {
        const long WEEK = 7 * 86400; long now; Construction town; Voyage voyage; Building site, venue;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works); now = 1800000000; town.NowSeconds = () => now; town.Campaign.Stage = 2;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; town.Folk.Bay = new Bay(land, town, works.Stock) { NowMs = () => now * 1000.0 }; voyage = new Voyage(land, lands, town, works.Stock, town.Folk);
            site = new Building { T = "house", I = 10, J = 10, Done = false, Prog = .5, Lvl = 1, BuildSince = now - 5 }; venue = new Building { T = "songcourt", I = 14, J = 10, Done = true, Prog = 1, Lvl = 1, VenueSince = now - 600 }; town.List.Add(site); town.List.Add(venue);
            town.BankSince = now - 100; town.OutputBoostUntil = now + 1800; voyage.Pend = 1; voyage.Due = now + 60; town.AdsDay = (int)(now / 86400); town.AdsUsed = 3; town.Stock.GiftDay = (int)(now / 86400);
            var old = town.Campaign.Places = new Mysteries(town); old.Stage[2] = Mysteries.WORK; old.Ends[2] = now + 1000; town.Folk.Bay.HasProject = true; town.Folk.Bay.ProjectEnds = (now + 200) * 1000.0;
        }

        [Test]
        public void ItIsSeenOnlyWhenItIsMoreThanACorrection()
        {
            Assert.AreEqual(0, ClockBack.By(0, now)); Assert.AreEqual(0, ClockBack.By(now, now + 5)); Assert.AreEqual(0, ClockBack.By(now, now + WEEK), "it only went on"); Assert.AreEqual(0, ClockBack.By(now, now - 60)); Assert.AreEqual(WEEK, ClockBack.By(now, now - WEEK));
        }

        [Test]
        public void WhatWasLeftToWaitStaysTheSame()
        {
            int site0 = town.LeftSeconds(site), boost = town.OutputBoostLeft, trip = voyage.LeftSeconds, ads = town.AdsLeft; Assert.Greater(site0, 0); Assert.AreEqual(60, trip); var old = town.Campaign.Places; int work = old.Left(2), office = town.Folk.Bay.OfficeMinutes(); double till = town.Campaign.Filled(venue, now);
            long before = now; now -= WEEK; Assert.Greater(town.LeftSeconds(site), 600000, "that is what it said"); ClockBack.Shift(town, voyage, ClockBack.By(before, now));
            Assert.AreEqual(site0, town.LeftSeconds(site)); Assert.AreEqual(boost, town.OutputBoostLeft); Assert.AreEqual(trip, voyage.LeftSeconds); Assert.AreEqual(work, old.Left(2)); Assert.AreEqual(office, town.Folk.Bay.OfficeMinutes()); Assert.AreEqual(till, town.Campaign.Filled(venue, now), 1e-9); Assert.AreEqual(now - 100, town.BankSince);
            Assert.AreEqual(ads, town.AdsLeft, "today's advertisements were watched already"); Assert.IsFalse(AmberShop.GiftReady(town), "and the present was taken");
        }

        // an older save, written after such a change: seen says nothing, but the times lie in the future
        [Test]
        public void WhatLiesInTheFutureStartsAnew()
        {
            now -= WEEK; int whole; ClockBack.Shift(town, voyage, 0); Assert.AreEqual(now, site.BuildSince); Assert.AreEqual(now, venue.VenueSince); Assert.AreEqual(now, town.BankSince);
            whole = town.LeftSeconds(site); Assert.LessOrEqual(whole, 86400); Assert.LessOrEqual(voyage.LeftSeconds, Pace.Trip(1, false)); Assert.LessOrEqual(town.OutputBoostLeft, Construction.OutputBoostMax); Assert.LessOrEqual(town.Campaign.Places.Left(2), town.Campaign.Places.Seconds(2)); Assert.LessOrEqual(town.Folk.Bay.OfficeMinutes(), 10);
        }

        [Test]
        public void NothingElseIsTouched()
        {
            site.BuildSince = venue.VenueSince = town.BankSince = town.OutputBoostUntil = voyage.Due = 0; town.Folk.Bay.HasProject = false; town.Folk.Bay.ProjectEnds = 0; ClockBack.Shift(town, voyage, WEEK); Assert.AreEqual(0, site.BuildSince); Assert.AreEqual(0, venue.VenueSince); Assert.AreEqual(0, town.BankSince); Assert.AreEqual(0, town.OutputBoostUntil); Assert.AreEqual(0, voyage.Due); Assert.AreEqual(0, town.Folk.Bay.ProjectEnds);
        }
    }
}
