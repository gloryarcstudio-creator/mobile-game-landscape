using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U736: the game makes itself cheaper on a slow phone, and only by what helps there
    public sealed class SmoothnessTests
    {
        // a phone that needs so long for a frame: the part of the processor and the part of the picture run side by side, the screen shows sixty a second at most
        static double Phone(Easing e, double work, double picture)
        {
            double s = (e & Easing.Sharper) != 0 ? .49 : (e & Easing.Sharp) != 0 ? .7225 : 1; if ((e & Easing.Shadows) != 0) { picture *= .85; work *= .95; } if ((e & Easing.Plain) != 0) picture -= .002; double t = Math.Max(work, picture * s); return Math.Max(t, (e & Easing.Calm) != 0 ? 1 / 30.0 : 1 / 60.0);
        }
        static Smoothness Play(double work, double picture, double seconds, Easing from = Easing.None) { var s = new Smoothness(from); for (double t = 0; t < seconds;) { double dt = Phone(s.Taken, work, picture); s.Frame(dt); t += dt; } return s; }

        [Test] public void AFastPhoneKeepsEverything() { var s = Play(.008, .012, 120); Assert.AreEqual(Easing.None, s.Taken); Assert.AreEqual(60, s.PerSecond); Assert.AreEqual(1, s.Scale); }

        [Test]
        public void ASlowPictureBecomesSmallerUntilItIsSmooth()
        {
            var s = Play(.010, .028, 120); Assert.AreNotEqual(0, (int)(s.Taken & Easing.Sharp)); Assert.AreEqual(0, (int)(s.Taken & (Easing.Calm | Easing.Sharper))); Assert.Greater(s.PerSecond, 46);
            var w = Play(.010, .040, 200); Assert.AreEqual(.7, w.Scale); Assert.Greater(w.PerSecond, 46);
        }

        // step U1071: too many triangles: the simpler models are tried first and are enough, the picture stays sharp
        [Test]
        public void WhereTheModelsAreTooHeavyOnlyTheyBecomeSimpler()
        {
            var s = new Smoothness(); for (double t = 0; t < 120;) { double dt = (s.Taken & Easing.Lean) != 0 ? .018 : .026; s.Frame(dt); t += dt; } Assert.AreEqual(Easing.Lean, s.Taken); Assert.AreEqual(1, s.Scale); Assert.Greater(s.PerSecond, 50);
        }

        [Test]
        public void WhatDoesNotHelpIsGivenBack()
        {
            var s = Play(.027, .012, 120); Assert.AreEqual(1, s.Scale); Assert.AreEqual(0, (int)(s.Taken & Easing.Plain)); Assert.AreNotEqual(0, (int)(s.Taken & Easing.Calm)); Assert.AreEqual(30, s.PerSecond);       // the processor is too slow: an even thirty
            var v = Play(.050, .012, 400); Assert.AreEqual(1, v.Scale); Assert.AreEqual(0, (int)(v.Taken & Easing.Calm));
        }

        [Test]
        public void AStopAndASlowStartSayNothing()
        {
            var s = new Smoothness(); for (int k = 0; k < 60; k++) s.Frame(.12); for (int k = 0; k < 3000; k++) s.Frame(k % 100 == 0 ? .4 : 1 / 60.0); Assert.AreEqual(Easing.None, s.Taken); Assert.AreEqual(60, s.PerSecond);
            for (int k = 0; k < 150; k++) s.Frame(.03); Assert.AreEqual(Easing.None, s.Taken); for (int k = 0; k < 600; k++) s.Frame(1 / 60.0); Assert.AreEqual(Easing.None, s.Taken);        // one slow window alone
        }

        [Test] public void WhatHelpedIsKeptAtTheNextStart() { var s = Play(.010, .028, 60, Easing.Sharp | Easing.Shadows); Assert.AreEqual(Easing.Sharp | Easing.Shadows, s.Taken & (Easing.Sharp | Easing.Shadows)); Assert.Greater(s.PerSecond, 46); }
    }
}
