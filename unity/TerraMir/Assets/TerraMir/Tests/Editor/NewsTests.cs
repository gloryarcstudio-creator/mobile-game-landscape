// Messages that wait (step U839): the settlement's own go first and are not pushed out by the scenes of the valley.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class NewsTests
    {
        static News.Item Own(string text) => new News.Item { Text = text, Seconds = 3 };
        static News.Item Scene(string text, double at) => new News.Item { Text = text, Scene = true, At = at, Seconds = 3 };

        [Test]
        public void TheSettlementSpeaksFirst()
        {
            var news = new News(); Assert.IsFalse(news.Any); news.Add(Scene("лиса", 1)); Assert.IsFalse(news.OwnWaits); news.Add(Own("дом готов")); for (int k = 0; k < 20; k++) news.Add(Scene("сценка " + k, 2)); Assert.IsTrue(news.OwnWaits);
            Assert.IsTrue(news.Next(3, out var first)); Assert.AreEqual("дом готов", first.Text); Assert.IsFalse(news.OwnWaits);
            for (int k = 17; k < 20; k++) { Assert.IsTrue(news.Next(3, out var next)); Assert.AreEqual("сценка " + k, next.Text, "the last three"); } Assert.IsFalse(news.Next(3, out _)); Assert.IsFalse(news.Any);
        }

        [Test]
        public void ASceneThatHasPassedIsNotTold()
        {
            var news = new News(); news.Add(Scene("старая", 0)); news.Add(Scene("новая", 10)); Assert.IsTrue(news.Next(News.PASSES + 5, out var item)); Assert.AreEqual("новая", item.Text); Assert.IsFalse(news.Next(100, out _));
            news.Add(Own("подождёт")); Assert.IsTrue(news.Next(1000, out item)); Assert.AreEqual("подождёт", item.Text, "a building stays built");
        }

        [Test]
        public void TheSameIsNotSaidTwiceAndTheListIsShort()
        {
            var news = new News(); news.Add(Own("склад полон")); news.Add(Own("склад полон")); Assert.IsTrue(news.Next(0, out _)); Assert.IsFalse(news.Any); for (int k = 0; k < 30; k++) news.Add(Own("весть " + k)); int n = 0; while (news.Next(0, out var item)) { Assert.AreEqual("весть " + (30 - News.OWN + n), item.Text); n++; } Assert.AreEqual(News.OWN, n);
        }
    }
}
