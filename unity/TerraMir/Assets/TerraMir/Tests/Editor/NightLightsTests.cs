// The lights of the U455 island's evening (step U689).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NightLightsTests
    {
        [Test]
        public void EveryFinishedLighthouse()
        {
            var rig = new SceneRig(); var to = new List<double[]>(); var L = rig.sites.List;
            for (int k = 0; k < 3; k++) L.Add(new Building { T = "light", I = 12 + k * 3, J = 10, Done = k < 2, Ruin = false });
            NightLights.Lighthouses(rig.sites, rig.land, rig.lands, .8, to); int ruins = L.Count(b => b.T == "light" && b.Done && !b.Ruin && !rig.lands.Hidden(rig.land.Idx(b.I, b.J)));
            Assert.AreEqual(ruins, to.Count); Assert.AreEqual(2, to.Count(p => Math.Abs(p[2] - to[to.Count - 1][2]) < .3)); Assert.IsNotNull(Evening.Beam(rig.sites, rig.land, .8));
            NightLights.Lighthouses(rig.sites, rig.land, rig.lands, .02, to); Assert.IsEmpty(to, "not by day");
        }

        [Test]
        public void TheBeamFadesToItsEndAndSides()
        {
            Assert.AreEqual(1, NightLights.Beam(0, 0)); Assert.AreEqual(0, NightLights.Beam(1, 0)); Assert.AreEqual(0, NightLights.Beam(.3, 1)); Assert.AreEqual(0, NightLights.Beam(.3, -1));
            for (double u = 0; u < .95; u += .1) { Assert.Greater(NightLights.Beam(u, 0), NightLights.Beam(u + .1, 0)); Assert.Greater(NightLights.Beam(u, .2), NightLights.Beam(u, .6)); }
            Assert.AreEqual(1, NightLights.Flare(1)); Assert.AreEqual(0, NightLights.Flare(-1)); Assert.Less(NightLights.Flare(.8), .05);
            Assert.AreEqual(0, NightLights.BeamLight(0)); Assert.AreEqual(.42, NightLights.BeamLight(1), 1e-9);
        }

        // the villages of world-u455: a lantern to each hut whose land is open, beside its door and not in the wall
        [Test]
        public void ALanternToEachHut()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var to = new List<double[]>();
            NightLights.Huts(land, lands, to); int closed = to.Count; for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; lands.Found = lands.FoundC = lands.FoundD = true;
            NightLights.Huts(land, lands, to); Assert.AreEqual(land.Neighbours.Length, to.Count); Assert.Greater(to.Count, 10); Assert.Less(closed, to.Count);
            for (int k = 0; k < to.Count; k++)
            {
                var h = land.Neighbours[k]; var p = to[k]; double x = h.i + 1, z = h.j + 1, far = TerraMath.JsHypot(p[0] - x - TerraMath.Wdx(x, z), p[2] - z - TerraMath.Wdz(x, z));
                Assert.AreEqual(TerraMath.JsHypot(NightLights.LAMP_X, NightLights.LAMP_Z), far, 1e-9); Assert.AreEqual(land.SampleY(x, z) + NightLights.LAMP_Y, p[1], 1e-9);
                Assert.Less(TerraMath.JsHypot(p[3] - p[0], p[5] - p[2]), .7);
            }
        }

        [Test]
        public void LanternsComeOnOneByOne()
        {
            int On(double eve) => Enumerable.Range(0, 30).Count(k => NightLights.Lantern(eve, 0, k) > .5);
            Assert.AreEqual(0, On(.1)); Assert.That(On(.35), Is.InRange(5, 25)); Assert.AreEqual(30, On(.7));
            for (double t = 0; t < 20; t += .13) Assert.That(NightLights.Lantern(1, t, 3), Is.InRange(.83, 1.01));
        }

        // the fireflies of the page have no glow; the game's are smaller with one round each
        [Test]
        public void FirefliesGlow([Values(false, true)] bool soft)
        {
            var rig = new SceneRig(); var f = new Fireflies(rig.land, rig.lands, rig.sites, rig.folk) { Soft = soft, Eve = () => .9, CamX = () => 14, CamZ = () => 13, CamDist = () => 24 };
            f.Update(.05, 3); Assert.Greater(f.Sparks.N, 5); Assert.AreEqual(soft ? f.Sparks.N : 0, f.Glow.N);
            var m = f.Sparks.M[0]; double s = TerraMath.JsHypot(m[0], m[2]); Assert.That(s, soft ? Is.InRange(.1, .381) : Is.InRange(.29, 1.001));
            if (soft) { Assert.AreEqual(m[12], f.Glow.P[0][0]); Assert.AreEqual(m[13], f.Glow.P[0][1]); var was = f.Glow.P[0]; f.Update(.05, 3.05); Assert.AreSame(was, f.Glow.P[0], "nothing new each frame"); }
        }
    }
}
