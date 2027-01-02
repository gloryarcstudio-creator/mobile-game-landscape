// Step U1285: a castle of sand on the beach (Core/Sandwork, Core/Sandlife, Core/Sandshow, Core/Sandware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using Is = TerraMir.Core.Sandwork.Is;

namespace TerraMir.Tests
{
    public class SandworkTests
    {
        static int At(int u, int v) => v * Sandwork.COLS + u;
        static Sandwork With(params (int u, int v, Is what)[] all) { var w = new Sandwork(); foreach (var (u, v, what) in all) Assert.IsNotNull(w.Put(At(u, v), what), u + "," + v + " " + what + ": " + w.Refuses(At(u, v), what)); return w; }

        [Test]
        public void WhatStandsOnWhatFollowsTheSand()
        {
            var w = new Sandwork(); int c = At(3, 2); Assert.IsNotNull(w.Put(c, Is.Round)); double foot = w.Top(c); for (int k = 1; k < Sandwork.HIGH; k++) { var p = w.Put(c, k % 2 == 0 ? Is.Round : Is.Square); Assert.AreEqual(k, p.Level); Assert.AreEqual(foot, p.Foot, 1e-9); Assert.Less(w.Top(c) - foot, .0901, "a little smaller each time"); foot = w.Top(c); }
            StringAssert.Contains("Выше", w.Refuses(c, Is.Round)); Assert.AreEqual("", w.Refuses(c, Is.Cone), "but a roof goes on top"); w.Put(c, Is.Cone); Assert.AreNotEqual("", w.Refuses(c, Is.Dome)); Assert.AreNotEqual("", w.Refuses(c, Is.Round)); Assert.AreEqual("", w.Refuses(c, Is.Flag)); w.Put(c, Is.Flag); Assert.AreNotEqual("", w.Refuses(c, Is.Flag)); Assert.Less(w.Top(c), .50);
            Assert.AreNotEqual("", w.Refuses(c, Is.Wall)); Assert.AreNotEqual("", w.Refuses(c, Is.Gate)); Assert.AreNotEqual("", w.Refuses(c, Is.Sprig)); Assert.AreNotEqual("", w.Refuses(-1, Is.Round)); Assert.AreNotEqual("", w.Refuses(Sandwork.CELLS, Is.Round)); int d = At(0, 0); Assert.AreNotEqual("", w.Refuses(d, Is.Flag), "a flag needs something below it"); w.Put(d, Is.Wall); w.Put(d, Is.Wall); Assert.AreNotEqual("", w.Refuses(d, Is.Wall), "two walls and no more");
            int s = At(6, 4); w.Put(s, Is.Sprig); foreach (Is what in Enum.GetValues(typeof(Is))) Assert.AreNotEqual("", w.Refuses(s, what), "a twig stands alone: " + what); int e = At(5, 4); w.Put(e, Is.Shell); w.Put(e, Is.Pebbles); Assert.AreNotEqual("", w.Refuses(e, Is.Round), "not on top of shells"); int n = w.All.Count; Assert.IsNull(w.Put(e, Is.Round)); Assert.AreEqual(n, w.All.Count);
            foreach (Is what in Enum.GetValues(typeof(Is))) for (int k = 0; k < Sandwork.CELLS; k++) Assert.LessOrEqual(w.Refuses(k, what).Length, 44);
        }

        [Test]
        public void TheSpadeTakesWhatIsUppermost()
        {
            var w = With((2, 2, Is.Round), (2, 2, Is.Square), (2, 2, Is.Dome), (2, 2, Is.Flag), (2, 2, Is.Shell)); int c = At(2, 2); var took = new List<Is>(); for (int k = 0; k < 9; k++) { var p = w.Take(c); if (p == null) break; took.Add(p.What); } CollectionAssert.AreEqual(new[] { Is.Flag, Is.Dome, Is.Square, Is.Shell, Is.Round }, took); Assert.AreEqual(0, w.All.Count); Assert.IsNull(w.Undo());
            w = With((1, 1, Is.Round), (2, 1, Is.Wall)); Assert.AreEqual(Is.Wall, w.Undo().What); Assert.AreEqual(1, w.All.Count);
        }

