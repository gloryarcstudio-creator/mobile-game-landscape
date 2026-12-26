// Step U903: the sky of a walk. The picture of the clouds closes round, leaves most of the sky free and ends before the horizon; the stars stand over the horizon and not in a cloud; the sun is up by day and
// gone when it is night, the moon is up then; every colour is one a screen can show, and the light never jumps from one moment of the day to the next.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HeavenTests
    {
        static byte[] sky; static byte[] Sky => sky ??= Heaven.Clouds();
        static int Depth(int i, int j) => Sky[(j * Heaven.W + i) * 4];

        // step U908: the low clouds over the land
        [Test]
        public void LowCloudsAreWhiteByAFineDayOnly()
        {
            Assert.AreEqual(0, Heaven.LowK(0, 0), 1e-9); Assert.Greater(Heaven.LowK(SunPath.SUNSET, 0), .95); Assert.AreEqual(1, Heaven.LowK(1, 0), 1e-9); Assert.Greater(Heaven.LowK(0, 1), .8);
            double was = 0; for (double e = 0; e <= 1; e += .01) { double k = Heaven.LowK(e, 0); Assert.LessOrEqual(k, 1); Assert.Less(System.Math.Abs(k - was), .06, "at " + e); was = k; }
        }

        [Test]
        public void TheClouds()
        {
            Assert.AreEqual(Heaven.W * Heaven.H * 4, Sky.Length); int over = 0, jump = 0, most = 0;
            for (int j = 0; j < Heaven.H; j++)
            {
                for (int i = 0; i < Heaven.W; i++) { if (Depth(i, j) > Heaven.Cover(0, 0)[0] * 255) over++; if (i > 0) most = System.Math.Max(most, System.Math.Abs(Depth(i, j) - Depth(i - 1, j))); }
                jump = System.Math.Max(jump, System.Math.Abs(Depth(0, j) - Depth(Heaven.W - 1, j)));
            }
            Assert.That(over / (double)(Heaven.W * Heaven.H), Is.InRange(.12, .5), "part of the sky"); Assert.LessOrEqual(jump, most, "it closes round");
            for (int i = 0; i < Heaven.W; i++) Assert.Less(Depth(i, 0), 26, "none on the horizon");
            CollectionAssert.AreEqual(Sky, Heaven.Clouds(), "the same sky each time");
        }

        [Test]
        public void TheRowsOfThePicture()
        {
            for (double d = 0; d <= Heaven.TOP; d += 3) Assert.AreEqual(d, Heaven.DegreesOf(Heaven.RowOf(d)), 1e-9);
            Assert.Greater(Heaven.RowOf(10), .4, "many rows near the horizon");
        }

        [Test]
        public void TheStars()
        {
            var all = Heaven.Stars(Sky); Assert.AreEqual(Heaven.STARS, all.Length);
            foreach (var s in all)
            {
                Assert.AreEqual(1, s[0] * s[0] + s[1] * s[1] + s[2] * s[2], 1e-9); Assert.Greater(s[1], .03); Assert.That(s[4], Is.InRange(.05, 1.0));
                double up = System.Math.Asin(s[1]) * 180 / System.Math.PI, round = System.Math.Atan2(s[0], s[2]) / (2 * System.Math.PI); if (round < 0) round += 1;
                if (up < Heaven.TOP) Assert.LessOrEqual(Depth((int)(round * Heaven.W) % Heaven.W, (int)(Heaven.RowOf(up) * (Heaven.H - 1))), 90, "not in a cloud");
            }
            Assert.AreEqual(0, Heaven.StarsK(0, 0, 0)); Assert.AreEqual(1, Heaven.StarsK(1, 0, 0), 1e-9); Assert.AreEqual(0, Heaven.StarsK(1, 1, 0), 1e-9, "none in the rain");
        }

        [Test]
        public void TheSunAndTheMoon()
        {
            for (double t = 0; t < Evening.DAY_LEN; t += 1)
            {
                double e = Evening.At(t); var way = Heaven.Way(SunPath.At(t), e); Assert.AreEqual(1, way[0] * way[0] + way[1] * way[1] + way[2] * way[2], 1e-9);
                if (e < .2) Assert.Greater(way[1], .1, "the sun is up at " + t); if (Heaven.Disc(e, 0, 0) > .01 && Heaven.Moon(e)) Assert.Greater(way[1], .2, "the moon is up at " + t);
                if (e > .68 && e < .7) Assert.Less(way[1], -.12, "the sun has set at " + t);
            }
            Assert.AreEqual(0, Heaven.Disc(0, 1, 0), 1e-9, "behind the rain's clouds");
        }

        // step U905
        [Test]
        public void ThePathOnTheSea()
        {
            double Of(double t) { double e = Evening.At(t); return Heaven.PathK(e, Heaven.Way(SunPath.At(t), e)[1], 0, 0); }
            double was = Of(0), noon = Of(Evening.DAY_LEN * .3), sunset = 0, night = Of(SunPath.When(1));
            for (double t = 0; t < Evening.DAY_LEN; t += .05) { double k = Of(t); Assert.That(k, Is.InRange(0.0, 1.0)); Assert.Less(System.Math.Abs(k - was), .05, "no jump at " + t); was = k; if (Evening.At(t) < .6) sunset = System.Math.Max(sunset, k); }
            Assert.Greater(sunset, .9); Assert.Less(noon, .4); Assert.That(night, Is.InRange(.4, .6)); Assert.AreEqual(0, Heaven.PathK(.4, .05, 1, 0), 1e-9, "not in the rain");
        }

        [Test]
        public void TheColours()
        {
            var low = new[] { .7, .88, .97 };
            foreach (double wet in new[] { 0, .5, 1.0 }) foreach (double fog in new[] { 0, 1.0 })
            {
                double[] was = null;
                for (double e = 0; e <= 1.0001; e += .01)
                {
                    var now = new System.Collections.Generic.List<double>(); foreach (var c in new[] { Heaven.High(e, low, wet, fog), Heaven.Lit(e, wet), Heaven.Dim(e, wet), Heaven.Glow(e), Heaven.Haze(low, e, wet, fog) }) now.AddRange(c);
                    now.Add(Heaven.GlowK(e, wet, fog)); foreach (double c in now) Assert.That(c, Is.InRange(0.0, 1.0));
                    if (was != null) for (int k = 0; k < was.Length; k++) Assert.Less(System.Math.Abs(was[k] - now[k]), .05); was = now.ToArray();
                }
            }
            var haze = Heaven.Haze(low, .45, 0, 0); Assert.Greater(haze[0], low[0]); Assert.Less(haze[2], low[2], "a warm mist in the evening");
            CollectionAssert.AreEqual(low, Heaven.Haze(low, 0, 0, 0), "by day as it is");
        }
    }
}
