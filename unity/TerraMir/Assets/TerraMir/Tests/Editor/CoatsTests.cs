// Step U768 (Core/Coats): the pattern of a giraffe's, a lynx's, a jaguar's, a leopard's and a piglet's coat lies on the animal.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CoatsTests
    {
        sealed class Made { public string Type; public int N; public float[] P, C, Tint; public List<int> Rest = new List<int>(), Tri = new List<int>(); public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); }
        static List<Made> All()
        {
            var r = new List<Made>(); foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).Where(b => Coats.Is(b.Type)))
            {
                var m = new Made { Type = b.Type, N = b.N, P = new float[b.N * 3], C = b.Col, Tint = new float[b.Col.Length] }; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); m.P[k * 3] = (float)x; m.P[k * 3 + 1] = (float)y; m.P[k * 3 + 2] = (float)z; }
                Assert.IsTrue(Coats.Dress(b.Type, m.P, m.C, m.Tint, m.Rest, m.Pos, m.Nor, m.Col, m.Tri)); r.Add(m);
            }
            Assert.AreEqual(7, r.Count); return r;
        }

        [Test]
        public void TheOldMarksAreLeftOut()
        {
            var gone = All().ToDictionary(m => m.Type, m => m.N - m.Rest.Count);   // fourteen discs, six discs, five plates, the balls, five shells
            Assert.AreEqual(14 * 60, gone["grf_body"]); Assert.AreEqual(6 * 60, gone["grf_neck"]); Assert.AreEqual(0, gone["grf_leg"]); Assert.AreEqual(5 * 36, gone["lynx"]); Assert.AreEqual(5 * 240, gone["brd_body"]); Assert.AreEqual(0, gone["jgr_body"] % 240); Assert.Greater(gone["jgr_body"], 10 * 240); Assert.Greater(gone["leo_body"], 15 * 60);
            foreach (var m in All()) { Assert.AreEqual(m.Rest.Count, m.Rest.Distinct().Count(), m.Type); Assert.IsTrue(m.Rest.Zip(m.Rest.Skip(1), (a, b) => a < b).All(x => x), m.Type + ": in order"); }
        }

        [Test]
        public void ThePatternLiesOnTheBody()
        {
            foreach (var m in All())
            {
                int n = m.Pos.Count / 3; if (m.Type == "grf_leg") { Assert.AreEqual(0, n); continue; }
                Assert.Greater(n, 60, m.Type); Assert.Less(m.Tri.Count / 3, 6500, m.Type); Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count); Assert.IsTrue(m.Pos.Concat(m.Nor).All(x => !double.IsNaN(x) && Math.Abs(x) < 3), m.Type); Assert.IsTrue(m.Tri.All(k => k >= 0 && k < n), m.Type);
                // no farther out than the body itself, but for the pattern's own height
                var rest = m.Rest.ToArray(); for (int g = 0; g < 3; g++) { double lo = rest.Min(k => m.P[k * 3 + g]), hi = rest.Max(k => m.P[k * 3 + g]); Assert.Greater(Enumerable.Range(0, n).Min(k => m.Pos[k * 3 + g]), lo - .006, m.Type + " " + g); Assert.Less(Enumerable.Range(0, n).Max(k => m.Pos[k * 3 + g]), hi + .006, m.Type + " " + g); }
                int off = 0; for (int t = 0; t < m.Tri.Count; t += 3)
                {
                    int i = m.Tri[t] * 3, j = m.Tri[t + 1] * 3, q = m.Tri[t + 2] * 3; double ux = m.Pos[j] - m.Pos[i], uy = m.Pos[j + 1] - m.Pos[i + 1], uz = m.Pos[j + 2] - m.Pos[i + 2], vx = m.Pos[q] - m.Pos[i], vy = m.Pos[q + 1] - m.Pos[i + 1], vz = m.Pos[q + 2] - m.Pos[i + 2], gx = uy * vz - uz * vy, gy = uz * vx - ux * vz, gz = ux * vy - uy * vx, dot = 0; foreach (int k in new[] { i, j, q }) dot += gx * m.Nor[k] + gy * m.Nor[k + 1] + gz * m.Nor[k + 2]; if (dot < -1e-12) off++;
                }
                Assert.AreEqual(0, off, m.Type + " seen from outside");
            }
        }

        // the giraffe's body slants: her patches cover all of it but the belly, above and below, before and behind
        [Test]
        public void TheGiraffesPatchesAreAllOverHer()
        {
            var m = All().First(q => q.Type == "grf_body"); int n = m.Pos.Count / 3; foreach (int s in new[] { 1, -1 }) foreach (int f in new[] { 1, -1 }) Assert.Greater(Enumerable.Range(0, n).Count(k => s * m.Pos[k * 3 + 2] > .02 && f * m.Pos[k * 3] > .05), n / 8, s + " " + f);
            Assert.Greater(Enumerable.Range(0, n).Count(k => m.Pos[k * 3 + 1] > .76), 40, "on her back"); Assert.Less(Enumerable.Range(0, n).Min(k => m.Pos[k * 3 + 1]), .62);
            // the light lines are of her new colour, and her legs' and neck's too
            foreach (var type in new[] { "grf_body", "grf_neck", "grf_leg" }) { var q = All().First(w => w.Type == type); int fur = 0; for (int k = 0; k < q.C.Length; k += 3) { if (Math.Abs(q.C[k] - .76f) > .02f || Math.Abs(q.C[k + 1] - .46f) > .02f) { Assert.AreEqual(q.C[k], q.Tint[k]); continue; } fur++; Assert.AreEqual(.84f, q.Tint[k], .001f); Assert.AreEqual(.60f, q.Tint[k + 1], .001f); } Assert.Greater(fur, 30, type); }
        }

        [Test]
        public void ItIsTheSameEveryTime() { var a = All(); var b = All(); for (int k = 0; k < a.Count; k++) { CollectionAssert.AreEqual(a[k].Pos, b[k].Pos); CollectionAssert.AreEqual(a[k].Tri, b[k].Tri); } }
    }
}