        [Test]
        public void WallsReachOutToTheirNeighbours()
        {
            var w = With((1, 2, Is.Round), (2, 2, Is.Wall), (3, 2, Is.Wall), (3, 3, Is.Wall), (5, 0, Is.Wall)); Assert.AreEqual(0b101, w.Arms(w.First(At(2, 2)))); Assert.AreEqual(0b110, w.Arms(w.First(At(3, 2))), "round the corner"); Assert.AreEqual(0b101, w.Arms(w.First(At(5, 0))), "alone it runs from left to right"); Assert.AreEqual(0b1010, w.Arms(w.First(At(3, 3))), "the last one of a row goes on");
            w = With((3, 1, Is.Wall), (3, 2, Is.Gate), (3, 3, Is.Wall)); Assert.IsTrue(w.Across(w.First(At(3, 2)))); w = With((2, 2, Is.Wall), (3, 2, Is.Gate)); Assert.IsFalse(w.Across(w.First(At(3, 2))));
            w = With((0, 0, Is.Wall), (1, 0, Is.Cone), (0, 1, Is.Round)); Assert.AreEqual(0b1010, w.Arms(w.First(At(0, 0))), "a wall does not run into a roof that lies on the ground");
        }

        [Test]
        public void EveryCastleOfTheShelfFulfilsItsWish()
        {
            Assert.AreEqual(Sandwork.PLANS.Length, Sandshow.Count); for (int k = 0; k < Sandshow.Count; k++)
            {
                Assert.AreEqual("", Sandshow.Lost(k)); var w = Sandshow.Of(k); string name = Sandwork.PLANS[k].Name; Assert.IsTrue(w.Meets(k), name + ": " + w.Have(k)); Assert.IsTrue(w.Enough, name); w.Wish = k; Assert.AreEqual(k, w.Finish(q => true), name); Assert.AreNotEqual("", w.Refuses(0, Is.Round), "it is finished"); Assert.IsNull(w.Take(At(3, 2)));
                var again = Sandwork.Read(w.Saved, true); Assert.AreEqual(w.Saved, again.Saved); Assert.AreEqual("done", again.St); Assert.AreEqual(w.All.Count, again.All.Count); for (int q = 0; q < w.All.Count; q++) { Assert.AreEqual(w.All[q].Foot, again.All[q].Foot, 1e-9); Assert.AreEqual(w.All[q].Dye % 10, again.All[q].Dye); } Assert.IsFalse(w.Saved.Contains("|") || w.Saved.Contains(";") || w.Saved.Contains(","));
                var (wide, high, low) = Box("own_sd_c" + k); Assert.Less(wide, .40, name); Assert.That(high, Is2(.15, .60), name); Assert.Greater(low, -.01, name);
            }
            foreach (string bad in new[] { null, "", "x", "zz", "99x99x", "|||", "00x009" }) Assert.LessOrEqual(Sandwork.Read(bad, false).All.Count, 1, bad);
        }
        static NUnit.Framework.Constraints.RangeConstraint Is2(double a, double b) => NUnit.Framework.Is.InRange(a, b);
        static (double wide, double high, double low) Box(string model) { var p = new List<double>(); Herds.Shape(model, p, new List<double>(), new List<double>(), new List<int>()); Assert.Greater(p.Count, 0, model); double wide = 0, high = -9, low = 9; for (int k = 0; k < p.Count; k += 3) { wide = Math.Max(wide, Math.Max(Math.Abs(p[k]), Math.Abs(p[k + 2]))); high = Math.Max(high, p[k + 1]); low = Math.Min(low, p[k + 1]); } return (wide, high, low); }

