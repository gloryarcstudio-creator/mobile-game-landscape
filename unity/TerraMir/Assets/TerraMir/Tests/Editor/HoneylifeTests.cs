// Step U1273: honey from one's own beehive (Core/Honeying, Core/Honeylife, Core/Honeyware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HoneylifeTests
    {
        static Honeylife Life(SceneRig rig) { rig.land.ArtRevision = 455; var s = new Honeylife(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 1273); return s; }
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        // a level meadow with nothing on it, five cells wide, and a hive in its middle
        static int Apiary(SceneRig rig, bool room = true) { var land = rig.land; for (int j = 6; j < 30; j++) for (int i = 6; i < 30; i++) { int c = land.Idx(i, j), h = land.Heights[c]; if (h < 2) continue; bool ok = true; for (int b = -2; b <= 2 && ok; b++) for (int a = -2; a <= 2 && ok; a++) { int q = land.Idx(i + a, j + b); ok = land.Heights[q] == h && land.Bld[q] == 0 && land.StairCell[q] == 0 && land.BridgeAt[q] == 0; } if (!ok) continue; for (int b = -3; b <= 3; b++) for (int a = -3; a <= 3; a++) { int q = land.Idx(i + a, j + b); land.Obj[q] = land.Rock[q] = 0; } land.Obj[c] = Bees.HIVE; if (!room) foreach (int q in new[] { c - 1, c + 1, c - land.W, c + land.W }) land.Obj[q] = 10; return c; } return -1; }
        // what a finger does
        static void Finger(Honeying p, double t)
        {
            if (p.St == "smoke") { foreach (var b in p.Bees) if (!b.Sat) { p.Smoke(b.X, b.Y); return; } } else if (p.St == "uncap") { double w = t * 1.4 % 6, f = w - Math.Floor(w); p.Slide(-.13 + .052 * Math.Floor(w), (int)w % 2 == 0 ? .085 - .17 * f : -.085 + .17 * f, !p.Cutting); } else if (p.St == "spin") p.Crank(t * 6 % (2 * Math.PI));
        }

        [Test]
        public void SmokeThenTheKnifeThenTheCrankFillAJar()
        {
            for (int kind = 0; kind < Honeying.KINDS; kind++)
            {
                var dice = new System.Random(kind); var p = new Honeying(kind, dice.NextDouble); int sat = 0, out1 = 0, hung = 0, dry = 0, ready = 0, fell = 0; p.Settled = () => sat++; p.Taken = () => out1++; p.Hung = () => hung++; p.Dry = () => dry++; p.Ready = () => ready++; p.Dropped = () => fell++; var seen = new List<string> { p.St }; double t = 0, level = 0; Assert.AreEqual("Свой мёд", p.Title, "its name comes at the end");
                for (; t < 90 && p.St != "done"; t += .04) { Finger(p, t); p.Update(.04); if (seen.Last() != p.St) seen.Add(p.St); Assert.GreaterOrEqual(p.Level, level); level = p.Level; Assert.IsNotEmpty(p.Tells()); Assert.Less(p.Tells().Length, 100); foreach (var b in p.Bees) { Assert.Less(Hyp(b.X, b.Z), .42, "the bees stay by their hive"); Assert.That(b.Y, Is.InRange(.10, .72)); } }
                CollectionAssert.AreEqual(new[] { "smoke", "lift", "uncap", "carry", "spin", "tie", "done" }, seen); Assert.That(t, Is.InRange(15, 50)); Assert.AreEqual(Honeying.BEES, sat); Assert.AreEqual(1, out1); Assert.AreEqual(1, hung); Assert.AreEqual(1, dry); Assert.AreEqual(1, ready); Assert.That(fell, Is.InRange(3, 12)); Assert.AreEqual(Honeying.CELLS, p.Open); Assert.AreEqual(1, p.Level); Assert.AreEqual(1, p.Tied); Assert.Greater(p.Heap, .5); Assert.AreEqual(Honeying.NAMES[kind], p.Title); Assert.AreEqual(Honeying.LINES[kind], p.Tells());
            }
        }

        [Test]
        public void NothingGoesByItselfAndWhoWaitsIsShownWhatToDo()
        {
            var dice = new System.Random(1); var p = new Honeying(0, dice.NextDouble); for (int k = 0; k < 200; k++) p.Update(.05); Assert.AreEqual("smoke", p.St); Assert.AreEqual(0, p.Calmed); Assert.IsTrue(p.Hints); p.Smoke(-.3, .6); Assert.IsFalse(p.Hints); double t = 0; for (; p.St != "uncap" && t < 60; t += .05) { Finger(p, t); p.Update(.05); }
            Assert.IsFalse(p.Smoking); p.Slide(0, 0, true); int few = p.Open; Assert.That(few, Is.InRange(3, 12), "the knife is laid on, it cuts where it lies"); for (int k = 0; k < 200; k++) p.Update(.05); Assert.AreEqual(few, p.Open); Assert.AreEqual(0, p.Roll, "the wax has slid off"); Assert.IsTrue(p.Hints); Assert.IsTrue(p.Left(out double x, out double y)); p.Slide(x, y, true); Assert.Greater(p.Open, few, "the hint leads to wax");
            p.Slide(-.12, .05, true); int was = p.Open; p.Slide(.12, .05, false); Assert.Greater(p.Open, was + 20, "a stroke along the whole comb, however quick"); for (t = 0; p.St != "spin" && t < 60; t += .05) { Finger(p, t); p.Update(.05); } for (int k = 0; k < 200; k++) p.Update(.05); Assert.AreEqual(0, p.Level); Assert.IsTrue(p.Hints);
            // both ways are right; a push makes it run on, then it comes to a stand
            for (double a = 0; a > -12; a -= .3) { p.Crank(a); p.Update(.05); } Assert.Less(p.Angle, -8); Assert.Greater(p.Level, .05); p.Crank(null); double turned = p.Angle; for (int k = 0; k < 10; k++) p.Update(.05); Assert.Less(p.Angle, turned - .3); for (int k = 0; k < 400; k++) p.Update(.05); double stands = p.Angle; p.Update(.05); Assert.AreEqual(stands, p.Angle, 1e-3); Assert.AreEqual("spin", p.St); for (double a = 0; p.St == "spin" && a < 200; a += .3) { p.Crank(a); p.Update(.05); } Assert.AreEqual("tie", p.St, "a full jar stops the crank, whoever goes on turning");
        }

        [Test]
        public void WhatBloomsRoundTheHiveMakesTheHoney()
        {
            var rig = new SceneRig(); int c = Apiary(rig); Assert.Greater(c, 0); var land = rig.land; Assert.AreEqual(0, Honeying.Blooms(land, c), "nothing but meadow"); var kinds = new (int obj, int many, int kind)[] { (10, 2, 1), (40, 1, 2), (56, 1, 3), (Flora.T_ORCHARD, 1, 3), (16, 1, 4), (24, 1, 5), (52, 1, 6), (Flora.T_TREE, 3, 7), (43, 3, 7) };
            foreach (var (obj, many, kind) in kinds) { for (int k = 0; k < many; k++) land.Obj[c + 2 - k + land.W * 2] = (byte)obj; Assert.AreEqual(kind, Honeying.Blooms(land, c), Honeying.NAMES[kind]); for (int k = 0; k < many; k++) land.Obj[c + 2 - k + land.W * 2] = 0; } land.Obj[c + land.W * 2] = 40; land.Obj[c + 1 + land.W * 2] = 40; land.Obj[c - land.W * 2] = 10; Assert.AreEqual(2, Honeying.Blooms(land, c), "two sunflowers outdo a flower bed"); land.Obj[c + land.W * 2] = land.Obj[c + 1 + land.W * 2] = land.Obj[c - land.W * 2] = 0;
            foreach (var all in new[] { Honeying.NAMES, Honeying.LINES, Honeying.BLOOMS, Honeying.HINTS }) { Assert.AreEqual(Honeying.KINDS, all.Length); Assert.AreEqual(Honeying.KINDS, all.Distinct().Count()); } var book = new Honeybook(); Assert.IsTrue(book.Add(3)); Assert.IsFalse(book.Add(3)); Assert.IsTrue(book.Add(7)); Assert.AreEqual(2, book.Found); Assert.AreEqual(3, book.Jars); CollectionAssert.AreEqual(book.Of, Honeybook.Read(book.Saved).Of); Assert.AreEqual(0, Honeybook.Read("").Jars); Assert.AreEqual(0, Honeybook.Read("a.-4").Jars); Assert.AreEqual(4, book.Missing(3)); Assert.AreEqual(0, book.Missing(6)); for (int k = 0; k < Honeying.KINDS; k++) book.Add(k); Assert.AreEqual(-1, book.Missing(0));
        }

        [Test]
        public void ANeighbourHelpsFromTheHiveToTheJar()
        {
            var rig = new SceneRig(); var s = Life(rig); int hive = Apiary(rig); Assert.Greater(hive, 0); double hx = hive % rig.land.W + .5, hz = hive / rig.land.W + .5; Assert.IsTrue(s.Calls); int done = 0; s.Finished = p => done++; Assert.IsTrue(s.Start(hx, hz, hive, null)); Assert.AreEqual(hive, s.Hive, "the hive of the map itself"); Assert.AreEqual(1, s.Actors.Count); var f = s.Actors[0].F; Assert.IsTrue(f.Hw); Assert.IsNotNull(rig.land.Kept); s.Watched = true;
            for (int k = 0; k < Honeylife.SIGHTS; k++) { s.Look(k, out double lx, out _, out double lz, out _); Assert.Less(Hyp(lx - hx, lz - hz), 1.6); foreach (var o in rig.folk.People.Where(o => o != f && !o.Away)) Assert.Greater(Hyp(o.X - lx, o.Z - lz), .5, "nobody else stands there"); }
            foreach (string q in s.Parts.Select(q => q.Mesh).Where(q => q.StartsWith("own_"))) Rooms.Sample(q); int Shown(string mesh) => s.Parts.Where(q => q.Mesh == mesh).Sum(q => q.N); double far = 0; string when = ""; double lastX = f.X, lastZ = f.Z; var held = new HashSet<string>(); bool touched = false, air = false, round = false;
            for (double at = 0; at < 90 && s.Play.St != "done"; at += .05)
            {
                var p = s.Play; if (p.St is "smoke" or "uncap" or "spin")
                {
                    string what = p.St == "smoke" ? "air" : p.St == "uncap" ? "comb" : "crank"; s.Point(what, out double wx, out double wy, out double wz); int view = p.St == "smoke" ? 0 : p.St == "uncap" ? 1 : 2; s.Look(view, out double x, out double y, out double z, out double turn); double a = turn + s.Side(view), up = s.Tilt(view), cx = x + 1.1 * Math.Sin(a) * Math.Cos(up), cy = y + 1.1 * Math.Sin(up), cz = z + 1.1 * Math.Cos(a) * Math.Cos(up), dx = wx - cx, dy = wy - cy, dz = wz - cz, l = Math.Sqrt(dx * dx + dy * dy + dz * dz);
                    if (p.St == "smoke") { Assert.IsTrue(s.Air(cx, cy, cz, dx / l, dy / l, dz / l, out double ax, out double ay)); Assert.AreEqual(p.Ax, ax, .02); Assert.AreEqual(p.Ay, ay, .02); air = true; } else if (p.St == "uncap") { Assert.IsTrue(s.Comb(cx, cy, cz, dx / l, dy / l, dz / l, out double ax, out double ay)); Assert.AreEqual(0, ax, .02); Assert.AreEqual(0, ay, .02); touched = true; } else { Assert.IsTrue(s.Round(cx, cy, cz, dx / l, dy / l, dz / l, out double turned, out double out1)); Assert.Less(Math.Abs(Math.Sin((turned - p.Angle) / 2)), .15, "the finger on the knob"); round = true; } Assert.IsFalse(s.Round(cx, cy, cz, 0, 1, 0, out _, out _), "the sky is no crank");
                }
                Finger(p, at); s.Update(.05, at); f.Y = rig.land.StandY(f.X, f.Z) + f.SitY; Assert.Less(Hyp(f.X - lastX, f.Z - lastZ), .10, "nobody leaps"); lastX = f.X; lastZ = f.Z; s.Grasp(f, out var right, out var left); foreach (var hand in new[] { right, left }) if (hand is Grips.At h) { held.Add(s.Play.St); double long1 = Math.Sqrt(Math.Pow(Math.Abs(h.X) - Grips.ARM_X, 2) + Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z); if (long1 > far) { far = long1; when = s.Play.St + " " + s.Play.T; } }
                Assert.AreEqual(1, Shown("own_hn_skep")); Assert.AreEqual(Honeying.BEES, Shown("own_hn_bee")); Assert.AreEqual(2, Shown("own_hn_frame"), "one comb at work, one in the drum from before"); Assert.AreEqual(1, Shown("own_hn_knife")); Assert.AreEqual(1, Shown("own_hn_smoker"));
            }
            Assert.AreEqual("done", s.Play.St); Assert.IsTrue(air && touched && round); Assert.AreEqual(1, done); Assert.Less(far, .44, "the arms do not grow too long: " + when); foreach (string st in new[] { "smoke", "lift", "uncap", "carry", "spin" }) CollectionAssert.Contains(held, st); s.Update(.05, 91); Assert.AreEqual(1, Shown("own_jm_ribbon")); Assert.AreEqual(1, Shown("own_jm_fill"));
            Assert.IsTrue(s.Start(hx, hz, -1, null), "another one"); Assert.AreEqual("smoke", s.Play.St); Assert.AreEqual(1, s.Actors.Count); Assert.AreSame(f, s.Actors[0].F); Assert.IsFalse(s.Start(hx, hz, -1, null), "not before this one is done"); s.Stop(); Assert.IsFalse(s.On); Assert.AreEqual(-1, s.Hive); Assert.IsFalse(f.Hw); Assert.IsNull(rig.land.Kept); Assert.IsNull(rig.land.Alone); s.Update(.05, 1); Assert.AreEqual(0, s.Parts.Sum(q => q.N));
        }

        [Test]
        public void WithoutRoomByTheHiveAnotherOneStandsOnTheLawn()
        {
            var rig = new SceneRig(); var s = Life(rig); int had = s.Hives().Count; Assert.IsFalse(had == 0 && s.Calls); int hive = Apiary(rig, false); Assert.AreEqual(had + 1, s.Hives().Count); double hx = hive % rig.land.W + .5, hz = hive / rig.land.W + .5; Assert.IsTrue(s.Start(hx, hz, hive, null)); Assert.AreEqual(-1, s.Hive, "the hive of the map stays as it is"); Assert.AreEqual(hive, s.From); Assert.AreEqual(1, s.Play.Kind, "four flower beds about it"); s.Look(0, out double x, out _, out double z, out _); Assert.Less(Hyp(x - hx, z - hz), 13); s.Stop();
        }

        // step U1274: while a new house is celebrated those at work in a scene do not hop with the others
        [Test]
        public void WhoHelpsStandsStillAtAHousewarming()
        {
            foreach (int art in new[] { 0, 455 }) { var rig = new SceneRig(); rig.land.ArtRevision = art; var folk = rig.folk; var helps = folk.People[0]; var glad = folk.People[1]; folk.SceneHolds = f => f == helps; double most0 = 0, most1 = 0; for (double t = 0; t < 2; t += .05) { foreach (var f in new[] { helps, glad }) { f.State = "idle"; f.Hw = true; f.Wait = 5; } folk.HwT = 9; folk.Update(.05, t); most0 = Math.Max(most0, helps.Y - rig.land.StandY(helps.X, helps.Z) - helps.SitY); most1 = Math.Max(most1, glad.Y - rig.land.StandY(glad.X, glad.Z) - glad.SitY); } Assert.Greater(most1, .12, "the others are glad"); if (art == 0) Assert.Greater(most0, .12, "as the page has it"); else Assert.AreEqual(0, most0, 1e-9, "the feet stay on the ground"); }
        }

        [Test]
        public void TheCardOfAHiveTellsWhatHoneyItGives()
        {
            var rig = new SceneRig(); int hive = Apiary(rig); rig.land.ArtRevision = 455; rig.land.Obj[hive + 2] = 40; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), rig.land, rig.lands, rig.sites); var card = PlaceCard.Of(hive, rig.land, rig.folk, decor, rig.sites); Assert.IsNotNull(card); Assert.IsTrue(card.Acts.Exists(a => a.What == PlaceCard.Do.Honey)); StringAssert.Contains("подсолнухи", card.Line); StringAssert.Contains("подсолнечный мёд", card.Line);
        }
    }
}
