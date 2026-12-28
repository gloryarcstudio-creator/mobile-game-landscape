using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1043: the watchtower built anew, and what stands round the mill and the lighthouse (Core/Lookouts)
    public class LookoutsTests
    {
        static readonly Dictionary<string, (float[] p, float[] c)> OLD = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).ToDictionary(q => q.Type + (q.I < 0 ? "/" + q.J + q.Matrix[12] + q.Matrix[14] : ""), q => (q.Pos, q.Col));
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static Shape Of(string type) { var (p, c) = OLD[type]; var s = new Shape(); p = (float[])p.Clone(); Hips.Straighten(type, p); Assert.IsTrue(Fittings.Strip(type, p, c, s.Rest, s.P, s.N, s.C, s.T), type); return s; }
        static double Away(double[] p) => Math.Sqrt(p[0] * p[0] + p[2] * p[2]);

        [TestCase("tower", 9000, 17500)] [TestCase("mill", 3000, 9000)] [TestCase("light", 3000, 9000)]
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.GreaterOrEqual(s.All.Min(p => p[1]), -.05);
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        // whoever keeps watch stands on the boards where the page had them, and climbs up through the gap in the rail
        [Test]
        public void TheWatchHasAFloorARailAndAWayUp()
        {
            var s = Of("tower"); var floor = s.All.Where(p => p[1] > 1.62 && p[1] < 1.67 && (Math.Abs(p[2]) < .48 && Math.Abs(p[0]) > .56)).ToList(); Assert.Greater(floor.Count, 40, "the ends of the boards"); Assert.AreEqual(1.660, floor.Max(p => p[1]), .002);
            for (int k = 0; k + 2 < s.T.Count; k += 3) { var p = s.At(s.T[k]); var q = s.At(s.T[k + 1]); var z = s.At(s.T[k + 2]); double x0 = Math.Min(p[0], Math.Min(q[0], z[0])), x1 = Math.Max(p[0], Math.Max(q[0], z[0])), y0 = Math.Min(p[1], Math.Min(q[1], z[1])), y1 = Math.Max(p[1], Math.Max(q[1], z[1])), z0 = Math.Min(p[2], Math.Min(q[2], z[2])), z1 = Math.Max(p[2], Math.Max(q[2], z[2])); Assert.IsFalse(x1 > .20 && x0 < .40 && y1 > 1.70 && y0 < 2.05 && z1 > .50 && z0 < .55, $"in the way at {p[0]:F2}, {p[1]:F2}, {p[2]:F2}"); }
            foreach (int a in new[] { -1, 1 }) { Assert.IsTrue(s.All.Any(p => Math.Abs(p[0] - a * .525) < .03 && Math.Abs(p[1] - 1.92) < .03)); Assert.IsTrue(s.All.Any(p => Math.Abs(p[2] - a * .525) < .03 && Math.Abs(p[1] - 1.92) < .03)); }
        }

        // four slopes of shingles, each looking outwards and up, over the eaves the page had
        [Test]
        public void TheShinglesCoverTheTower()
        {
            var s = Of("tower"); var sides = new int[4]; double low = 9, high = -9, far = 0; for (int k = 0; k < s.Count; k++)
            {
                double r = Evening.ToSrgb(s.C[k * 3]) * 255 / 0x5E, g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / 0x95, b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / 0x8C; if (Math.Abs(r - g) > .004 || Math.Abs(b - g) > .004 || r < .6 || s.N[k * 3 + 1] < .5) continue;
                var p = s.At(k); low = Math.Min(low, p[1]); high = Math.Max(high, p[1]); far = Math.Max(far, Math.Max(Math.Abs(p[0]), Math.Abs(p[2]))); double nx = s.N[k * 3], nz = s.N[k * 3 + 2]; if (Math.Max(Math.Abs(nx), Math.Abs(nz)) < .3) continue; int side = Math.Abs(nx) > Math.Abs(nz) ? nx > 0 ? 0 : 1 : nz > 0 ? 2 : 3; sides[side]++; Assert.Greater(nx * p[0] + nz * p[2], 0, "outwards");
            }
            Assert.IsTrue(sides.All(n => n > 250), string.Join(" ", sides)); Assert.AreEqual(2.25, low, .05); Assert.AreEqual(2.74, high, .05); Assert.AreEqual(.72, far, .05); Assert.Less(sides.Max() - sides.Min(), 160);
        }

        // the sails turn at z .75 and further out: nothing of the mill's stands in their way, nor before its door
        [Test]
        public void TheSailsTurnFreely()
        {
            var s = Of("mill"); var low = s.All.Where(p => p[1] < 1.70).ToList(); Assert.Less(low.Where(p => Math.Abs(p[0]) < 1.45).Max(p => p[2]), .72); Assert.IsFalse(low.Any(p => Math.Abs(p[0]) < .13 && p[2] > .5 && p[1] < .55)); Assert.Less(low.Max(Away), .97, "it keeps to its own ground");
        }

        // the lighthouse's things stand at its wall, none inside it alone, and its lamp stays clear
        [Test]
        public void TheLampStaysClear()
        {
            var s = Of("light"); Assert.IsFalse(s.All.Any(p => p[1] > 1.79 && p[1] < 2.05 && Away(p) < .205)); var ring = Enumerable.Range(0, s.Count).Where(k => s.C[k * 3] > .5 && s.C[k * 3 + 1] < s.C[k * 3] * .2).Select(s.At).ToList(); Assert.Greater(ring.Count, 60, "the red of the life ring"); Assert.AreEqual(.56, ring.Average(p => p[1]), .03); Assert.IsTrue(ring.All(p => p[0] > .13), "beside the door");
            Assert.IsFalse(s.All.Any(p => Math.Abs(p[0]) < .10 && p[2] > .47 && p[1] > .21 && p[1] < .56), "the way to the door"); Assert.IsTrue(s.All.Any(p => Math.Abs(p[0]) < .14 && p[2] > .5 && Math.Abs(p[1] - .19) < .01), "a step up to it");
        }
    }
}
