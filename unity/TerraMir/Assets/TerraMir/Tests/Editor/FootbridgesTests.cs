using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1056: the footbridges and the steps up a ledge (Core/Footbridges) stand where the page's boxes stood, and one walks on them as before
    public class FootbridgesTests
    {
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At);
        }
        static Shape Of(Bridge b) { var s = new Shape(); Footbridges.Model(b, s.P, s.N, s.C, s.T); return s; }
        static Bridge New(int n, bool along, int from = 2, int to = 2, int way = 1) => new Bridge { Ai = 21, Aj = 32, Di = along ? way : 0, Dj = along ? 0 : way, N = n, Ha = from, Hb = to };
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));

        static void Sound(Shape s)
        {
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        [TestCase(1, true, 2, 2, 1)]
        [TestCase(2, false, 2, 3, 1)]
        [TestCase(3, true, 3, 2, -1)]
        [TestCase(5, false, 2, 2, -1)]
        [TestCase(10, true, 2, 2, 1)]
        public void ABridgeFromShoreToShore(int n, bool along, int from, int to, int way)
        {
            var b = New(n, along, from, to, way); var s = Of(b); Sound(s); Assert.That(s.T.Count / 3, Is.InRange(1200, 6200 + 1600 * n)); var old = BridgeMesh.Build(new[] { b });
            // no wider and no longer than the page's, but for the caps of the posts, the lanterns and what hangs outside on the railing
            double Lo(Func<V3, double> f) => old.Pos.Min(f); double Hi(Func<V3, double> f) => old.Pos.Max(f); foreach (var p in s.All) if (p[0] < Lo(v => v.X) - .16 || p[0] > Hi(v => v.X) + .16 || p[2] < Lo(v => v.Z) - .16 || p[2] > Hi(v => v.Z) + .16 || p[1] < Lo(v => v.Y) - .05 || p[1] > Hi(v => v.Y) + .25) Assert.Fail(Told(p));
        }

        // the deck is as high as those who walk on it think, all the way over; nothing stands in their way between the railings
        [TestCase(4, true, 2, 3)]
        [TestCase(6, false, 2, 2)]
        [TestCase(1, false, 3, 2)]
        public void OneWalksOnTheBoards(int n, bool along, int from, int to)
        {
            var b = New(n, along, from, to); var s = Of(b); for (double t = .4; t < n + .6; t += .1)
            {
                var d = Footbridges.Deck(b, t); var near = s.All.Where(p => Math.Abs((along ? p[0] - d[0] : p[2] - d[2])) < .07 && Math.Abs(along ? p[2] - d[2] : p[0] - d[0]) < .375).ToList(); double top = near.Where(p => p[1] < d[1] + .06 && Math.Abs(along ? p[2] - d[2] : p[0] - d[0]) < .30).Max(p => p[1]); Assert.AreEqual(d[1] + .03, top, .014 + .07 * Math.Abs(from - to) * LandShape.STEP / n, "at " + t);
                foreach (var p in near) if (Math.Abs(along ? p[2] - d[2] : p[0] - d[0]) < .26 && p[1] > d[1] + .06 + .07 * Math.Abs(from - to) * LandShape.STEP / n && p[1] < d[1] + .9) Assert.Fail("in the way at " + t + ": " + Told(p));
            }
        }

        // a lantern at each end; over deep water a ring to throw, over a narrow one flowers
        [TestCase(2, false)]
        [TestCase(5, true)]
        public void LanternsAtBothEnds(int n, bool ring)
        {
            var b = New(n, true); var s = Of(b); var glow = Evening.Lin(Herds.GLOWS); var lit = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - glow[i]) < .004)).Select(s.At).ToList(); double first = Footbridges.Deck(b, .35)[0], last = Footbridges.Deck(b, n + .65)[0];
            Assert.AreEqual(2, lit.Select(p => Math.Abs(p[0] - first) < .06 ? 0 : Math.Abs(p[0] - last) < .06 ? 1 : 2).Distinct().Count()); Assert.IsTrue(lit.All(p => Math.Abs(p[0] - first) < .06 || Math.Abs(p[0] - last) < .06)); double deck = Footbridges.Deck(b, 1)[1]; Assert.IsTrue(lit.All(p => p[1] > deck + .37 && p[1] < deck + .55), "on the posts");
            Assert.AreEqual(ring, Enumerable.Range(0, s.Count).Any(k => s.C[k * 3] > .55 && s.C[k * 3 + 1] < .16 && s.C[k * 3 + 2] < .10 && Math.Abs(s.P[k * 3 + 1] - deck - .205) < .11 && s.C[k * 3] < .80), "the ring's red");
        }

        // the piles are dark where the water wets them
        [Test]
        public void ThePilesAreWet()
        {
            var b = New(3, true); var s = Of(b); double Light(Func<double, bool> at) => Enumerable.Range(0, s.Count).Where(k => at(s.P[k * 3 + 1])).Average(k => s.C[k * 3]); Assert.Less(Light(y => y < LandShape.WATER - .1), .5 * Light(y => y > LandShape.WATER + .06)); Assert.IsTrue(s.All.Any(p => p[1] < LandShape.WATER - 2), "down to the bed");
        }

        // how high the model is over this point
        static double Highest(Shape s, double x, double z, double under)
        {
            double best = -1e9; for (int t = 0; t < s.T.Count; t += 3)
            {
                double[] a = s.At(s.T[t]), b = s.At(s.T[t + 1]), c = s.At(s.T[t + 2]); double d = (b[0] - a[0]) * (c[2] - a[2]) - (c[0] - a[0]) * (b[2] - a[2]); if (Math.Abs(d) < 1e-9) continue; double u = ((x - a[0]) * (c[2] - a[2]) - (c[0] - a[0]) * (z - a[2])) / d, v = ((b[0] - a[0]) * (z - a[2]) - (x - a[0]) * (b[2] - a[2])) / d;
                if (u < 0 || v < 0 || u + v > 1) continue; double y = a[1] + (b[1] - a[1]) * u + (c[1] - a[1]) * v; if (y > best && y < under) best = y;
            }
            return best;
        }

        // the treads keep the heights of the page's steps; nothing stands on them but what lies at their sides
        [TestCase(2)]
        [TestCase(3)]
        public void TheStepsUpALedge(int levels)
        {
            var land = new LandShape(20, 20); for (int k = 0; k < land.N; k++) land.Heights[k] = k / 20 < 10 ? 2 + levels : 2; int lo = 10 * 20 + 8, hi = 9 * 20 + 8; var s = new Shape(); Footbridges.Steps(land, lo, hi, s.P, s.N, s.C, s.T); Sound(s); Assert.That(s.T.Count / 3, Is.InRange(1000, 9000));
            var old = new StairMesh(); old.Add(land, lo, hi); var tops = old.Pos.Select(p => Math.Round(p.Y, 3)).Distinct().ToList(); double y0 = LandShape.LevelY(2), y1 = LandShape.LevelY(2 + levels); int n = Math.Max(4, (int)Math.Floor((y1 - y0) / .15 + .5));
            for (int k = 0; k < n; k++)
            {
                double top = y0 + (y1 - y0) * (k + 1) / n, t = -.52 + .78 * (k + .5) / n, x = 8.5, z = 10 - t; Assert.IsTrue(tops.Any(y => Math.Abs(y - top) < .002)); x += TerraMath.Wdx(8.5, 10 - t); z += TerraMath.Wdz(8.5, 10 - t);
                foreach (double side in new[] { -.21, -.13, .07, .20 }) Assert.AreEqual(top, Highest(s, x + side, z + .012, top + .9), .004, "tread " + k);
            }
        }
    }
}
