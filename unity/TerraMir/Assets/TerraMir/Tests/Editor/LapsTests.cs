// Step U761: the lapping wave of the sandpipers and the sanderlings (Core/Laps).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LapsTests
    {
        static double Ground(double x, double z) => Math.Max(.3, .5 - z);

        [Test]
        public void TheStripFollowsTheEdgeAndLiesOnTheGround()
        {
            var at = new List<double[]>(); for (int k = 0; k < 9; k++) at.Add(new[] { k * .1, .1 + .03 * Math.Sin(k) }); var pos = new List<double>(); var way = new List<double>(); var tri = new List<int>();
            Assert.IsTrue(Laps.Strip(at, 9, k => .2, 0, 2, Ground, pos, way, tri)); int rows = Laps.BACK.Length, all = 8 * Laps.FINE + 1; Assert.AreEqual(all * rows * 3, pos.Count); Assert.AreEqual(all * rows * 4, way.Count); Assert.AreEqual((all - 1) * (rows - 1) * 6, tri.Count);
            for (int k = 0; k < all * rows; k++) { double over = pos[k * 3 + 1] - Ground(pos[k * 3], pos[k * 3 + 2]); Assert.That(over, Is.InRange(.001, .02), "over the ground"); Assert.That(way[k * 4 + 2], Is.InRange(0, 1)); Assert.AreEqual(.2, way[k * 4 + 3], 1e-9); }
            for (int k = 0; k < 9; k++) { int a = k * Laps.FINE * rows; Assert.AreEqual(at[k][0], pos[a * 3], 1e-9); Assert.That(at[k][1] - pos[a * 3 + 2], Is.InRange(.001, .03), "the front lies just before the edge"); Assert.Greater(pos[(a + rows - 1) * 3 + 2], at[k][1] + .15, "the film runs back"); }
            for (int k = 1; k < all; k++) Assert.Greater(way[k * rows * 4], way[(k - 1) * rows * 4]); Assert.AreEqual(0, way[2]); Assert.AreEqual(1, way[all / 2 * rows * 4 + 2]); Assert.AreEqual(0, way[(all - 1) * rows * 4 + 2]);
            for (int t = 0; t < tri.Count; t += 3) { int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; Assert.Greater((pos[b + 2] - pos[a + 2]) * (pos[c] - pos[a]) - (pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]), 0, "seen from above"); }
        }

        [Test]
        public void TooShortAnEdgeHasNoWave()
        {
            var pos = new List<double>(); var way = new List<double>(); var tri = new List<int>(); var one = new List<double[]> { new[] { 0.0, 0 }, new[] { .1, 0.0 } };
            Assert.IsFalse(Laps.Strip(one, 1, k => .2, 0, 1, Ground, pos, way, tri)); Assert.IsFalse(Laps.Strip(one, 2, k => .2, 0, 0, Ground, pos, way, tri)); Assert.IsTrue(Laps.Strip(one, 2, k => 0, 0, 1, Ground, pos, way, tri)); foreach (double v in pos) Assert.IsFalse(double.IsNaN(v)); foreach (double v in way) Assert.That(v, Is.InRange(0, 1));
        }

        // step U765: the waves that glow at the atoll (Core/GlowingSurf) come in bowed, lie along the shore as it is drawn when they break, and run up the sand
        [Test]
        public void TheGlowingSurfFollowsTheDrawnShore()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var s = new GlowingSurf(land, lands, null, null, null, null, null, null, null) { Ex = 58.68, Ez = 123.32, A = 2.36 };
            s.Line = s.Follow(); Assert.IsNotNull(s.Line); Assert.AreEqual(GlowingSurf.LINE, s.Line.Length); var at = new double[GlowingSurf.LINE][]; for (int k = 0; k < at.Length; k++) at[k] = new double[2]; double last = 9;
            foreach (double u in new[] { 0, .2, .4, .6, .8 })
            {
                s.Roll[0] = u; s.LineOf(0, at); double far = 0; for (int k = 0; k < at.Length; k++) { double o = (k / (at.Length - 1.0) - .5) * GlowingSurf.ACROSS; far += (at[k][0] - s.Ex) * System.Math.Cos(s.A) + (at[k][1] - s.Ez) * System.Math.Sin(s.A) - s.Line[k]; } far /= at.Length; Assert.Less(far, last, "it comes nearer"); last = far; if (u == .8) Assert.AreEqual(0, far, .03, "it breaks at the shore");
            }
            for (int k = 0; k < at.Length; k++) Assert.AreEqual(LandShape.WATER, land.Below(at[k][0], at[k][1]), .16, "place " + k); s.Roll[0] = 1; s.LineOf(0, at); int over = 0; for (int k = 0; k < at.Length; k++) if (land.Below(at[k][0], at[k][1]) > LandShape.WATER) over++; Assert.Greater(over, at.Length * 2 / 3, "up on the sand");
            s.Lie(s.Ex, s.Ez, out double x, out double z); Assert.AreEqual(LandShape.WATER, land.Below(x, z), .12, "a glint on the edge lies on the shore");
        }
    }
}
