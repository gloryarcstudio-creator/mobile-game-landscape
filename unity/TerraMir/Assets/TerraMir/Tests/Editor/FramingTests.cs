using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FramingTests
    {
        // the point of the ground is seen where it was asked for
        [Test] public void GroundIsUnderThePoint()
        {
            double tan = Math.Tan(16 * Math.PI / 180);
            foreach (double pitch in new[] { .5, .8, 1.2 }) foreach (double dist in new[] { 10.0, 24, 60 }) foreach (double x in new[] { -.7, 0, .6 }) foreach (double y in new[] { -.8, 0, .5 }) foreach (double high in new[] { 0, 2.4 })
            {
                Framing.Ground(x, y, dist, pitch, tan, 2.1667, high, out double right, out double near);
                double s = Math.Sin(pitch), c = Math.Cos(pitch), back = near - dist * c, down = high - dist * s, deep = -down * s - back * c, up = down * c - back * s;
                Assert.AreEqual(x, right / (deep * tan * 2.1667), 1e-9); Assert.AreEqual(y, up / (deep * tan), 1e-9);
            }
        }

        [Test] public void MiddleStaysTheMiddle()
        {
            Framing.Ground(0, 0, 24, .8, .29, 2, 0, out double right, out double near); Assert.AreEqual(0, right, 1e-9); Assert.AreEqual(0, near, 1e-9);
        }

        // a phone with a tall card: beside it; a low bar: above it, under the cards on top
        [Test] public void TheLargerPartIsTaken()
        {
            Framing.Free(1404, 648, 65, 1320, 75, 242, 300, 972, out double x, out double y); Assert.AreEqual((972 + 1320) / 1404.0 - 1, x, 1e-9); Assert.Less(Math.Abs(y), .2);
            Framing.Free(1404, 1000, 65, 1320, 75, 162, 850, 972, out x, out y); Assert.Less(Math.Abs(x), .02); Assert.AreEqual(1 - (162 + 850) / 1000.0, y, 1e-9);
        }
    }
}
