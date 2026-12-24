using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U798: the moon that lies on the sea (Core/Moonlight).
    public class MoonlightTests
    {
        static byte[] Picture(double phase) { var px = new byte[Moonlight.SIDE * Moonlight.SIDE * 4]; Moonlight.Draw((x, y, o) => MoonPath.Pixel(phase, x, y, o), px); return px; }
        static int At(byte[] px, double u, double v, int k) => px[((int)(v * Moonlight.SIDE) * Moonlight.SIDE + (int)(u * Moonlight.SIDE)) * 4 + k];

        [Test] public void The_full_moon_is_a_bright_disc()
        {
            var px = Picture(.5); Assert.Greater(At(px, .5, .5, 3), 250); Assert.Greater(At(px, .5, .5, 0), 150); Assert.Greater(At(px, .5, .5, 0), At(px, .5, .5, 2), "warm"); Assert.AreEqual(0, At(px, .02, .02, 3)); Assert.AreEqual(0, At(px, .98, .98, 3));
        }

        [Test] public void Half_a_moon_has_a_faint_side() { var px = Picture(.25); int a = At(px, .15, .5, 3), b = At(px, .85, .5, 3); Assert.Greater(Math.Max(a, b), 200); Assert.Less(Math.Min(a, b), 60); }

        [Test] public void Its_seas_have_soft_edges()
        {
            var px = Picture(.5); int most = 0; for (int y = 40; y < 88; y++) for (int x = 40; x < 88; x++) { int q = (y * Moonlight.SIDE + x) * 4; most = Math.Max(most, Math.Abs(px[q] - px[q + 4])); } Assert.Less(most, 16); Assert.Greater(most, 1);
        }

        [Test] public void The_strip_reaches_the_viewer()
        {
            Moonlight.Strip(10, .55, 19, 1.02, out double across, out double along, out double beyond, out double toward, out double wide);
            Assert.Greater(along, across, "it lies flat"); Assert.Greater(beyond, along); Assert.Greater(wide, across); Assert.AreEqual(10 / Math.Tan(.55) - 10 / Math.Tan(1.02), toward, 1e-9); Moonlight.Strip(10, .55, 19, .56, out _, out along, out _, out toward, out _); Assert.GreaterOrEqual(toward, along);
        }
    }
}
