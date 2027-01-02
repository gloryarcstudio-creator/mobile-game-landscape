// Step U1286: who lives in a castle of sand (Core/Sandcrab), and how one comes back to it (Core/Sandlife).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SandcrabTests
    {
        [Test]
        public void ItWalksSidewaysBetweenTheTowersAndNeverThroughThem()
        {
            for (int k = 0; k < Sandshow.Count; k++)
            {
                var w = Sandshow.Of(k); var dice = new Random(k + 3); var q = new Sandcrab(); var seen = new HashSet<string>(); double u = 0, v = 0, walked = 0, aside = 0; var cells = new HashSet<int>(); bool was = false; for (int n = 0; n < 6000; n++)
                {
                    q.Update(w, .05, dice.NextDouble); seen.Add(q.St); if (!q.Seen) { was = false; continue; } Assert.That(q.Up, Is.InRange(-Sandcrab.DEEP - 1e-9, .02)); int cu = (int)Math.Floor(q.U / Sandwork.CELL + Sandwork.COLS / 2.0), cv = (int)Math.Floor(q.V / Sandwork.CELL + Sandwork.ROWS / 2.0), c = cv * Sandwork.COLS + cu; Assert.That(c, Is.InRange(0, Sandwork.CELLS - 1)); cells.Add(c); Assert.IsNull(w.First(c), Sandwork.PLANS[k].Name + ": it walks through what stands at " + c); Assert.IsFalse(w.Has(c, Sandwork.Is.Sprig));
                    if (was) { double du = q.U - u, dv = q.V - v, far = Math.Sqrt(du * du + dv * dv); Assert.Less(far, .02, "it does not jump"); if (far > .004) { walked += far; aside += Math.Abs(du * Math.Cos(q.Rot) - dv * Math.Sin(q.Rot)); } } u = q.U; v = q.V; was = true;
                }
                CollectionAssert.IsSubsetOf(new[] { "in", "peep", "rise", "stand", "walk", "dig" }, seen, Sandwork.PLANS[k].Name); Assert.Greater(cells.Count, 4, Sandwork.PLANS[k].Name); Assert.Greater(walked, .5); Assert.Greater(aside / walked, .9, "a crab goes sideways");
            }
        }

        [Test]
        public void TouchedItLiftsItsClawsAndRunsOff()
        {
            var w = Sandshow.Of(0); var dice = new Random(1); var q = new Sandcrab(); Assert.IsFalse(q.Poke(), "it is not there"); Assert.AreEqual("", q.Line); void Until(Func<bool> done) { for (int n = 0; n < 2000 && !done(); n++) q.Update(w, .05, dice.NextDouble); Assert.IsTrue(done(), q.St); } var said = new HashSet<string>(); for (int n = 0; n < Sandcrab.LINES.Length; n++) { Until(() => q.St == "stand"); Assert.IsTrue(q.Poke()); said.Add(q.Line); Assert.IsFalse(q.Poke(), "once is enough"); double high = 0; for (int t = 0; t < 20; t++) { q.Update(w, .05, dice.NextDouble); high = Math.Max(high, q.Raise); } Assert.Greater(high, .9); Until(() => q.St != "wave"); CollectionAssert.Contains(new[] { "walk", "dig" }, q.St); } Assert.AreEqual(Sandcrab.LINES.Length, said.Count); foreach (string s in Sandcrab.LINES) Assert.That(s.Length, Is.InRange(25, 66), s);
            // no room: it stays below
            var full = new Sandwork(); for (int c = 0; c < Sandwork.CELLS; c++) full.Put(c, Sandwork.Is.Round); var shy = new Sandcrab(); for (int n = 0; n < 2000; n++) { shy.Update(full, .05, dice.NextDouble); Assert.IsFalse(shy.Seen); }
        }

        [Test]
        public void OneComesBackToTheCastleAndMeetsIt()
        {
            var rig = new SceneRig(); rig.land.ArtRevision = 455; var kids = new Kids(rig.folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; var s = new Sandlife(rig.land, rig.lands, rig.sites, rig.folk, kids); rig.Wire(s, 1286); s.Hall(out double x, out double z); Assert.IsTrue(s.Start(x, z, 1, false)); Assert.IsFalse(s.Visit(s.Mine), "one is there already"); foreach (var p in Sandshow.Of(1).All) s.Put(p.Cell, p.What); var half = s.Mine; s.Stop(); Assert.IsFalse(s.Visit(half), "it is not finished"); Assert.IsFalse(s.On); Assert.IsTrue(s.Start(x, z, 1, false)); s.Finish(k => false); double t = 0; void Go(double time) { for (double e = t + time; t < e; t += .05) { rig.folk.Update(.05, t); s.Update(.05, t); } } s.CamX = () => half.Wx; s.CamZ = () => half.Wz; Go(1); s.Stop();
            int people = rig.folk.People.Count(f => f.Hw); Assert.IsTrue(s.Visit(half)); Assert.IsTrue(s.On); Assert.AreEqual(people, rig.folk.People.Count(f => f.Hw), "nobody is called away for that"); Go(.5); Assert.IsTrue(s.On, "it goes on without anybody"); string Look(out double a, out double b, out double c) { s.Out1(half.Crab, out a, out b, out c); return s.Poke(a, b + 2, c, 0, -1, 0); } for (int n = 0; n < 400 && !half.Crab.Seen; n++) Go(.05); Assert.IsTrue(half.Crab.Seen); Assert.Greater(s.Parts.Where(p => p.Mesh is "own_sd_crab" or "own_sd_claw").Sum(p => p.N), 2, "a body and two claws"); Assert.AreEqual(Sandcrab.LINES[0], Look(out double cx, out double cy, out double cz)); Assert.IsNull(s.Poke(cx + .3, cy + 2, cz, 0, -1, 0)); Assert.AreEqual(1, half.Crab.Met);
            // from there to the next one; an unfinished one is taken up first
            Assert.IsTrue(s.Start(s.X, s.Z, 4, true)); Assert.AreNotSame(half, s.Mine); var next = s.Mine; s.Put(10, Sandwork.Is.Round); s.Stop(); Assert.IsTrue(s.Visit(half)); s.Stop(); Assert.IsTrue(s.Calls); Assert.IsTrue(s.Start(x, z, 7, false)); Assert.AreSame(next, s.Mine); Assert.AreEqual(4, s.Work.Wish); s.Stop();
            // the windows are lit in the evening only
            int Lit() { Go(.1); return s.Parts.Where(p => p.Mesh.StartsWith("own_sd_lit")).Sum(p => p.N); } Assert.AreEqual(0, Lit()); s.Eve = () => .95; Assert.Greater(Lit(), 3);
        }
    }
}
