// Step U870: Core/SunPath.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SunPathTests
    {
        const double DAY = Evening.DAY_LEN;

        [Test]
        public void AtNoonItStandsWhereItAlwaysStood()
        {
            var a = SunPath.At(DAY * .3); double l = Math.Sqrt(16 * 16 + 30 * 30 + 12 * 12); Assert.AreEqual(-16 / l, a[0], .01); Assert.AreEqual(30 / l, a[1], .01); Assert.AreEqual(-12 / l, a[2], .01); Assert.AreEqual(1, SunPath.Makes(DAY * .3), .01);
        }

        [Test]
        public void ItNeverJumpsAndNeverComesFromBehindTheIsland()
        {
            var was = SunPath.At(0); for (double t = .1; t <= DAY * 2; t += .1)
            {
                var a = SunPath.At(t); double dot = Math.Min(1, a[0] * was[0] + a[1] * was[1] + a[2] * was[2]); Assert.Less(Math.Acos(dot) * 180 / Math.PI, .13, "at " + t); was = a;
                Assert.AreEqual(1, Math.Sqrt(a[0] * a[0] + a[1] * a[1] + a[2] * a[2]), 1e-9); Assert.Less(a[0], 0, "from the west"); Assert.Less(a[2], 0, "from the south"); Assert.Greater(SunPath.Height(t), 29.9); Assert.Less(SunPath.Height(t), 56.4); Assert.Less(SunPath.Makes(t), 1.45);
            }
        }

        [Test]
        public void TheGoldenLightIsLowAndTheShadowsWander()
        {
            Assert.AreEqual(.5, Evening.At(DAY * .65), .01); Assert.AreEqual(30, SunPath.Height(DAY * .65), .1); Assert.AreEqual(30, SunPath.Height(DAY * .95), .1); Assert.Less(SunPath.At(DAY * .6)[0] - SunPath.At(DAY * .02)[0], -.25, "it goes from the south to the west");
        }

        [Test]
        public void TheLightOfAPhotograph()
        {
            Assert.AreEqual(0, Evening.At(SunPath.When(0)), 1e-9, "a day"); Assert.AreEqual(1, Evening.At(SunPath.When(1)), 1e-9, "a night"); Assert.That(Evening.At(SunPath.When(SunPath.SUNSET)), Is.InRange(.15, .7), "a sunset");
            Assert.Less(Heaven.Way(SunPath.At(SunPath.When(SunPath.SUNSET)), SunPath.SUNSET)[1], .13, "low over the sea"); Assert.Greater(Heaven.Way(SunPath.At(SunPath.When(SunPath.SUNSET)), SunPath.SUNSET)[1], .03);
            Assert.AreEqual(SunPath.Makes(70), SunPath.Over(SunPath.At(70)[1]), 1e-9);
        }
    }
}
