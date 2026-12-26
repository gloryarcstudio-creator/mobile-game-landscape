// Step U902: the campaign's rainbow. Violet inside and red outside, the second bow the other way round and paler, no light at the rims and at the ends; from any height, in a wide picture and in a tall one,
// its top is in the view and it is as wide as the view.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BowTests
    {
        static double[] Up(double r) => Bow.Light(r, System.Math.PI / 2);
        static double At(double from, double to, double u) => from + (to - from) * u;

        [Test]
        public void ItsColours()
        {
            var inside = Up(At(Bow.INNER, 1, .15)); var outside = Up(At(Bow.INNER, 1, .85));
            Assert.Greater(inside[2], inside[0], "violet and blue inside"); Assert.Greater(outside[0], outside[2] * 3, "red outside");
            var near = Up(At(Bow.SECOND, Bow.LAST, .15)); var far = Up(At(Bow.SECOND, Bow.LAST, .85));
            Assert.Greater(near[0], near[2] * 3, "the second bow begins with red"); Assert.Greater(far[2], far[0]);
            Assert.Less(near[0], outside[0] * .4, "and is paler");
            foreach (double r in new[] { Bow.GLOW, 1.0, 1.08, Bow.SECOND, Bow.LAST }) foreach (double c in Up(r)) Assert.AreEqual(0, c, 1e-6, "no edge at " + r);
            foreach (double c in Bow.Light(.93, 0)) Assert.AreEqual(0, c, 1e-9, "no edge at its ends");
            for (double r = Bow.GLOW; r < Bow.LAST; r += .01) foreach (double c in Up(r)) Assert.That(c, Is.InRange(0.0, 1.1));
        }

        [Test]
        public void ItSpansThePicture([Values(.46, .75, 1.33, 2.17)] double aspect)
        {
            double tall = System.Math.Tan((aspect < 1 ? 22 : 16) * System.Math.PI / 180); Bow.Span(tall, aspect, out double radius, out double middle);
            Assert.That((middle + radius) / tall, Is.InRange(.5, .9), "its top is in the view"); Assert.Greater(radius, tall * aspect * .85, "as wide as the view");
        }

        [Test]
        public void OnAWalkItStandsOverTheHorizon()
        {
            double radius = Bow.FAR * System.Math.Tan(Bow.WIDE), top = Bow.FAR * System.Math.Tan(Bow.TOP);
            Assert.Greater(top, 5); Assert.Greater(radius, top, "its ends go down behind the land");
            Assert.Less(System.Math.Sqrt(Bow.FAR * Bow.FAR + radius * radius * Bow.LAST * Bow.LAST), 95, "nearer than the walk's far plane");
        }
    }
}
