// Residents stand beside each other (step U691).
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ElbowsTests
    {
        static double Apart(Folk.Person a, Folk.Person b) => TerraMath.JsHypot(a.X + a.DX - b.X - b.DX, a.Z + a.DZ - b.Z - b.DZ);
        static Folk.Person At(SceneRig rig, double x, double z) => new Folk.Person { X = x, Z = z, Y = rig.land.StandY(x, z) };
        // the middle of level ground
        static (double x, double z) Level(LandShape land)
        {
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (i < 2 || j < 2 || i > land.W - 3 || j > land.H - 3 || land.Heights[c] < 3) continue; bool ok = true;
                for (int dj = -1; dj <= 1; dj++) for (int di = -1; di <= 1; di++) ok &= land.Heights[land.Idx(i + di, j + dj)] == land.Heights[c]; if (ok) return (i + .5, j + .5);
            }
            Assert.Fail("no level ground"); return (0, 0);
        }

        [Test]
        public void ACrowdSpreadsWithoutAJerk()
        {
            var rig = new SceneRig(); var (x, z) = Level(rig.land); var L = Enumerable.Range(0, 4).Select(k => At(rig, x + k * .004, z)).ToList(); var e = new Elbows(rig.land); double step = 0;
            for (int k = 0; k < 120; k++) { var was = L.Select(f => (f.DX, f.DZ)).ToArray(); e.Update(1 / 30.0, L, q => false); for (int q = 0; q < 4; q++) step = Math.Max(step, TerraMath.JsHypot(L[q].DX - was[q].DX, L[q].DZ - was[q].DZ)); }
            for (int a = 0; a < 4; a++) { Assert.LessOrEqual(TerraMath.JsHypot(L[a].DX, L[a].DZ), Elbows.MOST + 1e-9); for (int b = a + 1; b < 4; b++) Assert.Greater(Apart(L[a], L[b]), .15); } Assert.LessOrEqual(step, .0301);
            Assert.AreEqual(x, L[0].X, "where it is stays"); Folk.Drawn(L[1], out double dx, out double dy, out double dz); double px = L[1].X + L[1].DX, pz = L[1].Z + L[1].DZ; Assert.AreEqual(px + TerraMath.Wdx(px, pz), dx, 1e-9); Assert.AreEqual(L[1].Y + L[1].DY, dy, 1e-9); Assert.AreEqual(pz + TerraMath.Wdz(px, pz), dz, 1e-9);
            foreach (var f in L.Skip(1)) f.X += 5; for (int k = 0; k < 600; k++) e.Update(1 / 30.0, L.Take(1).ToList(), q => false); Assert.Less(TerraMath.JsHypot(L[0].DX, L[0].DZ), .002, "alone it comes back to its place");
        }

        [Test]
        public void WhoIsAtWorkKeepsItsPlace()
        {
            var rig = new SceneRig(); var (x, z) = Level(rig.land); var L = new[] { At(rig, x, z), At(rig, x + .03, z), At(rig, x + 2, z) }.ToList(); var e = new Elbows(rig.land); for (int k = 0; k < 120; k++) e.Update(1 / 30.0, L, q => q == 0);
            Assert.AreEqual(0, L[0].DX); Assert.AreEqual(0, L[0].DZ); Assert.Greater(Apart(L[0], L[1]), .16); Assert.AreEqual(0, L[2].DX, "one far away");
            for (int k = 0; k < 90; k++) e.Update(1 / 30.0, L, q => true); Assert.AreEqual(0, L[1].DX, 1e-9); Assert.AreEqual(0, L[1].DZ, 1e-9);
        }

        // on every bank of the land: nobody is drawn a step up or down from where it stands
        [Test]
        public void NobodyStepsOffABank()
        {
            var rig = new SceneRig(); int banks = 0; var e = new Elbows(rig.land);
            for (int c = 0; c < rig.land.N && banks < 40; c += 7)
            {
                int i = c % rig.land.W, j = c / rig.land.W; if (i + 1 >= rig.land.W || rig.land.Heights[c] < 3 || rig.land.Heights[c + 1] >= rig.land.Heights[c]) continue; banks++;
                var L = new[] { At(rig, i + .72, j + .5), At(rig, i + .7, j + .5) }.ToList(); for (int k = 0; k < 60; k++) { e.Update(1 / 30.0, L, q => false); foreach (var f in L) { Assert.Less(Math.Abs(f.DY), .0901); Assert.AreEqual(rig.land.StandY(f.X + f.DX, f.Z + f.DZ), f.Y + f.DY, 1e-9); } }
            }
            Assert.Greater(banks, 10);
        }
    }
}
