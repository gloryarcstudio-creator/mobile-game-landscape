// The rows of the «Поселение» tab (step U706) ask for what IslandCampaign itself asks for: when the last of them is done the next stage begins, not before.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CampaignAimsTests
    {
        Construction town; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => now }; now = 1000000;
            town.Folk = new Folk(land, lands, 12, 13, 74, works.Stock) { Sites = town }; town.Folk.Journal = new Journal(land, lands, works, town, town.Folk);
        }

        Building Add(string kind, bool done = true) { var b = new Building { T = kind, I = 10, J = 10, Done = done, Prog = done ? 1 : .5 }; town.List.Add(b); return b; }
        bool All() => CampaignAims.Of(town).All(a => a.Done);
        void Fill(CampaignAim a)
        {
            if (a.Kind == "time") town.Folk.Journal.PlayT = a.Need * 60; else if (a.Kind == "lands") { for (int k = 1; k <= a.Need; k++) town.Lands.Open[k] = true; }
            else if (a.Kind == "wonders") town.Campaign.Discoveries = 7; else if (a.Kind == "food") town.Stock.Food = 12; else if (a.Kind == "seals") town.Stock.Seals = 2;
            else for (int n = a.Have; n < a.Need; n++) Add(a.Kind == "venue" ? "songcourt" : a.Kind);
        }

        [Test]
        public void EveryStageBeginsWithTheLastAim()
        {
            var c = town.Campaign; town.Lands.Open[0] = true;
            for (int stage = 0; stage < 4; stage++)
            {
                Assert.AreEqual(stage, c.Stage);
                while (!All()) { c.Advance(); Assert.AreEqual(stage, c.Stage, "an aim is open: " + CampaignAims.Of(town).First(a => !a.Done).Name); Assert.AreNotEqual("", c.Missing()); Fill(CampaignAims.Of(town).First(a => !a.Done)); }
                Assert.AreEqual("", c.Missing()); int was = c.Stage; c.Advance(); Assert.AreEqual(was + 1, c.Stage);
            }
            while (!All()) { Assert.IsFalse(c.CanCelebrate); Fill(CampaignAims.Of(town).First(a => !a.Done)); }
            Assert.IsTrue(c.CanCelebrate); Assert.IsTrue(c.Celebrate()); Assert.AreEqual(0, CampaignAims.Of(town).Count);
        }

        [Test]
        public void ABuildingSiteFillsAPartOfTheBar()
        {
            town.Campaign.Stage = 1; Add("house"); Add("house"); var site = Add("house", false); var a = CampaignAims.Of(town)[0]; Assert.AreEqual("2 из 3", a.Count); Assert.AreEqual(2.5 / 3, a.Part, 1e-9); Assert.IsTrue(a.Underway); Assert.AreSame(site, a.Site); Assert.AreEqual("ждёт строителей", a.Note);
            site.BuildSince = now; StringAssert.StartsWith("строится, осталось ", CampaignAims.Of(town)[0].Note); town.List.Remove(town.List[0]); Assert.IsFalse(CampaignAims.Of(town)[0].Underway, "one more is to be placed");
            town.Stock.Wood = 0; var lumber = CampaignAims.Of(town)[1]; StringAssert.StartsWith("нужно ещё 3 ", lumber.Note); Assert.AreEqual("", lumber.Count); Add("lumber").Ruin = true; Assert.IsFalse(CampaignAims.Of(town)[1].Done, "a ruin does not count");
        }
    }
}
