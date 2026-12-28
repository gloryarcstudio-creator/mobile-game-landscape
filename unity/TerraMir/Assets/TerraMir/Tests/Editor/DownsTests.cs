// The dandelions' down as pictures (step U1013): a clock is a round ball that lets the meadow through, a parachute has its hairs above and its seed below, and both are as large as the page's.
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class DownsTests
    {
        static readonly byte[] px = Downs.Picture(); const int S = Downs.SIDE;
        static double There(int half, double x, double y) { int i = (int)((x + 1) / 2 * S), j = (int)((y + 1) / 2 * S); return px[(j * S * 2 + half * S + i) * 4 + 3] / 255.0; }
        // how much there is on a ring, or on a row
        static double Ring(double r) { double a = 0; for (int k = 0; k < 360; k++) a += There(0, r * System.Math.Cos(k * .0174533), r * System.Math.Sin(k * .0174533)); return a / 360; }
        static double Row(double y, double wide) { double a = 0; for (int k = 0; k < 200; k++) a += There(1, wide * (k / 100.0 - .995), y); return a / 200; }

        [Test]
        public void NothingRunsOverTheEdgeOfEitherHalf()
        {
            Assert.AreEqual(S * S * 8, px.Length); for (int k = 0; k < S; k++) for (int h = 0; h < 2; h++) foreach (int at in new[] { k * S * 2 + h * S, k * S * 2 + h * S + S - 1, h * S + k, (S - 1) * S * 2 + h * S + k }) Assert.AreEqual(0, px[at * 4 + 3], h + " " + k);
        }

        [Test]
        public void AClockIsARoundBallOneSeesThrough()
        {
            foreach (double r in new[] { .35, .5, .65, .8 }) { double a = Ring(r); Assert.That(a, Is.InRange(.22, .97), "at " + r); double lo = 1, hi = 0; for (int q = 0; q < 8; q++) { double part = 0; for (int k = 0; k < 45; k++) { double w = (q * 45 + k) * .0174533; part += There(0, r * System.Math.Cos(w), r * System.Math.Sin(w)) / 45; } lo = System.Math.Min(lo, part); hi = System.Math.Max(hi, part); } Assert.Less(hi - lo, .30, "as much on every side at " + r); }
            Assert.Less(Ring(.97), .02); int holes = 0, all = 0; for (int j = 0; j < S; j++) for (int i = 0; i < S; i++) { double x = (i + .5) / S * 2 - 1, y = (j + .5) / S * 2 - 1, r = System.Math.Sqrt(x * x + y * y); if (r < .3 || r > .75) continue; all++; if (There(0, x, y) < .6) holes++; } Assert.Greater(holes, all * .1, "the meadow is seen through it");
            int heart = (S / 2 * S * 2 + S / 2) * 4; Assert.Less(px[heart], 220, "its heart is darker"); Assert.AreEqual(.0, System.Math.Abs(Downs.CLOCK * Downs.ROUND / Blooms.R - 1), .15, "as wide as the page's");
        }

        [Test]
        public void AParachuteHasItsHairsAboveAndItsSeedBelow()
        {
            Assert.Greater(There(1, 0, -.4), .8, "the beam"); Assert.Less(Row(-.4, .9), .06, "nothing beside it"); Assert.Greater(There(1, 0, -.85), .8, "the seed"); Assert.Greater(Row(.45, .9), .10, "the hairs"); double wide = 0; for (int k = 0; k < 100; k++) for (double y = .2; y < .9; y += .02) if (There(1, k / 100.0, y) > .2) wide = System.Math.Max(wide, k / 100.0); Assert.That(wide, Is.InRange(.75, .95));
        }

        [Test]
        public void OnlyTheClockAndTheParachuteAreDown()
        {
            Assert.IsTrue(Downs.Is("rs_dn_clock")); Assert.IsTrue(Downs.Is("rs_dn_seed")); foreach (string n in new[] { "rs_dn_stem", "rs_dn_yellow", "rs_hay_row", "" }) Assert.IsFalse(Downs.Is(n));
        }
    }
}
