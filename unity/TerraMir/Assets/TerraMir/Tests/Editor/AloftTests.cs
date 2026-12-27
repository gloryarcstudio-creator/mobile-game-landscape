using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U999: birds in the air (Core/Herds, ALOFT) and the gloss of black feathers (Core/Gloss)
    public class AloftTests
    {
        static (List<double> pos, List<double> nor, List<double> col, List<int> tri) Made(string type) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Shape(type, p, n, c, t), type); return (p, n, c, t); }

        [TestCase("gr_body", .015)] [TestCase("gal_body", -.001)] [TestCase("sparrow", .015)] [TestCase("egr_body", .015)] [TestCase("trk_body", .010)] [TestCase("lapwing", .015)]      // (a jackdaw stands with its belly on its feet)
        public void InTheAirItHasNoFoldedWingsAndHoldsItsLegsUp(string type, double rise)
        {
            string up = type + Herds.ALOFT; Assert.IsTrue(Herds.Is(up)); Assert.AreEqual(type, Herds.Grounded(up)); var sits = Made(type); var flies = Made(up); Assert.Less(flies.tri.Count, sits.tri.Count, "two wings less");
            double Low((List<double> pos, List<double> nor, List<double> col, List<int> tri) m) { double y = 9; for (int k = 1; k < m.pos.Count; k += 3) y = Math.Min(y, m.pos[k]); return y; } Assert.Greater(Low(flies), Low(sits) + rise, "its feet hung down as if it stood");
            foreach (double v in flies.pos) Assert.IsFalse(double.IsNaN(v)); foreach (int k in flies.tri) Assert.That(k, Is.InRange(0, flies.pos.Count / 3 - 1)); Assert.AreEqual(sits.tri.Count, Made(type).tri.Count, "the standing one is as before");
        }

        [Test] public void OnlyBirdsWithFoldedWingsHaveASecondShape() { Assert.IsFalse(Herds.Is("bear_body^")); Assert.IsFalse(Herds.Is("^")); Assert.IsFalse(Herds.Flies("frg_male")); Assert.IsFalse(Herds.Airborne("gr_body")); }

        [Test] public void BlackFeathersShineOnTop()
        {
            var rook = Gloss.Of("gr_body"); Assert.IsNotNull(rook); Assert.AreSame(rook, Gloss.Of("gr_body^")); Assert.AreSame(rook, Gloss.Of("crow_wing")); Assert.IsNotNull(Gloss.Of("own_frg_show")); Assert.IsNull(Gloss.Of("grebe")); Assert.IsNull(Gloss.Of("bear_body")); Assert.IsNull(Gloss.Of("gull"));
            Assert.AreEqual(1, Gloss.Share(0, 0, 0, 1), 1e-9); Assert.AreEqual(0, Gloss.Share(.02, .02, .02, -1), "not from below"); Assert.AreEqual(0, Gloss.Share(.6, .55, .5, 1), "its pale bill stays as it is");
            Assert.Greater(Gloss.Share(.02, .02, .02, 1), Gloss.Share(.02, .02, .02, .2)); double most = 0; foreach (double v in rook) most = Math.Max(most, v); Assert.Less(most, .10, "it is still a black bird"); Assert.Greater(rook[2], rook[0], "bluish");
        }
    }
}
