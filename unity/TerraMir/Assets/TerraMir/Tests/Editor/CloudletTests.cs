// The small cloud with its shower (step U1136, Core/Cloudlet).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CloudletTests
    {
        static void Shape(out List<double> pos, out List<double> nor, out List<int> tri, out List<double> open) { pos = new List<double>(); nor = new List<double>(); tri = new List<int>(); open = new List<double>(); Cloudlet.Shape(pos, nor, tri, open); }

        [Test]
        public void ItsSkinIsClosed()
        {
            Shape(out var pos, out var nor, out var tri, out var open); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count / 3, open.Count); Assert.That(tri.Count / 3, Is.InRange(1500, 5000)); var edges = new Dictionary<(int, int), int>();
            for (int k = 0; k < tri.Count; k += 3) for (int q = 0; q < 3; q++) { var e = (tri[k + q], tri[k + (q + 1) % 3]); edges.TryGetValue(e, out int n); edges[e] = n + 1; }
            foreach (var e in edges) { edges.TryGetValue((e.Key.Item2, e.Key.Item1), out int back); Assert.AreEqual(e.Value, back, "every edge has a triangle on both its sides"); }
        }

        [Test]
        public void ItsTrianglesLookOutwards()
        {
            Shape(out var pos, out var nor, out var tri, out _); int wrong = 0; double volume = 0; for (int k = 0; k < tri.Count; k += 3)
            {
                double[] P(int q) => new[] { pos[tri[k + q] * 3], pos[tri[k + q] * 3 + 1], pos[tri[k + q] * 3 + 2] }; double[] a = P(0), b = P(1), c = P(2), u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { c[0] - a[0], c[1] - a[1], c[2] - a[2] };
                double x = u[1] * v[2] - u[2] * v[1], y = u[2] * v[0] - u[0] * v[2], z = u[0] * v[1] - u[1] * v[0]; int n = tri[k] * 3; if (x * nor[n] + y * nor[n + 1] + z * nor[n + 2] < 0) wrong++; volume += (a[0] * x + a[1] * y + a[2] * z) / 6;
            }
            Assert.Less(wrong, tri.Count / 3 / 50); Assert.That(volume, Is.InRange(1.5, 4));
        }

        [Test]
        public void ItIsLongerThanWideAndFlatBelow()
        {
            Shape(out var pos, out _, out _, out var open); double Reach(int axis) => pos.Where((_, k) => k % 3 == axis).Max(q => Math.Abs(q)); Assert.That(Reach(0), Is.InRange(1.3, Cloudlet.WIDE)); Assert.That(Reach(2), Is.InRange(.85, Cloudlet.DEEP)); double low = pos.Where((_, k) => k % 3 == 1).Min(); Assert.That(low, Is.InRange(Cloudlet.FLOOR - .02, Cloudlet.FLOOR + .06));
            int flat = 0; for (int k = 0; k < pos.Count; k += 3) if (pos[k + 1] < Cloudlet.FLOOR + .1) flat++; Assert.Greater(flat, pos.Count / 3 / 8); Assert.That(open.Min(), Is.InRange(0, .55), "deep between the heads"); Assert.Greater(open.Max(), .85);
        }
    }
}
