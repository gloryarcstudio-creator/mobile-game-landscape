// Step U966: the paper of a sheet and the twigs round two corners of its frame.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FlourishTests
    {
        // it lies over the sheet: thin enough that every word on it can be read, and no seam where it begins anew
        [Test]
        public void ThePaperIsFaintAndHasNoSeam()
        {
            const int n = 256; var p = Flourish.Paper(n); Assert.AreEqual(n * n * 4, p.Length); int Tone(int x, int y) { int o = (y * n + x) * 4; return p[o] == 0xff ? p[o + 3] : -p[o + 3]; }
            var all = Enumerable.Range(0, n * n).Select(k => (int)p[k * 4 + 3]).ToList(); Assert.LessOrEqual(all.Max(), 46); Assert.Less(all.Average(), 14); Assert.Greater(all.Average(), 2);
            double Step(int x, int to) => Enumerable.Range(0, n).Average(y => (double)Math.Abs(Tone(x, y) - Tone(to, y))); double Rise(int y, int to) => Enumerable.Range(0, n).Average(x => (double)Math.Abs(Tone(x, y) - Tone(x, to)));
            double inside = Enumerable.Range(20, 60).Average(x => Step(x, x + 1)), up = Enumerable.Range(20, 60).Average(y => Rise(y, y + 1)); Assert.Less(Step(n - 1, 0), inside * 1.6); Assert.Less(Rise(n - 1, 0), up * 1.8);
        }

        [Test]
        public void ATwigGrowsRoundItsCornerAndLeavesTheSheetFree([Values(.8f, 1f, 2.4f)] float u)
        {
            var p = Flourish.Twig(u, false, false, out int n); Assert.AreEqual(n * n * 4, p.Length); Assert.AreEqual((int)Math.Ceiling(Flourish.SIZE * u), n);
            int Alpha(float x, float y) { int px = (int)((x + Flourish.OUT) * u), py = (int)((y + Flourish.OUT) * u); return p[((n - 1 - py) * n + px) * 4 + 3]; }      // points from the corner of the sheet, right and down
            Assert.AreEqual(255, Alpha(-2.6f, -2.6f), "the daisy sits on the corner"); Assert.AreEqual(0, Alpha(9, 9), "nothing on the sheet"); Assert.AreEqual(0, Alpha(20, 14));
            for (int k = 0; k < n; k++) { Assert.AreEqual(0, p[k * 4 + 3]); Assert.AreEqual(0, p[((n - 1) * n + k) * 4 + 3]); Assert.AreEqual(0, p[(k * n + n - 1) * 4 + 3]); Assert.AreEqual(0, p[k * n * 4 + 3]); }      // whole within its picture
            var other = Flourish.Twig(u, true, true, out int m); Assert.AreEqual(n, m); for (int k = 0; k < n * n; k++) for (int i = 0; i < 4; i++) if (p[k * 4 + i] != other[(n * n - 1 - k) * 4 + i]) Assert.Fail("the lower right one is the same twig turned round");
        }
    }
}
