// Step U1269: opening stones at the quarry (Core/Geode, Core/Geodelife, Core/Geodeware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class GeodelifeTests
    {
        static Building Quarry(SceneRig rig) { rig.land.ArtRevision = 455; var b = new Building { T = "quarry", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); return b; }
        static Geodelife Life(SceneRig rig) { rig.land.ArtRevision = 455; var s = new Geodelife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1269); return s; }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        // blow after blow along the vein
        static int Opens(Geode p) { int blows = 0; for (int n = 0; n < 2000 && p.St != "done"; n++) { if (p.St == "find" && p.Blow > Geode.BLOW) { int k = 0; while (k < Geode.PARTS - 1 && p.Cracked[k]) k++; if (p.Strike(Geode.At(k), .01)) blows++; } p.Update(.04); } return blows; }

        [Test]
        public void ACrackRunsAlongTheVeinAndTheStoneOpens()
        {
            for (int kind = 0; kind < Geode.KINDS; kind++)
            {
                var p = new Geode(kind, .4); int struck = 0, cracks = 0, opens = 0, ready = 0; p.Struck = (well, n) => { struck++; cracks += n; Assert.IsTrue(well); Assert.Greater(n, 0, "every blow on the vein cracks something"); }; p.Opens = () => opens++; p.Ready = () => ready++; Assert.AreNotEqual(Geode.NAMES[kind], p.Title, "not told before"); int blows = Opens(p);
                Assert.AreEqual("done", p.St); Assert.That(blows, Is.InRange(4, 10)); Assert.AreEqual(blows, struck); Assert.AreEqual(Geode.PARTS, cracks); Assert.AreEqual(1, p.Share); Assert.AreEqual(1, opens); Assert.AreEqual(1, ready); Assert.AreEqual(Geode.NAMES[kind], p.Title); Assert.AreEqual(Geode.LINES[kind], p.Tells());
            }
        }

        [Test]
        public void BesideTheVeinTheStoneOnlyRingsAndTellsWhichWay()
        {
            foreach (int side in new[] { -1, 1 })
            {
                var p = new Geode(0, .3); int rang = 0; p.Struck = (well, n) => { Assert.IsFalse(well); Assert.AreEqual(0, n); rang++; }; p.Strike(40, side * .08); for (int k = 0; k < 30; k++) p.Update(.04); Assert.AreEqual(1, rang); Assert.AreEqual(0, p.Count); StringAssert.Contains(side > 0 ? "левее" : "правее", p.Tells()); Assert.IsFalse(p.Hints); p.Strike(60, side * .07); for (int k = 0; k < 30; k++) p.Update(.04); Assert.IsTrue(p.Hints, "after two of them the vein gleams");
            }
            var q = new Geode(1, 0); int hits = 0; q.Struck = (w, n) => hits++; Assert.IsTrue(q.Strike(0, 0)); Assert.IsTrue(q.Strike(30, 0), "one blow waits"); Assert.IsTrue(q.Strike(60, 0), "the last one wanted counts"); for (int k = 0; k < 40; k++) q.Update(.04); Assert.AreEqual(2, hits); Assert.AreEqual(60, q.Psi); for (int k = 0; k < 400; k++) q.Update(.04); Assert.AreEqual(2, hits, "nobody strikes unasked"); Assert.IsTrue(q.Hints, "who waits long gets a hint");
        }

        [Test]
        public void TheBookKnowsWhatWasFoundAndTheNextStoneHidesSomethingNew()
        {
            var book = new Geodebook(); var dice = new System.Random(5); int stones = 0; for (; book.Found < Geode.KINDS && stones < 200; stones++) { int kind = book.Next(dice.NextDouble); if (book.Found < 4) Assert.AreEqual(0, book.Of[kind], "the first ones are all new"); bool first = book.Of[kind] == 0; Assert.AreEqual(first, book.Add(kind)); } Assert.AreEqual(Geode.KINDS, book.Found); Assert.Less(stones, 40, "not for ever"); Assert.AreEqual(stones, book.Stones); var again = Geodebook.Read(book.Saved); CollectionAssert.AreEqual(book.Of, again.Of); Assert.That(again.Next(dice.NextDouble), Is.InRange(0, Geode.KINDS - 1)); Assert.AreEqual(0, Geodebook.Read("").Found); Assert.AreEqual(0, Geodebook.Read("x.y").Found);
            Assert.AreEqual(Geode.KINDS, Geode.NAMES.Distinct().Count()); Assert.AreEqual(Geode.KINDS, Geode.LINES.Distinct().Count()); foreach (string l in Geode.LINES) Assert.That(l.Length, Is.InRange(20, 75), l);
        }

        [Test]
        public void ANeighbourStrikesWhereTheFingerTouchesTheStone()
        {
            var rig = new SceneRig(); var s = Life(rig); Assert.IsFalse(s.Calls, "no quarry"); Assert.IsFalse(s.Start(18, 13, 0)); var b = Quarry(rig); for (int k = 0; k < 100; k++) s.Update(.05, k * .05); Assert.IsTrue(s.Calls); int done = 0, blows = 0; s.Pressed = q => { if (q == Sound.Feel.Firm) blows++; }; s.Finished = q => done++; Assert.IsTrue(s.Start(b.I + 1, b.J + 1, 4)); s.Watched = true; Assert.AreEqual(1, s.Actors.Count); var f = s.Actors[0].F; Assert.IsTrue(f.Hw); Assert.IsNotNull(rig.land.Kept); Assert.Less(Hyp(s.CellI + .5 - b.I - 1, s.CellJ + .5 - b.J - 1), 4, "beside the quarry");
            foreach (var o in rig.folk.People.Where(o => o != f && !o.Away)) { s.Look(out double lx, out _, out double lz, out _); Assert.Greater(Hyp(o.X - lx, o.Z - lz), .8, "nobody stands before the stone"); }
            Rooms.Sample("own_gd_chisel"); var chisel = s.Parts.First(q => q.Mesh == "own_gd_chisel"); var mallet = s.Parts.First(q => q.Mesh == "own_gd_mallet"); double far = 0; int held = 0;
            for (double at = 0; at < 40 && s.Play.St != "done"; at += .05)
            {
                var p = s.Play; if (p.St == "find" && p.Blow > 1)
                {
                    int k = 0; while (k < Geode.PARTS - 1 && p.Cracked[k]) k++; s.Spot(Geode.At(k), 0, out double wx, out double wy, out double wz); s.Look(out double x, out double y, out double z, out double turn); double cx = x + 1.2 * Math.Sin(turn), cy = y + 1.0, cz = z + 1.2 * Math.Cos(turn), dx = wx - cx, dy = wy - cy, dz = wz - cz, l = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                    Assert.IsTrue(s.Touch(cx, cy, cz, dx / l, dy / l, dz / l, out double psi, out double off)); Assert.Less(Math.Abs(off), Geode.NEAR, "the vein under the finger"); Assert.Less(Math.Abs(psi - Geode.At(k)), 12); Assert.IsTrue(s.Strike(psi, off)); Assert.IsFalse(s.Touch(cx, cy, cz, 0, 1, 0, out _, out _), "the sky is no stone");
                }
                s.Update(.05, at); f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; if (s.Play.St != "find") continue; Assert.AreEqual(1, chisel.N); Assert.AreEqual(1, mallet.N); s.Grasp(f, out var right, out var left); if (at < .6) continue; held++; foreach (var hand in new[] { right, left }) { Assert.IsTrue(hand is Grips.At, "a tool in each hand"); var h = (Grips.At)hand; far = Math.Max(far, Math.Sqrt(Math.Pow(Math.Abs(h.X) - Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z)); }
            }
            Assert.AreEqual("done", s.Play.St); Assert.Greater(held, 20); Assert.Less(far, .46, "the arms do not grow too long"); Assert.Greater(blows, 3, "each blow is felt (step U1282)"); Assert.AreEqual(1, done); s.Update(.05, 41); Assert.AreEqual(1, s.Parts.Where(q => q.Mesh == "own_gd_h4a").Sum(q => q.N), "both halves lie open"); Assert.AreEqual(1, s.Parts.Where(q => q.Mesh == "own_gd_h4b").Sum(q => q.N));
            for (int n = 0; n < 5; n++) { Assert.IsTrue(s.Start(0, 0, n + 5)); Assert.AreEqual("bring", s.Play.St); Assert.IsFalse(s.Strike(0, 0)); Assert.LessOrEqual(s.Shelf.Count, 3); CollectionAssert.Contains(s.Shelf, n == 0 ? 4 : n + 4); var p = s.Play; for (double at = 0; at < 60 && p.St != "done"; at += .05) { if (p.St == "find" && p.Blow > 1) { int k = 0; while (k < Geode.PARTS - 1 && p.Cracked[k]) k++; s.Strike(Geode.At(k), 0); } s.Update(.05, at); } Assert.AreEqual("done", p.St); } Assert.AreEqual(6, done);
            s.Stop(); Assert.IsFalse(s.On); Assert.IsFalse(f.Hw); Assert.IsNull(rig.land.Kept); Assert.IsNull(rig.land.Alone); s.Update(.05, 1); Assert.AreEqual(0, s.Parts.Sum(q => q.N));
        }

        [Test]
        public void WhoStandsBeforeTheStoneStepsAside()
        {
            var rig = new SceneRig(); var s = Life(rig); var b = Quarry(rig); for (int k = 0; k < 100; k++) s.Update(.05, k * .05); Assert.IsTrue(s.Start(b.I + 1, b.J + 1, 0)); s.Look(out double x, out _, out double z, out double turn); s.Stop(); var near = rig.folk.People.Take(4).ToList(); for (int k = 0; k < near.Count; k++) { near[k].X = x + .5 * Math.Sin(turn + k - 1.5); near[k].Z = z + .5 * Math.Cos(turn + k - 1.5); near[k].State = "idle"; near[k].Path = null; }
            Assert.IsTrue(s.Start(b.I + 1, b.J + 1, 0)); int own = 0; foreach (var f in rig.folk.People) { if (s.Holds(f)) { own++; continue; } Assert.Greater(Hyp(f.X - x, f.Z - z), .8); int c = rig.folk.CellOf(f); Assert.IsTrue(rig.folk.Walkable(c)); Assert.AreEqual(0, rig.land.Bld[c]); } Assert.AreEqual(1, own);
        }

        [Test]
        public void TheQuarryAsksToOpenAStone() { var rig = new SceneRig(); var b = Quarry(rig); Assert.IsTrue(BuildingCard.Of(b, rig.sites, stones: true).Acts.Exists(a => a.What == BuildingCard.Do.Stones)); Assert.IsFalse(BuildingCard.Of(b, rig.sites).Acts.Exists(a => a.What == BuildingCard.Do.Stones)); }
    }
}
