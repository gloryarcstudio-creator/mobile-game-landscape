// Step U1015: the picture of a blossom and a leaf, and the cards that carry it (Core/Corollas): what climbs in the jungle, the golden trees' trumpets, the shrubs of the gardens, the cacao.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CorollasTests
    {
        const int S = Corollas.SIDE;
        static (double light, double heart, double there) At(byte[] px, double u, double v) { int o = ((int)(v * Corollas.HIGH) * S * 2 + (int)(u * S * 2)) * 4; return (px[o] / 255.0, px[o + 1] / 255.0, px[o + 3] / 255.0); }

        [Test]
        public void ThePictureShowsABlossomAndALeaf()
        {
            var px = Corollas.Picture(); Assert.AreEqual(S * 2 * Corollas.HIGH * 4, px.Length); Corollas.Blossom(0, 0, out double u, out double v); Assert.AreEqual(1, At(px, u, v).there); Assert.Greater(At(px, u, v).heart, .9, "the throat");
            for (int k = 0; k < 24; k++) { Corollas.Blossom(.5 * Math.Cos(k * .2618), .5 * Math.Sin(k * .2618), out u, out v); var p = At(px, u, v); Assert.AreEqual(1, p.there, .01, "petals all round"); Assert.Less(p.heart, .05); Assert.That(p.light, Is.InRange(.25, .95)); }
            for (int k = 0; k < 4; k++) { Corollas.Blossom(k % 2 * 2 - 1, k / 2 * 2 - 1, out u, out v); Assert.AreEqual(0, At(px, u, v).there, "nothing in the corners"); }
            for (int k = 1; k < 10; k++) { Corollas.Leaf(0, k * .1, out u, out v); var rib = At(px, u, v); Assert.AreEqual(1, rib.there, .01); Assert.AreEqual(0, rib.heart); Corollas.Leaf(.28, k * .1, out u, out v); if (k < 8) Assert.Less(At(px, u, v).light, rib.light, "the rib is paler than the blade"); Corollas.Leaf(.95, k * .1, out u, out v); Assert.AreEqual(0, At(px, u, v).there, "narrower than its card"); }
            // the edge of the whole is empty, and the two do not touch: a coarser copy of the picture mixes nothing in
            for (int k = 0; k < S; k++) { Assert.AreEqual(0, px[(k * S * 2 + 0) * 4 + 3]); Assert.AreEqual(0, px[(k * S * 2 + S * 2 - 1) * 4 + 3]); Assert.AreEqual(0, px[(k * S * 2 + S) * 4 + 3]); }
            foreach (int half in new[] { 0, 1 }) { double full = 0; for (int j = 0; j < S; j++) for (int i = 0; i < S; i++) full += px[(j * S * 2 + half * S + i) * 4 + 3] / 255.0; Assert.That(full / (S * S), Is.InRange(.35, .75), "how much of the card is left"); }
        }

        [Test]
        public void TheGoldenTreesTrumpetsAreAsWideAsThePagesAndCostLittle()
        {
            Corollas.Bunch(out var pos, out var nor, out var col, out var uv, out var tri); int n = pos.Count / 3; Assert.AreEqual(n * 3, nor.Count); Assert.AreEqual(n * 3, col.Count); Assert.AreEqual(n * 2, uv.Count, "every corner has its place in the picture"); Assert.Less(tri.Count / 3, 60, "two hundred and fifty of them are in bloom at once"); Assert.IsTrue(tri.All(k => k >= 0 && k < n)); Assert.IsTrue(uv.Where((_, k) => k % 2 == 0).All(x => x >= 0 && x <= .5), "all are blossoms"); Assert.IsFalse(pos.Concat(nor).Any(double.IsNaN));
            var m = BuildingMesh.Heads(UnityEngine.Resources.Load<UnityEngine.TextAsset>("TerraMir/critters").bytes).First(b => b.Type == Blooms.IPE);
            for (int i = 0; i < 3; i++) { double wide = Enumerable.Range(0, n).Max(k => pos[k * 3 + i]) - Enumerable.Range(0, n).Min(k => pos[k * 3 + i]), was = Enumerable.Range(0, m.N).Max(k => m.Pos[k * 3 + i]) - Enumerable.Range(0, m.N).Min(k => m.Pos[k * 3 + i]); Assert.That(wide / was, Is.InRange(.8, 2.1), "axis " + i); }
        }

        [TestCase("hibiscus", true)]
        [TestCase("bougainvillea", true)]
        [TestCase("lavender", false)]
        public void TheShrubsOfTheGardensWearIt(string kind, bool wears)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); var twig = new List<float>(); Assert.IsTrue(Shrubs.Make(kind, p, n, c, t, twig)); Assert.AreEqual(p.Count, twig.Count); var cards = Enumerable.Range(0, twig.Count / 3).Where(k => twig[k * 3 + 2] > 0).ToList();
            Assert.AreEqual(wears, cards.Count > 0); if (!wears) return; Assert.IsTrue(cards.All(k => twig[k * 3 + 2] == Corollas.CARD)); Assert.Greater(cards.Count(k => twig[k * 3] < .5f), 50, "blossoms"); Assert.Greater(cards.Count(k => twig[k * 3] > .5f), 300, "leaves");
            for (int k = 0; k < t.Count; k += 3) { bool a = twig[t[k] * 3 + 2] > 0, b = twig[t[k + 1] * 3 + 2] > 0, d = twig[t[k + 2] * 3 + 2] > 0; Assert.IsTrue(a == b && b == d, "a face is of one kind"); }
            // no red stars on dark green: that looked like Christmas
            foreach (int k in cards.Where(k => twig[k * 3] < .5f)) Assert.Greater(c[k * 3 + 1] + c[k * 3 + 2], c[k * 3] * .4, "a blossom is not plain red");
        }

        [Test]
        public void TheCacaosLeavesWearIt()
        {
            foreach (bool far in new[] { false, true }) { var m = LandBushes.Make(LandBushes.JUNGLE, far); Assert.Greater(Enumerable.Range(0, m.n).Count(k => m.twig[k * 3 + 2] == Corollas.CARD && m.twig[k * 3] > .5f), 100); Assert.Greater(Enumerable.Range(0, m.n).Count(k => m.twig[k * 3 + 2] == 0), 20, "wood and pods"); }
            foreach (string kind in LandBushes.Kinds) { var m = LandBushes.Make(kind, true); if (!kind.StartsWith("jungle")) Assert.IsFalse(Enumerable.Range(0, m.n).Any(k => m.twig[k * 3 + 2] == Corollas.CARD), kind + ": from afar whole leaves"); }
        }
    }
}
