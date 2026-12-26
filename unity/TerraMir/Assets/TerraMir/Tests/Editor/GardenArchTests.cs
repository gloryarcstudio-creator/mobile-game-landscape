using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U939: the arch of the old garden stands on its cell, and one can walk through it
    public class GardenArchTests
    {
        static (List<double> pos, List<double> nor, List<double> col, List<int> tri) Make(Monuments.Of part) { var m = (pos: new List<double>(), nor: new List<double>(), col: new List<double>(), tri: new List<int>()); Assert.IsTrue(Monuments.Make(Monuments.ARCH, part, m.pos, m.nor, m.col, m.tri)); return m; }
        static LandShape World(string name) => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>(name).text));

        [Test]
        public void ItStandsOnGroundWithAWayThrough()
        {
            var m = Make(Monuments.Of.Stone); int n = m.pos.Count / 3; Assert.AreEqual(m.pos.Count, m.nor.Count); Assert.AreEqual(m.pos.Count, m.col.Count); Assert.IsTrue(m.tri.All(k => k >= 0 && k < n)); Assert.Less(m.tri.Count / 3, 9000);
            double X(int k) => m.pos[k * 3]; double Y(int k) => m.pos[k * 3 + 1]; double Z(int k) => m.pos[k * 3 + 2]; var all = Enumerable.Range(0, n).ToArray();
            Assert.That(all.Max(Y), Is.InRange(1.0, 1.25)); Assert.Less(all.Min(Y), -.1); Assert.IsFalse(all.Any(k => Math.Abs(X(k)) < .20 && Math.Abs(Z(k)) < .12 && Y(k) > .06 && Y(k) < .80), "a stone in the way");
            foreach (int side in new[] { -1, 1 }) { var pillar = all.Where(k => X(k) * side > .24 && Math.Abs(Z(k)) < .14).ToArray(); for (double y = .05; y < .95; y += .1) Assert.IsTrue(pillar.Any(k => Y(k) > y) && pillar.Any(k => Y(k) < y)); }
            Assert.IsTrue(all.All(k => Math.Abs(X(k)) < .85 && Math.Abs(Z(k)) < .55), "it stays on its place");
        }

        [Test]
        public void RosesClimbIt()
        {
            var m = Make(Monuments.Of.Wild); int n = m.pos.Count / 3; Assert.IsTrue(m.pos.Concat(m.nor).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && m.col.All(v => v >= 0 && v <= 1) && m.tri.All(k => k >= 0 && k < n)); Assert.Less(m.tri.Count / 3, 9000);
            bool Red(int k) => m.col[k * 3] > .5 && m.col[k * 3 + 1] < m.col[k * 3] * .6; var roses = Enumerable.Range(0, n).Where(Red).ToArray(); Assert.Greater(roses.Length, 200); Assert.Greater(roses.Max(k => m.pos[k * 3 + 1]), .95);
            foreach (var part in new[] { Monuments.Of.Fallen, Monuments.Of.Raised, Monuments.Of.Restored }) Assert.IsFalse(Monuments.Make(Monuments.ARCH, part, new List<double>(), new List<double>(), new List<double>(), new List<int>()));
        }

        // the marks of an old place are nine side by side; the arch has one of its own, and only in the campaign
        [Test]
        public void OnlyTheOldGardenHasOne()
        {
            var land = World("TerraMir/world-u455"); int c = land.Idx(29, 13); CollectionAssert.AreEqual(new[] { c }, Monuments.Arches(land)); for (int j = 63; j <= 65; j++) for (int i = 12; i <= 14; i++) land.Obj[land.Idx(i, j)] = Flora.T_ARCH;
            CollectionAssert.AreEqual(new[] { c }, Monuments.Arches(land)); land.Obj[c] = 0; CollectionAssert.IsEmpty(Monuments.Arches(land)); CollectionAssert.IsEmpty(Monuments.Arches(World("TerraMir/world")));
        }
    }
}
