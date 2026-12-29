using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1088: dust and golden stars round a building that has just been finished (Core/Ovation)
    public class OvationTests
    {
        // the dust begins at the wall and rolls away from it on all sides, long building or square, and is gone in time
        [TestCase(.9, .9)] [TestCase(2.4, .8)] public void DustRollsOutFromTheWalls(double hx, double hz)
        {
            var sides = new HashSet<int>();
            for (int k = 0; k < Ovation.DUST; k++)
            {
                double was = -1; int seen = 0;
                for (double t = 0; t < Ovation.LASTS; t += .02)
                {
                    if (!Ovation.Dust(k, t, hx, hz, out double x, out double y, out double z, out double r, out double part)) continue; seen++; Assert.That(part, Is.InRange(0, 1)); Assert.Greater(y, 0); Assert.That(r, Is.InRange(.1, .6));
                    double over = Math.Max(Math.Abs(x) / hx, Math.Abs(z) / hz), far = TerraMath.JsHypot(x, z); Assert.Greater(over, .9, "under the floor nobody sees it"); Assert.GreaterOrEqual(far, was); was = far; Assert.Less(Math.Max(Math.Abs(x) - hx, Math.Abs(z) - hz), 1.1);
                    sides.Add(Math.Abs(x) / hx > Math.Abs(z) / hz ? x > 0 ? 0 : 1 : z > 0 ? 2 : 3);
                }
                Assert.Greater(seen, 30); Assert.IsFalse(Ovation.Dust(k, Ovation.LASTS, hx, hz, out _, out _, out _, out _, out _));
            }
            Assert.AreEqual(4, sides.Count);
        }

        // the stars leap over the roof, come down outside and never sink into the ground; most are golden
        [Test] public void StarsLeapFromTheRoof()
        {
            for (int k = 0; k < Ovation.STARS; k++)
            {
                double top = 0, lx = 0, lz = 0, ly = 9; int seen = 0;
                for (double t = 0; t < Ovation.LASTS; t += .02) if (Ovation.Star(k, t, .9, .9, 1.8, out double x, out double y, out double z, out double size, out _)) { seen++; top = Math.Max(top, y); lx = x; ly = y; lz = z; Assert.That(size, Is.InRange(0, 1)); Assert.GreaterOrEqual(y, .12); }
                Assert.Greater(seen, 40); Assert.Greater(top, 1.8, "over the roof"); Assert.Greater(TerraMath.JsHypot(lx, lz), 1); Assert.Less(ly, 1.8); Assert.IsFalse(Ovation.Star(k, Ovation.LASTS, .9, .9, 1.8, out _, out _, out _, out _, out _));
            }
            Assert.AreEqual(Ovation.STARS / 2, Enumerable.Range(0, Ovation.STARS).Count(k => Ovation.Colour(k) == Ovation.COLS[0])); Assert.AreEqual(Ovation.COLS.Length, Enumerable.Range(0, Ovation.STARS).Select(Ovation.Colour).Distinct().Count());
        }

        // a closed star with five rays: every edge has two faces, and its light comes from outside
        [Test] public void AStarIsPlump()
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Ovation.Shape(p, n, c, t); Assert.AreEqual(20, t.Count / 3);
            string At(int i) => string.Join(",", Enumerable.Range(0, 3).Select(k => Math.Round(p[i * 3 + k], 6) + 0.0)); var edges = new Dictionary<string, int>();
            for (int k = 0; k < t.Count; k += 3) for (int e = 0; e < 3; e++) { string a = At(t[k + e]), b = At(t[k + (e + 1) % 3]), key = string.CompareOrdinal(a, b) < 0 ? a + "|" + b : b + "|" + a; edges[key] = edges.TryGetValue(key, out int m) ? m + 1 : 1; }
            Assert.IsTrue(edges.Values.All(v => v == 2)); for (int i = 0; i < p.Count / 3; i++) { Assert.Less(Math.Abs(n[i * 3] * n[i * 3] + n[i * 3 + 1] * n[i * 3 + 1] + n[i * 3 + 2] * n[i * 3 + 2] - 1), 1e-6); if (p[i * 3 + 2] != 0) Assert.Greater(n[i * 3 + 2] * p[i * 3 + 2], 0); }
            Assert.AreEqual(5, Enumerable.Range(0, p.Count / 3 / 2).Count(i => TerraMath.JsHypot(p[i * 3], p[i * 3 + 1]) > .99));
        }
    }
}
