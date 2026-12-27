// What flies between the camera and the place it looks at (step U825): how much of it is there, and which things are meant.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PassingTests
    {
        [Test]
        public void ItThinsOutOnItsWayToTheCamera()
        {
            Assert.AreEqual(1, Passing.Kept(1)); Assert.AreEqual(1, Passing.Kept(Passing.WHOLE)); Assert.AreEqual(0, Passing.Kept(Passing.GONE)); Assert.AreEqual(0, Passing.Kept(-.2)); double last = 1;
            for (double t = 1; t > 0; t -= .01) { double k = Passing.Kept(t); Assert.LessOrEqual(k, last); Assert.Less(last - k, .16, "evenly"); last = k; }
        }

        [Test]
        public void ThePlaneOfTheShaderSaysTheSame()
        {
            var dice = new Random(5); foreach (var (dist, pitch, yaw) in new[] { (9.0, .95, .3), (14.0, 1.2, 2.1), (26.0, .7, 5.0) })
            {
                double cp = Math.Cos(pitch), sp = Math.Sin(pitch), fx = -cp * Math.Sin(yaw), fz = -cp * Math.Cos(yaw), fy = -sp, px = 20 - fx * dist, py = Passing.AIM - fy * dist, pz = 30 - fz * dist, way = Passing.Way(py, fy); Assert.AreEqual(dist, way, 1e-9, "to the place the camera looks at");
                var q = Passing.Plane(px, py, pz, fx, fy, fz, way); for (int k = 0; k < 50; k++) { double x = 20 + dice.NextDouble() * 10 - 5, y = dice.NextDouble() * 12, z = 30 + dice.NextDouble() * 10 - 5, part = ((x - px) * fx + (y - py) * fy + (z - pz) * fz) / dist; Assert.AreEqual(Passing.Kept(part), Passing.Kept(q, x, y, z), 1e-9); }
                // the ground in the lower edge of the picture is far beyond the fliers' band
                double low = pitch + 16 * Math.PI / 180, far = low < Math.PI / 2 ? dist * sp / Math.Sin(low) * Math.Cos(16 * Math.PI / 180) : dist; Assert.Greater(far / dist, Passing.WHOLE);
            }
            Assert.AreEqual(0, Passing.Way(9, 0), "level"); Assert.AreEqual(0, Passing.Way(1, -.5), "below the plane");
        }

        // step U1005: a rider between the camera and the companion of a walk is a ghost there; the companion and what they have in their hands are whole
        [Test]
        public void WhatIsOnTheLineOfSightIsAGhost()
        {
            const double WIDE = .46; foreach (double way in new[] { 1.9, 2.6, 3.3 })
            {
                Assert.AreEqual(Passing.GHOST, Passing.Seen(way, way - Passing.CLEAR - Passing.FADE, 0, WIDE), 1e-9); Assert.AreEqual(1, Passing.Seen(way, way - Passing.CLEAR, 0, WIDE), 1e-9, "at the companion"); Assert.AreEqual(1, Passing.Seen(way, way + 1, 0, WIDE), 1e-9, "behind them"); Assert.AreEqual(1, Passing.Seen(way, 1, WIDE * Passing.OUTER, WIDE), 1e-9, "beside it"); Assert.AreEqual(1, Passing.Seen(way, 1, 0, 0), "no walk");
                double last = 0; for (double side = 0; side < 1; side += .02) { double k = Passing.Seen(way, 1, side, WIDE); Assert.GreaterOrEqual(k, last); if (side > 0) Assert.Less(k - last, .09, "softly"); last = k; }
            }
            Assert.IsTrue(Passing.Hides(3.3, 2, .3, .5, WIDE)); Assert.IsFalse(Passing.Hides(3.3, 3.3, 0, .5, WIDE), "the companion"); Assert.IsFalse(Passing.Hides(3.3, 2, 2, .5, WIDE), "far beside"); Assert.IsFalse(Passing.Hides(3.3, -1, 0, .5, WIDE), "behind the camera"); Assert.IsFalse(Passing.Hides(3.3, 2, 0, .5, 0), "no walk");
            Assert.AreEqual(Passing.GHOST, Passing.Seen(1.3, .8, 0, WIDE, Passing.CLOSE), 1e-9, "a horse right before them"); Assert.AreEqual(1, Passing.Seen(1.3, 1.16, 0, WIDE, Passing.CLOSE), 1e-9); Assert.IsTrue(Passing.Hides(1.3, .8, 0, .1, WIDE, Passing.CLOSE));
            // whatever is seen through is drawn with the material that can do it
            for (double deep = 0; deep < 3.3; deep += .1) for (double side = 0; side < 1.2; side += .1) if (Passing.Seen(3.3, deep, side, WIDE) < 1 - 1e-9) Assert.IsTrue(Passing.Hides(3.3, deep, side, .01, WIDE));
        }

        [Test]
        public void OnlyWhatIsHighOverTheGroundIsMeantAndTheNotebookShowsItWhole()
        {
            Assert.IsFalse(Passing.Flies(4.3, 3.2), "a cow on a hill"); Assert.IsTrue(Passing.Flies(6, 1.2)); Assert.IsFalse(Passing.Flies(1, -4), "a boat over the deep sea"); Assert.IsFalse(Passing.Flies(4.6, 3.2)); Assert.IsTrue(Passing.Flies(4.6, 3.2, Passing.LOW), "right before a camera that is low itself (step U875)");
            Assert.IsFalse(Passing.Meant("hpy_nest")); Assert.IsFalse(Passing.Meant("hpy_chick_head")); foreach (var n in new[] { "cnd_body", "swallow", "mob_crow_wing", "rs_egl_wing_l", "gyp_wing", "kestrel" }) Assert.IsTrue(Passing.Meant(n), n);
            foreach (double pitch in new[] { .6, .95, 1.4 }) for (double y = 3; y < 9; y += .5) { double d = Passing.Room(y, pitch), part = 1 - (y - Passing.AIM) / (d * Math.Sin(pitch)); Assert.AreEqual(1, Passing.Kept(part), y + " seen from " + d); }
        }
    }
}
