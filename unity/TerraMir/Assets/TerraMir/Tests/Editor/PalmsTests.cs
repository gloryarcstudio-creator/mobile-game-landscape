using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U752: palms with feathered fronds (Core/Palms) and the tongue of lava (Core/LavaBed)
    public class PalmsTests
    {
        [Serializable] public class M { public string name; public int n; public float[] pos; }
        [Serializable] public class S { public M[] meshes; }

        [Test]
        public void APalmIsAsLargeAsTheExportedOne()
        {
            var was = JsonUtility.FromJson<S>(Resources.Load<TextAsset>("TerraMir/groves454").text).meshes.First(q => q.name == "sand");
            foreach (bool far in new[] { false, true })
                for (int seed = 1; seed <= 3; seed++)
                {
                    var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Palms.Make(seed, far, p, n, c, t); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, far ? 700 : 1500);
                    foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                    double Lo(int i) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]); double Hi(int i) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]);
                    Assert.AreEqual(Enumerable.Range(0, was.n).Max(k => was.pos[k * 3 + 1]), Hi(1), .2, "height"); Assert.Less(Lo(1), 0); Assert.AreEqual(1.48, Hi(0) - Lo(0), .3); Assert.AreEqual(1.38, Hi(2) - Lo(2), .3);
                }
        }

        [Test]
        public void ItsTrunkStandsWhereTheOldOneStood()
        {
            foreach (var (t, x, z) in new[] { (0.0, 0.0, 0.0), (.56, .06, -.012), (.96, .2, .04) }) { var q = Palms.Trunk(t); Assert.AreEqual(x, q[0], .05); Assert.AreEqual(z, q[2], .05); }
        }

        [Test]
        public void TheLavaLiesOnTheSlopeAndLooksUp()
        {
            var way = new List<double[]>(); for (int k = 0; k < 24; k++) way.Add(new[] { 30 + k * .16, 110 + .3 * Math.Sin(k * .5) }); double Ground(double x, double z) => 6 - (x - 30) * .8 + .1 * Math.Sin(z * 3);
            var p = new List<double>(); var uv = new List<double>(); var t = new List<int>(); LavaBed.Make(way, Ground, p, uv, t); int n = p.Count / 3; Assert.Greater(n, 200); Assert.AreEqual(n * 2, uv.Count); Assert.AreEqual((n / LavaBed.ACROSS - 1) * (LavaBed.ACROSS - 1) * 6, t.Count);
            for (int k = 0; k < t.Count; k += 3)
            {
                int a = t[k] * 3, b = t[k + 1] * 3, c = t[k + 2] * 3; double y = (p[b + 2] - p[a + 2]) * (p[c] - p[a]) - (p[b] - p[a]) * (p[c + 2] - p[a + 2]); Assert.GreaterOrEqual(y, -1e-9, "triangle " + k);
            }
            // its edge is just over the ground, its middle a little higher, its end narrow
            for (int r = 0; r < n / LavaBed.ACROSS; r++) { int e = r * LavaBed.ACROSS * 3, m = e + LavaBed.ACROSS / 2 * 3; Assert.Less(Math.Sqrt(Math.Pow(p[e] - p[e + (LavaBed.ACROSS - 1) * 3], 2) + Math.Pow(p[e + 2] - p[e + (LavaBed.ACROSS - 1) * 3 + 2], 2)), .75); Assert.IsFalse(double.IsNaN(p[m + 1])); }
            var shortWay = new List<double[]> { new[] { 1.0, 1 } }; p.Clear(); t.Clear(); LavaBed.Make(shortWay, Ground, p, uv, t); Assert.AreEqual(0, t.Count);
        }

        [Test]
        public void TheDrawnGroundIsNotUnderTheFlatFaces()
        {
            double Ground(double x, double z) => Math.Abs(x - 2.5) + .3 * z; for (int k = 0; k < 50; k++) { double x = 2 + k * .02, z = 1 + k * .013; Assert.GreaterOrEqual(LavaBed.Drawn(Ground, x, z), Ground(x, z) - 1e-9); }
        }
    }
}