        [Test]
        public void AYardIsClosedAndStairsClimb()
        {
            var ring = new List<(int, int, Is)>(); for (int u = 1; u <= 4; u++) for (int v = 1; v <= 3; v++) if (u is 1 or 4 || v is 1 or 3) ring.Add((u, v, Is.Wall)); var w = With(ring.ToArray()); Assert.AreEqual(2, w.Have(3)); w.Put(At(2, 2), Is.Sprig); Assert.AreEqual(2, w.Have(3), "a twig in the yard leaves it a yard"); w.Take(At(4, 3)); Assert.AreEqual(0, w.Have(3), "one gets in at the corner");
            w = With((1, 0, Is.Round), (1, 1, Is.Round), (1, 1, Is.Square), (1, 2, Is.Round), (1, 2, Is.Round), (1, 2, Is.Round)); Assert.AreEqual(3, w.Have(8), "also towards the viewer"); Assert.AreEqual(3, w.Have(1)); w.Put(At(1, 2), Is.Cone); Assert.AreEqual(3, w.Have(8), "a roof is no step");
        }

        [Test]
        public void TheWishComesFirstThenWhatIsNew()
        {
            var w = new Sandwork(); for (int u = 0; u < 7; u++) { w.Put(At(u, 1), Is.Round); w.Put(At(u, 1), Is.Cone); } Assert.AreEqual(-1, new Sandwork().Finish(k => false), "nothing is there yet"); w.Wish = 5; foreach (int u in new[] { 0, 1, 2, 3, 4, 5 }) w.Put(At(u, 1), Is.Flag); Assert.AreEqual(7, w.Finish(k => k == 2), "five roofs are known, six flags are not");
            var b = new Sandbook(); Assert.IsTrue(b.Built(3)); Assert.IsFalse(b.Built(3)); Assert.IsFalse(b.Built(-1)); Assert.AreEqual(3, b.Castles); Assert.AreEqual(1, b.Kinds); var c = Sandbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); var dice = new Random(4); for (int n = 0; n < 60; n++) Assert.AreNotEqual(3, b.Next(dice.NextDouble)); for (int k = 0; k < Sandwork.PLANS.Length; k++) b.Times[k] = k == 6 ? 0 : 1; Assert.AreEqual(6, b.Next(dice.NextDouble)); Assert.AreNotEqual(6, b.Next(dice.NextDouble, 6)); foreach (string bad in new[] { null, "", ":", "x:y", "-3:-1,-2" }) { var q = Sandbook.Read(bad); Assert.AreEqual(0, q.Castles, bad); Assert.AreEqual(0, q.Kinds, bad); }
            foreach (var p in Sandwork.PLANS) { Assert.That(p.Wish.Length, Is2(20, 62), p.Name); Assert.That(p.Says.Length, Is2(30, 70), p.Name); Assert.That(p.Name.Length, Is2(8, 22), p.Name); Assert.That(p.Need, Is2(2, 6)); } Assert.AreEqual(Sandwork.KINDS, Sandwork.NAMES.Length);
        }

