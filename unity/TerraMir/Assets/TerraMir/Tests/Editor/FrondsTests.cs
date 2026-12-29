// Step U1016: the pictures of the jungle's low plants, the cards that carry them, and the shader that cuts them out (Core/Fronds, Core/Undergrowth, Shaders/LawnLeaves).
using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FrondsTests
    {
        const int W = Fronds.WIDE * Fronds.KINDS, H = Fronds.HIGH;
        static (double light, double rib, double rim, double there) At(byte[] px, int kind, double s, double t) { Fronds.At(kind, s, t, out double u, out double v); int o = (Math.Min(H - 1, (int)(v * H)) * W + (int)(u * W)) * 4; return (px[o] / 255.0, px[o + 1] / 255.0, px[o + 2] / 255.0, px[o + 3] / 255.0); }

        [Test]
        public void EachLeafHasItsOwnLook()
        {
            var px = Fronds.Picture(); Assert.AreEqual(W * H * 4, px.Length); Assert.AreEqual(Fronds.KINDS * Fronds.WIDE, W);
            double Full(int kind) { double all = 0; for (int j = 0; j < H; j++) for (int i = 0; i < Fronds.WIDE; i++) all += px[(j * W + kind * Fronds.WIDE + i) * 4 + 3] / 255.0; return all / (Fronds.WIDE * H); }
            Assert.That(Full(Fronds.FERN), Is.InRange(.25, .50), "leaflets with air between them"); Assert.That(Full(Fronds.MONSTERA), Is.InRange(.50, .80)); Assert.That(Full(Fronds.HEART), Is.InRange(.45, .75)); Assert.That(Full(Fronds.LONG), Is.InRange(.60, .88));
            foreach (int kind in new[] { Fronds.MONSTERA, Fronds.LONG }) for (int k = 3; k < 9; k++) Assert.Greater(At(px, kind, 0, k * .1).rib, .7, "a pale rib from end to end: " + kind + " at " + k);
            // the rim of the monstera is cut, the leaf beside its rib is whole but for the holes
            int gaps = 0, changes = 0; bool was = true; for (int k = 20; k < 90; k++) { bool on = At(px, Fronds.MONSTERA, .72, k * .01).there > .5; if (!on) gaps++; if (on != was) changes++; was = on; Assert.Greater(At(px, Fronds.MONSTERA, .09, k * .01).there, .5); } Assert.Greater(gaps, 10); Assert.GreaterOrEqual(changes, 7);
            Assert.Less(At(px, Fronds.HEART, .12, Fronds.STALK + .10).rim, .1, "its middle has the plant's colour"); Assert.Greater(At(px, Fronds.HEART, .80, Fronds.STALK).rim, .9, "its rim is green"); Assert.AreEqual(0, At(px, Fronds.HEART, 0, .03).there, "the notch behind the stalk");
            // step U1120: a bract is round, narrow at its foot and pale at its hem
            Assert.That(Full(Fronds.BRACT), Is.InRange(.60, .85)); Assert.AreEqual(0, At(px, Fronds.BRACT, .8, .03).there); Assert.AreEqual(1, At(px, Fronds.BRACT, .8, .6).there); Assert.AreEqual(0, At(px, Fronds.BRACT, .8, .97).there); Assert.Less(At(px, Fronds.BRACT, .3, .5).rib, .1); Assert.Greater(At(px, Fronds.BRACT, .90, .6).rib, .5); Assert.Greater(At(px, Fronds.BRACT, 0, .97).rib, .5);
            // nothing runs over the edge into the next picture
            for (int j = 0; j < H; j++) for (int k = 0; k < Fronds.KINDS; k++) { Assert.AreEqual(0, px[(j * W + k * Fronds.WIDE) * 4 + 3], "left of " + k); Assert.AreEqual(0, px[(j * W + (k + 1) * Fronds.WIDE - 1) * 4 + 3], "right of " + k); }
        }

        [Test]
        public void ThePlantsOfTheJungleWearThemAndNoOthers()
        {
            foreach (var (kind, tile, most) in new[] { (Undergrowth.FERN, Fronds.FERN, 200), (Undergrowth.MONSTERA, Fronds.MONSTERA, 300), (Undergrowth.CALADIUM, Fronds.HEART, 160), (Undergrowth.HELICONIA, Fronds.LONG, 360), (Undergrowth.TORCH, Fronds.LONG, 620) }) for (int which = 0; which < Undergrowth.MODELS; which++)
            {
                var m = Undergrowth.Model(kind, which); var on = Undergrowth.Cards(kind, which); string what = kind + "/" + which; Assert.Greater(on.At.Count, 40, what); Assert.AreEqual(on.At.Count, on.At.Distinct().Count(), what); Assert.Less(m.Tri.Count / 3, most, what + ": there are thousands of them");
                Assert.IsTrue(on.At.All(k => k >= 0 && k < m.Count)); Assert.IsTrue(on.U.All(u => u > (double)tile / Fronds.KINDS && u < (tile + 1.0) / Fronds.KINDS || kind == Undergrowth.TORCH && u > (double)Fronds.BRACT / Fronds.KINDS && u < 1), what + ": its own picture"); Assert.IsTrue(on.V.All(v => v >= 0 && v <= 1)); var cards = on.At.ToHashSet();
                for (int k = 0; k < m.Tri.Count; k += 3) Assert.IsTrue(cards.Contains(m.Tri[k]) == cards.Contains(m.Tri[k + 1]) && cards.Contains(m.Tri[k]) == cards.Contains(m.Tri[k + 2]), what + ": a face is a card or it is not");
            }
            foreach (int kind in new[] { Undergrowth.AGAVE, Undergrowth.PEAR, Undergrowth.HEATHER, Undergrowth.OATS }) Assert.AreEqual(0, Undergrowth.Cards(kind, 0).At.Count); Assert.IsNull(Undergrowth.Cards(Strewn.LONE, 0));
        }

        [Test]
        public void TheTorchGingerBloomsAndHasBuds()
        {
            for (int which = 0; which < Undergrowth.MODELS; which++)
            {
                var m = Undergrowth.Model(Undergrowth.TORCH, which); var on = Undergrowth.Cards(Undergrowth.TORCH, which); int bracts = on.U.Count(u => u > (double)Fronds.BRACT / Fronds.KINDS); Assert.That(bracts, Is.InRange(200, 460), "bracts of three flowers"); double top = 0;
                for (int k = 0; k < on.At.Count; k++) if (on.U[k] > (double)Fronds.BRACT / Fronds.KINDS) { Assert.Greater(m.Pos[on.At[k] * 3 + 1], .2, "over the leaves"); top = Math.Max(top, m.Pos[on.At[k] * 3 + 1]); } Assert.Less(top, .46, "hardly taller than a resident");
            }
        }

        [Test]
        public void BothLawnsStandAlike()
        {
            string Read(string name) => File.ReadAllText(Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders/" + name)); string plain = Read("Lawn.shader"), leaves = Read("LawnLeaves.shader");
            foreach (var s in new[] { plain, leaves }) StringAssert.Contains("#include \"Lawn.cginc\"", s); StringAssert.Contains("#define LEAVES", leaves); Assert.IsFalse(plain.Contains("clip("), "the grass everywhere else is not cut out, that would slow down a phone"); Assert.Less(leaves.IndexOf("#define LEAVES", StringComparison.Ordinal), leaves.IndexOf("Lawn.cginc\"", StringComparison.Ordinal));
        }
    }
}
