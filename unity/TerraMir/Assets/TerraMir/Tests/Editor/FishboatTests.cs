using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1079: the fishers' boat (Core/Fishboat)
    public class FishboatTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, P.Count / 3).Select(At); }
        static Shape Of(string type) { var s = new Shape(); Assert.IsTrue(Skiffs.Fishing(type, s.P, s.N, s.C, s.T), type); return s; }
        static BuildingMesh Page(string type) => BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/harbour").bytes).First(b => b.Type == type);
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));

        [TestCase("harbour7", 4000, 14000)]
        [TestCase("harbour8", 500, 6000)]
        [TestCase("skipper", 1500, 12000)]
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            Assert.IsFalse(Skiffs.Fishing("harbour6", s.P, s.N, s.C, s.T)); foreach (string t in new[] { "harbour7", "harbour8" }) Assert.IsTrue(Skiffs.Fishes(t, Page(t).N)); Assert.IsFalse(Skiffs.Fishes("harbour6", 972));
        }

        // as long, as wide and as high as the page's, the sail let out to the same side; but it lies in the water, not on it
        [Test]
        public void ItIsAsLargeAsThePages()
        {
            var s = Of("harbour7"); var b = Page("harbour7"); double Least(int i) => Enumerable.Range(0, b.N).Min(k => (double)b.Pos[k * 3 + i]); double Most(int i) => Enumerable.Range(0, b.N).Max(k => (double)b.Pos[k * 3 + i]);
            Assert.AreEqual(Least(0), s.All.Min(p => p[0]), .06); Assert.Less(s.All.Max(p => p[0]), Most(0) + .06); Assert.AreEqual(Most(2), s.All.Max(p => p[2]), .06); Assert.AreEqual(Least(2), s.All.Min(p => p[2]), .20, "the rudder"); Assert.AreEqual(Most(1), s.All.Max(p => p[1]), .06); Assert.Less(s.All.Min(p => p[1]), -.09); Assert.Greater(s.All.Min(p => p[1]), -.16);
        }

        // the hull is closed: a ray from the side, from before or from below meets it wherever it is under the rail
        [Test]
        public void TheHullIsClosed()
        {
            var s = Of("harbour7"); bool Hit(double[] o, double[] d) { for (int t = 0; t < s.T.Count; t += 3) { double[] a = s.At(s.T[t]), b = s.At(s.T[t + 1]), c = s.At(s.T[t + 2]); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2], px = d[1] * vz - d[2] * vy, py = d[2] * vx - d[0] * vz, pz = d[0] * vy - d[1] * vx, det = ux * px + uy * py + uz * pz; if (Math.Abs(det) < 1e-12) continue; double tx = o[0] - a[0], ty = o[1] - a[1], tz = o[2] - a[2], u = (tx * px + ty * py + tz * pz) / det; if (u < 0 || u > 1) continue; double qx = ty * uz - tz * uy, qy = tz * ux - tx * uz, qz = tx * uy - ty * ux, v = (d[0] * qx + d[1] * qy + d[2] * qz) / det; if (v < 0 || u + v > 1) continue; if ((vx * qx + vy * qy + vz * qz) / det > 0) return true; } return false; }
            for (double z = -.70; z <= .72; z += .071) foreach (double y in new[] { .02, .09, .16, .24, .30 }) if (z < .55 || y > .20 && z < .70 || y > .10 && z < .62) Assert.IsTrue(Hit(new[] { 2.0, y, z }, new[] { -1.0, 0, 0 }) && Hit(new[] { -2.0, y, z }, new[] { 1.0, 0, 0 }), "from the side at " + y + " " + z);
            for (double z = -.70; z <= .70; z += .10) for (double x = -.12; x <= .13; x += .04) if (z < .4 || Math.Abs(x) < .05) Assert.IsTrue(Hit(new[] { x, -1.0, z }, new[] { 0, 1.0, 0 }), "from below at " + x + " " + z); foreach (double x in new[] { -.06, -.03, -.01, .01, .03, .06 }) foreach (double y in new[] { .14, .22, .30, .38 }) { Assert.IsTrue(Hit(new[] { x, y, 2.0 }, new[] { 0, 0, -1.0 }), "the bow at " + x + " " + y); if (y < .32) Assert.IsTrue(Hit(new[] { x, y, -2.0 }, new[] { 0, 0, 1.0 }), "the stern at " + x + " " + y); }
        }

        // the crate of fish stands on the floor between two benches, and whoever steers sits on the one behind with room for the feet
        [Test]
        public void EverythingHasItsPlace()
        {
            var crate = Of("harbour8"); Assert.AreEqual(Skiffs.HOLD, crate.All.Min(p => p[1]), .012); Assert.Greater(crate.All.Min(p => p[2]), -.452, "the bench behind"); Assert.Less(crate.All.Max(p => p[2]), -.02, "the one that holds the mast"); Assert.Less(crate.All.Max(p => Math.Abs(p[0])), .165);
            var man = Of("skipper"); Assert.AreEqual(-.47, man.All.Average(p => p[2]), .10); foreach (var p in man.All) if (Math.Abs(p[0]) > .30 || p[1] < Skiffs.HOLD - .02 || p[2] < -.80) Assert.Fail(Told(p)); Assert.That(man.All.Max(p => p[1]), Is.InRange(.60, .85));
        }

        // the oars lie on the benches inside the boat
        [Test]
        public void TheOarsAreInside()
        {
            var s = Of("harbour7"); foreach (double z in new[] { -.52, .46 }) { double Wide(double lo, double hi) => s.All.Where(p => Math.Abs(p[2] - z) < .05 && p[1] > lo && p[1] < hi).Max(p => Math.Abs(p[0])); Assert.Less(Wide(Skiffs.SEAT + .005, Skiffs.SEAT + .034), Wide(Skiffs.SEAT + .050, Skiffs.SEAT + .140) + .001, "at " + z); } foreach (int side in new[] { -1, 1 }) Assert.Greater(s.All.Count(p => p[1] > Skiffs.SEAT + .005 && p[1] < Skiffs.SEAT + .034 && Math.Abs(p[0] - side * .185) < .03 && Math.Abs(p[2]) < .4), 10);
        }
    }
}
