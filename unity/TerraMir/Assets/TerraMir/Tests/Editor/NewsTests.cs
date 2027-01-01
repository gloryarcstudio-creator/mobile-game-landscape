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

        // step U1254: what the settlement tells by itself waits while the player is in a game
        static News.Item Town(string text, float seconds = 5) => new News.Item { Text = text, Self = true, Seconds = seconds };
        [Test]
        public void TheSettlementWaitsForTheEndOfAGame()
        {
            var news = new News(); news.Add(Town("письмо")); Assert.IsTrue(news.Any); Assert.IsFalse(news.Next(0, out _, true), "not in the middle of a game"); news.Add(Own("колец: 3")); news.Add(Scene("лиса", 0));
            Assert.IsTrue(news.Next(1, out var item, true)); Assert.AreEqual("колец: 3", item.Text, "what the game says comes at once"); Assert.IsFalse(news.Next(1, out _, true)); Assert.AreEqual(1, news.Waits);
            Assert.IsTrue(news.Next(400, out item)); Assert.AreEqual("письмо", item.Text, "however long the game was"); Assert.AreEqual(5, item.Seconds); Assert.IsFalse(news.Next(400, out _), "the fox has gone"); Assert.IsFalse(news.Any);
        }

        [Test]
        public void ManyThatWaitedAreToldQuickly()
        {
            var news = new News(); for (int k = 0; k < 9; k++) news.Add(Town("весть " + k)); news.Add(Town("весть 8")); Assert.AreEqual(News.OWN, news.Waits); Assert.IsFalse(news.Next(0, out _, true)); int n = 0;
            while (news.Next(0, out var item)) { Assert.AreEqual("весть " + (9 - News.OWN + n++), item.Text); Assert.AreEqual(News.SHORT, item.Seconds, "each of them"); } Assert.AreEqual(News.OWN, n);
            news.Add(Town("одна")); Assert.IsTrue(news.Next(0, out var last)); Assert.AreEqual(5, last.Seconds, "one alone stands as long as it likes"); news.Add(Town("Достроено: склад")); news.Drop("склад"); Assert.IsFalse(news.Any);
        }
    }
}
