// Step U1231: the trip under sail. The way is a round over open water without corners, clear of the shores; the guests sit in the boat and stand by the station afterwards; each place is told of once, on the side where it
// is; the boat can be stopped, and lets another one pass.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CruiseTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        static Building Station(SceneRig rig)
        {
            Assert.IsTrue(rig.sites.SuggestSpot(Cruise.KIND, out int i, out int j), "there is a place for the station"); var b = new Building { T = Cruise.KIND, I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = rig.sites.YardRot(i, j) }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); return b;
        }
        static Cruise Trip(SceneRig rig) { var c = new Cruise(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(c, 1231); foreach (var f in rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; } return c; }

        [Test]
        public void TheWayIsARound()
        {
            var rig = new SceneRig(); var b = Station(rig); var c = Trip(rig); Assert.IsTrue(c.Begin(b)); Assert.IsTrue(c.On); var line = c.Line; Assert.That(c.Long, Is.InRange(18, 170), "cells"); Assert.Less(Hyp(line[0][0] - line[line.Count - 1][0], line[0][1] - line[line.Count - 1][1]), .4, "it comes home"); Assert.Less(Hyp(line[0][0] - b.I - 1, line[0][1] - b.J - 1), 11, "it begins at the station");
            for (int k = 0; k < line.Count; k++)
            {
                for (int a = 0; a < 8; a++) { int q = rig.land.Idx((int)Math.Floor(line[k][0] + .35 * Math.Cos(a * Math.PI / 4)), (int)Math.Floor(line[k][1] + .35 * Math.Sin(a * Math.PI / 4))); Assert.IsTrue(rig.sites.Navigable(q), "water at " + line[k][0].ToString("0.0") + "," + line[k][1].ToString("0.0")); }
                if (k > 0) Assert.Less(Hyp(line[k][0] - line[k - 1][0], line[k][1] - line[k - 1][1]), Seaway.STEP * 1.05); if (k < 1 || k + 1 >= line.Count) continue; double ax = line[k][0] - line[k - 1][0], az = line[k][1] - line[k - 1][1], bx = line[k + 1][0] - line[k][0], bz = line[k + 1][1] - line[k][1]; if (Hyp(ax, az) > .2 && Hyp(bx, bz) > .2 && k % 7 == 0) Assert.Greater(ax * bx + az * bz, -.063, "a turn");
            }
        }

        [Test]
        public void TheGuestsSitInTheBoatAndComeAshore()
        {
            var rig = new SceneRig(); var b = Station(rig); var c = Trip(rig); Assert.IsTrue(c.Begin(b)); Assert.That(c.Guests.Count, Is.InRange(1, Cruise.SEATS)); var who = c.Guests.ToList(); double t = 0; int sights = c.Sights.Count, told = 0; Cruise.Sight last = null; var had = new List<string>();
            while (!c.Over && t < 400)
            {
                t += .05; c.Update(.05, t); foreach (var f in who) { Assert.IsTrue(c.Holds(f)); Assert.Less(Hyp(f.X - c.Bx, f.Z - c.Bz), .45, "in the boat"); Assert.AreEqual(c.By + .075, rig.land.StandY(f.X, f.Z) + f.SitY, .04, "on the bench"); }
                if (c.Now != null && c.Now != last) { told++; last = c.Now; had.Add(c.Now.Key + c.Now.X); Assert.Less(Hyp(c.Now.X - c.Bx, c.Now.Z - c.Bz), Cruise.WITHIN + 3.5, c.Now.Name); if (c.Guests.Count > 0) Assert.IsNotNull(c.Teller); }
            }
            Assert.IsTrue(c.Over, "home again after " + t); Assert.AreEqual(sights, told); CollectionAssert.AllItemsAreUnique(had); c.End(); Assert.AreEqual("off", c.St); Assert.AreEqual(0, c.Guests.Count); foreach (var f in who) { Assert.IsFalse(c.Holds(f)); Assert.IsTrue(rig.folk.Walkable(rig.folk.CellOf(f)), "ashore"); Assert.AreEqual(0, f.SitY); Assert.IsFalse(f.Set); Assert.Less(Hyp(f.X - b.I - 1, f.Z - b.J - 1), 60); } foreach (var p in c.Parts) Assert.AreEqual(0, p.N, p.Mesh);
        }

        [Test]
        public void ItStopsAndLetsOthersPass()
        {
            var rig = new SceneRig(); var c = Trip(rig); Assert.IsTrue(c.Begin(Station(rig))); double t = 0; void Go(double s) { for (double q = 0; q < s; q += .05) { t += .05; c.Update(.05, t); } } Go(4); double at = c.S; Assert.Greater(at, .8); c.Halts = true; Go(3); at = c.S; Go(3); Assert.AreEqual(at, c.S, .03, "it lies still"); c.Halts = false; Go(3); Assert.Greater(c.S, at + .6);
            c.Before = (x, z) => true; Go(3); Assert.IsTrue(c.Waits); at = c.S; Go(2); Assert.AreEqual(at, c.S, .05, "another boat goes first"); Go(8); Assert.Greater(c.S, at + .5, "but not for ever");
        }

        [Test]
        public void ItIsToldInOneBreath()
        {
            foreach (string kind in Construction.Kinds.Keys) if (Cruise.Tells(kind)) { string says = Cruise.Tale(kind); Assert.That(says.Length, Is.InRange(20, 84), says); Assert.IsTrue(says.EndsWith(".") || says.EndsWith("!"), says); StringAssert.DoesNotContain("—", says); }
            Assert.IsTrue(Cruise.Tells("light")); Assert.IsFalse(Cruise.Tells(Cruise.KIND)); for (int k = 1; k < Voyage.LANDS.Length; k++) Assert.That(Cruise.Shores(k).Length, Is.InRange(20, 84)); Assert.AreEqual("Прокатиться под парусом", Peeks.Line(Cruise.KIND));
        }

        [Test]
        public void WithoutTheSeaThereIsNoTrip()
        {
            var rig = new SceneRig(); var c = Trip(rig); var inland = new Building { T = Cruise.KIND, I = 14, J = 12, Done = true, Prog = 1, Lvl = 1 }; int far = 0; for (int j = -9; j < 11; j++) for (int i = -9; i < 11; i++) { int x = inland.I + i, z = inland.J + j; if (rig.land.Inb(x, z)) { rig.land.Heights[rig.land.Idx(x, z)] = Math.Max((byte)3, rig.land.Heights[rig.land.Idx(x, z)]); far++; } }
            Assert.Greater(far, 100); Assert.IsFalse(c.Can(inland)); Assert.IsFalse(c.Begin(inland)); Assert.IsFalse(c.On); Assert.AreEqual(0, c.Guests.Count); Assert.IsFalse(c.Can(null));
        }
    }
}
