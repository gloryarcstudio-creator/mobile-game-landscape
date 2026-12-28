using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1055: the bed of the farm's field with its shed and stack, the yard and the paddock of the people's stable (Core/Farmsteads), and the plants made anew (Core/Crops)
    public class FarmsteadsTests
    {
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public double[] Page; public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At);
        }
        static readonly Dictionary<string, Shape> made = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (made.TryGetValue(type, out var s)) return s; var d = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); s = new Shape { Page = d.pos.Select(v => (double)v).ToArray() }; Assert.IsTrue(Fittings.Strip(type, d.pos, d.col, s.Rest, s.P, s.N, s.C, s.T)); return made[type] = s; }
        static bool Within(double[] p, double x0, double x1, double y0, double y1, double z0, double z1) => p[0] > x0 && p[0] < x1 && p[1] > y0 && p[1] < y1 && p[2] > z0 && p[2] < z1; static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));

        [TestCase("bld_farm", 1500, 5000)]
        [TestCase("bld_farm2", 5000, 13000)]
        [TestCase("bld_stable", 12000, 34000)]
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count);
        }

        // the ridges with the plants (Core/Crops, from .08 up) come out of the soil; the boards hold it in on all four sides
        [Test]
        public void TheSoilLiesInItsBed()
        {
            var s = Of("bld_farm"); var soil = s.All.Where(p => Within(p, -.83, .83, .03, .20, -.83, .83) && !Within(p, .50, .70, 0, 1, -.60, -.40)).ToList(); Assert.Greater(soil.Count, 200); Assert.Less(soil.Average(p => p[1]), .085);
            foreach (var (a, b) in new[] { (0, 1), (0, -1), (2, 1), (2, -1) }) { var rim = s.All.Where(p => p[a] * b > .855 && Math.Abs(p[2 - a]) < .8 && p[1] < .2).ToList(); Assert.IsNotEmpty(s.All.Where(p => p[a] * b > .855 && p[1] < .1)); foreach (var p in rim) Assert.Less(p[1], .11, Told(p)); }
        }

        // the bigger farm: its shed has a roof and a door to the field, and nothing of the page's boxes is left
        [Test]
        public void TheShedAndTheStack()
        {
            var s = Of("bld_farm2"); Assert.That(s.All.Where(p => Within(p, -.82, -.20, .5, 1, -.80, -.28)).Max(p => p[1]), Is.InRange(.74, .90)); Assert.IsNotEmpty(s.All.Where(p => Within(p, -.66, -.42, .1, .45, -.42, -.38))); Assert.That(s.All.Where(p => Within(p, .10, .30, .1, 1, -.75, -.52)).Max(p => p[1]), Is.InRange(.45, .75));
            for (int k = 0; k + 2 < s.Rest.Count; k += 3) { double[] mid = Enumerable.Range(0, 3).Select(a => s.Rest.Skip(k).Take(3).Average(i => s.Page[i * 3 + a])).ToArray(); if (!Within(mid, .30, .90, 0, 1, -.56, -.44)) Assert.Less(mid[1], .30, "only the bars of the plants and the scarecrow's pole stay, and the bars Core/Crops takes: " + Told(mid)); }
        }
        [Test]
        public void ThePennantGoesWithTheWind()
        {
            var s = Of("bld_farm2"); Assert.AreEqual(0, Fittings.Sway("bld_farm2", -.86, 1.1, -.86)); Assert.Greater(Fittings.Sway("bld_farm2", -.55, 1.1, -.86), Fittings.Sway("bld_farm2", -.75, 1.1, -.86)); Assert.AreEqual(0, Fittings.Sway("bld_farm", -.55, 1.1, -.86)); Assert.AreEqual(0, Fittings.Sway("bld_farm2", -.55, .6, -.6), "not the shed");
            Assert.IsNotEmpty(s.All.Where(p => Fittings.Sway("bld_farm2", p[0], p[1], p[2]) > .7)); foreach (var p in s.All) Assert.That(Fittings.Sway("bld_farm2", p[0], p[1], p[2]), Is.InRange(0, 1));
        }

        // the ground of the yard lies over the lawn and falls under it at its rim; nothing of it rises where the cart and the horses stand
        [Test]
        public void TheYardIsLevel()
        {
            var s = Of("bld_stable"); var yard = new List<double[]>(); for (int t = 0; t < s.T.Count; t += 3) { var q = Enumerable.Range(0, 3).Select(i => s.At(s.T[t + i])).ToList(); if (q.All(p => Within(p, -.02, 1.40, -.01, .024, -.50, 1.95)) && s.N[s.T[t] * 3 + 1] > .95) yard.Add(new[] { q.Average(p => p[0]), q.Average(p => p[1]), q.Average(p => p[2]) }); }
            Assert.Greater(yard.Count, 300); Assert.That(yard.Where(p => Within(p, .3, 1.35, -1, 1, 0, 1.5)).Min(p => p[1]), Is.GreaterThan(.015));
        }

        // three bales, the third upon the other two; the page's strings and boxes are gone
        [Test]
        public void TheBalesLieOnOneAnother()
        {
            var s = Of("bld_stable"); var low = s.All.Where(p => Within(p, 1.45, 1.80, .02, .175, -.32, .20)).ToList(); var high = s.All.Where(p => Within(p, 1.45, 1.80, .19, .40, -.25, .12)).ToList(); Assert.Greater(low.Count, 300); Assert.Greater(high.Count, 200); Assert.That(high.Max(p => p[1]), Is.InRange(.35, .40)); foreach (var p in s.All) if (Within(p, 1.30, 1.95, .42, .60, -.35, .25)) Assert.Fail(Told(p));
        }

        // the horse drinks from the trough (its water below the rim) and the fence stands on the page's lines
        [Test]
        public void TheTroughAndTheFence()
        {
            var s = Of("bld_stable"); var trough = s.All.Where(p => Within(p, -1.75, -1.50, 0, .2, 1.18, 1.72)).ToList(); Assert.That(trough.Max(p => p[1]), Is.InRange(.11, .15)); Assert.IsNotEmpty(s.All.Where(p => Within(p, -1.70, -1.54, .095, .115, 1.25, 1.65)));
            foreach (double x in new[] { -1.85, -.15 }) foreach (double y in new[] { .20, .36 }) Assert.Greater(s.All.Count(p => Math.Abs(p[0] - x) < .035 && Math.Abs(p[1] - y) < .035 && p[2] > -.45 && p[2] < 1.9), 30, x + " " + y);
        }

        // an ear is made of grains: many small faces near the tops of the stalks; nothing of a plant lies under its ridge
        [Test]
        public void EarsHaveGrains()
        {
            var d = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == "bld_farm"); var rows = new List<Crops.Row>(); Crops.Bars(d.pos, d.col, rows, new List<int>()); var gold = rows.First(r => r.Gold); var f = new Crops(); f.Sow(new List<Crops.Row> { gold }); int ears = Enumerable.Range(0, f.Sway.Count).Count(k => f.Sway[k] > .84);
            Assert.Greater(ears, 3000); for (int t = 0; t < f.Tri.Count; t += 3) { double[] P(int i) => new double[] { f.Pos[f.Tri[t + i] * 3], f.Pos[f.Tri[t + i] * 3 + 1], f.Pos[f.Tri[t + i] * 3 + 2] }; double[] a = P(0), b = P(1), c = P(2); double L(double[] u, double[] v) => Math.Sqrt((u[0] - v[0]) * (u[0] - v[0]) + (u[1] - v[1]) * (u[1] - v[1]) + (u[2] - v[2]) * (u[2] - v[2])); Assert.Less(Math.Max(L(a, b), Math.Max(L(b, c), L(a, c))), .28, "a stalk is the longest of all"); }
        }
    }
}
