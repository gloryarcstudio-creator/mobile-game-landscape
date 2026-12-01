// Checks the rainbow of step U82 against the prototype's updateRainbow and rbGeo: ready once it has rained hard, coming
// when the rain clears by day (told once each time), lasting 42 s, fading in over 5 s and out over 7, paler in the
// evening, standing 3 beyond the camera's point at the sea's level less .4; the arc's colours and alpha at six of its
// vertices as the prototype's colour attribute holds them.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class RainbowTests
    {
        [Test]
        public void AfterTheRain()
        {
            var rb = new Rainbow(); var w = new Weather { Kind = "rain", Cur = "rain", K = .6 };
            int told = 0; rb.Toast += (msg, secs) => { Assert.AreEqual(Rainbow.TOAST, msg); told++; };
            rb.Update(.1, w, 0, 10, 12);
            Assert.IsFalse(rb.Ready, "k .6 is not yet enough"); Assert.IsFalse(rb.On);
            w.K = .61; rb.Update(.1, w, 0, 10, 12);
            Assert.IsTrue(rb.Ready);
            // clearing: still too much rain, then the evening, then by day
            w.Kind = "clear"; w.K = .45; rb.Update(.1, w, 0, 10, 12);
            Assert.IsFalse(rb.On);
            w.K = .44; rb.Update(.1, w, .4, 10, 12);
            Assert.IsFalse(rb.On, "not in the evening");
            rb.Update(.1, w, .39, 10, 12);
            Assert.IsTrue(rb.On); Assert.IsFalse(rb.Ready); Assert.AreEqual(1, told);
            Assert.AreEqual(Rainbow.LEN - .1, rb.T, 1e-12, "counted down in the same frame");
            Assert.AreEqual(10.0, rb.X); Assert.AreEqual(12.0, rb.Z);
            rb.Update(.1, w, 0, 30, 30);
            Assert.AreEqual(1, told, "once"); Assert.AreEqual(10.0, rb.X, 1e-12, "it stays where it came");
            // 42 s and gone
            for (int s = 0; s < 420; s++) rb.Update(.1, w, 0, 10, 12);
            Assert.IsFalse(rb.On);
            // a fog clearing brings none
            w.Kind = "fog"; w.Cur = "fog"; w.K = 1; rb.Update(.1, w, 0, 0, 0);
            w.Kind = "clear"; w.K = .3; rb.Update(.1, w, 0, 0, 0);
            Assert.IsFalse(rb.On); Assert.AreEqual(1, told);
        }

        [Test]
        public void FadeAndPlace()
        {
            Assert.AreEqual(0.0, Rainbow.Fade(42, 0), 1e-12);
            Assert.AreEqual(.5, Rainbow.Fade(39.5, 0), 1e-12, "half in after 2.5 s");
            Assert.AreEqual(1.0, Rainbow.Fade(20, 0), 1e-12);
            Assert.AreEqual(.5, Rainbow.Fade(3.5, 0), 1e-12, "half out 3.5 s before the end");
            Assert.AreEqual(.6, Rainbow.Fade(20, .5), 1e-12, "paler in the evening");
            var rb = new Rainbow { X = 10, Z = 12 };
            rb.Place(.19, out double x, out double y, out double z);
            Assert.AreEqual(10 + System.Math.Sin(.19) * 3, x, 1e-12); Assert.AreEqual(.53, y, 1e-12); Assert.AreEqual(12 + System.Math.Cos(.19) * 3, z, 1e-12);
        }

        [Test]
        public void TheColours()
        {
            // rbGeo's position and colour attributes at vertices 0, 199, 455, 124, 325 and 231 in the prototype
            double[][] v =
            {
                new[] { 5.400000095367432, 0, 0.2541520297527313, 0.10702314972877502, 0.8713670969009399, 0 },
                new[] { 3.72642536614534e-16, 6.085714340209961, 0.09394562244415283, 0.5877543091773987, 0.4018179476261139, 0.9749279618263245 },
                new[] { -7, 8.572527703398379e-16, 0.8631572127342224, 0.10224173218011856, 0.06847816705703735, 2.7228979520272248e-31 },
                new[] { 4.959384441375732, 3.116187810897827, 0.06992922723293304, 0.4534558951854706, 0.7629894018173218, 0.7818312644958496 },
                new[] { -4.079404830932617, 5.115411758422852, 0.9179592728614807, 0.6356619000434875, 0.06182331219315529, 0.7818313241004944 },
                new[] { 6.225071430206299, 1.0576821565628052, 0.4567200541496277, 0.6760078072547913, 0.11170687526464462, 0.3592742681503296 },
            };
            foreach (var p in v)
            {
                var c = Rainbow.Color(p[0], p[1]);
                for (int q = 0; q < 4; q++) Assert.AreEqual(p[2 + q], c[q], 1e-6, "at " + p[0] + ", " + p[1] + " component " + q);
            }
            Assert.AreEqual(7, Rainbow.BAND.Length);
        }
    }
}
