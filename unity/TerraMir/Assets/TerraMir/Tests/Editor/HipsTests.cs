using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U785: hipped roofs whose base was a rhombus
    public class HipsTests
    {
        [Serializable] public class M { public string name; public float[] pos; }
        [Serializable] public class S { public M[] meshes; }
        static Dictionary<string, float[]> all;
        static Dictionary<string, float[]> All()
        {
            if (all != null) return all; all = new Dictionary<string, float[]>(); foreach (var m in JsonUtility.FromJson<S>(Resources.Load<TextAsset>("TerraMir/meshes").text).meshes) all[m.name] = m.pos; foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) all[b.Type] = b.Pos;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes)) all[b.Type] = b.Pos; return all;
        }

        // half the sides of the roof over the middle of its walls: it covers them on every side
        [TestCase("bld_sawmill", .75, .425)]
        [TestCase("bld_bakery", .60, .475)]
        [TestCase("bld_weaver", .55, .425)]
        [TestCase("bld_carpenter", .60, .40)]
        [TestCase("garden", .50, .40)]
        [TestCase("bld_museum", .68, .50)]
        public void TheRoofCoversTheWallsOnEverySide(string type, double wide, double deep)
        {
            var p = (float[])All()[type].Clone(); var old = (float[])p.Clone(); var moved = Hips.Straighten(type, p); Assert.IsNotNull(moved, type); Assert.AreEqual(36, moved.Count, type); double top = moved.Max(k => p[k * 3 + 1]), low = moved.Min(k => p[k * 3 + 1]); int tip = moved.First(k => p[k * 3 + 1] > top - .001);
            var rim = moved.Where(k => Math.Abs(p[k * 3] - p[tip * 3]) > .02).ToArray(); Assert.AreEqual(1, rim.Select(k => Math.Round(Math.Abs(p[k * 3] - p[tip * 3]), 3)).Distinct().Count(), "straight eaves"); Assert.AreEqual(1, rim.Select(k => Math.Round(Math.Abs(p[k * 3 + 2] - p[tip * 3 + 2]), 3)).Distinct().Count(), "straight eaves");
            double w = Math.Abs(p[rim[0] * 3] - p[tip * 3]), d = Math.Abs(p[rim[0] * 3 + 2] - p[tip * 3 + 2]); Assert.IsTrue(w > wide + .03 && w < wide + .25, type + " over the sides " + w); Assert.IsTrue(d > deep + .03 && d < deep + .25, type + " over front and back " + d);
            var at = new HashSet<int>(moved); for (int k = 0; k < p.Length / 3; k++) { Assert.AreEqual(old[k * 3 + 1], p[k * 3 + 1], "no height changes"); if (!at.Contains(k)) { Assert.AreEqual(old[k * 3], p[k * 3]); Assert.AreEqual(old[k * 3 + 2], p[k * 3 + 2]); } } Assert.IsNull(Hips.Straighten(type, p), "once is enough");
        }

        // roofs that were straight, and what is no roof
        [TestCase("tower")]
        [TestCase("lodge")]
        [TestCase("terem")]
        [TestCase("bld_quarry")]
        [TestCase("dec_39")]
        public void AStraightRoofStaysAsItIs(string type) { var p = (float[])All()[type].Clone(); Assert.IsNull(Hips.Straighten(type, p)); CollectionAssert.AreEqual(All()[type], p); }

        [Test]
        public void OnlyRoofsAreTouched()
        {
            var found = new List<string>(); foreach (var kv in All()) { var p = (float[])kv.Value.Clone(); var moved = Hips.Straighten(kv.Key, p); if (moved != null) found.Add(kv.Key + ":" + moved.Count); } Debug.Log("askew: " + string.Join(" ", found.OrderBy(s => s))); Assert.AreEqual(COUNT, found.Count, string.Join(" ", found));
        }
        const int COUNT = 15;            // lumber, sawmill, fisher, store (two levels each), farm2, bakery, carpenter, weaver, museum, garden and the well
    }
}
