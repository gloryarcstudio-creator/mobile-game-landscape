// Step U766 (Core/Fowl): eyes, wings, feet and tails of feathers for the farm's and the pond's birds.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FowlTests
    {
        static List<BuildingMesh> Birds() { var r = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).Where(b => Fowl.Is(b.Type)).ToList(); Assert.GreaterOrEqual(r.Count, 12); return r; }
        static float[] World(BuildingMesh b) { var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; } return p; }

        [Test]
        public void WhatIsAddedFitsTheBird()
        {
            foreach (var b in Birds())
            {
                var p = World(b); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fowl.Dress(b.Type, p, rest, pos, nor, col, tri), b.Type);
                int n = pos.Count / 3; Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(pos.Concat(nor).All(x => !double.IsNaN(x) && Math.Abs(x) < 3), b.Type); Assert.IsTrue(col.All(x => x >= 0 && x <= 1), b.Type); Assert.IsTrue(tri.All(k => k >= 0 && k < n), b.Type); Assert.Less(tri.Count / 3, 1700, b.Type);
                // nothing floats far beside the model: a wing's tip and a tail go out behind it, nothing before, beside or below it
                for (int g = 0; g < 3; g++) { double lo = Enumerable.Range(0, p.Length / 3).Min(k => p[k * 3 + g]), hi = Enumerable.Range(0, p.Length / 3).Max(k => p[k * 3 + g]), a = Enumerable.Range(0, n).Min(k => pos[k * 3 + g]), c = Enumerable.Range(0, n).Max(k => pos[k * 3 + g]); Assert.Greater(a, lo - (g == 2 ? .10 : .02), b.Type + " " + g); Assert.Less(c, hi + (g == 1 ? .06 : .02), b.Type + " " + g); }
                // alike on both sides
                Assert.AreEqual(0, pos.Where((_, k) => k % 3 == 0).Min() + pos.Where((_, k) => k % 3 == 0).Max(), .012, b.Type);
                int off = 0; for (int t = 0; t < tri.Count; t += 3)
                {
                    int i = tri[t] * 3, j = tri[t + 1] * 3, q = tri[t + 2] * 3; double ux = pos[j] - pos[i], uy = pos[j + 1] - pos[i + 1], uz = pos[j + 2] - pos[i + 2], vx = pos[q] - pos[i], vy = pos[q + 1] - pos[i + 1], vz = pos[q + 2] - pos[i + 2], gx = uy * vz - uz * vy, gy = uz * vx - ux * vz, gz = ux * vy - uy * vx, dot = 0; foreach (int k in new[] { i, j, q }) dot += gx * nor[k] + gy * nor[k + 1] + gz * nor[k + 2]; if (dot < -1e-12) off++;
                }
                Assert.Less(off, tri.Count / 3 * .03, b.Type + " seen from outside");
            }
        }

        [Test]
        public void ATailOfFeathersReplacesTheBoards()
        {
            foreach (var b in Birds())
            {
                var p = World(b); var rest = new List<int>(); var pos = new List<double>(); Fowl.Dress(b.Type, p, rest, pos, new List<double>(), new List<double>(), new List<int>()); int gone = b.N - rest.Count; Assert.AreEqual(b.Type == "hen" || b.Type == "duck" ? 36 : b.Type == "rooster" || b.Type == "ptb_black" ? 108 : 0, gone, b.Type); Assert.AreEqual(rest.Count, rest.Distinct().Count());
                if (gone > 0) Assert.Less(Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + 2]), -.12, b.Type + " has a new tail");
            }
        }

        [Test]
        public void TheEyesLieOnTheHead()
        {
            var b = Birds().First(q => q.Type == "hen"); var pos = new List<double>(); var col = new List<double>(); Fowl.Dress(b.Type, World(b), new List<int>(), pos, new List<double>(), col, new List<int>());
            var eye = Enumerable.Range(0, pos.Count / 3).Where(k => col[k * 3] < .05 && col[k * 3 + 1] < .05).ToList(); Assert.Greater(eye.Count, 20); foreach (int k in eye) { double y = pos[k * 3 + 1] - .185, z = pos[k * 3 + 2] - .085, x = pos[k * 3]; Assert.AreEqual(.042, Math.Sqrt(x * x + y * y + z * z), .011); Assert.Greater(z, 0, "in front"); }
        }

        [Test]
        public void ATurkeysFanIsNineFeathers()
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(q => q.Type == "turkey_fan"); var p = World(b); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>();
            Assert.IsTrue(Leaflets.Shape("turkey_fan", p, b.Col, rest, pos, nor, col, tri)); Assert.AreEqual(0, rest.Count); Assert.AreEqual(9 * 2 * 8 * 5, pos.Count / 3); for (int g = 0; g < 2; g++) { double lo = Enumerable.Range(0, b.N).Min(k => p[k * 3 + g]), a = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + g]); Assert.AreEqual(lo, a, .03); }
        }
    }
}
