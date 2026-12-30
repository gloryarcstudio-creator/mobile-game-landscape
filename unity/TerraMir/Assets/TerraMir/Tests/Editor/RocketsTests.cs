// Checks this game's own salute (step U1175, Core/Rockets).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class RocketsTests
    {
        static Salute Fest(Func<double> fest, int seed = 1175) => new Salute(seed) { Grand = true, Eve = () => .8, Fest = fest };

        [Test]
        public void EveryShellHasItsTurn()
        {
            var s = Fest(() => 30); var seen = new List<Salute.Shell>(); int most = 0;
            for (int k = 0; k < 4000; k++)
            {
                int before = s.Bursts; s.Update(1 / 30.0, true, 10, 5, 12); most = Math.Max(most, s.Lights.Count);
                if (s.Bursts == before + 1) seen.Add(s.Lights.Last(q => q.Kind >= Salute.Shell.Ball && q.Kind != Salute.Shell.Crumb).Kind);
            }
            Assert.AreEqual(5, seen.Distinct().Count(), string.Join(" ", seen.Distinct())); Assert.Greater(seen.Count, 60);
            for (int k = 1; k < seen.Count; k++) if (seen[k] == seen[k - 1]) Assert.Fail("twice running: " + seen[k]);
            Assert.LessOrEqual(most, Salute.MANY); Assert.Greater(most, 150);
        }

        [Test]
        public void EachShellIsRoundAndGoesOut([Values(Salute.Shell.Ball, Salute.Shell.Willow, Salute.Shell.Ring, Salute.Shell.Crackle, Salute.Shell.Palm)] Salute.Shell kind)
        {
            var s = Fest(() => 0); s.Burst(new Salute.Light { X = 10, Y = 8, Z = 12 }, kind); int n = s.Lights.Count; Assert.GreaterOrEqual(n, 14);
            Assert.AreEqual(1, s.Flares.Count); Assert.GreaterOrEqual(s.Brightest(out double first), -1);
            double wide = 0, low = 99, lit = first;
            for (int k = 0; k < 30 * 5; k++)
            {
                s.Update(1 / 30.0, true, 10, 5, 12); s.Brightest(out double light); lit = Math.Max(lit, light);
                if (k == 24 && s.Lights.Count == n) { Assert.AreEqual(10, s.Lights.Average(q => q.X), .35, "its middle stays"); Assert.AreEqual(12, s.Lights.Average(q => q.Z), .35, "its middle stays"); }
                for (int m = 0; m < s.Lights.Count; m++)
                {
                    var q = s.Lights[m]; double b = s.Bright(m, k * .05); if (b < 0 || b > 1.0001 || double.IsNaN(b)) Assert.Fail("a light burns from 0 to 1: " + b);
                    wide = Math.Max(wide, Math.Sqrt((q.X - 10) * (q.X - 10) + (q.Z - 12) * (q.Z - 12))); if (b > .1) low = Math.Min(low, q.Y); Assert.Greater(q.Tail, 0); Assert.Greater(q.Wide, 0);
                }
            }
            Assert.That(wide, Is.InRange(1.2, 2.6), "how wide it opens"); Assert.Greater(low, 4.8, "it goes out over the roofs"); Assert.Greater(lit, .7); Assert.AreEqual(0, s.Lights.Count, "the sky is empty again"); Assert.AreEqual(0, s.Flares.Count);
        }

        [Test]
        public void ThePageKeepsItsOwn()
        {
            var s = new Salute { Eve = () => .8, Fest = () => 10 }; for (int k = 0; k < 200; k++) s.Update(.05, true, 10, 5, 12);
            Assert.Greater(s.Bursts, 1); Assert.AreEqual(0, s.Flares.Count); Assert.IsTrue(s.Lights.All(q => q.Kind == Salute.Shell.None));
        }
    }
}
