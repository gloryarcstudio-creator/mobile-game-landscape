// Free residents come up to each other to talk (step U694, Core/Meetings).
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class MeetingsTests
    {
        static Meetings Rig(out SceneRig rig, out Folk.Person a, out Folk.Person b)
        {
            rig = new SceneRig(); rig.folk.Zones = true; a = new Folk.Person { X = 14.5, Z = 13.5 }; b = new Folk.Person { X = 17.5, Z = 13.5 }; rig.folk.People.Clear(); foreach (var f in new[] { a, b }) { f.Y = rig.land.StandY(f.X, f.Z); rig.folk.People.Add(f); }
            var m = new Meetings(rig.folk); rig.folk.Meet = m.Stay; return m;
        }

        [Test]
        public void OneWalksUpAndBothStay()
        {
            var m = Rig(out var rig, out var a, out var b); b.Wait = .5; Assert.IsFalse(m.Come(a), "the first time only its hour is set"); m.Update(21); Assert.IsTrue(m.Come(a)); Assert.AreEqual("walk", a.State); Assert.Greater(b.Wait, Meetings.STAY, "the other waits for it");
            var say = new Doings(rig.land, rig.sites, rig.folk, null); Assert.AreEqual("идёт поболтать с соседом", say.Now(a)); int k = 0; for (; k < 200 && a.State == "walk"; k++) rig.folk.Update(.05, k * .05);
            Assert.AreEqual("idle", a.State); Assert.AreEqual(rig.folk.CellOf(b), rig.folk.CellOf(a)); Assert.GreaterOrEqual(a.Wait, Meetings.STAY - .1); Assert.Greater(b.Wait, 3); Assert.AreEqual(1, m.Met);
            var man = new Manners(); for (int q = 0; q < 60; q++) man.Update(.05, q * .05, rig.folk.People, i => true, null, 0); Assert.AreEqual("беседует с соседями", say.Now(a)); Assert.AreEqual("беседует с соседями", say.Now(b));
            b.X += 5; man.Update(.05, 9, rig.folk.People, i => true, null, 0); Assert.AreEqual("гуляет и ждёт дел", say.Now(a)); Assert.AreEqual(1, m.Stay(a), "the other has left"); m.Update(5); Assert.IsFalse(m.Come(a), "not again at once");
        }

        [Test]
        public void NotInTheRainNorToTheBusy()
        {
            var m = Rig(out var rig, out var a, out var b); m.Come(a); m.Update(21); m.Rain = () => true; Assert.IsFalse(m.Come(a)); m.Rain = () => false; b.Rest = true; Assert.IsFalse(m.Come(a)); b.Rest = false; m.Update(11); b.Role = rig.sites.List[0]; Assert.IsFalse(m.Come(a));
            b.Role = null; m.Update(11); b.X = 14.5 + Meetings.FAR + 1; Assert.IsFalse(m.Come(a)); b.X = 17.5; m.Update(11); Assert.IsTrue(m.Come(a));
        }

        [Test]
        public void NoCrowdGathers()
        {
            var m = Rig(out var rig, out var a, out var b); for (int k = 0; k < Meetings.MOST; k++) rig.folk.People.Add(new Folk.Person { X = b.X, Z = b.Z, Y = b.Y }); m.Come(a); m.Update(21); Assert.IsFalse(m.Come(a)); rig.folk.People.RemoveAt(4); m.Update(11); Assert.IsTrue(m.Come(a));
        }

        [Test]
        public void WorkCallsThemAway()
        {
            var m = Rig(out var rig, out var a, out var b); a.X = b.X; m.Come(a); m.Update(21); Assert.IsTrue(m.Come(a)); Assert.GreaterOrEqual(a.Wait, Meetings.STAY); Assert.GreaterOrEqual(b.Wait, Meetings.STAY); Assert.AreEqual("idle", a.State); rig.folk.Wake(); Assert.Less(a.Wait, .2);
            m.Work = () => true; m.Update(61); b.Wait = 0; Assert.IsTrue(m.Come(a)); Assert.LessOrEqual(a.Wait, (Meetings.STAY + Meetings.MORE) / 2);
        }
    }
}
