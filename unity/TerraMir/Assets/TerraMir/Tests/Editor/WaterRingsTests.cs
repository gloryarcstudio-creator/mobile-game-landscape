// The rings that spread on the water (step U742).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WaterRingsTests
    {
        [Test]
        public void TheirMeshesAreFlatHoops()
        {
            var all = new HashSet<string>();
            foreach (var file in new[] { "critters", "netmesh", "fishmesh" }) foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/" + file).bytes))
            {
                all.Add(b.Type); if (!WaterRings.Is("Building " + b.Type)) continue; double least = 1e9, most = 0, high = 0;
                for (int k = 0; k < b.N; k++) { double r = Math.Sqrt(b.Pos[k * 3] * (double)b.Pos[k * 3] + b.Pos[k * 3 + 2] * (double)b.Pos[k * 3 + 2]); least = Math.Min(least, r); most = Math.Max(most, r); high = Math.Max(high, Math.Abs(b.Pos[k * 3 + 1])); }
                Assert.Greater(least, most * .55, b.Type + " is no ring"); Assert.Less(high, most * .13, b.Type + " does not lie on the water"); Assert.AreEqual(Droplets.NONE, Droplets.Of(b.Type)); Assert.AreEqual(0, Hazes.Of(b.Type));
            }
            foreach (var n in WaterRings.Named) Assert.IsTrue(all.Contains(n), "there is no mesh " + n);
            foreach (var n in new[] { null, "", "Building czring", "Building rs_wr_ring", "Building glm_ring", "Building spr_ring", "Building rs_lu_ring" }) Assert.IsFalse(WaterRings.Is(n), n);
        }

        [Test]
        public void ARingIsFollowedAndDiesAwaySlowly()
        {
            var p = new WaterRings.Pond(); const double DT = .05; double r = .05;
            for (int k = 0; k < 20; k++) { p.Tell(1, 3, .5, 4, r, .6, 1, 1, 1); p.Step(DT); Assert.AreEqual(1, p.Rings.Count); r += .4 * DT; }
            var o = p.Rings[0]; Assert.AreEqual(.6, o.Alpha, 1e-9); Assert.AreEqual(.4, o.Speed, .05); double was = o.Alpha, size = o.R;
            for (double t = DT; t < WaterRings.LAST - DT; t += DT) { p.Step(DT); Assert.AreEqual(1, p.Rings.Count); Assert.Less(o.Alpha, was); Assert.Greater(o.R, size); was = o.Alpha; size = o.R; }
            Assert.Less(was, .03); p.Step(DT); p.Step(DT); Assert.AreEqual(0, p.Rings.Count);
        }

        [Test]
        public void RingsInEachOtherAndNewOnesAreToldApart()
        {
            var p = new WaterRings.Pond(); const double DT = .05;
            for (int k = 0; k < 40; k++)   // three that pulse at one place, one third of a pulse apart
            {
                for (int q = 0; q < 3; q++) { double t = (k * DT + q / 3.0) % 1; p.Tell(2, 1, 0, 1, .05 + t * .6, .5, 1, 1, 1); } p.Tell(3, 1, 0, 1, .3, .5, 1, 1, 1); p.Step(DT);
                Assert.AreEqual(4, p.Rings.Count(o => !o.Left), "in frame " + k); Assert.IsTrue(p.Rings.All(o => o.Speed < 1), "a ring has jumped");
            }
            Assert.IsTrue(p.Rings.Any(o => o.Left)); p.Tell(2, 1, 0, 1, .2, .5, 1, 1, 1); p.Step(0); foreach (var o in p.Rings) Assert.IsFalse(double.IsNaN(o.Speed) || double.IsNaN(o.Alpha));
            for (int k = 0; k < 500; k++) p.Tell(4, k, 0, 0, .1, .5, 1, 1, 1); Assert.LessOrEqual(p.Rings.Count, WaterRings.MOST);
        }
    }
}
