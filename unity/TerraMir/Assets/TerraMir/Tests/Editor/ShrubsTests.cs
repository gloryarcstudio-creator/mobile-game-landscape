using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U774: lavender, sage, bougainvillea and hibiscus as plants, and the outline of a bird as its shadow
    public class ShrubsTests
    {
        [Serializable] public class M { public string name; public int n; public float[] pos; }

        static (List<double> p, List<double> n, List<double> c, List<int> t) Made(string kind) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Shrubs.Make(kind, p, n, c, t), kind); return (p, n, c, t); }

        [TestCase("lavender", .39, .57, 1500)]
        [TestCase("sageGarden", .36, .47, 1100)]
        [TestCase("bougainvillea", .39, .51, 1100)]
        [TestCase("hibiscus", .34, .34, 900)]
        public void AShrubIsAsLargeAsTheExportedOne(string kind, double wide, double high, int most)
        {
            var (p, n, c, t) = Made(kind); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.Less(t.Count / 3, most, kind); Assert.Greater(t.Count / 3, 300, kind);
            foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
            double Lo(int i) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]); double Hi(int i) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]);
            Assert.AreEqual(high, Hi(1), .1, kind + " height"); Assert.LessOrEqual(Lo(1), .03, kind + " stands on the ground"); Assert.Greater(Lo(1), -.25, kind); foreach (int i in new[] { 0, 2 }) { Assert.AreEqual(wide, Hi(i), .13, kind); Assert.AreEqual(-wide, Lo(i), .13, kind); }
        }

        [Test]
        public void OnlyTheFourPlantsAreMade()
        {
            var none = new List<double>(); var tri = new List<int>(); Assert.IsFalse(Shrubs.Make("coastOlive", none, none, none, tri)); Assert.IsEmpty(none); Assert.IsEmpty(tri); foreach (string kind in Shrubs.Kinds) Made(kind);
        }

        [Test]
        public void NoneStandsInTheBrook()
        {
            var way = new List<double[]>(); for (int k = 0; k < 30; k++) way.Add(new[] { 10 + k * .1, 3.0, 20 });
            Assert.IsTrue(Shrubs.InBrook("hibiscus", 11.5, 20.2, 1, way)); Assert.IsTrue(Shrubs.InBrook("palmFan", 11.5, 20.1, 1, way)); Assert.IsFalse(Shrubs.InBrook("hibiscus", 11.5, 20.6, 1, way)); Assert.IsFalse(Shrubs.InBrook("rockGroup", 11.5, 20, 1, way)); Assert.IsFalse(Shrubs.InBrook("hibiscus", 11.5, 20, 1, null));
        }

        [Test]
        public void ABirdsShadowLooksUpAndIsAsDarkAsBefore()
        {
            var p = new List<double>(); var t = new List<int>(); BirdShade.Make(1, 1, p, t); Assert.AreEqual(0, t.Count % 3);
            for (int k = 0; k < t.Count; k += 3) { double ax = p[t[k + 1] * 3] - p[t[k] * 3], az = p[t[k + 1] * 3 + 2] - p[t[k] * 3 + 2], bx = p[t[k + 2] * 3] - p[t[k] * 3], bz = p[t[k + 2] * 3 + 2] - p[t[k] * 3 + 2]; Assert.Greater(az * bx - ax * bz, 0, "triangle " + k / 3); }
            foreach (double v in p) Assert.LessOrEqual(Math.Abs(v), 1.05); Assert.AreEqual(p.Where((_, k) => k % 3 == 0).Max(), -p.Where((_, k) => k % 3 == 0).Min(), 1e-9, "alike on both sides");
            double clear = 1; for (int q = 0; q < BirdShade.LAYERS; q++) clear *= 1 - BirdShade.Layer(.24); Assert.AreEqual(.24, 1 - clear, 1e-9);
        }
    }
}
