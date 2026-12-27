using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U992: the boat station's deck, doors, oars, boat and awning (Core/Boathouse); the tall windows of the manor (Core/Joinery)
    public class BoathouseTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; }
        static void Sound(Shape s)
        {
            Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.AreEqual(0, s.T.Count % 3); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count); foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v));
        }
        static MeshData page; static MeshData Page => page ?? (page = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(d => d.name == "bld_boats"));
        static Shape made; static Shape Made { get { if (made != null) return made; made = new Shape(); Assert.IsTrue(Fittings.Strip("bld_boats", Page.pos, Page.col, made.Rest, made.P, made.N, made.C, made.T)); return made; } }
        static IEnumerable<double[]> In(double x0, double x1, double y0, double y1, double z0, double z1) { var s = Made; for (int k = 0; k < s.Count; k++) { double x = s.P[k * 3], y = s.P[k * 3 + 1], z = s.P[k * 3 + 2]; if (x >= x0 && x <= x1 && y >= y0 && y <= y1 && z >= z0 && z <= z1) yield return new[] { x, y, z }; } }

        [Test]
        public void WhatTakesTheirPlaceIsSound()
        {
            Sound(Made); Assert.That(Made.Count, Is.InRange(6000, 22000)); Assert.AreEqual(4 * 12 + 4 * 12 + 3 * 32 + 5 * 12 + 2 * 32 + 36 + 64, Page.n / 3 - Made.Rest.Count / 3, "lines, oars, boat, its insides, pot, awning, rope"); Assert.AreEqual("bld_boats", Page.name);
        }

        // the boards cover the page's deck from its paving to the beam at the edge and lie as high as that beam
        [Test]
        public void TheDeckIsLaidWithBoards()
        {
            var top = In(-2, 2, .070, .090, 0, 1).ToList(); Assert.Greater(top.Count, 500); Assert.AreEqual(-1.95, top.Min(p => p[0]), .01); Assert.AreEqual(1.95, top.Max(p => p[0]), .01); Assert.AreEqual(Herds.DECK_FROM, top.Min(p => p[2]), .01); Assert.AreEqual(Herds.DECK_TO, top.Max(p => p[2]), .01); Assert.Less(top.Max(p => p[1]), Herds.DECK_TOP + .006);
        }

        // both leaves close the opening and stay in its frame
        [Test]
        public void TheBoathouseHasDoors()
        {
            var d = In(-1.6, -.57, .05, .72, -.43, -.35).ToList(); Assert.Greater(d.Count, 400); Assert.AreEqual(-1.47, d.Min(p => p[0]), .02); Assert.AreEqual(-.63, d.Max(p => p[0]), .02); Assert.Less(d.Max(p => p[2]), -.38, "nothing sticks out far");
        }

        [Test]
        public void TheOarsLeanOnTheWallUnderTheEaves()
        {
            var o = In(-.56, -.28, .02, 1.2, -.46, -.27).ToList(); Assert.Greater(o.Count, 100); Assert.Less(o.Max(p => p[1]), .90); Assert.Less(o.Min(p => p[1]), .10); Assert.Greater(o.Min(p => p[2]), -.450, "not in the wall"); double high = o.Where(p => p[1] > .75).Average(p => p[2]), low = o.Where(p => p[1] < .2).Average(p => p[2]); Assert.Less(high, low - .08);
        }

        // keel up on both trestles, whose tops are at .32
        [Test]
        public void TheBoatLiesOnItsTrestles()
        {
            var b = In(.02, .38, .25, .60, -1.60, -.75).ToList(); Assert.Greater(b.Count, 600); foreach (double z in new[] { -1.45, -.90 }) Assert.AreEqual(.32, b.Where(p => Math.Abs(p[2] - z) < .05).Min(p => p[1]), .035, "at " + z); Assert.That(b.Max(p => p[1]), Is.InRange(.49, .53)); var keel = b.Where(p => p[1] > .50).ToList(); Assert.Less(keel.Max(p => Math.Abs(p[0] - .2)), .08, "the keel is above");
        }

        [Test]
        public void TheAwningHangsOverTheCounter()
        {
            var a = In(.96, 1.68, .50, .78, -.98, -.64).ToList(); Assert.Greater(a.Count, 300); Assert.AreEqual(.99, a.Min(p => p[0]), .02); Assert.AreEqual(1.65, a.Max(p => p[0]), .02); double back = a.Where(p => p[2] < -.95).Max(p => p[1]), front = a.Where(p => p[2] > -.67).Max(p => p[1]); Assert.Greater(back, front + .1, "the rain runs off");
        }

        [Test]
        public void TheManorHasWindowsWithBars()
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == "manor"); var all = Joinery.Find(b.Pos, b.Col, "manor").Where(q => !q.Door).ToList(); Assert.AreEqual(1 + 6 + 4 + 4 + 4, all.Count, "above the portico, before, behind, at the sides, in both wings"); Assert.IsTrue(all.All(q => !q.New && !q.Pale)); Assert.AreEqual(1, Joinery.Find(b.Pos, b.Col).Count(q => !q.Door), "without its name only the square one");
            var s = new Shape(); Assert.IsTrue(Joinery.Make(b.Pos, b.Col, s.P, s.N, s.C, s.T, "manor")); Sound(s);
        }
    }
}
