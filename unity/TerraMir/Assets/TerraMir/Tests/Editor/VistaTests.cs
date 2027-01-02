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

        // step U1291: the five pictures of the settlement's way
        static double Mean(byte[] p, int w, int h, int y0, int y1) { double s = 0; int n = 0; for (int y = y0; y < y1; y++) for (int x = 0; x < w; x++, n++) { int o = ((h - 1 - y) * w + x) * 4; s += Bright(p[o], p[o + 1], p[o + 2]); } return s / n; }

        [Test]
        public void EveryStageHasItsOwnPicture()
        {
            const int w = 440, h = 100; var all = new byte[Vista.SCENES + 1][];
            for (int k = 1; k <= Vista.SCENES; k++)
            {
                var p = all[k] = Vista.Scene(k, w, h, 5); Assert.AreEqual(w * h * 4, p.Length); int Alpha(int x, int y) => p[((h - 1 - y) * w + x) * 4 + 3]; Assert.AreEqual(0, Alpha(0, 0)); Assert.AreEqual(0, Alpha(w - 1, 0)); Assert.AreEqual(255, Alpha(0, h - 1)); Assert.AreEqual(255, Alpha(w - 1, h - 1)); Assert.AreEqual(255, Alpha(w / 2, 0));
                int walls = 0; for (int o = 0; o < p.Length; o += 4) if (p[o] > 200 && p[o + 1] > 80 && p[o + 1] < 125 && p[o + 2] < 90) walls++; if (k < Vista.SCENES) Assert.Greater(walls, 20, "houses of stage " + k);
                for (int j = 1; j < k; j++) { int other = 0; for (int o = 0; o < p.Length; o += 4) if (Math.Abs(p[o] - all[j][o]) + Math.Abs(p[o + 1] - all[j][o + 1]) + Math.Abs(p[o + 2] - all[j][o + 2]) > 60) other++; Assert.Greater(other, w * h / 20, j + " and " + k); }
            }
            Assert.Less(Mean(all[Vista.SCENES], w, h, 0, h / 3), Mean(all[1], w, h, 0, h / 3) * .25, "the feast is held in the evening");
        }

        [Test]
        public void RibbonMedalsAndPetalsStandOnNothing()
        {
            byte At(byte[] p, int n, int x, int y, int of) => p[((n - 1 - y) * n + x) * 4 + of]; var ribbon = Vista.Ribbon(300, 56); Assert.AreEqual(300 * 56 * 4, ribbon.Length); Assert.AreEqual(0, ribbon[3]); Assert.AreEqual(255, ribbon[(28 * 300 + 150) * 4 + 3]);
            for (int k = 0; k < 6; k++)
            {
                var m = Vista.Medal(k, 64); foreach (int c in new[] { 0, 63 }) { Assert.AreEqual(0, At(m, 64, c, 0, 3)); Assert.AreEqual(0, At(m, 64, c, 63, 3)); } Assert.AreEqual(255, At(m, 64, 32, 32, 3)); if (k < 3) continue;
                var plain = Vista.Medal(k - 3, 64); int ink = 0; for (int o = 0; o < m.Length; o += 4) if (Math.Abs(m[o] - plain[o]) + Math.Abs(m[o + 1] - plain[o + 1]) + Math.Abs(m[o + 2] - plain[o + 2]) > 90) ink++; Assert.That(ink, Is.InRange(90, 700), "the pennant on the medal of the feast " + k);
            }
            for (int kind = 0; kind < Vista.FLUTTERS; kind++) for (int turn = 0; turn < Vista.TURNS; turn++) { var f = Vista.Flutter(kind, turn, 32); int seen = 0; for (int o = 3; o < f.Length; o += 4) if (f[o] > 128) seen++; Assert.That(seen, Is.InRange(8, 700), kind + " turned " + turn); }
        }
    }
}
