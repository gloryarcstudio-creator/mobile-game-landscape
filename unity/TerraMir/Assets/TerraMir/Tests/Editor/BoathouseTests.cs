using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U992: the boat station's deck, doors, oars, boat and awning (Core/Boathouse); the tall windows of the manor (Core/Joinery). Step U993: the ship on the shipyard's slip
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

        const int HOUSES = 564;      // step U1054 (Core/Boatsheds)
        [Test]
        public void WhatTakesTheirPlaceIsSound()
        {
            Sound(Made); Assert.That(Made.Count, Is.InRange(20000, 60000)); Assert.AreEqual(4 * 12 + 4 * 12 + 3 * 32 + 5 * 12 + 2 * 32 + 36 + 64 + HOUSES, Page.n / 3 - Made.Rest.Count / 3, "lines, oars, boat, its insides, pot, awning, rope; the houses, the bench, the trestles, the jetty"); Assert.AreEqual("bld_boats", Page.name);
        }

        // the boards cover the page's deck from its paving to the beam at the edge and lie as high as that beam
        [Test]
        public void TheDeckIsLaidWithBoards()
        {
            var top = In(-2, 2, .070, .090, 0, 1).Where(p => Math.Abs(p[0] + 1.2) > .35 || Math.Abs(p[2] - .55) > .25).ToList();      // but for the feet of the bench
             Assert.Greater(top.Count, 500); Assert.AreEqual(-1.95, top.Min(p => p[0]), .01); Assert.AreEqual(1.95, top.Max(p => p[0]), .01); Assert.AreEqual(Herds.DECK_FROM, top.Min(p => p[2]), .01); Assert.AreEqual(Herds.DECK_TO, top.Max(p => p[2]), .01); Assert.Less(top.Max(p => p[1]), Herds.DECK_TOP + .006);
        }

        // both leaves close the opening and stay in its frame
        [Test]
        public void TheBoathouseHasDoors()
        {
            var d = In(-1.495, -.57, .05, .72, -.43, -.35).ToList(); Assert.Greater(d.Count, 400); Assert.AreEqual(-1.47, d.Min(p => p[0]), .02); Assert.AreEqual(-.63, d.Max(p => p[0]), .02); Assert.Less(d.Max(p => p[2]), -.38, "nothing sticks out far");
        }

        [Test]
        public void TheOarsLeanOnTheWallUnderTheEaves()
        {
            var o = In(-.56, -.335, .02, .900, -.46, -.27).ToList(); Assert.Greater(o.Count, 100); Assert.That(o.Max(p => p[1]), Is.InRange(.80, .895), "under the gable"); Assert.Less(o.Min(p => p[1]), .10); Assert.Greater(o.Where(p => p[1] > .14 && p[1] < .89).Min(p => p[2]), -.450, "not in the wall"); double high = o.Where(p => p[1] > .75 && p[1] < .89).Average(p => p[2]), low = o.Where(p => p[1] < .2 && p[2] > -.40).Average(p => p[2]); Assert.Less(high, low - .08);
        }

        // keel up on both trestles, whose tops are at .32
        [Test]
        public void TheBoatLiesOnItsTrestles()
        {
            var b = In(.02, .38, .3202, .60, -1.60, -.75).ToList(); Assert.Greater(b.Count, 600); foreach (double z in new[] { -1.45, -.90 }) Assert.AreEqual(.32, b.Where(p => Math.Abs(p[2] - z) < .05).Min(p => p[1]), .035, "at " + z); Assert.That(b.Max(p => p[1]), Is.InRange(.49, .53)); var keel = b.Where(p => p[1] > .50).ToList(); Assert.Less(keel.Max(p => Math.Abs(p[0] - .2)), .08, "the keel is above");
        }

        [Test]
        public void TheAwningHangsOverTheCounter()
        {
            var a = In(.96, 1.68, .50, .78, -.98, -.64).Where(p => p[2] > -.86 || p[0] > .985 && p[0] < 1.655).ToList(); Assert.Greater(a.Count, 300); Assert.AreEqual(.99, a.Min(p => p[0]), .02); Assert.AreEqual(1.65, a.Max(p => p[0]), .02); double back = a.Where(p => p[2] < -.95).Max(p => p[1]), front = a.Where(p => p[2] > -.67).Max(p => p[1]); Assert.Greater(back, front + .1, "the rain runs off");
        }

        // step U993: the ship on the shipyard's slip
        static Shape yard; static MeshData yardPage; static Shape Yard { get { if (yard != null) return yard; yardPage = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(d => d.name == "bld_shipyard"); yard = new Shape(); Assert.IsTrue(Fittings.Strip("bld_shipyard", yardPage.pos, yardPage.col, yard.Rest, yard.P, yard.N, yard.C, yard.T)); return yard; } }

        [Test]
        public void TheShipyardIsSound()
        {
            Sound(Yard); Assert.That(Yard.Count, Is.InRange(12000, 60000)); Assert.AreEqual(2 * 12 + 6 * 12 + 3 * 80 + 2 * 32 + 100 + 3 * 28 + HALL, yardPage.n / 3 - Yard.Rest.Count / 3, "the flag, the box of a ship with its hoops, casks, the rope, the logs; the hall's roof, gate and corners, the crane"); double low = 9, far = 0; for (int k = 0; k < Yard.Count; k++) { if (Math.Max(Math.Abs(Yard.P[k * 3]), Math.Abs(Yard.P[k * 3 + 2])) < 1.7) low = Math.Min(low, Yard.P[k * 3 + 1]); if (Yard.P[k * 3 + 1] < .9) far = Math.Max(far, Math.Max(Math.Abs(Yard.P[k * 3]), Math.Abs(Yard.P[k * 3 + 2]))); } Assert.Greater(low, .045, "nothing under the paving but the kerb"); Assert.Less(far, 2.06, "nothing beyond it");
        }

        const int HALL = 204;      // step U1053: triangles of the hall and of the crane

        // it lies on the keel blocks between the rails, does not come into the wall behind, and is lower than the crane's load; since step U1260 it is drawn by the scene (Core/Shipwrights), the yard's own model has none
        static List<double[]> Ship(int step) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(new Shipbook { Step = step }.Model, p, n, c, t); var at = new List<double[]>(); for (int k = 0; k < p.Count; k += 3) at.Add(new[] { p[k], p[k + 1], p[k + 2] }); return at; }

        [TestCase(0), TestCase(Shipbook.BEGUN), TestCase(Shipbook.ALL)]
        public void TheShipLiesOnItsSlip(int step)
        {
            var ship = Ship(step); Assert.AreEqual(.225, ship.Min(p => p[1]), .02); Assert.Less(ship.Max(p => p[1]), .95); Assert.Greater(ship.Min(p => p[2]), -.30, "before the doors"); Assert.Less(ship.Max(p => p[2]), 1.80); Assert.AreEqual(ship.Max(p => p[0]), -ship.Min(p => p[0]), .03, "as wide to the left as to the right");
            int yards = 0; for (int k = 0; k < Yard.Count; k++) { double x = Yard.P[k * 3], y = Yard.P[k * 3 + 1], z = Yard.P[k * 3 + 2]; if (Math.Abs(x) < .46 && y > .30 && y < 1.0 && z > 0 && z < 1.8) yards++; } Assert.AreEqual(0, yards, "nothing of the yard stands where the ship is");
        }

        // at first the lower planks have come farther than the upper ones, none of these stands yet
        [Test]
        public void TheShipIsHalfPlanked() { int n = Shipbook.Of(Shipbook.BEGUN, Shipbook.PLANK); var many = new int[Skiffs.STRAKES]; for (int k = 0; k < n; k++) many[Shipbook.Order[k] / Skiffs.LENGTHS]++; Assert.AreEqual(Skiffs.LENGTHS, many[0]); Assert.AreEqual(0, many[Skiffs.STRAKES - 1]); for (int k = 1; k < many.Length; k++) Assert.LessOrEqual(many[k], many[k - 1]); }

        [Test]
        public void TheManorHasWindowsWithBars()
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == "manor"); var all = Joinery.Find(b.Pos, b.Col, "manor").Where(q => !q.Door).ToList(); Assert.AreEqual(1 + 6 + 4 + 4 + 4, all.Count, "above the portico, before, behind, at the sides, in both wings"); Assert.IsTrue(all.All(q => !q.New && !q.Pale)); Assert.AreEqual(1, Joinery.Find(b.Pos, b.Col).Count(q => !q.Door), "without its name only the square one");
            var s = new Shape(); Assert.IsTrue(Joinery.Make(b.Pos, b.Col, s.P, s.N, s.C, s.T, "manor")); Sound(s);
        }
    }
}
