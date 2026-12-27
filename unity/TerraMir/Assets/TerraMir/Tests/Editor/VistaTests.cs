// Step U967: the strait painted at the head of the sheets that greet the player.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class VistaTests
    {
        const int INK = 0x173d42;      // the letters of the interface
        static double Bright(int r, int g, int b) { double L(int v) { double c = v / 255.0; return c <= .04045 ? c / 12.92 : Math.Pow((c + .055) / 1.055, 2.4); } return .2126 * L(r) + .7152 * L(g) + .0722 * L(b); }

        // points of a sheet 600 wide, 64 high, at several sizes of the screen
        [Test]
        public void TheNameOfTheSheetCanBeReadOnTheSky([Values(1f, 1.5f, 2.4f)] float u, [Values(520, 600)] int wide)
        {
            int w = (int)(wide * u), h = (int)(64 * u); var p = Vista.Draw(w, h, 6 * u); Assert.AreEqual(w * h * 4, p.Length); double ink = Bright(INK >> 16, INK >> 8 & 255, INK & 255), least = 99;
            for (int y = (int)(5 * u); y < (int)(39 * u); y++) for (int x = (int)(18 * u); x < (int)(190 * u); x++) { int o = ((h - 1 - y) * w + x) * 4; least = Math.Min(least, (Bright(p[o], p[o + 1], p[o + 2]) + .05) / (ink + .05)); }
            Assert.Greater(least, 5, "dark letters on a light sky");
        }

        [Test]
        public void OnlyItsUpperCornersAreRound()
        {
            const int w = 900, h = 96; var p = Vista.Draw(w, h, 9); int Alpha(int x, int y) => p[((h - 1 - y) * w + x) * 4 + 3];
            Assert.AreEqual(0, Alpha(0, 0)); Assert.AreEqual(0, Alpha(w - 1, 0)); Assert.AreEqual(255, Alpha(0, h - 1)); Assert.AreEqual(255, Alpha(w - 1, h - 1)); Assert.AreEqual(255, Alpha(w / 2, 0)); Assert.AreEqual(255, Alpha(0, 12));
        }

        // a red band of the lighthouse and a striped sail are there whatever the width
        [Test]
        public void ThereAreALighthouseAndASail([Values(420, 600, 840)] int wide)
        {
            var p = Vista.Draw(wide, 64, 6); float isle = Math.Max(wide * 100f / 64 * .60f, 250); bool Red(float x, float y) { int o = ((63 - (int)(y * .64f)) * wide + (int)(x * .64f)) * 4; return p[o] > 180 && p[o + 1] < 110; }
            Assert.IsTrue(Red(isle + 61, 50), "the band of the lighthouse"); Assert.IsTrue(Red(isle - 176, 66), "the stripe of the sail");
        }
    }
}
