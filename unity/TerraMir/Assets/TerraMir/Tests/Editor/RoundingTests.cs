// The boxes of the page's animals with round edges (step U727).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RoundingTests
    {
        // BoxGeometry's twelve triangles, the box turned and moved
        static float[] Box(double w, double h, double d, double turn = .4)
        {
            var L = new List<float>(); double c = Math.Cos(turn), s = Math.Sin(turn);
            for (int f = 0; f < 6; f++)
            {
                int n = f / 2, u = (n + 1) % 3, v = (n + 2) % 3; double g = f % 2 == 0 ? 1 : -1; var q = new double[4][];
                for (int k = 0; k < 4; k++) { var p = new double[3]; p[n] = g; p[u] = (k == 1 || k == 2 ? 1 : -1) * g; p[v] = k > 1 ? 1 : -1; double x = p[0] * w / 2, y = p[1] * h / 2, z = p[2] * d / 2; q[k] = new[] { x * c + z * s + 3, y + 1, -x * s + z * c - 2 }; }
                foreach (int k in new[] { 0, 1, 3, 1, 2, 3 }) for (int i = 0; i < 3; i++) L.Add((float)q[k][i]);
            }
            return L.ToArray();
        }

        static void Check(double w, double h, double d, int corners, int triangles)
        {
            double[] o = new double[3], a = new double[3], b = new double[3], c = new double[3]; var p = Box(w, h, d); Assert.IsTrue(Rounding.Box(p, 0, o, a, b, c)); Assert.AreEqual(3, o[0], 1e-5); Assert.AreEqual(1, o[1], 1e-5); Assert.AreEqual(-2, o[2], 1e-5); Assert.AreEqual(Math.Min(w, Math.Min(h, d)), Rounding.Least(a, b, c), 1e-5);
            foreach (bool turn in new[] { false, true })
            {
                var pos = new List<float>(); var nor = new List<float>(); var tri = new List<int>(); Rounding.Make(o, a, b, c, Rounding.LIVING, turn, pos, nor, tri); Assert.AreEqual(corners, pos.Count / 3); Assert.AreEqual(triangles, tri.Count / 3); Assert.AreEqual(pos.Count, nor.Count);
                for (int i = 0; i < 3; i++) { float lo = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + i]), hi = Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + i]); if (i == 1) { Assert.AreEqual(1 - h / 2, lo, 1e-4, "it stands where it stood"); Assert.AreEqual(1 + h / 2, hi, 1e-4); } }
                for (int k = 0; k < nor.Count; k += 3) { Assert.AreEqual(1, Math.Sqrt(nor[k] * nor[k] + nor[k + 1] * nor[k + 1] + nor[k + 2] * nor[k + 2]), 1e-4); Assert.Greater(nor[k] * (pos[k] - 3) + nor[k + 1] * (pos[k + 1] - 1) + nor[k + 2] * (pos[k + 2] + 2), 0, "the light comes from outside"); }
                // closed, and every triangle on the same side
                var edges = new Dictionary<(string, string), int>(); string At(int k) => $"{pos[k * 3]:0.0000} {pos[k * 3 + 1]:0.0000} {pos[k * 3 + 2]:0.0000}".Replace("-0.0000", "0.0000");
                for (int t = 0; t < tri.Count; t += 3)
                {
                    int i = tri[t] * 3, j = tri[t + 1] * 3, q = tri[t + 2] * 3; double ux = pos[j] - pos[i], uy = pos[j + 1] - pos[i + 1], uz = pos[j + 2] - pos[i + 2], vx = pos[q] - pos[i], vy = pos[q + 1] - pos[i + 1], vz = pos[q + 2] - pos[i + 2];
                    Assert.AreEqual(!turn, (uy * vz - uz * vy) * (pos[i] - 3) + (uz * vx - ux * vz) * (pos[i + 1] - 1) + (ux * vy - uy * vx) * (pos[i + 2] + 2) > 0); for (int e = 0; e < 3; e++) { var g = (At(tri[t + e]), At(tri[t + (e + 1) % 3])); edges.TryGetValue(g, out int n); edges[g] = n + 1; }
                }
                foreach (var g in edges) { Assert.AreEqual(1, g.Value); Assert.IsTrue(edges.ContainsKey((g.Key.Item2, g.Key.Item1)), "a hole at " + g.Key); }
            }
        }

        [Test] public void ASmallBoxGetsABevel() => Check(.06, .1, .02, 24, 44);
        [Test] public void ALargeOneIsRounder() => Check(.2, .06, .3, 96, 108);
        [Test] public void ANeckIsRound() => Check(.07, .25, .065, 216, 300);          // step U763
        [Test] public void AHeadIsRoundToo() => Check(.2, .17, .22, 216, 300);

        [Test]
        public void OtherShapesAreLeftAlone()
        {
            double[] o = new double[3], a = new double[3], b = new double[3], c = new double[3]; var p = Box(.2, .1, .3); Assert.IsFalse(Rounding.Box(p, 3, o, a, b, c), "the end is missing");
            for (int k = 0; k < p.Length; k += 3) if (p[k + 1] > 1) p[k] = 3 + (p[k] - 3) * .8f; Assert.IsFalse(Rounding.Box(p, 0, o, a, b, c), "narrower at the top"); Assert.IsFalse(Rounding.Box(new float[108], 0, o, a, b, c), "nothing at all");
        }

        [Test]
        public void TheLegsOfTheBisonReachItsBody()
        {
            var m = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(b => b.Type == "rs_bis_body"); var all = new List<double[][]>(); for (int k = 0; k < m.N; k += Rounding.CORNERS) { var q = new[] { new double[3], new double[3], new double[3], new double[3] }; Assert.IsTrue(Rounding.Box(m.Pos, k, q[0], q[1], q[2], q[3])); all.Add(q); }
            double High(double[][] q) => Math.Abs(q[1][1]) + Math.Abs(q[2][1]) + Math.Abs(q[3][1]); double Top(double[][] q) => q[0][1] + High(q); double Foot(double[][] q) => q[0][1] - High(q);
            var was = all.Select(q => (Top(q), Foot(q))).ToList(); Assert.AreEqual(.22, was[4].Item1, 1e-3); Rounding.Stand(all, Rounding.LIVING);
            for (int k = 0; k < all.Count; k++) { Assert.AreEqual(was[k].Item2, Foot(all[k]), 1e-6, "it stands where it stood"); if (k >= 4 && k < 8) Assert.Greater(Top(all[k]), .25); else Assert.AreEqual(was[k].Item1, Top(all[k]), 1e-6, "box " + k); }
        }

        [Test]
        public void AnimalsAreRounderThanThings()
        {
            Assert.AreEqual(Rounding.LIVING, Rounding.Share("cow", true)); Assert.AreEqual(Rounding.LIVING, Rounding.Share("rs_bis_body", true)); Assert.AreEqual(Rounding.LIVING, Rounding.Share("rs_hrs_head", true)); Assert.AreEqual(Rounding.STRIPED, Rounding.Share("boar_pig", true));
            Assert.AreEqual(Rounding.MADE, Rounding.Share("rs_psd_bench", true)); Assert.AreEqual(Rounding.MADE, Rounding.Share("rs_pl_horse", true), "a saw horse"); Assert.AreEqual(Rounding.MADE, Rounding.Share("kb_stick", true)); Assert.AreEqual(Rounding.MADE, Rounding.Share("cow", false));
        }

        [Test]
        public void TheCowIsMadeOfBoxes()
        {
            var cow = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(m => m.Type == "cow"); double[] o = new double[3], a = new double[3], b = new double[3], c = new double[3]; int n = 0;
            for (int k = 0; k < cow.N;) if (Rounding.Box(cow.Pos, k, o, a, b, c)) { n++; k += Rounding.CORNERS; } else k += 3; Assert.AreEqual(19, n);
        }
    }
}
