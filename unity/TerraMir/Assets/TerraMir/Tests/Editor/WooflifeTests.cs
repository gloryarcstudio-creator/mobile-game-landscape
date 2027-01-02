// Step U1276: one plays with a dog of the village (Core/Woofing, Core/Wooflife, Core/Woofpose, Core/Woofware, Core/Wooffur).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WooflifeTests
    {
        static void Until(Woofing p, Func<bool> done) { for (int k = 0; k < 400 && !done(); k++) p.Update(.05); Assert.IsTrue(done()); }

        [Test]
        public void ItIsWrongAtMostTwiceInARowAndLearnsByPraise()
        {
            for (int seed = 0; seed < 40; seed++)
            {
                var mine = new Woofbook.Pal(); mine.Know[Woofing.PAW] = 1; var p = new Woofing(seed % 6, mine, seed); int wrong = 0, praised = 0; p.Praised = () => praised++; for (int n = 0; n < 12; n++)
                {
                    int trick = Woofing.SPIN, had = mine.Know[trick]; Assert.IsTrue(p.Ask(trick)); Assert.IsFalse(p.Ask(Woofing.LIE), "it is busy"); bool right = p.Right; wrong = right ? 0 : wrong + 1; Assert.LessOrEqual(wrong, 2); if (!right) Assert.That(p.Does, Is.EqualTo(Woofing.PUZZLED).Or.EqualTo(Woofing.PAW), "it shows only what it knows"); Assert.IsNotEmpty(p.Tells("Бим", true)); p.Stroke(.5); Assert.AreEqual(had, mine.Know[trick], "not before it has done it");
                    Until(p, () => p.St == "wait"); Assert.AreEqual(right, p.Hope > 0); for (int k = 0; k < 10; k++) p.Stroke(.1); Assert.AreEqual(Math.Min(Woofbook.STARS, had + (right ? 1 : 0)), mine.Know[trick]); Assert.AreEqual(0, p.Hope);
                }
                Assert.AreEqual(Woofbook.STARS, mine.Know[Woofing.SPIN]); Assert.AreEqual(1, mine.Learnt); Assert.GreaterOrEqual(praised, Woofbook.STARS); Assert.IsTrue(p.Ask(Woofing.SPIN)); Assert.IsTrue(p.Right, "what it knows well it does at once");
            }
            // praise that comes too late is only a stroke
            { var mine = new Woofbook.Pal(); var p = new Woofing(0, mine) { Misses = 2 }; p.Ask(Woofing.BEG); Assert.IsTrue(p.Right); Until(p, () => p.Hope > 0); Until(p, () => p.Hope <= 0); p.Stroke(2); Assert.AreEqual(0, mine.Know[Woofing.BEG]); Assert.Greater(p.Joy, .5); Assert.IsFalse(p.Ask(6)); Assert.IsFalse(p.Ask(-1)); }
        }

        [Test]
        public void WhatTheyHaveLearntIsKept()
        {
            var b = new Woofbook(); Assert.AreEqual(0, b.Friends); b.Of[2].Know[Woofing.ROLL] = 3; b.Of[2].Throws = 12; b.Of[2].Catches = 5; b.Of[4].Throws = 1; var c = Woofbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); Assert.AreEqual(1, c.Tricks); Assert.AreEqual(2, c.Friends); Assert.AreEqual(13, c.Throws); Assert.IsFalse(b.Saved.Contains("|"), "the stand splits there");
            foreach (string bad in new[] { null, "", "x", "1.2", "999999.-3.2/abc", "123.1.1" }) { var q = Woofbook.Read(bad); Assert.AreEqual(Woofing.DOGS, q.Of.Length); Assert.AreEqual(0, q.Throws); } Assert.AreEqual(3, Woofbook.Read("900000.2.7").Of[0].Know[0]); Assert.AreEqual(2, Woofbook.Read("900000.2.7").Of[0].Catches);
            Assert.AreEqual(Woofing.TRICKS, Woofing.NAMES.Length); Assert.AreEqual(Woofing.DOGS, Woofing.ABOUT.Length); foreach (string s in Woofing.ABOUT) Assert.That(s.Length, Is.InRange(20, 90));
        }

        [Test]
        public void HoweverItHoldsItselfTheSkinIsWholeAndStandsOnTheGround()
        {
            var ways = new Dictionary<string, Woofpose> { ["stand"] = Woofpose.Stand(), ["sit"] = Woofpose.Sit(), ["lie"] = Woofpose.Lie(), ["bow"] = Woofpose.Bow(), ["paw"] = Woofpose.Give(0), ["beg"] = Woofpose.Beg(), ["nose"] = Woofpose.Nose() }; for (int k = 0; k < 6; k++) { ways["trot" + k] = Woofpose.Trot(k / 6.0); ways["gallop" + k] = Woofpose.Gallop(k / 6.0); }
            var s = Herds.Woofhide(0, .012); int n = s.Much.Length / 4; Assert.Greater(n, 800); for (int k = 0; k < n; k++) { double all = 0; for (int q = 0; q < 4; q++) { Assert.That(s.Bone[k * 4 + q], Is.InRange(0, Herds.WOOFBONES - 1)); all += s.Much[k * 4 + q]; } Assert.That(all, Is.EqualTo(1).Within(1e-6)); }
            double Side(double[] at, int a, int b) => Math.Sqrt(Enumerable.Range(0, 3).Sum(q => Math.Pow(at[a * 3 + q] - at[b * 3 + q], 2))); var rest = s.Rest.Pos.ToArray(); double[] pos = new double[n * 3], nor = new double[n * 3], way = new double[n * 3]; var b1 = new Woofbones(); foreach (var w in ways)
            {
                b1.Set(w.Value, .3, .1); Herds.Woofbend(s, b1.At, pos, nor, way); double low = 9, top = -9; for (int k = 0; k < n; k++) { double y = pos[k * 3 + 1]; low = Math.Min(low, y); top = Math.Max(top, y); for (int q = 0; q < 3; q++) Assert.That(pos[k * 3 + q], Is.InRange(-.42, .46), w.Key); } bool runs = w.Key.StartsWith("gallop"); Assert.That(low, Is.InRange(-.016, runs ? .09 : .012), w.Key); Assert.That(top, Is.InRange(.10, .42), w.Key);
                int torn = 0; for (int t = 0; t < s.Rest.Tri.Count; t += 3) for (int e = 0; e < 3; e++) { int a = s.Rest.Tri[t + e], c = s.Rest.Tri[t + (e + 1) % 3]; if (Side(pos, a, c) > Math.Max(.030, Side(rest, a, c) * 3.2)) torn++; } Assert.Less(torn, s.Rest.Tri.Count / 100, w.Key + ": the skin is not torn");
                foreach (var m in new[] { b1.Head, b1.Jaw, b1.Ear[0], b1.Ear[1] }.Concat(b1.At)) foreach (double v in m) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), w.Key); Assert.Greater(b1.Head[13], .05, w.Key);
            }
        }

        [Test]
        public void EyesAndNoseAreFreeOfHair()
        {
            for (int piece = 0; piece < Herds.WOOFPIECES; piece++) { var c = Herds.Woofpiece(piece, 3); int n = c.Pos.Count / 3; Assert.AreEqual(n * 4, c.Comb.Length); double longest = 0; for (int k = 0; k < n; k++) { double x = c.Comb[k * 4], y = c.Comb[k * 4 + 1], z = c.Comb[k * 4 + 2], w = Math.Sqrt(x * x + y * y + z * z); Assert.IsTrue(w < 1e-9 || Math.Abs(w - 1) < 1e-6); Assert.Less(Math.Abs(x * c.Nor[k * 3] + y * c.Nor[k * 3 + 1] + z * c.Nor[k * 3 + 2]), .02); Assert.That(c.Comb[k * 4 + 3], Is.InRange(0, .03)); longest = Math.Max(longest, c.Comb[k * 4 + 3]); } Assert.Greater(longest, .001, "piece " + piece); }
            var head = Herds.Woofpiece(Herds.WOOFHEAD, 0); var e = Herds.WOOFEYE; int near = 0; for (int k = 0; k < head.Pos.Count / 3; k++) { double x = Math.Abs(head.Pos[k * 3]) - e[0], y = head.Pos[k * 3 + 1] - e[1], z = head.Pos[k * 3 + 2] - e[2]; if (Math.Sqrt(x * x + y * y + z * z) > Herds.WOOFBALL + .002) continue; near++; Assert.Less(head.Comb[k * 4 + 3], .003); } Assert.Greater(near, 4);
        }

        [Test]
        public void ItComesCatchesTheStickBringsItBackAndDoesEveryTrick()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; var s = new Wooflife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1276); Assert.IsTrue(rig.sites.SuggestSpot("house", out int i, out int j)); int house = rig.land.Idx(i, j); s.Home1 = k => k is 1 or 4 ? house : -1; double t = 0; void Goes(int n) { for (int k = 0; k < n; k++) { t += .05; rig.folk.Update(.05, t); s.Update(.05, t); } } void Till(Func<bool> done, int most, string what) { for (int k = 0; k < most && !done(); k++) Goes(1); Assert.IsTrue(done(), what); }
            Assert.IsFalse(s.On); Assert.AreEqual(2, s.Lodgers); Assert.IsFalse(s.Start(0), "it does not live here"); Assert.IsTrue(s.Start(-1)); Assert.AreEqual(1, s.Dog); Assert.IsTrue(s.Takes(s.C)); Assert.IsNotNull(rig.land.Kept); Assert.GreaterOrEqual(s.Room, Wooflife.LEAST); Assert.AreEqual("come", s.Doing); Assert.IsFalse(s.Throw(0, 2)); int brought = 0, kept = 0; s.Brought = _ => brought++; s.Kept = () => kept++; Till(() => s.Ready, 120, "it comes");
            // the finger meets the stick and the dog
            s.Look(out double lx, out double ly, out double lz, out double turn); double[] eye = { lx + 1.1 * Math.Sin(turn), ly + .35, lz + 1.1 * Math.Cos(turn) }; int Points(double x, double y, double z, bool first) { double dx = x - eye[0], dy = y - eye[1], dz = z - eye[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); return s.Touch(eye[0], eye[1], eye[2], dx / l, dy / l, dz / l, .05, first); } double x1, y1, z1; Assert.AreEqual(0, s.Touch(eye[0], eye[1], eye[2], 0, 1, 0, .05, true)); s.Stickpoint(out x1, out y1, out z1); Assert.AreEqual(2, Points(x1, y1, z1, true));
            for (int k = 0; k < 8; k++) { y1 += .05; Points(x1, y1, z1, false); Goes(1); } s.Lift1(); Assert.AreEqual("chase", s.Doing, "a swing throws it"); Till(() => s.Ready, 300, "it brings it back"); Assert.AreEqual(1, brought); Assert.AreEqual(1, s.Play.Mine.Throws); Assert.Greater(kept, 0); s.Dogat(out double du, out double dv); Assert.Less(Math.Abs(du) + Math.Abs(dv), .25);
            for (int n = 0; n < 6; n++) { Assert.IsTrue(s.Throw((n - 2.5) * .2, 1.2 + n * .5)); Till(() => s.Ready, 300, "throw " + n); } Assert.AreEqual(7, s.Play.Mine.Throws); Assert.Greater(s.Play.Mine.Catches, 0, "some are caught in the air");
            // every trick, and praise by the hand
            for (int trick = 0; trick < Woofing.TRICKS; trick++) { s.Play.Misses = 2; Assert.IsTrue(s.Play.Ask(trick)); Assert.IsFalse(s.Ready); Till(() => s.Ready, 120, Woofing.NAMES[trick]); Goes(20); bool first = true; for (int k = 0; k < 60 && s.Play.Mine.Know[trick] == 0; k++) { s.Brow(out x1, out y1, out z1); Assert.AreEqual(1, Points(x1, y1 - .02, z1, first), Woofing.NAMES[trick]); first = false; Goes(1); } Assert.AreEqual(1, s.Play.Mine.Know[trick], Woofing.NAMES[trick]); s.Lift1(); }
            Assert.IsTrue(s.Start(-1)); Assert.AreEqual(4, s.Dog, "the other one"); Goes(5); Assert.Greater(s.Parts.Sum(p => p.N), 2); s.Stop(); Assert.AreEqual(-1, s.Dog); Assert.IsNull(rig.land.Kept); Assert.IsNull(rig.land.Alone); Goes(2); Assert.AreEqual(0, s.Parts.Sum(p => p.N)); Assert.IsFalse(s.Takes(s.C));
        }
    }
}
