// Step U1261: the ships that were built on the slip come back to have a look at their yard (Core/Homecoming).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HomecomingTests
    {
        static Homecoming Bay(SceneRig rig, out Building b, params string[] log)
        {
            rig.land.ArtRevision = 455; for (int k = 1; k < rig.lands.Open.Length; k++) rig.lands.Open[k] = true; Assert.IsTrue(rig.sites.SuggestSpot("shipyard", out int i, out int j), "there is a place for the yard"); b = new Building { T = "shipyard", I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = rig.sites.YardRot(i, j) }; rig.sites.List.Add(b); rig.sites.IndexBuildings();
            var book = new Shipbook(); book.Log.AddRange(log); book.Gone = log.Length; var s = new Homecoming(rig.land, rig.lands, rig.sites, rig.folk) { Book = () => book }; rig.Wire(s, 1261); return s;
        }
        static void Runs(Homecoming s, double seconds, Func<bool> till = null) { for (double t = 0; t < seconds && (till == null || !till()); t += .05) s.Update(.05, t); }
        static bool Watery(SceneRig rig, double x, double z) { TerraMath.Unwarp(x, z, out double u, out double v); int i = (int)Math.Floor(u), j = (int)Math.Floor(v); return !rig.land.Inb(i, j) || rig.sites.Navigable(rig.land.Idx(i, j)); }

        [Test]
        public void NobodyComesBeforeAShipHasLeft()
        {
            var rig = new SceneRig(); var s = Bay(rig, out _); Runs(s, Homecoming.FIRST + 90); Assert.IsFalse(s.On); Assert.IsFalse(s.Comes1()); StringAssert.Contains("no ship", s.Why); Assert.IsFalse(s.Here(out _, out _)); Assert.IsFalse(s.Bids());
        }

        [Test]
        public void ItSailsInLiesNearItsYardAndSailsAway()
        {
            var rig = new SceneRig(); var s = Bay(rig, out var b, "5.3.2"); Runs(s, Homecoming.FIRST + 1); Assert.AreEqual("come", s.St, s.Why); Assert.AreEqual((5, 3, 2), (s.Ship.Name, s.Ship.Side, s.Ship.Band), "in its own colours"); var states = new List<string>(); double x0 = double.NaN, z0 = 0, yaw0 = 0, near = 99; var told = new List<string>(); s.Toast += (m, secs) => told.Add(m);
            Runs(s, 600, () =>
            {
                if (states.Count == 0 || states[states.Count - 1] != s.St) states.Add(s.St); if (!s.Here(out double x, out double z)) return true; Assert.IsTrue(Watery(rig, x, z), "over the water at " + x + "," + z); foreach (double w in new[] { -.05, 1.4 }) { var p = s.Of(0, 0, w); if (s.St == "lies") Assert.IsTrue(Watery(rig, p[0], p[2]), "bow and stern too"); }
                if (!double.IsNaN(x0)) { Assert.Less(Math.Abs(x - x0) + Math.Abs(z - z0), .10, "without a leap, " + s.St); Assert.Less(Math.Abs(Math.IEEERemainder(s.Yaw - yaw0, 2 * Math.PI)), .08, "nor turns at once, " + s.St + " " + s.T); } x0 = x; z0 = z; yaw0 = s.Yaw; if (s.St == "lies") near = Math.Min(near, Math.Sqrt(Math.Pow(x - b.I - 1, 2) + Math.Pow(z - b.J - 1, 2))); return false;
            });
            CollectionAssert.AreEqual(new[] { "come", "lies", "goes", "off" }, states); Assert.Less(near, 13, "near the yard"); Assert.Greater(near, 2.5, "not on the quay"); Assert.AreEqual(1, told.Count, "it is told once"); StringAssert.Contains(s.Ship.Called, told[0]); Assert.Greater(s.Cool, Homecoming.EACH - 1, "the next one comes much later"); TerraMath.Unwarp(x0, z0, out double eu, out double ev); Assert.IsTrue(eu < 1 || ev < 1 || eu > rig.land.W - 1 || ev > rig.land.H - 1, "where the map ends: " + eu + "," + ev);
        }

        [Test]
        public void ItStaysWhileOneLooksAndLeavesWithAGoodJourney()
        {
            var rig = new SceneRig(); var s = Bay(rig, out _, "1.0.0"); Assert.IsTrue(s.Comes1(), s.Why); Assert.IsFalse(s.Comes1(), "not two at once"); s.Watched = true; Runs(s, 400, () => s.St == "lies"); Runs(s, Homecoming.LIES + 40); Assert.AreEqual("lies", s.St, "somebody looks at it"); Assert.IsTrue(s.Bids()); Assert.IsFalse(s.Bids(), "once"); Assert.IsTrue(s.Bidden); Runs(s, 20, () => s.St == "goes"); Assert.AreEqual("goes", s.St);
        }

        [Test]
        public void TheSameOneDoesNotComeTwiceInARowNorTheOneThatLeaves()
        {
            var rig = new SceneRig(); var s = Bay(rig, out _, "1.0.0", "2.1.1", "3.2.2"); string was = ""; for (int k = 0; k < 4; k++) { Assert.IsTrue(s.Comes1(), s.Why); Assert.AreNotEqual(was, s.Ship.Called); was = s.Ship.Called; s.Watched = false; Runs(s, 300, () => s.St == "lies"); s.Bids(); Runs(s, 300, () => !s.On); Assert.IsFalse(s.On); }
            s.Leaves = () => true; for (int k = 0; k < 3; k++) { Assert.IsTrue(s.Comes1(), s.Why); Assert.AreNotEqual(3, s.Ship.Name, "it sails away just now"); Runs(s, 300, () => s.St == "lies"); s.Bids(); Runs(s, 300, () => !s.On); } var alone = Bay(new SceneRig(), out _, "3.2.2"); alone.Leaves = () => true; Assert.IsFalse(alone.Comes1());
        }

        [Test]
        public void ItKeepsClearOfTheOthers()
        {
            var rig = new SceneRig(); var s = Bay(rig, out _, "1.0.0"); Assert.IsTrue(s.Comes1()); Runs(s, 300, () => s.St == "lies"); s.Here(out double x, out double z);
            var two = new SceneRig(); var r = Bay(two, out _, "1.0.0"); r.Posts = () => new List<double[]> { new[] { x, z, .72 } }; Assert.IsTrue(r.Comes1(), r.Why); double least = 99; Runs(r, 300, () => { foreach (double w in new[] { 0, .7, 1.35 }) { var p = r.Of(0, 0, w); least = Math.Min(least, Math.Sqrt(Math.Pow(p[0] - x, 2) + Math.Pow(p[2] - z, 2))); } return r.St == "goes"; }); Assert.Greater(least, .60, "not over what lies there");
            bool there = true; var three = new SceneRig(); var q = Bay(three, out _, "1.0.0"); q.Before = (a, b) => there; Assert.IsTrue(q.Comes1()); Runs(q, 4); q.Here(out double x0, out double z0); Runs(q, 2); q.Here(out double x1, out double z1); Assert.Less(Math.Abs(x1 - x0) + Math.Abs(z1 - z0), .05, "it waits"); Runs(q, 12); q.Here(out x1, out z1); Assert.Greater(Math.Abs(x1 - x0) + Math.Abs(z1 - z0), .5, "but not for ever");
        }

        [Test]
        public void ItLeavesTheWaterToARaceAndLiesInNobodysWay()
        {
            var rig = new SceneRig(); var s = Bay(rig, out _, "1.0.0"); bool busy = true; s.Busy = () => busy; Runs(s, Homecoming.FIRST + 30); Assert.IsFalse(s.On, "the water is not free"); busy = false; Runs(s, 1); Assert.AreEqual("come", s.St); Assert.IsFalse(s.Lies(out _, out _)); Runs(s, 300, () => s.St == "lies"); Assert.IsTrue(s.Lies(out double x, out double z)); s.Here(out double wx, out double wz); Assert.Less(Math.Abs(x + TerraMath.Wdx(x, z) - wx) + Math.Abs(z + TerraMath.Wdz(x, z) - wz), .35);
            s.Cool = 1; s.Vanish(); Assert.IsFalse(s.On); Assert.IsFalse(s.Here(out _, out _)); Runs(s, 60); Assert.IsFalse(s.On, "not at once again");
        }

        [Test]
        public void EveryCargoHasItsTales()
        {
            Assert.AreEqual(Homecoming.TALES.Length, Herds.CARGOES); var all = Homecoming.TALES.SelectMany(t => t).ToList(); CollectionAssert.AllItemsAreUnique(all); foreach (var t in all) { Assert.LessOrEqual(t.Length, 78, t); StringAssert.EndsWith(".", t); }
            for (int k = 0; k < Herds.CARGOES; k++) { Assert.GreaterOrEqual(Homecoming.TALES[k].Length, 3); var m = Rooms.Sample("own_sr_" + k); Assert.IsNotNull(m, "cargo " + k); }
            var rig = new SceneRig(); var s = Bay(rig, out _, "4.4.1"); s.Comes1(); string first = s.Says; s.Next1(); Assert.AreNotEqual(first, s.Says); for (int k = 1; k < Homecoming.TALES[s.Cargo1].Length; k++) s.Next1(); Assert.AreEqual(first, s.Says, "round and round");
        }
    }
}
