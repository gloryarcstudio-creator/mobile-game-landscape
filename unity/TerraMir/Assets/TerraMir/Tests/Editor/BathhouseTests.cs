using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1034: the bath house, the jetty, the racks of skis and stilts (Core/Bathhouse), children on stilts (Core/Stiltwalk)
    public class BathhouseTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>();
            public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max();
            public IEnumerable<int> In(double x0, double x1, double y0, double y1, double z0, double z1) => Enumerable.Range(0, P.Count / 3).Where(k => P[k * 3] >= x0 && P[k * 3] <= x1 && P[k * 3 + 1] >= y0 && P[k * 3 + 1] <= y1 && P[k * 3 + 2] >= z0 && P[k * 3 + 2] <= z1);
        }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_32", 7000)] [TestCase("dec_53", 14500)] [TestCase("dec_90", 6500)] [TestCase("dec_94", 9500)]
        [TestCase("bathpane", 2)] [TestCase("stiltpole0", 320)] [TestCase("stiltpole1", 320)] [TestCase("stiltpole2", 320)] [TestCase("stiltstep", 200)] [TestCase("fishrod", 1900)] [TestCase("fishline", 20)] [TestCase("fishfloat", 220)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); Assert.AreEqual(0, s.Rest.Count, "nothing of the page's is left"); int n = s.P.Count / 3; Assert.Greater(n, 0); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(1, most));
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            if (type[3] != '_' || type == "dec_32") return; Assert.That(s.Low(1), Is.InRange(-.05, .01), "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .55); Assert.Less(Math.Max(s.High(2), -s.Low(2)), .55);
        }

        [Test]
        public void TheLightStandsInTheWindow()
        {
            var house = Of("dec_53"); double x = Bathhouse.PANE_X, y = Bathhouse.PANE_Y, z = Bathhouse.PANE_Z, w = Bathhouse.PANE_W, h = Bathhouse.PANE_H;
            Assert.AreEqual(0, house.In(x - w * .4, x + w * .4, y - h * .4, y + h * .4, z + .02, .6).Count(), "nothing before the glass"); Assert.Greater(house.In(x - w - .03, x + w + .03, y - h - .03, y + h + .03, z - .02, z + .03).Count(), 8, "a frame round it");
        }

        [Test]
        public void TheJettyStandsInTheWater()
        {
            var s = Of("dec_32"); Assert.Less(s.Low(1), -.4, "its piles go down"); Assert.Greater(s.High(2), .94); Assert.Greater(s.High(1), Bathhouse.LAMP_Y, "a lantern on a pile");
            // boards from the land to the end, whose tops lie where the fisher sits
            for (double z = -.2; z < .9; z += .155) Assert.Greater(s.In(-.22, .22, .045, .06, z - .08, z + .08).Count(), 7, "a board at " + z); Assert.AreEqual(0, s.In(-.12, .12, .07, .6, .45, 1.2).Count(), "room for whoever sits there");
        }

        [Test]
        public void TheChildStandsOnItsStilts()
        {
            var step = Of("stiltstep"); var pole = Of("stiltpole0"); Assert.AreEqual(Stiltwalk.LONG, pole.High(1), 1e-9); Assert.AreEqual(0, step.High(1), .001, "the sole lies on it");
            for (double a = 0; a < 6.3; a += .1)
                for (int k = 0; k < 2; k++)
                {
                    int s = k == 1 ? -1 : 1; Grips.At hand = Stiltwalk.Hand(a, k), at = Stiltwalk.Step(a, k), top = Stiltwalk.Top(a, k), foot = Stiltwalk.Foot(a, k, .333);
                    double dx = hand.X - s * Grips.ARM_X, dy = hand.Y - Grips.ARM_Y; Assert.Less(Math.Sqrt(dx * dx + dy * dy + hand.Z * hand.Z), FigureShape.ARM * 1.15, "within reach");
                    foreach (var p in new[] { at, top, foot }) Assert.Greater(p.X * s, .08, "beside the leg and the body"); Assert.Greater(at.X * s - step.High(0) / Stiltwalk.SIZE, -.01); Assert.Less(at.X * s - step.High(0) / Stiltwalk.SIZE, FigureShape.HIP_X, "the step comes under the leg");
                    // stiff: its three places lie on one line
                    double u = (at.Y - foot.Y) / (top.Y - foot.Y); Assert.AreEqual(foot.Z + (top.Z - foot.Z) * u, at.Z, 1e-9); Assert.IsTrue(foot.Y >= -.333 && foot.Y < -.30);
                    Assert.AreEqual(Stiltwalk.Swing(a, k), -Stiltwalk.Swing(a, 1 - k), 1e-9, "one forward, one back");
                }
            // the lower end stays where it was put down while the child goes on: .32 round a ring of .62, 4.4 strides
            double from = Stiltwalk.Foot(Math.PI / 2, 0, .333).Z, to = Stiltwalk.Foot(Math.PI * 1.5, 0, .333).Z; Assert.AreEqual(0, Stiltwalk.Raised(Math.PI, 0), 1e-9); Assert.AreEqual(.32 * .62 * Math.PI / 4.4, (from - to) * Stiltwalk.SIZE, .012);
            // in the world: a child that looks to +x has its left hand at -z
            var h = new Kids.Kid { X = 5, Z = 7, Y = 2, Rot = Math.PI / 2, Grow = 1 }; Stiltwalk.World(h, new Grips.At(.1, .2, .3), out double x, out double y, out double z); Assert.AreEqual(5.18, x, 1e-6); Assert.AreEqual(2.12, y, 1e-6); Assert.AreEqual(6.94, z, 1e-6);
            Assert.IsFalse(Stiltwalk.On(h)); h.St = "play"; h.Pk = Strides.T_STILTS; Assert.IsTrue(Stiltwalk.On(h));
        }

        [Test]
        public void TheRodAndItsFloat()
        {
            var rod = Of("fishrod"); Assert.AreEqual(Herds.ROD_TIP[1], rod.High(1), .012); Assert.AreEqual(Herds.ROD_TIP[2], rod.High(2), .012); var f = new Folk.Person { Fishing = true, Rest = true };
            foreach (var g in new[] { new[] { .050, .222, .116 }, new[] { .050, .270, .172 } }) Assert.IsTrue(rod.In(g[0] - .02, g[0] + .02, g[1] - .02, g[1] + .02, g[2] - .02, g[2] + .02).Any(), "where the hands are");
            f.FishT = 5; Assert.AreEqual(Waterwheel.WaterY(3) + .010, Jetty.Float(f, 3), 1e-9); double low = 9; for (f.FishT = Jetty.BITE; f.FishT > 0; f.FishT -= .02) low = Math.Min(low, Jetty.Float(f, 3)); Assert.Less(low, Waterwheel.WaterY(3) - .03, "it goes under when a fish bites");
        }
    }
}
