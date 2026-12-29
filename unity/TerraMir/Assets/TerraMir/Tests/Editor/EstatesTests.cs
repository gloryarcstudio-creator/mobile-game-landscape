using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Steps U1047, U1048: the old manor and the terem as they are restored (Core/Estates, Core/Terem)
    public class EstatesTests
    {
        static readonly Dictionary<string, (float[] p, float[] c)> OLD = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).ToDictionary(q => q.Type + (q.I < 0 ? "/" + q.J + q.Matrix[12] + q.Matrix[14] : ""), q => (q.Pos, q.Col));
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static readonly Dictionary<string, Shape> MADE = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (MADE.TryGetValue(type, out var s)) return s; var (p, c) = OLD[type]; s = new Shape { Page = (float[])p.Clone() }; Hips.Straighten(type, s.Page); Assert.IsTrue(Fittings.Strip(type, s.Page, c, s.Rest, s.P, s.N, s.C, s.T), type); return MADE[type] = s; }
        static bool Has(Shape s, int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .5; }

        [TestCase("manor", 9000, 31000)] [TestCase("terem", 9000, 31000)]        // four times the ground of a workshop; the kerb round the yard is a sixth of it
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN));
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        // it is as large as the page's: whoever sits on its ridge or walks round it finds it where it was
        [Test]
        public void TheManorKeepsItsMeasures()
        {
            var s = Of("manor"); double[] Edge(int i) { var v = Enumerable.Range(0, s.Page.Length / 3).Select(k => (double)s.Page[k * 3 + i]).ToList(); return new[] { v.Min(), v.Max() }; } for (int i = 0; i < 3; i += 2) { Assert.Greater(s.All.Min(p => p[i]), Edge(i)[0] - .06); Assert.Less(s.All.Max(p => p[i]), Edge(i)[1] + .06); } Assert.AreEqual(Edge(1)[1], s.All.Max(p => p[1]), .12);
            var tiles = Enumerable.Range(0, s.Count).Where(k => Has(s, k, Herds.MANORTILE) && s.N[k * 3 + 1] > .4).Select(s.At).ToList(); foreach (var (x, z, high) in new[] { (1.0, -.85, 1.616), (0.0, -.60, 1.916), (1.5, .78, .936), (-1.5, .78, .936), (0.0, .10, 1.446) }) Assert.AreEqual(high, tiles.Where(p => Math.Abs(p[0] - x) < .1 && Math.Abs(p[2] - z) < .12).Max(p => p[1]), .035, "a ridge as high as before");
        }

        // four columns bear the portico, and one walks in to the door between the two in the middle
        [Test]
        public void OneWalksInToTheDoor()
        {
            var s = Of("manor"); foreach (double x in new[] { -.5, -.17, .17, .5 }) { var c = s.All.Where(p => Math.Abs(p[0] - x) < .05 && Math.Abs(p[2] - .22) < .05 && p[1] > .17 && p[1] < 1.045).ToList(); Assert.Greater(c.Count, 100); Assert.AreEqual(.18, c.Min(p => p[1]), .023); Assert.AreEqual(1.04, c.Max(p => p[1]), .03); }
            Assert.IsFalse(s.All.Any(p => Math.Abs(p[0]) < .085 && p[1] > .19 && p[1] < .69 && p[2] > -.15 && p[2] < .5), "the way in is free"); Assert.IsFalse(s.All.Any(p => Math.Abs(p[0]) < .45 && p[1] > .06 && p[2] > 1.6), "and so is the gate");
        }

        // its lantern hangs in the portico, over whoever comes in, and is known by its colour in the evening
        [Test]
        public void ItsLanternHangsInThePortico()
        {
            Assert.AreEqual(Herds.GLOWS, Quayside.Lamp("manor")); var s = Of("manor"); var glow = Evening.Lin(Herds.GLOWS); var glass = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - glow[i]) < 1e-6)).Select(s.At).ToList(); Assert.Greater(glass.Count, 20); Assert.IsTrue(glass.All(p => Math.Abs(p[0]) < .05 && Math.Abs(p[2] - .05) < .05 && p[1] > .88 && p[1] < 1.03));
        }

        // the sun shines before the pediment, not in it
        [Test]
        public void TheSunIsOnThePediment() { var s = Of("manor"); var gold = Enumerable.Range(0, s.Count).Where(k => s.C[k * 3] > .5 && s.C[k * 3 + 2] < .2 && s.C[k * 3 + 1] < s.C[k * 3] * .75 && s.At(k)[1] > 1.14 && s.At(k)[2] > .2).Select(s.At).ToList(); Assert.Greater(gold.Count, 150); Assert.IsTrue(gold.All(p => p[2] > .2799)); Assert.AreEqual(0, gold.Average(p => p[0]), .02); }

        // ---- the terem
        [Test]
        public void TheTeremKeepsItsMeasures()
        {
            var s = Of("terem"); double[] Edge(int i) { var v = Enumerable.Range(0, s.Page.Length / 3).Select(k => (double)s.Page[k * 3 + i]).ToList(); return new[] { v.Min(), v.Max() }; } for (int i = 0; i < 3; i += 2) { Assert.Greater(s.All.Min(p => p[i]), Edge(i)[0] - .1); Assert.Less(s.All.Max(p => p[i]), Edge(i)[1] + .1); } Assert.AreEqual(Edge(1)[1], s.All.Max(p => p[1]), .1);
            foreach (var (rgb, x, z, high) in new[] { (0xA8473A, 0.0, -.70, 2.145), (0x4F8A62, -1.33, -.95, 2.545), (0x4F8A62, 1.33, -.45, 2.845) }) { var tent = Enumerable.Range(0, s.Count).Where(k => Has(s, k, rgb)).Select(s.At).Where(p => Math.Abs(p[0] - x) < .12 && Math.Abs(p[2] - z) < .12).ToList(); Assert.AreEqual(high, tent.Max(p => p[1]), .04); }
        }

        // round logs lie before the walls and leave the windows and the door free
        [Test]
        public void LogsLeaveTheWindowsFree()
        {
            var s = Of("terem"); var (page, col) = OLD["terem"]; int panes = 0; foreach (var q in Sculpt.Split(s.Page, col))
            {
                bool pane = q.Faces == 12 && Math.Abs(q.Half(1) - .12) < .002 && Math.Abs(q.Half(0) - .09) < .002, door = q.Faces == 12 && Math.Abs(q.Half(0) - .16) < .002 && Math.Abs(q.Half(1) - .25) < .002; if (!pane && !door) continue; panes++; double way = q.Mid(2) > -.7 && !(Math.Abs(q.Mid(2) + .79) < .02) ? 1 : -1;
                var over = Enumerable.Range(0, s.Count).Where(k => Has(s, k, 0xBB8448)).Select(s.At).Where(p => Math.Abs(p[0] - q.Mid(0)) < q.Half(0) - .004 && Math.Abs(p[1] - q.Mid(1)) < q.Half(1) - .004 && Math.Abs(p[2] - q.Mid(2)) < .08).ToList(); Assert.IsEmpty(over.Select(p => string.Join(" ", p)).Take(2), "before the pane at " + q.Mid(0) + " " + q.Mid(2) + " " + way);
            }
            Assert.AreEqual(11, panes); Assert.Greater(Enumerable.Range(0, s.Count).Count(k => Has(s, k, 0xBB8448)), 1500);
        }

        // one climbs to the door: six steps, each a little higher than the last, and nothing in the way on them
        [Test]
        public void OneClimbsToTheDoor()
        {
            var s = Of("terem"); for (int k = 0; k < 6; k++) { double z = .07 + .156 * k, y = .55 - .092 * k; var on = Enumerable.Range(0, s.Count).Where(i => s.C[i * 3] > s.C[i * 3 + 2] * 2.5).Select(s.At).Where(p => Math.Abs(p[0] + .45) < .22 && Math.Abs(p[2] - z - .08) < .03 && p[1] < y + .05 && p[1] > y - .03).ToList(); Assert.IsNotEmpty(on, "step " + k); Assert.AreEqual(y, on.Max(p => p[1]), .012); }
            var way = s.All.Where(p => Math.Abs(p[0] + .45) < .14 && p[2] > .05 && p[2] < .95 && p[1] > .60 - .59 * (p[2] - .05) + .06 && p[1] < .97); Assert.IsEmpty(way.Select(p => string.Join(" ", p.Select(v => Math.Round(v, 3)))).Distinct().Take(8), "free to walk");
        }

        // the cock stands on the ridge, all of it over the tent, and there is a lantern over the steps
        [Test]
        public void TheCockStandsOnTheRidge()
        {
            var s = Of("terem"); var gold = s.All.Where(p => Math.Abs(p[0]) < .3 && Math.Abs(p[2] + .70) < .3 && p[1] > 2.2).ToList(); Assert.Greater(gold.Count, 400); Assert.That(gold.Max(p => p[1]), Is.InRange(2.45, 2.62)); Assert.AreEqual(Herds.GLOWS, Quayside.Lamp("terem"));
            var glow = Evening.Lin(Herds.GLOWS); var glass = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - glow[i]) < 1e-6)).Select(s.At).ToList(); Assert.Greater(glass.Count, 20); Assert.IsTrue(glass.All(p => Math.Abs(p[0] + .45) < .05 && Math.Abs(p[2] - .40) < .05 && p[1] > .97 && p[1] < 1.1));
        }
    }
}
