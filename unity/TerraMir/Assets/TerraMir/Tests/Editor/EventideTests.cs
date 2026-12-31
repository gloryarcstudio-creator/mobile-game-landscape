// Step U1208: an evening at home (Core/Eventide): who sits at the table reads aloud or knits, the book is where the hands are, a page goes over from the right to the left, the scarf grows, the ball stays on the
// rug; by day, in a hut and in the school nothing of it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class EventideTests
    {
        static HouseLife Home(string model, int seed, int grown, int kids, bool night, out List<object> here)
        {
            var life = new HouseLife(Rooms.Sample(model), seed) { Night = night }; here = new List<object>(); for (int k = 0; k < grown; k++) { var f = new Folk.Person(); here.Add(f); life.Enter(f, null, k, true); } for (int k = 0; k < kids; k++) { var h = new Kids.Kid { K = k }; here.Add(h); life.Enter(null, h, k, true); } return life;
        }

        [Test]
        public void TheyReadAloudAndKnit()
        {
            int cats = 0, played = 0; for (int seed = 1; seed <= 6; seed++) foreach (string model in new[] { "bld_house_v0", "bld_house_forest_v0" })
            {
                var life = Home(model, seed, 2, 1, true, out var here); var p = life.P; var did = new HashSet<string>(); string at = model + " " + seed; double scarf = life.Scarf, far = 0, roll = 0; int leaves = 0, both = 0; double leaf = 0, a0 = Math.PI;
                for (int n = 0; n < 30 * 300; n++)
                {
                    double u = life.BallU, w = life.BallW; life.Update(1 / 30.0, here.Contains); foreach (var o in life.List) if (o.Settled) did.Add(o.Does); if (n > 0) far = Math.Max(far, TerraMath.JsHypot(life.BallU - u, life.BallW - w)); Assert.That(life.Scarf, Is.InRange(HouseLife.SHORTEST, HouseLife.LONGEST + .001)); roll = Math.Max(roll, Math.Abs(life.BallU));
                    Assert.That(Math.Abs(life.BallU), Is.LessThan(p.A - .03), at); Assert.That(Math.Abs(life.BallW), Is.LessThan(p.B - .03), at); if (life.List.Exists(life.Reads) && life.List.Exists(life.Knits)) both++;
                    foreach (var o in life.List)
                    {
                        bool holds = life.Grasp(o, n / 30.0, out var right, out var left); Assert.AreEqual(life.Reads(o) || life.Knits(o), holds, at + ": " + o.Does); if (!holds) continue; Assert.AreEqual(Figure.Hands.Hold, o.Hands); Assert.Less(right.X, left.X + .11, at);
                        foreach (var (h, side) in new[] { (right, -1), (left, 1) }) Assert.LessOrEqual(Math.Sqrt(Math.Pow(h.X - Grips.ARM_X * side, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z), Grips.REACH, at + ": within reach");
                    }
                    if (life.Leaf < leaf - 1e-9) Assert.IsTrue(leaf > .9 || !life.List.Exists(life.Reads), "a page does not go back"); double a = HouseLife.Over(life.Leaf); Assert.That(a, Is.InRange(-1e-9, Math.PI + 1e-9)); if (life.Leaf > leaf) Assert.LessOrEqual(a, a0); a0 = a; leaf = life.Leaf; leaves = life.Leaves1; if (life.Cat != null && life.Cat.Does == "играет с клубком") played++;
                }
                Assert.Contains("вяжет шарф", did.ToList(), at); Assert.IsTrue(did.Contains("читает вслух") || did.Contains("читает книгу"), at); Assert.IsFalse(did.Contains("пьёт чай") || did.Contains("беседует за чаем"), at); Assert.Greater(both, 30 * 20, at + ": they sit together of an evening"); Assert.Greater(leaves, 3, at); Assert.AreNotEqual(scarf, life.Scarf); Assert.Less(far, .012, at + ": the ball does not leap"); if (life.Cat != null && life.Cat.Rug) cats++;
            }
            Assert.Greater(cats, 0); Assert.Greater(played, 100, "a cat on the rug bats the ball");
        }

        [Test]
        public void ByDayAndElsewhereNothingOfIt()
        {
            foreach (var (model, night) in new[] { ("bld_house_v0", false), ("bld_palm_small", true), (Rooms.SCHOOL, true) })
            {
                var life = Home(model, 3, 2, 1, night, out var here); for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); Assert.IsFalse(life.List.Exists(o => life.Reads(o) || life.Knits(o)), model); Assert.IsNull(life.Handy); Assert.AreEqual(0, life.Leaves1); }
            }
        }

        [Test]
        public void TheRoomIsHeard()
        {
            var life = Home("bld_house_v0", 2, 2, 0, true, out var here); var sound = new Homely(3); for (int n = 0; n < 30 * 120; n++) { life.Update(1 / 30.0, here.Contains); sound.Update(1 / 30.0, life); } Assert.Greater(sound.Stitches, 60); Assert.Greater(sound.Turned1, 1); int turned = sound.Turned1; Assert.LessOrEqual(turned, life.Leaves1);
        }

        [Test]
        public void TheBookIsOpenTowardTheReader()
        {
            var up = HouseLife.Onbook(0, 1, 0); var o = HouseLife.BOOKAT; Assert.Greater(up[1] - o[1], .6, "its pages look up"); Assert.Less(up[2] - o[2], -.5, "and back to the reader"); Assert.Greater(HouseLife.Onbook(0, 0, 1)[1], o[1], "the head of the page is higher than its foot");
            var pos = new List<double>(); var tri = new List<int>(); Herds.Shape("own_home_book", pos, new List<double>(), new List<double>(), tri); Assert.Less(tri.Count / 3, 1200); for (int i = 0; i < 3; i++) { double lo = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + i]), hi = Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + i]); Assert.Less(hi - lo, new[] { .125, .032, .098 }[i]); }
        }
    }
}
