using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1077: the harbour office (Core/Customs)
    public class CustomsTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static Shape made;
        static Shape Office() { if (made != null) return made; var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == Customs.NAME); var s = new Shape { Page = (float[])b.pos.Clone() }; Hips.Straighten(Customs.NAME, s.Page); Assert.IsTrue(Fittings.Strip(Customs.NAME, s.Page, b.col, s.Rest, s.P, s.N, s.C, s.T)); return made = s; }
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));
        static bool Paint(Shape s, int k, int rgb) => Math.Abs(Evening.ToSrgb(s.C[k * 3]) * 255 - (rgb >> 16 & 255)) < 1.6 && Math.Abs(Evening.ToSrgb(s.C[k * 3 + 1]) * 255 - (rgb >> 8 & 255)) < 1.6 && Math.Abs(Evening.ToSrgb(s.C[k * 3 + 2]) * 255 - (rgb & 255)) < 1.6;

        [Test]
        public void TheHouse()
        {
            var s = Office(); Assert.That(s.T.Count / 3, Is.InRange(9000, 29000)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            foreach (var p in s.All) if (Math.Abs(p[0]) > 1.02 || p[2] > 1.10 || p[2] < -.82 || p[1] < -.05 || p[1] > 2.40) Assert.Fail(Told(p)); Assert.Greater(s.Rest.Count, 0, "the walls stay"); Assert.IsFalse(s.Rest.Any(k => s.Page[k * 3 + 1] > Customs.WALLS + .01), "nothing of the page's roof, tower and chimney");
        }

        // the windows: every pane has the colour that shines in the evening, looks outwards and has nothing solid before it but its cross and its curtains
        [Test]
        public void TheWindowsShine()
        {
            var s = Office(); var at = new List<double>(); var kind = new List<int>(); foreach (int k in s.T) at.AddRange(s.At(k)); for (int t = 0; t < s.T.Count; t += 3) kind.Add(Paint(s, s.T[t], Customs.PANE) ? Quayside.PANE : Paint(s, s.T[t], Herds.GLOWS) ? Quayside.LANTERN : Quayside.NONE);
            var lights = Quayside.Find(at, kind); Assert.AreEqual(1, lights.Count(l => l.Kind == Quayside.LANTERN), "the lantern by the door"); var panes = lights.Where(l => l.Kind == Quayside.PANE).ToList(); Assert.AreEqual(12, panes.Count, string.Join("; ", panes.Select(l => Told(new[] { l.X, l.Y, l.Z }))));
            foreach (var l in panes) { bool tower = l.X > Customs.WIDE + .02 || l.Z < -Customs.DEEP - .02 && l.X > .2; double ax = tower ? l.X - Customs.TOWERX : l.X, az = tower ? l.Z - Customs.TOWERZ : l.Z; Assert.Greater(l.Nx * ax + l.Nz * az, 0, "it looks out: " + Told(new[] { l.X, l.Y, l.Z })); Assert.That(l.Size, Is.InRange(.03, .15)); }
        }

        // the stairs: seven steps of nearly one height from the deck to the balcony, as wide as a person, and nobody bumps against the balcony on them
        [Test]
        public void TheStairsLeadToTheBalcony()
        {
            var s = Office(); var tops = new List<double>(); for (int k = 0; k < s.Count; k++) if (s.N[k * 3 + 1] > .99 && Math.Abs(Math.Abs(s.P[k * 3] - .605) - .151) < .005 && s.P[k * 3 + 2] > Customs.DEEP + .01 && s.P[k * 3 + 1] > .1 && s.P[k * 3 + 1] < .87) tops.Add(Math.Round(s.P[k * 3 + 1], 3));
            var steps = tops.GroupBy(y => y).Where(g => g.Count() >= 4).Select(g => g.Key).OrderBy(y => y).ToList(); Assert.AreEqual(7, steps.Count, string.Join(" ", steps)); for (int k = 1; k < steps.Count; k++) Assert.AreEqual(.107, steps[k] - steps[k - 1], .011); Assert.AreEqual(Customs.FLOOR, steps.Last(), .002);
            foreach (var p in s.All) if (Math.Abs(p[0] - .605) < .11 && p[2] > .60 && p[2] < .99) { double foot = .178 + .115 * (.975 - p[2]) / .075; if (p[1] > foot + .10 && p[1] < Customs.FLOOR + .35 && p[1] < 1.08) Assert.Fail("in the way: " + Told(p)); }
        }

        // the tower: its stones stand round it on the outside, and what is hidden in the house was not made
        [Test]
        public void TheTowerIsRound()
        {
            var s = Office(); double Far(double[] p) => TerraMath.JsHypot(p[0] - Customs.TOWERX, p[2] - Customs.TOWERZ); var wall = s.All.Where(p => Far(p) < Customs.TOWER + .012 && Far(p) > Customs.TOWER - .006 && p[1] < 1.3).ToList(); Assert.Greater(wall.Count, 1200);
            foreach (double a in new[] { Math.PI / 2, 2.2, 2.9 }) Assert.IsTrue(wall.Any(p => Math.Abs(Math.Atan2(p[0] - Customs.TOWERX, p[2] - Customs.TOWERZ) - a) < .15), "to the side " + a); Assert.IsTrue(s.All.Any(p => p[1] > 2.2 && Far(p) < .12), "the ship turns over it"); Assert.Greater(s.All.Where(p => Far(p) < .1).Max(p => p[1]), 2.25);
        }

        // the round tiles along a ridge are no wood, though they are as brown
        [Test]
        public void TheRidgeIsNoWood()
        {
            var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == Customs.NAME); var pos = new List<double>(); Planks.Listen(); Assert.IsTrue(Fittings.Strip(Customs.NAME, b.pos, b.col, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()));
            var grain = new HashSet<int>(Planks.Grain(pos, .5).At); Assert.Greater(grain.Count, 4000, "the timbers"); int ridge = 0; for (int k = 0; k < pos.Count / 3; k++) if (Math.Abs(pos[k * 3]) < .03 && pos[k * 3 + 1] > 1.70 && Math.Abs(pos[k * 3 + 2]) < .6) { ridge++; Assert.IsFalse(grain.Contains(k), "wood on the ridge"); }
            Assert.Greater(ridge, 60);
        }
    }
}
