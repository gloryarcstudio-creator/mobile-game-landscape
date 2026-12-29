using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1053: the school and the shipyard's hall (Core/Schoolhouse)
    public class SchoolhouseTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static readonly Dictionary<string, Shape> MADE = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (MADE.TryGetValue(type, out var s)) return s; var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); s = new Shape { Page = (float[])b.pos.Clone() }; Hips.Straighten(type, s.Page); Assert.IsTrue(Fittings.Strip(type, s.Page, b.col, s.Rest, s.P, s.N, s.C, s.T), type); return MADE[type] = s; }
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));
        static bool Shade(Shape s, int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .45 && r < 1.12; }

        [TestCase("bld_school", 8000, 27000)]        // step U1112: with the kerb of its yard, whose stones go down into the slope
        [TestCase("bld_shipyard", 14000, 37000)]
        [TestCase("sch_bell", 300, 1200)]
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            if (type != "sch_bell") foreach (var p in s.All) if (Math.Abs(p[0]) > (p[1] < .20 ? 2.06 : 2) || Math.Abs(p[2]) > 2.1 || p[1] < (Math.Abs(p[0]) > 1.6 || Math.Abs(p[2]) > 1.6 ? -.17 : -.05)) Assert.Fail(Told(p));
        }

        // no wedge of the page is left under the tiles, and a player's brush finds the colour of the roof in them
        [TestCase("bld_school", 1.54, .964, -1.0, 1.78, .875)]
        [TestCase("bld_shipyard", 1.645, .99, -1.15, 1.73, .88)]
        public void TheRoofIsLaidWhereItWas(string type, double top, double eave, double mid, double half, double reach)
        {
            var s = Of(type); int laid = Workshops.Roof(type); Assert.GreaterOrEqual(laid, 0); Assert.IsFalse(s.Rest.Any(k => Math.Abs(s.Page[k * 3]) < 1.15 && s.Page[k * 3 + 1] > eave + .15 && Math.Abs(s.Page[k * 3 + 2] - mid) < .5), "a wedge of the page");
            var tiles = Enumerable.Range(0, s.Count).Where(k => Shade(s, k, laid)).Select(s.At).Where(p => Math.Abs(p[0]) < half && Math.Abs(p[0]) > .56 && p[1] > eave - .08 && Math.Abs(p[2] - mid) < reach + .08).ToList(); Assert.Greater(tiles.Count, 1200); Assert.AreEqual(top, tiles.Max(p => p[1]), .04); Assert.AreEqual(mid - tiles.Min(p => p[2]), tiles.Max(p => p[2]) - mid, .03, "both slopes reach as far");
        }

        // the children of Core/School run in through the porch and round the tree; the bell has room to swing
        [Test]
        public void TheChildrenRunIn()
        {
            var s = Of("bld_school"); foreach (var p in s.All) if (Math.Abs(p[0]) < .27 && p[2] > -.18 && p[2] < 1.9 && p[1] > .18 && p[1] < .74) Assert.Fail("in the way: " + Told(p)); foreach (var p in s.All) if (TerraMath.JsHypot(p[0] - 1.62, p[2] - .45) > .11 && TerraMath.JsHypot(p[0] - 1.62, p[2] - .45) < .50 && p[1] < .70 && p[1] > .11 && p[2] > -.05) Assert.Fail("round the tree: " + Told(p));
            var bell = Of("sch_bell"); double wide = bell.All.Max(p => Math.Abs(p[0])), low = -bell.All.Min(p => p[1]); Assert.That(wide, Is.InRange(.06, .08)); Assert.That(low, Is.InRange(.14, .18)); foreach (var p in s.All) if (Math.Abs(p[0] - .66) < wide + .004 && TerraMath.JsHypot(p[1] - .955, p[2] - .55) < low + .004 && p[1] < .955) Assert.Fail("the bell strikes " + Told(p));
        }

        // the open book is seen from the yard: white pages on teal, before the boards of the gable
        [Test]
        public void ABookIsOverTheDoor()
        {
            var s = Of("bld_school"); var white = Enumerable.Range(0, s.Count).Where(k => s.C[k * 3 + 2] > .5 && Math.Abs(s.P[k * 3]) < .06 && Math.Abs(s.P[k * 3 + 1] - .92) < .05 && s.P[k * 3 + 2] > .365 && s.N[k * 3 + 2] > .9).ToList(); Assert.Greater(white.Count, 10); Assert.IsTrue(white.Any(k => s.P[k * 3] < -.02) && white.Any(k => s.P[k * 3] > .02));
        }

        // the crane: its load hangs from the wheel at the end of the jib, over the ground and clear of the ship and of the hall
        [Test]
        public void TheLoadHangsFromTheJib()
        {
            var s = Of("bld_shipyard"); var load = s.All.Where(p => Math.Abs(p[0] - 1.5) < .34 && Math.Abs(p[2] + .185) < .12 && p[1] > 1.2 && p[1] < 1.48).ToList(); Assert.Greater(load.Count, 60); Assert.Greater(load.Min(p => p[2]), -.32, "the wall of the hall"); Assert.Greater(load.Min(p => p[1]), 1.0);
            foreach (double h in new[] { 1.57, 2.21 }) Assert.IsTrue(s.All.Any(p => Math.Abs(p[0] - 1.5) < .02 && Math.Abs(p[2] + .185) < .03 && Math.Abs(p[1] - h) < .03), "the rope at " + h); Assert.IsTrue(s.All.Any(p => Math.Abs(p[0] - 1.5) < .06 && Math.Abs(p[2] + .135) < .06 && p[1] > 2.24 && p[1] < 2.27), "the wheel");
        }

        // two leaves shut the gate of the hall, one the mirror of the other
        [Test]
        public void TheGateHasTwoLeaves()
        {
            var s = Of("bld_shipyard"); var gate = s.All.Where(p => p[2] > -.345 && p[2] < -.29 && p[1] > .02 && p[1] < .86 && Math.Abs(p[0]) < .75).ToList(); foreach (int side in new[] { -1, 1 }) { var leaf = gate.Where(p => p[0] * side > .001).ToList(); Assert.Greater(leaf.Count, 100); Assert.That(leaf.Min(p => p[0] * side), Is.InRange(.004, .02)); Assert.AreEqual(.65, leaf.Max(p => p[0] * side), .02); }
        }
    }
}
