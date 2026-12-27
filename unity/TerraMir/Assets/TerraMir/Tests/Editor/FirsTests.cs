using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U756: conifers with boughs in layers (Core/Firs)
    public class FirsTests
    {
        [Test]
        public void TheyAreAsLargeAsTheExportedOnesAndNoHeavier()
        {
            var all = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes;
            foreach (string kind in new[] { "fir", "rock", "snow" })
                foreach (bool far in new[] { false, true })
                {
                    Assert.IsTrue(Firs.Is(kind)); var was = all.First(q => q.name == kind + (far ? "__lod" : "")); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Firs.Make(kind, far, p, n, c, t);
                    Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count, was.idx.Length * (kind == "snow" ? 1.45 : 1), kind);      // step U960: the snow on its boughs lies on them as a thing of its own
                    foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                    double Lo(int i) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]); double Hi(int i) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]);
                    Assert.AreEqual(Enumerable.Range(0, was.n).Max(k => was.pos[k * 3 + 1]), Hi(1), .02, kind); Assert.Less(Lo(1), 0);
                    foreach (int i in new[] { 0, 2 }) Assert.AreEqual(Enumerable.Range(0, was.n).Max(k => was.pos[k * 3 + i]) - Enumerable.Range(0, was.n).Min(k => was.pos[k * 3 + i]), Hi(i) - Lo(i), .22, kind + " " + i);
                }
            Assert.IsFalse(Firs.Is("birch"));
        }

        [Test]
        public void OnlyTheOnesInTheSnowCarrySnow()
        {
            int White(string kind) { var c = new List<double>(); Firs.Make(kind, false, new List<double>(), new List<double>(), c, new List<int>()); return Enumerable.Range(0, c.Count / 3).Count(k => c[k * 3] > .5); }
            Assert.AreEqual(0, White("fir")); Assert.AreEqual(0, White("rock")); Assert.Greater(White("snow"), 60);
        }

        // step U960: white and green meet at an edge; where one ran out into the other the whole wood was mint
        [Test]
        public void TheSnowHasAnEdge()
        {
            foreach (bool far in new[] { false, true })
            {
                var p = new List<double>(); var c = new List<double>(); var t = new List<int>(); Firs.Make("snow", far, p, new List<double>(), c, t); bool White(int k) => c[k * 3] > .5; bool Green(int k) => c[k * 3 + 1] > c[k * 3] * 1.8; int snow = 0, boughs = 0, mixed = 0;
                for (int k = 0; k + 2 < t.Count; k += 3) { int w = (White(t[k]) ? 1 : 0) + (White(t[k + 1]) ? 1 : 0) + (White(t[k + 2]) ? 1 : 0); if (w == 3) snow++; else if (w > 0) mixed++; else if (Green(t[k])) boughs++; } Assert.Greater(snow, 130); Assert.Greater(boughs, 150); Assert.LessOrEqual(mixed, 5, "the leader alone");
            }
        }

        // step U1000: boughs of needles (Core/Needles)
        [TestCase("fir")] [TestCase("rock")] [TestCase("snow")]
        public void TheirBoughsAreCardsWithNeedles(string kind)
        {
            var old = new List<double>(); Firs.Make(kind, false, old, new List<double>(), new List<double>(), new List<int>()); int before = 0;
            foreach (bool far in new[] { false, true })
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); var twig = new List<float>(); Firs.Make(kind, far, p, n, c, t, twig); int all = p.Count / 3, cards = 0; Assert.AreEqual(p.Count, twig.Count); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count);
                foreach (int k in t) Assert.IsTrue(k >= 0 && k < all); foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                for (int k = 0; k < all; k++) { float z = twig[k * 3 + 2]; if (z == 0 || z == Barks.CARD) continue; cards++; Assert.AreEqual((float)(kind == "snow" ? Needles.COLD : Needles.CARD), z); Assert.That(twig[k * 3], Is.InRange(0f, 1f)); Assert.That(twig[k * 3 + 1], Is.InRange(0f, 1f)); }
                Assert.Greater(cards, all / 2); var wood = Enumerable.Range(0, all).Where(k => twig[k * 3 + 2] == Barks.CARD).ToArray(); Assert.That(wood.Length, far ? Is.InRange(12, 24) : Is.InRange(60, 100), "its trunk wears bark"); Assert.IsTrue(wood.All(k => p[k * 3 + 1] < .46 && TerraMath.JsHypot(p[k * 3], p[k * 3 + 2]) < .24)); if (!far) Assert.Greater(wood.Max(k => TerraMath.JsHypot(p[k * 3], p[k * 3 + 2])), .15, "roots"); for (int k = 0; k + 2 < t.Count; k += 3) Assert.IsTrue(twig[t[k] * 3 + 2] == twig[t[k + 1] * 3 + 2] && twig[t[k] * 3 + 2] == twig[t[k + 2] * 3 + 2], "no face runs from a card to the bark");
                double Hi(List<double> l, int i) => Enumerable.Range(0, l.Count / 3).Max(k => l[k * 3 + i]); Assert.AreEqual(Hi(old, 1), Hi(p, 1), .02); double ribs = 0; for (int k = 0; k < all; k++) if (twig[k * 3 + 2] != 0 && twig[k * 3 + 2] != Barks.CARD && twig[k * 3] == .5f) ribs = System.Math.Max(ribs, p[k * 3]); Assert.AreEqual(Hi(old, 0), ribs, .12, "as wide as before"); if (far) Assert.Less(t.Count, before * .75); else { before = t.Count; Assert.Less(before / 3, 1250); }
            }
        }

        [Test]
        public void ThePictureOfTheBough()
        {
            var px = Needles.Picture(); int w = Needles.WIDE, h = Needles.HIGH; Assert.AreEqual(w * h * 4, px.Length); int A(int x, int y) => px[(y * w + x) * 4 + 3]; int G(int x, int y) => px[(y * w + x) * 4 + 1];
            for (int x = 0; x < w; x++) { Assert.AreEqual(0, A(x, 0)); Assert.AreEqual(0, A(x, h - 1)); } for (int y = 0; y < h; y++) { Assert.AreEqual(0, A(0, y)); Assert.AreEqual(0, A(w - 1, y)); }
            for (int y = 4; y < h * 9 / 10; y++) Assert.Greater(A(w / 2, y), 200, "its rib " + y); int there = 0, snow = 0, bare = 0; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) if (A(x, y) > 107) { there++; if (G(x, y) > 127) snow++; else bare++; }
            Assert.That((double)there / (w * h), Is.InRange(.35, .75)); Assert.That((double)snow / there, Is.InRange(.40, .80)); Assert.Greater(bare, 2000); for (int x = 0; x < w; x++) Assert.AreEqual(0, G(x, h * 9 / 10), "no snow on the tip"); CollectionAssert.AreEqual(px, Needles.Picture());
        }
    }
}
