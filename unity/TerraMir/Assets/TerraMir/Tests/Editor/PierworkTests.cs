using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1078: the pier as a carpenter would build it (Core/Pierwork)
    public class PierworkTests
    {
        LandShape land; Construction sites; List<(int i, int j)> spots;

        [OneTimeSetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); sites = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land)));
            spots = new List<(int, int)>(); for (int j = 0; j < 42; j++) for (int i = 0; i < 34; i++) { int c = land.Idx(i, j), h = land.Heights[c]; if (h < 2 || h > 4 || land.Heights[c + 1] != h || land.Heights[c + land.W] != h || land.Heights[c + land.W + 1] != h) continue; if (sites.PierBerth(i, j, out _) >= 0) spots.Add((i, j)); }
            spots = spots.Where((s, k) => k % 6 == 0).ToList(); Assert.Greater(spots.Count, 5);
        }

        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public Sculpt Into => new Sculpt(P, N, C, T); public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At);
            public void Sound(string at, int least, int most) { Assert.That(T.Count / 3, Is.InRange(least, most), at); Assert.IsFalse(P.Concat(N).Concat(C).Any(double.IsNaN), at); Assert.IsTrue(C.All(v => v >= 0 && v <= 1), at); for (int k = 0; k < N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(N[k] * N[k] + N[k + 1] * N[k + 1] + N[k + 2] * N[k + 2]), .02, at); }
        }
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));

        // where the page has its planks and piles, there the shaped ones are: as far to every side, as deep and as high; and nothing of the flat pier is left but the rings on the water
        [TestCase(false)]
        [TestCase(true)]
        public void ItStandsWhereThePageHasIt(bool office)
        {
            foreach (var (i, j) in spots)
            {
                string at = i + "," + j; var flat = DockMesh.Haven(land, sites, i, j, office); var s = new Shape(); var fine = DockMesh.Haven(land, sites, i, j, office, s.Into); s.Sound(at, 12000, 34000); Assert.AreEqual(flat.Stands.X, fine.Stands.X, 1e-9); Assert.AreEqual(flat.Turn, fine.Turn, 1e-9); Assert.IsTrue(fine.Col.All(c => c == 0x9bd5c3), at);
                double Least(Func<double[], double> of) => s.All.Min(of); double Most(Func<double[], double> of) => s.All.Max(of); Assert.AreEqual(flat.Pos.Min(p => p.X), Least(p => p[0]), .06, at); Assert.AreEqual(flat.Pos.Max(p => p.X), Most(p => p[0]), .06, at); Assert.AreEqual(flat.Pos.Min(p => p.Z), Least(p => p[2]), .06, at); Assert.AreEqual(flat.Pos.Max(p => p.Z), Most(p => p[2]), .06, at); Assert.AreEqual(flat.Pos.Min(p => p.Y), Least(p => p[1]), .03, at); Assert.AreEqual(flat.Pos.Max(p => p.Y), Most(p => p[1]), .12, at);
                Assert.Greater(Enumerable.Range(0, s.Count).Count(k => s.N[k * 3 + 1] > .99 && Math.Abs(s.P[k * 3 + 1] - DockMesh.DECK) < .0005 && Math.Abs(s.P[k * 3 + 2]) < .8), 13 * 6, "the deck is as high as it was, " + at);
            }
        }

        // one walks along the pier: nothing stands in the way from the deck over the gangway to its end but the nails
        [Test]
        public void TheWayIsFree()
        {
            foreach (var (i, j) in spots)
            {
                var s = new Shape(); var d = DockMesh.Haven(land, sites, i, j, true, s.Into); foreach (var p in s.All) if (p[2] > -.6 && p[2] < .6 && p[0] > .02 && p[0] < .55 && p[1] > DockMesh.DECK + .006 && p[1] < DockMesh.DECK + .9) Assert.Fail(i + "," + j + ": " + Told(p));
            }
        }

        // the lantern at the end shines in the evening; the crane's crate hangs over the edge of the deck, and its rope reaches from the wheel to the hook
        [Test]
        public void TheLanternAndTheCrane()
        {
            var (i, j) = spots[1]; var s = new Shape(); DockMesh.Haven(land, sites, i, j, true, s.Into); var at = new List<double>(); var kind = new List<int>(); foreach (int k in s.T) at.AddRange(s.At(k)); for (int t = 0; t < s.T.Count; t += 3) { int k = s.T[t] * 3; kind.Add(Quayside.Glass(Evening.ToSrgb(s.C[k]), Evening.ToSrgb(s.C[k + 1]), Evening.ToSrgb(s.C[k + 2]))); }
            var lights = Quayside.Find(at, kind); Assert.AreEqual(1, lights.Count); Assert.AreEqual(Quayside.LANTERN, lights[0].Kind); Assert.Greater(lights[0].Z, 1.5);
            const double DECK = DockMesh.DECK; var load = s.All.Where(p => Math.Abs(p[0] + .52) < .16 && p[2] > .96 && p[2] < 1.28 && p[1] < DECK + .52).ToList(); Assert.Greater(load.Count, 200); Assert.Greater(load.Min(p => p[2]), .76, "clear of the deck and its rail"); Assert.AreEqual(DECK + .52 - .13 - .095, load.Min(p => p[1]), .02);
            foreach (double h in new[] { .66, .86, 1.04 }) Assert.IsTrue(s.All.Any(p => Math.Abs(p[0] + .52) < .01 && Math.Abs(p[2] - 1.12) < .012 && p[1] > DECK + .55 && p[1] < DECK + 1.09), "the rope at " + h);
        }

        // the pier in the menus, and with its sailing boat: turned with the water to the one who looks, the shaped parts with the flat ones
        [Test]
        public void ThePierInTheMenus()
        {
            var model = new Shape(); var m = DockMesh.HavenModel(model.Into); model.Sound("model", 9000, 32000); foreach (var p in model.All) if (p[1] < -1.1 || p[1] > 1.35 || p[2] > 2.5) Assert.Fail(Told(p)); var pic = new Shape(); var d = DockMesh.HavenPicture(pic.Into); pic.Sound("picture", 12000, 38000);
            Assert.Less(pic.All.Min(p => p[2]), -1.5, "the water is in front"); Assert.Greater(pic.All.Count(p => p[1] > 1.0 && p[0] < -.8 && p[2] < -1.0), 60, "the boat's mast"); foreach (var p in d.Pos) if (p.Z > 1.2) Assert.Fail("a ring on the water stayed behind: " + p.X + " " + p.Z); Assert.AreEqual(DockMesh.HavenPicture().Pos.Min(p => p.Z), pic.All.Min(p => p[2]), .16);
        }
    }
}
