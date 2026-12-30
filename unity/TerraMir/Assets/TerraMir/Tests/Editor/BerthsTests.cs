// The animals of a scene go round each other (step U889).
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BerthsTests
    {
        const double DT = 1 / 30.0;
        static (double x, double z) Level(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 3 || j < 3 || i > land.W - 4 || j > land.H - 4 || land.Heights[c] < 3) continue; bool ok = true;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) { int q = land.Idx(i + di, j + dj); ok &= land.Heights[q] == land.Heights[c] && land.Obj[q] != Flora.T_TREE && land.Bld[q] == 0; } if (ok) return (i + .5, j + .5);
            }
            Assert.Fail("no level ground"); return (0, 0);
        }
        static LandShape Valley(int art) { var land = new SceneRig().land; land.ArtRevision = art; return land; }

        [Test]
        public void TwoInOnePlacePartGentlyAndComeBack()
        {
            var land = Valley(455); var (x, z) = Level(land); var r = new Berths(land, 3, .4, .16); double ax = 0, az = 0, bx = 0, bz = 0, step = 0;
            for (int k = 0; k < 90; k++)
            {
                double wx = ax, wz = az; ax = bx = x; az = z; bz = z + .02; r.At(0, ref ax, ref az, 0); r.At(1, ref bx, ref bz, 0); r.Part(DT); if (k > 0) step = Math.Max(step, TerraMath.JsHypot(ax - wx, az - wz));
            }
            Assert.Greater(Math.Abs(ax - bx), .14, "side by side"); Assert.Less(step, .4 * 2.2 * DT + 1e-9);
            for (int k = 0; k < 600; k++) { ax = x; az = z; r.At(0, ref ax, ref az, 0); r.Part(DT); }
            Assert.AreEqual(x, ax, 1e-9, "alone it stands where it is"); Assert.AreEqual(0, r.DX[1], "the one that is gone is forgotten");
        }

        [Test]
        public void OneThatWalksGoesRoundOneThatStands()
        {
            var land = Valley(455); var (x, z) = Level(land); var r = new Berths(land, 2, .4, .16); double near = 9, moved = 0, last = 0;
            for (int k = 0; k < 240; k++)
            {
                double az = z - 1.2 + k * .01, ax = x + .004, bx = x, bz = z; r.At(0, ref ax, ref az, 0, true, true); r.At(1, ref bx, ref bz, Math.PI / 2); r.Part(DT);
                near = Math.Min(near, TerraMath.JsHypot(ax - bx, az - bz)); moved = Math.Max(moved, TerraMath.JsHypot(bx - x, bz - z)); last = az;
            }
            Assert.Greater(near, .12, "not through it"); Assert.Less(moved, .12, "who stands hardly moves"); Assert.Greater(last, z + 1, "and it arrives");
        }

        [Test]
        public void InTheAirNobodyIsMovedAndInThePagesWorldNeither()
        {
            var land = Valley(455); var (x, z) = Level(land); var r = new Berths(land, 2, .4, .16); double ax = 0, az = 0, bx = 0, bz = 0;
            for (int k = 0; k < 60; k++) { ax = bx = x; az = bz = z; r.At(0, ref ax, ref az, 0, false); r.At(1, ref bx, ref bz, 0); r.Part(DT); } Assert.AreEqual(x, ax); Assert.AreEqual(x, bx); Assert.AreEqual(z, bz);
            land.ArtRevision = 0; for (int k = 0; k < 60; k++) { ax = bx = x; az = bz = z; Assert.AreEqual(0, r.At(0, ref ax, ref az, 0)); r.At(1, ref bx, ref bz, 0); r.Part(DT); } Assert.AreEqual(x, ax); Assert.AreEqual(z, bz);
        }

        [Test]
        public void NobodyIsPushedOffABank()
        {
            var land = Valley(455); int c = -1;      // a level cell above a step down to the east
            for (int q = 0; q < land.N && c < 0; q++) { int i = q % land.W, j = q / land.W; if (i < 2 || j < 2 || i > land.W - 3 || j > land.H - 3) continue; if (land.Heights[q] >= 4 && land.Heights[q + 1] <= land.Heights[q] - 1 && land.Heights[q - 1] == land.Heights[q]) c = q; }
            Assert.GreaterOrEqual(c, 0); double x = c % land.W + .85, z = c / land.W + .5, was = land.StandY(x, z); var r = new Berths(land, 2, .4, .2);
            for (int k = 0; k < 200; k++) { double ax = x, az = z, bx = x - .05, bz = z, up = r.At(0, ref ax, ref az, 0); r.At(1, ref bx, ref bz, 0); r.Part(DT); Assert.GreaterOrEqual(up, -.09); Assert.LessOrEqual(was + up, land.StandY(c % land.W + .5, z) + .09, "no higher than its terrace");      // (step U1182: back up to it, where the place itself lies on the brink)
                Assert.AreEqual(was + up, land.StandY(ax, az), 1e-9); }
        }

        [Test]
        public void TheGeesePassBesideAFlowerBed()
        {
            // step U1133: one that goes over the middle of a bed; Beds: it gives way to the flowers (the level cells beside it end 1.5 away, and there it would give way to a bank too, step U1182)
            double On(bool beds, out double last)
            {
                var land = Valley(455); var (x, z) = Level(land); land.Kerbs = new Kerbs(land); land.Obj[land.Idx((int)x, (int)z)] = Kerbs.BED; var r = new Berths(land, 1, .35, .18) { Beds = beds }; int on = 0; last = 0;
                for (int k = 0; k < 420; k++) { double f = Math.Min(1, k / 240.0), ax = x + .05, az = z - 1.05 + f * 2.1; r.At(0, ref ax, ref az, 0, true, f < 1); r.Part(DT); if (Math.Max(Math.Abs(ax - x), Math.Abs(az - z)) < Kerbs.HALF) on++; last = Math.Abs(ax - x - .05); }
                return on / 240.0;
            }
            Assert.Greater(On(false, out _), .2); Assert.AreEqual(0, On(true, out double off), 1e-9); Assert.Less(off, .06, "back on its way");
        }
    }
}
