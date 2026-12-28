using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1028: the coals under the living flames (Core/Blaze) and the footlights of the stage (Core/Nooks)
    public class BlazeTests
    {
        [Test]
        public void TheCoalsLieUnderTheLogs()
        {
            List<double> p = new List<double>(), n = new List<double>(), c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Blaze.Coals(p, n, c, t)); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.That(t.Count / 3, Is.InRange(100, 400));
            double glow = 0, dark = 9; for (int k = 0; k < p.Count; k += 3)
            {
                Assert.Less(Math.Sqrt(p[k] * p[k] + p[k + 2] * p[k + 2]), .165, "inside the ring of stones"); Assert.That(p[k + 1], Is.InRange(-.02, .07), "under the logs"); for (int i = 0; i < 3; i++) Assert.That(c[k + i], Is.InRange(0, 1)); Assert.GreaterOrEqual(c[k], c[k + 1] - 1e-9); Assert.GreaterOrEqual(c[k + 1], c[k + 2] - 1e-9, "from ash to gold, no other colour");
                glow = Math.Max(glow, c[k]); dark = Math.Min(dark, c[k]);
            }
            Assert.Greater(glow, .6, "some glow"); Assert.Less(dark, .15, "some are dark");
        }

        [Test]
        public void TheFootlights()
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).First(q => q.Type == "bare_85"); var pos = new List<double>(); Assert.IsTrue(Ornaments.Strip("bare_85", b.Pos, b.Col, new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()));
            for (int k = 0; k < Nooks.FOOTLIGHTS; k++)      // each flame stands on the wick of its candle
            {
                double top = -9, x = Nooks.FootX(k); for (int q = 0; q < pos.Count; q += 3) if (Math.Abs(pos[q] - x) < .0065 && Math.Abs(pos[q + 2] - Nooks.FOOT_Z) < .0065) top = Math.Max(top, pos[q + 1]); Assert.AreEqual(top, Nooks.FOOT_Y, .004, "candle " + k); Assert.Less(Math.Abs(x), .4, "on the stage");
            }
            Assert.AreEqual(0, Nooks.Lit(.4)); Assert.AreEqual(1, Nooks.Lit(.7)); Assert.That(Nooks.Lit(.5), Is.InRange(.2, .5));
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat }; int cell = Enumerable.Range(0, land.N).First(k => land.Heights[k] >= 2 && land.Obj[k] == 0 && !rig.lands.Hidden(k));
            var at = new List<double[]>(); Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); int before = at.Count; land.Obj[cell] = Folk.T_STAGE; land.ObjVersion++; Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); Assert.AreEqual(before + 1, at.Count); decor.Pose(cell, out _, out double y, out _, out _); Assert.AreEqual(y + .26, at[at.Count - 1][1], 1e-9);
            Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, .3, at); Assert.IsEmpty(at, "by day they are out"); land.ArtRevision = 0; Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); Assert.IsEmpty(at);
        }
    }
}
