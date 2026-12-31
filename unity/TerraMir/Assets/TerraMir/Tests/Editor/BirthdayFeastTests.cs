// Step U1213 (Core/BirthdayFeast, Core/Gathering, Core/KidGuests): friends, a ring, a cake with candles.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BirthdayFeastTests
    {
        SceneRig rig; Folk folk; Kids kids; BirthdayFeast feast; double t; Building house;
        [SetUp]
        public void Settlement()
        {
            rig = new SceneRig(); folk = rig.folk; folk.Stock.Food = 0; folk.Stock.Wood = 90; folk.Sites = rig.sites; rig.sites.Folk = folk; t = 0; house = null;
            kids = new Kids(folk, rig.land, rig.lands, rig.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; feast = new BirthdayFeast(rig.land, rig.lands, rig.sites, folk, kids) { Home = f => house }; rig.Wire(feast, 7); folk.Festive = feast.Takes;
        }
        void Frame(double dt = .05) { t += dt; folk.Update(dt, t); kids.Update(dt, t); feast.Update(dt, t); }

        // a finished house with a level yard before it
        Building Built()
        {
            var land = rig.land; for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (Math.Abs(i - folk.HallI) + Math.Abs(j - folk.HallJ) > 16 || !land.Inb(i + 2, j + 2) || !land.Inb(i - 1, j)) continue; if (feast.Side(new Building { T = "house", I = i, J = j }, true) != 0 || rig.sites.PlaceCheck(i, j, "house").Length > 0) continue;
                var b = rig.sites.Place(i, j, "house"); if (b == null) continue; b.Prog = 1; rig.sites.Finish(b); return b;
            }
            Assert.Inconclusive("no such place"); return null;
        }
        void Gather(double x, double z, int people)
        {
            while (folk.People.Count < people) folk.People.Add(new Folk.Person { Ph = folk.People.Count }); if (folk.People.Count > people) folk.People.RemoveRange(people, folk.People.Count - people);
            foreach (var f in folk.People) { f.X = x; f.Z = z; f.State = "idle"; f.Next = "idle"; f.Path = null; f.Wait = 1; f.JobKind = null; f.JobC = -1; f.JobB = null; f.Hw = false; f.Set = false; f.Away = false; }
        }

        [Test]
        public void PresentsARingAndACakeWithCandles()
        {
            house = Built(); Gather(house.I + 1.1, house.J + 2.5, 12); var kept = new List<(int, bool)>(); feast.Kept += (k, kid) => kept.Add((k, kid)); Assert.IsTrue(feast.Begin(4, false)); Assert.AreSame(house, feast.House); Assert.IsFalse(feast.Begin(5, false) && feast.StarK == 5 && feast.Actors.Count == 0);
            var star = feast.Star.F; var seen = new List<string>(); var last = new Dictionary<Folk.Person, (double X, double Z)>(); double step = 0, near = 9; int dancing = 0, hands = 0, most = 0, burnt = 0, plates = 0; bool sang = false, dark = false; var people = feast.Actors.Select(a => a.F).ToList(); var words = new HashSet<string>();
            while (t < 240 && feast.St != "after")
            {
                Frame(); if (seen.Count == 0 || seen[seen.Count - 1] != feast.St) seen.Add(feast.St); most = Math.Max(most, feast.Actors.Count); if (feast.Words != "") { sang = true; words.Add(feast.Words); }
                foreach (var a in feast.Actors)
                {
                    Assert.IsTrue(feast.Holds(a.F)); Assert.IsNotNull(feast.Says(a.F)); if (last.TryGetValue(a.F, out var q)) step = Math.Max(step, TerraMath.JsHypot(a.F.X - q.X, a.F.Z - q.Z)); last[a.F] = (a.F.X, a.F.Z); feast.Grasp(a.F, out var right, out var left);
                    if (feast.Dancing && feast.U > 1 && feast.U < BirthdayFeast.SINGS - 1 && !a.Host) { dancing++; if (right.HasValue && left.HasValue) hands++; }
                    if (feast.Board is double[] board && a.St == "here") { Folk.Drawn(a.F, out double x, out _, out double z); near = Math.Min(near, TerraMath.JsHypot(x - board[0], z - board[2])); }
                }
                if (feast.St == "cake") { if (feast.U < BirthdayFeast.BLOWS - .3) burnt = Math.Max(burnt, feast.Flames.Count); else if (feast.U > BirthdayFeast.BLOWS + 1.5) dark |= feast.Flames.Count == 0; } plates = Math.Max(plates, feast.Plates.N);
            }
            CollectionAssert.AreEqual(new[] { "go", "gifts", "ring", "cake", "slices", "bow", "after" }, seen); Assert.AreEqual(BirthdayFeast.MOST + 1, most); Assert.Less(step, .2, "nobody jumps"); Assert.Greater(near, .2, "nobody stands in the table"); Assert.Greater(dancing, 500); Assert.Greater(hands / (double)dancing, .95, "hand in hand");
            Assert.IsTrue(sang); Assert.AreEqual(6, words.Count, "the whole song"); Assert.AreEqual(BirthdayFeast.SLICES, burnt); Assert.IsTrue(dark, "they are blown out"); Assert.AreEqual(most, plates, "a slice for everybody"); CollectionAssert.AreEqual(new[] { (4, false) }, kept);
            foreach (var f in people) { Assert.IsFalse(feast.Holds(f)); Assert.IsFalse(f.Hw); Assert.AreEqual(0, f.SitY); } Assert.IsTrue(people.Contains(star)); double end = t; while (feast.St == "after" && t < end + 80) Frame(); Assert.AreEqual("off", feast.St); Frame(); Assert.IsNull(feast.Board); Assert.AreEqual(0, feast.Posts.N + feast.Table.N + feast.Flags.N);
        }

        [Test]
        public void OnALawnWhereThereIsNoHouse()
        {
            var hall = rig.sites.Hall; Gather(hall.I + 1.1, hall.J + 2.5, 7); Assert.IsTrue(feast.Begin(0, false)); Assert.IsNull(feast.House); var land = rig.land; int c = land.Idx((int)Math.Floor(feast.X), (int)Math.Floor(feast.Z)); Assert.AreEqual(0, land.Bld[c]); Assert.IsTrue(feast.Takes(c)); while (feast.St != "cake" && t < 160) Frame(); Assert.AreEqual("cake", feast.St);
        }

        // step U1216: a bush before the table or a stone on the lawn: another one is found
        [Test]
        public void TheLawnIsClearAndNothingHidesTheTable()
        {
            var land = rig.land; var hall = rig.sites.Hall; Gather(hall.I + 1.1, hall.J + 2.5, 7); (int I, int J) Where()
            {
                feast = new BirthdayFeast(rig.land, rig.lands, rig.sites, folk, null) { Home = f => null }; rig.Wire(feast, 7); foreach (var f in folk.People) { f.State = "idle"; f.Next = "idle"; f.Path = null; f.Hw = false; } Assert.IsTrue(feast.Begin(0, false)); return ((int)Math.Round(feast.X) - 1, (int)Math.Floor(feast.Z));
            }
            var first = Where(); int bush = land.Idx(first.I, first.J + 1), was = land.Obj[bush]; Assert.AreEqual(0, was); land.Obj[bush] = Flora.T_BUSH; var second = Where(); Assert.AreNotEqual(first, second); land.Obj[bush] = 0; Assert.AreEqual(first, Where());
            var stones = new Scree(land); stones.Add("boulder", new[] { -.5f, 0, -.5f, .5f, 0, -.5f, .5f, 0, .5f, -.5f, 0, .5f, 0, .6f, 0 }, new[] { 0, 4, 1, 1, 4, 2, 2, 4, 3, 3, 4, 0 }); double x = first.I + 1.09, z = first.J + .75;
            stones.Lay(0, new[] { new Scree.Stone { Kind = "boulder", X = x + TerraMath.Wdx(x, z), Y = land.StandY(x, z), Z = z + TerraMath.Wdz(x, z), Size = 1 } }); land.Scree = stones; Assert.Greater(stones.Up(x, z), .2); Assert.AreNotEqual(first, Where());
        }

        // whoever is not of it does not stand among them
        [Test]
        public void TheOthersKeepOff()
        {
            house = Built(); Gather(house.I + 1.1, house.J + 2.5, 14); Assert.IsTrue(feast.Begin(0, false)); while (feast.St != "cake" && t < 160) Frame(); Assert.AreEqual("cake", feast.St); int about = folk.People.Count(f => !feast.Holds(f) && f.State == "idle" && feast.Takes(folk.CellOf(f))); Assert.LessOrEqual(about, 1); Assert.AreEqual(14 - feast.Actors.Count, folk.People.Count(f => !feast.Holds(f)));
        }

        [Test]
        public void AChildStandsOnAFootstoolAmongChildren()
        {
            house = Built(); house.Lvl = 3; while (kids.List.Count(kids.Idle) < 2 && t < 60) { t += .05; kids.Update(.05, t); } var two = kids.List.Where(kids.Idle).ToList(); Assert.AreEqual(2, two.Count, "two children live there"); Gather(house.I + 1.1, house.J + 2.5, 6); var h = two[0];
            Assert.IsTrue(feast.Begin(h.K, true)); Assert.IsTrue(feast.StarKid); Assert.AreSame(h, feast.Star.H); Assert.AreEqual(2, feast.Actors.Count(a => a.H != null), "the other one comes"); double high = 0, from = t; while (feast.St != "slices" && t < from + 160) { Frame(); if (feast.St == "cake" && feast.U > 2) { Assert.AreEqual(1, feast.Stool.N); high = Math.Max(high, h.Hop); } }
            Assert.AreEqual("slices", feast.St); Assert.Greater(high, .08); while (feast.St != "after" && t < from + 220) Frame(); Assert.AreEqual("after", feast.St); for (int k = 0; k < 60; k++) Frame(); Assert.IsFalse(kids.List.Exists(Kids.Asked), "they go on playing");
        }

        [Test]
        public void OnTheirDayAndWhenThePlayerIsThere()
        {
            house = Built(); Gather(house.I + 1.1, house.J + 2.5, 9); var now = new DateTime(2026, 5, 14); bool there = false; feast.Calendar = new Birthdays { Clock = () => now }; feast.Ready = () => there; feast.Calendar.Give(Enumerable.Range(0, 9).Select(k => (k, false)), false); for (int k = 0; k < 60; k++) Frame(); Assert.AreEqual("off", feast.St);
            there = true; while (feast.St == "off" && t < 60) Frame(); Assert.AreNotEqual("off", feast.St); Assert.AreEqual(0, feast.Calendar.Until(feast.StarK, false)); while (feast.St != "off" && t < 300) Frame(); for (int k = 0; k < 100; k++) Frame(); Assert.AreEqual("off", feast.St, "once"); Assert.AreEqual(1, feast.Count);
        }

        // step U1214
        [Test]
        public void ThePlayerCongratulatesOnce()
        {
            house = Built(); Gather(house.I + 1.1, house.J + 2.5, 9); var told = new List<(int, bool)>(); int paper = 0; feast.Greeted += (k, kid) => told.Add((k, kid)); folk.PaperFlies += (x, y, z) => { paper++; Assert.Less(Math.Abs(x - feast.X) + Math.Abs(z - feast.Z), 1); }; Assert.IsTrue(feast.Begin(2, false));
            while (feast.St != "slices" && t < 200) { Frame(); Assert.IsFalse(feast.Greets); feast.Greet(); } Assert.IsEmpty(told); Assert.AreEqual(1, paper, "when the candles are out"); while (!feast.Greets && t < 210) Frame(); feast.Greet(); CollectionAssert.AreEqual(new[] { (2, false) }, told); Assert.AreEqual(2, paper); Assert.AreEqual(BirthdayFeast.THANKS, feast.Words);
            double high = 0; for (int k = 0; k < 30; k++) { Frame(); high = Math.Max(high, feast.Star.F.SitY); } Assert.Greater(high, .02, "for joy"); feast.Greet(); Assert.AreEqual(1, told.Count); while (feast.St == "slices" && t < 260) Frame(); Assert.AreEqual("", feast.Words);
        }
    }
}
