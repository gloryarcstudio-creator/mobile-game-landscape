// Step U762: the sea laps the beaches (Core/Breakers).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BreakersTests
    {
        static Breakers Sea(out LandShape land, out Lands lands, out Construction sites)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; sites = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land)));
            return new Breakers(land, lands, sites);
        }

        [Test]
        public void TheWavesFollowTheBeachesOfTheIsland()
        {
            var sea = Sea(out var land, out var lands, out var sites); int tried = 0, edge = 0, waves = 0, points = 0; var regions = new SortedDictionary<int, int>(); double most = 0;
            for (int c = 0; c < land.N; c += 1)
            {
                int i = c % land.W, j = c / land.W; if (sites.WaterAt(c) || !land.Inb(i - 1, j - 1) || !land.Inb(i + 1, j + 1) || !(sites.WaterAt(c - 1) || sites.WaterAt(c + 1) || sites.WaterAt(c - land.W) || sites.WaterAt(c + land.W))) continue; tried++;
                sea.Waves.Clear(); var w = sea.Begin(i, j, 1); if (w == null) { continue; } edge++; for (int k = 0; k < 40 && sea.Waves.Count > 0 && !w.Ready; k++) sea.Update(.01); sea.Waves.RemoveAll(q => q != w); if (!w.Ready || sea.Waves.Count == 0) continue; waves++; points += w.P.Count; regions[land.Region[c]] = regions.TryGetValue(land.Region[c], out int v) ? v + 1 : 1;
                for (int k = 0; k < w.P.Count; k++) most = Math.Max(most, Math.Abs(land.Below(w.P[k].X, w.P[k].Z) - LandShape.WATER));
            }
            Assert.Greater(waves, 500, "most cells beside open water have a beach"); Assert.Greater(edge * 1.02, waves); Assert.Less(most, .03, "the points lie on the shore"); Assert.Greater(points, waves * 15); foreach (int r in new[] { 0, 1, 4, 5, 7, 8 }) Assert.IsTrue(regions.ContainsKey(r), "land " + r);
        }

        [Test]
        public void WavesComeAndGoWhereTheCameraLooks()
        {
            var sea = Sea(out var land, out _, out _); sea.CamX = () => 54; sea.CamZ = () => 122; sea.CamDist = () => 20; int seen = 0;
            for (int k = 0; k < 900; k++)
            {
                sea.Update(1 / 30.0); Assert.LessOrEqual(sea.Waves.Count, Breakers.MOST); int n = sea.Pos.Count / 3; Assert.AreEqual(n * 4, sea.Way.Count); if (k % 30 != 0) continue; foreach (int q in sea.Tri) Assert.Less(q, n); foreach (double v in sea.Pos) Assert.IsFalse(double.IsNaN(v)); if (n > 0) seen++;
                for (int q = 0; q < n; q++) { double w = sea.Way[q * 4 + 2]; Assert.That(w, Is.InRange(0, 1.0001)); if (w > .3 && q % 4 < 3) Assert.Greater(sea.Pos[q * 3 + 1], land.Below(sea.Pos[q * 3], sea.Pos[q * 3 + 2]) - .003, "over the sand"); }
            }
            Assert.Greater(seen, 25); Assert.Greater(sea.Born, 15); sea.CamDist = () => 50; for (int k = 0; k < 300; k++) sea.Update(1 / 30.0); Assert.AreEqual(0, sea.Waves.Count, "too far away to be seen"); Assert.AreEqual(0, sea.Tri.Count);
        }

        [Test]
        public void TheSurfOfTheSouthBreaksAtTheShoreAsItIsDrawn()
        {
            var sea = Sea(out var land, out var lands, out var sites); var surf = new Surf(land, lands, sites) { CamX = () => 36.5, CamZ = () => 90.5, CamDist = () => 30, Shore = sea.Take }; int laced = 0;
            for (int k = 0; k < 600; k++) { surf.Update(.05, k * .05); sea.Update(.05); Assert.AreEqual(0, surf.NFoam, "no balls"); foreach (var w in surf.Wv) { Assert.IsTrue(w.Lace); laced++; double x = w.P.Ex, z = w.P.Ez; Assert.AreEqual(LandShape.WATER, land.SampleY(x, z), .06); } }
            Assert.Greater(laced, 0); Assert.Greater(surf.Breaks, 3);
        }

        [Test]
        public void AWaveComesInRunsUpAndDrainsBack()
        {
            Assert.AreEqual(Breakers.OUT, Breakers.Front(0, 2, .2), 1e-9); Assert.AreEqual(-.2, Breakers.Front(2, 2, .2), 1e-9); Assert.Greater(Breakers.Front(5, 2, .2), 0); double last = 1; for (double s = 0; s <= 2; s += .1) { double f = Breakers.Front(s, 2, .2); Assert.Less(f, last); last = f; }
            for (double s = 2.05; s < 6; s += .1) Assert.Less(Math.Abs(Breakers.Front(s, 2, .2) - Breakers.Front(s - .05, 2, .2)), .02); Assert.AreEqual(0, Breakers.White(0, 2, 5)); Assert.AreEqual(1, Breakers.White(2, 2, 5), 1e-9); Assert.AreEqual(0, Breakers.White(5, 2, 5), 1e-9);
        }
    }
}
