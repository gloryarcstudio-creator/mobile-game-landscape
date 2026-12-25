// Drops of water and glints (step U729).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DropletsTests
    {
        [Test]
        public void TheyAreKnownByTheirNames()
        {
            Assert.AreEqual(Droplets.DROP, Droplets.Of("Building ftn_drop")); Assert.AreEqual(Droplets.DROP, Droplets.Of("dew_bead")); Assert.AreEqual(Droplets.DROP, Droplets.Of("Building brzdrop")); Assert.AreEqual(Droplets.STAR, Droplets.Of("Building dew_glint"));
            foreach (var n in new[] { null, "", "Building cow", "Building rs_ffl_spark", "Building snake_bead", "Building dropper" }) Assert.AreEqual(Droplets.NONE, Droplets.Of(n), n);
        }

        [Test]
        public void EveryDropIsSmallAndRound()
        {
            var all = new HashSet<string>(); int drops = 0;
            foreach (var file in new[] { "critters", "netmesh", "wheelmesh" }) foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/" + file).bytes))
            {
                all.Add(b.Type); if (Droplets.Of(b.Type) != Droplets.DROP) continue; drops++; double[] size = Enumerable.Range(0, 3).Select(i => { var l = Enumerable.Range(0, b.N).Select(k => (double)b.Pos[k * 3 + i]).ToList(); return l.Max() - l.Min(); }).ToArray();
                Assert.Less(size.Max(), .1, b.Type + " is too large for a drop"); Assert.Greater(size.Min(), size.Max() * .5, b.Type + " is no ball");
            }
            Assert.Greater(drops, 40); foreach (var n in Droplets.Named) Assert.IsTrue(all.Contains(n), "there is no mesh " + n);
            foreach (var n in all.Where(n => Droplets.Of(n) != Droplets.NONE)) Assert.AreEqual(0, Hazes.Of(n), n + " is a puff already");
        }
    }
}
