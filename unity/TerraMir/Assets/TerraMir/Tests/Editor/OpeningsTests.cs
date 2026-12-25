// The buildings that become possible (step U839): silent at the start, told once, marked until seen; what stands already is never new.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OpeningsTests
    {
        Construction town; Openings openings; List<string> said; Folk folk;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; said = new List<string>(); openings = new Openings(town) { Say = said.Add };
        }
        Building Add(string kind) { var b = new Building { T = kind, I = 10, J = 10, Done = true, Prog = 1, Lvl = 1 }; town.List.Add(b); return b; }
        void Wait(double s) { for (double t = 0; t < s; t += .25) openings.Update(.25); }

        [Test]
        public void WhatOpensIsToldOnce()
        {
            Wait(5); Assert.AreEqual(0, said.Count, "possible from the start"); Assert.AreEqual(0, openings.New.Count);
            var hut = Add("lumber"); Wait(3); Assert.AreEqual(1, said.Count); StringAssert.StartsWith("Можно строить новые здания: ", said[0]); StringAssert.Contains(Construction.Kinds["pier"].Name, said[0]); StringAssert.Contains(Construction.Kinds["quarry"].Name, said[0]);
            CollectionAssert.AreEquivalent(new[] { "bayForest", "pier", "quarry" }, openings.Told); CollectionAssert.AreEquivalent(openings.Told, openings.New); Assert.AreEqual(said[0], openings.Message);
            town.List.Remove(hut); Wait(3); Add("lumber"); Wait(3); Assert.AreEqual(1, said.Count, "not again");
        }

        [Test]
        public void WhatStandsAlreadyIsNotNew()
        {
            Add("lumber"); var pier = Add("pier"); Wait(2); Assert.AreEqual("Уже построено", town.LockReason("pier")); town.List.Remove(pier); Wait(3); Assert.AreEqual("", town.LockReason("pier")); Assert.AreEqual(0, said.Count);
        }

        [Test]
        public void PlacesOfLeisureAreOnlyMarked()
        {
            Wait(1); town.Campaign.Stage = 1; string venue = System.Array.Find(Construction.Menu, k => IslandCampaign.Venue(k) != null && town.LockReason(k) == ""); Assert.IsNotNull(venue); Wait(3); Assert.IsTrue(openings.New.Contains(venue)); foreach (string kind in openings.Told) Assert.IsNull(IslandCampaign.Venue(kind));
        }

        [Test]
        public void ManyNamesAreCut()
        {
            string name(string k) => Construction.Kinds[k].Name; Assert.AreEqual("Можно строить новое здание: " + name("farm"), Openings.Words(new List<string> { "farm" }));
            Assert.AreEqual("Можно строить новые здания: " + name("farm") + ", " + name("store") + ", " + name("quarry") + " и ещё 2", Openings.Words(new List<string> { "farm", "store", "quarry", "pier", "tools" }));
        }
    }
}
