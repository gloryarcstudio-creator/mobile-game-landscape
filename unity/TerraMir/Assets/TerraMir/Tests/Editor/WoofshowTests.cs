// Step U1288: a dog shows its tricks to the children: Core/Woofshow, Core/Woofring.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WoofshowTests
    {
        static Woofbook.Pal Clever(params int[] tricks) { var p = new Woofbook.Pal(); foreach (int k in tricks) p.Know[k] = Woofbook.STARS; return p; }

        [Test]
        public void TheRiddlesAskOnlyForWhatItKnows()
        {
            Assert.IsFalse(Woofshow.Able(null)); Assert.IsFalse(Woofshow.Able(Clever(Woofing.PAW))); Assert.IsTrue(Woofshow.Able(Clever(Woofing.PAW, Woofing.BEG))); foreach (var known in new[] { new[] { 0, 4 }, new[] { 1, 2, 5 }, new[] { 0, 1, 2, 3, 4, 5 } }) for (int seed = 0; seed < 60; seed++)
            {
                var s = new Woofshow(Clever(known), seed); for (int k = 0; k < Woofshow.ASKS; k++) { Assert.Contains(s.Tricks[k], known); Assert.Contains(s.Lines[k], Woofshow.RIDDLES[s.Tricks[k]]); if (k > 0) Assert.AreNotEqual(s.Tricks[k - 1], s.Tricks[k], "not the same twice running"); } Assert.AreEqual(Woofshow.ASKS, s.Lines.Distinct().Count(), "no riddle twice"); Assert.GreaterOrEqual(s.Tricks.Distinct().Count(), Math.Min(known.Length, Woofshow.ASKS));
            }
        }

        [Test]
        public void AWrongAnswerCostsNothingButTheFirstTry()
        {
            var s = new Woofshow(Clever(0, 1, 2), 5); int other = (s.Wanted + 1) % 3; Assert.IsFalse(s.Shown(other)); Assert.AreEqual(1, s.Slips); Assert.AreEqual(0, s.At); Assert.IsTrue(s.Shown(s.Wanted)); Assert.AreEqual(0, s.First); Assert.AreEqual(0, s.Slips); while (s.Asks) Assert.IsTrue(s.Shown(s.Wanted)); Assert.AreEqual(3, s.First); Assert.AreEqual(-1, s.Wanted); Assert.IsFalse(s.Shown(0)); Assert.IsFalse(s.Done);
            s.Leapt(true); Assert.IsFalse(s.Helps); s.Leapt(false); s.Leapt(false); Assert.IsTrue(s.Helps, "after that it leaps by itself"); s.Leapt(true); Assert.IsFalse(s.Helps); s.Leapt(true); Assert.IsTrue(s.Done);
        }

        [Test]
        public void TheWordsFitTheBubble()
        {
            Assert.AreEqual(Woofing.TRICKS, Woofshow.RIDDLES.Length); Assert.AreEqual(Woofing.TRICKS, Woofshow.HINTS.Length); var all = Woofshow.RIDDLES.SelectMany(r => r).ToList(); Assert.AreEqual(all.Count, all.Distinct().Count()); foreach (var r in Woofshow.RIDDLES) Assert.GreaterOrEqual(r.Length, 2); for (int k = 0; k < Woofing.TRICKS; k++) foreach (string line in Woofshow.RIDDLES[k].Append(Woofshow.HINTS[k])) { Assert.That(line.Length, Is.InRange(12, 60), line); Assert.That(line[line.Length - 1], Is.EqualTo('.').Or.EqualTo('!').Or.EqualTo('?'), line); string bare = Woofing.NAMES[k].ToLower().Split(' ').Last(); StringAssert.DoesNotContain(bare, line.ToLower(), "the answer is not in the riddle"); }
            foreach (string a in Woofshow.AGAIN) foreach (string h in Woofshow.HINTS) Assert.Less((a + h).Length, 90);
        }

        [Test]
        public void WhatItHasShownIsKept()
        {
            var b = new Woofbook(); b.Of[3].Throws = 2; string bare = b.Saved; b.Of[3].Shows = 4; var c = Woofbook.Read(b.Saved); Assert.AreEqual(4, c.Of[3].Shows); Assert.AreEqual(4, c.Shows); Assert.AreEqual(2, c.Of[3].Throws); Assert.AreEqual(0, Woofbook.Read(bare).Shows, "a book from before the circus"); Assert.AreEqual(0, Woofbook.Read("300000.1.0.x").Shows); Assert.AreEqual(b.Saved, c.Saved);
        }

        static (SceneRig, Wooflife, Kids) Made(bool children)
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; var kids = new Kids(r.folk, r.land, r.lands, r.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; Assert.IsTrue(r.sites.SuggestSpot("house", out int i, out int j)); if (children) { var b = r.sites.Place(i, j, "house"); b.Prog = 1; r.sites.Finish(b); b.Lvl = 3; double t = 0; for (int n = 0; n < 400 && kids.List.Count(h => kids.Idle(h)) < 2; n++, t += .05) { r.folk.Update(.05, t); kids.Update(.05, t); } }
            var s = new Wooflife(r.land, r.lands, r.sites, r.folk, kids); r.Wire(s, 1288); int home = r.land.Idx(i, j); s.Home1 = k => k == 1 ? home : -1; return (r, s, kids);
        }

        [Test]
        public void TheChildrenAskItAnswersAndLeapsThroughTheHoop()
        {
            foreach (bool children in new[] { false, true })
            {
                var (r, s, kids) = Made(children); double t = 0; void Go(int n) { for (int k = 0; k < n; k++) { t += .04; r.folk.Update(.04, t); if (children) kids.Update(.04, t); s.Update(.04, t); } } void Till(Func<bool> done, int most, string what) { for (int k = 0; k < most && !done(); k++) Go(1); Assert.IsTrue(done(), what); } int scraps = 0; s.Clod = (x, y, z, vx, vy, vz, life, size, hue) => { scraps++; Assert.Greater(size * Clods.SIZE, .012); };
                Assert.IsTrue(s.Start(1)); Till(() => s.Ready, 400, "it comes"); Assert.IsFalse(s.Begins(), "it knows nothing yet"); foreach (int k in new[] { 0, 3, 5 }) s.Play.Mine.Know[k] = Woofbook.STARS; bool ended = false; s.Ended = first => { ended = true; Assert.IsTrue(first); }; Assert.IsTrue(s.Begins()); Assert.IsTrue(s.Shows); Assert.GreaterOrEqual(s.Actors.Count, 3); if (children) Assert.IsTrue(s.Actors.Any(a => a.H != null), "the children come first");
                Assert.AreEqual(s.Actors.Count, s.Actors.Count(a => a.H != null ? s.Has(a.H) : s.Holds(a.F))); Till(() => s.Answers, 400, "a riddle"); Assert.IsNotEmpty(s.Line); Assert.IsNotNull(s.Who); foreach (var a in s.Actors) { Assert.AreEqual("here", a.St); foreach (var o in s.Actors) if (o != a) Assert.Greater(Math.Abs(a.U - o.U) + Math.Abs(a.V - o.V), .3); Assert.Greater(Math.Abs(a.U), .6, "nobody stands in its way"); }
                // what it does not know cannot be said; something else is a trick all the same
                Assert.IsFalse(s.Answer(Woofing.BEG)); int wanted = s.Circus.Wanted, other = wanted == 0 ? 3 : 0; Assert.IsTrue(s.Answer(other)); Assert.IsFalse(s.Answer(wanted), "it is busy"); Till(() => s.Answers, 200, "again"); Assert.AreEqual(1, s.Circus.Slips); StringAssert.Contains(Woofshow.HINTS[wanted], s.Line); Assert.AreEqual(3, s.Play.Mine.Know[0], "nothing is forgotten"); var spoke = new HashSet<Gathering.Actor>(); Till(() => { if (s.Who != null) spoke.Add(s.Who); if (s.Answers) Assert.IsTrue(s.Answer(s.Circus.Wanted)); return s.Show == "hoop"; }, 1600, "all four are found"); Assert.AreEqual(3, s.Circus.First); Assert.GreaterOrEqual(spoke.Count, 3, "each of them has a riddle");
                // the hoop: missed once, then in time
                Assert.AreEqual(0, s.Hup(), "it does not run yet"); Till(() => s.Doing == "charge", 400, "it runs"); Till(() => s.Doing == "past", 200, "nobody gave the sign"); Assert.AreEqual(0, s.Circus.Hoops); double widest = 0; Till(() => { s.Dogat(out double u, out double v); if (Math.Abs(v - Wooflife.HOOPAT) < .1 && s.Doing == "past") widest = Math.Max(widest, Math.Abs(u)); return s.Doing == "charge"; }, 600, "it tries again"); Assert.Greater(widest, .36, "past the post, not through it"); double high = 0; int early = 0; Till(() => { if (s.Doing == "charge" && s.Nearing > Wooflife.WINDOW) { early++; Assert.AreEqual(0, s.Hup(), "too early"); } else if (s.Nearing < .5) s.Hup(); s.Dogat(out double u, out double v); if (s.Doing == "leap") { Assert.Less(Math.Abs(u), .05, "through the middle"); if (Math.Abs(v - Wooflife.HOOPAT) < .05) high = Math.Max(high, s.Home[13] - r.land.StandY(s.X, s.Z)); } return s.Show == "bow"; }, 3000, "three leaps"); Assert.Greater(high, .10); Assert.Greater(early, 0); Assert.IsTrue(s.Papered); Assert.IsTrue(ended); Assert.AreEqual(1, s.Play.Mine.Shows); Assert.Greater(scraps, 30);
                Till(() => s.Show == "over", 300, "it bows"); Assert.IsTrue(s.Begins(), "once more"); Go(20); var were = s.Actors.ToList(); s.Ends(); Assert.IsFalse(s.Shows); Assert.IsTrue(s.On); Assert.AreEqual(0, s.Actors.Count); foreach (var a in were) if (a.H == null) Assert.IsFalse(a.F.Hw); Till(() => s.Ready, 400, "it can play on"); s.Stop(); Assert.IsNull(r.land.Kept); Assert.IsNull(r.land.Alone);
            }
        }

        [Test]
        public void WithoutASignItLeapsAfterTheSecondMiss()
        {
            var (r, s, _) = Made(false); double t = 0; Assert.IsTrue(s.Start(1)); s.Play.Mine.Know[0] = s.Play.Mine.Know[1] = Woofbook.STARS; Assert.IsTrue(s.Begins()); int past = 0; string was = ""; for (int k = 0; k < 6000 && s.Circus.Hoops < 1; k++) { t += .04; r.folk.Update(.04, t); s.Update(.04, t); if (s.Answers) s.Answer(s.Circus.Wanted); if (s.Doing == "past" && was != "past") past++; was = s.Doing; } Assert.AreEqual(1, s.Circus.Hoops); Assert.AreEqual(Woofshow.PATIENT, past);
        }

        [Test]
        public void TheThingsAreWholeAndTheHoopIsWideEnough()
        {
            foreach (string name in new[] { "ring", "stand", "sheet", "torn", "light", "rug", "flags", "tie" }) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_ws_" + name, pos, nor, col, tri); Assert.Greater(tri.Count, 90, name); Assert.Less(tri.Count / 3, 9000, name); Assert.AreEqual(pos.Count, nor.Count); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3)); }
            Assert.AreEqual(Woofing.DOGS, Herds.WSDYES.Length); Assert.Greater(Herds.WSRING * 2, .20 * Wooflife.SIZE + .1); for (int k = 0; k < Woofing.DOGS; k++) Assert.AreEqual(3, Wooflife.Dye(k).Length);
        }
    }
}
