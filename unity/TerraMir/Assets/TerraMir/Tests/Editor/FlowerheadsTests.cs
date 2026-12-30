using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U1148: the meadow's flowers right before the camera of a walk
    public class FlowerheadsTests
    {
        static readonly int[] KINDS = { Lawn.DAISY, Lawn.BUTTERCUP, Lawn.CLOVER, Lawn.BELL, Lawn.POPPY, Lawn.CORNFLOWER };
        static double Out(Sculpt m, int k) => Math.Sqrt(m.Pos[k * 3] * m.Pos[k * 3] + m.Pos[k * 3 + 2] * m.Pos[k * 3 + 2]);
        static void Sound(Sculpt m, string what)
        {
            Assert.Greater(m.Tri.Count, 0, what); Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count); foreach (int k in m.Tri) Assert.IsTrue(k >= 0 && k < m.Count, what);
            foreach (double x in m.Pos.Concat(m.Nor).Concat(m.Col)) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), what); foreach (double c in m.Col) Assert.IsTrue(c >= 0 && c <= 1, what); for (int k = 0; k < m.Nor.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(m.Nor[k] * m.Nor[k] + m.Nor[k + 1] * m.Nor[k + 1] + m.Nor[k + 2] * m.Nor[k + 2]), .001, what);
        }

        [Test]
        public void EachIsFinerThanTheOneItStandsForAndAsLarge()
        {
            foreach (int kind in KINDS)
            {
                var m = Flowerheads.Head(kind); var far = Wildflowers.Head(kind); Sound(m, "kind " + kind); Assert.AreSame(m, Flowerheads.Head(kind), "made once"); Assert.Greater(m.Tri.Count, far.Tri.Count * 2, "kind " + kind); Assert.Less(m.Tri.Count / 3, 700, "kind " + kind);
                double wide = Enumerable.Range(0, m.Count).Max(k => Out(m, k)), was = Enumerable.Range(0, far.Count).Max(k => Out(far, k)); Assert.AreEqual(was, wide, .28 * was, "kind " + kind + ": it does not grow as one comes near"); for (int k = 1; k < m.Pos.Count; k += 3) Assert.IsTrue(m.Pos[k] > -.6 && m.Pos[k] < 1.4, "kind " + kind + " " + m.Pos[k]);
            }
            Assert.IsNull(Flowerheads.Head(Lawn.GRASS)); Assert.IsNull(Flowerheads.Head(Lawn.CORNFLOWER + 1)); Sound(Flowerheads.Trefoil, "trefoil"); Assert.AreSame(Flowerheads.Trefoil, Flowerheads.Trefoil);
        }

        // the colours of the near one and of the far one are the same flower's
        [Test]
        public void TheyKeepTheirColours()
        {
            foreach (int kind in KINDS)
            {
                double[] Tint(Sculpt m) { var sum = new double[3]; double all = 0; for (int t = 0; t < m.Tri.Count; t += 3) { int a = m.Tri[t], b = m.Tri[t + 1], c = m.Tri[t + 2]; double ux = m.Pos[b * 3] - m.Pos[a * 3], uz = m.Pos[b * 3 + 2] - m.Pos[a * 3 + 2], vx = m.Pos[c * 3] - m.Pos[a * 3], vz = m.Pos[c * 3 + 2] - m.Pos[a * 3 + 2], area = Math.Abs(ux * vz - uz * vx); all += area; for (int i = 0; i < 3; i++) sum[i] += area * (m.Col[a * 3 + i] + m.Col[b * 3 + i] + m.Col[c * 3 + i]) / 3; } return sum.Select(x => x / all).ToArray(); }
                double[] near = Tint(Flowerheads.Head(kind)), far = Tint(Wildflowers.Head(kind)); for (int i = 0; i < 3; i++) Assert.AreEqual(far[i], near[i], .2, "kind " + kind + " colour " + i);
            }
        }

        [Test]
        public void ThePoppyHasADarkHeartAndTheDaisyWhitePetals()
        {
            var poppy = Flowerheads.Head(Lawn.POPPY); for (int k = 0; k < poppy.Count; k++) if (Out(poppy, k) > .8) { Assert.Greater(poppy.Col[k * 3], .7); Assert.Less(poppy.Col[k * 3 + 2], .1); }
            Assert.Greater(Enumerable.Range(0, poppy.Count).Count(k => Out(poppy, k) < .12 && poppy.Col[k * 3] < .1), 3);
            var daisy = Flowerheads.Head(Lawn.DAISY); for (int k = 0; k < daisy.Count; k++) if (Out(daisy, k) > .5) Assert.Greater(daisy.Col[k * 3 + 2], .8);
        }
    }
}
