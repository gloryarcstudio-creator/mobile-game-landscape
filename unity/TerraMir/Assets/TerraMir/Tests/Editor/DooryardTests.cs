using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1026: the washing line, the bunting, the kennel and the bird table (Core/Dooryard)
    public class DooryardTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public IEnumerable<double[]> At() { for (int k = 0; k < P.Count; k += 3) yield return new[] { P[k], P[k + 1], P[k + 2] }; } }
        static Shape Of(string type)
        {
            var b = ALL.First(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type); Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_34", 0, 11500)] [TestCase("dec_36", 0, 6000)] [TestCase("dec_38", 180, 3600)] [TestCase("dec_41", 288, 5200)]
        public void Shapes(string type, int stays, int most)
        {
            var s = Of(type); Assert.AreEqual(stays, s.Rest.Count, "what is left of the page's"); int n = s.P.Count / 3; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < n); foreach (double v in s.P.Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v)); Assert.That(s.T.Count / 3, Is.InRange(500, most), type);
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type); Assert.GreaterOrEqual(s.At().Min(p => p[1]), -.02, "on the ground"); Assert.Less(s.At().Max(p => Math.Max(Math.Abs(p[0]), Math.Abs(p[2]))), .47, "within its place");
        }

        [Test]
        public void TheWindMovesWhatHangsAndNothingElse()
        {
            foreach (var type in new[] { "dec_34", "dec_36" })
            {
                double most = 0; foreach (var p in Of(type).At())
                {
                    double w = Dooryard.Sway(type, p[0], p[1], p[2]), x = Math.Abs(p[0]), rope = type == "dec_34" ? Dooryard.Rope(p[0]) : Dooryard.Bunting(p[0]); Assert.That(w, Is.InRange(0, 1)); most = Math.Max(most, w); if (p[1] < .15) Assert.AreEqual(0, w, "what stands on the ground"); if (x < .35 && p[1] > rope - .004) Assert.AreEqual(0, w, "the rope");
                    if (type == "dec_34" && x > .3700) Assert.AreEqual(0, w, "the posts"); if (type == "dec_36" && x > .378 && p[2] < .018) Assert.AreEqual(0, w, "the posts");
                }
                Assert.Greater(most, .4, type);
            }
            Assert.AreEqual(0, Dooryard.Sway("dec_38", 0, .3, 0)); Assert.AreEqual(0, Dooryard.Sway("dec_13", 0, .3, 0));
        }

        [Test]
        public void ThePaintedRoofTakesItsRidgeAlong()
        {
            foreach (int t in new[] { 38, 41 })
            {
                var s = Of("dec_" + t); double ridge = s.At().Where(p => Math.Abs(p[0]) < .02).Max(p => p[1]); int red = 0; for (int k = 0; k < s.P.Count; k += 3)
                {
                    float r = (float)Evening.ToSrgb(Math.Min(1, s.C[k])), g = (float)Evening.ToSrgb(Math.Min(1, s.C[k + 1])), b = (float)Evening.ToSrgb(Math.Min(1, s.C[k + 2])); if (!Dyes.New(t, 7, ref r, ref g, ref b)) continue; red++; Assert.Greater(s.P[k + 1], ridge - .05, "only the ridge has the roof's red");
                }
                Assert.Greater(red, 10, "dec_" + t);
            }
        }

        [Test]
        public void TheKennelsDoorIsOpenToTheFront()
        {
            var s = Of("dec_38"); int dark = 0; for (int k = 0; k < s.P.Count; k += 3) if (s.C[k] < .035 && s.C[k + 1] < .02 && s.P[k + 1] < .25) { dark++; Assert.That(s.P[k + 2], Is.InRange(.198, .206)); Assert.Less(Math.Abs(s.P[k]), .07); } Assert.Greater(dark, 20);
        }
    }
}
