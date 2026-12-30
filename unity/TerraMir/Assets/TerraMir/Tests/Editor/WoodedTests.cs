using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1118: the trees and boughs of the scenes wear bark and sprigs (Core/Greenery, Core/Haunts, Core/Perches)
    public class WoodedTests
    {
        sealed class Made { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public Greenery Twigs; }
        static Made Of(string type, bool living) { var r = new Made(); if (living) { r.Twigs = new Greenery(); Leafage.Listen(r.Twigs); } Assert.IsTrue(Herds.Shape(type, r.P, r.N, r.C, r.T), type); if (living) Leafage.Refine(r.P, r.N, r.C, r.T, r.Twigs); return r; }
        static List<string> Types() => Herds.Names.Where(Herds.Wooded).ToList();
        static double[] Box(params List<double>[] of) { var b = new[] { 9.0, 9, 9, -9, -9, -9 }; foreach (var p in of) for (int k = 0; k < p.Count; k++) { b[k % 3] = Math.Min(b[k % 3], p[k]); b[3 + k % 3] = Math.Max(b[3 + k % 3], p[k]); } return b; }

        [Test]
        public void EachOfThemHasBark()
        {
            Assert.AreEqual(10, Types().Count); foreach (string type in Types())
            {
                var g = Of(type, true).Twigs; int n = g.Pos.Count / 3; Assert.IsTrue(g.Any, type); Assert.Greater(g.Bark.At.Count, 60, type); Assert.AreEqual(n, g.Nor.Count / 3, type); Assert.AreEqual(n, g.Col.Count / 3, type);
                CollectionAssert.AreEquivalent(Enumerable.Range(0, n), g.Bark.At.Concat(g.Card.At).Concat(g.Hearts), type + ": every corner is of wood, of leaves or of the heart under them"); Assert.IsFalse(g.Pos.Concat(g.Nor).Concat(g.Col).Concat(g.Bark.U).Concat(g.Bark.V).Any(x => double.IsNaN(x) || double.IsInfinity(x)), type);
                Assert.IsTrue(g.Tri.All(k => k >= 0 && k < n), type); for (int k = 0; k < n; k++) Assert.AreEqual(1, Math.Sqrt(g.Nor[k * 3] * g.Nor[k * 3] + g.Nor[k * 3 + 1] * g.Nor[k * 3 + 1] + g.Nor[k * 3 + 2] * g.Nor[k * 3 + 2]), .02, type); Assert.IsTrue(g.Card.V.All(v => v > .49 && v <= 1), type);
            }
        }

        // whoever sits on them, hangs from them or climbs them finds them where they were
        [Test]
        public void TheyAreAsLargeAsBefore()
        {
            foreach (string type in Types())
            {
                var was = Of(type, false); var now = Of(type, true); var a = Box(was.P); var b = Box(now.P, now.Twigs.Pos); for (int i = 0; i < 6; i++) Assert.AreEqual(a[i], b[i], .11, type + " side " + i);
                Assert.Less((now.T.Count + now.Twigs.Tri.Count) / 3, 7000, type);
            }
        }

        [Test]
        public void WithoutTwigsTheyAreThePlainOnes()
        {
            foreach (string type in Types()) { var a = Of(type, false); Of(type, true); var b = Of(type, false); CollectionAssert.AreEqual(a.P, b.P, type); CollectionAssert.AreEqual(a.C, b.C, type); CollectionAssert.AreEqual(a.T, b.T, type); }
        }

        [Test]
        public void TheBaobabHasItsFruitAndACrownAllRound()
        {
            var now = Of("bao_tree", true); Assert.Greater(now.T.Count, 0, "the fruit"); var g = now.Twigs; int[] side = new int[8]; foreach (int k in g.Card.At) side[(int)((Math.Atan2(g.Pos[k * 3 + 2], g.Pos[k * 3]) + Math.PI) / (2 * Math.PI) * 7.999)]++;
            Assert.IsTrue(side.All(n => n > 40), string.Join(" ", side)); foreach (int k in g.Card.At) Assert.Greater(g.Pos[k * 3 + 1], 1.0, "no leaves on the trunk");
            foreach (int k in g.Bark.At) if (g.Pos[k * 3 + 1] > .2 && g.Pos[k * 3 + 1] < .6) Assert.AreEqual(.28, Math.Sqrt(g.Pos[k * 3] * g.Pos[k * 3] + g.Pos[k * 3 + 2] * g.Pos[k * 3 + 2]), .05, "as stout as it was");
        }
    }
}
