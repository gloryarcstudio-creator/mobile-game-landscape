// Step U1292: the painted pictures of the eight lands across the sea.
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LandpaintTests
    {
        const int W = 440, H = 100;
        static int Apart(byte[] a, byte[] b, int o) => Math.Abs(a[o] - b[o]) + Math.Abs(a[o + 1] - b[o + 1]) + Math.Abs(a[o + 2] - b[o + 2]);

        [Test]
        public void EveryLandHasItsOwnPicture()
        {
            Assert.AreEqual(Voyage.LANDS.Length - 1, Vista.LANDS); var all = new byte[Vista.LANDS + 1][];
            for (int k = 1; k <= Vista.LANDS; k++)
            {
                var p = all[k] = Vista.Shore(k, W, H, 5); Assert.AreEqual(W * H * 4, p.Length); int Alpha(int x, int y) => p[((H - 1 - y) * W + x) * 4 + 3]; Assert.AreEqual(0, Alpha(0, 0)); Assert.AreEqual(0, Alpha(W - 1, 0)); Assert.AreEqual(255, Alpha(0, H - 1)); Assert.AreEqual(255, Alpha(W / 2, 0));
                for (int j = 1; j < k; j++) { int other = 0; for (int o = 0; o < p.Length; o += 4) if (Apart(p, all[j], o) > 60) other++; Assert.Greater(other, W * H / 8, Voyage.LANDS[j].Name + " and " + Voyage.LANDS[k].Name); }
            }
        }

        // the same whoever paints it and whenever
        [Test]
        public void APictureIsPaintedTheSameAgain() { CollectionAssert.AreEqual(Vista.Shore(7, 300, 70, 4), Vista.Shore(7, 300, 70, 4)); }

        // a figure is whole: it stands on the ground line and nothing of it is cut off at the sides or above
        [Test]
        public void EveryCreatureIsWhole()
        {
            const int N = 120;
            for (int k = 0; k < Vista.CREATURES; k++)
            {
                var p = Vista.Creature(k, N); int seen = 0, rim = 0; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { if (p[(y * N + x) * 4 + 3] < 128) continue; seen++; if (x < 1 || x > N - 2 || y > N - 2) rim++; }
                Assert.That(seen, Is.InRange(220, N * N * 45 / 100), "creature " + k); Assert.Less(rim, 1, "creature " + k + " reaches over the edge");
            }
        }
    }
}
