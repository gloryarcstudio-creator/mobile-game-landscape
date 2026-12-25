using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U799: the anthill of needles, the fresh holes, the hearth of the potato bakers (Core/Heaps)
    public class HeapsTests
    {
        sealed class Made { public float[] Was; public readonly List<int> Rest = new List<int>(), Tri = new List<int>(); public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public int Count => P.Count / 3; public double Far(int k) => Math.Sqrt(P[k * 3] * P[k * 3] + P[k * 3 + 2] * P[k * 3 + 2]); }
        static Made Of(string type)
        {
            var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); var m = new Made { Was = new float[b.N * 3] };
            for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); m.Was[k * 3] = (float)x; m.Was[k * 3 + 1] = (float)y; m.Was[k * 3 + 2] = (float)z; }
            Assert.IsTrue(Heaps.Is(type)); Assert.IsTrue(Heaps.Shape(type, m.Was, b.Col, m.Rest, m.P, m.N, m.C, m.Tri), type); return m;
        }

        [TestCase("ah_mound", .06)] [TestCase("arm_hole", .52)] [TestCase("xrs_hole", .04)] [TestCase("pfn_hole", .045)] [TestCase("kb_pit", .035)]
        public void EachIsWholeAndAboutAsLargeAsBefore(string type, double over)
        {
            var m = Of(type); Assert.AreEqual(m.P.Count, m.N.Count); Assert.AreEqual(m.P.Count, m.C.Count); Assert.AreEqual(0, m.Rest.Count); Assert.LessOrEqual(m.Tri.Count / 3, 2000, type); foreach (int k in m.Tri) Assert.IsTrue(k >= 0 && k < m.Count); foreach (double v in m.P) Assert.IsFalse(double.IsNaN(v)); foreach (double v in m.C) Assert.IsTrue(v >= 0 && v <= 1);
            for (int i = 0; i < 3; i += 2)
            {
                double was0 = Enumerable.Range(0, m.Was.Length / 3).Min(k => m.Was[k * 3 + i]), was1 = Enumerable.Range(0, m.Was.Length / 3).Max(k => m.Was[k * 3 + i]), now0 = Enumerable.Range(0, m.Count).Min(k => m.P[k * 3 + i]), now1 = Enumerable.Range(0, m.Count).Max(k => m.P[k * 3 + i]);
                Assert.AreEqual(was0, now0, over, type + " " + i); Assert.AreEqual(was1, now1, over, type + " " + i);
            }
            for (int k = 0; k < m.Tri.Count; k += 3)
            {
                int a = m.Tri[k] * 3, d = m.Tri[k + 1] * 3, e = m.Tri[k + 2] * 3; double ux = m.P[d] - m.P[a], uy = m.P[d + 1] - m.P[a + 1], uz = m.P[d + 2] - m.P[a + 2], vx = m.P[e] - m.P[a], vy = m.P[e + 1] - m.P[a + 1], vz = m.P[e + 2] - m.P[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                Assert.Greater(x * (m.N[a] + m.N[d] + m.N[e]) + y * (m.N[a + 1] + m.N[d + 1] + m.N[e + 1]) + z * (m.N[a + 2] + m.N[d + 2] + m.N[e + 2]), 0, type + " " + k);
            }
        }

        [TestCase("arm_hole")] [TestCase("xrs_hole")] [TestCase("pfn_hole")]
        public void AHoleIsDarkInTheMiddleAndItsRimStandsUp(string type)
        {
            var m = Of(type); double wide = Enumerable.Range(0, m.Was.Length / 3).Max(k => Math.Abs((double)m.Was[k * 3 + 2])); double Light(int k) => m.C[k * 3] + m.C[k * 3 + 1] + m.C[k * 3 + 2];
            var inner = Enumerable.Range(0, m.Count).Where(k => m.Far(k) < .4 * wide && m.P[k * 3 + 1] < .03 * wide + .02).ToList(); Assert.IsNotEmpty(inner); Assert.Less(Light(0), .08, type); var rim = Enumerable.Range(0, 24 * 6 + 1).Where(k => m.Far(k) > .9 * wide).ToList(); Assert.Greater(rim.Average(Light), 5 * Light(0) + .1, type); Assert.Greater(rim.Max(k => m.P[k * 3 + 1]), m.P[1] + .02 * wide, type);
        }

        [Test]
        public void TheAntsRunOverTheNeedlesAndNotUnderThem()
        {
            var m = Of("ah_mound"); Assert.AreEqual(0, Heaps.Slope(1), 1e-9); Assert.AreEqual(0, Heaps.Slope(1.2), 1e-9); Assert.AreEqual(.91, Heaps.Slope(0), .003); double last = 2; for (double f = .15; f <= 1; f += .05) { Assert.Less(Heaps.Slope(f), last); last = Heaps.Slope(f); }
            // where Anthills puts them: so high up the hill, so far from its middle
            for (double h = .1; h <= .85; h += .05) { double far = .3 * (1 - h) + .012, soil = .3 * Heaps.Slope(far / .36); Assert.Greater(.3 * h + .006, soil - .008, "an ant at " + h); Assert.Less(.3 * h + .006, soil + .03, "an ant at " + h); }
            for (int k = 0; k < m.Count; k++) { double f = m.Far(k) / .36; if (f < 1) Assert.Less(m.P[k * 3 + 1], .30 * Heaps.Slope(f) + .04, "corner " + k); }
        }
    }
}
