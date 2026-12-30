using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U990: the stable's horses, the cart and its driver (Core/Teamster) stand where the page's boxes stood
    public class TeamsterTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(); public int Count => P.Count / 3; public double Low(int i) { double r = 99; for (int k = i; k < P.Count; k += 3) r = Math.Min(r, P[k]); return r; } public double High(int i) { double r = -99; for (int k = i; k < P.Count; k += 3) r = Math.Max(r, P[k]); return r; } }
        static Shape Of(string type) { var s = new Shape(); Assert.IsTrue(Herds.Is(type), type); Assert.IsTrue(Herds.Shape(type, s.P, s.N, s.C, s.T), type); return s; }
        static MeshData Page(string name) => MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(d => d.name == name);

        [TestCase("own_stb_body", 3300)] [TestCase("own_stb_head", 2800)] [TestCase("own_crt_horse", 6000)] [TestCase("own_crt_head", 3500)] [TestCase("own_crt_body", 11000)] [TestCase("own_crt_bow", 3000)] [TestCase("own_crt_wheel", 3500)] [TestCase("own_crt_logs", 4000)] [TestCase("own_crt_hay", 8000)] [TestCase("own_crt_shaft", 120)] [TestCase("own_crt_rein", 60)]
        public void Sound(string type, int most)
        {
            var s = Of(type); Assert.That(s.Count, Is.InRange(12, most), type); Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.AreEqual(0, s.T.Count % 3); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count, type);
            foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type);
        }

        [TestCase("own_stb_body", "stb_hb0")] [TestCase("own_stb_head", "stb_hh0")] [TestCase("own_crt_wheel", "crt_wheel")] [TestCase("own_crt_logs", "crt_load")] [TestCase("own_crt_hay", "crt_hay")]
        public void AsLargeAsThePages(string type, string page)
        {
            var s = Of(type); var d = Page(page); for (int i = 0; i < 3; i++)
            {
                double low = 99, high = -99; for (int k = i; k < d.n * 3; k += 3) { low = Math.Min(low, d.pos[k]); high = Math.Max(high, d.pos[k]); } Assert.AreEqual(low, s.Low(i), .11, type + " " + i); Assert.AreEqual(high, s.High(i), .11, type + " " + i);
            }
        }

        [Test]
        public void TheWheelRunsOnTheGroundAndTheHorsesStandOnIt()
        {
            var w = Of("own_crt_wheel"); Assert.AreEqual(-Cart.WHEEL[1], w.Low(1), .008); Assert.AreEqual(Cart.WHEEL[1], w.High(1), .008); foreach (string h in new[] { "own_stb_body", "own_crt_horse" }) Assert.AreEqual(0, Of(h).Low(1), .004, h); Assert.Greater(Of("own_crt_body").Low(1), .10, "the cart itself hangs on its axle");
        }

        // the feet of a horse step, its back does not; the legs that stand across from each other go together
        [Test]
        public void TheHorsesWalk()
        {
            var g = Gait.Four(Herds.FEET_X, Herds.FEET_Z, Herds.FEET_WIDE, Herds.FEET_HIP); var s = Of("own_crt_horse"); int feet = 0; for (int k = 0; k < s.Count; k++)
            {
                double y = s.P[k * 3 + 1], w = g.Mark(s.P[k * 3], y, s.P[k * 3 + 2], out _); if (y > Herds.FEET_HIP) Assert.AreEqual(0, w, 1e-9); if (y < .02) { feet++; Assert.Greater(w, .8, "a foot"); }
            }
            Assert.Greater(feet, 30); double Turn(double x, double z) { Assert.Greater(g.Mark(x, .01, z, out double t), .8); return t; } double x0 = Herds.FEET_X, z0 = Herds.FEET_Z;
            double a = Turn(x0, z0), b = Turn(-x0, z0); Assert.AreEqual(Math.PI, Math.Abs(a - b), 1e-9, "the front legs by turns"); Assert.AreEqual(Turn(-x0, -z0), a + (Turn(-x0, -z0) - a), 1e-9); Assert.Less(Math.Abs(Math.Atan2(Math.Sin(Turn(-x0, -z0) - a), Math.Cos(Turn(-x0, -z0) - a))), .7, "a hind leg with the front one across from it");
        }

        // the horse fits between the shafts and its neck under the bow; the shafts begin at the cart and end at the bow's feet, the reins at the driver's hands
        [Test]
        public void TheHorseIsHarnessed()
        {
            var h = Of("own_crt_horse"); for (int i = 0; i <= 10; i++)
            {
                double t = i / 10.0, x = Herds.SHAFT_FROM[0] + (Herds.SHAFT_TO[0] - Herds.SHAFT_FROM[0]) * t, y = Herds.SHAFT_FROM[1] + (Herds.SHAFT_TO[1] - Herds.SHAFT_FROM[1]) * t, z = Herds.SHAFT_FROM[2] + (Cart.HORSE + Herds.SHAFT_TO[2] - Herds.SHAFT_FROM[2]) * t - Cart.HORSE;
                for (int k = 0; k < h.Count; k++) if (Math.Abs(h.P[k * 3 + 1] - y) < .02 && Math.Abs(h.P[k * 3 + 2] - z) < .02 && Math.Abs(z - .06) > .04 && z < .15) Assert.Less(Math.Abs(h.P[k * 3]), x - .006, "its flank at " + z);
            }
            var bow = Of("own_crt_bow"); double foot = 9; for (int k = 0; k < bow.Count; k++) foot = Math.Min(foot, Math.Sqrt(Math.Pow(bow.P[k * 3] - Herds.SHAFT_TO[0], 2) + Math.Pow(bow.P[k * 3 + 1] - Herds.SHAFT_TO[1], 2) + Math.Pow(bow.P[k * 3 + 2] - Herds.SHAFT_TO[2], 2))); Assert.Less(foot, .05);
            var head = Of("own_crt_head"); foreach (double nod in new[] { 0, .08, .15, .30 }) for (int k = 0; k < head.Count; k++)
            {
                double y = head.P[k * 3 + 1] * Math.Cos(nod) - head.P[k * 3 + 2] * Math.Sin(nod) + Stable.HEAD[1], z = head.P[k * 3 + 1] * Math.Sin(nod) + head.P[k * 3 + 2] * Math.Cos(nod) + Stable.HEAD[2]; if (Math.Abs(z - .178) < .02) { Assert.Less(y, .640, "under the bell"); Assert.Less(Math.Abs(head.P[k * 3]), .1); }
            }
            var cart = Of("own_crt_body"); double hand = 9; for (int k = 0; k < cart.Count; k++) hand = Math.Min(hand, Math.Sqrt(Math.Pow(cart.P[k * 3] - Herds.REIN_FROM[0], 2) + Math.Pow(cart.P[k * 3 + 1] - Herds.REIN_FROM[1], 2) + Math.Pow(cart.P[k * 3 + 2] - Herds.REIN_FROM[2], 2))); Assert.Less(hand, .020, "a hand at the rein");
        }

        // a load lies on the floor of the cart between its sides and behind who drives
        [TestCase("own_crt_logs")] [TestCase("own_crt_hay")]
        public void ALoadLiesInTheCart(string type)
        {
            var s = Of(type); Assert.That(s.Low(1), Is.InRange(.295, .33)); for (int k = 0; k < s.Count; k++) if (s.P[k * 3 + 1] < .43) { Assert.Less(Math.Abs(s.P[k * 3]), .215, type); Assert.Greater(s.P[k * 3 + 2], -.285, type); } Assert.Less(s.High(2), .20);
        }

        [Test]
        public void TheStablesYardIsMadeAnew()
        {
            var d = Page("bld_stable"); var s = new Shape(); var rest = new List<int>(); Assert.IsTrue(Fittings.Strip("bld_stable", d.pos, d.col, rest, s.P, s.N, s.C, s.T)); Assert.Less(rest.Count, d.n); Assert.That(s.Count, Is.InRange(1500, 38000)); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count);
            foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v)); var left = Sculpt.Split(rest.SelectMany(k => new[] { d.pos[k * 3], d.pos[k * 3 + 1], d.pos[k * 3 + 2] }).ToList(), rest.SelectMany(k => new[] { d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2] }).ToList());
            Assert.IsFalse(left.Any(q => q.Faces == 80 && q.Col[0] > q.Col[1]), "no balls for hay"); Assert.IsFalse(left.Any(q => q.Faces == 32), "no drum for a pail"); bool Near(double x, double y, double z) { for (int k = 0; k < s.Count; k++) if (Math.Abs(s.P[k * 3] - x) < .06 && Math.Abs(s.P[k * 3 + 1] - y) < .06 && Math.Abs(s.P[k * 3 + 2] - z) < .06) return true; return false; }
            Assert.IsTrue(Near(-1.4, .59, -.35), "hay on the rack"); Assert.IsTrue(Near(.7, .93, -.4), "hay in the loft"); Assert.IsTrue(Near(1.75, .05, .45), "the pail"); Assert.IsTrue(Near(-.15, .41, 1), "the saddle"); Assert.IsTrue(Near(-1.1, 1.91, -1.15), "the weathervane");
        }
    }
}
