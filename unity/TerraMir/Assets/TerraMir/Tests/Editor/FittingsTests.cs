using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U776: telescope, ladder, saw, scarecrow, lamp room, oven
    public class FittingsTests
    {
        [Serializable] public class M { public string name; public int n; public float[] pos, col; }
        [Serializable] public class S { public M[] meshes; }
        static Dictionary<string, (float[] p, float[] c)> all;
        static (float[] p, float[] c) Of(string type)
        {
            if (all == null) { all = new Dictionary<string, (float[], float[])>(); foreach (var m in JsonUtility.FromJson<S>(Resources.Load<TextAsset>("TerraMir/meshes").text).meshes) if (m.name.StartsWith("bld_")) all[m.name] = (m.pos, m.col); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) all[b.Type] = (b.Pos, b.Col); } return all[type];
        }

        // how many corners give way: a telescope and three legs, a board, a saw, a head and a hat; the lighthouse and the bakery only get more
        [TestCase("bld_explorer", (32 + 3 * 12) * 3)]
        [TestCase("tower", 12 * 3)]
        [TestCase("bld_sawmill", 88 * 3)]
        [TestCase("bld_sawmill2", 88 * 3)]
        [TestCase("bld_farm", (20 + 18) * 3)]
        [TestCase("bld_farm2", (20 + 18) * 3)]
        [TestCase("light", 0)]
        [TestCase("bld_bakery", 0)]
        public void TheOldPartsGiveWayToTheNew(string type, int gone)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri), type);
            Assert.AreEqual(gone, p.Length / 3 - rest.Count, type); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.Less(tri.Count / 3, 2300, type); foreach (int k in tri) Assert.IsTrue(k >= 0 && k < pos.Count / 3); foreach (double v in pos) Assert.IsFalse(double.IsNaN(v)); foreach (double v in col) Assert.IsTrue(v >= 0 && v <= 1);
            for (int k = 0; k < pos.Count; k += 3) { Assert.IsTrue(Math.Abs(pos[k]) < 1.02 && Math.Abs(pos[k + 2]) < 1.02, type + " stays on its place"); Assert.Greater(pos[k + 1], -.05, type); }
        }

        [Test]
        public void OtherBuildingsStayAsTheyAre()
        {
            var (p, c) = Of("bld_carpenter"); var rest = new List<int>(); var none = new List<double>(); Assert.IsFalse(Fittings.Strip("bld_carpenter", p, c, rest, none, none, none, new List<int>())); Assert.IsEmpty(none);
        }

        [Test]
        public void TheLadderStandsOnTheGroundAndReachesThePlatform()
        {
            var (p, c) = Of("tower"); var pos = new List<double>(); var none = new List<double>(); Fittings.Strip("tower", p, c, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()); var y = Enumerable.Range(0, pos.Count / 3).Select(k => pos[k * 3 + 1]).ToArray(); Assert.AreEqual(0, y.Min(), .05); Assert.Greater(y.Max(), 1.7);
            Assert.IsTrue(Enumerable.Range(0, pos.Count / 3).All(k => pos[k * 3] > .12), "beside the door");
        }

        [Test]
        public void TheLampRoomIsLitAllRound()
        {
            var panes = Fittings.LampPanes(); Assert.AreEqual(8, panes.Count); foreach (var q in panes) { Assert.AreEqual(6, q.Length); Assert.AreEqual(Math.Sin(q[3]) * .211, q[0], 1e-9); Assert.AreEqual(Math.Cos(q[3]) * .211, q[2], 1e-9); }
        }
    }
}
