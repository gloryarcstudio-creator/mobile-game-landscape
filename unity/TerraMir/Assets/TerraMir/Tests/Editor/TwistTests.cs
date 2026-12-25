// Two fingers turn the map (step U849).
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class TwistTests
    {
        const double DEG = Math.PI / 180;

        [Test]
        public void ASmallTurnIsAPinchAndALargeOneTurnsTheMap()
        {
            var t = new Twist(); double sum = 0; for (int k = 0; k < 10; k++) sum += t.Turn(DEG, 200); Assert.AreEqual(0, sum); Assert.IsFalse(t.On); for (int k = 0; k < 10; k++) sum += t.Turn(-DEG, 200); Assert.AreEqual(0, sum, "there and back");
            for (int k = 0; k < 40; k++) sum += t.Turn(DEG, 200); Assert.IsTrue(t.On); Assert.AreEqual(40 * DEG - Twist.IDLE, sum, 1e-9, "without a jump"); for (int k = 0; k < 40; k++) sum += t.Turn(-DEG, 200); Assert.AreEqual(-Twist.IDLE, sum, 1e-9, "once it turns it goes back at once");
            t.Begin(); Assert.IsFalse(t.On); Assert.AreEqual(0, t.Turn(3 * DEG, 200));
        }

        [Test]
        public void WhatIsNoTurn()
        {
            var t = new Twist(); for (int k = 0; k < 30; k++) t.Turn(DEG, 200); Assert.IsTrue(t.On); Assert.AreEqual(0, t.Turn(double.NaN, 200), "a finger on the sky"); Assert.AreEqual(0, t.Turn(DEG, Twist.NEAR - 1), "fingers close together"); Assert.AreEqual(0, t.Turn(Math.PI * .9, 200), "fingers that have changed places");
            Assert.AreEqual(2 * DEG, t.Turn(2 * DEG - 2 * Math.PI, 200), 1e-9, "over the half circle"); Assert.AreEqual(-2 * DEG, t.Turn(2 * Math.PI - 2 * DEG, 200), 1e-9);
        }
    }
}
