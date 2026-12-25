using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U740: the dandelions have the size of the exported ones, so that the scene stands right
    public class BloomsTests
    {
        [Test]
        public void ADandelionIsAsLargeAsThePages()
        {
            var all = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes);
            foreach (var type in new[] { Blooms.CLOCK, Blooms.STEM, Blooms.YELLOW, Blooms.SEED })
            {
                Assert.IsTrue(Blooms.Is(type)); var m = all.First(b => b.Type == type); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Blooms.Shape(type, pos, nor, col, tri));
                Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.AreEqual(0, tri.Count % 3); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3)); Assert.Less(tri.Count / 3, 700, "a hundred of them stand on the meadow"); Assert.IsTrue(col.All(c => c >= 0 && c <= 1)); Assert.IsFalse(pos.Concat(nor).Any(x => double.IsNaN(x)));
                for (int k = 0; k < nor.Count; k += 3) Assert.AreEqual(1, nor[k] * nor[k] + nor[k + 1] * nor[k + 1] + nor[k + 2] * nor[k + 2], 1e-6);
                double top = Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + 1]), low = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + 1]), was = 0, foot = 9; for (int k = 0; k < m.N; k++) { was = Math.Max(was, m.Pos[k * 3 + 1]); foot = Math.Min(foot, m.Pos[k * 3 + 1]); }
                Assert.AreEqual(was, top, .012, type); Assert.AreEqual(foot, low, .02, type);
            }
            Assert.IsFalse(Blooms.Is("rs_dn_other")); Assert.IsFalse(Blooms.Shape("cow", new List<double>(), new List<double>(), new List<double>(), new List<int>()));
        }

        [Test]
        public void ARowOfHayIsAsLongAsThePages()
        {
            var m = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(b => b.Type == Blooms.HAY); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Blooms.Shape(Blooms.HAY, pos, nor, col, tri));
            Assert.Less(tri.Count / 3, 330, "ninety of them lie on the meadow"); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3)); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(col.All(c => c > .3 && c <= 1));
            for (int i = 0; i < 3; i++)
            {
                double low = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + i]), high = Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + i]), was = Enumerable.Range(0, m.N).Min(k => m.Pos[k * 3 + i]), top = Enumerable.Range(0, m.N).Max(k => m.Pos[k * 3 + i]);
                Assert.AreEqual(was, low, i == 2 ? .08 : .03, "axis " + i); Assert.AreEqual(top, high, i == 2 ? .08 : .03, "axis " + i);
            }
        }
    }
}
