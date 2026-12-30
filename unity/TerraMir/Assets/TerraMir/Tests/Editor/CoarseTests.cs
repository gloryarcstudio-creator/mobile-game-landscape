// Step U796 (Core/Coarse): copies of the models with fewer triangles.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CoarseTests
    {
        // a ball of so many rows, its corners shared; the upper half red, the lower green
        static void Ball(int rows, out float[] pos, out float[] nor, out float[] col, out int[] tri)
        {
            int n = rows * 2; var p = new List<float>(); var c = new List<float>(); var t = new List<int>(); for (int r = 0; r <= rows; r++) for (int k = 0; k < n; k++) { double u = Math.PI * r / rows, w = 2 * Math.PI * k / n; p.Add((float)(Math.Sin(u) * Math.Cos(w))); p.Add((float)Math.Cos(u)); p.Add((float)(Math.Sin(u) * Math.Sin(w))); c.AddRange(r * 2 < rows ? new[] { 1f, 0, 0, 1 } : new[] { 0f, 1, 0, 1 }); }
            for (int r = 0; r < rows; r++) for (int k = 0; k < n; k++) { int a = r * n + k, b = r * n + (k + 1) % n; if (r > 0) { t.Add(a); t.Add(b); t.Add(a + n); } if (r < rows - 1) { t.Add(b); t.Add(b + n); t.Add(a + n); } } pos = p.ToArray(); nor = p.ToArray(); col = c.ToArray(); tri = t.ToArray();
        }

        [Test]
        public void ABallStaysABall()
        {
            Ball(40, out var p, out var n, out var c, out var t); double cell = .15; var o = Coarse.Make(p, n, c, null, new[] { t }, cell); Assert.AreEqual(1, o.Tri.Count); Assert.Less(o.Triangles, t.Length / 3 / 3); Assert.Greater(o.Triangles, 300); Assert.AreEqual(o.From.Count * 3, o.Pos.Count); Assert.AreEqual(o.From.Count * 3, o.Nor.Count); Assert.AreEqual(o.From.Count * 4, o.Col.Count);
            for (int k = 0; k < o.From.Count; k++) { double x = o.Pos[k * 3], y = o.Pos[k * 3 + 1], z = o.Pos[k * 3 + 2]; Assert.AreEqual(1, Math.Sqrt(x * x + y * y + z * z), .03); Assert.Greater(x * o.Nor[k * 3] + y * o.Nor[k * 3 + 1] + z * o.Nor[k * 3 + 2], .85); }
            // no gap: by their places every edge has a triangle on both sides, and every triangle is seen from outside
            var place = new Dictionary<(float, float, float), int>(); int At(int k) { var q = (o.Pos[k * 3], o.Pos[k * 3 + 1], o.Pos[k * 3 + 2]); if (!place.TryGetValue(q, out int i)) place[q] = i = place.Count; return i; }
            var edges = new HashSet<(int, int)>(); var l = o.Tri[0]; for (int k = 0; k < l.Count; k += 3) { int a = At(l[k]), b = At(l[k + 1]), d = At(l[k + 2]); Assert.IsTrue(a != b && b != d && a != d); edges.Add((a, b)); edges.Add((b, d)); edges.Add((d, a)); } foreach (var (a, b) in edges) Assert.IsTrue(edges.Contains((b, a)));
        }

        [Test]
        public void ColoursDoNotRunIntoEachOther()
        {
            Ball(40, out var p, out var n, out var c, out var t); var o = Coarse.Make(p, n, c, null, new[] { t }, .3); for (int k = 0; k < o.From.Count; k++) { double r = o.Col[k * 4], g = o.Col[k * 4 + 1]; Assert.IsTrue(r > .99 && g < .01 || g > .99 && r < .01); } Assert.IsTrue(Enumerable.Range(0, o.From.Count).Any(k => o.Col[k * 4] > .5)); Assert.IsTrue(Enumerable.Range(0, o.From.Count).Any(k => o.Col[k * 4] < .5));
        }

        [Test]
        public void PatchesOfThePictureStayApart()
        {
            // two roofs of one normal and colour that take their paint from different patches of the picture (the houses of the snow land were green once)
            var p = new List<float>(); var n = new List<float>(); var mark = new List<int>(); var t = new List<int>(); for (int k = 0; k < 20; k++) for (int j = 0; j < 20; j++) { p.AddRange(new[] { k * .05f, 0f, j * .05f }); n.AddRange(new[] { 0f, 1, 0 }); mark.Add(Coarse.Mark(0, k < 10 ? .10 : .60, .4)); } for (int k = 0; k < 19; k++) for (int j = 0; j < 19; j++) if (k != 9) { int a = k * 20 + j; t.AddRange(new[] { a, a + 1, a + 20, a + 1, a + 21, a + 20 }); }
            var o = Coarse.Make(p.ToArray(), n.ToArray(), null, mark.ToArray(), new[] { t.ToArray() }, .2); var l = o.Tri[0]; Assert.Greater(l.Count, 0); for (int k = 0; k < l.Count; k += 3) Assert.IsTrue(l.Skip(k).Take(3).Select(i => o.From[i] / 20 < 10).Distinct().Count() == 1, "a triangle has one paint");
            Assert.AreNotEqual(Coarse.Mark(1, .1, .1), Coarse.Mark(2, .1, .1)); Assert.AreNotEqual(Coarse.Mark(1, .1, .1), Coarse.Mark(1, .1, .2)); Assert.AreEqual(Coarse.Mark(1, .101, .1), Coarse.Mark(1, .102, .1));
        }

        [Test]
        public void ASheetKeepsBothSidesAndPartsStayParts()
        {
            var p = new List<float>(); var n = new List<float>(); var one = new List<int>(); var two = new List<int>(); for (int s = 0; s < 2; s++) for (int k = 0; k < 11; k++) for (int j = 0; j < 11; j++) { p.AddRange(new[] { k * .1f, 0f, j * .1f }); n.AddRange(new[] { 0f, 1 - 2 * s, 0 }); }
            for (int k = 0; k < 10; k++) for (int j = 0; j < 10; j++) { int a = k * 11 + j; one.AddRange(new[] { a, a + 1, a + 11, a + 1, a + 12, a + 11 }); a += 121; two.AddRange(new[] { a, a + 11, a + 1, a + 1, a + 11, a + 12 }); }
            var o = Coarse.Make(p.ToArray(), n.ToArray(), null, null, new[] { one.Concat(two).ToArray(), two.ToArray() }, .25); Assert.AreEqual(2, o.Tri.Count); Assert.AreEqual(o.Tri[0].Count, 2 * o.Tri[1].Count); Assert.Greater(o.Tri[1].Count, 0);
        }

        // step U1071
        // step U1090: a berry has its four corners in one point, the shader draws them apart; from afar the berries were lost, now fewer and larger ones stay
        [TestCase(.02, 12, 1f)] [TestCase(.07, 6, 1.4142f)] [TestCase(.11, 4, 1.7321f)]
        public void BerriesStay(double cell, int left, float grown)
        {
            const int N = 12; var pos = new System.Collections.Generic.List<float>(); var tri = new System.Collections.Generic.List<int>(); var dots = new System.Collections.Generic.List<float>();
            for (int b = 0; b < N; b++) { for (int k = 0; k < 4; k++) { pos.Add(b * .01f); pos.Add(.5f); pos.Add(0); dots.Add(.03f); } foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) tri.Add(b * 4 + k); }
            int leaf = pos.Count / 3; foreach (float v in new[] { 0f, 0, 0, 1, 0, 0, 0, 1, 0 }) pos.Add(v); for (int k = 0; k < 3; k++) { tri.Add(leaf + k); dots.Add(0); }
            Assert.AreEqual(1, Coarse.Make(pos.ToArray(), null, null, null, new[] { tri.ToArray() }, cell).Triangles, "without a word about them only the leaf is left");
            var c = Coarse.Make(pos.ToArray(), null, null, null, new[] { tri.ToArray() }, cell, dots.ToArray()); Assert.AreEqual(left * 2 + 1, c.Triangles); Assert.AreEqual(left * 4 + 3, c.From.Count); Assert.AreEqual(c.From.Count * 3, c.Pos.Count); Assert.AreEqual(c.From.Count * 4, c.Col.Count);
            Assert.AreEqual(grown > 1 ? left * 4 : 0, c.Grown.Count); foreach (var g in c.Grown) Assert.AreEqual(grown, g.Value, .001f); for (int k = 0; k < c.From.Count; k++) if (dots[c.From[k]] > 0) Assert.AreEqual(pos[c.From[k] * 3], c.Pos[k * 3], 1e-6f, "where it hung");
        }

        [Test]
        public void AFineScreenAndASlowPhoneTakeCoarserCopies()
        {
            Assert.AreEqual(Coarse.POINTS, Coarse.Cube); foreach (double dpi in new[] { 0.0, -1, 96, 160, 300 }) Assert.AreEqual(Coarse.POINTS, Coarse.Sized(dpi, false), 1e-9, "a screen of " + dpi); Assert.AreEqual(3.0, Coarse.Sized(420, false), .05); Assert.AreEqual(Coarse.MOST, Coarse.Sized(560, false)); Assert.AreEqual(Coarse.Sized(420, false) * Coarse.LEAN, Coarse.Sized(420, true), 1e-9);
            double was = 0; for (double dpi = 100; dpi < 700; dpi += 20) { double c = Coarse.Sized(dpi, false); Assert.GreaterOrEqual(c, was); was = c; if (dpi >= 300) Assert.Less(c / dpi * 25.4, .20, "a fifth of a millimetre at most"); }
            try { int fine = Coarse.Level(300); Coarse.Cube = 4.4; Assert.Greater(Coarse.Level(300), fine); } finally { Coarse.Cube = Coarse.POINTS; }
        }

        [Test]
        public void TheSmallerTheCoarser()
        {
            Assert.AreEqual(-1, Coarse.Level(500)); Assert.AreEqual(Coarse.CELLS.Length - 1, Coarse.Level(4)); int was = 9; for (double p = 1; p < 400; p++) { int k = Coarse.Level(p); Assert.LessOrEqual(k, was); if (k >= 0) Assert.LessOrEqual(p / Coarse.CELLS[k], Coarse.POINTS, "a cube is hardly larger than two points"); was = k; }
        }

        // step U1132: a hand two points long was still drawn with all its two hundred triangles, by the hundred
        [TestCase(1.0, 1.0)]        // a head
        [TestCase(.45, 1.0)]        // a leg
        public void WhatIsAFewPointsLongKeepsItsShapeWithFewTriangles(double wide, double high)
        {
            const int A = 18, R = 12; var pos = new List<float>(); var tri = new List<int>(); for (int r = 0; r <= R; r++) for (int a = 0; a < A; a++) { double v = Math.PI * r / R, w = 2 * Math.PI * a / A; pos.Add((float)(Math.Sin(v) * Math.Cos(w) * wide)); pos.Add((float)(-Math.Cos(v) * high)); pos.Add((float)(Math.Sin(v) * Math.Sin(w) * wide)); }
            for (int r = 0; r < R; r++) for (int a = 0; a < A; a++) { int k = r * A + a, n = r * A + (a + 1) % A; tri.Add(k); tri.Add(k + A); tri.Add(n); tri.Add(n); tri.Add(k + A); tri.Add(n + A); }
            double along = 2 * Math.Sqrt(high * high + 2 * wide * wide); int was = tri.Count / 3; foreach (double cells in Coarse.CELLS.Where(c => c <= 10)) { var c = Coarse.Make(pos.ToArray(), null, null, null, new[] { tri.ToArray() }, along / cells); Assert.Less(c.Triangles, was, "fewer at " + cells); was = c.Triangles; Assert.Greater(was, 3, "it does not vanish");
                double tall = Enumerable.Range(0, c.Pos.Count / 3).Max(k => c.Pos[k * 3 + 1]) - Enumerable.Range(0, c.Pos.Count / 3).Min(k => c.Pos[k * 3 + 1]); Assert.Greater(tall, 2 * high * .55, "nearly as tall at " + cells); } Assert.LessOrEqual(was, 60, "at the far end");
        }
    }
}
