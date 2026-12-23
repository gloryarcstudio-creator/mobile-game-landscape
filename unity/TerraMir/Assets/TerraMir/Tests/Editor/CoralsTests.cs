using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U746: the shapes of the reef's corals (Core/Corals)
    public class CoralsTests
    {
        static readonly string[] ALL = { Corals.BRANCH, Corals.BRAIN, Corals.FAN };

        [Test] public void CoralsAreSmallWholeModels()
        {
            foreach (var type in ALL)
            {
                var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Corals.Is(type)); Assert.IsTrue(Corals.Shape(type, p, n, c, t), type);
                Assert.AreEqual(p.Count, n.Count, type); Assert.AreEqual(p.Count, c.Count, type); Assert.AreEqual(0, t.Count % 3, type); Assert.LessOrEqual(t.Count / 3, 400, type); int right = 0;
                foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3, type);
                foreach (double v in c) Assert.IsTrue(v >= .3 && v <= 1, type + ": light " + v);
                for (int k = 0; k < p.Count; k += 3) { Assert.IsTrue(Math.Abs(p[k]) < .15 && p[k + 1] > -.05 && p[k + 1] < .25 && Math.Abs(p[k + 2]) < .15, type + ": as large as on the page"); Assert.AreEqual(1, Math.Sqrt(n[k] * n[k] + n[k + 1] * n[k + 1] + n[k + 2] * n[k + 2]), 1e-6, type); }
                // the side a triangle shows is the side its corners look to
                for (int k = 0; k < t.Count; k += 3)
                {
                    int a = t[k] * 3, b = t[k + 1] * 3, d = t[k + 2] * 3; double ux = p[b] - p[a], uy = p[b + 1] - p[a + 1], uz = p[b + 2] - p[a + 2], vx = p[d] - p[a], vy = p[d + 1] - p[a + 1], vz = p[d + 2] - p[a + 2];
                    double nx = uy * vz - uz * vy, ny = uz * vx - ux * vz, nz = ux * vy - uy * vx; if (nx * (n[a] + n[b] + n[d]) + ny * (n[a + 1] + n[b + 1] + n[d + 1]) + nz * (n[a + 2] + n[b + 2] + n[d + 2]) > 0) right++;
                }
                Assert.AreEqual(t.Count / 3, right, type + ": triangles turned outward");
            }
            Assert.IsFalse(Corals.Is("krl_fish")); Assert.IsFalse(Corals.Shape("krl_fish", new List<double>(), new List<double>(), new List<double>(), new List<int>()));
        }
    }
}
