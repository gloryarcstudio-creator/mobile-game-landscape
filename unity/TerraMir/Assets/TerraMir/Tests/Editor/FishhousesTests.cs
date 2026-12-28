using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1045: the harbour's houses with real roofs, and the two who walk on its quay (Core/Fishhouses)
    public class FishhousesTests
    {
        static readonly BuildingMesh[] HOUSES = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/harbour").bytes).Where(b => Fishhouses.Which(b.Type) >= 0).OrderBy(b => b.Type).ToArray();
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static Shape Of(int house) { var s = new Shape(); Assert.IsTrue(Fishhouses.Strip(HOUSES[house], s.Rest, s.P, s.N, s.C, s.T)); return s; }
        static Shape Thing(string type) { var s = new Shape(); Assert.IsTrue(Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T), type); return s; }
        static void Sound(Shape s, int least, int most)
        {
            int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN));
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }
        // where a corner of the island lies in the house's own space
        static double[] Home(BuildingMesh b, double[] p) { var t = b.Matrix; double q = t[0] * t[0] + t[1] * t[1] + t[2] * t[2]; var d = new[] { p[0] - t[12], p[1] - t[13], p[2] - t[14] }; return Enumerable.Range(0, 3).Select(i => (d[0] * t[i * 4] + d[1] * t[i * 4 + 1] + d[2] * t[i * 4 + 2]) / q).ToArray(); }
        static int Rgb(IList<float> c, int k) { int rgb = 0; for (int i = 0; i < 3; i++) rgb = rgb << 8 | (int)Math.Round(Evening.ToSrgb(c[k * 3 + i]) * 255); return rgb; }

        [Test]
        public void ThreeHouses() { Assert.AreEqual(3, HOUSES.Length); for (int k = 0; k < 3; k++) Assert.AreEqual("harbour" + k, HOUSES[k].Type); foreach (var other in new[] { "harbour3", "harbour7", "hall", "" }) Assert.AreEqual(-1, Fishhouses.Which(other)); }

        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void Shapes(int house) => Sound(Of(house), 4000, 17500);

        // the corners come down where the house stands on the island: over its floor, and not far beyond the page's own eaves
        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void TheyStandOnTheIsland(int house)
        {
            var b = HOUSES[house]; var s = Of(house); var own = s.All.Select(p => Home(b, p)).ToList(); foreach (int i in new[] { 0, 2 }) Assert.Less(own.Max(p => Math.Abs(p[i])), 1.25, "xyz"[i] + " " + own.Min(p => p[i]) + " to " + own.Max(p => p[i])); Assert.GreaterOrEqual(own.Min(p => p[1]), Enumerable.Range(0, b.N).Min(k => (double)b.Pos[k * 3 + 1]) - .002, "nothing below the page's own"); Assert.Less(own.Max(p => p[1]), 3); double top = Enumerable.Range(0, b.N).Max(k => (double)b.Pos[k * 3 + 1]); Assert.AreEqual(top, own.Max(p => p[1]), .45);
        }

        // the walls, the door and the stilts stay the page's own; what covered the gables goes
        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void TheWedgeIsGone(int house)
        {
            var b = HOUSES[house]; var s = Of(house); Assert.That(s.Rest.Count, Is.InRange(b.N * .2, b.N * .97)); Assert.AreEqual(s.Rest.Count, s.Rest.Distinct().Count()); int roof = Fishhouses.ROOFS[house]; Assert.IsTrue(Enumerable.Range(0, b.N).Any(k => Rgb(b.Col, k) == roof), "the page has it"); Assert.IsFalse(s.Rest.Any(k => Rgb(b.Col, k) == roof), "and it goes");
            double low = Enumerable.Range(0, b.N).Min(k => (double)b.Pos[k * 3 + 1]); Assert.AreEqual(low, s.Rest.Min(k => (double)b.Pos[k * 3 + 1]), 1e-6, "the stilts stand");
        }

        // tiles on both slopes, one roof's colour, and the round window is one that is lit in the evening
        [TestCase(0)] [TestCase(1)] [TestCase(2)]
        public void TilesAndARoundWindow(int house)
        {
            var b = HOUSES[house]; var s = Of(house); double[] c = { Fishhouses.ROOFS[house] >> 16 & 255, Fishhouses.ROOFS[house] >> 8 & 255, Fishhouses.ROOFS[house] & 255 }; bool Tile(int k) { var q = Enumerable.Range(0, 3).Select(i => Evening.ToSrgb(s.C[k * 3 + i]) * 255 / c[i]).ToArray(); return q.Max() - q.Min() < .02 && q[0] > .5; }
            var tiles = Enumerable.Range(0, s.Count).Where(Tile).Select(k => Home(b, s.At(k))).ToList(); Assert.Greater(tiles.Count(p => p[0] > .1), 400); Assert.Greater(tiles.Count(p => p[0] < -.1), 400);
            double[] pane = { Fishhouses.PANE >> 16 & 255, Fishhouses.PANE >> 8 & 255, Fishhouses.PANE & 255 }; var glass = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(Evening.ToSrgb(s.C[k * 3 + i]) * 255 - pane[i]) < 2)).Select(k => Home(b, s.At(k))).ToList(); Assert.Greater(glass.Count, 8); Assert.AreEqual(0, glass.Average(p => p[0]), .02); Assert.IsTrue(glass.All(p => p[2] > .4 && Math.Abs(p[0]) < .12), "in the gable over the door");
        }

        // ---- the two on the quay
        [TestCase("quayman0")] [TestCase("quayman1")]
        public void TheyAreMadeLikeResidents(string who)
        {
            var s = Thing(who); Sound(s, 2500, 14000); Assert.That(s.All.Max(p => p[1]), Is.InRange(.47, .62)); Assert.Greater(s.All.Min(p => p[1]), -.03, "what they carry stays over the boards"); var leg = Thing("quayleg" + who.Last()); Sound(leg, 100, 1500); double foot = FigureShape.HIP_Y + leg.All.Min(p => p[1]); Assert.That(foot, Is.InRange(-.005, .035)); Assert.IsTrue(leg.All.All(p => Math.Abs(p[0]) < .05));
        }

        // the hat covers the hair; the rod keeps clear of its brim
        [Test]
        public void TheRodPassesTheHat() { var s = Thing("quayman0"); var rod = s.All.Where(p => p[2] < -.2).ToList(); Assert.Greater(rod.Count, 20); Assert.IsTrue(rod.All(p => p[0] < -.12)); Assert.IsFalse(s.All.Any(p => p[1] > .455 && p[1] < .47 && p[2] < 0 && p[2] > -.12 && p[0] < -.131 && p[0] > -.142)); }

        // they turn round step by step, go where they look, and no foot slides
        [TestCase(0)] [TestCase(1)]
        public void TheyWalkWhereTheyLook(int who)
        {
            double was = double.NaN, wx = 0, wz = 0, turned = 0, bx = 0, bz = 0; int steps = 0; double wasLeg = 0;
            for (double t = 0; t < 80; t += .05)
            {
                Bay.FisherPose(who, t, out double x, out _, out double z, out _, out _); Fishhouses.Stroll(who, t, out double rot, out double leg, out double sink); Assert.LessOrEqual(Math.Abs(leg), .43); Assert.That(sink, Is.InRange(0, .01));
                // the foot that stands: the one that goes back under the body
                double ahead = Fishhouses.LEG * Math.Sin(leg), fx = Math.Sin(rot), fz = Math.Cos(rot);
                if (!double.IsNaN(was))
                {
                    Assert.Less(Math.Abs(rot - was), .16, "no sudden turn"); turned += Math.Abs(rot - was); double vx = x - wx, vz = z - wz, v = Math.Sqrt(vx * vx + vz * vz); if (Math.Abs(Math.Cos(t * .16 + who)) > .2) Assert.Greater((vx * fx + vz * fz) / v, .999); if (leg * wasLeg < 0) steps++;
                }
                was = rot; wx = x; wz = z; bx = Math.Max(bx, x); bz = Math.Max(bz, ahead); wasLeg = leg;
            }
            Assert.AreEqual(4, turned / Math.PI, 1e-6, "round at each end, whole turns"); Assert.That(steps, Is.InRange(20, 40)); Assert.AreEqual(.04, bz, .002);
        }
    }
}
