using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U778: decorations of the catalogue made anew, and those whose moving part was drawn twice
    public class OrnamentsTests
    {
        static Dictionary<string, (float[] p, float[] c)> all;
        static (float[] p, float[] c) Of(string type)
        {
            if (all == null)
            {
                all = new Dictionary<string, (float[], float[])>();
                foreach (string file in new[] { "decormesh", "raremesh", "pastimemesh", "ridemesh", "penmesh", "ringmesh", "stridemesh", "creammesh" }) foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + file).bytes)) all[b.Type == "horse" ? "rockhorse" : b.Type] = (b.Pos, b.Col);
                foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes)) if (b.Type == "rs_wnd_bell") all[b.Type] = (b.Pos, b.Col);
            }
            return all[type];
        }

        static (List<int> rest, List<double> pos, List<double> nor, List<int> tri) Made(string type)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Ornaments.Strip(type, p, c, rest, pos, nor, col, tri);
            Assert.AreEqual(pos.Count, nor.Count, type); Assert.AreEqual(pos.Count, col.Count, type); foreach (int k in tri) Assert.IsTrue(k >= 0 && k < pos.Count / 3, type); foreach (var l in new[] { pos, nor, col }) foreach (double x in l) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), type);
            return (rest, pos, nor, tri);
        }

        // what the island draws at rest and what its own view draws are together the exported model
        [TestCase(65, "rabbit0", "rabbit1")]
        [TestCase(66, "goatbody", "goathead")]
        [TestCase(75, "icumb")]
        [TestCase(82, "rockhorse")]
        [TestCase(83, "boat")]
        [TestCase(87, "gscap")]
        [TestCase(92, "ring0", "ring1")]
        public void WhatMovesIsNotDrawnTwice(int kind, params string[] moving)
        {
            Assert.IsTrue(Ornaments.Still(kind, out int still)); Assert.AreEqual(Of("dec_" + kind).p.Length / 3, still + moving.Sum(t => Of(t).p.Length / 3));
        }

        [TestCase(63, 1440, 768)]
        [TestCase(70, 1326, 1110)]
        [TestCase(71, 2034, 450)]
        public void TheRestOfThem(int kind, int whole, int moving) { Assert.IsTrue(Ornaments.Still(kind, out int still)); Assert.AreEqual(whole, Of("dec_" + kind).p.Length / 3); Assert.AreEqual(whole, still + moving); }

        [Test]
        public void OthersStandAsTheyAre()
        {
            foreach (int kind in new[] { 13, 15, 52, 72, 93 }) Assert.IsFalse(Ornaments.Still(kind, out _), kind.ToString());
            Assert.IsFalse(Ornaments.Is("dec_24")); var none = new List<double>(); Assert.IsFalse(Ornaments.Strip("dec_24", Of("dec_24").p, Of("dec_24").c, new List<int>(), none, none, none, new List<int>())); Assert.IsEmpty(none);
        }

        [TestCase("dec_13")] [TestCase("dec_15")] [TestCase("dec_17")] [TestCase("dec_18")] [TestCase("dec_23")] [TestCase("dec_25")] [TestCase("dec_26")] [TestCase("dec_45")]
        [TestCase("dec_51")] [TestCase("dec_72")] [TestCase("tube")] [TestCase("rs_wnd_bell")] [TestCase("rockhorse")]
        public void TheNewStandsWhereTheOldStood(string type)
        {
            var (p, _) = Of(type); var (rest, pos, nor, tri) = Made(type); Assert.Greater(p.Length / 3, rest.Count, type); Assert.Greater(tri.Count, 0, type); Assert.Less(tri.Count / 3, type == "dec_72" ? 10500 : 5200, type);      // step U1036: the whole tea table
            for (int d = 0; d < 3; d++)
            {
                double lo = double.MaxValue, hi = double.MinValue, a = double.MaxValue, b = double.MinValue;
                for (int k = d; k < p.Length; k += 3) { lo = Math.Min(lo, p[k]); hi = Math.Max(hi, p[k]); }
                for (int k = d; k < pos.Count; k += 3) { a = Math.Min(a, pos[k]); b = Math.Max(b, pos[k]); }
                Assert.Greater(a, lo - .13, type + " " + d); Assert.Less(b, hi + (d == 1 ? .3 : .13), type + " " + d);   // the rod and the jets reach higher
            }
            for (int k = 0; k < nor.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(nor[k] * nor[k] + nor[k + 1] * nor[k + 1] + nor[k + 2] * nor[k + 2]), .02, type);
        }

        [Test]
        public void ThePanesOfTheGreenhouseAreForThePictureOnly() 
        {
            var (p, c) = Of("dec_58"); bool Pane(int k) => c[k * 3 + 2] > .75 && c[k * 3] < .6; Assert.Greater(Enumerable.Range(0, p.Length / 3).Count(Pane), 0, "the page's picture has them"); var (rest, pos, _, _) = Made("dec_58"); Assert.IsFalse(rest.Any(Pane));
            Assert.IsNotEmpty(pos, "step U1029: what grows in there");
        }
    }
}
