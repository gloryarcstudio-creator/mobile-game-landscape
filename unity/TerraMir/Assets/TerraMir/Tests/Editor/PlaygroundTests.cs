using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1023: the sandbox, the slide and the bench (Core/Playground), and the grain of what is made of wood (Core/Planks)
    public class PlaygroundTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public BuildingMesh From; public Barks.Coat Grain; public int Count => P.Count / 3; }
        static Shape Of(string type)
        {
            var s = new Shape { From = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).First(q => q.Type == type) }; Planks.Listen(); Assert.IsTrue(Ornaments.Strip(type, s.From.Pos, s.From.Col, s.Rest, s.P, s.N, s.C, s.T)); s.Grain = Planks.Grain(s.P, .5);
            Assert.AreEqual(s.P.Count, s.N.Count, type); Assert.AreEqual(s.P.Count, s.C.Count, type); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count, type); foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type); return s;
        }
        static IEnumerable<double[]> At(Shape s) { for (int k = 0; k < s.Count; k++) yield return new[] { s.P[k * 3], s.P[k * 3 + 1], s.P[k * 3 + 2] }; }
        static float Srgb(double v) => (float)Evening.ToSrgb(v);

        [TestCase("dec_12", 48)] [TestCase("dec_27", 172)] [TestCase("dec_28", 48)]
        public void OnlyWhatIsMadeAnewGoes(string type, int faces)
        {
            var s = Of(type); Assert.AreEqual(faces, (s.From.Pos.Length / 3 - s.Rest.Count) / 3, type); Assert.Less(s.T.Count / 3, 12000, type); Assert.GreaterOrEqual(At(s).Min(p => p[1]), 0, "nothing in the ground");
            Assert.Less(At(s).Max(p => Math.Max(Math.Abs(p[0]), Math.Abs(p[2]))), .50, "within its place");
        }

        // the children slide on the trough, not in it nor over it, and there is room for them under the roof and between the posts (Core/Kids: from -.17 to .42, .58 to .07 high)
        [Test]
        public void TheChildrensWayDownTheSlide()
        {
            for (int k = 0; k <= 20; k++) { double e = k / 20.0, z = -.17 + .59 * e, lift = .58 - .51 * e, over = lift - Herds.ChuteAt(z); Assert.IsTrue(over > 0 && over < .035, "at " + z + ": " + over); }
            var s = Of("dec_28"); foreach (var p in At(s)) Assert.IsFalse(Math.Abs(p[0]) < .09 && p[2] > -.50 && p[2] < -.10 && p[1] > .60 && p[1] < .91, "in their way " + p[0] + " " + p[1] + " " + p[2]); Assert.Less(At(s).Max(p => p[1]), 1.16);
        }

        // they sit in the sand where nothing else stands, and look at the castle
        [Test]
        public void TheirPlacesInTheSand()
        {
            var s = Of("dec_27"); foreach (var (x, z) in new[] { (-.15, -.12), (.16, .04), (-.04, .19) })
            {
                Assert.AreEqual(.055, Herds.SandAt(x, z), .012); foreach (var p in At(s)) if ((p[0] - x) * (p[0] - x) + (p[2] - z) * (p[2] - z) < .045 * .045) Assert.Less(p[1], Herds.SandAt(p[0], p[2]) + .012, "something stands where a child sits");
            }
            for (double x = -.3; x <= .3; x += .05) for (double z = -.3; z <= .3; z += .05) { double y = Herds.SandAt(x, z); Assert.IsTrue(y > .030 && y < .160, x + " " + z + " " + y); if (Math.Abs(x) > .28 && (x < 0 || z > 0)) Assert.Less(y, .088, "over the frame"); }
            Assert.Greater(At(s).Count(p => Math.Abs(p[0]) < .075 && Math.Abs(p[2]) < .075 && p[1] > .09), 300, "the castle");
        }

        // what the player paints: the boards of the bench, the trough of the slide; the iron, the rims and the roof keep their own
        [TestCase("dec_12", 12, .25, .80)] [TestCase("dec_28", 28, .10, .70)]
        public void WhatIsPaintedAnew(string type, int kind, double least, double most)
        {
            var s = Of(type); int blue = Array.IndexOf(Dyes.COLOURS, 0x4f9be0) + 1, painted = 0; for (int k = 0; k < s.Count; k++) { float r = Srgb(s.C[k * 3]), g = Srgb(s.C[k * 3 + 1]), b = Srgb(s.C[k * 3 + 2]); if (Dyes.New(kind, blue, ref r, ref g, ref b)) painted++; }
            Assert.IsTrue(painted > least * s.Count && painted < most * s.Count, type + " " + painted + " of " + s.Count);
        }

        // ---- the grain
        [TestCase("dec_12", .30)] [TestCase("dec_50", .12)]
        public void WholeFacesWearIt(string type, double least)
        {
            var s = Of(type); Assert.IsNotNull(s.Grain); var worn = new Dictionary<int, int>(); for (int k = 0; k < s.Grain.At.Count; k++) { Assert.IsFalse(worn.ContainsKey(s.Grain.At[k]), "one place on the picture for each corner"); worn[s.Grain.At[k]] = k; Assert.IsTrue(s.Grain.At[k] < s.Count); }
            for (int t = 0; t < s.T.Count; t += 3)
            {
                int n = Enumerable.Range(0, 3).Count(i => worn.ContainsKey(s.T[t + i])); Assert.IsTrue(n == 0 || n == 3, type + ": a face half in the grain"); if (n == 0) continue;
                var v = Enumerable.Range(0, 3).Select(i => s.Grain.V[worn[s.T[t + i]]]).ToArray(); Assert.Less(v.Max() - v.Min(), .1961, "within one plank");
            }
            Assert.Greater(worn.Count, least * s.Count, type); foreach (int k in worn.Keys) Assert.IsTrue(s.C[k * 3] > s.C[k * 3 + 2], "wood");
        }

        [Test]
        public void OnlyWoodAndOnlyWhereItIsAskedFor()
        {
            Assert.IsTrue(Planks.Wood(new[] { .30, .16, .07 })); Assert.IsTrue(Planks.Wood(new[] { .56, .345, .15 })); foreach (var c in new[] { new[] { .75, .09, .05 }, new[] { .05, .048, .054 }, new[] { .04, .30, .31 }, new[] { .89, .84, .75 }, new[] { .07, .25, .11 } }) Assert.IsFalse(Planks.Wood(c), string.Join(" ", c));
            Sculpt New() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); void Post(Sculpt m, double r, double[] c) => m.Stick(new[] { new double[] { 0, 0, 0 }, new double[] { 0, 1, 0 } }, new[] { r, r }, c, t => 1, 6); double[] wood = { .30, .16, .07 };
            var m0 = New(); Planks.Listen(); Post(m0, .02, wood); Post(m0, .02, new[] { .05, .048, .054 }); Post(m0, .002, wood); var coat = Planks.Grain(m0.Pos, 1); Assert.AreEqual(14, coat.At.Count, "the wooden post, not the iron one and not the thread"); Assert.AreEqual(13, coat.At.Max()); Assert.AreEqual(1 / Cladding.STUFF[Cladding.BOARDS].Size, coat.U[6] - coat.U[0], 1e-9, "a cell of it");
            Planks.Listen(); var other = New(); Post(other, .02, wood); Assert.IsNull(Planks.Grain(m0.Pos, 1), "another model's"); Post(m0, .02, wood); Assert.IsNull(Planks.Grain(m0.Pos, 1), "nobody listened");
        }
    }
}
