using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1020: a palm from close by: fronds and wood in pictures, round fruit (Core/Pinnate, Core/Palms)
    public class PinnateTests
    {
        static (List<double> p, List<double> n, List<double> c, List<int> t, List<float> w) Palm(int look, bool far = false, bool fine = true)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); var w = fine ? new List<float>() : null; Palms.Make(1, far, p, n, c, t, look, w); return (p, n, c, t, w);
        }

        [Test]
        public void TheFrondIsMadeOfSeparateLeaflets()
        {
            var px = Pinnate.Leaf(); Assert.AreEqual(Pinnate.WIDE * Pinnate.HIGH * 4, px.Length); double There(int x, int y) => px[(y * Pinnate.WIDE + x) * 4 + 3] / 255.0;
            for (int x = 0; x < Pinnate.WIDE; x++) Assert.AreEqual(0, There(x, Pinnate.HIGH - 1)); for (int y = 0; y < Pinnate.HIGH; y++) { Assert.AreEqual(0, There(0, y)); Assert.AreEqual(0, There(Pinnate.WIDE - 1, y)); }
            // beside the rib gaps and leaflets take turns, on both sides
            foreach (int x in new[] { Pinnate.WIDE / 5, Pinnate.WIDE * 4 / 5 }) { int turns = 0; for (int y = 1; y < Pinnate.HIGH; y++) if (There(x, y) > .42 != There(x, y - 1) > .42) turns++; Assert.Greater(turns, 18); Assert.Less(turns, 70); }
            // from afar, when the points of the picture run together, the frond must not vanish: it is cut at .42
            double sum = 0; int all = 0; for (int y = Pinnate.HIGH / 5; y < Pinnate.HIGH * 7 / 10; y++) for (int x = 0; x < Pinnate.WIDE; x++) if (Math.Abs((x + .5) / Pinnate.WIDE * 2 - 1) < .8 * Pinnate.Reach((y + .5) / Pinnate.HIGH)) { sum += There(x, y); all++; }
            Assert.Greater(sum / all, .52); Assert.Less(sum / all, .85); for (int y = 20; y < Pinnate.HIGH * .9; y++) Assert.Greater(There(Pinnate.WIDE / 2, y), .9, "its rib at " + y);
        }

        [Test]
        public void TheWoodGoesRoundTheTrunkWithoutASeam()
        {
            var px = Pinnate.Wood(); int half = Pinnate.AROUND / 2; double At(int x, int y) => px[((y + Pinnate.UP) % Pinnate.UP * Pinnate.AROUND + x) * 4]; double Mean(int from) => Enumerable.Range(0, Pinnate.UP).Average(y => Enumerable.Range(from, half).Average(x => At(x, y))) / 255;
            foreach (int from in new[] { 0, half })
            {
                Assert.AreEqual(.45, Mean(from), .08, "it makes the trunk lighter or darker"); double inside = 0, across = 0, over = 0, up = 0;
                for (int y = 0; y < Pinnate.UP; y++) { across += Math.Abs(At(from, y) - At(from + half - 1, y)); for (int x = from; x < from + half - 1; x++) inside += Math.Abs(At(x, y) - At(x + 1, y)) / (half - 1); }
                for (int x = from; x < from + half; x++) { over += Math.Abs(At(x, 0) - At(x, -1)); for (int y = 1; y < Pinnate.UP; y++) up = Math.Max(up, Math.Abs(At(x, y) - At(x, y - 1))); }
                Assert.Less(across, inside * 2.5 + 200, "a seam up the trunk"); Assert.LessOrEqual(over / half, up, "a seam round it");
            }
        }

        [Test]
        public void ThePalmKeepsItsSizeAndItsTrunk()
        {
            for (int look = Palms.NUTS; look < Palms.LOOKS; look++)
            {
                var was = Palm(look, fine: false); var now = Palm(look); Assert.AreEqual(now.p.Count, now.w.Count); Assert.AreEqual(now.p.Count, now.n.Count); Assert.AreEqual(now.p.Count, now.c.Count); Assert.IsTrue(now.t.All(k => k >= 0 && k < now.p.Count / 3)); Assert.IsFalse(now.p.Concat(now.n).Any(double.IsNaN)); Assert.IsTrue(now.c.All(v => v >= 0 && v <= 1.6));
                for (int i = 0; i < 3; i++) { double Edge(List<double> p, int s) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i] * s); foreach (int s in new[] { -1, 1 }) Assert.AreEqual(Edge(was.p, s), Edge(now.p, s), .16, look + " side " + i * s); }
                Assert.Less(now.t.Count / 3, look == Palms.DATES ? was.t.Count / 3 : 1950, "triangles of look " + look); int Of(double from, double to) => Enumerable.Range(0, now.w.Count / 3).Count(k => now.w[k * 3 + 2] > from && now.w[k * 3 + 2] < to);
                Assert.Greater(Of(3.5, 4.5), 9 * 40, "fronds"); Assert.Greater(Of(5.5, 6.5), 100, "wood"); Assert.AreEqual(look == Palms.NUTS ? 9 * 4 : 0, Of(8.9, 10), "coconuts"); Assert.AreEqual(look == Palms.DATES ? 150 * 4 : 0, Of(10, 11), "dates");
                // the trunk is where the birds, the monkeys and the nest boxes hold on to it
                for (int k = 0; k < now.w.Count / 3; k++) if (now.w[k * 3 + 2] > 5.5 && now.w[k * 3 + 2] < 6.5) { double best = 9; for (int q = 0; q <= 60; q++) { var o = Palms.Trunk(q / 60.0); double dx = now.p[k * 3] - o[0], dy = now.p[k * 3 + 1] - o[1], dz = now.p[k * 3 + 2] - o[2]; best = Math.Min(best, Math.Sqrt(dx * dx + dy * dy + dz * dz)); } Assert.Less(best, .19); }
            }
        }

        [Test]
        public void EveryFaceOfTheTrunkLooksOutwards()
        {
            var (p, _, _, t, w) = Palm(Palms.NUTS); int seen = 0; for (int k = 0; k < t.Count; k += 3)
            {
                if (w[t[k] * 3 + 2] != (float)Barks.CARD) continue; double[] At(int v) => new[] { p[v * 3], p[v * 3 + 1], p[v * 3 + 2] }; double[] a = At(t[k]), b = At(t[k + 1]), c = At(t[k + 2]), g = { (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), 0, (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]) };
                double y = (a[1] + b[1] + c[1]) / 3; var o = Palms.Trunk((y + .07) / 1.37); Assert.Greater(g[0] * ((a[0] + b[0] + c[0]) / 3 - o[0]) + g[2] * ((a[2] + b[2] + c[2]) / 3 - o[2]), 0); seen++;
            }
            Assert.Greater(seen, 200);
        }

        [Test]
        public void FromAfarAndWithoutPicturesThePalmStaysAsItWas()
        {
            for (int look = Palms.PLAIN; look < Palms.LOOKS; look++) { var a = Palm(look, far: true); var b = Palm(look, far: true, fine: false); CollectionAssert.AreEqual(b.p, a.p); CollectionAssert.AreEqual(b.c, a.c); CollectionAssert.AreEqual(b.t, a.t); Assert.IsEmpty(a.w); }
        }
    }
}
