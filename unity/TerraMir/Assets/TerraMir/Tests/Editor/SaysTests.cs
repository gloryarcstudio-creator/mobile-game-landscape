using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U1123: the cards over neighbours who talk
    public sealed class SaysTests
    {
        static byte[] At(byte[] px, int n, double x, double y) { int i = (int)(x * n / 24), j = n - 1 - (int)(y * n / 24), at = (j * n + i) * 4; return new[] { px[at], px[at + 1], px[at + 2], px[at + 3] }; }

        [Test]
        public void EveryCardHasItsOwnPictureOnTheSamePaper()
        {
            const int n = 96; var blank = Says.Draw(Says.BLANK, n); var seen = new HashSet<string>();
            for (int k = 0; k < Says.KINDS; k++)
            {
                var px = Says.Draw(k, n); Assert.AreEqual(n * n * 4, px.Length); Assert.IsTrue(seen.Add(Convert.ToBase64String(px)), "card " + k + " looks like another one"); int painted = 0;
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                {
                    int at = (j * n + i) * 4; if (px[at + 3] != blank[at + 3]) Assert.Fail("card " + k + ": painted beside the paper"); if (px[at] == blank[at] && px[at + 1] == blank[at + 1] && px[at + 2] == blank[at + 2]) continue; painted++;
                    double x = (i + .5) * 24 / n, y = (n - 1 - j + .5) * 24 / n; Assert.IsTrue(x > Says.LEFT + 1 && x < 24 - Says.LEFT - 1 && y > Says.TOP + .9 && y < Says.LOW - .9, "card " + k + ": over the frame at " + x + ", " + y);
                }
                Assert.Greater(painted, n * n * .04, "card " + k + ": nothing to see from the map");
            }
        }

        [Test]
        public void TheTailPointsDownInTheMiddle()
        {
            const int n = 192; var px = Says.Draw(Says.BLANK, n); Assert.AreEqual(255, At(px, n, 12, 9)[3], "paper"); Assert.Greater(At(px, n, 12, 9)[0], 235); Assert.Less(At(px, n, 12, 21.8)[2], 130, "the wooden rim"); Assert.Greater(At(px, n, 12, 21.8)[3], 200);
            Assert.AreEqual(0, At(px, n, 6, 21)[3]); Assert.AreEqual(0, At(px, n, 18, 21)[3]); foreach (double x in new[] { .1, 23.9 }) foreach (double y in new[] { .1, 23.9 }) Assert.AreEqual(0, At(px, n, x, y)[3], "nothing at the corners");
            for (double y = 3; y < Says.LOW + 2; y += .25) Assert.Greater(At(px, n, 12, y)[0], 225, "no line across the paper where the tail begins: " + y);      // the paper goes on into the tail
        }

        [Test]
        public void TheRowHoldsThemSideBySide()
        {
            var row = Says.Picture(); Assert.AreEqual(Says.SIDE * Says.KINDS * Says.SIDE * 4, row.Length); var third = Says.Draw(3, Says.SIDE); for (int j = 0; j < Says.SIDE; j += 7) for (int i = 0; i < Says.SIDE * 4; i++) Assert.AreEqual(third[j * Says.SIDE * 4 + i], row[(j * Says.SIDE * Says.KINDS + 3 * Says.SIDE) * 4 + i]);
        }

        [Test]
        public void ThePagesNamesAreKnown()
        {
            for (int k = 0; k < Says.KINDS; k++) { Assert.IsTrue(Says.Of("rs_psd_b" + k, out int kind)); Assert.AreEqual(k, kind); } foreach (var other in new[] { "rs_psd_bench", "rs_psd_b", "rs_psd_bx", "own_x", null }) Assert.IsFalse(Says.Of(other, out _), other);
        }

        [Test]
        public void ACardGrowsOutOfItsTail()
        {
            Assert.AreEqual(1, Says.Grown(1), 1e-9); Assert.AreEqual(1, Says.Grown(3), 1e-9); Assert.Less(Says.Grown(0), .5); double most = 0; for (double k = 0; k <= 1; k += .02) most = Math.Max(most, Says.Grown(k)); Assert.Greater(most, 1.01, "a little too far"); Assert.Less(most, 1.12);
        }
    }
}
