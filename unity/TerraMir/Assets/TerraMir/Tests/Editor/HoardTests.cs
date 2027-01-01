// Step U1259: the chests on the shores. Each lies dry, near water that the boat gets to; its cross appears when the shore round about has been seen; the neighbours go ashore, dig, and the figure comes to the bow, and nobody is left behind;
// what the phone remembers is read again, also what it kept before there were figures.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class HoardTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        static Freesail Trip(SceneRig rig, Hoards had = null)
        {
            Assert.IsTrue(rig.sites.SuggestSpot("boats", out int i, out int j), "there is a place for the station"); var b = new Building { T = "boats", I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = rig.sites.YardRot(i, j) }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); var s = new Freesail(rig.land, rig.lands, rig.sites, rig.folk); if (had != null) s.Hoards = had; rig.Wire(s, 1259);
            foreach (var f in rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; } double a = Rowing.Rot0(b); Assert.IsTrue(s.Begin(b, b.I + 1 + 3.2 * Math.Sin(a), b.J + 1 + 3.2 * Math.Cos(a), new Ownboat()), "there is water for it"); return s;
        }

        [Test]
        public void EachLiesOnABeachTheBoatGetsTo()
        {
            var rig = new SceneRig(); for (int k = 1; k < Voyage.LANDS.Length && k < rig.lands.Open.Length; k++) rig.lands.Open[k] = true; var s = Trip(rig); Assert.IsNotEmpty(s.Hoards.List); CollectionAssert.AllItemsAreUnique(s.Hoards.List.Select(h => h.Land)); foreach (var h in s.Hoards.List)
            {
                Assert.IsTrue(h.Lies); Assert.IsFalse(h.Crossed || h.Found); Assert.AreEqual(h.Land, rig.land.Region[h.C]); Assert.IsTrue(rig.folk.Walkable(h.C) && rig.land.Obj[h.C] == 0 && rig.land.Bld[h.C] == 0, "free ground"); Assert.IsFalse(rig.land.Drowned(h.X, h.Z)); Assert.IsFalse(rig.land.Drowned(h.Lx, h.Lz)); Assert.Less(Hyp(h.X - h.Lx, h.Z - h.Lz), 1.5);
                Assert.IsTrue(rig.sites.Navigable(rig.land.Idx((int)Math.Floor(h.Bx), (int)Math.Floor(h.Bz))), "the boat floats"); Assert.AreEqual(0, Helm.Wrap(h.Yaw - Math.Atan2(h.Lx - h.Bx, h.Lz - h.Bz)), 1e-6, "its bow looks at the shore"); Assert.IsTrue(rig.land.Swept(h.C));
            }
            var again = Hoards.Read(s.Hoards.Saved); Assert.AreEqual(s.Hoards.Saved, again.Saved); var where = s.Hoards.List.Select(h => h.C).ToList(); s.End(); var q = new Freesail(rig.land, rig.lands, rig.sites, rig.folk) { Hoards = again }; rig.Wire(q, 77); var b = rig.sites.List.Find(o => o.T == "boats"); double a = Rowing.Rot0(b); Assert.IsTrue(q.Begin(b, b.I + 1 + 3.2 * Math.Sin(a), b.J + 1 + 3.2 * Math.Cos(a), new Ownboat())); CollectionAssert.AreEqual(where, again.List.Select(h => h.C).ToList(), "it stays where it is"); q.End();
        }

        [Test]
        public void ACrossAppearsWhenTheShoreIsKnown()
        {
            var rig = new SceneRig(); var s = Trip(rig); var heard = new List<string>(); s.Heard = heard.Add; double t = 0; while (t < .8) s.Update(.05, t += .05); CollectionAssert.DoesNotContain(heard, "cross"); var h = s.Hoards.List[0]; Assert.IsNull(s.Hoards.Before(h.Bx, h.Bz), "not on the chart yet"); s.Chart.Look(h.X, h.Z, Hoards.ROUND + 1, rig.lands.Hidden);
            for (int k = 0; k < 120 && !h.Crossed; k++) s.Update(.05, t += .05); Assert.IsTrue(h.Crossed); CollectionAssert.Contains(heard, "cross"); Assert.AreEqual("hoard", s.Now.Key); Assert.AreSame(h, s.Hoards.Before(h.Bx, h.Bz)); s.End();
        }

        [Test]
        public void TheyDigItUpAndSailOn([Values(true, false)] bool bow)
        {
            var rig = new SceneRig(); var s = Trip(rig); var heard = new List<string>(); s.Heard = heard.Add; var h = s.Hoards.List[0]; h.Crossed = true; Assert.IsTrue(s.Seeks(h), "a way leads there"); Assert.IsFalse(s.Ashores && !heard.Contains("land")); var phases = new List<string>(); var guests = s.Guests.ToList(); double t = 0, high = 0; var g = new float[8];
            while (t < 400 && !heard.Contains("off"))
            {
                t += .05; s.Steer(null, null); if ((int)(t * 20) % 9 == 0) s.Touch(); if (s.Ph == "show") s.Choose(bow); s.Update(.05, t); s.Eye(.05, g, 0); if (phases.Count == 0 || phases[phases.Count - 1] != s.Ph) phases.Add(s.Ph); foreach (float v in g) Assert.IsFalse(float.IsNaN(v)); Assert.Greater(g[3], g[7], "the lens is open");
                foreach (var f in guests) { Assert.IsTrue(s.Holds(f)); high = Math.Max(high, f.Y); Assert.Greater(f.Y, LandShape.WATER - .2, "nobody wades"); } if (s.Ph == "dig") foreach (var f in guests) Assert.Less(Hyp(f.X - h.X, f.Z - h.Z), 1.3, "they stand round it");
            }
            TestContext.WriteLine("{0:0} s: {1}", t, string.Join(" ", phases)); CollectionAssert.AreEqual(new[] { "moor", "out", "dig", "rise", "lid", "open", "figure", "show", "fly", "back", "leave", "" }, phases.SkipWhile(p => p == "").ToList()); Assert.AreEqual(Freesail.NEED, heard.Count(w => w == "stroke")); Assert.IsTrue(h.Found); Assert.AreEqual(1, s.Hoards.Found);
            Assert.AreEqual(bow ? h.Land : -1, s.Me.Craft.Prow); Assert.IsTrue(s.Halts && s.On); foreach (var f in guests) Assert.Less(Hyp(f.X - s.Me.Bx, f.Z - s.Me.Bz), .6, "aboard again"); Assert.IsTrue(s.Free(s.Me.Helm.X, s.Me.Helm.Z), "in open water"); Assert.IsFalse(s.Lands(h), "it is empty"); Assert.IsNull(rig.land.Kept); s.End();
        }

        [Test]
        public void WhoeverLeavesInTheMiddleTakesThemHome()
        {
            var rig = new SceneRig(); var s = Trip(rig); var h = s.Hoards.List[0]; h.Crossed = true; s.Me.Helm.X = h.Bx; s.Me.Helm.Z = h.Bz; Assert.IsTrue(s.Lands(h)); Assert.IsFalse(s.Lands(h)); var guests = s.Guests.ToList(); double t = 0; while (t < 60 && s.Ph != "dig") s.Update(.05, t += .05); Assert.AreEqual("dig", s.Ph); s.End(); Assert.IsFalse(s.Ashores); Assert.IsNull(rig.land.Kept); Assert.IsFalse(h.Found);
            foreach (var f in guests) { Assert.IsFalse(s.Holds(f)); Assert.IsTrue(rig.folk.Walkable(rig.folk.CellOf(f))); Assert.AreEqual(0, f.RotX, 1e-9); }
        }

        [Test]
        public void ThePhoneRemembersThem()
        {
            var b = new Ownboat { Own = true, Hue = 2, Motif = 3, Hull = 4, Name = "Волна" }; Assert.AreEqual("2,3,4,Волна", b.Saved, "as before"); Assert.AreEqual(-1, Ownboat.Read(b.Saved).Prow); for (int k = 0; k < Figureheads.Count; k++) { b.Prow = k; var o = Ownboat.Read(b.Saved); Assert.AreEqual(k, o.Prow); Assert.AreEqual(4, o.Hull); Assert.AreEqual("Волна", o.Name); } Assert.IsFalse(Ownboat.Read("2,3,994,Волна").Own);
            var all = Hoards.Read("0,5,1;3,77,3;3,8,2;9,1,1;x;1,2"); Assert.AreEqual(2, all.List.Count); Assert.AreEqual(1, all.Found); Assert.IsTrue(all.Has(3)); Assert.IsFalse(all.Has(0)); Assert.AreEqual("0,5,1;3,77,3", all.Saved); foreach (string bad in new[] { null, "", ";;", "a,b,c" }) Assert.IsEmpty(Hoards.Read(bad).List);
        }

        // they stand before the bow, and do not reach back to the mast nor into the water
        [Test]
        public void EveryFigureFitsTheBow()
        {
            Assert.AreEqual(Voyage.LANDS.Length, Figureheads.Count); for (int k = 0; k < Figureheads.Count; k++) { var pos = new List<double>(); Herds.Shape(Figureheads.Model(k), pos, new List<double>(), new List<double>(), new List<int>()); double low = 9, back = 9, high = -9, side = 0; for (int q = 0; q < pos.Count; q += 3) { side = Math.Max(side, Math.Abs(pos[q])); low = Math.Min(low, pos[q + 1]); high = Math.Max(high, pos[q + 1]); back = Math.Min(back, pos[q + 2]); } Assert.Greater(low, .12, "" + k); Assert.Greater(back, .74, "" + k); Assert.Less(side, .32, "" + k); Assert.Greater(high, .38, "" + k); Assert.Less(high, .75, "" + k); }
        }
    }
}
