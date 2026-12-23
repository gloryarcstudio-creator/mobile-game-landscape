using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U748: ears, horns, eyes and spots in the place of small boxes (Core/Features)
    public class FeaturesTests
    {
        static double[][] Box(double x, double y, double z, double h0, double h1, double h2, bool upright = true) => new[] { new[] { x, y, z }, upright ? new[] { h0, 0, 0 } : new[] { 0, h0, 0 }, upright ? new[] { 0, 0, h1 } : new[] { h1, 0, 0 }, upright ? new[] { 0, h2, 0 } : new[] { 0, 0, h2 } };
        static readonly double[] UP = { 0, 1, 0 }, FRONT = { 0, 0, 1 };

        [Test]
        public void EachBoxIsWhatItLooksLike()
        {
            Assert.AreEqual(Features.Kind.Ear, Features.Of(Box(.02, .2, 0, .006, .015, .05), .04, UP, new[] { -.01, .09 }, true, .06, false, false), "a hare's ear"); Assert.AreEqual(Features.Kind.Lop, Features.Of(Box(.058, .25, .14, .015, .025, .0375), .008, new double[] { 1, 0, 0 }, new[] { .008, .01 }, true, .055, false, false), "a dog's");
            Assert.AreEqual(Features.Kind.Horn, Features.Of(Box(.045, .375, .22, .01, .01, .0225), .015, UP, new[] { -.007, .037 }, true, .085, false, false), "a cow's horn"); Assert.AreEqual(Features.Kind.Eye, Features.Of(Box(.025, .275, .2, .005, .006, .007), .001, FRONT, new[] { 0, .004 }, true, .055, true, false)); Assert.AreEqual(Features.Kind.Bead, Features.Of(Box(0, .248, .252, .01, .01, .013), .003, FRONT, new[] { 0, .01 }, false, .055, true, false), "its nose");
            Assert.AreEqual(Features.Kind.Spot, Features.Of(Box(.02, .118, -.03, .002, .0065, .0065, false), .001, UP, new[] { .001, .001 }, false, .04, false, false)); Assert.AreEqual(Features.Kind.Comb, Features.Of(Box(0, .3, 0, .006, .015, .02), .015, UP, new[] { 0, .03 }, false, .06, false, true));
            Assert.AreEqual(Features.Kind.None, Features.Of(Box(.03, .05, 0, .005, .006, .05), .04, new double[] { 0, -1, 0 }, new[] { .09, -.01 }, true, .06, false, false), "a bird's leg"); Assert.AreEqual(Features.Kind.None, Features.Of(Box(0, .012, .06, .007, .007, .032), -.03, UP, new[] { .002, .002 }, false, .03, true, false), "a bar that runs through the head: its two ends are the eyes");
        }

        [Test]
        public void EveryShapeIsClosedToTheEyeAndLooksOutward()
        {
            foreach (Features.Kind kind in Enum.GetValues(typeof(Features.Kind)))
            {
                if (kind == Features.Kind.None) continue; foreach (bool upright in new[] { true, false }) foreach (bool other in new[] { true, false })
                {
                    var b = Box(0, 0, 0, .006, .015, .05, upright); if (other) for (int i = 0; i < 3; i++) b[1][i] = -b[1][i]; var p = new List<double[]>(); var n = new List<double[]>(); var tri = new List<int>(); Features.Make(kind, b, new[] { .001, .09 }, (x, l) => { p.Add(x); n.Add(l); return p.Count - 1; }, tri); Assert.Greater(tri.Count, 0); Assert.LessOrEqual(tri.Count / 3, 140, kind.ToString());
                    foreach (var l in n) Assert.AreEqual(1, Math.Sqrt(l[0] * l[0] + l[1] * l[1] + l[2] * l[2]), 1e-6); foreach (var x in p) for (int i = 0; i < 3; i++) Assert.Less(Math.Abs(x[i]), .075, kind + " as large as its box");
                    for (int t = 0; t < tri.Count; t += 3) { double[] a = p[tri[t]], c = p[tri[t + 1]], d = p[tri[t + 2]]; double ux = c[0] - a[0], uy = c[1] - a[1], uz = c[2] - a[2], vx = d[0] - a[0], vy = d[1] - a[1], vz = d[2] - a[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, on = 0; for (int i = 0; i < 3; i++) { var l = n[tri[t + i]]; on += l[0] * x + l[1] * y + l[2] * z; } Assert.Greater(on, 0, kind + " " + t); }
                }
            }
        }
    }
}
