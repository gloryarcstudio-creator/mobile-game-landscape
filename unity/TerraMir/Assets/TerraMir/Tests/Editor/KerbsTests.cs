// Step U917: the campaign's beds of flowers are frames with earth in them. Feet are on the earth, the farm's animals and the residents stand beside the bed when there is room, and nobody goes through the bonfire.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class KerbsTests
    {
        static SceneRig Rig(bool kerbs = true) { var rig = new SceneRig(); rig.folk.Zones = true; rig.folk.People.Clear(); if (kerbs) rig.land.Kerbs = new Kerbs(rig.land); return rig; }

        [Test]
        public void TheFeetGoUpOverTheKerbAndDownAgain()
        {
            var land = Rig().land; land.Obj[land.Idx(17, 13)] = Kerbs.BED; double was = 0, most = 0; bool up = true;
            for (double x = 16.5; x < 18.5; x += .01)
            {
                double y = land.Kerb(x, 13.5); most = System.Math.Max(most, System.Math.Abs(y - was)); if (y < was - 1e-12) up = false; else if (y > was + 1e-12) Assert.IsTrue(up, "one hill"); was = y; Assert.AreEqual(land.StandY(x, 13.5) + y, land.Tread(x, 13.5), 1e-12);
                double off = System.Math.Abs(x - 17.5); if (off < Kerbs.HALF) Assert.AreEqual(Kerbs.HIGH, y, 1e-12); if (off > Kerbs.HALF + Kerbs.STEP) Assert.AreEqual(0, y);
            }
            Assert.Less(most, .02, "no jump"); land.Kerbs = null; Assert.AreEqual(land.StandY(17.5, 13.5), land.Tread(17.5, 13.5)); Assert.IsFalse(land.Planted(land.Idx(17, 13)), "the page's beds are flat");
        }

        // how many of the hens' places are on beds when every other cell has one (all: every cell)
        static int OnBeds(bool kerbs, bool all, out int found)
        {
            var rig = Rig(kerbs); var land = rig.land; var farm = new Building { T = "farm", I = 16, J = 13, Done = true, Prog = 1 }; rig.sites.List.Add(farm); rig.sites.IndexBuildings(); var hens = new Hens(land, rig.lands, rig.sites) { Rand = new System.Random(3).NextDouble };
            for (int j = 10; j < 18; j++) for (int i = 13; i < 21; i++) land.Obj[land.Idx(i, j)] = (byte)(all || (i + j) % 2 == 0 ? Kerbs.BED : 0);
            int beds = 0; found = 0; for (int k = 0; k < 300; k++) if (hens.Spot(farm, out double x, out double z)) { found++; if (land.Obj[hens.CellAt(x, z)] == Kerbs.BED) beds++; } return beds;
        }

        [Test]
        public void TheHensStandOnTheGrassWhenThereIsAny()
        {
            Assert.Less(OnBeds(true, false, out int found), 5); Assert.Greater(found, 295); Assert.Greater(OnBeds(false, false, out _), 100, "the page's rule"); Assert.AreEqual(OnBeds(true, true, out int only), only); Assert.Greater(only, 280, "nothing but beds: better there than gone");
        }

        [TestCase((byte)Kerbs.BED)] [TestCase((byte)45)]      // step U924: nor in the middle of the picnic table
        public void NobodyStopsForATalkInTheFlowers(byte thing)
        {
            foreach (bool kerbs in new[] { true, false }) foreach (int bed in new[] { 14, 17 })
            {
                var rig = Rig(kerbs); var a = new Folk.Person { X = 14.5, Z = 13.5 }; var b = new Folk.Person { X = 17.5, Z = 13.5 }; foreach (var f in new[] { a, b }) { f.Y = rig.land.StandY(f.X, f.Z); rig.folk.People.Add(f); }
                rig.land.Obj[rig.land.Idx(bed, 13)] = thing; var m = new Meetings(rig.folk); m.Come(a); m.Update(21); Assert.AreEqual(!kerbs, m.Come(a), "bed at " + bed);
            }
        }

        [Test]
        public void WhoStandsOnTheBedIsDrawnOnItsEarth()
        {
            var land = Rig().land; land.Obj[land.Idx(17, 13)] = Kerbs.BED; var on = new Folk.Person { X = 17.5, Z = 13.5 }; var off = new Folk.Person { X = 14.5, Z = 13.5 }; var sits = new Folk.Person { X = 17.5, Z = 13.5, SitY = .2 }; var L = new List<Folk.Person> { on, off, sits };
            foreach (var f in L) f.Y = land.StandY(f.X, f.Z) + f.SitY; var e = new Elbows(land); e.Update(.05, L, k => true); Assert.AreEqual(Kerbs.HIGH, on.DY, 1e-9); Assert.AreEqual(0, off.DY); Assert.AreEqual(0, sits.DY);
            on.X = 16.5; on.Y = land.StandY(on.X, on.Z); e.Update(.05, L, k => true); Assert.AreEqual(0, on.DY, "down again");
        }

        // step U979: whoever stops in a bed walks out into the lane beside it, to a side without a house, and stays there; one who is at work or in a scene keeps its place
        [Test]
        public void WhoStopsInTheFlowersStepsOut([Values(false, true)] bool busy)
        {
            var land = Rig().land; int c = land.Idx(17, 13); land.Obj[c] = Kerbs.BED; land.Bld[land.Idx(18, 13)] = 1; land.ArtRevision = 455; var f = new Folk.Person { X = 17.6, Z = 13.5, State = "idle" }; f.Y = land.StandY(f.X, f.Z); var e = new Elbows(land); var L = new List<Folk.Person> { f }; double x = f.X, z = f.Z;
            for (int k = 0; k < 80; k++)
            {
                land.Around.Next(); e.Update(.05, L, q => busy); double nx = f.X + f.DX, nz = f.Z + f.DZ; Assert.Less(System.Math.Abs(nx - x) + System.Math.Abs(nz - z), .08, "no jump"); x = nx; z = nz;
            }
            double off = System.Math.Max(System.Math.Abs(x - 17.5), System.Math.Abs(z - 13.5)); if (busy) { Assert.AreEqual(17.6, x, 1e-9); return; }
            Assert.That(off, Is.InRange(Kerbs.HALF + .08, .5), "in the lane"); Assert.Less(x, 17.9, "not to the house"); Assert.AreEqual(0, f.DY - (land.StandY(x, z) - f.Y), .02, "down from the earth"); Assert.AreEqual(17.6, f.X, "where it is stays");
        }

        [TestCase((byte)Kerbs.BED)] [TestCase((byte)45)]
        public void OutOfManyBedsOneGoesToTheOpenGrass(byte thing)
        {
            var rig = Rig(); var land = rig.land; var f = new Folk.Person { X = 17.5, Z = 14.5 }; f.Y = land.StandY(f.X, f.Z); rig.folk.People.Add(f); foreach (int c in new[] { land.Idx(17, 14), land.Idx(16, 14), land.Idx(18, 14), land.Idx(17, 13), land.Idx(17, 15) }) land.Obj[c] = thing;
            rig.folk.Wander(f); Assert.AreEqual("walk", f.State); int to = f.Path[f.Path.Count - 1]; Assert.IsFalse(land.Planted(to)); Assert.AreEqual(0, land.Obj[to]);
        }

        [Test]
        public void TheWayGoesRoundTheBonfire()
        {
            var rig = Rig(); var land = rig.land; var s = new SummerBonfire(land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 41); land.Around.Next(); s.Update(.05, 20); Assert.GreaterOrEqual(s.C, 0); Assert.AreEqual(s.C, land.Kerbs.Fire); Assert.IsTrue(land.Planted(s.C));
            Assert.IsFalse(new Wayfinder(land, rig.lands).Free(s.C)); land.Around.Next(); Assert.AreEqual(1, land.Around.Count, "it is told of like an animal that lies there");
            rig = Rig(false); s = new SummerBonfire(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 41); s.Update(.05, 20); Assert.IsTrue(new Wayfinder(rig.land, rig.lands).Free(s.C), "the page's rule"); rig.land.Around.Next(); Assert.AreEqual(0, rig.land.Around.Count);
        }
    }
}
