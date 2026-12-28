using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1044: the observatory, the pavilion and the old quarry as they are restored (Core/Restorations)
    public class RestorationsTests
    {
        static readonly Dictionary<string, (float[] p, float[] c)> OLD = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).ToDictionary(q => q.Type + (q.I < 0 ? "/" + q.J + q.Matrix[12] + q.Matrix[14] : ""), q => (q.Pos, q.Col));
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static Shape Of(string type) { var (p, c) = OLD[type]; var s = new Shape(); p = (float[])p.Clone(); Hips.Straighten(type, p); Assert.IsTrue(Fittings.Strip(type, p, c, s.Rest, s.P, s.N, s.C, s.T), type); return s; }
        static double Away(double[] p) => Math.Sqrt(p[0] * p[0] + p[2] * p[2]);

        static bool Has(Shape s, int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .5; }

        [TestCase("obs", 5000, 17500)] [TestCase("pavil", 9000, 17500)] [TestCase("oldq", 9000, 17500)]
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.GreaterOrEqual(s.All.Min(p => p[1]), -.05); Assert.Less(s.All.Max(Away), 1.22);
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        // the plates close the dome all round, looking outwards; the slit is over the door, and the telescope looks out of it
        [Test]
        public void TheDomeIsClosedButForItsSlit()
        {
            var s = Of("obs"); double[] mid = { 0, 1.07, 0 }; double Far(double[] p) => Math.Sqrt(p[0] * p[0] + (p[1] - mid[1]) * (p[1] - mid[1]) + p[2] * p[2]); var gores = new HashSet<int>(); for (int t = 0; t < s.T.Count; t += 3)
            {
                int k = s.T[t]; if (!Has(s, k, 0x5C9C92) || s.P[k * 3 + 1] < 1.1) continue; double[] a = s.At(k), b = s.At(s.T[t + 1]), c = s.At(s.T[t + 2]); if (new[] { a, b, c }.Any(p => Math.Abs(Far(p) - .6035) > .0046)) continue; double nx = (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), ny = (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), nz = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); if (a[1] > 1.5 || nx * nx + ny * ny + nz * nz < 2e-6) continue;      // the seams are narrow
                Assert.Greater(nx * a[0] + ny * (a[1] - mid[1]) + nz * a[2], 0, "outwards"); if (a[1] < 1.4) gores.Add((int)Math.Floor((Math.Atan2(a[0], a[2]) + Math.PI) / (2 * Math.PI) * 20 + .5) % 20);
            }
            Assert.AreEqual(20, gores.Count); var dark = Enumerable.Range(0, s.Count).Where(k => s.C[k * 3] < .03 && s.C[k * 3 + 2] > .055 && s.C[k * 3 + 2] < .065).Select(s.At).ToList(); Assert.Greater(dark.Count, 15); Assert.IsTrue(dark.All(p => p[2] > .1 && Math.Abs(p[0]) < .1 && Far(p) > .6)); Assert.Greater(s.All.Where(p => Math.Abs(p[0]) < .09 && p[2] > .45).Max(Far), .85, "the telescope reaches out");
        }

        // step U1044: the two windows beside the door are lit in the evening: right before their glass, as they look
        [Test]
        public void ItsWindowsAreLit()
        {
            var lit = Fittings.Slits("obs"); Assert.AreEqual(2, lit.Count); foreach (var w in lit) { double nx = Math.Sin(w[3]), nz = Math.Cos(w[3]), x = Math.Sign(w[0]) * .45, d = (w[0] - x) * nx + (w[2] - .43) * nz; Assert.That(d, Is.InRange(.0265, .033), "before the pane, behind the bars"); Assert.AreEqual(.68, w[1], 1e-9); Assert.AreEqual(Math.Sign(w[0]), Math.Sign(nx)); }
        }

        // six columns bear the roof; one walks in on either side of the front one, and sits on benches between the others
        [Test]
        public void OneWalksIntoThePavilion()
        {
            var s = Of("pavil"); for (int k = 0; k < 6; k++) { double w = k * Math.PI / 3, x = Math.Sin(w) * .7, z = Math.Cos(w) * .7; var c = s.All.Where(p => Math.Abs(p[0] - x) < .045 && Math.Abs(p[2] - z) < .045 && p[1] > .115 && p[1] < .845).ToList(); Assert.Greater(c.Count, 150); Assert.AreEqual(.128, c.Min(p => p[1]), .02); Assert.Greater(c.Max(p => p[1]), .82); }
            bool Between(double[] p, double deg, double r0, double r1, double wide = 18) { double w = Math.Atan2(p[0], p[2]) * 180 / Math.PI - deg; while (w < -180) w += 360; while (w > 180) w -= 360; return Math.Abs(w) < wide && Away(p) > r0 && Away(p) < r1; }
            foreach (double deg in new[] { 30.0, -30 }) Assert.IsFalse(s.All.Any(p => Between(p, deg, .50, .80) && p[1] > .13 && p[1] < .62), "a way in"); foreach (double deg in new[] { 90.0, 150, 210, 270 }) { Assert.IsTrue(s.All.Any(p => Between(p, deg, .55, .70) && Math.Abs(p[1] - .358) < .01), "balusters under a rail"); Assert.IsTrue(s.All.Any(p => Between(p, deg, .42, .68, 29) && Math.Abs(p[1] - .286) < .01), "a bench"); }
            var tiles = Enumerable.Range(0, s.Count).Where(k => Has(s, k, 0x6F9A62) && s.N[k * 3 + 1] > .4).Select(s.At).ToList(); Assert.Greater(tiles.Count, 1500); Assert.AreEqual(.87, tiles.Min(p => p[1]), .04); Assert.AreEqual(.98, tiles.Max(Away), .05);
        }

        // the block hangs free from its hook, over the ground and clear of the crane's legs
        [Test]
        public void TheBlockHangsFree()
        {
            var s = Of("oldq"); var under = s.All.Where(p => Math.Abs(p[0]) < .16 && p[2] > -.04 && p[2] < .24 && p[1] < .375).ToList(); Assert.IsEmpty(under, "nothing under it"); Assert.IsTrue(s.All.Any(p => Math.Abs(p[0]) < .16 && Math.Abs(p[1] - .382) < .004)); var rope = s.All.Where(p => Math.Abs(p[0]) < .06 && Math.Abs(p[2] - .1) < .03 && p[1] > .62 && p[1] < 1.15).ToList(); Assert.Greater(rope.Count, 60); Assert.AreEqual(1.24, s.All.Max(p => p[1]), .02);
        }
    }
}
