using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U787: the yards of the terem, the bird station and the apiary
    public class CourtyardTests
    {
        static (float[] p, float[] c) Of(string type) { var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == type); return (b.Pos, b.Col); }

        [TestCase("terem", 554)]        // the house itself is built anew (step U1048), the yard and its wall stay
        [TestCase("birdst", 5 * 80 + 668)]     // its five grey balls are stones now; step U1051: its roof, tower, table, bench, wind sock and nest boxes are built anew (Core/Rangers)
        [TestCase("apiary", 1456)]      // from step U1054 the hut's roof and logs, the hives, the fence and what stands about them too (Core/Beeyard)
        public void TheYardGetsAnEdge(string type, int gone)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); Assert.AreEqual(gone * 3, p.Length / 3 - rest.Count); Assert.Less(tri.Count / 3, type == "terem" ? 31000 : type == "birdst" ? 24000 : 49000);
            Assert.IsTrue(pos.Concat(nor).All(v => !double.IsNaN(v)) && col.All(v => v >= 0 && v <= 1) && tri.All(k => k >= 0 && k < pos.Count / 3)); var x = Enumerable.Range(0, pos.Count / 3).ToArray(); Assert.IsTrue(x.All(k => Math.Abs(pos[k * 3]) < 2.15 && Math.Abs(pos[k * 3 + 2]) < 2.15), "the yard stays on its 4 by 4 cells"); bool Lamp(int k) => type == "birdst" && (TerraMath.JsHypot(pos[k * 3] - .76, pos[k * 3 + 2] - .18) < .06 || TerraMath.JsHypot(pos[k * 3] + 1.05, pos[k * 3 + 2] + .15) < .08); bool House(int k) => type == "apiary" && Math.Abs(pos[k * 3]) < 1.92 && Math.Abs(pos[k * 3 + 2]) < 1.97 && pos[k * 3 + 1] > .13 || type == "birdst" && Math.Abs(pos[k * 3 + 2]) < 1.75 && (Math.Abs(pos[k * 3]) < 1.75 || pos[k * 3 + 1] > 1.0) || type == "terem" && Math.Abs(pos[k * 3]) < 1.8 && pos[k * 3 + 2] > -1.6 && pos[k * 3 + 2] < 1.1; Assert.Less(x.Where(k => !Lamp(k) && !House(k)).Max(k => pos[k * 3 + 1]), .34, "nobody stumbles; the lanterns of step U1010 are on the table and in the lookout");
            // along every side there is something to see at the edge
            for (int k = 0; k < 40; k++) { double a = -1.4 + 2.8 * k / 39; foreach (int s in new[] { -1, 1 }) { Assert.IsTrue(x.Any(q => Math.Abs(pos[q * 3] - a) < .12 && Math.Abs(pos[q * 3 + 2] - s * 1.9) < .16), type); Assert.IsTrue(x.Any(q => Math.Abs(pos[q * 3 + 2] - a) < .12 && Math.Abs(pos[q * 3] - s * 1.9) < .16), type); } }
        }

        [TestCase("terem")]
        [TestCase("birdst")]
        public void ThePavingEndsInRoundCornersOnAWall(string type)
        {
            var (p, c) = Of(type); var w = Masonry.Of(type, p, c); Assert.IsNotNull(w); Assert.AreEqual(12, w.Gone.Count); int n = w.From.Count; Assert.IsTrue(w.From.All(f => w.Gone.Contains(f))); double top = 0; int walls = 0;
            for (int f = 0; f < n; f++)
            {
                double[] P(int k) => new[] { w.Pos[(f * 3 + k) * 3], w.Pos[(f * 3 + k) * 3 + 1], w.Pos[(f * 3 + k) * 3 + 2] }; double[] a = P(0), b = P(1), d = P(2), u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { d[0] - a[0], d[1] - a[1], d[2] - a[2] }, g = { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] };
                double dot = g[0] * w.Nor[f * 9] + g[1] * w.Nor[f * 9 + 1] + g[2] * w.Nor[f * 9 + 2]; Assert.Greater(dot, 0, "it looks where its light looks"); if (w.What[f] == Cladding.FLAGS) { top += dot / 2; Assert.AreEqual(1, w.Nor[f * 9 + 1], 1e-9); } else { walls++; Assert.AreEqual(Cladding.STONE, w.What[f]); double ox = a[0] + b[0] + d[0], oz = a[2] + b[2] + d[2]; Assert.Greater(ox * w.Nor[f * 9] + oz * w.Nor[f * 9 + 2], 0, "outward"); }
            }
            Assert.AreEqual(4 * 1.89 * 1.89 - (4 - Math.PI) * .46 * .46, top, .25, "one closed floor"); Assert.AreEqual(2 * (n - walls), walls); double far = Enumerable.Range(0, n * 3).Max(k => Math.Sqrt(w.Pos[k * 3] * w.Pos[k * 3] + w.Pos[k * 3 + 2] * w.Pos[k * 3 + 2])); Assert.Less(far, 2.62, "no sharp corner sticks out over the slope");
        }

        // step U1112: the yards of the people's hall, the shipyard, the school and the inn
        static (float[] p, float[] c) Old(string type) { var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); return (b.pos, b.col); }

        // half: how far the paving reaches along the front and along the side; bare: a place on the edge with no kerb, two that have it
        [TestCase("bld_nhall", 1.89, 1.89, 0, new double[0], new[] { 0, 1.89, 1.89, 0 })]
        [TestCase("bld_shipyard", 1.90, 1.90, 0, new[] { 0, 1.90 }, new[] { 1.0, 1.90, 1.90, 0 })]
        [TestCase("bld_school", 1.76, 1.03, .86, new[] { 0, -.17 }, new[] { 0, 1.89, 1.76, 1.0 })]
        [TestCase("bld_sawmill2", .94, .86, 0, new double[0], new[] { 0, .86, .94, 0, .60, -.86, -.60, .86 })]      // step U1131
        [TestCase("bld_quarry2", .94, .86, 0, new double[0], new[] { 0, .86, .94, 0, .60, -.86, -.60, .86 })]
        [TestCase("bld_inn", 1.85, 1.01, .96, new[] { 0, -.05 }, new[] { 0, 1.97, 1.85, 1.0 })]
        public void TheYardsOfTheOldPlacesHaveAKerb(string type, double hx, double hz, double mid, double[] bare, double[] kerb)
        {
            var (p, c) = Old(type); var w = Masonry.Of(type, p, c); Assert.IsNotNull(w); Assert.AreEqual(12, w.Gone.Count, "one slab"); double floor = 0; int n = w.From.Count; Assert.IsFalse(w.Pos.Concat(w.Nor).Any(double.IsNaN));
            for (int f = 0; f < n; f++) if (w.What[f] == Cladding.FLAGS)
            {
                double X(int k) => w.Pos[(f * 3 + k) * 3]; double Z(int k) => w.Pos[(f * 3 + k) * 3 + 2]; floor += Math.Abs((X(1) - X(0)) * (Z(2) - Z(0)) - (X(2) - X(0)) * (Z(1) - Z(0))) / 2; Assert.AreEqual(1, w.Nor[f * 9 + 1], 1e-9);
                for (int k = 0; k < 3; k++) { Assert.Less(Math.Abs(X(k)), hx + .03); Assert.Less(Math.Abs(Z(k) - mid), hz + .03); }
            }
            Assert.That(floor, Is.InRange(4 * hx * hz - .45, 4 * hx * hz + .1), "one closed floor");
            // the stones: along the edge, a little higher than the paving, with their feet in the slope
            var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); var feet = Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 1] < -.10).ToList(); Assert.Greater(feet.Count, 200);
            foreach (int k in feet) { double dx = hx - Math.Abs(pos[k * 3]), dz = hz - Math.Abs(pos[k * 3 + 2] - mid); Assert.That(Math.Min(dx, dz), Is.InRange(-.12, .30), type + ": a stone in the middle of the yard or beyond it"); }
            bool Near(double x, double z) => feet.Any(k => TerraMath.JsHypot(pos[k * 3] - x, pos[k * 3 + 2] - z) < .24); for (int k = 0; k < bare.Length; k += 2) Assert.IsFalse(Near(bare[k], bare[k + 1]), type + ": a kerb in the way"); for (int k = 0; k < kerb.Length; k += 2) Assert.IsTrue(Near(kerb[k], kerb[k + 1]), type + ": no kerb");
        }

        // step U1112: the ground of the apiary is sod: a sheet as wide as its lawn, just over it, that looks up; nothing else has one
        [Test]
        public void TheApiaryStandsOnLivingGrass()
        {
            foreach (string type in new[] { "apiary", "birdst" })
            {
                var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Leafage.Listen(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); var sod = Sods.Cut(pos, tri); if (type != "apiary") { Assert.IsNull(sod); continue; }
                Assert.IsNotNull(sod); Assert.AreEqual(0, sod.Count % 9); double wide = 0; for (int k = 0; k < sod.Count; k += 9) { double up = (sod[k + 5] - sod[k + 2]) * (sod[k + 6] - sod[k]) - (sod[k + 3] - sod[k]) * (sod[k + 8] - sod[k + 2]); Assert.Greater(up, -1e-9, "it looks up"); wide += up / 2; }
                Assert.AreEqual(4 * 1.93 * 1.93, wide, .25); for (int k = 1; k < sod.Count; k += 3) Assert.That(sod[k], Is.InRange(.03, .07)); Assert.IsNull(Sods.Cut(pos, tri), "heard once");
            }
        }

        // step U1112: a path through grass has a row of small stones on either side
        [TestCase("apiary", -1.0, -.5, -.4, 1.7)]
        [TestCase("manor", -.75, .75, .5, 1.7)]
        public void SmallStonesLineThePath(string type, double x0, double x1, double z0, double z1)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); var low = Enumerable.Range(0, pos.Count / 3).Where(k => pos[k * 3 + 1] > .05 && pos[k * 3 + 1] < .09).ToList();
            for (int k = 0; k <= 20; k++) foreach (double x in new[] { x0, x1 }) { double z = z0 + (z1 - z0) * k / 20; Assert.IsTrue(low.Any(q => Math.Abs(pos[q * 3] - x) < .06 && Math.Abs(pos[q * 3 + 2] - z) < .10), type + $": a gap at {x:0.00} {z:0.00}"); }
        }
    }
}
