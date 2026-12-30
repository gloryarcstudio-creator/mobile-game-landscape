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

        // step U1151: the two ends of a shadow may lie beside two sides of the picture and nothing of it in between
        [Test]
        public void AShadowThatPassesTheCornerOfThePictureIsNotDrawn()
        {
            var e = Eye(); int kept = 0, all = 0; var r = new Random(7);
            for (int k = 0; k < 4000; k++)
            {
                double x = r.NextDouble() * 60 - 30, y = r.NextDouble() * 8, z = r.NextDouble() * 60 - 20; if (e.Sees(x, y, z, .3, false)) { Assert.IsTrue(e.Sees(x, y, z, .3, true)); continue; } all++;
                bool falls = false; for (double t = 0; y - .83 * t > InSight.LOW - .3 && !falls; t += .05) falls = e.Sees(x - .44 * t, y - .83 * t, z - .33 * t, .29, false); bool said = e.Sees(x, y, z, .3, true); if (falls) Assert.IsTrue(said, $"{x} {y} {z}: its shadow is in the picture"); if (said) { kept++; Assert.IsTrue(falls || Close(e, x, y, z), $"{x} {y} {z}: nothing of it is in the picture"); }
            }
            Assert.Greater(kept, 50); Assert.Greater(all, kept * 4);
        }
        static bool Close(InSight e, double x, double y, double z) { for (double t = 0; y - .83 * t > InSight.LOW - 1.3; t += .05) if (e.Sees(x - .44 * t, y - .83 * t, z - .33 * t, .45, false)) return true; return false; }

        [Test]
        public void WhatThrowsItsShadowFarAwayIsLeftOut()
        {
            var e = Eye(); double t = 12 / .83, x = .44 * t, z = 10 + .33 * t; Assert.IsTrue(e.Sees(x, 12, z, .3, true)); e.Reach = 3; Assert.IsFalse(e.Sees(x, 12, z, .3, true)); Assert.IsTrue(e.Sees(0, 0, 10, .3, true), "in the picture itself");
        }

        [Test]
        public void AThingBesideThePictureCountsByItsShadow()
        {
            var e = Eye(); double whole = e.Large(0, 0, 10, 1), shade = e.Large(-16, 0, 10, 1); Assert.Less(shade, whole * .4); Assert.Greater(shade, 0); e.Most = .01; Assert.AreEqual(.01, e.Large(-16, 0, 10, 1), 1e-9); Assert.AreEqual(whole, e.Large(0, 0, 10, 1), 1e-9);
            Assert.IsTrue(e.Holds(0, 0, 10, .5, .5, .5)); Assert.IsFalse(e.Holds(-16, 0, 10, 1, 1, 1)); Assert.IsTrue(e.Holds(-16, 0, 10, 12, 1, 1), "a long one reaches in"); Assert.IsFalse(e.Holds(0, 0, -20, 2, 2, 2));
        }
    }
}
