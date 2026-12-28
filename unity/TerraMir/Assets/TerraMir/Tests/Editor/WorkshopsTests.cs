using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1040: the workshops with timbers in their walls and roofs laid tile by tile (Core/Workshops)
    public class WorkshopsTests
    {
        static readonly MeshData[] ALL = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes;
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Pos, Col;
            public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3;
            // what the page's model keeps, as Core/Joinery sees it afterwards
            public (float[] p, float[] c) Left() { var p = new float[Rest.Count * 3]; var c = new float[Rest.Count * 3]; for (int k = 0; k < Rest.Count; k++) for (int i = 0; i < 3; i++) { p[k * 3 + i] = Pos[Rest[k] * 3 + i]; c[k * 3 + i] = Col[Rest[k] * 3 + i]; } return (p, c); }
        }
        static Shape Of(string type)
        {
            var m = ALL.First(q => q.name == type); var s = new Shape { Pos = (float[])m.pos.Clone(), Col = m.col }; Hips.Straighten(type, s.Pos); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(Fittings.Strip(type, s.Pos, s.Col, s.Rest, s.P, s.N, s.C, s.T), type); Planks.Grain(s.P, 1); Leafage.Refine(s.P, s.N, s.C, s.T); s.Rest.Sort(); return s;
        }
        // whether a corner has the roof's colour, in whatever shade
        static bool Laid(Shape s, int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .46; }
        static Sculpt.Part Tent(Shape s) => Sculpt.Split(s.Pos, s.Col).First(q => q.Faces == 12 && q.Hi[1] > 1 && q.Half(0) > .5);

        [TestCase("bld_weaver", 15000)] [TestCase("bld_bakery", 16500)] [TestCase("bld_carpenter", 14000)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(5000, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v)));
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")]
        public void TheRoofIsWhereThePageHadIt(string type)
        {
            var s = Of(type); var tent = Tent(s); Assert.IsFalse(tent.At.Any(s.Rest.Contains), "the tent of four sides is gone"); int rgb = Workshops.Roof("Building " + type); for (int i = 0; i < 3; i++) Assert.AreEqual(rgb >> 16 - 8 * i & 255, Evening.ToSrgb(tent.Col[i]) * 255, 1.01, "its colour stays");
            var tiles = Enumerable.Range(0, s.Count).Where(k => Laid(s, k, rgb)).Select(s.At).ToList(); Assert.Greater(tiles.Count, 3000); Assert.AreEqual(tent.Hi[1], tiles.Max(p => p[1]), .035, "the ridge");
            foreach (int i in new[] { 0, 2 }) { Assert.AreEqual(tent.Lo[i], tiles.Min(p => p[i]), .06, "how far it reaches"); Assert.AreEqual(tent.Hi[i], tiles.Max(p => p[i]), .06, "how far it reaches"); }
        }

        // every tile, in whatever shade it lies there, is known by the brush and takes the new colour; the timbers keep theirs
        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")]
        public void TheTilesCanBePainted(string type)
        {
            var s = Of(type); var tent = Tent(s); int rgb = Workshops.Roof(type), n = s.Count; var paint = new float[n * 3]; for (int k = 0; k < paint.Length; k++) paint[k] = (float)Evening.ToSrgb(s.C[k]); var stuff = new Paintwork.Stuff[s.T.Count / 3]; var area = new double[stuff.Length]; for (int t = 0; t < stuff.Length; t++) { stuff[t] = Paintwork.Stuff.Plain; area[t] = 1; }
            Assert.Less(Paintwork.Of(paint, s.T, stuff, area, true).Roof, 0, "without a word nobody knows which of it is the roof"); var plan = Paintwork.Of(paint, s.T, stuff, area, true, rgb); Assert.AreEqual(rgb, plan.Roof); int roof = 0, other = 0;
            for (int k = 0; k < n; k++)
            {
                double r = paint[k * 3] * 255 / (rgb >> 16 & 255); if (!Laid(s, k, rgb)) { if (!Paintwork.New(plan, k, 0, 7, out _, out _, out _)) other++; continue; }
                roof++; Assert.IsTrue(Paintwork.New(plan, k, 0, 7, out float x, out float y, out float z), "corner " + k); Assert.AreEqual((Paintwork.ROOFS[6] >> 8 & 255) / 255.0 * r, y, .02, "its shade stays");
            }
            Assert.Greater(roof, 3000); Assert.Greater(other, 3000);
        }

        // doors and windows are found on the walls as before, and no timber lies across them
        [TestCase("bld_weaver", 3)] [TestCase("bld_bakery", 1)] [TestCase("bld_carpenter", 3)]
        public void NoTimberCrossesADoorOrAWindow(string type, int windows)
        {
            var s = Of(type); var (p, c) = s.Left(); var all = Joinery.Find(p, c, type); Assert.AreEqual(1, all.Count(q => q.Door)); Assert.AreEqual(windows, all.Count(q => !q.Door));
            foreach (var w in all)
            {
                int a = w.Thin, b = 2 - a; double front = w.Out > 0 ? w.Of.Hi[a] : w.Of.Lo[a]; for (int t = 0; t < s.T.Count; t += 3)
                {
                    double u0 = 9, u1 = -9, y0 = 9, y1 = -9, n0 = 9, n1 = -9; for (int k = 0; k < 3; k++) { var q = s.At(s.T[t + k]); double n = (q[a] - front) * w.Out; u0 = Math.Min(u0, q[b]); u1 = Math.Max(u1, q[b]); y0 = Math.Min(y0, q[1]); y1 = Math.Max(y1, q[1]); n0 = Math.Min(n0, n); n1 = Math.Max(n1, n); }
                    if (n1 < -.04 || n0 > .06) continue; double lap = Math.Min(u1, w.Of.Hi[b]) - Math.Max(u0, w.Of.Lo[b]), up = Math.Min(y1, w.Of.Hi[1]) - Math.Max(y0, w.Of.Lo[1]); Assert.IsFalse(lap > .012 && up > .06, $"{type}: a timber before the {(w.Door ? "door" : "window")} at {u0:F2}..{u1:F2}, {y0:F2}..{y1:F2}");
                }
            }
        }

        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")]
        public void TilesLieOverOneAnotherAndLookUp(string type)
        {
            var s = Of(type); int rgb = Workshops.Roof(type), up = 0, down = 0; for (int t = 0; t < s.T.Count; t += 3)
            {
                int k = s.T[t]; if (!Laid(s, k, rgb) || s.N[k * 3 + 1] < .3) continue; double[] p = s.At(k), q = s.At(s.T[t + 1]), z = s.At(s.T[t + 2]); double ny = (q[2] - p[2]) * (z[0] - p[0]) - (q[0] - p[0]) * (z[2] - p[2]); if (ny > 0) up++; else down++;
            }
            Assert.Greater(up, 900); Assert.AreEqual(0, down);
        }

        [Test]
        public void OnlyTheseHaveSuchARoof()
        {
            Assert.AreEqual(0x7D6AA8, Workshops.Roof("Building bld_weaver")); Assert.AreEqual(0xA8553A, Workshops.Roof("bld_bakery")); Assert.AreEqual(-1, Workshops.Roof("Building bld_house_v0")); Assert.AreEqual(-1, Workshops.Roof("weaver"));
        }
    }
}
