// Step U1268: mowing a small meadow and raking its hay into a stack (Core/Mowing, Core/Mowlife, Core/Mowware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class MowlifeTests
    {
        // a finger that goes to what still has to be done, to and fro over it; with the rake from the hay to the stack
        static void Finger(Mowing p, double at)
        {
            double u = p.StackU, v = p.StackV; if (p.St == "mow") { double least = 1e9; foreach (var t in p.All) if (t.St == Mowing.Is.Up) { double d = Math.Pow(t.U - p.HeadU, 2) + Math.Pow(t.V - p.HeadV, 2); if (d < least) { least = d; u = t.U; v = t.V; } } double w = .30 * Math.Sin(at * 6.5); u += w * Math.Cos(p.Yaw); v -= w * Math.Sin(p.Yaw); }
            else if (at % 2.2 < 1.1) { double most = -1; foreach (var t in p.All) if (t.St == Mowing.Is.Lies) { double d = Math.Pow(t.U - p.StackU, 2) + Math.Pow(t.V - p.StackV, 2); if (d > most) { most = d; u = t.U; v = t.V; } } } p.Lead(u, v);
        }
        static Mowlife Life(SceneRig rig) { rig.land.ArtRevision = 455; var s = new Mowlife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1268); return s; }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);

        [Test]
        public void TheWholeMeadowGoesOntoTheStackButNotTheGrassOfWhoLivesThere()
        {
            for (int beast = 0; beast < Mowing.BEASTS; beast++) foreach (double deep in new[] { 1.0, 2.0 })
            {
                string what = Mowing.WHO[beast] + ", " + deep; var dice = new System.Random(beast * 7 + (int)deep); var p = new Mowing(deep, beast, dice.NextDouble); int kept = p.All.Count(t => t.St == Mowing.Is.Kept), swept = 0, landed = 0, met = 0, dried = 0, ready = 0; p.Swept = n => swept += n; p.Landed = n => landed = n; p.Met = k => { met++; Assert.AreEqual(beast, k); }; p.Dried = () => dried++; p.Ready = () => ready++;
                Assert.That(p.All.Count, Is.InRange(200, Mowing.MOST), what); Assert.That(kept, Is.InRange(6, 30), what); Assert.AreEqual(p.All.Count, p.Total + kept, what); Assert.That(p.Mown, Is.InRange(.005, .2), what + ": a place to begin at"); int early = p.Cut; Assert.Greater(p.All.Count(t => t.Bloom >= 0), 20, what + ": flowers"); var stages = new List<string>(); double at = 0; for (; at < 150 && p.St != "done"; at += .04)
                {
                    if (stages.LastOrDefault() != p.St) stages.Add(p.St); Finger(p, at); double u = p.MU, v = p.MV; p.Update(.04); Assert.LessOrEqual(Hyp(p.MU - u, p.MV - v), Mowing.QUICK * .04 * 1.6, what + ": nobody leaps"); Assert.Greater(Hyp(p.MU - p.BeastU, p.MV - p.BeastV), Mowing.KEEP, what + ": nobody steps on it"); if (p.St == "rake" && p.T > .5) Assert.Greater(Hyp(p.MU - p.StackU, p.MV - p.StackV), Mowing.HEAP, what + ": nor into the stack");
                    Assert.AreEqual(kept, p.All.Count(t => t.St == Mowing.Is.Kept), what); foreach (var t in p.All) { Assert.Less(Math.Abs(t.U), 1.50, what); Assert.That(t.V, Is.InRange(.50, 1.50 + deep), what); }
                }
                CollectionAssert.AreEqual(new[] { "mow", "dry", "rake" }, stages, what); Assert.AreEqual("done", p.St, what + " after " + at); Assert.Less(at, deep > 1 ? 90 : 50, what + ": not too long"); Assert.AreEqual(p.Total - early, swept, what); Assert.AreEqual(p.Total, landed, what); Assert.AreEqual(1, met, what); Assert.AreEqual(1, dried); Assert.AreEqual(1, ready); Assert.AreEqual(1, p.Heaped); Assert.IsTrue(p.Found);
                StringAssert.Contains("готов", p.Tells());
            }
        }

        [Test]
        public void WithoutAFingerNothingFallsAndNothingIsRaked()
        {
            var dice = new System.Random(4); var p = new Mowing(1, 1, dice.NextDouble); int cut = p.Cut; double u = p.MU; for (int k = 0; k < 100; k++) p.Update(.05); Assert.AreEqual(cut, p.Cut); Assert.AreEqual(u, p.MU); Assert.AreEqual("mow", p.St); for (double at = 0; at < 60 && p.St != "rake"; at += .04) { Finger(p, at); p.Update(.04); } Assert.AreEqual("rake", p.St); p.Leave(); for (int k = 0; k < 100; k++) p.Update(.05); Assert.AreEqual(0, p.Stacked, "the hay lies there until it is raked");
            for (double at = 0; at < 1.0; at += .04) { Finger(p, at); p.Update(.04); } p.Lead(-.8, 1.9); for (int k = 0; k < 20; k++) p.Update(.04); Assert.Greater(p.All.Count(t => t.St == Mowing.Is.Held), 0, "the rake takes hay along"); p.Leave(); Assert.AreEqual(0, p.All.Count(t => t.St == Mowing.Is.Held), "and lets go of it where the finger leaves");
        }

        [Test]
        public void TheStackGrowsAndTheHayFliesInAnArc()
        {
            double w0 = 0, h0 = 0; for (int k = 1; k <= 20; k++) { Mowing.Size(k / 20.0, out double w, out double h); Assert.Greater(w, w0); Assert.Greater(h, h0); w0 = w; h0 = h; } Assert.AreEqual(Mowing.HEAP, w0, 1e-9); Assert.That(h0, Is.InRange(.4, .6)); Mowing.Size(0, out double w1, out double h1); Assert.AreEqual(0, w1); Assert.AreEqual(0, h1);
            var t = new Mowing.Tuft { Wait = .1, Ty = .4 }; Assert.AreEqual(0, Mowing.Arc(t), 1e-9); t.T = .1 + Mowing.FLIES / 2; Assert.Greater(Mowing.Arc(t), .4); t.T = .1 + Mowing.FLIES; Assert.AreEqual(.4, Mowing.Arc(t), 1e-9);
        }

        [Test]
        public void ANeighbourMowsWithBothHandsOnTheHandleAndRestsAtTheStack()
        {
            var rig = new SceneRig(); var s = Life(rig); Assert.IsTrue(s.Calls, "a lawn and somebody"); int finished = 0, met = 0; s.Finished = p => finished++; s.Met = k => met++; Assert.IsTrue(s.Start(rig.land.W / 2.0, 20, 2)); s.Watched = true; Assert.IsTrue(s.On); Assert.AreEqual(1, s.Actors.Count, "the neighbour is there at once"); var f = s.Actors[0].F; Assert.IsTrue(f.Hw); Assert.IsNotNull(rig.land.Kept); Assert.IsNotNull(rig.land.Alone); for (int i = 0; i < 2; i++) for (int j = 0; j < (int)s.Deep; j++) { int c = rig.land.Idx(s.CellI + i, s.CellJ + j); Assert.IsTrue(rig.land.Green(c)); Assert.AreEqual(0, rig.land.Obj[c]); Assert.AreEqual(0, rig.land.Bld[c]); Assert.IsTrue(s.Takes(c)); }
            Rooms.Sample("own_mw_scythe"); var grass = s.Parts.Where(q => q.Mesh.StartsWith("own_mw_grass")).ToArray(); var hay = s.Parts.Where(q => q.Mesh.StartsWith("own_mw_hay")).ToArray(); var stack = s.Parts.First(q => q.Mesh == "own_mw_stack"); var scythe = s.Parts.First(q => q.Mesh == "own_mw_scythe"); var rake = s.Parts.First(q => q.Mesh == "own_mw_rake"); var hare = s.Parts.First(q => q.Mesh == "own_mw_hare"); double far = 0; int held = 0, both = 0;
            for (double at = 0; at < 80 && s.Play.St != "done"; at += .05)
            {
                Finger(s.Play, at); s.Update(.05, at); f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; var p = s.Play; if (p.St == "done") break; int flat = p.All.Count(t => t.St != Mowing.Is.Stacked); Assert.AreEqual(flat, grass.Sum(q => q.N) + hay.Sum(q => q.N), "every tuft once"); Assert.AreEqual(1, hare.N); Assert.AreEqual(1, scythe.N + rake.N, "one tool"); Assert.AreEqual(p.St == "rake" ? 1 : p.Dry >= .5 ? 1 : 0, rake.N); if (p.St == "dry") continue;
                s.Grasp(f, out var right, out var left); held++; if (right is Grips.At r && left is Grips.At l) { both++; if (at > .6) foreach (var h in new[] { r, l }) far = Math.Max(far, Math.Sqrt(Math.Pow(Math.Abs(h.X) - Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z)); }
            }
            Assert.AreEqual(held, both, "both hands"); Assert.Less(far, Grips.STRETCH, "within reach"); Assert.AreEqual(1, finished); Assert.AreEqual(1, met); for (double at = 0; at < 5; at += .05) s.Update(.05, at); Assert.IsTrue(s.On, "until the player goes"); Assert.AreEqual(1, stack.N); Assert.AreEqual(0, hay.Sum(q => q.N)); var stance = Figure.Stance.Stand; var hands = Figure.Hands.Down; s.Pose(f, ref stance, ref hands); Assert.AreEqual(Figure.Stance.Ground, stance, "sits at the stack");
            int first = rig.land.Idx(s.CellI, s.CellJ); if (s.Start(s.X, s.Z, 1)) { Assert.AreNotEqual(first, rig.land.Idx(s.CellI, s.CellJ), "another lawn"); Assert.AreSame(f, s.Actors[0].F, "the same neighbour"); Assert.AreEqual("mow", s.Play.St); } s.Stop(); Assert.IsFalse(s.On); Assert.IsFalse(f.Hw); Assert.AreEqual(0, f.RotX); Assert.IsNull(rig.land.Kept); Assert.IsNull(rig.land.Alone); s.Update(.05, 1); Assert.AreEqual(2, s.Parts.Sum(q => q.N), "only the stack and its pole are left");
        }

        [Test]
        public void AStackStaysOnItsLawnUntilOneBuildsThere()
        {
            var rig = new SceneRig(); var s = Life(rig); int saved = 0; s.Ricked = () => saved++; var stack = s.Parts.First(q => q.Mesh == "own_mw_stack"); var places = new HashSet<int>(); void Mows(bool all) { for (double at = 0; at < 90 && s.Play.St != (all ? "done" : "rake"); at += .05) { Finger(s.Play, at); s.Update(.05, at); } }
            Assert.IsTrue(s.Start(rig.land.W / 2.0, 20, 0)); Mows(false); s.Stop(); Assert.AreEqual(0, s.Ricks.Count, "half a stack is no stack"); for (int k = 0; k < Mowlife.RICKS + 1; k++) { Assert.IsTrue(s.Start(rig.land.W / 2.0, 20, k)); for (int i = 0; i < 2; i++) for (int j = 0; j < (int)s.Deep; j++) foreach (var old in s.Ricks) CollectionAssert.DoesNotContain(old.Cells, rig.land.Idx(s.CellI + i, s.CellJ + j), "never through another stack"); Mows(true); Assert.AreEqual("done", s.Play.St); if (k % 2 == 0) s.Stop(); }
            s.Stop(); Assert.AreEqual(Mowlife.RICKS, s.Ricks.Count, "the last ones"); Assert.GreaterOrEqual(saved, Mowlife.RICKS + 1); s.Update(.05, 0); Assert.AreEqual(Mowlife.RICKS, stack.N); foreach (var r in s.Ricks) foreach (int c in r.Cells) { Assert.IsTrue(s.Takes(c), "no other scene there"); Assert.AreEqual(r.High, rig.land.Heights[c]); }
            var again = new Mowlife(rig.land, rig.lands, rig.sites, rig.folk) { Old = s.Kept }; rig.Wire(again, 5); again.Update(.05, 0); Assert.AreEqual(s.Kept, again.Kept, "they are there after the next start"); Assert.AreEqual(Mowlife.RICKS, again.Parts.First(q => q.Mesh == "own_mw_pole").N); var junk = new Mowlife(rig.land, rig.lands, rig.sites, rig.folk) { Old = "x|1,2|nan,3,4|99999,1,1" }; rig.Wire(junk, 6); junk.Update(.05, 0); Assert.AreEqual(0, junk.Ricks.Count);
            int at1 = s.Ricks[0].Cells[0]; rig.land.Bld[at1] = 1; int was = saved; for (int k = 0; k < 30; k++) s.Update(.05, k); Assert.AreEqual(Mowlife.RICKS - 1, s.Ricks.Count, "a house stands there now"); Assert.Greater(saved, was); rig.land.Bld[at1] = 0;
        }

        [Test]
        public void InTheEveningALanternStandsAtTheMeadow()
        {
            var rig = new SceneRig(); var s = Life(rig); double eve = 0; s.Eve = () => eve; Assert.IsTrue(s.Start(rig.land.W / 2.0, 20, 0)); s.Watched = true; s.Update(.05, 0); Assert.IsFalse(s.Lights.Any(l => l.On)); eve = 1; s.Update(.05, .05); Assert.AreEqual(1, s.Lights.Count(l => l.On && l.Meant && l.Walks && l.Power > 1)); s.Stop(); s.Update(.05, .1); Assert.IsFalse(s.Lights.Any(l => l.On));
        }

        [Test]
        public void TheStableAsksForHay()
        {
            var rig = new SceneRig(); var b = new Building { T = "stable", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); Assert.IsTrue(BuildingCard.Of(b, rig.sites, mow: true).Acts.Exists(a => a.What == BuildingCard.Do.Mow)); Assert.IsFalse(BuildingCard.Of(b, rig.sites).Acts.Exists(a => a.What == BuildingCard.Do.Mow));
        }

        [Test]
        public void WhoWasMetInTheGrassIsRemembered()
        {
            var b = new Mowbook(); var dice = new System.Random(9); for (int k = 1; k <= Mowing.BEASTS; k++) { int next = b.Next(dice.NextDouble); Assert.AreEqual(0, b.Met[next], "a new one first"); Assert.IsTrue(b.Meet(next)); Assert.AreEqual(k, b.Kinds); b.Stacks++; } Assert.That(b.Next(dice.NextDouble), Is.InRange(0, Mowing.BEASTS - 1)); Assert.IsFalse(b.Meet(2)); var c = Mowbook.Read(b.Saved); Assert.AreEqual(b.Stacks, c.Stacks); CollectionAssert.AreEqual(b.Met, c.Met); Assert.AreEqual(0, Mowbook.Read("").Stacks); Assert.AreEqual(0, Mowbook.Read("x:1.y").Stacks);
        }
    }
}
