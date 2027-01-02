// Step U1232: fishing from the boat. Somebody stands up in the boat that lies still and casts to where there is water; who strikes while the float is under gets a fish, who strikes before or waits too long does not; a fish
// hangs by its snout on the line and goes back; the log keeps the longest of each kind.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class AnglingTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        sealed class Outing
        {
            public readonly SceneRig Rig = new SceneRig(); public readonly Cruise C; public double T;
            public Outing(double at = 9)
            {
                Assert.IsTrue(Rig.sites.SuggestSpot(Cruise.KIND, out int i, out int j)); var b = new Building { T = Cruise.KIND, I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = Rig.sites.YardRot(i, j) }; Rig.sites.List.Add(b); Rig.sites.IndexBuildings(); C = new Cruise(Rig.land, Rig.lands, Rig.sites, Rig.folk); Rig.Wire(C, 1232);
                foreach (var f in Rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; } Assert.IsTrue(C.Begin(b)); C.Skip(at); Go(.5);
            }
            public void Step() { T += .05; C.Update(.05, T); }
            public void Go(double s) { for (double q = 0; q < s; q += .05) Step(); }
            public void To(Cruise.Bout b, double most = 20) { double from = T; while (C.Fishing != b && T - from < most) Step(); Assert.AreEqual(b, C.Fishing); }
        }
        static double[] Of(Cruise c, string mesh) { var p = c.Parts.First(q => q.Mesh == mesh); return p.N == 0 ? null : p.M[0]; }

        [Test]
        public void SomebodyStandsUpAndCasts()
        {
            var o = new Outing(); var c = o.C; Assert.IsTrue(c.Crewed); Assert.IsTrue(c.Angle()); Assert.IsFalse(c.Angle(), "one at a time"); var who = c.Angler; Assert.IsNotNull(who); CollectionAssert.Contains(c.Guests, who); o.To(Cruise.Bout.Wait, 6); double s = c.S; Assert.Less(c.V, .2, "the boat lies still"); o.Go(1); Assert.AreEqual(s, c.S, .1);
            Assert.Less(Hyp(who.X - c.Bx, who.Z - c.Bz), .35, "in the boat"); Assert.AreEqual(c.By + .066, who.Y, .03, "on its floor"); var cork = Of(c, "own_fsh_cork"); Assert.IsNotNull(cork); int cell = o.Rig.land.Idx((int)Math.Floor(cork[12] - TerraMath.Wdx(cork[12], cork[14])), (int)Math.Floor(cork[14] - TerraMath.Wdz(cork[12], cork[14]))); Assert.IsTrue(o.Rig.sites.Navigable(cell) || o.Rig.land.Heights[cell] < 2, "the float lies on the water"); Assert.That(Hyp(cork[12] - c.Bx, cork[14] - c.Bz), Is.InRange(.7, 1.6));
            double look = Math.Atan2(cork[12] - who.X, cork[14] - who.Z) - who.Rot; Assert.Less(Math.Abs(Math.Atan2(Math.Sin(look), Math.Cos(look))), .25, "they look at the float"); c.Grasp(who, out var right, out var left); Assert.IsTrue(right.HasValue && left.HasValue); foreach (var h in new[] { right.Value, left.Value }) Assert.Less(Math.Sqrt(Math.Pow(h.Y - Grips.ARM_Y, 2) + h.Z * h.Z), Grips.REACH + .03, "in reach"); Assert.AreEqual(6, c.Parts.First(q => q.Mesh == "own_fsh_cane").N);
            foreach (var f in c.Guests) if (f != who) Assert.AreEqual(c.By + .075, f.Y, .03, "the others sit"); c.Away(); o.Go(2); Assert.AreEqual(Cruise.Bout.None, c.Fishing); Assert.IsNull(c.Angler); Assert.IsFalse(c.Halts); Assert.Greater(c.S, s + .3, "and sail on"); Assert.AreEqual(c.By + .075, who.Y, .03, "on the bench again"); Assert.AreEqual(0, c.Parts.Where(q => q.Mesh.StartsWith("own_fsh")).Sum(q => q.N));
        }

        [Test]
        public void WhoStrikesInTimeHasAFish()
        {
            var o = new Outing(); var c = o.C; Assert.IsTrue(c.Angle()); for (int n = 0; n < 6; n++)
            {
                int bit = 0; c.Pressed = q => { if (q == Sound.Feel.Firm) bit++; }; o.To(Cruise.Bout.Bite, 14); Assert.AreEqual(1, bit, "a bite is felt (step U1282)"); c.Pressed = null; int kind = c.Fish; Assert.That(kind, Is.InRange(0, Catch.KINDS.Length - 1)); o.Go(.3); c.Strike(); Assert.AreEqual(Cruise.Bout.Pull, c.Fishing); Assert.AreEqual(n + 1, c.Caught); Assert.That(c.Cm, Is.InRange(Catch.KINDS[kind].Least, Catch.KINDS[kind].Most)); Assert.AreEqual(1, c.Log.Times[kind] - (c.Fresh ? 0 : c.Log.Times[kind] - 1)); o.To(Cruise.Bout.Show, 3); o.Go(1.5); Assert.AreEqual(Cruise.Bout.Show, c.Fishing, "until the player has seen it");
                var m = Of(c, "own_fsh_" + kind); Assert.IsNotNull(m); if (kind != Catch.BOOT) { double l = Math.Sqrt(m[8] * m[8] + m[9] * m[9] + m[10] * m[10]); Assert.Greater(m[9] / l, .9, "the snout up"); Assert.That(l, Is.InRange(.8, 1.3)); } Assert.Less(Hyp(m[12] - c.Angler.X, m[14] - c.Angler.Z), .5); Assert.That(m[13] - LandShape.WATER, Is.InRange(.2, .8)); StringAssert.Contains(Catch.KINDS[kind].Name, c.Headline()); c.Again(); o.To(Cruise.Bout.Wait, 5);
            }
            Assert.AreEqual(6, c.Log.Times.Sum());
        }

        [Test]
        public void TooEarlyAndTooLate()
        {
            var o = new Outing(); var c = o.C; Assert.IsTrue(c.Angle()); o.To(Cruise.Bout.Wait, 6); o.Go(.6); c.Strike(); Assert.AreEqual(Cruise.Bout.Miss, c.Fishing); Assert.IsTrue(c.Early); StringAssert.StartsWith("Рано", c.Tells()); Assert.AreEqual(0, c.Caught); o.To(Cruise.Bout.Rest, 3); c.Again(); o.To(Cruise.Bout.Bite, 14); double from = o.T; o.To(Cruise.Bout.Miss, 5); Assert.That(o.T - from, Is.InRange(1.2, 3.2), "time enough to strike"); Assert.IsFalse(c.Early); Assert.AreEqual(0, c.Log.Times.Sum()); c.Strike(); Assert.AreEqual(0, c.Caught);
            c.End(); Assert.AreEqual(Cruise.Bout.None, c.Fishing); foreach (var p in c.Parts) Assert.AreEqual(0, p.N, p.Mesh);
        }

        [Test]
        public void TheSailIsOutOfTheWay()
        {
            var o = new Outing(); var c = o.C; Assert.IsTrue(c.Angle()); o.To(Cruise.Bout.Wait, 6); o.Go(1); double a = c.Facing - c.Yaw, side = Math.Sin(a), sail = -Math.Sin(c.Boom); Assert.Greater(Math.Abs(side), .6, "over the side"); Assert.Less(side * sail, 0, "the sail is on the other one"); double eye = c.Watches(double.NaN); Assert.Less(Math.Abs(Math.Atan2(Math.Sin(eye - c.Facing), Math.Cos(eye - c.Facing))), 1.5, "one looks from where the float is");
        }

        [Test]
        public void EveryKindCanBeMet()
        {
            var log = new Catch(); var dice = new Random(5); var met = new HashSet<int>(); for (int n = 0; n < 900; n++) { int k = log.Who(n % 6 + 1, n % 3 == 0 ? 1 : 0, n % 4 == 0 ? 1 : 0, dice.NextDouble(), land => n % 9 == land ? 2 : 0); if (n < 1) Assert.AreNotEqual(Catch.BOOT, k, "no boot at once"); met.Add(k); log.Note(k, Catch.Long(k, dice.NextDouble()), out _, out _); } Assert.AreEqual(Catch.KINDS.Length, met.Count); Assert.AreEqual(Catch.Of, log.Met); Assert.Less(log.Times[Catch.BOOT], 110, "a boot is a rare joke");
            int Count(double eve, double warm, int near, int k) { int n = 0; for (int q = 0; q < 400; q++) if (new Catch().Who(near, eve, warm, (q + .5) / 400) == k) n++; return n; } Assert.Greater(Count(1, 0, 2, 9), 2 * Count(0, 0, 2, 9), "a croaker in the evening"); Assert.Greater(Count(0, 1, 5, 12), 2 * Count(0, 0, 5, 12), "a dorado in the south"); Assert.Greater(Count(0, 0, 1, 3), 2 * Count(0, 0, 6, 3), "red mullets near the shore");
            for (int k = 0; k < Catch.KINDS.Length; k++) { var q = Catch.KINDS[k]; Assert.AreEqual(q.Most, Catch.Long(k, 1)); Assert.GreaterOrEqual(Catch.Long(k, 0), q.Least); Assert.That(q.Says.Length, Is.InRange(25, 84), q.Says); Assert.IsTrue(q.Says.EndsWith(".") || q.Says.EndsWith("!"), q.Says); StringAssert.DoesNotContain("—", q.Says); }
        }

        [Test]
        public void TheLogIsKept()
        {
            var log = new Catch(); log.Note(3, 14, out bool fresh, out int was); Assert.IsTrue(fresh); Assert.AreEqual(0, was); log.Note(3, 21, out fresh, out was); Assert.IsFalse(fresh); Assert.AreEqual(14, was); StringAssert.Contains("14 см", Catch.Words(3, 21, false, 14)); log.Note(3, 12, out _, out was); Assert.AreEqual(21, was); Assert.AreEqual(Catch.KINDS[3].Says, Catch.Words(3, 12, false, 21)); log.Note(Catch.BOOT, 42, out _, out _); var q = Catch.Read(log.Saved); Assert.AreEqual(21, q.Best[3]); Assert.AreEqual(3, q.Times[3]); Assert.AreEqual(1, q.Met, "the boot is no fish"); Assert.AreEqual(log.Saved, q.Saved);
            foreach (string bad in new[] { null, "", "x", "99:1:1", "3:5", "3:-4:1", "3:900:2" }) Assert.LessOrEqual(Catch.Read(bad).Best.Max(), Catch.KINDS[3].Most); Assert.AreEqual("Старый башмак", Catch.Title(Catch.BOOT, 42)); Assert.AreEqual("Ставрида, 24 см", Catch.Title(1, 24));
        }

        [Test]
        public void TheModelsFaceForward()
        {
            for (int k = 0; k < Catch.KINDS.Length; k++) { var p = new List<double>(); Assert.IsTrue(Herds.Shape("own_fsh_" + k, p, new List<double>(), new List<double>(), new List<int>())); double lo = 9, hi = -9, wide = 0; for (int q = 0; q < p.Count; q += 3) { lo = Math.Min(lo, p[q + 2]); hi = Math.Max(hi, p[q + 2]); wide = Math.Max(wide, Math.Abs(p[q])); } Assert.That(hi - lo, Is.InRange(.15, .36), Catch.KINDS[k].Name); if (k != Catch.BOOT) Assert.AreEqual(Catch.KINDS[k].Snout, hi, .012, Catch.KINDS[k].Name + ": its snout"); Assert.Less(wide, .12); }
        }
    }
}
