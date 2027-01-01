// Step U1230: through the explorers' telescope (Core/Longview): it passes all lands that have been found and the next one under its clouds, stays over the land it looks at, goes against the finger, keeps an animal in the middle
// and draws it nearer, looks over what stands before a place; the ring is clear in the middle, and only found lands are on the chart.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class LongviewTests
    {
        static LandShape world; static LandShape World => world ??= LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text));
        static Longview Tube(Func<int, bool> open = null, int next = 0) => new Longview(World, 10, 21, open, next);
        static void Rest(Longview v, double seconds = 3) { for (double t = 0; t < seconds; t += .05) v.Update(.05); }

        [Test]
        public void ItPassesEveryLand()
        {
            var v = Tube(); CollectionAssert.AreEquivalent(Enumerable.Range(1, 8), v.Shores); v.Begin(1); Assert.AreEqual(1, v.K); Assert.AreEqual(1, v.Dark); Rest(v); Assert.AreEqual(0, v.Dark, 1e-9); double yaw = v.Yaw, turned = 0; var seen = new List<int>();
            for (int n = 0; n < 8; n++) { int to = v.After(); Assert.AreEqual(n < 7, v.Turn(to) && !seen.Contains(to) && to != 1 || n == 7 && to != 1, "land " + to); bool dark = false; for (double t = 0; t < 3; t += .05) { v.Update(.05); dark |= v.Dark > .95; } Assert.AreEqual(to, v.K); Assert.IsTrue(dark, "for a moment nothing is seen"); Assert.AreEqual(0, v.Dark, 1e-9); double by = v.Yaw - yaw; by -= 2 * Math.PI * Math.Ceiling(by / (2 * Math.PI) - 1e-9); turned += by; yaw = v.Yaw; seen.Add(to); }
            Assert.AreEqual(-2 * Math.PI, turned, 1e-6, "once round, always to the right"); Assert.AreEqual(1, v.K); Assert.IsFalse(v.Turn(1), "it is there"); Assert.IsFalse(v.Turn(12));
            var few = Tube(k => k is 1 or 3, 2); CollectionAssert.AreEquivalent(new[] { 1, 2, 3 }, few.Shores); few.Begin(3); Assert.IsFalse(few.Clouded); few.Turn(2); Rest(few); Assert.IsTrue(few.Clouded); Assert.Greater(few.Y, 2.5, "it looks at the clouds"); few.Keep(few.X + 1, 1.2, few.Z, .4); Rest(few); Assert.IsFalse(few.Kept, "nobody is shown under them"); Assert.Greater(few.Y, 2.5); few.Turn(1); Rest(few); Assert.Less(few.Y, 2.5);
        }

        [Test]
        public void TheFingerMovesItOverTheLand()
        {
            for (int k = 1; k <= 8; k++)
            {
                var v = Tube(); v.Begin(k); Rest(v); double x = v.X, z = v.Z, r = v.Reach; v.Drag(.5, 0); Rest(v); double s = Math.Sin(v.Yaw), c = Math.Cos(v.Yaw), side = (v.X - x) * -c + (v.Z - z) * s, on = (v.X - x) * s + (v.Z - z) * c; Assert.AreEqual(-.5 * r, side, .02, "to the left on the glass: land " + k); Assert.AreEqual(0, on, .02);
                x = v.X; z = v.Z; v.Drag(0, -.3); Rest(v); on = (v.X - x) * s + (v.Z - z) * c; Assert.Greater(on, .3 * r - .02, "drawn down it looks farther"); var e = v.Ends(k); foreach (var (dx, dy) in new[] { (1.0, 1.0), (-1, 1), (1, -1), (-1, -1) }) { for (int n = 0; n < 40; n++) { v.Drag(dx, dy); v.Update(.05); } Rest(v); Assert.That(v.X, Is.InRange(e[0] - Longview.EDGE - .01, e[2] + Longview.EDGE + .01)); Assert.That(v.Z, Is.InRange(e[1] - Longview.EDGE - .01, e[3] + Longview.EDGE + .01)); Assert.IsTrue(v.Within(v.X, v.Z)); }
                Assert.IsFalse(v.Within(10, 21), "home is no part of it");
            }
        }

        [Test]
        public void ItKeepsAnAnimalInTheMiddle()
        {
            var v = Tube(); v.Begin(5); Rest(v); double wide = v.Angle; Assert.AreEqual(Longview.WIDE, wide, .01); double x = v.X, z = v.Z; for (double t = 0; t < 8; t += .05) { x += .03 * Math.Sin(t); z += .02; v.Keep(x, 1.2, z, .4); v.Update(.05); } Assert.IsTrue(v.Kept); Assert.Less(TerraMath.JsHypot(v.X - x, v.Z - z), .25, "it goes with it"); Assert.AreEqual(1.2, v.Y, .05); Assert.That(v.Angle, Is.InRange(Longview.NEAR - .01, wide * .7), "and draws it nearer");
            v.Keep(x, 1.2, z, 6); Rest(v, 5); Assert.Greater(v.Angle, wide - .5, "an elephant herd needs room"); v.Keep(x, 1.2, z, .4); Rest(v, 4); v.Drag(.1, 0); Assert.IsFalse(v.Kept); Rest(v, 5); Assert.AreEqual(wide, v.Angle, .05);
            v.Eye(out double ex, out double ey, out double ez); Assert.AreEqual(Longview.FAR, Math.Sqrt((ex - v.X) * (ex - v.X) + (ey - v.Y) * (ey - v.Y) + (ez - v.Z) * (ez - v.Z)), 1e-6); Assert.Greater(ey, v.Y + 3); double fx = v.X - ex, fz = v.Z - ez; Assert.AreEqual(v.Yaw, Math.Atan2(fx, fz), 1e-6);
        }

        [Test]
        public void NothingStandsBeforeIt()
        {
            // a house of 2.6 four cells before it, then one on the left as well, then all of it far away
            var v = Tube(); v.Begin(7); Rest(v); double s = Math.Sin(v.Yaw), c = Math.Cos(v.Yaw), hx = v.X - s * 4, hz = v.Z - c * 4; bool all = false; double Open(double x, double y, double z, double ux, double uy, double uz, double far) { for (double d = 0; d < far; d += .1) if (y + uy * d < 2.6 && (TerraMath.JsHypot(x + ux * d - hx, z + uz * d - hz) < .8 || all && d > 3 && d < 5)) return d; return far; }
            v.Open = Open; Rest(v); Assert.Greater(v.Y + 4 * Math.Tan(v.Pitch), 2.4, "over the house"); Assert.LessOrEqual(v.Pitch, Longview.MOST + 1e-9); double x0 = v.X, z0 = v.Z, y0 = v.Y, own = v.Yaw; for (int n = 0; n < 80; n++) { v.Keep(x0, y0, z0, .5); v.Update(.05); } Assert.Greater(Math.Abs(v.Yaw - own), .2, "past the house, from the side"); Assert.AreEqual(Longview.LEAST, v.Pitch, .02);
            all = true; for (int n = 0; n < 80; n++) { v.Keep(x0, y0, z0, .5); v.Update(.05); } Assert.Greater(v.Pitch, .30, "houses all round: from above"); v.Open = (x, y, z, ux, uy, uz, far) => far; Rest(v); Assert.AreEqual(Longview.LEAST, v.Pitch, .001);
        }

        [Test]
        public void TheRingAndTheChart()
        {
            const int n = Longview.RING; var px = Longview.Ring(); Assert.AreEqual(n * n * 4, px.Length); int A(double x, double y) => px[((int)((y + 1) / 2 * (n - 1)) * n + (int)((x + 1) / 2 * (n - 1))) * 4 + 3]; Assert.AreEqual(0, A(0, 0), "one looks through the middle"); Assert.AreEqual(0, A(.5, .3)); for (int k = 0; k < 360; k += 5) Assert.AreEqual(255, A(.95 * Math.Cos(k * Math.PI / 180), .95 * Math.Sin(k * Math.PI / 180)), "brass all round"); Assert.Less(A(-.999, -.999), 3, "the corners are the chart's");
            var bare = Longview.Chart(World, k => false); var full = Longview.Chart(World, k => true); Assert.AreEqual(Longview.CHARTW * Longview.CHARTH * 4, full.Length); Assert.IsTrue(full.Where((b, k) => k % 4 == 3).All(b => b == 255)); var per = new int[2]; for (int k = 0; k < Longview.CHARTW * Longview.CHARTH; k++) if (bare[k * 4] != full[k * 4]) per[k % Longview.CHARTW < Longview.CHARTW / 2 ? 0 : 1]++; Assert.Greater(per[0], 20000); Assert.Greater(per[1], 20000, "lands to the south as well");
        }
    }
}