        static SceneRig Shore(out Kids kids, out Sandlife s)
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; s = new Sandlife(rig.land, rig.lands, rig.sites, rig.folk, kids); rig.Wire(s, 1285); return rig;
        }
        static void Go(SceneRig rig, Kids kids, Sandlife s, double time) { for (double t = 0; t < time; t += .05) { rig.folk.Update(.05, t); kids.Update(.05, t); s.Update(.05, t); } }

        [Test]
        public void ItStandsOnLevelSandByTheWaterAndStays()
        {
            var rig = Shore(out var kids, out var s); Assert.IsFalse(s.Calls, "it has to look first"); for (int k = 0; k < 400 && !s.Calls; k++) s.Update(.05, k * .05); Assert.IsTrue(s.Calls); Assert.IsTrue(s.Hall(out double hx, out double hz)); Assert.IsTrue(s.Start(hx, hz, 0, false)); Assert.IsTrue(s.On); Assert.IsNotNull(rig.land.Kept); Assert.That(s.Actors.Count, Is2(1, 2)); double y = rig.land.StandY(s.X, s.Z); Assert.Greater(y, LandShape.WATER); var mine = s.Mine; foreach (int c in mine.Cells) { Assert.AreEqual(0, rig.land.Bld[c]); Assert.AreEqual(0, rig.land.Obj[c]); Assert.IsTrue(s.Takes(c)); } bool water = false; for (double v = .4; v < 2.8; v += .1) water |= rig.land.StandY(s.X - Math.Sin(mine.Yaw) * v, s.Z - Math.Cos(mine.Yaw) * v) < LandShape.WATER; Assert.IsTrue(water, "the sea is behind it");
            // a look from above meets each of the cells
            for (int c = 0; c < Sandwork.CELLS; c++) { s.Spot(c, 0, out double x, out double y1, out double z); Assert.AreEqual(c, s.Touch(x, y1 + 3, z, 0, -1, 0)); } Assert.AreEqual(-1, s.Touch(s.X + 5, y + 3, s.Z, 0, -1, 0));
            Go(rig, kids, s, 1); foreach (var p in Sandshow.Of(0).All) { Assert.AreEqual("", s.Put(p.Cell, p.What)); Go(rig, kids, s, .3); } Assert.AreNotEqual("", s.Put(-1, Is.Round)); Assert.IsTrue(s.Undo()); Assert.IsTrue(s.Parts.Sum(p => p.N) > 40); Go(rig, kids, s, 2); Assert.AreEqual(0, s.Finish(k => false)); Assert.AreEqual(-2, s.Finish(k => false), "only once"); Go(rig, kids, s, 6); Assert.IsTrue(s.On); string kept = s.Kept; Assert.IsFalse(kept.Contains("|"));
            s.Stop(); Assert.IsFalse(s.On); Assert.IsNull(rig.land.Kept); Assert.AreEqual(0, s.Actors.Count); Assert.AreEqual(1, s.Castles.Count, "it stays on the beach"); Assert.IsNull(s.Mine); Go(rig, kids, s, 2); Assert.AreEqual(1, s.Castles.Count);
            // and comes back with the game; a house on its place takes it away
            var t = new Sandlife(rig.land, rig.lands, rig.sites, rig.folk, kids) { Old = kept }; rig.Wire(t, 1285); t.Update(.05, 0); Assert.AreEqual(1, t.Castles.Count); Assert.AreEqual(0, t.Castles[0].Kind); Assert.AreEqual(s.Castles[0].Work.Saved, t.Castles[0].Work.Saved); rig.land.Obj[t.Castles[0].Cells[0]] = 10; bool told = false; t.Changed = () => told = true; for (int k = 0; k < 40; k++) t.Update(.05, k * .05); Assert.AreEqual(0, t.Castles.Count); Assert.IsTrue(told);
        }

        [Test]
        public void AnUnfinishedOneWaitsAndThreeStayAtMost()
        {
            var rig = Shore(out var kids, out var s); s.Hall(out double x, out double z); Assert.IsTrue(s.Start(x, z, 2, false)); s.Put(10, Is.Round); s.Put(11, Is.Wall); var first = s.Mine; s.Stop(); Assert.IsTrue(s.Calls); Assert.IsTrue(s.Start(x, z, 5, false)); Assert.AreSame(first, s.Mine, "one goes on with it"); Assert.AreEqual(2, s.Work.Wish); Assert.AreEqual(2, s.Work.All.Count); int built = 0; for (int n = 0; n < 5; n++) { foreach (var p in Sandshow.Of(n).All) s.Put(p.Cell, p.What); s.Finish(k => false); built++; if (!s.Start(s.X, s.Z, n, true)) break; Assert.AreNotSame(first, s.Mine); Assert.AreEqual(0, s.Work.All.Count); first = s.Mine; Assert.LessOrEqual(s.Castles.Count, Sandlife.KEEP); for (int k = 0; k < s.Castles.Count; k++) for (int q = 0; q < k; q++) Assert.IsFalse(s.Castles[k].Cells.Any(s.Castles[q].Cells.Contains), "two castles in one place"); } Assert.Greater(built, 1); s.Stop(); foreach (var k in s.Castles) Assert.Greater(k.Work.All.Count, 0, "a bare mound is not left behind"); foreach (string bad in new[] { "", ";;", "1,2,3", "a,b,c,d,e,f,g", "9999,1,1,1,1,1,", "3,3,0,0,1,0,000" }) { var t = new Sandlife(rig.land, rig.lands, rig.sites, rig.folk, kids) { Old = bad }; rig.Wire(t, 1); t.Update(.05, 0); Assert.LessOrEqual(t.Castles.Count, 1, bad); }
        }
    }
}
