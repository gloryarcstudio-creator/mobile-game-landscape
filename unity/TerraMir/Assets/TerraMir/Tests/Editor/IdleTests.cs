using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U879: fewer pictures while nobody touches the game
    public sealed class IdleTests
    {
        static double Until(Idle i, bool saving, double dt = 1 / 60.0) { double t = 0; while (t < 60) { t += dt; if (i.Frame(dt, false, 0, saving)) return t; } return -1; }

        [Test]
        public void AStillGameRestsAndATouchWakesIt()
        {
            var i = new Idle(); Assert.AreEqual(Idle.PATIENCE, Until(i, false), .05); Assert.IsTrue(i.Rests); Assert.IsFalse(i.Frame(1 / 30.0, false, 0, false)); Assert.IsTrue(i.Frame(1 / 30.0, true, 0, false), "at once"); Assert.IsFalse(i.Rests);
            Assert.AreEqual(Idle.PATIENCE, Until(i, false), .05, "from the last touch on");
        }

        [Test]
        public void AViewThatMovesIsNotStill()
        {
            var i = new Idle(); for (int k = 0; k < 6000; k++) Assert.IsFalse(i.Frame(1 / 60.0, false, .01, true)); Assert.IsFalse(i.Rests); Assert.AreEqual(Idle.SHORT, Until(i, true), .05); Assert.IsTrue(i.Frame(1 / 30.0, false, .3, true), "the camera flies"); Assert.IsFalse(i.Rests);
        }

        [Test]
        public void ALongFrameIsNoRest()
        {
            var i = new Idle(); Assert.IsFalse(i.Frame(300, false, 0, false), "the phone was in a pocket"); Assert.IsFalse(i.Rests); Until(i, false); Assert.IsTrue(i.Rests); i.Wake(); Assert.IsTrue(i.Frame(1 / 60.0, false, 0, false)); Assert.IsFalse(i.Rests);
        }
    }
}
