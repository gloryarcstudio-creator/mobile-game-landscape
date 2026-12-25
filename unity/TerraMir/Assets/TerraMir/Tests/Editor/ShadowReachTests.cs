// Step U869: Core/ShadowReach.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ShadowReachTests
    {
        const double PITCH = .72, ANGLE = 32 * System.Math.PI / 180, WIDE = 2340 / 1080.0;

        [Test]
        public void AllTheGroundOfTheUsualPictureHasShadows()
        {
            foreach (double dist in new[] { 9.0, 15, 25, 35, 48 })
            {
                double ground = ShadowReach.Ground(dist, PITCH, ANGLE, WIDE), reach = ShadowReach.For(dist, PITCH, ANGLE, WIDE, 110);
                Assert.Greater(ground, dist, "the upper edge of the picture is farther than its middle"); Assert.Greater(reach, ground, dist + ": shadows end in the picture"); Assert.Less(reach, System.Math.Max(ShadowReach.LEAST, ground * ShadowReach.SPARE * ShadowReach.STEP) + 1e-9, dist + ": the map is wasted");
            }
            Assert.Greater(ShadowReach.For(35, PITCH, ANGLE, WIDE, 110), 45, "so far they reached on a phone before");
        }

        [Test]
        public void NearTheGroundShadowsAreFinerAndFarOffTheyStopAtTheLimit()
        {
            Assert.Less(ShadowReach.For(9, PITCH, ANGLE, WIDE, 110), 30); Assert.AreEqual(110, ShadowReach.For(108, PITCH, ANGLE, WIDE, 110)); Assert.AreEqual(45, ShadowReach.For(35, PITCH, ANGLE, WIDE, 45));
            Assert.AreEqual(110, ShadowReach.For(20, .25, ANGLE, WIDE, 110), "the horizon is in the picture");
        }

        [Test]
        public void TheReachChangesInFewSteps()
        {
            var seen = new System.Collections.Generic.HashSet<double>(); double before = 0; for (double d = 9; d <= 108; d += .25) { double r = ShadowReach.For(d, PITCH, ANGLE, WIDE, 150); Assert.GreaterOrEqual(r, before); before = r; seen.Add(r); }
            Assert.Less(seen.Count, 14);
        }
    }
}
