// Step U1263: the player helps beside a building site (Core/Wallcrew, Core/Boardwall, Core/Boardware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WallcrewTests
    {
        static Wallcrew Crew(SceneRig rig, out Building b, string kind = "house", double done = .2)
        {
            rig.land.ArtRevision = 455; Assert.IsTrue(rig.sites.SuggestSpot(kind, out int i, out int j), "there is a place for it"); b = new Building { T = kind, I = i, J = j, Lvl = 1 }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); b.BuildSince = rig.sites.NowSeconds() - (long)(done * rig.sites.TimerSeconds(b)); b.Prog = done;
            var s = new Wallcrew(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1263); return s;
        }
        static bool Runs(Wallcrew s, double seconds, Func<bool> till, Action each = null) { for (double t = 0; t < seconds; t += .05) { if (till()) return true; s.Update(.05, t); each?.Invoke(); } return till(); }
        // as a player does it: the board that fits, and a full swing at every nail
        static void Helps(Wallcrew s) { if (s.Picks) s.Take1(s.Wall.Right); if (s.Nails) { if (s.Swing < .95) s.Raise(); else s.Release(); } }

        [Test]
        public void TheBoardsOfEveryWallFillItBesideItsWindowsAndDoors()
        {
            foreach (var p in Boardwall.PLANS)
            {
                double all = p.Gaps.Sum(g => g.Long), open = p.Holes.Sum(h => (h.To - h.From) * h.Rows); Assert.AreEqual(2 * Boardwall.HALF * Boardwall.ROWS, all + open, 1e-9, p.Name); Assert.That(p.Gaps.Length, Is.InRange(5, 10), p.Name); Assert.AreEqual(p.Gaps.Select(g => g.Row).OrderBy(r => r), p.Gaps.Select(g => g.Row), "from below upwards");
                foreach (var g in p.Gaps) { Assert.Greater(g.Long, .12, p.Name); foreach (var h in p.Holes) if (g.Row >= h.Row && g.Row < h.Row + h.Rows) Assert.IsTrue(g.To <= h.From + 1e-9 || g.From >= h.To - 1e-9, "no board before a window: " + p.Name); }
            }
            Assert.AreEqual(Boardwall.PLANS.Length, Boardwall.PLANS.Select(p => p.Name).Distinct().Count());
        }

        [Test]
        public void OneOfThreeBoardsFitsAndOneSeesWhich()
        {
            var dice = new Random(5); var places = new HashSet<int>(); for (int n = 0; n < 60; n++)
            {
                var w = new Boardwall(dice.NextDouble, n); while (!w.Whole)
                {
                    double fits = w.Next.Long; places.Add(w.Right); for (int k = 0; k < Boardwall.CHOICE; k++)
                    {
                        Assert.That(w.Lies[k], Is.InRange(.10, 2 * Boardwall.HALF + .02)); if (k == w.Right) { Assert.AreEqual(fits, w.Lies[k], 1e-9); continue; } Assert.Greater(Math.Abs(w.Lies[k] - fits), .09, "clearly another length"); Assert.AreEqual(w.Lies[k] < fits ? -1 : 1, w.Pick(k)); Assert.IsFalse(w.Put);
                    }
                    Assert.AreEqual(-1, w.Hand, "no nail before its board"); w.Goes(); Assert.AreEqual(0, w.Pick(w.Right)); int done = w.Done; var turns = new List<int>(); while (w.Hand >= 0) { turns.Add(w.Hand); w.Hit(.3); Assert.LessOrEqual(turns.Count, 8); } CollectionAssert.AreEqual(new[] { 0, 1, 0, 1 }, turns, "in turns"); w.Goes(); Assert.AreEqual(done + 1, w.Done);
                }
                int at = w.At; w.Another(); Assert.AreNotEqual(at, w.At); Assert.AreEqual(0, w.Done); Assert.AreEqual(1, w.Built);
            }
            Assert.AreEqual(3, places.Count, "now this one, now that one"); var full = new Boardwall(dice.NextDouble); full.Pick(full.Right); Assert.IsTrue(full.Hit(1), "a full swing drives it home"); Assert.AreEqual(1, full.Hand); Assert.IsFalse(full.Hit(0), "a small one does not"); Assert.Greater(full.Deep(1), .3);
        }

        [Test]
        public void TheyNailAWallTogetherAndTheHammerMeetsTheNail()
        {
            var rig = new SceneRig(); var s = Crew(rig, out var b); Assert.IsTrue(s.Fits(b)); Assert.AreSame(b, s.Site(b.I, b.J)); Assert.IsTrue(s.Start(b, true)); Assert.AreEqual(2, s.Actors.Count, "they are there at once"); s.Watched = true; int walls = 0, blows = 0, home = 0; bool erred = false, struck = false; Building raised = null; s.Raised = q => { walls++; raised = q; }; s.Struck = q => { blows++; struck = true; if (q) home++; };
            var hammer = s.Parts.First(p => p.Mesh == "own_bw_hammer"); var plank = s.Parts.First(p => p.Mesh == "own_bw_plank"); double near = 0; var seen = new HashSet<string>(); int nails = s.Wall.Now.Gaps.Length * 2; var at = s.Actors.Select(a => (a.U, a.V)).ToArray();
            Assert.IsTrue(Runs(s, 200, () => walls > 0, () =>
            {
                seen.Add(s.Show); if (!erred && s.Picks) { erred = true; s.Take1((s.Wall.Right + 1) % 3); Assert.AreEqual("wrong", s.Show); Assert.AreNotEqual(0, s.Wrong); } else Helps(s); Assert.AreEqual(2, hammer.N, "each has a hammer");
                if (struck)
                {
                    struck = false; double best = 9; foreach (int k in new[] { 0, 1 }) { var g = s.Wall.Next; var m = hammer.M[k]; double hx = m[12] + m[4] * Herds.WALLHEAD, hy = m[13] + m[5] * Herds.WALLHEAD, hz = m[14] + m[6] * Herds.WALLHEAD; foreach (int n in new[] { 0, 1 }) { var at1 = s.World(Boardwall.Nailx(g, n), g.Y, .03); best = Math.Min(best, Math.Sqrt(Math.Pow(hx - at1[0], 2) + Math.Pow(hy - at1[1], 2) + Math.Pow(hz - at1[2], 2))); } } near = Math.Max(near, best);
                }
                for (int k = 0; k < 2 && k < s.Actors.Count; k++) { var a = s.Actors[k]; Assert.Less(Math.Abs(a.U - at[k].U) + Math.Abs(a.V - at[k].V), .16, "nobody leaps: " + s.Show); at[k] = (a.U, a.V); Assert.Greater(a.V, Wallcrew.WALLV - .5); if (s.Show == "nail") Assert.IsTrue(a.K == 0 ? a.U < s.Wall.Next.Middle : a.U > s.Wall.Next.Middle, "one at each end"); }
            }), "the wall is done: " + s.Show);
            Assert.AreSame(b, raised); Assert.AreEqual(nails, home); Assert.AreEqual(nails, blows, "a full swing each"); CollectionAssert.IsSubsetOf(new[] { "pick", "wrong", "fetch", "nail", "lift" }, seen); Assert.Less(near, .05, "its head is at the nail"); Assert.IsTrue(s.On, "they go on with the next one"); Assert.AreEqual(1, s.Walls);
            s.Stop(); Assert.IsFalse(s.On); foreach (var f in rig.folk.People) Assert.Less(f.Wait, 5, "they are free again");
        }

        [Test]
        public void EachWallBringsTheEndOfTheBuildingNearerThreeTimes()
        {
            var rig = new SceneRig(); long now = 1800000000; var clock = Construction.Clock; Construction.Clock = () => now; try
            {
                Crew(rig, out var b); int whole = rig.sites.TimerSeconds(b), by = Pace.Help(whole); Assert.That(by, Is.InRange(Pace.HelpLeast, Pace.HelpMost)); int left = rig.sites.LeftSeconds(b); for (int n = 1; n <= Pace.Helps; n++) { Assert.AreEqual(by, rig.sites.Quicken(b)); Assert.AreEqual(left - n * by, rig.sites.LeftSeconds(b), 1); } Assert.AreEqual(0, rig.sites.Quicken(b), "enough help"); Assert.IsFalse(b.Done, "it does not finish it");
                b.Helped = 0; now += rig.sites.LeftSeconds(b) - 5; Assert.That(rig.sites.Quicken(b), Is.InRange(0, 2), "never to the very end"); Assert.IsFalse(b.Done); b.Done = true; Assert.AreEqual(0, rig.sites.Quicken(b));
            }
            finally { Construction.Clock = clock; }
        }

        [Test]
        public void BuildersComeWhenNobodyElseHasTimeAndGoBackWhenItIsFinished()
        {
            var rig = new SceneRig(); var s = Crew(rig, out var b); foreach (var f in rig.folk.People) { f.Role = null; f.State = "work"; f.JobKind = "build"; f.JobB = b; f.Builds = 2; f.Path = null; } Assert.IsTrue(s.Start(b, true), "in the first minutes everybody builds"); Assert.AreEqual(2, s.Actors.Count); foreach (var a in s.Actors) { Assert.AreNotEqual("work", a.F.State); Assert.IsTrue(a.F.Hw); }
            var hands = new Builders(rig.land, (Building q, out Builders.Place p) => { p = default; return false; }); hands.Update(.05, 0, rig.folk.People); int k = 0; Runs(s, 3, () => false, () => { k++; hands.Update(.05, k * .05, rig.folk.People); }); foreach (var a in s.Actors) { Folk.Drawn(a.F, out double x, out _, out double z); var o = s.World(a.U, 0, a.V - Wallcrew.WALLV); Assert.Less(Math.Abs(x - o[0]) + Math.Abs(z - o[2]), .02, "the scaffold does not draw them back"); }
            var two = s.Actors.Select(a => a.F).ToArray(); b.Done = true; b.Prog = 1; s.Update(.05, 9); Assert.IsFalse(s.On, "the building is ready"); foreach (var f in two) { Assert.Less(f.Wait, 5); Assert.IsFalse(s.Fits(b)); } Assert.IsNull(s.Site(b.I, b.J), "nothing is being built");
        }

        [Test]
        public void ByThemselvesTheyBuildOneWallWhereItTakesAWhile()
        {
            var rig = new SceneRig(); var s = Crew(rig, out var b, "quarry"); Assert.Greater(rig.sites.LeftSeconds(b), 200); int walls = 0; s.Raised = q => walls++; s.Cool = 0; rig.seed = 7; Assert.IsTrue(Runs(s, 200, () => s.On), "they begin while nobody has sent them to work"); Assert.IsTrue(Runs(s, 400, () => !s.On, () => rig.folk.Update(.05, 0)), "and end: " + s.Show + s.Wall.Done); Assert.AreEqual(1, walls); Assert.Greater(s.Cool, 30); Assert.AreEqual(0, b.Helped, "only the player's help counts");
        }
    }
}
