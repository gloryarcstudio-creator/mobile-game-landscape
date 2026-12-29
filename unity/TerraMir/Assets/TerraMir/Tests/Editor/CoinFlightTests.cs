using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CoinFlightTests
    {
        // nothing is lost and nothing is added on the way
        [Test] public void TheSharesMakeTheSum()
        {
            Assert.AreEqual(0, CoinFlight.Count(0)); Assert.AreEqual(1, CoinFlight.Count(1)); Assert.AreEqual(CoinFlight.MOST, CoinFlight.Count(5000));
            foreach (int sum in new[] { 1, 2, 5, 24, 42, 97, 312, 65000 })
            {
                int all = 0, n = CoinFlight.Count(sum); for (int k = 0; k < n; k++) { int one = CoinFlight.Share(sum, k); Assert.Greater(one, 0, sum + "/" + k); all += one; } Assert.AreEqual(sum, all); Assert.AreEqual(0, CoinFlight.Share(sum, n));
            }
        }

        // from the finger to the purse without a leap, never far off the way
        [Test] public void EachCoinFliesHome()
        {
            for (int k = 0; k < CoinFlight.MOST; k++)
            {
                double from = k * CoinFlight.EACH, lx = 900, ly = 500; Assert.IsFalse(CoinFlight.At(from - .01, k, 900, 500, 60, 40, 1, out _, out _, out _, out _)); Assert.IsFalse(CoinFlight.There(from, k));
                for (double t = from; t < from + CoinFlight.FLY; t += .004)
                {
                    Assert.IsTrue(CoinFlight.At(t, k, 900, 500, 60, 40, 1, out double x, out double y, out double big, out double wide)); Assert.Less(Math.Sqrt((x - lx) * (x - lx) + (y - ly) * (y - ly)), 26, k + " at " + t); lx = x; ly = y;
                    Assert.That(big, Is.InRange(.5, 1.3)); Assert.That(wide, Is.InRange(.2, 1.0001));
                }
                Assert.Less(Math.Sqrt((lx - 60) * (lx - 60) + (ly - 40) * (ly - 40)), 30); Assert.IsTrue(CoinFlight.There(from + CoinFlight.FLY + 1e-9, k));
            }
            Assert.IsTrue(CoinFlight.There(CoinFlight.Whole(5000) + 1e-9, CoinFlight.MOST - 1));
        }
    }
}
