using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U792: the light of the evening's lamps, written down in a small map of the island
    public class LamplightTests
    {
        static Lamplight.Source At(double x, double z, double y = 2, double far = 2.5, double power = 1) => new Lamplight.Source(x, y, z, far, power);
        // what the shader reads there: the light, the height it comes from, the way to it
        static (double light, double high, double wayX, double wayZ) Read(Lamplight l, double x, double z) { int k = ((int)(z * Lamplight.PER) * l.W + (int)(x * Lamplight.PER)) * 4; double r = l.Map[k] / 255.0; return (r * r * Lamplight.MOST, l.Map[k + 1] / 255.0 * Lamplight.TALL, l.Map[k + 2] / 255.0 * 2 - 1, l.Map[k + 3] / 255.0 * 2 - 1); }

        [Test]
        public void ALampLightsWhatIsNearAndLessFartherOff()
        {
            var l = new Lamplight(20, 30); Assert.AreEqual(20 * 30 * Lamplight.PER * Lamplight.PER * 4, l.Map.Length); l.Draw(new[] { At(10.5, 12.5) }); double before = 9; for (double d = 0; d < 2.4; d += 1.0 / Lamplight.PER) { var q = Read(l, 10.5 + d, 12.5); Assert.Less(q.light, before); before = q.light; Assert.AreEqual(2, q.high, .04); }
            Assert.AreEqual(1, Read(l, 10.5, 12.5).light, .05); Assert.AreEqual(0, Read(l, 13.4, 12.5).light); Assert.AreEqual(0, Read(l, 2, 2).light);
        }

        [Test]
        public void ItSaysFromWhereTheLightComes()
        {
            var l = new Lamplight(20, 30); l.Draw(new[] { At(10.5, 12.5) }); var east = Read(l, 12, 12.5); Assert.Less(east.wayX, -.5); Assert.AreEqual(0, east.wayZ, .05); var north = Read(l, 10.5, 11); Assert.Greater(north.wayZ, .5); Assert.AreEqual(0, north.wayX, .05); var under = Read(l, 10.5, 12.5); Assert.AreEqual(0, under.wayX, .05); Assert.AreEqual(0, under.wayZ, .05);
        }

        // two lamps give more light than one, from the side of the nearer; never more than the map can hold
        [Test]
        public void LampsAddUp()
        {
            var one = new Lamplight(20, 30); one.Draw(new[] { At(10, 12) }); var two = new Lamplight(20, 30); two.Draw(new[] { At(10, 12), At(12, 12, 3) }); Assert.Greater(Read(two, 11, 12).light, Read(one, 11, 12).light * 1.7); Assert.Less(Read(two, 10.4, 12).high, 2.5); Assert.Greater(Read(two, 11.7, 12).high, 2.5);
            var many = new List<Lamplight.Source>(); for (int k = 0; k < 40; k++) many.Add(At(10, 12)); two.Draw(many); Assert.AreEqual(Lamplight.MOST, Read(two, 10, 12).light, .02);
        }

        [Test]
        public void ALampAtTheEdgeOfTheMapStaysInIt() { var l = new Lamplight(20, 30); Assert.DoesNotThrow(() => l.Draw(new[] { At(.1, .1), At(19.9, 29.9), At(-1, 40), At(5, 5, 2, 0), At(5, 5, 2, 2, 0) })); Assert.Greater(Read(l, .2, .2).light, .5); Assert.AreEqual(0, Read(l, 5, 5).light); }

        // a lantern that is lit or put out comes and goes gently, one that only flickers does not redraw the map
        [Test]
        public void LampsComeAndGoGently()
        {
            var l = new Lamplight(20, 30); var a = (1L, At(5, 5)); var b = (2L, At(9, 5)); Assert.IsTrue(l.Follow(new[] { a }, .15, true)); Assert.AreEqual(1, Read(l, 5, 5).light, .06); Assert.IsFalse(l.Follow(new[] { a }, .15, false)); Assert.IsFalse(l.Follow(new[] { (1L, At(5, 5, 2, 2.5, .97)) }, .15, false));
            Assert.IsTrue(l.Follow(new[] { a, b }, .15, false)); double first = Read(l, 9, 5).light; Assert.IsTrue(first > .1 && first < .4, "it grows: " + first); for (int k = 0; k < 6; k++) l.Follow(new[] { a, b }, .15, false); Assert.AreEqual(1, Read(l, 9, 5).light, .1); Assert.IsFalse(l.Follow(new[] { a, b }, .15, false));
            Assert.IsTrue(l.Follow(new[] { b }, .15, false)); double left = Read(l, 5, 5).light; Assert.IsTrue(left > .5 && left < .95, "it fades: " + left); for (int k = 0; k < 6; k++) l.Follow(new[] { b }, .15, false); Assert.AreEqual(0, Read(l, 5, 5).light); Assert.AreEqual(1, l.Count);
        }

        // the lamps of the scenes: a fire on the ground lights it; what somebody carries goes with them
        [Test]
        public void OnlyTheGrovesLanternsLightTheirSquare() { Assert.IsTrue(Festivities.Glows("feastgrove", out double high, out double far, out double power)); Assert.IsTrue(high > .5 && far > 1 && power > .3); Assert.IsFalse(Festivities.Glows("ringyard", out high, out far, out power)); }
    }
}
