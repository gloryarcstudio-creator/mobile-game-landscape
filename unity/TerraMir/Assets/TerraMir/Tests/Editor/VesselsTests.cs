using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U749: the two ships of planks and sails (Core/Vessels)
    public class VesselsTests
    {
        [Test]
        public void TheShipsAreAsLargeAsTheExportedOnes()
        {
            foreach (var m in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/shipmesh").bytes))
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); bool ship = Vessels.Shape(m.Type, p, n, c, t); Assert.AreEqual(m.Type != "mark", ship, m.Type); if (!ship) { Assert.AreEqual(0, p.Count); continue; }
                Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, 6000, m.Type); foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                for (int k = 0; k < n.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(n[k] * n[k] + n[k + 1] * n[k + 1] + n[k + 2] * n[k + 2]), 1e-6);
                double[] far = { .06, .25, .45 }; for (int i = 0; i < 3; i++) { double lo = 1e9, hi = -1e9; for (int k = 0; k < m.N; k++) { lo = Math.Min(lo, m.Pos[k * 3 + i]); hi = Math.Max(hi, m.Pos[k * 3 + i]); } double a = Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]), b = Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]); Assert.AreEqual(lo, a, far[i], m.Type + " " + i); Assert.AreEqual(hi, b, far[i], m.Type + " " + i); }
                // the same on the left and on the right, as far as the hull goes: below the rail
                double left = Enumerable.Range(0, p.Count / 3).Where(k => p[k * 3 + 1] < .1).Min(k => p[k * 3]), right = Enumerable.Range(0, p.Count / 3).Where(k => p[k * 3 + 1] < .1).Max(k => p[k * 3]); Assert.AreEqual(-left, right, 1e-6);
            }
        }

        [Test]
        public void TheirTrianglesLookWhereTheirLightLooks()
        {
            foreach (var type in new[] { "ship", "trade" })
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Vessels.Shape(type, p, n, c, t);
                for (int k = 0; k < t.Count; k += 3)
                {
                    int a = t[k] * 3, b = t[k + 1] * 3, d = t[k + 2] * 3; double ux = p[b] - p[a], uy = p[b + 1] - p[a + 1], uz = p[b + 2] - p[a + 2], vx = p[d] - p[a], vy = p[d + 1] - p[a + 1], vz = p[d + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                    Assert.Greater(x * (n[a] + n[b] + n[d]) + y * (n[a + 1] + n[b + 1] + n[d + 1]) + z * (n[a + 2] + n[b + 2] + n[d + 2]), 0, type + " " + k);
                }
            }
        }
    }
}
