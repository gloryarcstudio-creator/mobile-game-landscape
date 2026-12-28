using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1021: the leaves of the trees, tubs and boxes of buildings and decorations (Core/Leafage)
    public class LeafageTests
    {
        sealed class Made { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public Barks.Coat On, Wood = new Barks.Coat(); }
        static IEnumerable<BuildingMesh> Models() => new[] { "buildings448", "restored", "decormesh" }.SelectMany(f => BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + f).bytes));
        static Made Of(BuildingMesh b, bool fine) { var r = new Made(); if (fine) Leafage.Listen(); Crowns.Strip(b.Type, b.Pos, b.Col, r.Rest, r.P, r.N, r.C, r.T, r.Wood); if (fine) r.On = Leafage.Refine(r.P, r.N, r.C, r.T); return r; }

        [Test]
        public void EveryGreenBladeBecomesALeafInItsPlace()
        {
            int trees = 0; foreach (var b in Models())
            {
                var was = Of(b, false); var now = Of(b, true); int old = was.P.Count / 3, n = now.P.Count / 3; if (now.On == null) { CollectionAssert.AreEqual(was.P, now.P, b.Type); CollectionAssert.AreEqual(was.T, now.T, b.Type); continue; }
                int leaves = now.On.V.Count(v => v == .98); Assert.AreEqual(old + leaves * 3, n, b.Type); Assert.AreEqual(was.T.Count + leaves * 12, now.T.Count, b.Type); Assert.AreEqual(n, now.N.Count / 3); Assert.AreEqual(n, now.C.Count / 3); Assert.IsTrue(now.T.All(k => k >= 0 && k < n)); Assert.IsFalse(now.P.Any(double.IsNaN)); if (leaves > 300) trees++;
                Assert.AreEqual(now.On.At.Count, now.On.At.Distinct().Count(), b.Type + ": a corner lies in two places of the picture"); Assert.IsEmpty(now.On.At.Intersect(now.Wood.At), b.Type + ": bark on a leaf");
                for (int i = 0; i < 3; i++) { double Hi(Made m, int s) => Enumerable.Range(0, m.P.Count / 3).Max(k => m.P[k * 3 + i] * s); foreach (int s in new[] { -1, 1 }) Assert.AreEqual(Hi(was, s), Hi(now, s), .03, b.Type + " side " + i); }
                Assert.Less(now.T.Count / 3, b.Type.StartsWith("dec_") ? 9000 : 16000, b.Type + ": triangles");
            }
            Assert.Greater(trees, 2);
        }

        [Test]
        public void ALeafIsBentAndHasItsVeins()
        {
            var b = Models().First(x => x.Type == "dec_48"); var m = Of(b, true); var at = new Dictionary<int, (double u, double v)>(); for (int k = 0; k < m.On.At.Count; k++) if (!m.On.Pale[k]) at[m.On.At[k]] = (m.On.U[k], m.On.V[k]); Assert.IsTrue(at.Values.All(q => q.u > 0 && q.u < 1 && q.v > 0 && q.v < 1));
            double[] Less(int k, int o) => Enumerable.Range(0, 3).Select(i => m.P[k * 3 + i] - m.P[o * 3 + i]).ToArray(); double Dot(double[] x, double[] y) => x[0] * y[0] + x[1] * y[1] + x[2] * y[2]; int faces = 0, front = 0;
            for (int t = 0; t < m.T.Count; t += 3)
            {
                int a = m.T[t], c = m.T[t + 1], e = m.T[t + 2]; int on = new[] { a, c, e }.Count(at.ContainsKey); Assert.IsTrue(on == 0 || on == 3); if (on == 0) continue; faces++;
                double[] x = Less(c, a), y = Less(e, a), g = { x[1] * y[2] - x[2] * y[1], x[2] * y[0] - x[0] * y[2], x[0] * y[1] - x[1] * y[0] }; Assert.Greater(Dot(g, g), 1e-14); double area = (at[c].u - at[a].u) * (at[e].v - at[a].v) - (at[c].v - at[a].v) * (at[e].u - at[a].u); Assert.Greater(Math.Abs(area), .01, "it lies on a line of the picture");
                double[] n = { m.N[a * 3], m.N[a * 3 + 1], m.N[a * 3 + 2] }; if (Math.Abs(Dot(g, n)) > .2 * Math.Sqrt(Dot(g, g) * Dot(n, n))) front++;
            }
            Assert.AreEqual(0, faces % 6); Assert.Greater(faces, 1000); Assert.Greater(front, faces * .8, "lit from its own side");
        }

        [Test]
        public void FeathersAndStrawStayAsTheyAre()
        {
            var straw = new double[] { .72, .52, .18 }; var green = new double[] { .20, .46, .06 }; foreach (var (c, more) in new[] { (straw, 0), (green, 3) })
            {
                var p = new List<double>(); var n = new List<double>(); var col = new List<double>(); var t = new List<int>(); Leafage.Listen(); var m = new Sculpt(p, n, col, t); Crowns.Blade(m, new double[] { 0, 1, 0 }, new double[] { 1, 0, 0 }, new double[] { 0, 1, 0 }, .1, c, 1); var far = new List<double>(p);
                var coat = Leafage.Refine(p, n, col, t); Assert.AreEqual(4 + more, p.Count / 3); Assert.AreEqual(more > 0 ? 6 : 2, t.Count / 3); Assert.AreEqual(more > 0, coat != null); for (int k = 0; k < 6; k++) Assert.AreEqual(far[k], p[k], "its foot and its tip");
                if (more == 0) continue; double top = Enumerable.Range(0, 7).Max(k => p[k * 3 + 1]); Assert.Greater(top, 1.004, "it is bent"); double Half(int s) => Enumerable.Range(0, 7).Max(k => p[k * 3 + 2] * s); Assert.AreEqual(Half(1), Half(-1), 1e-9); Assert.AreEqual(.0258, Half(1), .001);
                foreach (int k in new[] { 1, 4, 7, 10, 13, 16 }) { double[] A(int q) => new[] { p[t[q] * 3], p[t[q] * 3 + 2] }; double[] a = A(k - 1), b = A(k), e = A(k + 1); Assert.AreNotEqual(0, (b[0] - a[0]) * (e[1] - a[1]) - (b[1] - a[1]) * (e[0] - a[0])); }
            }
            // nobody listens: nothing is kept, nothing changes
            var p2 = new List<double>(); var n2 = new List<double>(); var c2 = new List<double>(); var t2 = new List<int>(); Crowns.Blade(new Sculpt(p2, n2, c2, t2), new double[] { 0, 0, 0 }, new double[] { 1, 0, 0 }, new double[] { 0, 1, 0 }, .1, green, 1); Assert.IsNull(Leafage.Refine(p2, n2, c2, t2)); Assert.AreEqual(4, p2.Count / 3);
        }
    }
}
