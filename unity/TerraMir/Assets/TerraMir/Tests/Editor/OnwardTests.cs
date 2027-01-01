// What the next-step card tells after the great festival (step U853).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OnwardTests
    {
        Construction town; LandShape land; Journal journal; Onward on; double t; long now = 1000000;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => now }; town.Campaign.Stage = 4; town.Campaign.FestivalHeld = true;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            for (int k = 1; k < lands.Open.Length; k++) lands.Open[k] = true; town.IndexBuildings(); town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; town.Folk.Journal = journal = new Journal(land, lands, works, town, town.Folk);
            var s = works.Stock; s.Wood = s.Stone = s.Planks = s.Food = 200; town.Campaign.Places = new Mysteries(town); town.Campaign.Places.Settle(); on = new Onward(town, lands, land) { Journal = journal }; t = 0;
        }

        Onward.What Look(double dt = 3) { on.Update(t += dt); return on.Now; }

        [Test]
        public void ItIsQuietUntilTheFeast()
        {
            town.Campaign.FestivalHeld = false; Assert.AreEqual(Onward.What.None, Look()); Assert.AreEqual(0, CampaignAims.After(town, journal, null).Count); town.Campaign.FestivalHeld = true; Assert.AreNotEqual(Onward.What.None, Look());
        }

        [Test]
        public void AGoalStaysUntilItIsReached()
        {
            Assert.AreEqual(Onward.What.Goal, Look()); int k = on.K; Assert.AreEqual("", journal.Why(k)); StringAssert.EndsWith("ИЗ 14", on.Label); Assert.AreEqual(Journal.GOAL_PIC[k], on.Picture); Assert.IsFalse(on.Line.Contains(":")); for (int n = 0; n < 20; n++) { Look(); Assert.AreEqual(k, on.K); }
            journal.GDone[k] = true; Look(); Assert.AreNotEqual((Onward.What.Goal, k), (on.Now, on.K)); Assert.IsFalse(on.Now == Onward.What.Goal && journal.GoalDone(on.K));
        }

        [Test]
        public void WhatIsLeftAloneMakesRoomForTheNext()
        {
            var seen = new HashSet<(Onward.What, int)>(); for (int n = 0; n < 60; n++) { Look(Onward.STAY + 1); seen.Add((on.Now, on.K)); Assert.IsNotEmpty(on.Line); Assert.IsNotEmpty(on.Picture); }
            Assert.IsTrue(seen.Any(x => x.Item1 == Onward.What.Goal)); Assert.IsTrue(seen.Any(x => x.Item1 == Onward.What.Place)); Assert.IsTrue(seen.Any(x => x.Item1 == Onward.What.Deed)); Assert.AreEqual(Onward.DEEDS, seen.Count(x => x.Item1 == Onward.What.Deed));
        }

        [Test]
        public void APresentThatWaitsComesFirst()
        {
            Look(); var p = town.Campaign.Places; int k = Enumerable.Range(0, Mysteries.LIST.Length).First(q => p.Open(q)); p.Stage[k] = Mysteries.READY; Look(); Assert.AreEqual((Onward.What.Place, k), (on.Now, on.K)); StringAssert.StartsWith("Забрать подарок", on.Line); Assert.AreEqual(k, p.Next()); p.Stage[k] = Mysteries.DONE; Look(); Assert.IsFalse(on.Now == Onward.What.Place && on.K == k); Assert.AreNotEqual(k, p.Next());
        }

        [Test]
        public void ADeedLeadsSomewhereAndCountsUp()
        {
            for (int k = 0; k < journal.GDone.Length; k++) journal.GDone[k] = true; for (int k = 0; k < Mysteries.LIST.Length; k++) town.Campaign.Places.Stage[k] = Mysteries.DONE; Assert.AreEqual(Onward.What.Deed, Look()); Assert.AreNotEqual(DeedWays.Do.None, on.Way.What); StringAssert.Contains(" ИЗ " + journal.Deeds[on.K].N, on.Label);
            Assert.AreEqual(-1, town.Campaign.Places.Next()); for (int k = 0; k < journal.DDone.Length; k++) journal.DDone[k] = true; journal.Version++; Assert.AreEqual(Onward.What.None, Look(), "everything is done, and there is no notebook here");
        }

        // step U1201: a room that was never seen is among what the card offers, until it was
        [Test]
        public void ARoomToLookInto()
        {
            on.Peeks = new Peeks { Inside = b => b.T == "hall" ? "hall" : null }; int seen = 0; for (int n = 0; n < 60; n++) if (Look(Onward.STAY + 1) == Onward.What.Peek) { seen++; Assert.AreSame(town.Hall, on.At); Assert.AreEqual("Заглянуть в Дом управления", on.Line); Assert.AreEqual("hall", on.Picture); }
            Assert.Greater(seen, 1); on.Peeks.Note("hall"); for (int n = 0; n < 60; n++) Assert.AreNotEqual(Onward.What.Peek, Look(Onward.STAY + 1));
        }

        // step U1221: a stable the player has been in asks for an apple, while a horse waits for one
        [Test]
        public void AHorseWaitsForItsApple()
        {
            on.Peeks = new Peeks("stable") { Inside = b => b == town.Hall ? "stable" : null }; bool waits = true; on.Treats = () => waits; int seen = 0; for (int n = 0; n < 60; n++) if (Look(Onward.STAY + 1) == Onward.What.Treat) { seen++; Assert.AreSame(town.Hall, on.At); Assert.AreEqual("Угостить лошадей яблоком", on.Line); Assert.AreEqual("stable", on.Picture); }
            Assert.Greater(seen, 1); waits = false; journal.Version++; for (int n = 0; n < 60; n++) Assert.AreNotEqual(Onward.What.Treat, Look(Onward.STAY + 1)); waits = true; on.Peeks = new Peeks { Inside = b => b == town.Hall ? "stable" : null }; journal.Version++; for (int n = 0; n < 60; n++) Assert.AreNotEqual(Onward.What.Treat, Look(Onward.STAY + 1), "it is looked into first");
        }

        [Test]
        public void TheRowsAfterTheFeastCountTheSame()
        {
            var L = CampaignAims.After(town, journal, null); CollectionAssert.AreEqual(new[] { "goals", "places", "deeds", "finds" }, L.Select(a => a.Kind)); Assert.AreEqual(journal.GoalsDone(), L[0].Have); Assert.AreEqual(14, L[0].Need); Assert.AreEqual(town.Campaign.Places.Count, L[1].Need); Assert.AreEqual(37, L[2].Need); foreach (var a in L) Assert.IsNull(a.Site);
        }

        // step U1236: after the festival the card offers them as well
        [Test]
        public void SomethingForTheOwnHands()
        {
            int day = 9; on.Plays = new Amusements(town) { Day = () => day, Wheel = () => 11 }; int seen = 0; for (int n = 0; n < 60; n++) if (Look(Onward.STAY + 1) == Onward.What.Play) { seen++; Assert.AreEqual("Слепить свой горшок", on.Line); Assert.AreEqual("own_toy_clay", on.Picture); Assert.AreEqual((int)Amusements.Do.Clay, on.K); }
            Assert.Greater(seen, 1); on.Plays.Done(Amusements.Do.Clay); journal.Version++; for (int n = 0; n < 60; n++) Assert.AreNotEqual(Onward.What.Play, Look(Onward.STAY + 1));
        }
    }
}
