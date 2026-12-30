using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U775: the farm's animals are drawn beside each other
    public class YardRoomTests
    {
        static (double x, double y, double z) At(YardRoom r, int key, double x, double z, double size, Func<double, double, double> ground) { double y = ground(x, z); r.Of(key, ref x, ref y, ref z, size); return (x, y, z); }

        [Test]
        public void TwoSheepInOnePlacePartAndComeBack()
        {
            Func<double, double, double> flat = (x, z) => 2; var r = new YardRoom(flat); (double x, double y, double z) a = default, b = default, c = default; double ax = 5, step = 0;
            for (int k = 0; k < 200; k++) { r.Step(.033); var was = a; a = At(r, 1, ax, 5, .16, flat); b = At(r, 2, 5.02, 5, .16, flat); c = At(r, 3, 7, 5, .16, flat); if (k > 0) step = Math.Max(step, Math.Sqrt((a.x - was.x) * (a.x - was.x) + (a.z - was.z) * (a.z - was.z))); }
            Assert.Greater(Math.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z)), .29, "beside each other"); Assert.Less(step, .02, "gently"); Assert.AreEqual(7, c.x, 1e-9, "the one apart stays"); Assert.AreEqual(5, c.z, 1e-9);
            for (int k = 0; k < 900; k++) { r.Step(.033); a = At(r, 1, 9, 9, .16, flat); b = At(r, 2, 5.02, 5, .16, flat); } Assert.AreEqual(9, a.x, .01, "back to its own place"); Assert.AreEqual(5.02, b.x, .01);
        }

        [Test]
        public void TheSmallOneGivesWayAndNobodyStepsOffTheBank()
        {
            Func<double, double, double> bank = (x, z) => x > 5.05 ? 1 : 2; var r = new YardRoom(bank); (double x, double y, double z) hen = default, sheep = default;
            for (int k = 0; k < 300; k++) { r.Step(.033); hen = At(r, 1, 5, 5, .085, bank); sheep = At(r, 2, 4.95, 5, .16, bank); Assert.LessOrEqual(hen.x, 5.05 + 1e-9); Assert.AreEqual(2, hen.y, 1e-9); }
            Assert.Less(Math.Abs(sheep.x - 4.95) + Math.Abs(sheep.z - 5), .3);
            Func<double, double, double> flat = (x, z) => 2; r = new YardRoom(flat); for (int k = 0; k < 300; k++) { r.Step(.033); hen = At(r, 1, 5, 5, .085, flat); sheep = At(r, 2, 4.95, 5, .16, flat); } Assert.Greater(Math.Abs(hen.x - 5), Math.Abs(sheep.x - 4.95));
        }

        [Test]
        public void ASheepBeingShornKeepsItsPlace()
        {
            var r = new YardRoom((x, z) => 2); double bx = 0; for (int k = 0; k < 300; k++) { r.Step(.033); double x = 5, y = 2, z = 5; r.Of(1, ref x, ref y, ref z, .16, true); Assert.AreEqual(5, x, 1e-9); bx = 5.05; y = 2; z = 5; r.Of(2, ref bx, ref y, ref z, .16); } Assert.Greater(bx, 5.29);
        }

        [Test]
        public void WhoIsAloneIsDrawnWhereItIs()
        {
            Func<double, double, double> flat = (x, z) => 2; var r = new YardRoom(flat); for (int k = 0; k < 20; k++) { r.Step(.1); Assert.AreEqual((3.0 + k * .1, 2.0, 4.0), At(r, 1, 3 + k * .1, 4, .1, flat)); }
        }

        // step U1133: a level place of three by three free cells on the map, with a bed of flowers in the middle of it
        static (LandShape land, double x, double z) Garden()
        {
            var land = new SceneRig().land; land.Kerbs = new Kerbs(land); for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 3 || j < 3 || i > land.W - 4 || j > land.H - 4 || land.Heights[c] < 3) continue; bool ok = true;
                for (int e = -1; e <= 1; e++) for (int a = -1; a <= 1; a++) { int q = land.Idx(i + a, j + e); ok &= land.Heights[q] == land.Heights[c] && land.Obj[q] == 0 && land.Bld[q] == 0; } if (!ok) continue; land.Obj[c] = Kerbs.BED; return (land, i + .5, j + .5);
            }
            Assert.Fail("no level ground"); return default;
        }

        // the way of a beast of size r from a to b (from the middle of the bed), drawn: how much of the time it is on the earth, how far from its own way it is at the end, its longest step, how far it turns
        static (double on, double off, double step, double turn, double aside) Walk(bool beds, double r, double ax, double az, double bx, double bz, double rest = 0)
        {
            var (land, mx, mz) = Garden(); Func<double, double, double> flat = (x, z) => 2; var room = new YardRoom(flat, null, null, beds ? () => land.Kerbs : (Func<Kerbs>)null); const double DT = 1 / 30.0; double l = Math.Sqrt((bx - ax) * (bx - ax) + (bz - az) * (bz - az)), wx = 0, wz = 0, step = 0, turn = 0, off = 0, aside = 0; int n = (int)(l / .4 / DT), on = 0, all = n + (int)(rest / DT);
            for (int k = 0; k <= all; k++)
            {
                double f = Math.Min(1, k / (double)n), px = mx + ax + (bx - ax) * f, pz = mz + az + (bz - az) * f, x = px + TerraMath.Wdx(px, pz), z = pz + TerraMath.Wdz(px, pz), y = 2, ox = x, oz = z; room.Step(DT); room.Of(1, ref x, ref y, ref z, r);
                TerraMath.Unwarp(x, z, out double gx, out double gz); if (Math.Max(Math.Abs(gx - mx), Math.Abs(gz - mz)) < Kerbs.HALF) on++; if (k > 0) step = Math.Max(step, Math.Sqrt((x - wx) * (x - wx) + (z - wz) * (z - wz))); wx = x; wz = z; turn = Math.Max(turn, Math.Abs(room.Turn(1))); off = Math.Sqrt((x - ox) * (x - ox) + (z - oz) * (z - oz)); aside = Math.Max(aside, off);
            }
            return (on / (double)all, off, step, turn, aside);
        }

        [TestCase(.08, .1)] [TestCase(.08, -.2)] [TestCase(.13, .02)] [TestCase(.19, .15)]
        public void AWayThroughTheFlowersLeadsBesideThem(double r, double at)
        {
            foreach (bool across in new[] { false, true })
            {
                var old = across ? Walk(false, r, at, -1.4, at, 1.4) : Walk(false, r, -1.4, at, 1.4, at); Assert.Greater(old.on, .2, "it leads through them"); Assert.AreEqual(0, old.turn); Assert.AreEqual(0, old.aside, 1e-12);
                var now = across ? Walk(true, r, at, -1.4, at, 1.4, 4) : Walk(true, r, -1.4, at, 1.4, at, 4); Assert.AreEqual(0, now.on, 1e-9, "not a foot on the earth"); Assert.Less(now.off, .06, "and it comes to where it was going"); Assert.Less(now.step, .04, "without a jump"); Assert.That(now.turn, Is.InRange(.15, 1.0), "it looks where it goes");
            }
        }

        [Test]
        public void AWayBesideTheFlowersStaysAsItIs() { var now = Walk(true, .1, -1.4, .75, 1.4, .75); Assert.AreEqual(0, now.aside, 1e-9); Assert.AreEqual(0, now.turn, 1e-9); }

        [Test]
        public void WhoComesOutInTheFlowersStepsOutOfThem()
        {
            var (land, mx, mz) = Garden(); var room = new YardRoom((x, z) => 2, null, null, () => land.Kerbs); double gx = 0, gz = 0; for (int k = 0; k < 90; k++) { double px = mx + .1, pz = mz - .05, x = px + TerraMath.Wdx(px, pz), z = pz + TerraMath.Wdz(px, pz), y = 2; room.Step(1 / 30.0); room.Of(1, ref x, ref y, ref z, .1); TerraMath.Unwarp(x, z, out gx, out gz); }
            Assert.Greater(Math.Max(Math.Abs(gx - mx), Math.Abs(gz - mz)), Kerbs.HALF + .05); Assert.Less(Math.Max(Math.Abs(gx - mx), Math.Abs(gz - mz)), .6, "to the nearest side"); Assert.AreEqual(0, room.Turn(1), .05);
        }
    }
}
