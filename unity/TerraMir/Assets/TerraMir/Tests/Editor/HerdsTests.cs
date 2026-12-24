using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U801: horses, bison and moose drawn anew (Core/Herds)
    public class HerdsTests
    {
        static float[] Was(string type) { var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); var w = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); w[k * 3] = (float)x; w[k * 3 + 1] = (float)y; w[k * 3 + 2] = (float)z; } return w; }

        [TestCase("rs_hrs_body")] [TestCase("rs_hrs_head")] [TestCase("rs_bis_body")] [TestCase("rs_bis_head")] [TestCase("rs_elk_body")] [TestCase("rs_elk_head")] [TestCase("swim_moose")] [TestCase("swim_moose_head")]
        public void EachIsWholeAndAsLargeAsBefore(string type)
        {
            var was = Was(type); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Is(type)); Assert.IsTrue(Herds.Shape(type, p, n, c, t)); int all = p.Count / 3; Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count / 3, 3600, type);
            foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1); foreach (int k in t) Assert.IsTrue(k >= 0 && k < all); for (int k = 0; k < all; k++) Assert.AreEqual(1, n[k * 3] * n[k * 3] + n[k * 3 + 1] * n[k * 3 + 1] + n[k * 3 + 2] * n[k * 3 + 2], 1e-6);
            for (int i = 0; i < 3; i++)
            {
                double was0 = Enumerable.Range(0, was.Length / 3).Min(k => was[k * 3 + i]), was1 = Enumerable.Range(0, was.Length / 3).Max(k => was[k * 3 + i]), now0 = Enumerable.Range(0, all).Min(k => p[k * 3 + i]), now1 = Enumerable.Range(0, all).Max(k => p[k * 3 + i]); double far = type.EndsWith("head") ? .085 : .07;
                Assert.AreEqual(was0, now0, far, type + " " + i); Assert.AreEqual(was1, now1, far, type + " " + i);
            }
            int astray = 0; for (int k = 0; k < t.Count; k += 3)      // (a few inside the neck, where the head begins, may look the other way)
            {
                int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                if (x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]) < -1e-12) astray++;
            }
            Assert.LessOrEqual(astray, type.EndsWith("head") ? 12 : 0, type);
        }

        // the legs stand where the page's stood, so Core/Gait, which knows those, moves them: down to the ground, each hoof whole
        [TestCase("rs_hrs_body")] [TestCase("rs_bis_body")] [TestCase("rs_elk_body")]
        public void TheirLegsWalk(string type)
        {
            var g = Gait.Of(type, Was(type)); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(type, p, n, c, t); Assert.IsNotNull(g);
            for (int k = 0; k < p.Count / 3; k++) if (p[k * 3 + 1] < .06) { double w = g.Mark(p[k * 3], p[k * 3 + 1], p[k * 3 + 2], out _); Assert.Greater(w, .72, type + $" at {p[k * 3]:F3}, {p[k * 3 + 1]:F3}, {p[k * 3 + 2]:F3}"); }
            foreach (var l in g.Legs) Assert.IsTrue(Enumerable.Range(0, p.Count / 3).Any(k => Math.Abs(p[k * 3 + 1]) < 1e-9 && Math.Abs(p[k * 3] - l.X) < .02 && Math.Abs(p[k * 3 + 2] - l.Z) < .03));
            // and its trunk stays as it is
            for (int k = 0; k < p.Count / 3; k++) if (Math.Abs(p[k * 3]) < .02 && p[k * 3 + 1] > .3 * g.Long) Assert.Less(g.Mark(p[k * 3], p[k * 3 + 1], p[k * 3 + 2], out _), .35, type);
        }
    }
}
