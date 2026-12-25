using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U759: mushrooms with caps, gills and stems (Core/Fungi)
    public class FungiTests
    {
        [Test]
        public void TheyStandWhereTheExportedOnesDid()
        {
            var all = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes); int seen = 0; double rim = 0, top = 0;
            foreach (var b in all)
            {
                if (!Fungi.Is(b.Type)) continue; seen++; var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Fungi.Shape(b.Type, p, n, c, t)); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count);
                Assert.LessOrEqual(t.Count / 3, b.Type.StartsWith("glm") ? 460 : 1100, b.Type); foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1, b.Type);
                var w = new double[b.N * 3]; for (int k = 0; k < b.N; k++) b.World(k, out w[k * 3], out w[k * 3 + 1], out w[k * 3 + 2]);
                for (int i = 0; i < 3; i++) { Assert.AreEqual(Enumerable.Range(0, b.N).Min(k => w[k * 3 + i]), Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]), i == 1 ? .02 : .012, b.Type + " " + i); Assert.AreEqual(Enumerable.Range(0, b.N).Max(k => w[k * 3 + i]), Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]), .012, b.Type + " " + i); }
                for (int k = 0; k < t.Count; k += 3)
                {
                    int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                    Assert.Greater(x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]), 0, b.Type + " " + k);
                }
                if (b.Type == "glm_cap") { rim = Enumerable.Range(0, p.Count / 3).Max(k => Math.Sqrt(p[k * 3] * p[k * 3] + p[k * 3 + 2] * p[k * 3 + 2])); top = Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + 1]); }
            }
            Assert.AreEqual(5, seen); var glow = all.First(b => b.Type == "glm_glow"); double r = 0, high = 0; for (int k = 0; k < glow.N; k++) { glow.World(k, out double x, out double y, out double z); r = Math.Max(r, Math.Sqrt(x * x + z * z)); high = Math.Max(high, y); } Assert.Less(rim, r); Assert.Less(top, high);     // the glow lies over the cap
            Assert.IsFalse(Fungi.Is("mushrooms")); Assert.IsFalse(Fungi.Shape("cow", new List<double>(), new List<double>(), new List<double>(), new List<int>()));
        }
    }
}
