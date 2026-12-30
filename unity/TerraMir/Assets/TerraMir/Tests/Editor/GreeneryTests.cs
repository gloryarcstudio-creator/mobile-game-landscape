using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1111: twigs on the trees and bushes of buildings and decorations (Core/Greenery)
    public class GreeneryTests
    {
        sealed class Made { public string Type; public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public Greenery Twigs; }
        static List<(string type, BuildingMesh b)> all; static List<(string type, BuildingMesh b)> Models() => all ??= new[] { "buildings448", "restored", "decormesh" }.SelectMany(f => BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + f).bytes)).Select(b => (b.Type, b)).ToList();
        static Made Of(BuildingMesh b, bool twigs) { var r = new Made { Type = b.Type, Twigs = twigs ? new Greenery() : null }; Leafage.Listen(); Crowns.Strip(b.Type, b.Pos, b.Col, new List<int>(), r.P, r.N, r.C, r.T, new Barks.Coat()); Leafage.Refine(r.P, r.N, r.C, r.T, r.Twigs); return r; }
        static double[] At(List<double> l, int k) => new[] { l[k * 3], l[k * 3 + 1], l[k * 3 + 2] };

        [Test]
        public void ACrownOfTwigsHasFewerFacesThanOneOfLeaves()
        {
            int many = 0, before = 0, after = 0; foreach (var (type, b) in Models())
            {
                var was = Of(b, false); var now = Of(b, true); Assert.IsTrue(now.T.All(k => k >= 0 && k < now.P.Count / 3), type); if (!now.Twigs.Any) { CollectionAssert.AreEqual(was.P, now.P, type); CollectionAssert.AreEqual(was.C, now.C, type); CollectionAssert.AreEqual(was.T, now.T, type); continue; }
                many++; before += was.T.Count / 3; after += (now.T.Count + now.Twigs.Tri.Count) / 3; Assert.Less(now.T.Count + now.Twigs.Tri.Count, was.T.Count, type);
            }
            Assert.Greater(many, 15); Assert.Less(after, before * .60, "all of them together: " + before + " before");
        }

        [Test]
        public void TheTwigsAreCardsOnTheCrownTheyBelongTo()
        {
            foreach (var (type, b) in Models())
            {
                var now = Of(b, true); var g = now.Twigs; if (!g.Any) continue; int n = g.Pos.Count / 3; Assert.AreEqual(n, g.Nor.Count / 3); Assert.AreEqual(n, g.Col.Count / 3); Assert.IsFalse(g.Pos.Concat(g.Nor).Concat(g.Col).Any(x => double.IsNaN(x))); Assert.AreEqual(0, g.Tri.Count % 6); Assert.IsTrue(g.Tri.All(k => k >= 0 && k < n)); Assert.IsTrue(g.Col.All(c => c >= 0 && c < 1.3), type);
                CollectionAssert.AreEquivalent(Enumerable.Range(0, n), g.Card.At, "every corner has one place in the picture"); Assert.IsTrue(g.Card.U.Concat(g.Card.V).All(x => x >= 0 && x <= 1)); Assert.IsTrue(g.Card.V.All(v => v > .49), "the sprig is the upper half of the picture");
                // what is left of the crown: the ball the twigs grow on
                var left = now.T.Distinct().Select(k => At(now.P, k)).ToList(); for (int k = 0; k < n; k += 4) { var foot = At(g.Pos, k); Assert.Less(left.Min(p => Math.Sqrt((p[0] - foot[0]) * (p[0] - foot[0]) + (p[1] - foot[1]) * (p[1] - foot[1]) + (p[2] - foot[2]) * (p[2] - foot[2]))), .30, type + ": a twig hangs in the air"); }
            }
        }

        // step U1172: every third leaf was a twig, and between them one saw the ball: the tree at a festival ground was a heap of melons
        [Test]
        public void TheTwigsCoverTheBall()
        {
            int trees = 0, under = 0, corners = 0; foreach (var (type, b) in Models())
            {
                var now = Of(b, true); var g = now.Twigs; if (g.Tri.Count / 6 < 90) continue; trees++; int seen = 0, all = 0; foreach (int k in now.T.Distinct()) { var n = At(now.N, k); double l = Math.Sqrt(Dot(n, n)); if (n[1] / l < .25 || now.C[k * 3 + 1] < 1.2 * now.C[k * 3]) continue; all++; if (Covered(g, At(now.P, k), new[] { n[0] / l, n[1] / l, n[2] / l })) seen++; }
                under += seen; corners += all; if (type == "dec_48") Assert.Greater(seen, all * .70, "the tree with the house in it: " + seen + " of " + all);
            }
            Assert.Greater(trees, 15); Assert.Greater(under, corners * .57, under + " of " + corners + "; before 38 of 100");
        }

        // step U1150: the bushes at the manors and mills were olive brown, and the small ones had a bald ball between a few long twigs
        [Test]
        public void TheBushesAreAsFreshAsTheMeadow()
        {
            int dull = 0, fresh = 0; foreach (var (type, b) in Models())
            {
                foreach (var q in Sculpt.Split(b.Pos, b.Col)) if (q.Faces == 80 && q.Col[1] > 1.35 * q.Col[0] && q.Col[1] > 1.6 * q.Col[2] && q.Col[0] > .5 * q.Col[1]) dull++;
                var g = Of(b, true).Twigs; double red = 0, leaf = 0; int n = 0; for (int k = 0; k < g.Col.Count; k += 3) if (g.Col[k + 1] > g.Col[k] && g.Col[k + 1] > g.Col[k + 2]) { n++; red += g.Col[k]; leaf += g.Col[k + 1]; } fresh += n; if (n > 0) Assert.Less(red / leaf, .60, type);
            }
            Assert.Greater(dull, 30, "in the page's models"); Assert.Greater(fresh, 1000);
            double[] c = { .10, .16, .04 }; Crowns.Fresh(c); Assert.Greater(c[1], .25); Assert.Less(c[0] / c[1], .45); double[] green = { .10, .36, .10 }; Crowns.Fresh(green); CollectionAssert.AreEqual(new[] { .10, .36, .10 }, green, "a green one stays");
        }

        // a card lies before a corner when the line from there away from the crown goes through its middle part, where the leaves are thick
        static bool Covered(Greenery g, double[] p, double[] o)
        {
            for (int t = 0; t + 5 < g.Tri.Count; t += 6)
            {
                var c = g.Tri.Skip(t).Take(6).Distinct().OrderBy(k => k).Select(k => At(g.Pos, k)).ToArray(); var u = Less(c[1], c[0]); var v = Less(c[2], c[0]); var n = Cross(u, v); double d = Dot(n, o); if (Math.Abs(d) < 1e-9) continue; double far = Dot(n, Less(c[0], p)) / d; if (far < .003 || far > .3) continue;
                var q = Less(new[] { p[0] + o[0] * far, p[1] + o[1] * far, p[2] + o[2] * far }, c[0]); double a = Dot(q, u) / Dot(u, u), e = Dot(q, v) / Dot(v, v); if (a > .22 && a < .78 && e > .15 && e < .85) return true;
            }
            return false;
        }
        static double[] Less(double[] a, double[] b) => new[] { a[0] - b[0], a[1] - b[1], a[2] - b[2] }; static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2]; static double[] Cross(double[] a, double[] b) => new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };

        [TestCase("dec_52")]
        [TestCase("dec_56")]
        [TestCase("apiary")]
        public void TheFruitIsSeenBetweenTheTwigs(string type)
        {
            int seen = 0, all = 0; foreach (var (its, b) in Models())
            {
                if (its != type) continue; var now = Of(b, true); if (!now.Twigs.Any) continue; int n = now.P.Count / 3; var red = Enumerable.Range(0, n).Where(k => now.C[k * 3] > .30 && now.C[k * 3] > 1.15 * now.C[k * 3 + 1] && now.C[k * 3 + 2] < .3 * now.C[k * 3]).ToList(); if (red.Count == 0) continue; var mid = new double[3]; foreach (int k in red) for (int i = 0; i < 3; i++) mid[i] += now.P[k * 3 + i] / red.Count;
                foreach (int k in red) { var p = At(now.P, k); var o = Less(p, mid); double l = Math.Sqrt(Dot(o, o)); for (int i = 0; i < 3; i++) o[i] /= l; if (Dot(o, At(now.N, k)) < .3) continue; all++; if (!Covered(now.Twigs, p, o)) seen++; }
            }
            Assert.Greater(all, 20, "there is fruit"); Assert.Greater(seen, all * .6, seen + " of " + all);
        }

        [Test]
        public void NoLeafOfThePageIsLostWhereNothingListens()
        {
            foreach (var (type, b) in Models().Take(40)) { var p = new List<double>(); var t = new List<int>(); Crowns.Strip(b.Type, b.Pos, b.Col, new List<int>(), p, new List<double>(), new List<double>(), t); Assert.IsNull(Leafage.Refine(p, p, p, t, new Greenery()), type); }
        }
    }
}
