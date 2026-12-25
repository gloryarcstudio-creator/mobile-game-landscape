// Numbers in fewer bytes (step U868): what is lost on the way there and back.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class TightTests
    {
        [Test]
        public void KnownHalves()
        {
            foreach (var (x, h) in new[] { (0f, 0), (1f, 0x3c00), (-2f, 0xc000), (.5f, 0x3800), (65504f, 0x7bff), (6.103515625e-5f, 0x0400), (5.9604645e-8f, 1), (.333333333f, 0x3555), (1e6f, 0x7bff), (-1e6f, 0xfbff), (float.PositiveInfinity, 0x7bff), (float.NaN, 0) }) Assert.AreEqual((ushort)h, Tight.Half(x), x + "");
            Assert.AreEqual(1f, Tight.Full(0x3c00)); Assert.AreEqual(-2f, Tight.Full(0xc000)); Assert.AreEqual(65504f, Tight.Full(0x7bff));
        }

        [Test]
        public void EveryHalfComesBack()
        {
            for (int h = 0; h < 0x7c00; h++) { Assert.AreEqual((ushort)h, Tight.Half(Tight.Full((ushort)h))); if (h > 0) Assert.AreEqual((ushort)(h | 0x8000), Tight.Half(Tight.Full((ushort)(h | 0x8000)))); }
        }

        [Test]
        public void LittleIsLost()
        {
            var r = new Random(5); for (int k = 0; k < 20000; k++)
            {
                float x = (float)(r.NextDouble() * Math.Pow(2, r.Next(-12, 3))); Assert.AreEqual(x, Tight.Full(Tight.Half(x)), x / 2000 + 1e-7, "a colour");
                float s = (float)(r.NextDouble() * 2 - 1); Assert.AreEqual(s, Tight.Side(Tight.Side(s)), .5 / 127 + 1e-6, "a direction"); float u = (float)r.NextDouble(); Assert.AreEqual(u, Tight.Share(Tight.Share(u)), .5 / 65535 + 1e-6, "a place in a picture");
            }
            Assert.AreEqual(1f, Tight.Side(Tight.Side(1f))); Assert.AreEqual(-1f, Tight.Side(Tight.Side(-1f))); Assert.AreEqual(1f, Tight.Side(Tight.Side(7f))); Assert.AreEqual(0f, Tight.Side(Tight.Side(0f))); Assert.AreEqual(1f, Tight.Share(Tight.Share(1f))); Assert.AreEqual(0f, Tight.Share(Tight.Share(-3f)));
        }

        [Test]
        public void SideBySide()
        {
            Assert.AreEqual(0x00020001u, Tight.Pair(1, 2)); Assert.AreEqual(0xffff8000u, Tight.Pair(0x8000, 0xffff)); uint w = Tight.Way(1, -1, 0); Assert.AreEqual(127, w & 255); Assert.AreEqual(129, w >> 8 & 255); Assert.AreEqual(0, w >> 16);
        }
    }
}
