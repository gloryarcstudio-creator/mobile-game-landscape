using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U986: the trees, the shrub, the grass and the twigs of the warm lands' small beasts (Core/Perches): whoever sits on them or drinks from them finds the same place as on the page
    public class PerchesTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public int Count => P.Count / 3; }
        static Shape Of(string type) { var s = new Shape(); Assert.IsTrue(Herds.Is(type), type); Assert.IsTrue(Herds.Shape(type, s.P, s.N, s.C, s.T), type); return s; }
        static double[] Page(string type) { var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); double[] r = { 9, 9, 9, -9, -9, -9 }; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); double[] p = { x, y, z }; for (int i = 0; i < 3; i++) { r[i] = Math.Min(r[i], p[i]); r[i + 3] = Math.Max(r[i + 3], p[i]); } } return r; }
        // the highest wood over a place, no farther from it than `near`
        static double Top(Shape s, double x, double z, double near, double below) { double high = -9; for (int k = 0; k < s.Count; k++) if (s.C[k * 3] > s.C[k * 3 + 1] && s.P[k * 3 + 1] < below && TerraMath.JsHypot(s.P[k * 3] - x, s.P[k * 3 + 2] - z) < near) high = Math.Max(high, s.P[k * 3 + 1]); return high; }

        [TestCase("chm_branch", 3000)] [TestCase("leo_tree", 6500)] [TestCase("nkt_shrub", 6500)] [TestCase("srv_grass", 900)] [TestCase("drg_stick", 700)] [TestCase("pgz_stick", 400)]
        public void SoundAndAsLargeAsThePages(string type, int most)
        {
            var s = Of(type); Assert.That(s.Count, Is.InRange(60, most), type); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.AreEqual(0, s.T.Count % 3); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count, type);
            foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type); for (int k = 0; k < s.N.Count; k += 3) Assert.Greater(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2], .01, type);
            double[] was = Page(type); double wide = Math.Max(was[3] - was[0], Math.Max(was[4] - was[1], was[5] - was[2])); for (int i = 0; i < 3; i++) { double low = 9, high = -9; for (int k = i; k < s.P.Count; k += 3) { low = Math.Min(low, s.P[k]); high = Math.Max(high, s.P[k]); } Assert.AreEqual(was[i], low, .27 * wide, type + " " + i); Assert.AreEqual(was[i + 3], high, .27 * wide, type + " " + i); }
        }

        [Test]
        public void TheChameleonAndTheLeopardLieOnTheirBoughs()
        {
            var tree = Of("chm_branch"); for (double u = .06; u <= .3; u += .04) Assert.AreEqual(.465, Top(tree, u, 0, .035, .50), .020, "under the chameleon at " + u);
            var thorn = Of("leo_tree"); for (double u = .15; u <= .80; u += .05) Assert.AreEqual(.548, Top(thorn, u, 0, .07, .62), .035, "under the leopard at " + u);
        }

        [Test]
        public void TheSunbirdsFindEveryFlower()
        {
            var s = Of("nkt_shrub"); foreach (var w in Sunbirds.WHORLS)
            {
                int petals = 0; for (int k = 0; k < s.Count; k++) if (s.C[k * 3] > 3 * s.C[k * 3 + 1] && Math.Sqrt(Math.Pow(s.P[k * 3] - w[0], 2) + Math.Pow(s.P[k * 3 + 1] - w[1], 2) + Math.Pow(s.P[k * 3 + 2] - w[2], 2)) < .065) petals++; Assert.Greater(petals, 100, $"at {w[0]:F2}, {w[1]:F2}, {w[2]:F2}");
            }
        }

        [Test]
        public void TheBirdsSitOnTheTipsOfTheirTwigs()
        {
            foreach (var (type, high) in new[] { ("drg_stick", .5), ("pgz_stick", .36) }) { var s = Of(type); Assert.AreEqual(high, Top(s, 0, 0, .02, 1), .012, type); Assert.AreEqual(Page(type)[4], Top(s, 0, 0, .02, 1), .02, type); }
        }

        // the chameleon's tree comes up where nobody stands
        [Test]
        public void TheChameleonAsksWhetherThereIsRoom()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true;
            var ch = new Chameleon(land, lands) { Rand = () => .5, CamX = () => 22, CamZ = () => 114, CamDist = () => 14 }; if (!ch.Site()) Assert.Inconclusive("no wood here"); double x = ch.C[0], z = ch.C[1];
            ch.Room = (a, b) => TerraMath.JsHypot(a - x, b - z) > 1.5; Assert.IsTrue(ch.Site()); Assert.Greater(TerraMath.JsHypot(ch.C[0] - x, ch.C[1] - z), 1.5); Assert.IsTrue(ch.Good(ch.C[0], ch.C[1])); ch.Room = (a, b) => false; Assert.IsFalse(ch.Site()); Assert.IsNull(ch.C);
        }

        // Step U1179: the whole crown of the leopard's acacia belongs to its leaves, which make way for the lens of a walk
        [Test]
        public void NothingGreenIsLeftWithoutTheLeaves()
        {
            var leaves = new Greenery(); Leafage.Listen(leaves); var s = Of("leo_tree"); Leafage.Refine(s.P, s.N, s.C, s.T, leaves); Assert.Greater(leaves.Tri.Count, 300, "its crown");
            int green = 0; foreach (int k in s.T) if (s.P[k * 3 + 1] > .80 && s.C[k * 3 + 1] > s.C[k * 3]) green++; Assert.AreEqual(0, green, "its crown is of leaves alone"); Assert.Greater(s.Count, 100, "its trunk");
        }
    }
}
