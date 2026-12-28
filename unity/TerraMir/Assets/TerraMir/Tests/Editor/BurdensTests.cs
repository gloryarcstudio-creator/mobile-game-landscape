using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1025: what the residents carry (Core/Burdens)
    public class BurdensTests
    {
        static Folk.Person Bearer(string what, int many = 2, string at = null, bool raw = false) => new Folk.Person { CarryR = what, CarryN = many, Load = raw, Role = at == null ? null : new Building { T = at, Done = true } };

        [TestCase("wood", 2, "lumber", Burdens.LOGS)] [TestCase("wood", 2, null, Burdens.LOGS)] [TestCase("stone", 3, "quarry", Burdens.STONES)] [TestCase("planks", 2, "sawmill", Burdens.BOARDS)] [TestCase("furn", 1, "carpenter", Burdens.CHAIR)] [TestCase("cloth", 1, "weaver", Burdens.CLOTH)]
        [TestCase("food", 2, "gather", Burdens.BERRIES)] [TestCase("food", 3, "gather", Burdens.FRUIT)] [TestCase("food", 1, null, Burdens.BERRIES)] [TestCase("food", 3, "farm", Burdens.GREENS)] [TestCase("food", 2, "fisher", Burdens.FISH)] [TestCase("food", 5, "bakery", Burdens.LOAVES)]
        public void ItIsSeenWhatTheyBring(string what, int many, string at, string load) => Assert.AreEqual(load, Burdens.Of(Bearer(what, many, at)));

        [Test]
        public void WhatTheyFetchAndTheBasketFromThePier()
        {
            Assert.IsNull(Burdens.Of(Bearer(null))); Assert.IsNull(Burdens.Of(Bearer(null, 0, "farm"))); Assert.AreEqual(Burdens.LOGS, Burdens.Of(Bearer(null, 0, "sawmill", true))); Assert.AreEqual(Burdens.FLOUR, Burdens.Of(Bearer(null, 0, "bakery", true))); Assert.AreEqual(Burdens.BOARDS, Burdens.Of(Bearer(null, 0, "carpenter", true)));
            var f = Bearer("food", 6); f.BayParcel = true; Assert.AreEqual(Burdens.FISH, Burdens.Of(f)); foreach (var r in Folk.PackCol.Keys) CollectionAssert.Contains(Burdens.ALL, Burdens.Of(Bearer(r)), r);
        }

        [Test]
        public void TheCardSaysIt()
        {
            var rig = new SceneRig(); var f = rig.folk.People[0]; f.State = "walk"; f.Next = "deposit"; f.CarryR = "food"; f.CarryN = 2; f.Role = new Building { T = "fisher", Done = true }; string Now(int art) { rig.land.ArtRevision = art; return new Doings(rig.land, rig.sites, rig.folk, null).Now(f); }
            Assert.AreEqual("несёт рыбу на склад", Now(455)); Assert.AreEqual("несёт еду на склад", Now(0)); f.CarryR = "wood"; Assert.AreEqual("несёт дерево на склад", Now(455)); f.CarryR = null; f.Role.T = "bakery"; f.Load = true; f.JobKind = "bake"; f.Next = "work"; Assert.AreEqual("несёт муку в пекарню", Now(455)); Assert.AreEqual("идёт на работу", Now(0));
            foreach (var at in Folk.PROC.Keys) { f.Role.T = at; StringAssert.StartsWith("несёт ", Burdens.Words(f), at); } f.Load = false; Assert.IsNull(Burdens.Words(f));
        }

        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public IEnumerable<double[]> At() { for (int k = 0; k < P.Count; k += 3) yield return new[] { P[k], P[k + 1], P[k + 2] }; } }
        static Shape Of(string load) { var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(Ornaments.Strip(load, new float[0], new float[0], new List<int>(), s.P, s.N, s.C, s.T), load); Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s; }

        static readonly string[] LOADS = Burdens.ALL;
        [TestCaseSource(nameof(LOADS))]
        public void Shapes(string load)
        {
            var s = Of(load); int n = s.P.Count / 3; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < n); foreach (double v in s.P.Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v)); Assert.That(s.T.Count / 3, Is.InRange(100, 5400), load);
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, load); Assert.That(s.At().Min(p => p[1]), Is.InRange(.08, .30), "over the ground"); Assert.Less(s.At().Max(p => p[1]), .43); Assert.Less(s.At().Max(p => Math.Max(Math.Abs(p[0]), Math.Abs(p[2]))), .31);
        }

        [TestCaseSource(nameof(LOADS))]
        public void ItIsNotInTheirBodyNorInTheirHead(string load)
        {
            foreach (var p in Of(load).At())
            {
                if (p[1] > .12 && p[1] < .255) Assert.Greater(Math.Pow(p[0] / .076, 2) + Math.Pow(p[2] / .062, 2), 1, $"{load}: {p[0]:F3} {p[1]:F3} {p[2]:F3} in the body"); double head = Math.Sqrt(p[0] * p[0] + Math.Pow(p[1] - .380, 2) + p[2] * p[2]); Assert.Greater(head, .072, $"{load}: {p[0]:F3} {p[1]:F3} {p[2]:F3} in the head");
            }
        }

        [TestCaseSource(nameof(LOADS))]
        public void TheHandsHoldIt(string load)
        {
            Burdens.Hold(load, out var right, out var left); Assert.IsTrue(right.HasValue); Assert.Less(right.Value.X, 0); Assert.AreEqual(load == Burdens.BOARDS, !left.HasValue, "the boards need one hand"); if (left.HasValue) Assert.AreEqual(-right.Value.X, left.Value.X, 1e-12); var all = Of(load).At().ToList();
            foreach (var h in new[] { right, left }) if (h is Grips.At q)
            {
                double x = Math.Abs(q.X) - Grips.ARM_X, y = q.Y - Grips.ARM_Y; Assert.Less(Math.Sqrt(x * x + y * y + q.Z * q.Z), FigureShape.ARM + .02, "within reach");
                bool boards = load == Burdens.BOARDS; Assert.Less(all.Min(p => Math.Sqrt(Math.Pow(p[0] - q.X, 2) + Math.Pow(p[1] - q.Y + (boards ? .075 * (q.Z - p[2]) : 0), 2) + (boards ? 0 : Math.Pow(p[2] - q.Z, 2)))), .032, "at the thing");      // the boards have no corners there: along them
            }
        }
    }
}
