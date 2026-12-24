using NUnit.Framework;
using System;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U769: what is in the picture is drawn, and what throws its shadow there; the rest is not
    public class InSightTests
    {
        // an eye ten above the ground that looks along +z and down, half of a right angle
        static InSight Eye()
        {
            double s = Math.Sqrt(.5); var e = new InSight(); Assert.IsFalse(e.Ready); e.Set(0, 10, 0, 0, -s, s, 1, 0, 0, 0, s, s, Math.Tan(16 * Math.PI / 180), Math.Tan(16 * Math.PI / 180) * 2, 60); e.Sun(-.44, -.83, -.33); Assert.IsTrue(e.Ready); return e;
        }

        [Test]
        public void WhatIsInThePictureIsSeen()
        {
            var e = Eye();
            foreach (var p in new[] { new[] { 0d, 0, 10 }, new[] { 6d, 0, 10 }, new[] { -6d, 0, 10 }, new[] { 0d, 0, 6 }, new[] { 0d, 0, 17 }, new[] { 0d, 5, 5 } }) foreach (bool shadow in new[] { false, true }) Assert.IsTrue(e.Sees(p[0], p[1], p[2], .1, shadow), string.Join(" ", p));
        }

        [Test]
        public void WhatIsBesideOrBehindIsNot()
        {
            var e = Eye(); foreach (var p in new[] { new[] { 14d, 0, 10 }, new[] { -14d, 0, 10 }, new[] { 0d, 0, -12 }, new[] { 0d, 0, 1 }, new[] { 0d, 0, 60 }, new[] { 0d, 20, -5 } }) Assert.IsFalse(e.Sees(p[0], p[1], p[2], .1, false), string.Join(" ", p));
            Assert.IsTrue(e.Sees(14, 0, 10, 8, false), "a large thing reaches in"); Assert.IsFalse(e.Sees(0, -70, 80, 1, true), "farther than the eye sees");
        }

        [Test]
        public void AShadowThatFallsIntoThePictureKeepsItsOwner()
        {
            var e = Eye(); double t = 12 / .83;       // it hangs twelve above a place in the picture, against the light
            double x = 0 + .44 * t, z = 10 + .33 * t; Assert.IsFalse(e.Sees(x, 12, z, .3, false)); Assert.IsTrue(e.Sees(x, 12, z, .3, true)); Assert.IsFalse(e.Sees(x + 40, 12, z, .3, true));
        }

        [Test]
        public void ANearThingIsLarger()
        {
            var e = Eye(); double near = e.Large(0, 5, 5, .5), far = e.Large(0, 0, 10, .5); Assert.AreEqual(2, near / far, 1e-9); Assert.AreEqual(.5 / (Math.Sqrt(200) * Math.Tan(16 * Math.PI / 180)), far, 1e-9); Assert.AreEqual(9, e.Large(0, 10, 0, .5));
        }
    }
}
