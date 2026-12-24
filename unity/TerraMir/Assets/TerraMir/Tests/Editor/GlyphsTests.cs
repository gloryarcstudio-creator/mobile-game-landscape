using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U730: the little pictures of the buttons, and the mist that leaves what is near in its own colours
    public sealed class GlyphsTests
    {
        [Test]
        public void EveryNameIsAPictureOfItsOwn()
        {
            var seen = new System.Collections.Generic.HashSet<string>();
            foreach (var name in Glyphs.Names)
            {
                var px = Glyphs.Draw(name, 48, Glyphs.Ink); Assert.IsNotNull(px, name); Assert.AreEqual(48 * 48 * 4, px.Length, name);
                double full = 0; for (int k = 3; k < px.Length; k += 4) full += px[k] / 255.0; full /= 48 * 48;
                Assert.Greater(full, .08, name + ": nothing to see"); Assert.Less(full, .9, name + ": a full square");
                Assert.IsTrue(seen.Add(System.Convert.ToBase64String(px)), name + " looks like another one");
            }
            Assert.AreEqual(Glyphs.Names.Count(), Glyphs.Names.Distinct().Count());
        }

        [Test]
        public void NothingIsCutOffAtTheEdge()
        {
            foreach (var name in Glyphs.Names)
            {
                const int n = 60; var px = Glyphs.Draw(name, n, Glyphs.Ink); int cut = 0;
                for (int k = 0; k < n; k++) foreach (int at in new[] { k, (n - 1) * n + k, k * n, k * n + n - 1 }) if (px[at * 4 + 3] > 200) cut++;
                Assert.LessOrEqual(cut, n / 4, name);
            }
        }

        [Test]
        public void TheMenuTakesTheColourOfTheWords()
        {
            byte Top(byte[] px, int c) { byte most = 0; for (int k = 0; k < px.Length; k += 4) if (px[k + 3] == 255 && px[k + c] > most) most = px[k + c]; return most; }
            var dark = Glyphs.Draw("menu", 40, Glyphs.Ink); var light = Glyphs.Draw("menu", 40, Glyphs.Bright);
            Assert.AreEqual(Glyphs.Ink >> 16, Top(dark, 0)); Assert.AreEqual(Glyphs.Ink & 255, Top(dark, 2)); Assert.AreEqual(255, Top(light, 0)); Assert.AreEqual(255, Top(light, 2));
        }

        // step U793: the banners of the lands on the map of the archipelago: one for each, told apart by their cloth alone, with a sign in the middle
        [Test]
        public void EveryLandHasABannerOfItsOwn()
        {
            const int n = 48; var cloths = new System.Collections.Generic.List<int[]>();
            for (int k = 0; k < Voyage.LANDS.Length; k++)
            {
                var px = Glyphs.Draw("land" + k, n, Glyphs.Ink); Assert.IsNotNull(px, "land" + k); int[] At(double x, double y) { int at = ((n - 1 - (int)(y * 2)) * n + (int)(x * 2)) * 4; return new int[] { px[at], px[at + 1], px[at + 2], px[at + 3] }; }
                var cloth = At(7.4, 17.6); Assert.AreEqual(255, cloth[3], "land" + k); foreach (var c in cloths) Assert.Greater(System.Math.Abs(c[0] - cloth[0]) + System.Math.Abs(c[1] - cloth[1]) + System.Math.Abs(c[2] - cloth[2]), 40, "land" + k); cloths.Add(cloth);
                int sign = 0; for (double x = 7; x < 17; x += .5) for (double y = 5.5; y < 16; y += .5) { var c = At(x, y); if (System.Math.Abs(c[0] - cloth[0]) + System.Math.Abs(c[1] - cloth[1]) + System.Math.Abs(c[2] - cloth[2]) > 60) sign++; } Assert.Greater(sign, 50, "land" + k + ": no sign");
                Assert.AreEqual(0, At(1, 12)[3]); Assert.AreEqual(0, At(12, 22)[3], "land" + k + ": cut in below");
            }
        }

        [Test]
        public void AnUnknownNameIsNoPicture() { Assert.IsNull(Glyphs.Draw("no such thing", 32, 0)); }

        [Test]
        public void TheMistBeginsBehindWhatOneLooksAt()
        {
            foreach (double d in new[] { 12.0, 35, 80 })
            {
                Assert.Greater(Weather.MistNear(d, "fog", 1), Weather.FogNear(d, "fog", 1)); Assert.Less(Weather.MistNear(d, "fog", 1), d); Assert.Greater(Weather.MistFar(d, "fog", 1), Weather.FogFar(d, "fog", 1));
                Assert.AreEqual(Weather.FogNear(d, "fog", 0), Weather.MistNear(d, "fog", 0), 1e-9); Assert.AreEqual(Weather.FogFar(d, "fog", 0), Weather.MistFar(d, "fog", 0), 1e-9);
                foreach (string cur in new[] { "clear", "rain", "storm" }) { Assert.AreEqual(Weather.FogNear(d, cur, .7), Weather.MistNear(d, cur, .7), 1e-9, cur); Assert.AreEqual(Weather.FogFar(d, cur, .7), Weather.MistFar(d, cur, .7), 1e-9, cur); }
            }
        }
    }
}
