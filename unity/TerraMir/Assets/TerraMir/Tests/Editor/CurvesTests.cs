// Rounder balls and barrels (step U728).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CurvesTests
    {
        const int S = 7;       // a place, a light, one number more

        // three points a triangle, the soft light over it
        static List<float> Lit(List<double[]> at, double angle = Creases.ANGLE)
        {
            int n = at.Count; var p = new float[n * 3]; var l = new float[n * 3]; for (int k = 0; k < n; k++) for (int q = 0; q < 3; q++) p[k * 3 + q] = (float)at[k][q];
            for (int t = 0; t < n; t += 3)
            {
                double[] a = at[t], b = at[t + 1], c = at[t + 2]; double ux = b[0] - a[0], uy = b[1] - a[1], uz = b[2] - a[2], vx = c[0] - a[0], vy = c[1] - a[1], vz = c[2] - a[2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx, d = Math.Sqrt(x * x + y * y + z * z);
                for (int k = t; k < t + 3; k++) { l[k * 3] = (float)(x / d); l[k * 3 + 1] = (float)(y / d); l[k * 3 + 2] = (float)(z / d); }
            }
            Creases.Soften(p, l, angle); var o = new List<float>(); for (int k = 0; k < n; k++) { for (int q = 0; q < 3; q++) o.Add(p[k * 3 + q]); for (int q = 0; q < 3; q++) o.Add(l[k * 3 + q]); o.Add(k % 3); } return o;
        }
        static void Quad(List<double[]> o, double[] a, double[] b, double[] c, double[] d) { o.Add(a); o.Add(b); o.Add(c); o.Add(a); o.Add(c); o.Add(d); }

        static List<double[]> Ball(double r, int round, int high)
        {
            var o = new List<double[]>(); double[] P(int i, int j) { double u = i % round * 2 * Math.PI / round, v = j * Math.PI / high; return j == 0 || j == high ? new[] { 0, j == 0 ? r : -r, 0.0 } : new[] { r * Math.Sin(v) * Math.Cos(u), r * Math.Cos(v), -r * Math.Sin(v) * Math.Sin(u) }; }
            for (int j = 0; j < high; j++) for (int i = 0; i < round; i++) { double[] a = P(i, j), b = P(i, j + 1), c = P(i + 1, j + 1), d = P(i + 1, j); if (j > 0) { o.Add(a); o.Add(c); o.Add(d); } if (j < high - 1) { o.Add(a); o.Add(b); o.Add(c); } else { o[o.Count - 2] = b; } }
            return o;
        }
        static List<double[]> Drum(double r, double h, int n, double top = 1)
        {
            var o = new List<double[]>(); double[] P(int i, double y, double w) { double u = i % n * 2 * Math.PI / n; return new[] { w * Math.Cos(u), y, -w * Math.Sin(u) }; }
            for (int i = 0; i < n; i++) { if (top > 0) Quad(o, P(i, 0, r), P(i + 1, 0, r), P(i + 1, h, r * top), P(i, h, r * top)); else { o.Add(P(i, 0, r)); o.Add(P(i + 1, 0, r)); o.Add(new[] { 0, h, 0 }); } if (top > 0) { o.Add(new[] { 0, h, 0 }); o.Add(P(i, h, r * top)); o.Add(P(i + 1, h, r * top)); } o.Add(new[] { 0.0, 0, 0 }); o.Add(P(i + 1, 0, r)); o.Add(P(i, 0, r)); }
            return o;
        }

        // every edge has its neighbour on the other side
        static void Closed(List<float> c)
        {
            var edges = new Dictionary<(string, string), int>(); string At(int k) => string.Join(" ", Enumerable.Range(0, 3).Select(q => Math.Round(c[k * S + q] * 5000)).Select(v => v == 0 ? 0 : v)); int n = c.Count / S;
            for (int k = 0; k < n; k++) { var e = (At(k), At(k - k % 3 + (k + 1) % 3)); edges.TryGetValue(e, out int m); edges[e] = m + 1; }
            foreach (var e in edges) { Assert.AreEqual(1, e.Value, "twice " + e.Key); Assert.IsTrue(edges.ContainsKey((e.Key.Item2, e.Key.Item1)), "a hole at " + e.Key); }
        }
        static double Far(List<float> c, int k) => Math.Sqrt(c[k * S] * c[k * S] + c[k * S + 1] * c[k * S + 1] + c[k * S + 2] * c[k * S + 2]);
        static double Side(List<float> c, int k) => Math.Sqrt(c[k * S] * c[k * S] + c[k * S + 2] * c[k * S + 2]);

        [Test]
        public void ABallGetsRounder()
        {
            var c = Lit(Ball(.2, 8, 6)); Closed(c); int before = c.Count / S / 3; double Flat() { double o = 1; for (int t = 0; t + 2 < c.Count / S; t += 3) { double x = 0, y = 0, z = 0; for (int k = t; k < t + 3; k++) { x += c[k * S] / 3; y += c[k * S + 1] / 3; z += c[k * S + 2] / 3; } o = Math.Min(o, Math.Sqrt(x * x + y * y + z * z) / .2); } return o; }
            double was = Flat(); Curves.Refine(c, S); Closed(c); Assert.Greater(c.Count / S / 3, before * 3); Assert.Greater(Flat(), was + .05); for (int k = 0; k < c.Count / S; k++) { Assert.AreEqual(.2, Far(c, k), .006, "on the ball"); Assert.AreEqual(1, Math.Sqrt(c[k * S + 3] * c[k * S + 3] + c[k * S + 4] * c[k * S + 4] + c[k * S + 5] * c[k * S + 5]), 1e-4); }
        }

        [Test]
        public void ABarrelGetsRounderAndItsLidWithIt()
        {
            var c = Lit(Drum(.3, .5, 8)); Closed(c); Curves.Refine(c, S); Closed(c); for (int k = 0; k < c.Count / S; k++) { double y = c[k * S + 1]; Assert.IsTrue(y > -1e-5 && y < .5 + 1e-5, "its height stays: " + y); double r = Side(c, k); Assert.IsTrue(r < 1e-5 || Math.Abs(r - .3) < .004, "on the rim: " + r); }
        }

        [Test]
        public void ASpikeStaysStraight()
        {
            var c = Lit(Drum(.1, .4, 8, 0), 65); Curves.Refine(c, S); Closed(c); for (int k = 0; k < c.Count / S; k++) Assert.Less(Side(c, k), .1 * (1 - c[k * S + 1] / .4) + .002);
        }

        [Test]
        public void SmallAndFlatThingsStay()
        {
            var c = Lit(Ball(.012, 8, 6)); int n = c.Count; Curves.Refine(c, S); Assert.AreEqual(n, c.Count, "too small to see");
            c = Lit(Drum(.3, .5, 4)); n = c.Count; Curves.Refine(c, S); Assert.AreEqual(n, c.Count, "a crate");
            // a roof of two slopes that the light runs over: no arch
            double[] a = { -.5, 0, .4 }, b = { .5, 0, .4 }, d = { .5, .15, 0 }, e = { -.5, .15, 0 }, f = { .5, 0, -.4 }, g = { -.5, 0, -.4 }; var L = new List<double[]>(); Quad(L, a, b, d, e); Quad(L, e, d, f, g); c = Lit(L); Assert.Greater(c[2 * S + 4], c[4]); n = c.Count; Curves.Refine(c, S); Assert.AreEqual(n, c.Count, "a roof");
            // tiles stay where they are, the drum beside them too
            c = Lit(Drum(.3, .5, 8)); for (int k = 0; k < c.Count / S; k++) c[k * S + 6] = Cladding.TILES; n = c.Count; Curves.Refine(c, S, Curves.LEAST, 6); Assert.AreEqual(n, c.Count, "tiles");
        }

        [Test]
        public void AlikeCornersBecomeOne()
        {
            var c = Lit(Ball(.2, 8, 6)); for (int k = 0; k < c.Count / S; k++) c[k * S + 6] = 0; int n = c.Count / S; var into = new List<float>(); var tri = new List<int>(); Curves.Join(c, S, into, tri); Assert.AreEqual(n, tri.Count); Assert.AreEqual(8 * 5 + 2, into.Count / S); for (int k = 0; k < n; k++) for (int q = 0; q < S; q++) Assert.AreEqual(c[k * S + q], into[tri[k] * S + q], 2e-3);
        }

        [Test]
        public void TheSheepAndItsBoxes()
        {
            var sheep = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(m => m.Type == "sheep"); var L = new List<double[]>(); for (int k = 0; k < sheep.N; k++) L.Add(new double[] { sheep.Pos[k * 3], sheep.Pos[k * 3 + 1], sheep.Pos[k * 3 + 2] });
            var c = Lit(L, Creases.LIVE); for (int k = 0; k < c.Count / S; k++) c[k * S + 6] = 0; var into = new List<float>(); var tri = new List<int>(); Curves.Shape(c, S, Rounding.LIVING, -1, into, tri); Assert.Greater(tri.Count, sheep.N); Assert.Less(into.Count / S, tri.Count / 2); Assert.IsTrue(tri.All(k => k >= 0 && k < into.Count / S));
            var kept = new List<float>(); var ends = new List<int>(); for (int k = 0; k < c.Count / S; k++) c[k * S + 6] = 1; Curves.Shape(c, S, Rounding.LIVING, 6, kept, ends); Assert.Less(ends.Count, tri.Count, "a box with boards on it keeps its edges");
        }
    }
}
