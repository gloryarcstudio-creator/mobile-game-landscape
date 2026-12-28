using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1022: the gazebo's roof, the rocking chair's back, the storyteller's rug and books, and the light of their lanterns (Core/Nooks)
    public class NooksTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public BuildingMesh From; public int Count => P.Count / 3; }
        static Shape Of(string type)
        {
            var s = new Shape { From = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).First(q => q.Type == type) }; Assert.IsTrue(Ornaments.Strip(type, s.From.Pos, s.From.Col, s.Rest, s.P, s.N, s.C, s.T));
            Assert.AreEqual(s.P.Count, s.N.Count, type); Assert.AreEqual(s.P.Count, s.C.Count, type); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count, type); foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v), type); return s;
        }
        static IEnumerable<double[]> At(Shape s) { for (int k = 0; k < s.Count; k++) yield return new[] { s.P[k * 3], s.P[k * 3 + 1], s.P[k * 3 + 2] }; }
        static float Srgb(double v) => (float)(v <= .0031308 ? v * 12.92 : 1.055 * Math.Pow(v, 1 / 2.4) - .055);

        // the page's boards that give way: faces, and no more than those
        [TestCase("dec_50", 36)] [TestCase("dec_81", 212)] [TestCase("dec_88", 236)] [TestCase("bare_88", 188)]
        public void OnlyWhatIsMadeAnewGoes(string type, int faces)
        {
            var s = Of(type); Assert.AreEqual(faces, (s.From.Pos.Length / 3 - s.Rest.Count) / 3, type); Assert.Less(s.T.Count / 3, 12000, type); Assert.GreaterOrEqual(At(s).Min(p => p[1]), 0, "nothing in the ground");
            Assert.Less(At(s).Max(p => Math.Max(Math.Abs(p[0]), Math.Abs(p[2]))), .535, "within its place");
        }

        // the open book lies on the bench only in the catalogue's picture: on the island whoever reads holds it
        [Test]
        public void TheReaderHasTheBook()
        {
            int Print(Shape s) => At(s).Count(p => p[0] > .06 && p[0] < .30 && p[1] > .222 && p[1] < .26 && p[2] < -.22 && p[2] > -.38); Assert.Greater(Print(Of("dec_88")), 200); Assert.AreEqual(0, Print(Of("bare_88")));
        }

        // the roof keeps its place over the page's posts, there is room for heads under it, and its lantern hangs where the page's burns
        [Test]
        public void TheGazebosRoof()
        {
            var s = Of("dec_81"); double low = At(s).Where(p => Math.Abs(p[0]) < .33 && Math.Abs(p[2]) < .33 && Math.Max(Math.Abs(p[0]), Math.Abs(p[2])) > .06).Min(p => p[1]); Assert.Greater(low, .70, "room for whoever sits there"); Assert.AreEqual(1.13, At(s).Max(p => p[1]), .02);
            var lamp = Glass(s); Assert.AreEqual(0, lamp[0], .002); Assert.AreEqual(Gazebo.LAMP_Y, lamp[1], .003); Assert.AreEqual(0, lamp[2], .002);
        }
        static double[] Glass(Shape s)
        {
            var c = Evening.Lin(Herds.GLOWS); var all = Enumerable.Range(0, s.Count).Where(k => Enumerable.Range(0, 3).All(i => Math.Abs(s.C[k * 3 + i] - c[i]) < 1e-6)).ToList(); Assert.IsNotEmpty(all); return Enumerable.Range(0, 3).Select(i => (all.Min(k => s.P[k * 3 + i]) + all.Max(k => s.P[k * 3 + i])) / 2).ToArray();
        }

        // the lit glass that is drawn in the evening covers the painted one and stays within its bars
        [Test]
        public void TheLitGlassFits()
        {
            var bench = Glass(Of("dec_88")); Assert.AreEqual(Herds.STORY_X, bench[0], .003); Assert.AreEqual(Herds.STORY_Y, bench[1], .003); Assert.AreEqual(Herds.STORY_Z, bench[2], .003);
            var pos = new List<double>(); Nooks.Glass(1, pos, new List<double>(), new List<double>(), new List<int>()); var lamp = new List<double>(); var col = new List<double>(); Herds.WatchLamp(new Sculpt(lamp, new List<double>(), col, new List<int>())); var c = Evening.Lin(Herds.GLOWS);
            double Far(List<double> of, int k) => Math.Sqrt(of[k * 3] * of[k * 3] + of[k * 3 + 2] * of[k * 3 + 2]); double painted = Enumerable.Range(0, lamp.Count / 3).Where(k => Math.Abs(col[k * 3] - c[0]) + Math.Abs(col[k * 3 + 1] - c[1]) < 1e-6).Max(k => Far(lamp, k)), lit = Enumerable.Range(0, pos.Count / 3).Max(k => Far(pos, k)); Assert.Greater(lit, painted); Assert.Less(lit, .0236, "the bars");
        }

        // the roof, the cushion and the rug take the colour the player chooses, their trimmings do not
        [TestCase("dec_81", 81, .40, .95)] [TestCase("dec_50", 50, .05, .60)] [TestCase("dec_88", 88, .05, .60)]
        public void WhatIsPaintedAnew(string type, int kind, double least, double most)
        {
            var s = Of(type); int blue = Array.IndexOf(Dyes.COLOURS, 0x4f9be0) + 1, painted = 0; for (int k = 0; k < s.Count; k++) { float r = Srgb(s.C[k * 3]), g = Srgb(s.C[k * 3 + 1]), b = Srgb(s.C[k * 3 + 2]); if (Dyes.New(kind, blue, ref r, ref g, ref b)) { painted++; Assert.Greater(b, r, type); } }
            Assert.IsTrue(painted > least * s.Count && painted < most * s.Count, type + " " + painted + " of " + s.Count);
        }

        [Test]
        public void StrawIsOnlyWhereItIsStraw()
        {
            Assert.AreEqual(Cladding.THATCH, Cladding.Suits("Building dec_29", Cladding.THATCH)); Assert.AreEqual(Cladding.THATCH, Cladding.Suits("bare_80", Cladding.THATCH)); foreach (string none in new[] { "Building dec_50", "Building dec_94", "bare_88" }) Assert.AreEqual(Cladding.NONE, Cladding.Suits(none, Cladding.THATCH), none);
            Assert.AreEqual(Cladding.NONE, Cladding.Suits("Building dec_57", Cladding.LEAVES)); Assert.AreEqual(Cladding.LEAVES, Cladding.Suits("Building dec_10", Cladding.LEAVES)); Assert.AreEqual(Cladding.BOARDS, Cladding.Suits("Building dec_57", Cladding.BOARDS));
        }

        // in the evening they light those who sit there, wherever the thing is turned; on the page's island they do not
        [Test]
        public void TheirLight()
        {
            var rig = new SceneRig(); var land = rig.land; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat }; var free = Enumerable.Range(0, land.N).Where(k => land.Heights[k] >= 2 && land.Obj[k] == 0 && !rig.lands.Hidden(k)).Take(2).ToArray();
            land.Obj[free[0]] = Folk.T_GAZEBO; land.Obj[free[1]] = Folk.T_STORY; land.ObjVersion++; var at = new List<double[]>(); void Ask(double eve) => Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, eve, at);
            land.ArtRevision = 0; Ask(1); Assert.IsEmpty(at); land.ArtRevision = 455; Ask(.3); Assert.IsEmpty(at, "by day"); Ask(.5); Assert.AreEqual(2, at.Count); Assert.Less(at[0][3], .5); Ask(1); Assert.AreEqual(1, at[0][3], 1e-9);
            decor.Pose(free[0], out double x, out double y, out double z, out _); Assert.AreEqual(x, at[0][0], 1e-9); Assert.AreEqual(y + Gazebo.LAMP_Y, at[0][1], 1e-9); Assert.AreEqual(z, at[0][2], 1e-9);
            decor.Pose(free[1], out x, out y, out z, out double rot); Assert.AreEqual(x + Math.Cos(rot) * Herds.STORY_X + Math.Sin(rot) * Herds.STORY_Z, at[1][0], 1e-9); Assert.AreEqual(z - Math.Sin(rot) * Herds.STORY_X + Math.Cos(rot) * Herds.STORY_Z, at[1][2], 1e-9);
            Nooks.Lamps(land, decor, rig.folk, c => c == free[0], 1, at); Assert.AreEqual(1, at.Count, "one in the mist does not");
        }
    }
}
