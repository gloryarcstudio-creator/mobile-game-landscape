using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U733: the boards of the birds' wings become wings
    public sealed class PlumageTests
    {
        static void Board(List<double> p, List<double> c, double x0, double x1, double y0, double y1, double z0, double z1, double shade)
        {
            var q = new[] { new[] { x0, y0, z0 }, new[] { x1, y0, z0 }, new[] { x1, y1, z0 }, new[] { x0, y1, z0 }, new[] { x0, y0, z1 }, new[] { x1, y0, z1 }, new[] { x1, y1, z1 }, new[] { x0, y1, z1 } };
            foreach (var f in new[] { new[] { 0, 3, 2, 1 }, new[] { 4, 5, 6, 7 }, new[] { 0, 1, 5, 4 }, new[] { 3, 7, 6, 2 }, new[] { 0, 4, 7, 3 }, new[] { 1, 2, 6, 5 } }) foreach (int k in new[] { 0, 1, 2, 0, 2, 3 }) { p.AddRange(q[f[k]]); c.Add(shade); c.Add(shade); c.Add(shade); }
        }
        readonly List<double> p = new List<double>(), c = new List<double>(), pos = new List<double>(), nor = new List<double>(), col = new List<double>(); readonly List<int> tri = new List<int>();
        bool Shape() { pos.Clear(); nor.Clear(); col.Clear(); tri.Clear(); return Plumage.Shape(p, c, pos, nor, col, tri); }
        [SetUp] public void Clean() { p.Clear(); c.Clear(); }

        [Test]
        public void AWingKeepsItsLengthAndNarrowsToTheTip()
        {
            Board(p, c, 0, .4, -.005, .005, -.05, .05, .5); Assert.IsTrue(Shape()); int n = pos.Count / 3; Assert.AreEqual(n * 3, nor.Count); Assert.AreEqual(n * 3, col.Count);
            double far = Enumerable.Range(0, n).Max(k => pos[k * 3]), near = Enumerable.Range(0, n).Min(k => pos[k * 3]); Assert.AreEqual(.4, far, 1e-6); Assert.AreEqual(0, near, 1e-6);
            double Wide(double a, double b) { var z = Enumerable.Range(0, n).Where(k => pos[k * 3] >= a && pos[k * 3] <= b).Select(k => pos[k * 3 + 2]).ToList(); return z.Max() - z.Min(); }
            Assert.Greater(Wide(.1, .2), .1); Assert.Less(Wide(.399, .401), .03); Assert.Less(Enumerable.Range(0, n).Max(k => Math.Abs(pos[k * 3 + 1])), .06);
        }

        [Test]
        public void EveryTriangleLooksOutwards()
        {
            foreach (bool turned in new[] { false, true }) foreach (int side in new[] { 1, -1 })
            {
                Clean(); double a = side > 0 ? 0 : -.4, b = side > 0 ? .4 : 0; if (turned) Board(p, c, -.05, .05, -.005, .005, a, b, .5); else Board(p, c, a, b, -.005, .005, -.05, .05, .5); Assert.IsTrue(Shape());
                for (int t = 0; t < tri.Count; t += 3)
                {
                    int i = tri[t] * 3, j = tri[t + 1] * 3, q = tri[t + 2] * 3; var u = new double[3]; var v = new double[3]; for (int x = 0; x < 3; x++) { u[x] = pos[j + x] - pos[i + x]; v[x] = pos[q + x] - pos[i + x]; }
                    var f = new[] { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] }; double size = Math.Sqrt(f.Sum(x => x * x)), dot = 0; if (size < 1e-8) continue; for (int x = 0; x < 3; x++) dot += f[x] / size * (nor[i + x] + nor[j + x] + nor[q + x]) / 3;
                    Assert.Greater(dot, .2, (turned ? "z" : "x") + side + " " + t);
                }
            }
        }

        [Test]
        public void TwoWingsLeaveRoomForTheBodyAndKeepTheirColours()
        {
            Board(p, c, .05, .25, -.004, .004, -.03, .03, .9); Board(p, c, .25, .35, -.004, .004, -.03, .03, .1); Board(p, c, -.25, -.05, -.004, .004, -.03, .03, .9); Board(p, c, -.35, -.25, -.004, .004, -.03, .03, .1); Assert.IsTrue(Shape());
            for (int k = 0; k < pos.Count / 3; k++) { double x = Math.Abs(pos[k * 3]); Assert.GreaterOrEqual(x, .05 - 1e-6); if (x < .22) Assert.Greater(col[k * 3], .6); if (x > .28) Assert.Less(col[k * 3], .2); }
        }

        [Test]
        public void AFoldedWingAndAShortOneStayAsTheyAre()
        {
            Board(p, c, -.008, .008, -.07, 0, -.06, .06, .5); Assert.IsFalse(Shape()); Clean(); Board(p, c, 0, .014, -.0006, .0006, -.003, .003, .5); Assert.IsFalse(Shape());       // (since step U764 a wing of .05 is shaped too: LeafletsTests)
        }

        [Test]
        public void ALargeWingHasFeathersThatStandApartAtItsTip()
        {
            Board(p, c, 0, .4, -.005, .005, -.05, .05, .5); Assert.IsTrue(Shape()); int large = tri.Count; bool Over(double x, double z)     // step U795: is there anything of the wing over this place
            {
                for (int t = 0; t < tri.Count; t += 3) { double X(int k) => pos[tri[t + k] * 3] - x; double Z(int k) => pos[tri[t + k] * 3 + 2] - z; double a = X(0) * Z(1) - X(1) * Z(0), b = X(1) * Z(2) - X(2) * Z(1), d = X(2) * Z(0) - X(0) * Z(2); if (a > 0 && b > 0 && d > 0 || a < 0 && b < 0 && d < 0) return true; } return false;
            }
            for (double x = .03; x < .30; x += .01) for (double z = -.03; z < .02; z += .01) Assert.IsTrue(Over(x + .0003, z + .0002), "no gap at " + x + " " + z);
            int most = 0; for (double low = -.10; low < 0; low += .004) { int turns = 0; bool was = false; for (double x = .2; x < .4; x += .001) { bool now = Over(x, low + (x - .2) * .11); if (now != was) turns++; was = now; } most = Math.Max(most, turns); } Assert.GreaterOrEqual(most, 6, "at least three of them apart");
            Clean(); Board(p, c, 0, .12, -.005, .005, -.02, .02, .5); Assert.IsTrue(Shape()); Assert.Less(tri.Count, large * .6, "a small one has fewer (step U878)"); Assert.Greater(tri.Count, large * .3); Clean(); Board(p, c, 0, .05, -.002, .002, -.01, .01, .5); Assert.IsTrue(Shape()); int tiny = tri.Count; Assert.Less(tiny, large * .4, "a tiny one fewer still"); Clean(); Board(p, c, 0, .03, -.002, .002, -.008, .008, .5); Assert.IsTrue(Shape()); Assert.Less(tri.Count, tiny * .4, "the smallest is one piece");
        }

        [Test]
        public void TheModelsOfTheGameAreAllRead()
        {
            int shaped = 0; foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes))
            {
                if (Plumage.Whole(b.Type)) { var w = new List<int>(); var body = new List<int>(); Plumage.Boards(b.Pos, w, body); Assert.GreaterOrEqual(w.Count, 72, b.Type); Assert.GreaterOrEqual(body.Count, 36, b.Type); Assert.AreEqual(b.N, w.Count + body.Count, b.Type); continue; }
                if (!Plumage.Is(b.Type)) continue; Clean(); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); for (int q = 0; q < 3; q++) c.Add(b.Col[k * 3 + q]); }
                if (!Shape()) continue; shaped++; foreach (double v in pos) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in nor) Assert.IsFalse(double.IsNaN(v), b.Type);
                for (int x = 0; x < 3; x += 2) { double lo = p.Where((_, k) => k % 3 == x).Min(), hi = p.Where((_, k) => k % 3 == x).Max(), size = Math.Max(hi - lo, .05); Assert.Greater(pos.Where((_, k) => k % 3 == x).Min(), lo - size * .6, b.Type); Assert.Less(pos.Where((_, k) => k % 3 == x).Max(), hi + size * .6, b.Type); }
            }
            Assert.Greater(shaped, 80);
        }

        // step U878: the feathers of a black wing are told from each other by their sheen, a brown one stays brown, a light one keeps its colour
        [Test]
        public void EveryFeatherIsToldFromTheNext()
        {
            (double least, double most, double red, double blue) Lights(double r, double g, double b)
            {
                Clean(); Board(p, c, 0, .12, -.005, .005, -.02, .02, 0); for (int k = 0; k < c.Count; k += 3) { c[k] = r; c[k + 1] = g; c[k + 2] = b; } Assert.IsTrue(Shape()); double least = 9, most = 0, red = 0, blue = 0;
                for (int k = 0; k < col.Count; k += 3) { double l = (col[k] + col[k + 1] + col[k + 2]) / 3; least = Math.Min(least, l); most = Math.Max(most, l); red += col[k]; blue += col[k + 2]; } return (least, most, red, blue);
            }
            var black = Lights(.01, .01, .01); Assert.Greater(black.most, black.least + .03); Assert.Less(black.most, .08, "still black"); Assert.Greater(black.blue, black.red, "a cold sheen");
            var brown = Lights(.12, .06, .025); Assert.Greater(brown.red, brown.blue * 2.5, "brown"); Assert.Greater(brown.most, brown.least * 1.3); var white = Lights(.9, .9, .88); Assert.Greater(white.most, .9); Assert.Greater(white.least, .5); Assert.Less(white.least, .75, "a shade between two feathers");
        }
    }
}
