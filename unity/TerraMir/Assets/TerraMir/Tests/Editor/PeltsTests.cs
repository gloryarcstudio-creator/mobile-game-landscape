using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U996: the grain of the animals' coats (Core/Pelts)
    public class PeltsTests
    {
        [TestCase("rs_elk_body", Pelts.SHORT, false)]
        [TestCase("rs_elk_head", Pelts.SHORT, false)]
        [TestCase("own_crt_horse", Pelts.SHORT, false)]
        [TestCase("zbr_body", Pelts.SHORT, true)]
        [TestCase("lns_head", Pelts.SHORT, true)]
        [TestCase("lynx_leg", Pelts.SHORT, false)]
        [TestCase("bear", Pelts.SHAGGY, false)]
        [TestCase("rs_bis_head", Pelts.SHAGGY, false)]
        [TestCase("ele_trunk", Pelts.SKIN, true)]
        [TestCase("rhn_body", Pelts.SKIN, true)]
        [TestCase("fox", Pelts.FINE, false)]
        [TestCase("rabbit2", Pelts.FINE, false)]
        [TestCase("raccoon_tail", Pelts.FINE, false)]
        [TestCase("srk_body", Pelts.FINE, true)]
        public void EachWearsItsCoat(string type, int kind, bool along) { Assert.IsTrue(Herds.Is(type), type); Assert.AreEqual(kind, Pelts.Of(type, out bool x), type); Assert.AreEqual(along, x, type); }

        // horns, loads, people, birds and things have none
        [TestCase("deer_antlers")]
        [TestCase("ele_tusk")]
        [TestCase("kdu_horn")]
        [TestCase("okp_tongue")]
        [TestCase("own_cml_rug")]
        [TestCase("own_cml_man")]
        [TestCase("own_dsg_sled")]
        [TestCase("own_mrm_hole")]
        [TestCase("own_crt_wheel")]
        [TestCase("own_stb_nothing_man")]
        [TestCase("rhn_bird")]
        [TestCase("dmn_eagle")]
        [TestCase("capybara_bird")]
        [TestCase("catfish")]
        [TestCase("hen")]
        [TestCase("goose")]
        [TestCase("beaver_lodge")]
        [TestCase("beaver_branch")]
        [TestCase("hedgehog_apple")]
        [TestCase("leo_tree")]
        [TestCase("srv_grass")]
        [TestCase("rs_osl_carrot")]
        public void WhatIsNoHideHasNone(string type) { Assert.AreEqual(Pelts.NONE, Pelts.Of(type, out _), type); Assert.AreEqual(1, Pelts.Alpha(type), type); }

        // the shader reads the coat and the way from the fourth number of a colour, which has 255 steps
        [Test]
        public void TheShaderReadsItBack()
        {
            foreach (string type in new[] { "rs_elk_body", "zbr_body", "bear", "bbn_body", "ele_body", "fox", "srk_body", "hen" })
            {
                int kind = Pelts.Of(type, out bool along); double a = Math.Round(Pelts.Alpha(type) * 255) / 255; int worn = (int)Math.Floor((1 - a) * 10 + .5); Assert.AreEqual(kind == 0, worn == 0, type); if (kind == 0) continue; Assert.AreEqual(kind, (int)Math.Floor((worn + 1) * .5), type); Assert.AreEqual(along, worn % 2 == 0, type);
            }
        }

        // the light of the picture is one half, it is no plain grey, and it closes on itself
        [Test]
        public void ThePictureOfTheGrain()
        {
            var px = Pelts.Grain(); const int S = Pelts.SIDE; Assert.AreEqual(S * S * 4, px.Length); for (int ch = 0; ch < 3; ch++)
            {
                double mean = 0, dev = 0; for (int k = 0; k < S * S; k++) mean += px[k * 4 + ch]; mean /= S * S; for (int k = 0; k < S * S; k++) dev += Math.Pow(px[k * 4 + ch] - mean, 2); dev = Math.Sqrt(dev / (S * S)); Assert.AreEqual(127.5, mean, 5, "picture " + ch); Assert.That(dev, Is.InRange(25, 60), "picture " + ch);
                int At(int x, int y) => px[(y % S * S + x % S) * 4 + ch]; double Column(int x) => Enumerable.Range(0, S).Sum(y => Math.Abs(At(x, y) - At(x + 1, y))); double Row(int y) => Enumerable.Range(0, S).Sum(x => Math.Abs(At(x, y) - At(x, y + 1)));      // no worse than the worst line inside
                Assert.LessOrEqual(Column(S - 1), Enumerable.Range(0, S - 1).Max(Column), "across the seam of picture " + ch); Assert.LessOrEqual(Row(S - 1), Enumerable.Range(0, S - 1).Max(Row), "from top to bottom of picture " + ch);
            }
            // hair runs along x: from one point to the next it changes less that way
            for (int ch = 0; ch < 2; ch++) { double on = 0, across = 0; for (int y = 0; y < S - 1; y++) for (int x = 0; x < S - 1; x++) { on += Math.Abs(px[(y * S + x) * 4 + ch] - px[(y * S + x + 1) * 4 + ch]); across += Math.Abs(px[(y * S + x) * 4 + ch] - px[((y + 1) * S + x) * 4 + ch]); } Assert.Less(on * 1.8, across, "picture " + ch); }
            Assert.IsTrue(px.SequenceEqual(Pelts.Grain()), "the same every time");
        }
    }
}
