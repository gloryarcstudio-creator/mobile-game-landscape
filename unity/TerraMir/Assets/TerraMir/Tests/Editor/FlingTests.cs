// The way the map goes on after a finger (step U688).
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FlingTests
    {
        static double Way(Fling f, double dt, out double t) { double s = 0; t = 0; while (f.Step(dt, out double dx, out _)) { s += dx; t += dt; if (t > 20) break; } return s; }

        [Test]
        public void GoesOnAndStops([Values(1 / 120.0, 1 / 60.0, 1 / 20.0)] double dt)
        {
            var f = new Fling(); for (double t = 0; t < .3; t += dt) f.Held(20 * dt, 0, dt);
            Assert.IsFalse(f.On); Assert.IsFalse(f.Step(dt, out _, out _)); Assert.AreEqual(20, f.Speed, .1);
            f.Let(1, 50); Assert.IsTrue(f.On); double way = Way(f, dt, out double took);
            Assert.AreEqual(20 / 4.2, way, .1); Assert.AreEqual(1.17, took, .06); Assert.IsFalse(f.On); Assert.AreEqual(0, f.Speed);
        }

        [Test]
        public void ARestingFingerLeavesIt()
        {
            var f = new Fling(); for (int k = 0; k < 20; k++) f.Held(.4, .3, 1 / 60.0);
            for (int k = 0; k < 12; k++) f.Held(0, 0, 1 / 60.0);
            f.Let(1, 50); Assert.IsFalse(f.On); Assert.AreEqual(0, f.Speed);
        }

        [Test]
        public void NoFasterThanThat()
        {
            var f = new Fling(); for (int k = 0; k < 40; k++) f.Held(3, -4, 1 / 60.0);
            f.Let(1, 30); Assert.AreEqual(30, f.Speed, 1e-9); Assert.IsTrue(f.Step(1 / 60.0, out double dx, out double dy)); Assert.AreEqual(-4 / 3.0, dy / dx, 1e-9);
            f.Stop(); Assert.IsFalse(f.Step(1 / 60.0, out _, out _));
            f.Held(1, 0, 0); f.Let(1, 30); Assert.IsFalse(f.On, "no time has passed");
        }
    }
}
