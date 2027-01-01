// Step U1262: fishing from the player's own boat. By every open far land there is one place where the water seethes, always the same; the fish of that land bites there and nowhere else; who fishes stands in the boat and sits down again,
// and the boat lies still meanwhile; the place comes on the sea chart once.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BoatcastTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        sealed class Boat
        {
            public readonly SceneRig Rig = new SceneRig(); public readonly Freesail S; public readonly Boatcast C; public double T;
            public Boat(bool lands = true)
            {
                var r = Rig; if (lands) for (int k = 1; k < Voyage.LANDS.Length; k++) r.lands.Open[k] = true; Assert.IsTrue(r.sites.SuggestSpot("boats", out int i, out int j)); var b = new Building { T = "boats", I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = r.sites.YardRot(i, j) }; r.sites.List.Add(b); r.sites.IndexBuildings();
                S = new Freesail(r.land, r.lands, r.sites, r.folk); r.Wire(S, 1262); C = new Boatcast(r.land, r.lands, r.sites, r.folk, S); r.Wire(C, 1263); foreach (var f in r.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; }
                double a = Rowing.Rot0(b); Assert.IsTrue(S.Begin(b, b.I + 1 + 3.2 * Math.Sin(a), b.J + 1 + 3.2 * Math.Cos(a), new Ownboat()));
            }
            public void Step() { T += .05; S.Steer(null, null); S.Update(.05, T); C.Update(.05, T); }
            public void To(Angling.Bout b, double most = 30) { double from = T; while (C.Fishing != b && T - from < most) Step(); Assert.AreEqual(b, C.Fishing); }
            public void Lie(double s = 3) { S.Halts = true; for (double q = 0; q < s; q += .05) Step(); }
            // beside the place of a land
            public Freesail.Fishground By(int k)
            {
                var q = S.Ground(k); Assert.IsNotNull(q, "no place by land " + k); for (int n = 0; n < 40; n++) { double a = n * .7, d = 1.6 + n * .04; if (!S.Free(q.X + Math.Sin(a) * d, q.Z + Math.Cos(a) * d)) continue; S.Me.Helm.X = q.X + Math.Sin(a) * d; S.Me.Helm.Z = q.Z + Math.Cos(a) * d; S.Me.Helm.V = 0; S.Halts = true; Step(); return q; }
                Assert.Fail("no water round land " + k); return q;
            }
        }

        [Test]
        public void EveryFarLandHasItsPlace()
        {
            var o = new Boat(); var g = o.S.Grounds; Assert.Greater(g.Count, 3); CollectionAssert.AllItemsAreUnique(g.Select(q => q.Land)); foreach (var q in g)
            {
                int c = o.Rig.land.Idx((int)Math.Floor(q.X), (int)Math.Floor(q.Z)); Assert.IsTrue(o.Rig.sites.Navigable(c), "ashore " + q.Land); Assert.IsTrue(o.Rig.lands.LandOpen(q.Land)); Assert.GreaterOrEqual(Catch.Native(q.Land), 0, "no fish of land " + q.Land);
                double near = 99; for (int n = 0; n < o.Rig.land.N; n++) if (o.Rig.land.Region[n] == q.Land && o.Rig.land.Heights[n] >= 2) near = Math.Min(near, Hyp(n % o.Rig.land.W + .5 - q.X, n / o.Rig.land.W + .5 - q.Z)); Assert.Less(near, 4.5, "far from land " + q.Land); foreach (var p in g) if (p != q) Assert.Greater(Hyp(p.X - q.X, p.Z - q.Z), 3, q.Land + " beside " + p.Land);
            }
            var again = new Boat().S.Grounds; CollectionAssert.AreEqual(g.Select(q => q.Land + ":" + q.X + "," + q.Z), again.Select(q => q.Land + ":" + q.X + "," + q.Z)); Assert.AreEqual(0, new Boat(false).S.Grounds.Count(q => !o.Rig.lands.LandOpen(q.Land)));
        }

        [Test]
        public void TheFishOfALandBitesByItsShore()
        {
            for (int k = 1; k < Voyage.LANDS.Length; k++)
            {
                int own = Catch.Native(k); Assert.AreEqual(k, Catch.KINDS[own].Land); var dice = new Random(k); var log = new Catch(); int here = 0, far = 0, other = 0; for (int n = 0; n < 600; n++) { int a = log.Who(2, 0, .5, dice.NextDouble(), land => land == k ? 7 : 0), b = log.Who(2, 0, .5, dice.NextDouble()); if (a == own) here++; else if (Catch.KINDS[a].Land > 0) other++; if (Catch.KINDS[b].Land > 0) far++; }
                Assert.Greater(here, 150, Catch.KINDS[own].Name); Assert.AreEqual(0, other, "a stranger by land " + k); Assert.AreEqual(0, far, "far from land " + k);
            }
            Assert.AreEqual(-1, Catch.Native(0)); Assert.AreEqual(Catch.KINDS.Length - 1, Catch.Of, "the boot is no fish"); Assert.AreEqual(0, Catch.KINDS[Catch.BOOT].Land);
        }

        [Test]
        public void OneStandsAndTheBoatLiesStill()
        {
            var o = new Boat(); o.By(4); o.Lie(); Assert.IsTrue(o.C.Takes1()); var f = o.C.Angler; Assert.IsNotNull(f); CollectionAssert.Contains(o.S.Guests, f); Assert.IsFalse(o.C.Takes1(), "once"); o.To(Angling.Bout.Wait); double x = o.S.Me.Helm.X, z = o.S.Me.Helm.Z;
            o.C.Lure(Catch.Native(4)); o.To(Angling.Bout.Bite); Assert.Less(Hyp(o.S.Me.Helm.X - x, o.S.Me.Helm.Z - z), .2, "adrift"); Assert.Less(Hyp(f.X - o.S.Me.Bx, f.Z - o.S.Me.Bz), .6, "beside the boat"); var stance = default(Figure.Stance); var hands = default(Figure.Hands); foreach (var p in o.S.Guests) { stance = Figure.Stance.Lie; Assert.IsTrue(o.C.Poses(p, ref stance, ref hands)); Assert.AreEqual(p == f ? Figure.Stance.Stand : Figure.Stance.Sit, stance, "one of them stands"); }
            for (int n = 0; n < 6; n++) o.Step(); o.C.Strike(); o.To(Angling.Bout.Show, 5); Assert.AreEqual(Catch.Native(4), o.C.Fish); Assert.AreEqual(1, o.C.Log.Times[Catch.Native(4)]); StringAssert.Contains(Catch.KINDS[Catch.Native(4)].Name, o.C.Headline()); foreach (var p in o.C.Parts) if (p.Mesh == "own_fsh_" + Catch.Native(4)) Assert.AreEqual(1, p.N);
            // on they sail: the cane is laid down, they sit again and the boat goes
            o.C.Away(); o.To(Angling.Bout.None, 6); Assert.IsFalse(o.S.Halts); for (int n = 0; n < 160; n++) o.Step(); Assert.Greater(Hyp(o.S.Me.Helm.X - x, o.S.Me.Helm.Z - z), .5, "it lies still"); Assert.IsNull(o.C.Angler);
        }

        [Test]
        public void TheTripsEndIsTheFishingsEnd()
        {
            var o = new Boat(); o.By(2); o.Lie(); Assert.IsTrue(o.C.Takes1()); o.To(Angling.Bout.Wait); var f = o.C.Angler; o.S.End(); o.C.Update(.05, o.T + .05); Assert.AreEqual(Angling.Bout.None, o.C.Fishing); Assert.IsNull(o.C.Angler); Assert.IsFalse(o.C.Crewed); Assert.IsFalse(o.C.Takes1()); foreach (var p in o.C.Parts) Assert.AreEqual(0, p.N, p.Mesh); Assert.IsFalse(f.X < 0);
        }

        [Test]
        public void ThePlaceComesOnTheChartOnce()
        {
            var o = new Boat(); var heard = new List<string>(); o.S.Heard = heard.Add; int leaps = 0; var far = new List<double>(); for (int n = 0; n < 400; n++) o.Step(); var q = o.By(3); o.S.Leaps = (x, z, x1, z1) => { leaps++; double d = o.S.Grounds.Min(g => Hyp(g.X - x, g.Z - z)); far.Add(d); }; Assert.IsFalse(o.S.Charts(q)); double t = 0; while (t < 60 && !o.S.Charts(q)) { o.By(3); t += .05; }
            Assert.IsTrue(o.S.Charts(q), "nobody says a word"); Assert.AreEqual(1, heard.Count(h => h == "ground")); Assert.IsTrue(q.Told); while (t < 90) { o.By(3); t += .05; } Assert.AreEqual(1, heard.Count(h => h == "ground"), "told again"); Assert.Greater(leaps, 20, "the water is dead"); Assert.Less(far.Max(), 1); Assert.AreSame(q, o.S.Bites); o.C.Log.Times[Catch.Native(3)] = 1; Assert.IsNull(o.S.Bites, "it has been caught");
        }
    }
}
