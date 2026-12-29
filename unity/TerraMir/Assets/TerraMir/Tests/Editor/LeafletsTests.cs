// Step U764 (Core/Leaflets, Core/Plumage, Core/Blades): leaves, petals, feathers, seeds and the wings of insects, bats and small birds instead of flat boards.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class LeafletsTests
    {
        // a box of twelve triangles as the page's models have them
        static void Box(List<float> p, List<float> c, double x, double y, double z, double w, double h, double d, double r, double g, double b)
        {
            double[][] v = { new[] { -1.0, -1, -1 }, new[] { 1.0, -1, -1 }, new[] { 1.0, 1, -1 }, new[] { -1.0, 1, -1 }, new[] { -1.0, -1, 1 }, new[] { 1.0, -1, 1 }, new[] { 1.0, 1, 1 }, new[] { -1.0, 1, 1 } };
            int[] t = { 0, 2, 1, 0, 3, 2, 4, 5, 6, 4, 6, 7, 0, 1, 5, 0, 5, 4, 3, 7, 6, 3, 6, 2, 0, 4, 7, 0, 7, 3, 1, 2, 6, 1, 6, 5 };
            foreach (int k in t) { p.Add((float)(x + v[k][0] * w / 2)); p.Add((float)(y + v[k][1] * h / 2)); p.Add((float)(z + v[k][2] * d / 2)); c.Add((float)r); c.Add((float)g); c.Add((float)b); }
        }

        sealed class Made { public List<int> Rest = new List<int>(), Tri = new List<int>(); public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public double Lo(int g) => Pos.Where((_, k) => k % 3 == g).Min(); public double Hi(int g) => Pos.Where((_, k) => k % 3 == g).Max(); }
        static Made Of(string type, List<float> p, List<float> c) { var m = new Made(); Assert.IsTrue(Leaflets.Is(type), type); Assert.IsTrue(Leaflets.Shape(type, p, c, m.Rest, m.Pos, m.Nor, m.Col, m.Tri), type); Sound(m, type); return m; }

        static double[] Cross(double[] a, double[] b) => new[] { a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0] };

        // whole numbers, colours that can be shown, triangles that look where their light looks
        static void Sound(Made m, string type)
        {
            Assert.AreEqual(m.Pos.Count, m.Nor.Count, type); Assert.AreEqual(m.Pos.Count, m.Col.Count, type); Assert.IsTrue(m.Pos.Concat(m.Nor).All(x => !double.IsNaN(x) && Math.Abs(x) < 10), type); Assert.IsTrue(m.Col.All(x => x >= 0 && x <= 1), type); Assert.IsTrue(m.Tri.All(k => k >= 0 && k * 3 < m.Pos.Count), type); int off = 0;
            for (int t = 0; t < m.Tri.Count; t += 3)
            {
                int a = m.Tri[t] * 3, b = m.Tri[t + 1] * 3, d = m.Tri[t + 2] * 3; double[] V(int i, int j) => new[] { m.Pos[j] - m.Pos[i], m.Pos[j + 1] - m.Pos[i + 1], m.Pos[j + 2] - m.Pos[i + 2] }; var g = Cross(V(a, b), V(a, d)); double dot = 0; foreach (int k in new[] { a, b, d }) for (int i = 0; i < 3; i++) dot += g[i] * m.Nor[k + i]; if (dot < -1e-12) off++;
            }
            Assert.Less(off, m.Tri.Count / 3 * .04, type + " seen from outside"); Assert.Less(m.Tri.Count / 3, 1300, type);
        }

        [Test]
        public void ALeafHasAStemAndAPoint()
        {
            foreach (string type in new[] { "jy_leaf", "sng_leaf", "okp_leaf", "vx_bit", "ipe_petal" })
            {
                var p = new List<float>(); var c = new List<float>(); Box(p, c, 0, 0, 0, .08, .005, .05, .6, .3, .05); var m = Of(type, p, c); Assert.AreEqual(0, m.Rest.Count);
                Assert.AreEqual(.08, m.Hi(0) - m.Lo(0), .004, type); Assert.AreEqual(.05, m.Hi(2) - m.Lo(2), .008, type); Assert.Greater(m.Hi(1) - m.Lo(1), .006, type + " is not flat"); Assert.Greater(m.Lo(1), -.006, type + " does not sink into the ground");
                double Wide(double x) => Enumerable.Range(0, m.Pos.Count / 3).Where(k => Math.Abs(m.Pos[k * 3] - x) < .006).Select(k => Math.Abs(m.Pos[k * 3 + 2])).DefaultIfEmpty(0).Max(); Assert.Less(Math.Min(Wide(-.04), Wide(.04)), .014, type + " is narrow at one end");
            }
        }

        [Test]
        public void ASeedIsARoundNutWithAWing()
        {
            var p = new List<float>(); var c = new List<float>(); Box(p, c, 0, 0, 0, .027, .022, .038, .19, .08, .03); Box(p, c, .056, 0, .004, .095, .004, .034, .46, .16, .03); Box(p, c, .014, 0, -.006, .022, .004, .014, .25, .08, .02); var m = Of("kl_seed", p, c);
            CollectionAssert.IsEmpty(m.Rest, "step U1108: the nut is drawn round, as large as it was"); Assert.Greater(m.Hi(0), .10); Assert.AreEqual(-.0135, m.Lo(0), .003); Assert.AreEqual(-.011, m.Lo(1), .003);
        }

        [Test]
        public void ABeeHasBandsAndTwoWings()
        {
            var p = new List<float>(); var c = new List<float>(); Box(p, c, 0, 0, 0, .05, .05, .076, .89, .53, .03); Box(p, c, 0, 0, -.008, .066, .066, .018, .03, .02, .02); Box(p, c, -.034, .03, -.004, .055, .006, .03, .9, .94, 1); Box(p, c, .034, .03, -.004, .055, .006, .03, .9, .94, 1); var m = Of("bee", p, c);
            Assert.AreEqual(0, m.Rest.Count, "the black board is gone"); Assert.Less(m.Lo(0), -.055); Assert.Greater(m.Hi(0), .055); int turns = 0; double last = -1; foreach (int k in Enumerable.Range(0, m.Pos.Count / 3).Where(k => m.Pos[k * 3 + 1] < .02 && m.Pos[k * 3 + 2] < 0).OrderBy(k => m.Pos[k * 3 + 2])) { double g = m.Col[k * 3]; if (last >= 0 && Math.Abs(g - last) > .5) turns++; last = g; }
            Assert.GreaterOrEqual(turns, 3, "bands");
            p.Clear(); c.Clear(); Box(p, c, 0, 0, 0, .018, .009, .009, .81, .53, .03); Box(p, c, -.002, 0, 0, .004, .01, .01, .01, .01, .01); Box(p, c, 0, .006, 0, .012, .002, .02, .87, .9, .94); m = Of("shk_bee", p, c); Assert.AreEqual(m.Hi(2), -m.Lo(2), .002, "one board across the body is two wings");
        }

        [Test]
        public void ABatHasFingersAndBows()
        {
            var p = new List<float>(); var c = new List<float>(); Box(p, c, 0, 0, .08, .08, .004, .16, .04, .02, .01); Box(p, c, 0, 0, .15, .06, .004, .06, .04, .02, .01); var m = Of("bao_wing", p, c);
            Assert.AreEqual(.18, m.Hi(2) - m.Lo(2), .01); Assert.AreEqual(.08, m.Hi(0) - m.Lo(0), .012); double back = m.Lo(0); int far = Enumerable.Range(0, m.Pos.Count / 3).Count(k => m.Pos[k * 3] < back + .012); Assert.Greater(far, 0); Assert.Greater(Enumerable.Range(0, m.Pos.Count / 3).Count(k => m.Pos[k * 3] > back + .012 && m.Pos[k * 3] < back + .04), 6, "the skin hangs in bows between the fingers");
        }

        [Test]
        public void SmallAndUprightWingsAreWings()
        {
            var p = new List<double>(); var c = new List<double>(); void Board(double w, double h, double d) { var q = new List<float>(); var g = new List<float>(); Box(q, g, w / 2, 0, 0, w, h, d, .2, .2, .2); p = q.Select(x => (double)x).ToList(); c = g.Select(x => (double)x).ToList(); }
            Made Wing() { var m = new Made(); Assert.IsTrue(Plumage.Shape(p, c, m.Pos, m.Nor, m.Col, m.Tri)); Sound(m, "wing"); return m; }
            Board(.036, .004, .02); var small = Wing(); Assert.Less(small.Tri.Count / 3, 48, "a small wing is made of few triangles"); Assert.AreEqual(.036, small.Hi(0) - small.Lo(0), .003); Board(.32, .13, .009); var up = Wing(); Assert.AreEqual(.13, up.Hi(1) - up.Lo(1), .06, "it stays upright"); Assert.Less(up.Hi(2) - up.Lo(2), .06);
        }

        [Test]
        public void SpotsStayOnAWing()
        {
            var p = new List<float>(); var c = new List<float>(); Box(p, c, 0, 0, .045, .08, .006, .09, .04, .05, .06); int n = p.Count / 3; for (int k = 0; k < 20; k++) for (int i = 0; i < 3; i++) { double w = k + i * 2.1; p.Add((float)(.01 * Math.Cos(w))); p.Add((float)(.01 * Math.Sin(w * 1.3))); p.Add((float)(.04 + .01 * Math.Sin(w))); c.AddRange(new[] { .9f, .9f, .9f }); }
            var spots = new List<int>(); var boards = Plumage.Spots(p.ToArray(), spots); Assert.AreEqual(n, boards.Count); Assert.AreEqual(60, spots.Count); Assert.IsNull(Plumage.Spots(p.Take(n * 3).ToArray(), new List<int>()), "nothing on it");
        }

        [Test]
        public void AHangingWingEndsBehind()
        {
            var p = new List<float>(); var c = new List<float>(); Box(p, c, 0, -.032, 0, .016, .07, .13, .27, .04, .02); var m = new Made(); Assert.IsTrue(Blades.Is("rooster_wing") && !Plumage.Is("rooster_wing")); Assert.IsTrue(Blades.Shape("rooster_wing", p.ToArray(), c.ToArray(), m.Rest, m.Pos, m.Nor, m.Col, m.Tri)); Sound(m, "rooster_wing"); Assert.AreEqual(0, m.Rest.Count);
            double High(double from, double to) { var l = Enumerable.Range(0, m.Pos.Count / 3).Where(k => m.Pos[k * 3 + 2] >= from && m.Pos[k * 3 + 2] <= to).Select(k => m.Pos[k * 3 + 1]).ToList(); return l.Max() - l.Min(); } Assert.Greater(High(0, .05), 1.4 * High(m.Lo(2), m.Lo(2) + .02), "narrow behind, full in front");
        }
    }
}
