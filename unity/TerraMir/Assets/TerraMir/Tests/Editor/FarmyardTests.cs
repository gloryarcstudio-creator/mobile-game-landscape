using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1037: the rabbits' hutch, the goat's place and the water mill with its wheel (Core/Farmyard)
    public class FarmyardTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            public IEnumerable<int> In(double x0, double x1, double y0, double y1, double z0, double z1) => Enumerable.Range(0, P.Count / 3).Where(k => P[k * 3] >= x0 && P[k * 3] <= x1 && P[k * 3 + 1] >= y0 && P[k * 3 + 1] <= y1 && P[k * 3 + 2] >= z0 && P[k * 3 + 2] <= z1);
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_65", 11500)] [TestCase("bare_65", 11500)] [TestCase("dec_66", 7000)] [TestCase("bare_66", 7000)] [TestCase("dec_86", 17500)] [TestCase("bare_86", 12000)] [TestCase("millwheel", 6500)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(1, most));
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            if (type == "bare_65" || type == "bare_66") { Assert.That(s.Low(1), Is.InRange(-.05, .01), "on the ground"); foreach (int i in new[] { 0, 2 }) Assert.Less(Math.Max(s.High(i), -s.Low(i)), .5, "in its cell"); }
        }

        [Test]
        public void TheRabbitsFindTheirWay()
        {
            // where Core/Pens lets them hop: up to .34 to each side, and round the hutch's corner to its door; nothing higher than the ramp stands there, but the fence keeps them in
            var s = Of("bare_65"); Assert.AreEqual(0, s.In(-.02, .30, .012, .4, -.30, .30).Count(), "the pen is free"); Assert.AreEqual(0, s.In(-.33, -.02, .012, .4, .015, .33).Count(), "and before the hutch");
            var door = s.In(-.24, -.17, .09, .14, -.10, -.085).ToList(); Assert.Greater(door.Count, 0); Assert.IsTrue(s.In(-.2300, -.1800, .11, .14, -.0950, -.0850).All(k => s.C[k * 3] < .05), "a dark door");
            foreach (int a in new[] { -1, 1 }) foreach (int i in new[] { 0, 1, 2 }) Assert.Greater(s.In(a * .43 - .03, a * .43 + .03, .14, .19, (i - 1) * .43 - .03, (i - 1) * .43 + .03).Count(), 0, "a post");
        }

        [Test]
        public void NothingStandsWhereTheGoatWalks()
        {
            var s = Of("bare_66"); for (int k = 0; k < s.P.Count / 3; k++) if (s.P[k * 3 + 1] > .01) Assert.Less(Math.Sqrt(s.P[k * 3] * s.P[k * 3] + s.P[k * 3 + 2] * s.P[k * 3 + 2]), Farmyard.INNER, "inside the round of the rope");
            Assert.That(s.In(-.02, .02, .10, .20, -.02, .02).Max(k => s.P[k * 3 + 1]), Is.InRange(.14, .16), "the peg, the rope is tied .13 up");
        }

        [Test]
        public void TheWheelTurnsBetweenTheMillAndItsTrestle()
        {
            var mill = Of("bare_86"); var wheel = Of("millwheel"); double far = 0; for (int k = 0; k < wheel.P.Count / 3; k++) far = Math.Max(far, Math.Sqrt(wheel.P[k * 3] * wheel.P[k * 3] + wheel.P[k * 3 + 1] * wheel.P[k * 3 + 1]));
            Assert.That(far, Is.InRange(.42, .47), "the drops of Core/Waterwheel leave it at .42"); double z = Waterwheel.HUB_Z;
            // the paddles and rims (the axle is thinner than .06) keep clear of all that stands
            double lo = double.MaxValue, hi = double.MinValue; for (int k = 0; k < wheel.P.Count / 3; k++) if (Math.Sqrt(wheel.P[k * 3] * wheel.P[k * 3] + wheel.P[k * 3 + 1] * wheel.P[k * 3 + 1]) > .062) { lo = Math.Min(lo, wheel.P[k * 3 + 2]); hi = Math.Max(hi, wheel.P[k * 3 + 2]); }
            for (int k = 0; k < mill.P.Count / 3; k++) { double x = mill.P[k * 3], y = mill.P[k * 3 + 1] - Waterwheel.HUB_Y, d = mill.P[k * 3 + 2] - z; if (Math.Sqrt(x * x + y * y) < far + .005) Assert.IsTrue(d < lo - .002 || d > hi + .002, "free of the wheel " + x + " " + y + " " + d); }
            // the axle lies in both bearings
            Assert.Less(z + wheel.Low(2), .4080, "in the wall's block"); Assert.Greater(z + wheel.High(2), .7950, "on the trestle"); Assert.Greater(mill.In(-.05, .05, .02, .12, .78, .84).Count(), 0);
            // round: as heavy on every side
            for (int q = 0; q < 8; q++) { double w = q * Math.PI / 4 + .1, m = 0; for (int k = 0; k < wheel.P.Count / 3; k++) m = Math.Max(m, wheel.P[k * 3] * Math.Cos(w) + wheel.P[k * 3 + 1] * Math.Sin(w)); Assert.Greater(m, .43); }
            Assert.IsTrue(Of("dec_86").P.Count >= mill.P.Count + wheel.P.Count, "the catalogue's picture has the wheel");
        }

        [Test]
        public void TheOnlookerStandsBeforeTheMill()
        {
            // Core/Folk puts whoever looks at the wheel to (.38, .30): a body of .10 round
            var s = Of("bare_86"); foreach (int k in Enumerable.Range(0, s.P.Count / 3)) if (s.P[k * 3 + 1] > .02 && s.P[k * 3 + 1] < .45) Assert.Greater(Math.Sqrt(Math.Pow(s.P[k * 3] - .38, 2) + Math.Pow(s.P[k * 3 + 2] - .30, 2)), .070, "free for a resident");
        }

        [Test]
        public void TheMillsWindowGivesLight()
        {
            var s = Of("bare_86"); double w = Bathhouse.PANE_W * Farmyard.PANE, h = Bathhouse.PANE_H * Farmyard.PANE; var glass = s.In(Farmyard.PANE_X - .043, Farmyard.PANE_X + .043, Farmyard.PANE_Y - .033, Farmyard.PANE_Y + .033, .39, Farmyard.PANE_Z).ToList(); Assert.Greater(glass.Count, 0);
            Assert.Less(w, .047 + .006); Assert.Less(h, .042); Assert.Greater(Farmyard.PANE_Z, .4040 - 1e-9, "before the glass"); Assert.Less(Farmyard.PANE_Z, .4110, "behind the frame's face");
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat };
            int c = Enumerable.Range(0, land.Obj.Length).First(k => land.Obj[k] == 0 && !rig.lands.Hidden(k) && k / land.W > 5); var at = new List<double[]>(); Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); int before = at.Count; land.Obj[c] = Folk.T_WATERWHEEL; land.ObjVersion++; Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at);
            Assert.AreEqual(before + 1, at.Count); at.Clear(); Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 0, at); Assert.AreEqual(0, at.Count, "not by day");
        }
    }
}
