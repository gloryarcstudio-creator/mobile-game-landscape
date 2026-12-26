using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U907: two fingers that go up lay the map down
    public sealed class TiltTests
    {
        static double Drag(Tilt t, int n, double ax, double ay, double bx, double by, double x = 200, double y = 20) { double sum = 0; for (int k = 0; k < n; k++) sum += t.Turn(ax, ay, bx, by, x, y); return sum; }

        [Test]
        public void TwoFingersUpLayTheMapDownAndDownLiftIt()
        {
            var t = new Tilt(); t.Begin(); Assert.AreEqual(0, Drag(t, 3, 0, 2, 0, 2)); Assert.IsFalse(t.On); double low = Drag(t, 40, 0, 2, .3, 2.2); Assert.IsTrue(t.On); Assert.Less(low, -.25); Assert.Greater(low, -.42);
            double back = Drag(t, 40, 0, -2, 0, -2); Assert.Greater(back, .25, "the same fingers bring it back"); Assert.IsTrue(t.On); Drag(t, 30, 3, 0, -3, 0); Assert.IsTrue(t.On, "until they are lifted"); t.Begin(); Assert.IsFalse(t.On);
        }

        [TestCase(0, 2, 0, -2, 200, 20)]        // a turn
        [TestCase(-2, 0, 2, 0, 200, 20)]        // a pinch
        [TestCase(2, 0, 2, 0, 200, 20)]         // the map moved aside
        [TestCase(1.6, 2, 1.6, 2, 200, 20)]     // or slantwise
        [TestCase(0, 3, 0, 1, 200, 20)]         // a pinch and a turn
        [TestCase(0, 2, 0, 2, 20, 200)]         // one finger over the other
        [TestCase(0, 3, 0, 0, 200, 20)]         // only one of them goes
        public void WhatElseTwoFingersDoTiltsNothing(double ax, double ay, double bx, double by, double x, double y)
        {
            var t = new Tilt(); t.Begin(); Assert.AreEqual(0, Drag(t, 40, ax, ay, bx, by, x, y)); Assert.IsFalse(t.On); Assert.AreEqual(0, Drag(t, 40, 0, 2, 0, 2)); Assert.IsFalse(t.On, "nor does the rest of that touch");
        }

        [Test]
        public void FingersThatTurnTheMapDoNotTiltIt() { var t = new Tilt(); t.Begin(); t.Not(); Drag(t, 40, 0, 2, 0, 2); Assert.IsFalse(t.On); t.Begin(); Drag(t, 40, 0, 2, 0, 2); t.Not(); Assert.IsTrue(t.On); }

        [Test]
        public void FromFarAwayTheViewStaysHigher()
        {
            double half = 16 * Math.PI / 180; Assert.Less(Tilt.Least(9, half), Tilt.LOW); Assert.Less(Tilt.Least(35, half), Tilt.LOW); double was = 0; for (double d = 9; d <= 108; d += 3) { double p = Tilt.Least(d, half); Assert.GreaterOrEqual(p, was); Assert.Greater(p, half, "no more sky than a strip"); Assert.Less(p, Tilt.USUAL); was = p; }
            Assert.Greater(Tilt.Least(9, 22 * Math.PI / 180), 22 * Math.PI / 180);
        }

        [Test]
        public void ALowViewLooksAtTheHillAndNotUnderIt()
        {
            double Hill(double x, double z) => x > 5 ? 6 : .3; Assert.AreEqual(0, Tilt.Raise(Tilt.USUAL, Hill, 12, 9, 1.2)); Assert.AreEqual(4.8, Tilt.Raise(Tilt.LOW, Hill, 12, 9, 1.2), 1e-9); Assert.AreEqual(0, Tilt.Raise(Tilt.LOW, Hill, 0, 9, 1.2), 1e-9, "the sea is not under the plane");
            double was = 0; for (double p = Tilt.USUAL; p >= .35; p -= .01) { double up = Tilt.Raise(p, Hill, 12, 9, 1.2); Assert.GreaterOrEqual(up, was); Assert.Less(up - was, .25); was = up; }
        }

        [Test]
        public void TheCameraKeepsOverWhatStandsAroundIt()
        {
            const double YAW = .6, D = 12; double flat = Tilt.Clear((x, z, r) => .9, 10, 1.2, 10, YAW, D, .4); Assert.AreEqual(.4, flat);
            // a wood 3 high, 4 to 14 behind the point it looks at
            double Wood(double x, double z, double r) { double b = (x - 10) * Math.Sin(YAW) + (z - 10) * Math.Cos(YAW); return b > 4 - r && b < 14 + r ? 5.4 : .9; }
            double p = Tilt.Clear(Wood, 10, 1.2, 10, YAW, D, .4); Assert.Greater(p, .4); Assert.LessOrEqual(p, Tilt.USUAL); Assert.Greater(1.2 + D * Math.Sin(p), 5.4);
            Assert.AreEqual(Tilt.USUAL, Tilt.Clear((x, z, r) => 40, 10, 1.2, 10, YAW, D, .4), 1e-9, "never higher than the usual view"); Assert.AreEqual(1.1, Tilt.Clear((x, z, r) => 40, 10, 1.2, 10, YAW, D, 1.1), 1e-9, "a steep view is the player's own");
        }
    }
}
