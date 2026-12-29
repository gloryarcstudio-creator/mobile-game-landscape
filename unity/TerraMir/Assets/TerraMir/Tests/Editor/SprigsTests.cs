// Step U1018: the sprigs of leaves and the round berries of the bushes (Core/Sprigs).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SprigsTests
    {
        static byte[] px; static (double light, double there) At(double x, double t)
        {
            px ??= Corollas.Picture(); Sprigs.Place(x, t, out double u, out double v); int o = ((int)(v * Corollas.HIGH) * Corollas.ACROSS + (int)(u * Corollas.ACROSS)) * 4; Assert.AreEqual(0, px[o + 1], "no yellow throat among leaves"); return (px[o] / 255.0, px[o + 3] / 255.0);
        }

        [Test]
        public void ThePictureShowsLeavesOnATwig()
        {
            Assert.AreEqual(1, At(0, .3).there, .01, "the twig"); Assert.AreEqual(1, At(0, .9).there, .01, "the last leaf"); foreach (double x in new[] { -.97, .97 }) foreach (double t in new[] { .01, .5, .99 }) Assert.AreEqual(0, At(x, t).there, .01, "nothing at the edge");
            double all = 0, light = 0, least = 1, most = 0; int n = 0; for (int j = 0; j < 40; j++) for (int i = 0; i < 80; i++) { var p = At((j + .5) / 20 - 1, (i + .5) / 80); all += p.there; if (p.there < .99) continue; light += p.light; n++; least = Math.Min(least, p.light); most = Math.Max(most, p.light); }
            Assert.That(all / 3200, Is.InRange(.40, .75), "how much of the card is left"); Assert.That(light / n, Is.InRange(.40, .65)); Assert.Greater(most - least, .3, "ribs and shade");
            for (int k = 0; k < Corollas.ACROSS; k++) { int row = Corollas.SIDE; Assert.AreEqual(0, px[(row * Corollas.ACROSS + k) * 4 + 3], "it does not touch the blossom and the leaf below it"); }
        }

        static IEnumerable<MeshData> Bushes()
        {
            var grove = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; var full = grove.First(m => m.name == BerryBush.FULL); yield return BerryBush.Make(full, BerryBush.Ways(full), false); yield return BerryBush.Make(grove.First(m => m.name == BerryBush.BARE), null, false);
            foreach (string kind in LandBushes.Kinds) if (!kind.StartsWith("jungle")) yield return LandBushes.Make(kind, false);
        }

        [Test]
        public void EveryBushIsCoveredWithThem()
        {
            foreach (var m in Bushes())
            {
                int[] of = Enumerable.Range(0, m.n).Where(k => m.twig[k * 3 + 2] == Corollas.CARD).ToArray(); Assert.Greater(of.Length / 6, 100, m.name); Assert.IsTrue(of.All(k => m.twig[k * 3 + 1] > .5f && m.twig[k * 3 + 1] < 1 && m.twig[k * 3] > 0 && m.twig[k * 3] < 1), "the upper half of the picture"); Assert.Less(m.idx.Length / 3, 3000, m.name);
                for (int side = 0; side < 6; side++) { double a = side * Math.PI / 3; Assert.Greater(of.Count(k => m.pos[k * 3] * Math.Cos(a) + m.pos[k * 3 + 2] * Math.Sin(a) > .12), 60, m.name + " on every side"); }
            }
        }

        // step U1019: the crowns of the trees: a sprig where each paper tuft was, all else as it was
        [TestCase("meadow")]
        [TestCase("birch")]
        [TestCase("blossom")]
        [TestCase("jungle")]
        public void ACrownWearsThemInPlaceOfItsTufts(string name)
        {
            var d = Barks.Wear(MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(x => x.name == name), false); var m = Sprigs.Crown(d); int Of(MeshData x, float number) => Enumerable.Range(0, x.n).Count(k => x.twig[k * 3 + 2] == number); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.IsTrue(m.idx.All(k => k >= 0 && k < m.n)); Assert.IsTrue(m.pos.Concat(m.nor).Concat(m.col).All(v => !float.IsNaN(v)));
            int cards = Of(m, Corollas.CARD); Assert.Greater(cards / 6, 60, "sprigs"); Assert.AreEqual(Of(d, Barks.CARD), Of(m, Barks.CARD), "the wood stays"); Assert.Greater(Of(m, 3), 300, "the crown stays"); Assert.Less(Of(m, 3), Of(d, 3) - 300, "the tufts are gone"); Assert.Less(m.idx.Length, d.idx.Length, "no more faces than before");
            double Far(MeshData x, float a, float b, Func<int, double> of) => Enumerable.Range(0, x.n).Where(k => x.twig[k * 3 + 2] == a || x.twig[k * 3 + 2] == b).Max(of); Assert.AreEqual(Far(d, 3, 3, k => d.pos[k * 3 + 1]), Far(m, 3, Corollas.CARD, k => m.pos[k * 3 + 1]), .13, "as high"); Assert.AreEqual(Far(d, 3, 3, k => TerraMath.JsHypot(d.pos[k * 3], d.pos[k * 3 + 2])), Far(m, 3, Corollas.CARD, k => TerraMath.JsHypot(m.pos[k * 3], m.pos[k * 3 + 2])), .15, "as wide");
            // it is as green (or as pink) as the crown under it
            double[] Mean(float number) { var c = new double[3]; int n = 0; for (int k = 0; k < m.n; k++) if (m.twig[k * 3 + 2] == number) { n++; for (int i = 0; i < 3; i++) c[i] += m.col[k * 3 + i]; } return c.Select(v => v / n).ToArray(); } var leaf = Mean(Corollas.CARD); var crown = Mean(3); for (int i = 0; i < 3; i++) Assert.AreEqual(crown[i], leaf[i], .09, "colour " + i);
        }

        // step U1109: before, the tufts left the most of the crown a bare ball
        [TestCase("meadow")]
        [TestCase("birch")]
        [TestCase("blossom")]
        [TestCase("jungle")]
        public void NoPlaceOfACrownIsBare(string name)
        {
            var m = Sprigs.Crown(Barks.Wear(MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(x => x.name == name), false)); double[] P(int k) => new double[] { m.pos[k * 3], m.pos[k * 3 + 1], m.pos[k * 3 + 2] };
            var sprigs = Enumerable.Range(0, m.n).Where(k => m.twig[k * 3 + 2] == Corollas.CARD).Select(P).ToArray(); Assert.AreEqual(0, sprigs.Length % 6); int bare = 0, all = 0;
            for (int t = 0; t + 2 < m.idx.Length; t += 3)
            {
                if (m.twig[m.idx[t] * 3 + 2] != 3) continue; double[] a = P(m.idx[t]), b = P(m.idx[t + 1]), c = P(m.idx[t + 2]); var mid = new double[3]; for (int q = 0; q < 3; q++) mid[q] = (a[q] + b[q] + c[q]) / 3;
                all++; if (sprigs.Min(s => TerraMath.JsHypot(TerraMath.JsHypot(s[0] - mid[0], s[1] - mid[1]), s[2] - mid[2])) > .17) bare++;
            }
            Assert.Greater(all, 900); Assert.Less(bare, all / 50, "bare places");
            // and most of them stand out of it: the end of a sprig is further from the middle of the crown than its foot
            double[] heart = new double[3]; int n = 0; for (int k = 0; k < m.n; k++) if (m.twig[k * 3 + 2] == 3) { n++; for (int q = 0; q < 3; q++) heart[q] += m.pos[k * 3 + q]; } for (int q = 0; q < 3; q++) heart[q] /= n;
            double Off(int k) => TerraMath.JsHypot(TerraMath.JsHypot((sprigs[k][0] + sprigs[k + 1][0]) / 2 - heart[0], (sprigs[k][1] + sprigs[k + 1][1]) / 2 - heart[1]), (sprigs[k][2] + sprigs[k + 1][2]) / 2 - heart[2]); int some = sprigs.Length / 6, up = Enumerable.Range(0, some).Count(k => Off(k * 6 + 4) > Off(k * 6)); Assert.Greater(up, some * 9 / 10);
        }

        [Test]
        public void TheApplesAreNotUnderTheLeaves()
        {
            var bloom = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(x => x.name == "blossom"); var ripe = Orchard.Ripe(bloom, Orchard.Places(bloom), false); var m = Sprigs.Crown(Barks.Wear(ripe, false)); double low = 9; for (int k = 0; k < m.n; k++) if (m.twig[k * 3 + 2] == 3) low = Math.Min(low, m.pos[k * 3 + 1]);
            var fruit = Enumerable.Range(0, m.n).Where(k => m.twig[k * 3 + 2] == 0 && m.col[k * 3] > m.col[k * 3 + 1] * 2 && m.pos[k * 3 + 1] > low + .1).ToArray(); Assert.Greater(fruit.Length, 100);
            for (int k = 0; k < m.n; k++) if (m.twig[k * 3 + 2] == Corollas.CARD) foreach (int f in fruit) { double x = m.pos[k * 3] - m.pos[f * 3], y = m.pos[k * 3 + 1] - m.pos[f * 3 + 1], z = m.pos[k * 3 + 2] - m.pos[f * 3 + 2]; if (x * x + y * y + z * z < .012 * .012) Assert.Fail("a leaf in the apple at " + m.pos[f * 3 + 1]); }
        }

        [Test]
        public void WhatHasNoTuftsStaysAsItIs()
        {
            var grove = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; var fir = grove.First(x => x.name == "fir"); Assert.AreSame(fir, Sprigs.Crown(fir)); var once = Sprigs.Crown(grove.First(x => x.name == "meadow")); Assert.AreSame(once, Sprigs.Crown(once));
        }

        [Test]
        public void TheSageWearsNarrowOnes()
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); var twig = new List<float>(); Assert.IsTrue(Shrubs.Make("sageGarden", p, n, c, t, twig)); Assert.Greater(Enumerable.Range(0, twig.Count / 3).Count(k => twig[k * 3 + 2] == Corollas.CARD && twig[k * 3 + 1] > .5f), 500); Assert.IsTrue(twig.All(v => v <= Corollas.CARD));
        }

        // the four corners of a berry lie in one place, and the shader draws them apart by the size that is in the number
        [Test]
        public void ABerryIsOneCard()
        {
            foreach (var m in Bushes())
            {
                var fruit = Enumerable.Range(0, m.n).Where(k => m.twig[k * 3 + 2] > 8.5f).ToArray(); if (m.name.EndsWith("Empty")) { Assert.IsEmpty(fruit, m.name); continue; } Assert.AreEqual(0, fruit.Length % 4); Assert.Greater(fruit.Length / 4, 45, m.name);
                for (int q = 0; q < fruit.Length; q += 4)
                {
                    var four = fruit.Skip(q).Take(4).ToArray(); float number = m.twig[four[0] * 3 + 2]; double size = number - Math.Floor(number); Assert.That(size, Is.InRange(.012, .045), m.name); Assert.AreEqual(m.name.StartsWith("rock") ? Sprigs.LONG : Sprigs.BERRY, (float)Math.Floor(number)); Assert.AreEqual(4, four.Select(k => (m.twig[k * 3], m.twig[k * 3 + 1])).Distinct().Count());
                    foreach (int k in four) { Assert.AreEqual(number, m.twig[k * 3 + 2]); Assert.AreEqual(1, Math.Abs(m.twig[k * 3])); Assert.AreEqual(1, Math.Abs(m.twig[k * 3 + 1])); for (int i = 0; i < 3; i++) Assert.AreEqual(m.pos[four[0] * 3 + i], m.pos[k * 3 + i]); }
                }
                var drawn = new HashSet<int>(m.idx); Assert.IsTrue(fruit.All(drawn.Contains), "a face without a surface is drawn all the same");
            }
        }
    }
}
