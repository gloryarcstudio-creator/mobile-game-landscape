// Checks the weather of step U79 against the prototype's updateWeather and updateWind: a clear spell of 55..95 s first,
// then rain or fog for 32..50 s and clear again for 70..130 s; the weather coming and going at .25 a second, a new kind
// showing only once the old one has gone; the sky, the fog, the sun and the sky light at four moments (golden values
// from the prototype at cam.dist 35); the rain streaks round the camera's point; the wind's new direction and strength.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WeatherTests
    {
        [Test]
        public void TheSpells()
        {
            var w = new Weather();
            Assert.AreEqual("clear", w.Kind); Assert.AreEqual("clear", w.Cur); Assert.AreEqual(0.0, w.K);
            Assert.That(w.Left, Is.InRange(55.0, 95.0));
            Assert.IsFalse(w.RainShown); Assert.IsFalse(w.RainNow());

            // clear until the time runs out, then rain or fog for 32..50 s, showing at once
            int steps = 0;
            while (w.Kind == "clear") { w.Update(.05); steps++; Assert.That(steps, Is.LessThan(2000)); }
            Assert.That(steps * .05, Is.InRange(54.9, 95.1));
            Assert.That(w.Kind, Is.EqualTo("rain").Or.EqualTo("fog"));
            Assert.That(w.Left, Is.InRange(32.0, 50.0));
            Assert.AreEqual(w.Kind, w.Cur); Assert.AreEqual(.0125, w.K, 1e-12, ".25 a second");
            for (int s = 0; s < 38; s++) w.Update(.05);
            Assert.AreEqual(.4875, w.K, 1e-9);
            Assert.AreEqual(w.Kind == "rain", w.Rain(.45)); Assert.IsFalse(w.Rain(.5)); Assert.IsFalse(w.RainNow(), "not yet hard rain");
            for (int s = 0; s < 100; s++) w.Update(.05);
            Assert.AreEqual(1.0, w.K, 1e-12, "full, and no further");
            Assert.AreEqual(w.Kind == "rain", w.RainNow()); Assert.AreEqual(w.Kind == "rain", w.RainShown);
            Assert.AreEqual(.5, w.RainOpacity, 1e-12);

            // then clear again for 70..130 s, fading at .25 a second; what showed stays named until the next kind
            string was = w.Kind;
            w.Left = .01; w.Update(.05);
            Assert.AreEqual("clear", w.Kind); Assert.AreEqual(was, w.Cur); Assert.That(w.Left, Is.InRange(70.0, 130.0));
            Assert.AreEqual(.9875, w.K, 1e-12);
            for (int s = 0; s < 100; s++) w.Update(.05);
            Assert.AreEqual(0.0, w.K, 1e-12); Assert.AreEqual(was, w.Cur);

            // a new kind waits till the old one has gone (k < .02)
            w.Kind = "rain"; w.Cur = "fog"; w.K = .5; w.Left = 40;
            w.Update(.1);
            Assert.AreEqual("fog", w.Cur); Assert.AreEqual(.475, w.K, 1e-12);
            int n = 0;
            while (w.Cur == "fog") { w.Update(.1); n++; Assert.That(n, Is.LessThan(100)); }
            Assert.That(w.K, Is.LessThan(.02 + .025 + 1e-9)); Assert.AreEqual("rain", w.Cur);

            // the weather off: it clears and stays clear
            w.On = false; w.K = .3; w.Cur = "rain"; w.Kind = "rain"; w.Left = .01;
            for (int s = 0; s < 400; s++) w.Update(.05);
            Assert.AreEqual("clear", w.Kind); Assert.AreEqual(0.0, w.K, 1e-12);
        }

        [Test]
        public void TheSkyFogAndLight()
        {
            // skyNow, scene.fog.near and far, sun.intensity and hemi.intensity in the prototype (cam.dist 35)
            void Check(string cur, double k, double eve, int sky, double near, double far, double sun, double hemi)
            {
                string at = cur + " " + k + " at eve " + eve;
                Assert.AreEqual(sky.ToString("x6"), Evening.Hex(Weather.Sky(eve, cur, k)).ToString("x6"), at);
                Assert.AreEqual(near, Weather.FogNear(35, cur, k), 1e-9, at); Assert.AreEqual(far, Weather.FogFar(35, cur, k), 1e-9, at);
                Assert.AreEqual(sun, Weather.SunK(eve, cur, k), 1e-9, at); Assert.AreEqual(hemi, Weather.HemiK(eve, cur, k), 1e-9, at);
            }
            Check("rain", .6, .3, 0xbdced5, 49.3, 123.4, 1.61492, 1.70914);
            Check("fog", .8, 0, 0xd4ebf2, 27.8, 77.8, 1.894, 2.086);
            Check("rain", 1, .9, 0xb5bfc2, 45.5, 119, 1.107, 1.6835);
            Check("fog", .25, .5, 0xdadddb, 46.5, 113.6875, 1.93725, 1.683875);

            // clear: the evening's own light, the fog at 55..130 or further out with the camera
            Check("clear", 0, 0, 0xbfe7f8, 55, 130, 2.27, 1.63);
            Assert.AreEqual(Evening.SunK(.4), Weather.SunK(.4, "clear", 0), 1e-12); Assert.AreEqual(Evening.HemiK(.4), Weather.HemiK(.4, "rain", 0), 1e-12);
            Assert.AreEqual(75.0, Weather.FogNear(50, "clear", 0), 1e-12); Assert.AreEqual(150.0, Weather.FogFar(50, "clear", 0), 1e-12);
        }

        [Test]
        public void TheRainStreaks()
        {
            var w = new Weather();
            for (int q = 0; q < Weather.RAIN_N; q++)
            {
                Assert.That(w.Seed[q * 3], Is.InRange(-18.0, 18.0)); Assert.That(w.Seed[q * 3 + 1], Is.InRange(0.0, 14.0)); Assert.That(w.Seed[q * 3 + 2], Is.InRange(-18.0, 18.0));
                w.Drop(q, 123.4, 17.45, 13.95, out double x, out double y, out double z);
                Assert.That(y, Is.InRange(0.0, 14.0));
                Assert.AreEqual(17.45 + w.Seed[q * 3] + y * .12, x, 1e-12); Assert.AreEqual(13.95 + w.Seed[q * 3 + 2], z, 1e-12);
            }
            // (seed − 13 t − .37 q) mod 14, worked out as the prototype does
            w.Seed[9] = 2; w.Seed[10] = 5; w.Seed[11] = -4;
            w.Drop(3, 7.3, 17.45, 13.95, out double x3, out double y3, out double z3);
            Assert.AreEqual(6.990000000000009, y3, 1e-9); Assert.AreEqual(20.288800000000002, x3, 1e-9); Assert.AreEqual(9.95, z3, 1e-9);
            w.Seed[22] = 9;
            w.Drop(7, 2, 0, 0, out _, out double y7, out _);
            Assert.AreEqual(8.41, y7, 1e-9);
            // falling 13 a second
            w.Drop(7, 2.05, 0, 0, out _, out double y8, out _);
            Assert.AreEqual(8.41 - .65, y8, 1e-9);

            w.Cur = "rain"; w.K = .02; Assert.IsFalse(w.RainShown);
            w.K = .03; Assert.IsTrue(w.RainShown); Assert.AreEqual(.015, w.RainOpacity, 1e-12);
            w.Cur = "fog"; Assert.IsFalse(w.RainShown);
        }

        // step U901: Cur keeps the name of the last rain; the sky is clear all the same once that rain is over
        [Test]
        public void AfterARainItIsFineAgain()
        {
            var w = new Weather();
            Assert.IsTrue(w.Fine, "at the start");
            w.Cur = "rain"; w.K = 1; Assert.IsFalse(w.Fine, "it rains");
            w.K = .5; Assert.IsFalse(w.Fine, "the last drops");
            w.K = .01; Assert.AreEqual("clear", w.Kind); Assert.IsTrue(w.Fine, "over");
        }

        [Test]
        public void TheWind()
        {
            var w = new Weather();
            var wd = new Wind { A = 1 };
            w.UpdateWind(.05, wd);
            Assert.That(wd.T, Is.InRange(25.0, 60.0)); Assert.That(wd.Ta, Is.InRange(1 - .9, 1 + .9)); Assert.That(wd.Ts, Is.InRange(.18, .78));
            Assert.AreEqual(1 + (wd.Ta - 1) * .003, wd.A, 1e-12, "turning slowly");
            Assert.AreEqual(.5 + (wd.Ts - .5) * .004, wd.S, 1e-12);
            double t0 = wd.T; w.UpdateWind(.05, wd);
            Assert.AreEqual(t0 - .05, wd.T, 1e-12, "the same aim until its time is up");

            // a hundred changes: a clear day's .48 ± .3, a hard rain's .2 more
            double lo = 9, hi = -9;
            for (int k = 0; k < 100; k++) { wd.T = 0; w.UpdateWind(.05, wd); lo = System.Math.Min(lo, wd.Ts); hi = System.Math.Max(hi, wd.Ts); Assert.That(System.Math.Abs(wd.Ta - wd.A), Is.LessThanOrEqualTo(.9 + 1e-9)); }
            Assert.That(lo, Is.InRange(.18, .3)); Assert.That(hi, Is.InRange(.66, .78));
            w.Cur = "rain"; w.K = 1; lo = 9;
            for (int k = 0; k < 100; k++) { wd.T = 0; w.UpdateWind(.05, wd); lo = System.Math.Min(lo, wd.Ts); Assert.That(wd.Ts, Is.InRange(.38, .98)); }
            Assert.That(lo, Is.LessThan(.5));
            w.Cur = "fog";
            for (int k = 0; k < 100; k++) { wd.T = 0; w.UpdateWind(.05, wd); Assert.That(wd.Ts, Is.InRange(.18, .78), "the fog brings no wind"); }
        }
    }
}
