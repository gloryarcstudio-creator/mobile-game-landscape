// The sheet of a new stage (step U713): what it lists is what the stage really opens.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MilestonesTests
    {
        Construction town; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))) { NowSeconds = () => now }; now = 1000000;
        }

        [Test]
        public void EachStageListsWhatItOpens()
        {
            var seen = new HashSet<string>();
            for (int stage = 1; stage <= 4; stage++)
            {
                town.Campaign.Stage = stage; var L = Milestones.Of(town, stage); StringAssert.Contains(IslandCampaign.Chapters[stage], Milestones.Title(stage)); Assert.That(L.Count, Is.InRange(2, 7)); Assert.IsTrue(L.All(m => m.Name != "" && m.Note != "" && m.Picture != "")); Assert.AreEqual(Milestone.Go.Aims, L.Last().To, "the last row leads on");
                foreach (var m in L.Where(m => m.To == Milestone.Go.Build)) { Assert.AreEqual("", town.LockReason(m.Kind), m.Name); town.Campaign.Stage = stage - 1; Assert.AreNotEqual("", town.LockReason(m.Kind), m.Name + " was closed before"); town.Campaign.Stage = stage; Assert.IsTrue(seen.Add(m.Kind)); }
                if (stage >= 2) StringAssert.EndsWith(" " + town.Campaign.Slots, L.Single(m => m.Name == "Места досуга").Note);
            }
            Assert.AreEqual(IslandCampaign.Venues.Length, seen.Count, "every place of leisure is named once");
        }

        [Test]
        public void TheStageAndTheFeastAreTold()
        {
            var said = new List<int>(); town.Campaign.Reached += said.Add; town.Campaign.Advance(); Assert.IsEmpty(said); town.List.Add(new Building { T = "house", I = 10, J = 10, Done = true, Prog = 1 }); town.Campaign.Advance(); CollectionAssert.AreEqual(new[] { 1 }, said);
            town.Campaign.Stage = 4; for (int k = 0; k < town.Lands.Open.Length; k++) town.Lands.Open[k] = true; town.Campaign.Discoveries = 7; for (int k = 0; k < 4; k++) town.List.Add(new Building { T = "songcourt", I = 10, J = 10, Done = true, Prog = 1 }); town.Stock.Food = 12; town.Stock.Seals = 2;
            Assert.IsTrue(town.Campaign.Celebrate()); CollectionAssert.AreEqual(new[] { 1, Milestones.FEAST }, said); var L = Milestones.Of(town, Milestones.FEAST); int n = town.Lands.Open.Length - 1; Assert.AreEqual(n + " из " + n, L[0].Note); Assert.AreEqual("3 из 3", L[1].Note); StringAssert.Contains("состоялся", Milestones.Title(Milestones.FEAST));
        }
    }
}
