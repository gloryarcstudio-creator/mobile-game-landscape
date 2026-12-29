using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1081: what flies up when somebody digs, chops or splashes (Core/Scatter)
    public class ScatterTests
    {
        [TestCase(Scatter.EARTH, 100, 400)]
        [TestCase(Scatter.GRASS, 60, 160)]
        [TestCase(Scatter.DROP, 100, 500)]
        [TestCase(Scatter.CHIP, 30, 120)]
        public void Shapes(int kind, int least, int most)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Scatter.Shape(kind, p, n, c, t); int count = p.Count / 3; Assert.That(t.Count / 3, Is.InRange(least, most)); Assert.IsTrue(t.All(k => k >= 0 && k < count)); Assert.IsFalse(p.Concat(n).Concat(c).Any(double.IsNaN)); Assert.IsTrue(c.All(v => v > .3 && v < 1.4)); for (int k = 0; k < count; k++) Assert.AreEqual(1, Math.Sqrt(n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2]), .02);
            // about as large as the cube it takes the place of, and round its middle: it turns as it flies
            double far = Enumerable.Range(0, count).Max(k => Math.Sqrt(p[k * 3] * p[k * 3] + p[k * 3 + 1] * p[k * 3 + 1] + p[k * 3 + 2] * p[k * 3 + 2])); Assert.That(far, Is.InRange(Clods.SIZE * .6, Clods.SIZE * 1.6)); for (int i = 0; i < 3; i++) { double sum = 0; for (int k = 0; k < count; k++) sum += p[k * 3 + i]; Assert.AreEqual(0, sum / count, .060); }
        }

        [Test]
        public void EachColourHasItsKind()
        {
            CollectionAssert.AreEqual(new[] { Scatter.EARTH, Scatter.EARTH, Scatter.GRASS }, Clods.CLOD_COLS.Select(Scatter.Kind).ToArray()); CollectionAssert.AreEqual(new[] { Scatter.GRASS, Scatter.GRASS, Scatter.GRASS, Scatter.EARTH }, Clods.GRASS_COLS.Select(Scatter.Kind).ToArray()); Assert.AreEqual(Scatter.DROP, Scatter.Kind(Clods.SPLASH_COL));
            foreach (int wood in new[] { 0xd9b98a, 0xead6a6 }) Assert.AreEqual(Scatter.CHIP, Scatter.Kind(wood)); Assert.AreEqual(Scatter.EARTH, Scatter.Kind(0x6b4a30), "the spade's soil");
        }

        // the drop flies with its round end first
        [Test]
        public void ADropHasATail()
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Scatter.Shape(Scatter.DROP, p, n, c, t); double low = Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + 1]), high = Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + 1]); Assert.Greater(-low, 2 * high);
        }
    }
}
