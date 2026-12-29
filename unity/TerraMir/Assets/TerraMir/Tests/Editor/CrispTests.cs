// Step U1125 (Core/Crisp): where two paints meet there is a line and no cloud, and nothing else of the model has changed.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CrispTests
    {
        static double Area(List<double> p, int a, int b, int c)
        {
            double ux = p[b * 3] - p[a * 3], uy = p[b * 3 + 1] - p[a * 3 + 1], uz = p[b * 3 + 2] - p[a * 3 + 2], vx = p[c * 3] - p[a * 3], vy = p[c * 3 + 1] - p[a * 3 + 1], vz = p[c * 3 + 2] - p[a * 3 + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx; return Math.Sqrt(x * x + y * y + z * z) / 2;
        }
        static double Whole(List<double> p, List<int> t) { double sum = 0; for (int k = 0; k + 2 < t.Count; k += 3) sum += Area(p, t[k], t[k + 1], t[k + 2]); return sum; }
        static double Far(List<double> c, int a, int b) { double sum = 0; for (int i = 0; i < 3; i++) { double d = Evening.ToSrgb(c[a * 3 + i]) - Evening.ToSrgb(c[b * 3 + i]); sum += d * d; } return Math.Sqrt(sum); }
        static double Long(List<double> p, int a, int b) { double sum = 0; for (int i = 0; i < 3; i++) { double d = p[a * 3 + i] - p[b * 3 + i]; sum += d * d; } return Math.Sqrt(sum); }
        // the skin on which paints run into one another. A little is left beside edges shorter than SHORT
        static double Smeared(List<double> p, List<double> c, List<int> t) { double sum = 0; for (int k = 0; k + 2 < t.Count; k += 3) { bool some = false; for (int e = 0; e < 3; e++) { int a = t[k + e], b = t[k + (e + 1) % 3]; some |= Far(c, a, b) >= Crisp.APART && Long(p, a, b) > Crisp.SHORT * 1.0001; } if (some) sum += Area(p, t[k], t[k + 1], t[k + 2]); } return sum; }

        static void Check(string what, List<double> p, List<double> n, List<double> c, List<int> t)
        {
            double was = Whole(p, t); int faces = t.Count; double smeared = Smeared(p, c, t); var paints = new HashSet<(double, double, double)>(); for (int k = 0; k < c.Count; k += 3) paints.Add((c[k], c[k + 1], c[k + 2])); int corners = p.Count;
            bool cut = Crisp.Cut(p, n, c, t); Assert.AreEqual(smeared > 0, cut, what); Assert.LessOrEqual(Smeared(p, c, t), smeared * .01, what + ": paints still run into one another"); Assert.AreEqual(was, Whole(p, t), was * 1e-6 + 1e-12, what + ": its skin is whole"); if (faces > 6) Assert.LessOrEqual(t.Count, faces * 2.2, what + ": too many faces"); Assert.AreEqual(p.Count, n.Count, what); Assert.AreEqual(p.Count, c.Count, what);
            for (int k = corners; k < c.Count; k += 3) { Assert.IsTrue(paints.Contains((c[k], c[k + 1], c[k + 2])), what + ": a paint that was not there"); Assert.AreEqual(1, Math.Sqrt(n[k] * n[k] + n[k + 1] * n[k + 1] + n[k + 2] * n[k + 2]), 1e-6, what); } foreach (int k in t) Assert.Less(k, p.Count / 3, what);
        }

        [Test]
        public void TheThingsOfTheScenesHaveEdges()
        {
            foreach (string type in Crisp.Things) { Assert.IsTrue(Herds.Is(type), type); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(type, p, n, c, t); Check(type, p, n, c, t); }
        }

        [Test]
        public void DecorationsHaveEdges()
        {
            foreach (int k in new[] { 50, 59, 60, 72, 75, 78, 79, 83, 85, 94 }) { var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Ornaments.Strip("dec_" + k, new float[0], new float[0], new List<int>(), p, n, c, t), "dec_" + k); Check("dec_" + k, p, n, c, t); }
        }

        [Test]
        public void OneTwoOrThreePaints()
        {
            double[] red = { .8, .05, .05 }, blue = { .05, .1, .8 }, white = { .9, .9, .9 }, pale = { .8, .8, .8 };
            foreach (var (paints, faces) in new[] { (new[] { red, red, red }, 1), (new[] { white, pale, white }, 1), (new[] { red, blue, blue }, 3), (new[] { blue, red, blue }, 3), (new[] { blue, blue, red }, 3), (new[] { red, white, blue }, 6) })
            {
                var p = new List<double> { 0, 0, 0, 1, 0, 0, 0, 0, -1 }; var n = new List<double> { 0, 1, 0, 0, 1, 0, 0, 1, 0 }; var c = new List<double>(); foreach (var q in paints) c.AddRange(q); var t = new List<int> { 0, 1, 2 }; Check(faces + " faces", p, n, c, t); Assert.AreEqual(faces, t.Count / 3);
                for (int k = 0; k < t.Count; k += 3) { double ux = p[t[k + 1] * 3] - p[t[k] * 3], uz = p[t[k + 1] * 3 + 2] - p[t[k] * 3 + 2], vx = p[t[k + 2] * 3] - p[t[k] * 3], vz = p[t[k + 2] * 3 + 2] - p[t[k] * 3 + 2]; Assert.Greater(uz * vx - ux * vz, 0, "it looks where it looked"); }
            }
        }

        // two triangles with a common edge are cut at the same place of it, and corners that wear a picture stay whole
        [Test]
        public void NeighboursFitAndPicturesStayWhole()
        {
            List<double> P() => new List<double> { 0, 0, 0, 1, 0, 0, 0, 0, -1, 1, 0, -1 }; List<double> N() => new List<double> { 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0 }; List<double> C() => new List<double> { .8, 0, 0, .8, 0, 0, 0, 0, .8, 0, 0, .8 };
            var p = P(); var n = N(); var c = C(); var t = new List<int> { 0, 1, 2, 1, 3, 2 }; Assert.IsTrue(Crisp.Cut(p, n, c, t)); for (int k = 12; k < p.Count; k += 3) Assert.AreEqual(-.5, p[k + 2], 1e-12); Assert.AreEqual(6, (p.Count - 12) / 3, "two corners in the middle of each edge that is cut, and no more");
            var coat = new Barks.Coat(); coat.Add(1, .5, .5); p = P(); n = N(); c = C(); t = new List<int> { 0, 1, 2, 1, 3, 2 }; Assert.IsFalse(Crisp.Cut(p, n, c, t, null, coat)); Assert.AreEqual(12, p.Count); Assert.AreEqual(new[] { 0, 1, 2, 1, 3, 2 }, t.ToArray());
        }
    }
}
