// The sheet after the last goal: its numbers, and where the camera stands for the postcard (step U852).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class OutcomeTests
    {
        Construction town; LandShape land; Journal journal;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => 1000000 }; town.Campaign.Stage = 2;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; town.Folk.Journal = journal = new Journal(land, lands, works, town, town.Folk);
        }

        [TestCase(1, "a")] [TestCase(2, "b")] [TestCase(4, "b")] [TestCase(5, "c")] [TestCase(11, "c")] [TestCase(12, "c")] [TestCase(14, "c")] [TestCase(21, "a")] [TestCase(22, "b")] [TestCase(111, "c")] [TestCase(121, "a")] [TestCase(0, "c")]
        public void TheWordFollowsTheNumber(int n, string word) => Assert.AreEqual(word, Outcome.Word(n, "a", "b", "c"));

        [Test]
        public void OnlyWhatThereIsIsShown()
        {
            Assert.AreEqual(0, Outcome.Of(land, town, 5, journal, null).Count(t => t.N < 1)); var o = Outcome.Of(land, town, 23, journal, null); Assert.AreEqual("жителя", o[0].Words); Assert.AreEqual(23, o[0].N); Assert.IsFalse(o.Exists(t => t.Words.StartsWith("наход")), "nothing has been found"); Assert.AreEqual("в игре", o[o.Count - 1].Words);
            journal.Finds[1] = 6; o = Outcome.Of(land, town, 23, journal, null); var find = o.Find(t => t.Words == "находки"); Assert.AreEqual(2, find.N); Assert.AreEqual("%11", find.Picture, "the first of them");
            int before = o.Find(t => t.Words.StartsWith("клет")).N; int c = Enumerable.Range(0, land.N).First(k => land.Heights[k] == town.Lands.BaseH[k] && land.Heights[k] == 3); land.Heights[c]++; Assert.AreEqual(before + 1, Outcome.Of(land, town, 23, journal, null).Find(t => t.Words.StartsWith("клет")).N);
        }

        [Test]
        public void UpToEightTilesLieInTwoRows()
        {
            for (int n = 1; n <= 8; n++) { int a = Outcome.Across(n); Assert.LessOrEqual(a, 4); Assert.LessOrEqual((n + a - 1) / a, 2); }
        }

        [Test]
        public void TheCameraLooksAtTheMiddleOfTheHouses()
        {
            var h = town.Hall; double hx = h.I + 1, hz = h.J + 1; var all = town.List.ToList(); town.List.Clear(); Assert.AreEqual((hx, hz, Outcome.NEAR), Outcome.Middle(town, hx, hz)); town.List.Add(h); var one = Outcome.Middle(town, hx, hz); Assert.AreEqual((hx, hz, Outcome.NEAR), one);
            foreach (int far in new[] { 4, 10, 16 }) { town.List.Add(new Building { T = "house", I = h.I + far, J = h.J, Done = true, Prog = 1 }); town.List.Add(new Building { T = "house", I = h.I - far, J = h.J, Done = true, Prog = 1 }); }
            var wide = Outcome.Middle(town, hx, hz); Assert.AreEqual(hx, wide.X, 1e-9); Assert.AreEqual(hz, wide.Z, 1e-9); Assert.Greater(wide.Dist, one.Dist); Assert.LessOrEqual(wide.Dist, Outcome.FAR);
            town.List.Add(new Building { T = "house", I = h.I + 40, J = h.J, Done = true, Prog = 1 }); town.List.Add(new Building { T = "house", I = h.I + 3, J = h.J + 9 }); Assert.AreEqual(wide, Outcome.Middle(town, hx, hz), "another land and a site do not count"); town.List.Clear(); town.List.AddRange(all);
        }

        [Test]
        public void TheCampaignHasItsFinaleWithoutTheFishers()
        {
            int called = 0; journal.Finished += () => called++; town.Folk.Bay = new Bay(land, town, new Stock()) { Folk = town.Folk }; Assert.AreEqual(0, town.Folk.Bay.Deliveries);
            for (int k = 0; k < journal.Goals.Length - 1; k++) journal.GDone[k] = true; journal.Ready = true; journal.Check(); Assert.AreEqual(0, called); journal.GDone[journal.Goals.Length - 1] = true; journal.Check(); journal.Check(); Assert.AreEqual(1, called, "once");
            called = 0; journal.LastGoal = -1; journal.Check(); Assert.AreEqual(0, called, "a loaded game does not tell it again");
        }
    }
}
