using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U995: the cloths of the puppet theatre and the stage, what is on the explorers' tent (Core/Showplace)
    public class ShowplaceTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] From, Dye; public int Count => P.Count / 3; }
        static Shape Of(string type)
        {
            var s = new Shape(); if (type.StartsWith("bld_")) { var m = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); s.From = m.pos; s.Dye = m.col; Assert.IsTrue(Fittings.Strip(type, m.pos, m.col, s.Rest, s.P, s.N, s.C, s.T)); }
            else { var m = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).First(q => q.Type == type); s.From = m.Pos; s.Dye = m.Col; Assert.IsTrue(Ornaments.Strip(type, m.Pos, m.Col, s.Rest, s.P, s.N, s.C, s.T)); }
            Assert.AreEqual(s.P.Count, s.N.Count, type); Assert.AreEqual(s.P.Count, s.C.Count, type); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count, type); foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type); return s;
        }
        static List<double[]> In(Shape s, double x0, double x1, double y0, double y1, double z0, double z1) { var r = new List<double[]>(); for (int k = 0; k < s.Count; k++) { double x = s.P[k * 3], y = s.P[k * 3 + 1], z = s.P[k * 3 + 2]; if (x >= x0 && x <= x1 && y >= y0 && y <= y1 && z >= z0 && z <= z1) r.Add(new[] { x, y, z }); } return r; }

        // posts, floor and roof stay, and in the catalogue's picture the two puppets
        [Test]
        public void ThePuppetsStayAndTheBoardsGo()
        {
            Shape bare = Of("bare_78"), full = Of("dec_78"); Assert.AreEqual(bare.P.Count, full.P.Count, "the same cloths on both"); int gone = bare.From.Length / 3 - bare.Rest.Count; Assert.AreEqual(gone, full.From.Length / 3 - full.Rest.Count, "no part of a puppet was taken for a board"); Assert.AreEqual((5 * 18 + 17 * 12) * 3, gone);
            foreach (var s in new[] { bare, full }) { Assert.Less(s.T.Count / 3, 14000); Assert.GreaterOrEqual(s.P.Where((v, k) => k % 3 == 1).Min(), 0, "nothing in the ground"); foreach (int axis in new[] { 0, 2 }) Assert.Less(s.P.Where((v, k) => k % 3 == axis).Max(v => Math.Abs(v)), .50, "within its place"); }
            Assert.AreEqual(0, In(bare, -.18, .18, .60, .84, -.06, .07).Count, "room for the puppets before the scene"); Assert.Greater(In(bare, -.30, .30, .60, .88, -.115, -.09).Count, 800, "the painted scene");
        }

        // the way in at its back: a gap between the curtains, the chest beside it
        [Test]
        public void OneCanSlipInFromBehind()
        {
            var s = Of("bare_78"); Assert.AreEqual(0, In(s, -.042, .042, .28, .34, -.285, -.24).Count, "the gap"); Assert.Greater(In(s, -.31, -.16, .05, .55, -.30, -.24).Count, 100); Assert.Greater(In(s, .16, .31, .05, .55, -.30, -.24).Count, 100); var chest = In(s, .04, .30, 0, .25, -.45, -.31); Assert.Greater(chest.Count, 600); Assert.Less(chest.Min(p => p[1]), .02);
        }

        [Test]
        public void TheCurtainOfTheStage()
        {
            foreach (string type in new[] { "dec_85", "bare_85" })
            {
                var s = Of(type); Assert.AreEqual(type == "dec_85" ? 9 * 12 * 3 + 20 * 3 : 0, s.Rest.Count, "only the balalaika of the catalogue's picture"); Assert.Less(s.T.Count / 3, 16200, type); Assert.Greater(s.P.Where((v, k) => k % 3 == 2).Min(), -.50, type); var hem = In(s, -.39, .39, .10, .20, -.49, -.4630); Assert.Greater(hem.Min(p => p[1]), .1115, "it ends over the boards");
                int front = 0, back = 0; for (int k = 0; k < s.Count; k++) if (s.C[k * 3] > .9 && Math.Abs(s.P[k * 3]) < .35 && s.P[k * 3 + 1] > .4 && s.P[k * 3 + 1] < .66) { if (s.P[k * 3 + 2] > -.462) front++; else if (s.P[k * 3 + 2] < -.478) back++; } Assert.Greater(front, 40, "the sun to those who watch"); Assert.AreEqual(front, back, "and to those behind");
            }
        }

        // the cloths take the colour a player gives to them
        [TestCase("bare_78", 78)]
        [TestCase("bare_85", 85)]
        public void TheClothCanBeDyed(string type, int kind)
        {
            var s = Of(type); int red = 0, dyed = 0; double G(double v) => v <= .0031308 ? v * 12.92 : 1.055 * Math.Pow(v, 1 / 2.4) - .055; for (int k = 0; k < s.Count; k++) if (kind == 85 ? s.C[k * 3] < .05 && s.C[k * 3 + 1] > .15 && s.C[k * 3 + 2] > s.C[k * 3 + 1] : s.C[k * 3] > .3 && s.C[k * 3 + 1] < .08 && s.C[k * 3 + 2] < .12) { red++; float r = (float)G(s.C[k * 3]), g = (float)G(s.C[k * 3 + 1]), b = (float)G(s.C[k * 3 + 2]); if (Dyes.New(kind, 3, ref r, ref g, ref b)) dyed++; }
            Assert.Greater(red, 700); Assert.Greater(dyed, red * .95);
        }

        [Test]
        public void TheTentIsHeldByItsRopes()
        {
            var s = Of("bld_explorer"); double low = s.P.Where((v, k) => k % 3 == 1).Min(); Assert.Greater(low, -.03); Assert.AreEqual(1.324, In(s, -.32, -.28, 0, 2, -.17, -.13).Max(p => p[1]), .003, "the knob on the pennant's pole"); for (int k = 1; k < 6; k++) { double a = k * Math.PI / 3, x = -.3 + .84 * Math.Sin(a), z = -.15 + .84 * Math.Cos(a); Assert.Greater(In(s, x - .05, x + .05, -.02, .06, z - .05, z + .05).Count, 10, "a peg at ridge " + k); }
            var things = In(s, -.92, -.58, .215, .60, .38, .72); Assert.Greater(things.Count, 400, "the pack and the lantern"); Assert.AreEqual(.222, things.Min(p => p[1]), .012, "they stand on the crate"); Assert.IsFalse(In(s, -.36, -.24, .02, .40, .55, .80).Any(p => Math.Abs(p[0] + .3) > .03), "the way in stays free");
        }
    }
}
