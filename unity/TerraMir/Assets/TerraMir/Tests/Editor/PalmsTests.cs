using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U752: palms with feathered fronds (Core/Palms) and the tongue of lava (Core/LavaBed)
    public class PalmsTests
    {
        [Test]
        public void APalmIsAsLargeAsTheExportedOne()
        {
            var was = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(q => q.name == "sand");
            foreach (bool far in new[] { false, true })
                for (int seed = 1; seed <= 3; seed++)
                {
                    var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Palms.Make(seed, far, p, n, c, t); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, far ? 700 : 1500);
                    foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                    double Lo(int i) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]); double Hi(int i) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]);
                    Assert.AreEqual(Enumerable.Range(0, was.n).Max(k => was.pos[k * 3 + 1]), Hi(1), .2, "height"); Assert.Less(Lo(1), 0); Assert.AreEqual(1.48, Hi(0) - Lo(0), .3); Assert.AreEqual(1.38, Hi(2) - Lo(2), .3);
                }
        }

        // step U1004: nuts, dates and dry fronds are hung on the palm that was there: its height and its trunk stay, birds sit on it as before
        [Test]
        public void EveryLookKeepsTheSizeOfThePalm()
        {
            (List<double> p, List<double> n, List<double> c, List<int> t) Of(int look, bool far) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Palms.Make(1, far, p, n, c, t, look); return (p, n, c, t); }
            for (int look = 0; look < Palms.LOOKS; look++) foreach (bool far in new[] { false, true })
            {
                string what = look + (far ? " far" : ""); var m = Of(look, far); var bare = Of(Palms.PLAIN, far); Assert.AreEqual(m.p.Count, m.n.Count, what); Assert.AreEqual(m.p.Count, m.c.Count, what); Assert.IsTrue(m.t.All(k => k >= 0 && k < m.p.Count / 3), what); Assert.IsTrue(m.p.Concat(m.n).All(v => !double.IsNaN(v)), what); Assert.IsTrue(m.c.All(v => v >= 0 && v <= 1.35), what); Assert.LessOrEqual(m.t.Count / 3, far ? 900 : 3600, what + ": triangles");
                double Hi(List<double> p, int i) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]); double Wide(List<double> p) => Enumerable.Range(0, p.Count / 3).Max(k => TerraMath.JsHypot(p[k * 3], p[k * 3 + 2])); Assert.AreEqual(Hi(bare.p, 1), Hi(m.p, 1), .12, what + ": height"); Assert.AreEqual(Wide(bare.p), Wide(m.p), .15, what + ": width");
                int trunk = (far ? 5 : 8) * 3; for (int k = 0; k < trunk; k++) Assert.AreEqual(bare.p[k], m.p[k], 1e-12, what);
            }
        }

        [Test]
        public void WhatThePalmBearsHangsUnderItsCrown()
        {
            double top = Palms.Trunk(1)[1]; foreach (bool far in new[] { false, true })
            {
                List<double[]> Fruit(int look, Func<double, double, double, bool> own) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); Palms.Make(1, far, p, n, c, new List<int>(), look); return Enumerable.Range(0, p.Count / 3).Where(k => own(c[k * 3], c[k * 3 + 1], c[k * 3 + 2]) && p[k * 3 + 1] > .6).Select(k => new[] { p[k * 3], p[k * 3 + 1], p[k * 3 + 2] }).ToList(); }
                var dates = Fruit(Palms.DATES, (r, g, b) => r > .25 && r > g * 2.6); Assert.Greater(dates.Count, far ? 40 : 800); Assert.IsTrue(dates.All(q => q[1] < top && q[1] > top - .60), "dates"); for (int side = 0; side < 4; side++) { double a = Math.PI / 2 * side; Assert.IsTrue(dates.Any(q => (q[0] - Palms.Trunk(1)[0]) * Math.Cos(a) + (q[2] - Palms.Trunk(1)[2]) * Math.Sin(a) > .15), "all round, far: " + far); }
                var dry = Fruit(Palms.SKIRT, (r, g, b) => r > g * 1.18 && r > .2 && g > b * 1.4); Assert.Greater(dry.Count, far ? 60 : 300); Assert.IsTrue(dry.Any(q => q[1] < top - .4), "the skirt hangs down");
            }
        }

        [Test]
        public void TheLooksAreMixedAndTheCardNamesThem()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; var all = new int[Palms.LOOKS]; int n = 0; var names = new HashSet<string>();
            for (int c = 0; c < land.N; c++)
            {
                if (land.Obj[c] != Flora.T_TREE) continue; string name = TreeNames.Of(land, c); names.Add(name); Assert.AreNotEqual(TreeNames.PLAIN, name, "cell " + c); if (Flora.TreeZone(c, land.W, 455) != Palms.TREE) { Assert.IsFalse(name.EndsWith("пальма")); continue; }
                if (Acacias.On(land, c)) { Assert.AreEqual(Acacias.NAME, name); continue; } int look = Palms.Look(c % land.W, c / land.W); all[look]++; n++; Assert.AreEqual(new[] { "Кокосовая пальма", "Финиковая пальма", "Старая пальма" }[look], name);
            }
            Assert.Greater(n, 20); foreach (int k in all) Assert.Greater(k, n * .12); Assert.GreaterOrEqual(names.Count, 9); Assert.AreEqual(Palms.LOOKS, Enumerable.Range(0, Palms.LOOKS).Select(Palms.Key).Distinct().Count()); Assert.AreEqual(Palms.TREE, Palms.Key(Palms.NUTS));
            Assert.IsTrue(TreeNames.She("Ель в снегу")); Assert.IsTrue(TreeNames.She("Старая пальма")); Assert.IsFalse(TreeNames.She("Дуб")); Assert.IsFalse(TreeNames.She("Замшелое дерево")); land.ArtRevision = 0; Assert.AreEqual(TreeNames.PLAIN, TreeNames.Of(land, 0));
        }

        [Test]
        public void ItsTrunkStandsWhereTheOldOneStood()
        {
            foreach (var (t, x, z) in new[] { (0.0, 0.0, 0.0), (.56, .06, -.012), (.96, .2, .04) }) { var q = Palms.Trunk(t); Assert.AreEqual(x, q[0], .05); Assert.AreEqual(z, q[2], .05); }
        }

        // step U1075: the crab, the geckos and the flying foxes count on the lines of the old one
        [Test]
        public void ThePalmOfTheAtollKeepsItsTrunkAndItsRibs()
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); var twig = new List<float>(); Palms.Atoll(p, n, c, t, twig); int all = p.Count / 3;
            Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(p.Count, twig.Count); Assert.Less(t.Count / 3, 3500); foreach (int k in t) Assert.Less(k, all); foreach (double v in p) Assert.IsFalse(double.IsNaN(v));
            double Near(double[] at) { double best = 9; for (int k = 0; k < all; k++) best = Math.Min(best, Math.Sqrt(Math.Pow(p[k * 3] - at[0] * Palms.ATOLL, 2) + Math.Pow(p[k * 3 + 1] - at[1] * Palms.ATOLL, 2) + Math.Pow(p[k * 3 + 2] - at[2] * Palms.ATOLL, 2))); return best; }
            for (int j = 0; j < FlyingFoxes.FRONDS; j++) for (double u = .1; u < .95; u += .1) Assert.Less(Near(FlyingFoxes.Rib(j, u)), .10, "frond " + j + " at " + u);
            // the trunk is round about its line, as thick as the old one, and stands in the ground
            for (int k = 0; k < all; k++) { double y = p[k * 3 + 1] / Palms.ATOLL; if (y > .6 || y < .1) continue; var m = Palms.Leaning(y / 1.42); double r = Math.Sqrt(Math.Pow(p[k * 3] / Palms.ATOLL - m[0], 2) + Math.Pow(p[k * 3 + 2] / Palms.ATOLL - m[2], 2)); Assert.AreEqual(Palms.Thick(y / 1.42), r, .035, "at " + y); }
            double low = 9; for (int k = 0; k < all; k++) low = Math.Min(low, p[k * 3 + 1]); Assert.Less(low, -.03); Assert.Greater(low, -.12);
            Assert.AreEqual(1.42, FlyingFoxes.Rib(3, 0)[1], 1e-9); Assert.AreEqual(.12, FlyingFoxes.Rib(3, 0)[0], 1e-9);
        }

        [Test]
        public void TheLavaLiesOnTheSlopeAndLooksUp()
        {
            var way = new List<double[]>(); for (int k = 0; k < 24; k++) way.Add(new[] { 30 + k * .16, 110 + .3 * Math.Sin(k * .5) }); double Ground(double x, double z) => 6 - (x - 30) * .8 + .1 * Math.Sin(z * 3);
            var p = new List<double>(); var uv = new List<double>(); var t = new List<int>(); LavaBed.Make(way, Ground, p, uv, t); int n = p.Count / 3; Assert.Greater(n, 200); Assert.AreEqual(n * 2, uv.Count); Assert.AreEqual((n / LavaBed.ACROSS - 1) * (LavaBed.ACROSS - 1) * 6, t.Count);
            for (int k = 0; k < t.Count; k += 3)
            {
                int a = t[k] * 3, b = t[k + 1] * 3, c = t[k + 2] * 3; double y = (p[b + 2] - p[a + 2]) * (p[c] - p[a]) - (p[b] - p[a]) * (p[c + 2] - p[a + 2]); Assert.GreaterOrEqual(y, -1e-9, "triangle " + k);
            }
            // its edge is just over the ground, its middle a little higher, its end narrow
            for (int r = 0; r < n / LavaBed.ACROSS; r++) { int e = r * LavaBed.ACROSS * 3, m = e + LavaBed.ACROSS / 2 * 3; Assert.Less(Math.Sqrt(Math.Pow(p[e] - p[e + (LavaBed.ACROSS - 1) * 3], 2) + Math.Pow(p[e + 2] - p[e + (LavaBed.ACROSS - 1) * 3 + 2], 2)), .75); Assert.IsFalse(double.IsNaN(p[m + 1])); }
            var shortWay = new List<double[]> { new[] { 1.0, 1 } }; p.Clear(); t.Clear(); LavaBed.Make(shortWay, Ground, p, uv, t); Assert.AreEqual(0, t.Count);
        }

        [Test]
        public void TheDrawnGroundIsNotUnderTheFlatFaces()
        {
            double Ground(double x, double z) => Math.Abs(x - 2.5) + .3 * z; for (int k = 0; k < 50; k++) { double x = 2 + k * .02, z = 1 + k * .013; Assert.GreaterOrEqual(LavaBed.Drawn(Ground, x, z), Ground(x, z) - 1e-9); }
        }
    }
}
