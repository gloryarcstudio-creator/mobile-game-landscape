// Step U1275: the village's cats are stroked (Core/Purring, Core/Pusslife, Core/Pussware, Core/Pussfur, Core/Purrsound).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class PusslifeTests
    {
        // the finger goes over this place for so long, so quickly
        static double Strokes(Purring p, int spot, double most, double speed = .22, string until = "done") { double t = 0; for (; t < most && p.St != until; t += .03) { p.Stroke(spot, speed * .03, .03); p.Update(.03); } p.Lift(); return t; }

        [Test]
        public void FirstItSmellsTheHandThenItLikesToBeStroked()
        {
            for (int cat = 0; cat < Purring.CATS; cat++)
            {
                var p = new Purring(cat, false); int knows = 0, found = 0, minds = 0, done = 0; p.Knows = () => knows++; p.Found = () => found++; p.Minds = () => minds++; p.Done = () => done++; Assert.AreEqual("smell", p.St); Assert.IsFalse(p.Stroke(Purring.BACK, .02, .05), "not yet"); Assert.AreEqual(1, minds); Assert.AreEqual(0, p.Mood); for (int k = 0; k < 60; k++) p.Update(.05); Assert.AreEqual("smell", p.St, "nothing goes by itself");
                Strokes(p, Purring.NOSE, 5, .01, "stroke"); Assert.AreEqual("stroke", p.St); Assert.AreEqual(1, knows); Assert.AreEqual(0, p.Purr); int love = Purring.LOVES[cat]; double best = Strokes(p, love, 60); Assert.AreEqual("done", p.St); Assert.AreEqual(1, done); Assert.AreEqual(1, found); Assert.IsTrue(p.Known); Assert.That(best, Is.InRange(3, 9)); Assert.Greater(p.Purr, .7); Assert.Greater(p.Shut, .9, "its eyes are shut");
                var q = new Purring(cat, false); Strokes(q, Purring.NOSE, 5, .01, "stroke"); double t = 0; int other = 0; while (q.St != "done" && t < 90) { if (other % 6 != love) t += Strokes(q, other % 6, 1.2); other++; } Assert.AreEqual("done", q.St, "without the best place it takes longer"); Assert.Greater(t, best * 1.5); Assert.IsFalse(q.Known); Assert.Less(t, 40);
            }
            CollectionAssert.AreEquivalent(Enumerable.Range(0, 6), Purring.LOVES, "each loves another place");
        }

        [Test]
        public void PawsTailAndHastyHandsAreNotLiked()
        {
            var p = new Purring(0, true); int minds = 0; p.Minds = () => minds++; Strokes(p, Purring.NOSE, 5, .01, "stroke"); Strokes(p, Purring.BROW, 1.5); double mood = p.Mood; Assert.Greater(mood, .05); Assert.AreEqual(0, minds); Strokes(p, Purring.PAWS, .2); Assert.AreEqual(1, minds); Assert.Less(p.Mood, mood); Assert.Greater(p.Cross, .5); Assert.Less(p.Shut, .1); StringAssert.Contains("Лапки", p.Tells("Рыжик")); for (int k = 0; k < 60; k++) p.Update(.05); Assert.AreEqual(0, p.Cross);
            Strokes(p, Purring.TAIL, .2); Assert.AreEqual(2, minds); for (int k = 0; k < 60; k++) p.Update(.05); mood = p.Mood; Strokes(p, Purring.BACK, .6, 1.6); Assert.AreEqual(3, minds); Assert.LessOrEqual(p.Mood, mood); StringAssert.Contains("Помедленнее", p.Tells("Рыжик"));
            // the same place for ever: less and less
            for (int k = 0; k < 80; k++) p.Update(.05); Strokes(p, Purring.BACK, 1); double first = p.Mood; Strokes(p, Purring.BACK, 1); double second = p.Mood - first; Strokes(p, Purring.BACK, 6); double was = p.Mood; Strokes(p, Purring.BACK, 1); Assert.Less(p.Mood - was, second * .5); Assert.IsTrue(p.St == "stroke"); for (int k = 0; k < 200; k++) p.Update(.05); Assert.IsTrue(p.Hints); foreach (string st in new[] { p.Tells("Рыжик") }) Assert.That(st.Length, Is.InRange(5, 70));
        }

        [Test]
        public void HeartsComeOneByOneAndTheBookIsKept()
        {
            var b = new Catbook(); Assert.AreEqual(0, b.Friends); Assert.IsTrue(b.Add(2, 1000)); Assert.IsFalse(b.Add(2, 1000 + Catbook.REST - 1), "not at once"); Assert.IsTrue(b.Add(2, 1000 + Catbook.REST)); for (int k = 2; k < 9; k++) b.Add(2, 1000 + k * Catbook.REST); Assert.AreEqual(Catbook.MOST, b.Of[2].Hearts); Assert.IsTrue(b.Add(5, 77)); b.Of[5].Dye = 4; b.Of[5].Charm = 2; b.Of[5].Known = true; Assert.AreEqual(2, b.Friends);
            var r = Catbook.Read(b.Saved); Assert.AreEqual(b.Saved, r.Saved); Assert.AreEqual(4, r.Of[5].Dye); Assert.AreEqual(2, r.Of[5].Charm); Assert.IsTrue(r.Of[5].Known); Assert.AreEqual(-1, r.Of[2].Dye); foreach (string bad in new[] { null, "", "x", "1/2/3", "9.-1.1.99.77/a.b.c.d.e", "/////////" }) { var q = Catbook.Read(bad); Assert.That(q.Of.Max(f => f.Hearts), Is.InRange(0, Catbook.MOST)); Assert.IsTrue(q.Of.All(f => f.Dye < Catbook.DYES && f.Charm >= 0 && f.Charm < Catbook.CHARMS)); }
            Assert.AreEqual(Catbook.DYES, Catbook.DYE.Distinct().Count()); Assert.AreEqual(Catbook.CHARMS, Catbook.CHARM.Length);
        }

        static Pusslife Life(SceneRig rig, out Building home)
        {
            rig.land.ArtRevision = 455; var s = new Pusslife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1275); Assert.IsTrue(rig.sites.SuggestSpot("house", out int i, out int j)); var b = home = new Building { T = "house", I = i, J = j, Done = true, Prog = 1, Lvl = 1 }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); s.Home1 = k => k is 1 or 4 ? b : null; return s;
        }

        [Test]
        public void ItSitsByItsHouseAndTheFingerFindsEachPlace()
        {
            var rig = new SceneRig(); var s = Life(rig, out var b); Assert.IsFalse(s.On); Assert.AreEqual(2, s.Lodgers); Assert.IsFalse(s.Start(0), "nobody of that coat lives here"); Assert.IsTrue(s.Start(-1)); Assert.AreEqual(1, s.Cat); Assert.IsTrue(s.Takes(s.C)); Assert.IsNotNull(rig.land.Kept); Assert.That(Math.Abs(s.X - b.I) + Math.Abs(s.Z - b.J), Is.LessThan(28)); double t = 0; void Goes(int n) { for (int k = 0; k < n; k++) { t += .05; rig.folk.Update(.05, t); s.Update(.05, t); } } Goes(20);
            s.Look(out double lx, out double ly, out double lz, out double turn); double[] eye = { lx + .55 * Math.Sin(turn + .3), ly + .22, lz + .55 * Math.Cos(turn + .3) }; bool Lays(int spot, bool first) { s.Spot(spot, out double x, out double y, out double z); double dx = x - eye[0], dy = y - eye[1], dz = z - eye[2], l = Math.Sqrt(dx * dx + dy * dy + dz * dz); return s.Touch(eye[0], eye[1], eye[2], dx / l, dy / l, dz / l, .05, first); }
            for (int spot = 0; spot < Purring.SPOTS; spot++) { Assert.IsTrue(Lays(spot, true), Purring.Where(spot)); Assert.AreEqual(spot, s.Play.Spot, Purring.Where(spot)); s.Lift1(); Goes(30); } Assert.IsFalse(s.Touch(eye[0], eye[1], eye[2], 0, 1, 0, .05, true), "past it"); Assert.IsFalse(s.Held1);
            for (int k = 0; k < 60 && s.Play.St == "smell"; k++) { Lays(Purring.NOSE, k == 0); Goes(1); } Assert.AreEqual("stroke", s.Play.St); Assert.Greater(s.Palm.Hand, .5);
            // the other one; the first goes back to its own ways
            Assert.IsTrue(s.Start(-1)); Assert.AreEqual(4, s.Cat); Goes(5); Assert.Greater(s.Parts.Sum(p => p.N), 6); s.Stop(); Assert.AreEqual(-1, s.Cat); Assert.IsNull(rig.land.Kept); Goes(2); Assert.AreEqual(0, s.Parts.Sum(p => p.N)); Assert.IsFalse(s.Takes(s.C));
        }

        [Test]
        public void TheHairLiesAlongTheSkinAndLeavesEyesAndNoseFree()
        {
            for (int piece = 0; piece < Herds.PUSSPIECES; piece++)
            {
                var c = Herds.Pusscoat(piece, 3); int n = c.Pos.Count / 3; Assert.AreEqual(n * 4, c.Comb.Length); double longest = 0; for (int k = 0; k < n; k++) { double x = c.Comb[k * 4], y = c.Comb[k * 4 + 1], z = c.Comb[k * 4 + 2], w = Math.Sqrt(x * x + y * y + z * z); Assert.IsTrue(w < 1e-9 || Math.Abs(w - 1) < 1e-6); Assert.Less(Math.Abs(x * c.Nor[k * 3] + y * c.Nor[k * 3 + 1] + z * c.Nor[k * 3 + 2]), .02); Assert.That(c.Comb[k * 4 + 3], Is.InRange(0, .0225)); longest = Math.Max(longest, c.Comb[k * 4 + 3]); } Assert.Greater(longest, .0015);
            }
            var way = new double[3]; double[] e = Herds.PUSSEYE, front = { 0, 0, 1 }; Assert.Less(Herds.Pusshair(Herds.PUSSHEAD, new[] { e[0], e[1], e[2] + .012 }, front, way), .0005); Assert.Less(Herds.Pusshair(Herds.PUSSHEAD, new[] { 0, .022, .066 }, front, way), .0005); Assert.Greater(Herds.Pusshair(Herds.PUSSHEAD, new[] { 0, .078, .005 }, new double[] { 0, 1, 0 }, way), .006); Assert.Less(way[2], -.9, "over the head to the back");
            var tail = Herds.Pusstail(0); int all = tail.Comb.Length / 4; double[] pos = new double[all * 3], nor = new double[all * 3]; var at = Herds.PussCurl(.5, .02); Herds.Pussbend(at, pos, nor, tail.Comb); for (int k = 0; k < all - 1; k++) { int q = k / Herds.TAILW; double d = Math.Sqrt(Enumerable.Range(0, 3).Sum(a => Math.Pow(pos[k * 3 + a] - at[q][a], 2))); Assert.That(d, Is.InRange(.003, .0125)); Assert.That(Enumerable.Range(0, 3).Sum(a => nor[k * 3 + a] * nor[k * 3 + a]), Is.EqualTo(1).Within(1e-6)); }
            var px = Herds.Pussstrands(64, 12); Assert.AreEqual(64 * 64 * 4, px.Length); double mean = Enumerable.Range(0, 64 * 64).Average(k => px[k * 4] / 255.0); Assert.That(mean, Is.InRange(.15, .6)); for (int k = 0; k < 64; k++) Assert.Less(Math.Abs(px[k * 64 * 4] - px[(k * 64 + 63) * 4]), 130, "the sheet goes on at its edge");
        }

        [Test]
        public void ThePurrIsSoftAndKnocksTwentyFiveTimesInASecond()
        {
            const int RATE = 24000; var p = new Purrsound(RATE); var quiet = new float[2400]; p.Render(quiet, 2); Assert.IsTrue(quiet.All(v => v == 0)); p.Level = 1; var data = new float[RATE * 6]; p.Render(data, 1); double peak = data.Max(v => Math.Abs(v)), rms = Math.Sqrt(data.Skip(RATE).Average(v => (double)v * v)); Assert.That(peak, Is.InRange(.05, .5)); Assert.That(rms, Is.InRange(.01, .2)); Assert.IsFalse(data.Any(v => float.IsNaN(v)));
            // the loudness of each hundredth of a second goes up and down with the knocks: how well it agrees with itself a beat later
            int step = RATE / 200; var loud = Enumerable.Range(0, data.Length / step).Select(k => Math.Sqrt(data.Skip(k * step).Take(step).Average(v => (double)v * v))).Skip(200).ToArray(); double mid = loud.Average(); double Same(int lag) => Enumerable.Range(0, loud.Length - lag).Average(k => (loud[k] - mid) * (loud[k + lag] - mid)); Assert.Greater(Same(8), Same(4) + .1 * Same(0), "a beat is some forty thousandths of a second");
            p.Level = 0; var fades = new float[RATE * 2]; p.Render(fades, 1); Assert.Less(fades.Skip(RATE + RATE / 2).Max(v => Math.Abs(v)), .01);
        }
    }
}
