// The sheet «С возвращением» (step U710): what the clocks have finished while the game was closed.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class AwayTests
    {
        Construction town; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))) { NowSeconds = () => now }; now = 1000000; town.Campaign.Stage = 1;
        }
        Building Site(string kind, long since) { var b = new Building { T = kind, I = 10, J = 10, BuildSince = since }; town.List.Add(b); return b; }

        [Test]
        public void TellsWhatIsReadyAndWhatGoesOn()
        {
            Assert.IsNull(Away.Of(town, 0, 99999), "nothing to tell"); var house = Site("house", now); var store = Site("store", now); var idle = Site("farm", 0); int a = town.LeftSeconds(house), b = town.LeftSeconds(store); Assert.Greater(a, 0); Assert.Greater(b, 0);
            Assert.IsNull(Away.Of(town, 0, 99999), "only building sites at work: the card tells of them"); now += System.Math.Min(a, b); var w = Away.Of(town, 0, System.Math.Max(Away.LEAST, System.Math.Min(a, b))); Assert.IsNotNull(w); Assert.AreEqual(a == b ? 2 : 1, w.Built.Count); Assert.AreEqual(2, w.Built.Count + w.Going.Count); CollectionAssert.DoesNotContain(w.Going, idle);
            Assert.IsNull(Away.Of(town, 0, Away.LEAST - 1), "a short break"); town.TickClocks(); Assert.IsTrue(w.Built.TrueForAll(q => q.Done), "the list is made before the clocks are settled");
        }

        [Test]
        public void CoinsAndAShoreAreWorthTelling()
        {
            Assert.AreEqual(3, Away.Of(town, 3, 7200).Land); var b = Site("songcourt", 0); b.Done = true; b.VenueSince = now - 150; var w = Away.Of(town, 0, 7200); Assert.IsNotNull(w); Assert.AreEqual(0, w.Built.Count); Assert.AreEqual(7200, w.Gone);
            town.Campaign.CollectAll(); Assert.IsNull(Away.Of(town, 0, 7200));
        }

        [Test]
        public void TheTimeInWords()
        {
            Assert.AreEqual("Прошло 3 ч 45 мин", Away.Text(13500)); Assert.AreEqual("Прошло 1 день", Away.Text(90000)); Assert.AreEqual("Прошло 2 дня", Away.Text(2 * 86400)); Assert.AreEqual("Прошло 5 дней", Away.Text(5 * 86400 + 100)); Assert.AreEqual("Прошло 12 дней", Away.Text(12 * 86400)); Assert.AreEqual("Прошло 21 день", Away.Text(21 * 86400));
        }
    }
}
