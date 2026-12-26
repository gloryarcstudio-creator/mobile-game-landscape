// Step U912: the words about comfort go with what Construction gives for it.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CosinessTests
    {
        [Test]
        public void TheTwoMarks()
        {
            Assert.AreEqual("Уют 3 из 10", Cosiness.Count(3, 10)); Assert.AreEqual(.3f, Cosiness.Part(3, 10), 1e-4); StringAssert.Contains("Украшения", Cosiness.Words(3, 10));
            Assert.AreEqual("Уют 10 из 20", Cosiness.Count(10, 10)); Assert.AreEqual(.5f, Cosiness.Part(10, 10), 1e-4); StringAssert.Contains("Дальше", Cosiness.Words(10, 10)); Assert.AreEqual("Уют 19 из 20", Cosiness.Count(19, 10));
            Assert.AreEqual("Уют 259", Cosiness.Count(259, 42)); Assert.AreEqual(1f, Cosiness.Part(259, 42), 1e-4); StringAssert.Contains("Очень уютно", Cosiness.Words(259, 42));
        }

        [Test]
        public void TheMarksAreTheOnesOfTheHouses()
        {
            for (int need = 2; need < 60; need += 7) for (int has = 0; has < 140; has++)
            {
                int next = Cosiness.Next(has, need); Assert.AreEqual(has >= 2 * need, next == 0); if (next != 0) { Assert.Greater(next, has); Assert.IsTrue(next == need || next == 2 * need); } Assert.LessOrEqual(Cosiness.Words(has, need).Length, 62);
            }
        }
    }
}
