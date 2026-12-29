using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U1076: the plants round the trees from close by (Core/Groundlings)
    public class GroundlingsTests
    {
        static (List<double> p, List<double> n, List<double> c, List<int> t) Of(int kind) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Groundlings.Make(kind, p, n, c, t); return (p, n, c, t); }

        [Test]
        public void TheyAreAsLargeAsThoseOfBefore()
        {
            // how high and how wide the straight ones of Runtime/HabitatView are
            var high = new[] { .23, .23, .085 }; var wide = new[] { .11, .24, .11 }; for (int kind = 0; kind < Groundlings.KINDS; kind++)
            {
                var (p, _, _, _) = Of(kind); double top = 0, low = 9, out2 = 0; for (int k = 0; k < p.Count; k += 3) { top = Math.Max(top, p[k + 1]); low = Math.Min(low, p[k + 1]); out2 = Math.Max(out2, Math.Sqrt(p[k] * p[k] + p[k + 2] * p[k + 2])); }
                Assert.AreEqual(high[kind], top, .05, "kind " + kind); Assert.Greater(low, -.03, "kind " + kind); Assert.Less(out2, wide[kind] * 1.45, "kind " + kind); Assert.Greater(out2, wide[kind] * .6, "kind " + kind);
            }
        }

        [Test]
        public void TheyAreSoundAndNotHeavy()
        {
            var most = new[] { 60, 460, 160 }; for (int kind = 0; kind < Groundlings.KINDS; kind++)
            {
                var (p, n, c, t) = Of(kind); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(0, t.Count % 3); Assert.Less(t.Count / 3, most[kind], "kind " + kind); Assert.Greater(t.Count / 3, 30);
                foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.That(v, Is.InRange(0.0, 1.3)); foreach (int k in t) Assert.Less(k, p.Count / 3); for (int k = 0; k < n.Count; k += 3) Assert.Greater(n[k + 1], 0, "all are lit from above, on both sides alike");
                // every face has its other side
                var sides = new HashSet<(int, int, int)>(); for (int k = 0; k < t.Count; k += 3) { int a = t[k], b = t[k + 1], d = t[k + 2]; while (a > b || a > d) (a, b, d) = (b, d, a); sides.Add((a, b, d)); } foreach (var (a, b, d) in sides) Assert.IsTrue(sides.Contains((a, d, b)));
            }
        }

        [Test]
        public void AFrondGrowsNarrowTowardsItsTip()
        {
            var (p, _, _, _) = Of(Groundlings.FERN); double wide = 0, end = 0, tip = 0; for (int k = 0; k < p.Count; k += 3) { double r = Math.Sqrt(p[k] * p[k] + p[k + 2] * p[k + 2]); tip = Math.Max(tip, r); }
            // the first frond lies along x
            for (int k = 0; k < p.Count; k += 3) { if (p[k] <= 0 || Math.Abs(p[k + 2]) > .1) continue; if (p[k] > tip * .25 && p[k] < tip * .55) wide = Math.Max(wide, Math.Abs(p[k + 2])); if (p[k] > tip * .93) end = Math.Max(end, Math.Abs(p[k + 2])); }
            Assert.Greater(wide, .05); Assert.Less(end, wide * .75);
        }
    }
}
