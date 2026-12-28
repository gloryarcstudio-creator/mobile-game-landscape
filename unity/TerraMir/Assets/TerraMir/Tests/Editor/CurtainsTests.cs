using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1039: curtains and a gleam in the windows (Core/Joinery), flowers with round petals (Core/Shrubs), the merry-go-round in teal on its round of stones
    public class CurtainsTests
    {
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public Sculpt M; public Shape() { M = new Sculpt(P, N, C, T); }
            public void Whole(string what)
            {
                int n = P.Count / 3; Assert.Greater(n, 0, what); Assert.AreEqual(P.Count, N.Count, what); Assert.AreEqual(P.Count, C.Count, what); Assert.IsTrue(T.All(k => k >= 0 && k < n), what); Assert.IsFalse(P.Concat(N).Concat(C).Any(v => double.IsNaN(v) || double.IsInfinity(v)), what);
                for (int k = 0; k < N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(N[k] * N[k] + N[k + 1] * N[k + 1] + N[k + 2] * N[k + 2]), .02, what);
            }
            // the way a triangle looks
            public double[] Way(int t) { double[] a = At(T[t]), b = At(T[t + 1]), c = At(T[t + 2]); double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2]; return Sculpt.Unit(new[] { uy * vz - uz * vy, uz * vx - ux * vz, ux * vy - uy * vx }); }
            public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] };
        }
        static Shape Of(string type)
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).FirstOrDefault(q => q.Type == type); var s = new Shape(); if (b == null) Assert.IsTrue(Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T), type); else Assert.IsTrue(Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type); return s;
        }

        // a window of the island's own houses: its pane looks to the side (1, 0), to the front or somewhere between
        [TestCase(0)] [TestCase(1.5707963267948966)] [TestCase(-1.5707963267948966)] [TestCase(2.4)]
        public void CurtainsHangBetweenTheGlassAndTheBars(double turn)
        {
            double nx = Math.Sin(turn), nz = Math.Cos(turn), half = .112, high = .115; var pane = new[] { .4 * nx + .1, .5, .4 * nz - .2, nx, nz, half, high }; var s = new Shape(); Joinery.Veil(s.M, pane, 3); s.Whole("veil"); Assert.That(s.T.Count / 3, Is.InRange(60, 160));
            double left = 0, right = 0; for (int k = 0; k < s.P.Count / 3; k++)
            {
                var p = s.At(k); double dx = p[0] - pane[0], dz = p[2] - pane[2], u = dx * nz - dz * nx, y = p[1] - pane[1], n = dx * nx + dz * nz; Assert.Less(Math.Abs(u), half, "beside the pane"); Assert.Less(Math.Abs(y), high, "over the pane"); Assert.That(n, Is.InRange(.001, .0095), "behind the bars, which stand from .010 on"); left = Math.Min(left, u); right = Math.Max(right, u);
            }
            Assert.Less(left, -half * .9); Assert.Greater(right, half * .9);
            for (int t = 0; t < s.T.Count; t += 3) { var w = s.Way(t); Assert.Greater(w[0] * nx + w[2] * nz, .9, "every fold looks out of doors"); }
        }

        [Test]
        public void TheMiddleOfAWindowStaysFree()
        {
            var s = new Shape(); Joinery.Veil(s.M, new[] { 0, .5, 0, 0, 1, .112, .115 }, 1); int cloth = 0; for (int k = 0; k < s.P.Count / 3; k++) { var p = s.At(k); if (p[2] < .003) continue; cloth++; if (p[1] < .5 + .115 * .5) Assert.Greater(Math.Abs(p[0]), .012, "one can still look in"); } Assert.Greater(cloth, 60);
        }

        [Test]
        public void OnlyWindowsGetCurtains()
        {
            Assert.IsTrue(Joinery.Glazed(new[] { 0, .5, 0, 0, 1, .112, .115 }), "a house's"); Assert.IsTrue(Joinery.Glazed(new[] { 0, .5, 0, 0, 1, .25, .15 }), "the tea house's"); Assert.IsFalse(Joinery.Glazed(new[] { 0, .5, 0, 0, 1, .03, .03 }), "a lantern"); Assert.IsFalse(Joinery.Glazed(new[] { 0, .5, 0, 0, 1, .5, .4 }));
        }

        // the evening's light stands behind the cloth and before the glass, so that the curtains are seen against it
        [Test]
        public void TheCurtainsAreSeenAgainstTheLight()
        {
            var all = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes; int windows = 0; foreach (string type in new[] { "bld_school", "bld_bakery", "bld_inn", "bld_weaver", "bld_museum" })
            {
                var m = all.First(q => q.name == type); var found = Joinery.Find(m.pos, m.col, type).Where(q => !q.Door).ToList(); var s = new Shape(); Joinery.Make(m.pos, m.col, s.P, s.N, s.C, s.T, type); s.Whole(type);
                foreach (var w in found)
                {
                    windows++; int a = w.Thin, b = 2 - a; double front = w.Out > 0 ? w.Of.Hi[a] : w.Of.Lo[a], light = (Joinery.Glow(w)[a] - front) * w.Out; Assert.That(light, Is.InRange(.002, .0055), type); int behind = 0, before = 0;
                    for (int k = 0; k < s.P.Count / 3; k++) { var p = s.At(k); double n = (p[a] - front) * w.Out; if (n < -.001 || n > .0068 || p[b] < w.Of.Lo[b] || p[b] > w.Of.Hi[b] || p[1] < w.Of.Lo[1] || p[1] > w.Of.Hi[1] || Math.Abs(s.N[k * 3 + a]) < .5) continue; if (n > light + .0005) before++; else if (n < light - .0005) behind++; }
                    Assert.Greater(before, 60, type + ": the cloth"); Assert.GreaterOrEqual(behind, 8, type + ": the gleam");
                }
            }
            Assert.Greater(windows, 8);
        }

        [Test]
        public void PetalsHaveShoulders()
        {
            var s = new Shape(); Shrubs.Bloom(s.M, new[] { 0.0, 0, 0 }, new[] { 0.0, 1, 0 }, .02, 5, new[] { .9, .3, .5 }, new[] { .95, .75, .2 }, .3, 1); s.Whole("bloom"); Assert.AreEqual(5 * 4 + 5, s.T.Count / 3); double far = 0; for (int k = 0; k < s.P.Count; k += 3) far = Math.Max(far, Math.Sqrt(s.P[k] * s.P[k] + s.P[k + 2] * s.P[k + 2])); Assert.That(far, Is.InRange(.017, .0205));
            // near its end a petal is still broad: two corners at .88 of its length, far apart
            var end = Enumerable.Range(0, s.P.Count / 3).Select(s.At).Where(p => { double r = Math.Sqrt(p[0] * p[0] + p[2] * p[2]); return r > .0155 && r < .0180; }).ToList(); Assert.AreEqual(10, end.Count); double wide = end.Max(p => end.Where(q => Math.Abs(q[0] - p[0]) + Math.Abs(q[2] - p[2]) > 1e-9).Min(q => Math.Sqrt((q[0] - p[0]) * (q[0] - p[0]) + (q[2] - p[2]) * (q[2] - p[2])))); Assert.Greater(wide, .003);
        }

        [Test]
        public void TheMerryGoRoundIsTealAndStandsOnStones()
        {
            var stones = Of("dec_35"); stones.Whole("dec_35"); Assert.AreEqual(0, stones.Rest.Count, "nothing is left of the grey disc"); Assert.Less(stones.T.Count / 3, 2600);
            double far = 0, high = 0; for (int k = 0; k < stones.P.Count / 3; k++) { var p = stones.At(k); far = Math.Max(far, Math.Sqrt(p[0] * p[0] + p[2] * p[2])); high = Math.Max(high, p[1]); } Assert.That(far, Is.InRange(.46, .50)); Assert.That(high, Is.InRange(.036, .046), "its floor begins at .044");
            for (int k = 0; k < stones.P.Count / 3; k++) { var p = stones.At(k); if (p[1] > .035) Assert.Greater(Math.Sqrt(p[0] * p[0] + p[2] * p[2]), .39, "no stone comes up through the floor"); }
        }
    }
}
