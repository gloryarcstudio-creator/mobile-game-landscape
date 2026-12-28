using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1031: the spinning wheel, the loom and the workbench (Core/Distaff)
    public class DistaffTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max(); public double Mean(int i) => C.Where((v, k) => k % 3 == i).Average();
            // the corners within a box
            public int In(double x0, double x1, double y0, double y1, double z0, double z1) { int n = 0; for (int k = 0; k < P.Count; k += 3) if (P[k] >= x0 && P[k] <= x1 && P[k + 1] >= y0 && P[k + 1] <= y1 && P[k + 2] >= z0 && P[k + 2] <= z1) n++; return n; }
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_69", 11500)] [TestCase("bare_69", 9500)] [TestCase("dec_74", 9500)] [TestCase("bare_74", 9000)] [TestCase("dec_79", 14500)] [TestCase("bare_79", 9500)] [TestCase("spinwheel", 1700)] [TestCase("spinyarn", 450)] [TestCase("spinthread", 20)]
        [TestCase("loombeater", 800)] [TestCase("loomshuttle", 450)] [TestCase("loomstrip", 450)] [TestCase("loomroll0", 1100)] [TestCase("loomroll3", 1100)] [TestCase("benchplane", 700)] [TestCase("shavingcurl", 80)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.LessOrEqual(s.T.Count / 3, most, type);
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type);
            if (type[3] != '_' && type[4] != '_') return; Assert.GreaterOrEqual(s.Low(1), -.03, "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .48); Assert.Less(Math.Max(s.High(2), -s.Low(2)), .44);
        }

        [Test]
        public void TheWheelTurnsBetweenItsPosts()
        {
            var bare = Of("bare_69"); var wheel = Of("spinwheel"); double wide = wheel.High(0), far = wheel.High(1); Assert.That(far, Is.InRange(.130, .142)); Assert.Greater(Herds.WHEEL_Y - far, .163, "over the board");
            for (int k = 0; k < bare.P.Count; k += 3)      // but for its axle, the posts that carry it and the cord on its rim
            {
                double x = bare.P[k] - Herds.WHEEL_X, y = bare.P[k + 1] - Herds.WHEEL_Y, z = bare.P[k + 2] - Herds.WHEEL_Z, r = Math.Sqrt(y * y + z * z); if (Math.Abs(x) < .0115 && r > .030 && r < .1330) Assert.Fail($"something stands in the wheel: {x:F3} {y:F3} {z:F3}");
            }
            Assert.Greater(wide, .020); var yarn = Of("spinyarn"); Assert.Less(yarn.High(1), .0255, "within the flanges of the bobbin"); Assert.Less(yarn.High(0) - yarn.Low(0), .0580);
        }

        [Test]
        public void TheThreadGoesThroughTheFingers()
        {
            var bare = Of("bare_69"); double Near(double x, double y, double z) => Enumerable.Range(0, bare.P.Count / 3).Min(k => Math.Sqrt(Math.Pow(bare.P[k * 3] - x, 2) + Math.Pow(bare.P[k * 3 + 1] - y, 2) + Math.Pow(bare.P[k * 3 + 2] - z, 2)));
            Assert.Less(Near(Herds.WOOL_X, Herds.WOOL_Y, Herds.WOOL_Z), .020, "it comes out of the wool"); Assert.Less(Near(Herds.BOBBIN_X - .040, Herds.BOBBIN_Y + .006, Herds.BOBBIN_Z), .020, "and goes into the spindle"); var f = new Folk.Person(); for (double t = 0; t < 8; t += .5) { var p = Handwork.Thread(f, t); Assert.That(p[0], Is.InRange(.019, .061)); Assert.Greater(p[1], Herds.BOBBIN_Y + .020); Assert.Less(p[1], Herds.WOOL_Y); }
        }

        [Test]
        public void TheClothLiesOnTheWarp()
        {
            var s = Of("bare_79"); var strip = Of("loomstrip"); Assert.AreEqual(.019, strip.High(2) - strip.Low(2), .002, "row lies by row"); Assert.Greater(strip.C.Max() - strip.C.Min(), .15, "a weave");
            for (int k = 0; k < Weaving.LOOM_ROWS; k++) { double z = Weaving.RowZ(k, 0), y = Weaving.LoomY(z); Assert.AreEqual(0, s.In(-.198, .198, y + .0105, y + .060, z - .004, z + .004), "nothing over the cloth at " + z); }
            var reed = Of("loombeater"); Assert.Less(reed.High(0), .270, "between the posts of the castle"); foreach (double bt in new[] { 0.0, 1 }) for (int n = 0; n < Weaving.LOOM_ROWS; n++) { double z = Weaving.BeaterZ(new Weaving.Loom { N = n, Bt = bt }); Assert.That(z, Is.InRange(-.215, .13)); }
            var done = new Weaving.Loom { N = Weaving.LOOM_ROWS, Done = 2.2 }; Assert.AreEqual(Weaving.Fell(done), Weaving.Edge(done), 1e-9); Assert.AreEqual(.12, Weaving.Hem(done), 1e-9); done.Done = 1.2; Assert.Less(Weaving.Edge(done), Weaving.Hem(done)); done.Done = .1; Assert.AreEqual(Weaving.ROLLED, Weaving.Edge(done), 1e-9, "all of it rolled up"); Assert.AreEqual(Weaving.ROLLED, Weaving.Hem(done), 1e-9);
            for (int a = 0; a < Herds.RUGS.Length; a++) { Assert.AreEqual(3, Herds.RUGS[a].Distinct().Count()); for (int b = 0; b < a; b++) Assert.Greater(Enumerable.Range(0, 3).Sum(i => Math.Abs(Of("loomroll" + a).Mean(i) - Of("loomroll" + b).Mean(i))), .02, "rugs to tell apart"); } Assert.AreEqual(Weaving.LOOM_PAL.Length, Herds.RUGS.Length);
        }

        [Test]
        public void TheWaysOfTheFlagsStayOffTheRugs()      // stripes of red, white and blue together look like a country's flag
        {
            foreach (var rug in Herds.RUGS) { var c = rug.Select(h => new[] { h >> 16 & 255, h >> 8 & 255, h & 255 }).ToArray(); bool red = c.Any(q => q[0] > 170 && q[1] < 90 && q[2] < 90), blue = c.Any(q => q[2] > 150 && q[0] < 90 && q[1] < 120); Assert.IsFalse(red || blue); }
        }

        [Test]
        public void TheBoardLiesUnderThePlane()
        {
            var s = Of("bare_74"); double top = 0; for (int k = 0; k < s.P.Count; k += 3) if (Math.Abs(s.P[k + 2] - Handwork.PLANE_Z) < .032 && s.P[k] > -.2685 && s.P[k] < .2285 && s.P[k + 1] < .26) top = Math.Max(top, s.P[k + 1]); Assert.AreEqual(Handwork.BENCH, top, .0015, "its sole on the board"); var plane = Of("benchplane"); Assert.GreaterOrEqual(plane.Low(1), -.0005);
            Assert.That(plane.High(1), Is.InRange(.075, .100)); Assert.AreEqual(0, s.In(-.24, .22, Handwork.BENCH + .004, .60, Handwork.PLANE_Z - .024, Handwork.PLANE_Z + .024), "a free way for it");
        }
    }
}
