// Step U1178: beside a small animal the camera of a walk comes quite close, and an animal drawn in parts is taken as one.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SmallCompanyTests
    {
        static Company With(double size, bool snug = true) { var c = new Company { Snug = snug }; c.Set(3, 2.05, 4, size, 2, 0, 0, 0); return c; }
        // how much of the picture's height it takes, at the walk's 46 degrees
        static double Share(double size, double dist) => size / (2 * dist * Math.Tan(23 * Math.PI / 180));

        [TestCase(.08)] [TestCase(.12)] [TestCase(.16)] [TestCase(.20)] [TestCase(.24)]
        public void ASmallOneIsSeenLarge(double size)
        {
            Assert.Greater(Share(size, With(size).Dist), .18); Assert.Less(With(size).Dist, With(size, false).Dist); Assert.GreaterOrEqual(With(size).Dist, .5); Assert.Less(With(size).Y, 2.05 + size);
        }

        [Test]
        public void ALargeOneIsSeenAsBefore()
        {
            foreach (double size in new[] { .26, .4, .8, 1.4, 3.5 }) Assert.AreEqual(With(size, false).Dist, With(size).Dist, 1e-9); Assert.AreEqual(With(.25).Dist, With(.249).Dist, .06, "no jump between the two");
        }

        [Test]
        public void OneThatComesOutOfItsBurrowIsTakenForAsLargeAsItWas()
        {
            var c = With(.1); c.Set(3, 2.05, 4, .6, 2, 0, 0, .1); double far = c.Dist; c.Set(3, 2.05, 4, .3, 2, 0, 0, .1); Assert.AreEqual(far, c.Dist, 1e-9); var page = With(.6, false); page.Set(3, 2.05, 4, .3, 2, 0, 0, .1); Assert.AreEqual(.3, page.Size, 1e-9);
        }

        [Test]
        public void FlowersLeanAsideBeforeASmallOne()      // step U1182
        {
            foreach (double size in new[] { .1, .3, .6 }) Assert.AreEqual(Math.Max(.04, size / 2), With(size).Low, 1e-9); Assert.AreEqual(0, With(.8).Low, "a large one is seen over them"); var bird = new Company { Snug = true }; bird.Set(3, 9, 4, .3, 2, 0, 0, 0); Assert.AreEqual(0, bird.Low, "nor before one that sits high up");
        }

        [TestCase("Кузнечики", true)] [TestCase("Кошка и бабочка", false)] [TestCase("Кошка с котятами", false)] [TestCase("Уж на валуне", true)]
        public void OneOfTwoIsNotLookedAtAlone(string name, bool alone) => Assert.AreEqual(alone, Company.Alone(name));

        static List<(double X, double Y, double Z, double S)> Beads(int n, double step, double size) { var l = new List<(double X, double Y, double Z, double S)>(); for (int k = 0; k < n; k++) l.Add((5 + k * step, 1, 7, size)); return l; }

        [Test]
        public void ASnakeIsOneAnimal()
        {
            Assert.IsTrue(SightTouch.Joined(Beads(8, .03, .07), 5.2, 1, 7, out double x, out double y, out double z, out double size)); Assert.AreEqual(5.105, x, 1e-6); Assert.AreEqual(1, y, 1e-6); Assert.AreEqual(7, z, 1e-6); Assert.AreEqual(.26, size, .03);
            var two = Beads(4, .03, .07); two.Add((5.6, 1, 7, .07)); Assert.IsTrue(SightTouch.Joined(two, 5, 1, 7, out x, out _, out _, out size)); Assert.Less(x, 5.1); Assert.Less(size, .2, "another one a step away is another one");
            Assert.IsFalse(SightTouch.Joined(two, 5.6, 1, 7, out _, out _, out _, out _), "that one is alone"); Assert.IsFalse(SightTouch.Joined(Beads(30, .05, .1), 5, 1, 7, out _, out _, out _, out _), "a swarm"); Assert.IsFalse(SightTouch.Joined(Beads(1, 0, .1), 5, 1, 7, out _, out _, out _, out _));
        }

        static SightTouch Touch(out Notebook book, bool whole)
        {
            book = new Notebook(new SightSet { groups = new[] { "Звери" }, list = new[] { new Sight { k = "wolf86", n = "Волк на холме", h = "Воет", m = new[] { "wolf", "wolfeye" } } } }); return new SightTouch(book) { OnGlass = (x, y, z) => new[] { x * 10, z * 10, 10.0 }, Whole = whole };
        }
        static void Frame(SightTouch t, Notebook b, params (string mesh, double x, double size)[] drawn) { t.Begin(); foreach (var d in drawn) { var l = b.Of(d.mesh); if (t.Cares(l)) t.Thing(l, d.x, 1, 10, d.size); } t.End(.05); }

        [TestCase(true, 10.4, .8)] [TestCase(false, 10.0, .02)]
        public void TheWolfIsMeantAndNotItsEye(bool whole, double x, double size)
        {
            var t = Touch(out var b, whole); t.Press(100, 100); t.Tap(false); for (int k = 0; k < 4; k++) Frame(t, b, ("wolfeye", 10, .02), ("wolf", 10.4, .8)); Assert.AreEqual(0, t.K); Assert.AreEqual(x, t.X, 1e-6); Assert.AreEqual(size, t.Size, 1e-6);
        }

        [Test]
        public void TheCameraStepsBackFromOneThatTurnsOutToBeLarger()
        {
            var s = new Stroll(); s.Fit(0, .6, .34, Stroll.LOWEST, 12); s.Begin(5, 1, 5, 0); Assert.AreEqual(.6, s.Dist, .01); s.Resize(.6, 1.8); for (int k = 0; k < 200; k++) s.Update(.05, 5, 1, 5, 0); Assert.AreEqual(1.8, s.Dist, .02);
        }
    }
}
