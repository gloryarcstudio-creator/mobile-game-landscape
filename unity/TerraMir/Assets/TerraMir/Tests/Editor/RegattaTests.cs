// Step U1257: the regatta on the player's own boat. The course leads over open water, with gates and breezes in it; a boat that is steered stays on the water whatever the finger does and never gets stuck; whoever sails through a gate goes
// faster; every boat comes in and the places are right; the neighbours are at the helm and stand ashore afterwards; the best time is kept.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class RegattaTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        static Regatta Race(SceneRig rig, int seed = 1257)
        {
            Assert.IsTrue(rig.sites.SuggestSpot("boats", out int i, out int j), "there is a place for the station"); var b = new Building { T = "boats", I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = rig.sites.YardRot(i, j) }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); var r = new Regatta(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(r, seed);
            foreach (var f in rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; } double a = Rowing.Rot0(b); Assert.IsTrue(r.Begin(b, b.I + 1 + 3.2 * Math.Sin(a), b.J + 1 + 3.2 * Math.Cos(a), new Ownboat()), "there is water for it"); return r;
        }
        static void Water(SceneRig rig, double x, double z, string what) { Assert.IsTrue(rig.sites.Navigable(rig.land.Idx((int)Math.Floor(x), (int)Math.Floor(z))), what + " at " + x.ToString("0.0") + "," + z.ToString("0.0")); }

        [Test]
        public void TheCourseHasGates()
        {
            var rig = new SceneRig(); var r = Race(rig); Assert.That(r.Long, Is.InRange(Regatta.SHORTEST * .7, Regatta.LONGEST)); Assert.Less(Seaway.Bends(r.Line), 12, "no boat can follow such bends"); Assert.That(r.Gates.Count, Is.InRange(2, Regatta.GATES)); Assert.GreaterOrEqual(r.Breezes.Count, 2); double last = 0;
            foreach (var g in r.Gates) { Assert.Greater(g.S, last + 3.9, "one after the other"); last = g.S; foreach (int s in new[] { -1, 1 }) Water(rig, g.X + Math.Cos(g.Yaw) * Regatta.HALF * s, g.Z - Math.Sin(g.Yaw) * Regatta.HALF * s, "a buoy"); } foreach (var b in r.Breezes) Water(rig, b.X, b.Z, "a breeze");
            var boats = r.All.Select(q => q.Craft).ToList(); Assert.AreEqual(3, boats.Select(c => c.Name).Distinct().Count(), "every boat has a name of its own"); Assert.AreNotEqual(boats[0].Hue, boats[1].Hue); Assert.AreNotEqual(boats[0].Hue, boats[2].Hue); for (int k = 1; k < 3; k++) Assert.Greater(Hyp(r.All[k].Bx - r.Me.Bx, r.All[k].Bz - r.Me.Bz), .8, "side by side at the start");
        }

        [Test]
        public void EveryBoatComesIn()
        {
            var rig = new SceneRig(); var r = Race(rig); var at = r.All.Select(q => q.F).ToList(); Assert.IsNotNull(at[1], "a neighbour steers"); Assert.IsNotNull(at[2]); var heard = new List<string>(); r.Heard = heard.Add; r.Auto = true; double t = 0, most = 0, near = 9; int lost = 0;
            while (!r.Over && t < 200)
            {
                t += .05; r.Update(.05, t); foreach (var q in r.All) { Water(rig, q.Helm.X, q.Helm.Z, q.Craft.Name); most = Math.Max(most, q.Helm.V); if (q.F == null) continue; Assert.IsTrue(r.Holds(q.F)); Assert.Less(Hyp(q.F.X - q.Bx, q.F.Z - q.Bz), .6, "in the boat"); } if (r.Sailing) { near = Math.Min(near, Hyp(r.All[1].Helm.X - r.All[2].Helm.X, r.All[1].Helm.Z - r.All[2].Helm.Z)); if (Hyp(r.Point(r.Me.S)[0] - r.Me.Helm.X, r.Point(r.Me.S)[1] - r.Me.Helm.Z) > 2.5) lost++; }
            }
            TestContext.WriteLine("long {0:0.0}, {1:0.0} s, gates {2} of {3}, place {4}, fastest {5:0.00}, rivals {6:0.0} {7:0.0}, nearest {8:0.00}", r.Long, r.Clock, r.Passed, r.Gates.Count, r.Place(r.Me), most, r.All[1].S, r.All[2].S, near); Assert.IsTrue(r.Over, "home after " + t); Assert.AreEqual(0, lost, "on the course"); Assert.GreaterOrEqual(r.Passed, r.Gates.Count - 1); Assert.That(r.Clock, Is.InRange(18, 110)); Assert.Greater(near, .5, "the two do not sail through each other");
            CollectionAssert.IsSubsetOf(new[] { "count", "start", "gate" }, heard); Assert.AreEqual(1, r.Book.Races); Assert.AreEqual(r.Clock, r.Book.Best, 1e-9); double over = t; while (t < over + 30) { t += .05; r.Update(.05, t); } Assert.AreEqual(3, r.All.Count(q => q.Fin > 0), "the others are in as well"); CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, r.All.Select(q => r.Place(q))); foreach (var q in r.All) Assert.Less(q.Helm.V, .1, "at rest");
            r.End(); foreach (var f in at) { if (f == null) continue; Assert.IsFalse(r.Holds(f)); Assert.IsTrue(rig.folk.Walkable(rig.folk.CellOf(f)), "ashore"); Assert.AreEqual(0, f.SitY); Assert.IsFalse(f.Set); } foreach (var p in r.Parts) Assert.AreEqual(0, p.N, p.Mesh);
        }

        // the finger says nonsense: now here, now there, now against the shore
        [Test]
        public void TheBoatStaysOnTheWaterAndGoesOn()
        {
            var rig = new SceneRig(); var r = Race(rig); var rnd = new Random(3); double t = 0, still = 0, worst = 0; double? x = null, z = null; while (t < 240 && !r.Over) { t += .05; if (rnd.NextDouble() < .02) { double a = rnd.NextDouble() * 6.28, l = 1 + 6 * rnd.NextDouble(); x = r.Me.Bx + l * Math.Cos(a); z = r.Me.Bz + l * Math.Sin(a); if (rnd.Next(5) == 0) x = z = null; } r.Steer(x, z); double bx = r.Me.Helm.X, bz = r.Me.Helm.Z; r.Update(.05, t); Water(rig, r.Me.Helm.X, r.Me.Helm.Z, "the boat"); Assert.Less(Hyp(r.Me.Helm.X - bx, r.Me.Helm.Z - bz), .14, "no leap"); still = r.Sailing && r.Me.Helm.V < .15 ? still + .05 : 0; worst = Math.Max(worst, still); } Assert.Less(worst, 4, "it gets off again");
        }

        // the camera stays over the ground and behind the boat, and comes round to the bows when it is over
        [Test]
        public void OneLooksOverTheStern()
        {
            var rig = new SceneRig(); var r = Race(rig); r.Auto = true; var g = new float[8]; double t = 0, over = 0; while (over < 6 && t < 220) { t += .05; r.Update(.05, t); r.Eye(.05, g); if (r.Over) over += .05; double c = Math.Cos(g[4]), ex = g[0] - g[3] * c * Math.Sin(g[5]), ey = g[1] + g[3] * Math.Sin(g[4]), ez = g[2] - g[3] * c * Math.Cos(g[5]); Assert.Less(Hyp(g[0] - r.Me.Bx, g[2] - r.Me.Bz), 1.4); Assert.That(g[4], Is.InRange(.2, 1.2)); Assert.Greater(g[7], 1); if (ex > 1 && ez > 1 && ex < rig.land.W - 1 && ez < rig.land.H - 1) Assert.Greater(ey, rig.land.StandY(ex, ez) - .4, "not in the ground"); if (r.Sailing && r.Clock > 3) Assert.Less(Math.Abs(Helm.Wrap(g[5] - r.Me.Helm.Yaw)), 1.5); } Assert.Greater(Math.Abs(Helm.Wrap(g[5] - r.Me.Helm.Yaw)), 2, "from before");
        }

        [Test]
        public void AGateGivesAGust()
        {
            bool free(double x, double z) => true; var a = new Helm(); var b = new Helm { Boost = 1.5 }; for (int k = 0; k < 40; k++) { a.Sail(.05, 1.2, .5, free); b.Sail(.05, 1.2, .5, free); } Assert.Greater(b.V, a.V + .15); Assert.Greater(b.Z, a.Z + .3); for (int k = 0; k < 200; k++) b.Sail(.05, 1.2, .5, free); Assert.AreEqual(a.V, b.V, .25); var c = new Helm { Goal = 1.5 }; for (int k = 0; k < 80; k++) c.Sail(.05, 1.2, .5, free); Assert.AreEqual(1.5, c.Yaw, .05, "it comes round"); Assert.Greater(Helm.Pull(1.6), Helm.Pull(.2), "against the wind it is slow"); Assert.Greater(Helm.Pull(.0), .7);
        }

        [Test]
        public void TheBestTimeIsKept()
        {
            var b = new Racebook(); Assert.IsTrue(b.Add(2, 61.24, 50)); Assert.IsFalse(b.Add(1, 70, 50)); Assert.IsTrue(b.Add(1, 55.5, 50.5)); var c = Racebook.From(b.Saved); Assert.AreEqual(3, c.Races); Assert.AreEqual(2, c.Wins); Assert.AreEqual(55.5, c.Best, .01); foreach (string s in new[] { null, "", "x", "1,2,3,4", "-1,-1,0,0", "1,0" }) Assert.AreEqual(0, Racebook.From(s).Races, s); Assert.IsTrue(c.Add(3, 80, 66), "another course"); Assert.AreEqual(80, c.Best, .01); Assert.AreEqual("1:02", Racebook.Clock(61.7)); Assert.AreEqual("0:09", Racebook.Clock(9.2));
        }
    }
}
