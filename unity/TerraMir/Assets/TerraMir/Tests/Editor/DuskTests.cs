// The dusk of the island U455 (step U678): the day keeps the page's light, the evening is never too dark to play in, and nothing jumps on the way.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class DuskTests
    {
        static double Light(double[] c) => .2126 * c[0] + .7152 * c[1] + .0722 * c[2];

        [Test] public void TheDayIsThePages()
        {
            CollectionAssert.AreEqual(new[] { 1, .96, .86 }, Dusk.Sun(0)); CollectionAssert.AreEqual(new double[] { 1, 1, 1 }, Dusk.Hemi(0)); CollectionAssert.AreEqual(new double[] { 0, 0, 0 }, Dusk.Night(0));
            Assert.AreEqual(1, Dusk.SunK(0)); Assert.AreEqual(1, Dusk.HemiK(0)); CollectionAssert.AreEqual(new[] { .5, .6, .7 }, Dusk.Sky(new[] { .5, .6, .7 }, 0));
        }

        [Test] public void GoldFirstThenBlue()
        {
            var g = Dusk.Sun(.4); var b = Dusk.Sun(1);
            Assert.Greater(g[0], g[2] + .3, "golden halfway"); Assert.Greater(b[2], b[0] + .3, "blue when it has come");
            Assert.Greater(Dusk.SunK(.4), .8, "the gold is still bright"); Assert.Less(Dusk.SunK(1), .6, "the dusk is not");
        }

        [Test] public void ClearEnoughAndSmooth()
        {
            double[] sky = { .8, .9, 1 };
            for (int k = 0; k <= 200; k++)
            {
                double e = k / 200.0; var n = Dusk.Night(e);
                Assert.Greater(Dusk.SunK(e) * Light(Dusk.Sun(e)), .25); Assert.Greater(Dusk.HemiK(e) * Light(Dusk.Hemi(e)), .4);
                foreach (double v in n) Assert.That(v, Is.InRange(0, .6));
                if (k == 0) continue;
                double w = e - .005; Assert.Less(Math.Abs(Dusk.SunK(e) - Dusk.SunK(w)), .02); Assert.Less(Math.Abs(Dusk.HemiK(e) - Dusk.HemiK(w)), .02);
                for (int q = 0; q < 3; q++)
                {
                    Assert.Less(Math.Abs(Dusk.Sun(e)[q] - Dusk.Sun(w)[q]), .02); Assert.Less(Math.Abs(Dusk.Sky(sky, e)[q] - Dusk.Sky(sky, w)[q]), .02); Assert.Less(Math.Abs(n[q] - Dusk.Night(w)[q]), .02);
                }
            }
        }
    }
}
