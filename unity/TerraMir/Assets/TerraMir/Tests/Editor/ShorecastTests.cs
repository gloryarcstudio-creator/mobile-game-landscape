// Step U1233: fishing from the shore. By the fishers' hut somebody stands at the water's edge and casts, somebody else sits beside them on a log; what is caught goes into the same log as from the boat, and afterwards both go their ways.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ShorecastTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        sealed class Shore
        {
            public readonly SceneRig Rig = new SceneRig(); public readonly Shorecast C; public readonly Building Hut; public double T;
            public Shore()
            {
                Assert.IsTrue(Rig.sites.SuggestSpot(Shorecast.KIND, out int i, out int j)); Hut = new Building { T = Shorecast.KIND, I = i, J = j, Done = true, Prog = 1, Lvl = 1 }; Rig.sites.List.Add(Hut); Rig.sites.IndexBuildings(); C = new Shorecast(Rig.land, Rig.lands, Rig.sites, Rig.folk); Rig.Wire(C, 1233);
                foreach (var f in Rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; }
            }
            public void Go(double s) { for (double q = 0; q < s; q += .05) { T += .05; C.Update(.05, T); } }
            public void To(Angling.Bout b, double most = 20) { double from = T; while (C.Fishing != b && T - from < most) Go(.05); Assert.AreEqual(b, C.Fishing); }
            // the cell under a drawn point
            public int Cell(double x, double z) { double u = x, w = z; for (int n = 0; n < 4; n++) { double a = x - TerraMath.Wdx(u, w), b = z - TerraMath.Wdz(u, w); u = a; w = b; } return Rig.land.Idx((int)Math.Floor(u), (int)Math.Floor(w)); }
        }
        static double[] Of(Shorecast c, string mesh) { var p = c.Parts.First(q => q.Mesh == mesh); return p.N == 0 ? null : p.M[0]; }

        [Test]
        public void TwoOfThemAtTheWatersEdge()
        {
            var o = new Shore(); var c = o.C; Assert.IsTrue(c.Can(o.Hut)); Assert.IsFalse(c.Crewed); Assert.IsTrue(c.Begin(o.Hut)); Assert.AreEqual(2, c.Guests.Count); o.To(Angling.Bout.Wait, 6); o.Go(1); var who = c.Angler; Assert.AreSame(c.Guests[0], who); var other = c.Guests[1];
            foreach (var f in c.Guests) { int at = o.Cell(f.X, f.Z); Assert.IsFalse(o.Rig.sites.Navigable(at), "on dry land"); Assert.AreEqual(0, o.Rig.land.Bld[at]); Assert.AreEqual(0, o.Rig.land.Obj[at]); Assert.Less(Hyp(f.X - o.Hut.I - 1, f.Z - o.Hut.J - 1), 17, "by the hut"); StringAssert.Contains("рыб", c.Says(f)); Assert.IsTrue(c.Holds(f)); }
            Assert.That(Hyp(who.X - other.X, who.Z - other.Z), Is.InRange(.3, .6)); var cork = Of(c, "own_fsh_cork"); Assert.IsTrue(o.Rig.sites.Navigable(o.Cell(cork[12], cork[14])), "the float lies on the water"); Assert.That(Hyp(cork[12] - who.X, cork[14] - who.Z), Is.InRange(.7, 1.7)); Assert.AreEqual(LandShape.WATER, cork[13], .12);
            var log = Of(c, "rs_uha_seat"); Assert.Less(Hyp(log[12] - other.X, log[14] - other.Z), .08, "on the log"); Assert.AreEqual(log[13] + .084, other.Y, .05); foreach (string thing in new[] { "rs_fkl_basket", "own_hw_kitten" }) { var m = Of(c, thing); Assert.Less(Hyp(m[12] - who.X, m[14] - who.Z), .6, thing); Assert.IsFalse(o.Rig.sites.Navigable(o.Cell(m[12], m[14])), thing); }
            c.Grasp(who, out var right, out var left); Assert.IsTrue(right.HasValue && left.HasValue); foreach (var h in new[] { right.Value, left.Value }) Assert.Less(Math.Sqrt(Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z), Grips.REACH + .03, "in reach");
            double x = who.X, z = who.Z; c.Can(o.Hut); c.Can(new Building { T = Shorecast.KIND, I = 10, J = 14, Done = true }); o.Go(.5); Assert.AreEqual(x, who.X, .02, "who asks about a place does not move them"); Assert.AreEqual(z, who.Z, .02);
        }

        [Test]
        public void TheCatchIsShownAndKept()
        {
            var o = new Shore(); var c = o.C; Assert.IsTrue(c.Begin(o.Hut)); c.Lure(5); o.To(Angling.Bout.Bite, 20); Assert.AreEqual(5, c.Fish); o.Go(.3); c.Strike(); o.To(Angling.Bout.Show, 4); o.Go(1.2); StringAssert.Contains(Catch.KINDS[5].Name, c.Headline()); var m = Of(c, "own_fsh_5"); Assert.Less(Hyp(m[12] - c.Angler.X, m[14] - c.Angler.Z), .5); Assert.AreEqual(1, c.Log.Times[5]); c.Again(); o.To(Angling.Bout.Wait, 5);
        }

        [Test]
        public void AfterwardsTheyGoTheirWays()
        {
            var o = new Shore(); var c = o.C; Assert.IsTrue(c.Begin(o.Hut)); o.Go(3); var two = c.Guests.ToArray(); c.End(); Assert.IsFalse(c.On); Assert.IsFalse(c.Crewed); Assert.AreEqual(Angling.Bout.None, c.Fishing); foreach (var p in c.Parts) Assert.AreEqual(0, p.N, p.Mesh);
            foreach (var f in two) { Assert.AreEqual("idle", f.State); Assert.Less(f.Wait, 3); Assert.IsFalse(f.Set); Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsFalse(c.Holds(f)); Assert.IsTrue(o.Rig.folk.Walkable(o.Rig.land.Idx((int)Math.Floor(f.X), (int)Math.Floor(f.Z))), "on ground they can walk on"); }
            Assert.IsTrue(c.Begin(o.Hut), "and can be asked again"); o.Hut.Done = false; o.Go(.1); Assert.IsFalse(c.On, "no hut, no fishing"); Assert.IsFalse(c.Can(o.Hut)); Assert.IsFalse(c.Begin(o.Hut)); Assert.IsFalse(c.Can(null)); Assert.IsFalse(c.Can(new Building { T = "house", I = 12, J = 12, Done = true }));
        }

        [Test]
        public void TheFisherOfTheHutComesFirst()
        {
            var o = new Shore(); var c = o.C; var all = o.Rig.folk.People; foreach (var f in all) { f.Role = o.Rig.sites.Hall; f.State = "walk"; } Assert.IsFalse(c.Begin(o.Hut), "everybody is at work"); Assert.IsTrue(c.Can(o.Hut), "but there is a place");
            var own = all[3]; own.Role = o.Hut; own.State = "work"; own.JobKind = "fish"; own.JobC = o.Rig.land.Idx(12, 12); own.Load = true; Assert.IsFalse(c.Begin(o.Hut), "not with full hands"); own.Load = false; Assert.IsTrue(c.Begin(o.Hut)); Assert.AreEqual(1, c.Guests.Count); Assert.AreSame(own, c.Angler); Assert.IsNull(own.JobKind, "the work is laid down"); Assert.AreSame(o.Hut, own.Role); o.To(Angling.Bout.Wait, 6); Assert.IsNull(Of(c, "rs_uha_seat"), "no log for nobody");
            c.End(); all[1].State = "idle"; all[1].JobKind = null; Assert.IsTrue(c.Begin(o.Hut)); CollectionAssert.AreEqual(new[] { own, all[1] }, c.Guests); c.End(); own.JobKind = "build"; Assert.IsTrue(c.Begin(o.Hut)); Assert.AreSame(all[1], c.Angler, "a site is not left"); Assert.AreEqual("build", own.JobKind);
        }

        [Test]
        public void ALanternInTheEvening()
        {
            var o = new Shore(); var c = o.C; double eve = 0; c.Eve = () => eve; Assert.IsTrue(c.Begin(o.Hut)); o.Go(1); Assert.IsNull(Of(c, "own_stl_lamp")); eve = .9; o.Go(.2); var lamp = Of(c, "own_stl_lamp"); Assert.IsNotNull(lamp); Assert.IsNotNull(Of(c, "rs_wm_core")); Assert.IsFalse(o.Rig.sites.Navigable(o.Cell(lamp[12], lamp[14])));
        }
    }
}
