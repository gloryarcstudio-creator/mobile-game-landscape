// Residents who stand about talk to each other, look round and wave (step U693).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class MannersTests
    {
        static Folk.Person At(double x, double z, double rot = 0, double y = 0) => new Folk.Person { X = x, Z = z, Y = y, Rot = rot };
        static double Off(double a, double b) => Math.Abs(Math.Atan2(Math.Sin(a - b), Math.Cos(a - b)));
        static double Run(Manners m, List<Folk.Person> L, double seconds, double t = 0, Func<int, bool> idle = null, Folk.Person tapped = null, double cam = 0, Action<double> each = null)
        {
            for (int k = 0; k < seconds * 30; k++, t += 1 / 30.0) { m.Update(1 / 30.0, t, L, idle ?? (q => true), tapped, cam); each?.Invoke(t); }
            return t;
        }

        [Test]
        public void TwoWhoMeetFaceEachOtherAndSpeakByTurns()
        {
            var L = new List<Folk.Person> { At(0, 0, 2), At(.4, .3, 2) }; var m = new Manners(); int a = 0, b = 0, both = 0;
            Run(m, L, 60, each: t => { bool p = m.Speaks(0), q = m.Speaks(1); if (p) a++; if (q) b++; if (p && q) both++; });
            Assert.Less(Off(L[0].Rot, Math.Atan2(.4, .3)), .02); Assert.Less(Off(L[1].Rot, Math.Atan2(-.4, -.3)), .02);
            Assert.Greater(a, 400, "the first speaks"); Assert.Greater(b, 400, "so does the second"); Assert.AreEqual(0, both, "and never at once"); Assert.AreEqual(1, m.With(0));
        }

        [Test]
        public void WhoIsBusyIsLeftAlone()
        {
            var L = new List<Folk.Person> { At(0, 0, 2), At(.4, 0, 2), At(3, 3, 1), At(3.2, 3, 1, 1) }; var m = new Manners(); Run(m, L, 20, idle: q => q != 1);
            Assert.AreEqual(2, L[1].Rot, "the one at work is not turned"); Assert.AreEqual(0, m.With(0), "nobody talks to it"); Assert.AreEqual(0, m.With(2), "nor to one on another terrace");
            for (int k = 0; k < 4; k++) Assert.IsFalse(m.Speaks(k));
        }

        [Test]
        public void OneAloneLooksAboutFromWhereItStood()
        {
            var L = new List<Folk.Person> { At(0, 0, 1) }; var m = new Manners(); double far = 0, step = 0, was = 1; Run(m, L, 120, each: t => { far = Math.Max(far, Off(L[0].Rot, 1)); step = Math.Max(step, Off(L[0].Rot, was)); was = L[0].Rot; });
            Assert.Greater(far, .3); Assert.LessOrEqual(far, .86, "it does not turn round and round"); Assert.Less(step, .15);
        }

        [Test]
        public void TheTappedOneTurnsToThePlayerAndWavesOnce()
        {
            var L = new List<Folk.Person> { At(0, 0, 0), At(.4, 0, 0) }; var m = new Manners(); double t = Run(m, L, 5); double w = 0; m.Update(0, t, L, q => true, L[0], 2.5); Assert.IsTrue(m.Waves(L[0])); Assert.IsFalse(m.Waves(L[1])); Assert.IsFalse(m.Waves(null));
            double best = 9; Run(m, L, 6, t, tapped: L[0], cam: 2.5, each: q => { if (!m.Waves(L[0])) return; w += 1 / 30.0; best = Math.Min(best, Off(L[0].Rot, 2.5)); });
            Assert.AreEqual(Manners.WAVE, w, .1); Assert.Less(best, .05); Assert.Less(Off(L[0].Rot, Math.PI / 2), .05, "then it goes back to the talk");
        }
    }
}
