// Checks the picture of the sea's depth for the water shader (step U684, Core/SeaFloor.cs) on the U455 island: it agrees with the ground, follows a dug
// or filled cell without being drawn anew, and runs out into the open sea beyond the map.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SeaFloorTests
    {
        static LandSurface Ground()
        {
            var s = new LandSurface(LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text))); s.RebuildAll(); return s;
        }

        // the depth in metres at a point of the drawn world
        static double At(SeaFloor f, double x, double z)
        {
            int a = (int)Math.Floor((x + SeaFloor.PAD) * SeaFloor.PER), b = (int)Math.Floor((z + SeaFloor.PAD) * SeaFloor.PER); return f.Depth[b * f.W + a] / 255.0 * SeaFloor.RANGE;
        }

        [Test]
        public void AgreesWithTheGround()
        {
            var s = Ground(); var f = new SeaFloor(s); var land = s.Land; int wet = 0, dry = 0; double worst = 0;
            for (int j = 0; j < land.H; j += 3)
                for (int i = 0; i < land.W; i += 2)
                {
                    // the middle of a pixel, back on the map
                    double wx = i + .25, wz = j + .25, x = wx, z = wz; for (int q = 0; q < 6; q++) { double nx = wx - TerraMath.Wdx(x, z); z = wz - TerraMath.Wdz(x, z); x = nx; }
                    if (x < 1 || z < 1 || x > land.W - 1 || z > land.H - 1) continue;
                    double deep = Math.Max(0, Math.Min(SeaFloor.RANGE, LandShape.WATER - land.SampleY(x, z))), got = At(f, wx, wz); worst = Math.Max(worst, Math.Abs(deep - got));
                    if (deep > .5) wet++; if (deep == 0 && got == 0) dry++;
                }
            Assert.Less(worst, .2, "between the ground's vertices, a pixel of the picture is a little off on the steepest banks"); Assert.Greater(wet, 300); Assert.Greater(dry, 300);
        }

        [TestCase(29, 2, -2), TestCase(30, 24, 3), TestCase(0, 60, 3), TestCase(69, 169, 2)]
        public void FollowsTheGround(int i, int j, int level)
        {
            var s = Ground(); var f = new SeaFloor(s); int c = s.Land.Idx(i, j); var before = (byte[])f.Depth.Clone();
            s.Land.SetLevel(c, level); s.Land.CurY[c] = s.Land.TgtY[c]; s.Rebuild(i, i, j, j); f.Changed();
            var anew = new SeaFloor(s); CollectionAssert.AreEqual(anew.Depth, f.Depth, "as if drawn anew"); CollectionAssert.AreEqual(anew.Wide, f.Wide); CollectionAssert.AreEqual(anew.Steep, f.Steep); CollectionAssert.AreNotEqual(before, f.Depth, "something did change");
        }

        // step U798: the depth around a point goes over evenly where the bottom falls away at once, and Steep says where that is
        [Test]
        public void KnowsTheEdgesOfTheBanks()
        {
            var f = new SeaFloor(Ground()); int steep = 0, sharp = 0, soft = 0; Assert.AreEqual(0, f.Steep[5 * f.W + 5], "the open sea"); Assert.AreEqual(255, f.Wide[5 * f.W + 5]);
            for (int b = 0; b < f.H; b++) for (int a = 0; a + 1 < f.W; a++) { int k = b * f.W + a, d = Math.Abs(f.Depth[k + 1] - f.Depth[k]); if (d > 60) { steep++; Assert.Greater(f.Steep[k], 50, "beside a drop"); } sharp = Math.Max(sharp, d); soft = Math.Max(soft, Math.Abs(f.Wide[k + 1] - f.Wide[k])); }
            Assert.Greater(steep, 100); Assert.Less(soft, sharp * .6, "no jumps in the water's colour");
        }

        [Test]
        public void RunsOutIntoTheOpenSea()
        {
            var s = Ground(); var f = new SeaFloor(s); int P = SeaFloor.PAD * SeaFloor.PER;
            for (int a = 0; a < f.W; a++) { Assert.AreEqual(255, f.Depth[a]); Assert.AreEqual(255, f.Depth[(f.H - 1) * f.W + a]); }
            for (int b = 0; b < f.H; b++) { Assert.AreEqual(255, f.Depth[b * f.W]); Assert.AreEqual(255, f.Depth[b * f.W + f.W - 1]); }
            for (int b = P; b < f.H - P; b++)
                for (int a = f.W - P - 1; a < f.W - 1; a++) { int d = f.Depth[b * f.W + a + 1] - f.Depth[b * f.W + a]; Assert.LessOrEqual(Math.Abs(d), 64, "no step at the map's edge"); }
        }
    }
}
