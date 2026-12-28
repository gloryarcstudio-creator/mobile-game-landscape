using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1029: the pictures on the easels (Core/Canvases), the easel, the painter's things and the greenhouse (Core/Studio)
    public class CanvasesTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).ToArray();
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public double Low(int i) => P.Where((v, k) => k % 3 == i).Min(); public double High(int i) => P.Where((v, k) => k % 3 == i).Max(); }
        static Shape Of(string type)
        {
            var b = ALL.FirstOrDefault(q => q.Type == type); var s = new Shape(); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(b == null ? Ornaments.Strip(type, new float[0], new float[0], s.Rest, s.P, s.N, s.C, s.T) : Ornaments.Strip(type, b.Pos, b.Col, s.Rest, s.P, s.N, s.C, s.T), type);
            Planks.Grain(s.P, .5); Leafage.Refine(s.P, s.N, s.C, s.T); return s;
        }

        [TestCase("dec_57", 0, 8500)] [TestCase("bare_57", 0, 5300)] [TestCase("dec_58", 720, 14000)] [TestCase("bare_58", 720, 14000)] [TestCase("paintbrush", 0, 300)] [TestCase("paintpalette", 0, 1300)] [TestCase("gardencan", 0, 900)]
        public void Shapes(string type, int stays, int most)
        {
            var s = Of(type); Assert.AreEqual(stays, s.Rest.Count, "what is left of the page's"); int n = s.P.Count / 3; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.LessOrEqual(s.T.Count / 3, most, type + " is not too much for a phone");
            Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v))); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02, type);
            if (type.EndsWith("57")) { Assert.GreaterOrEqual(s.Low(1), -.02, "on the ground"); Assert.Less(Math.Max(s.High(0), -s.Low(0)), .42, "in its cell"); Assert.Less(s.High(2), .24, "the painter stands at z .32"); }
        }

        [Test]
        public void WhatGrowsIsUnderTheGlass()
        {
            var s = Of("bare_58"); for (int k = 0; k < s.P.Count; k += 3)
            {
                double x = Math.Abs(s.P[k]), y = s.P[k + 1], z = Math.Abs(s.P[k + 2]); Assert.Less(x, .383, "within its walls"); Assert.Less(z, .300, "within its walls"); if (y > .46) Assert.Less(y, .655 - (z - .006) * .195 / .305 + .004, "under its roof at z " + s.P[k + 2]);
                if (y > .07 && y < .46 && z < .2) Assert.Greater(x, .075, "the gardener walks between the beds");
            }
            Assert.Greater(Herds.LANTERN_Y - .03, s.P.Where((v, k) => k % 3 == 1 && s.C[k] > 1.5 * s.C[k - 1] && s.C[k] > 1.5 * s.C[k + 1]).Max(), "the lanterns hang over the plants");
        }

        [Test]
        public void EveryPictureIsPaintedFromTheSkyToTheLights()
        {
            Assert.AreEqual(13, Canvases.NAME.Length); CollectionAssert.AllItemsAreUnique(Canvases.NAME); CollectionAssert.AreEqual(Easel.PAINT_NAME, Canvases.NAME.Take(5), "the page's names stay"); var seen = new List<byte[]>(); const int W = Canvases.ACROSS, H = Canvases.HIGH;
            for (int which = 0; which < 13; which++)
            {
                var px = Canvases.Picture(which); string name = Canvases.NAME[which]; Assert.AreEqual(W * H * 4, px.Length); int bare = 0, first = 255, last = 0; for (int k = 3; k < px.Length; k += 4) if (px[k] == 255) bare++; else { first = Math.Min(first, px[k]); last = Math.Max(last, px[k]); }
                Assert.Less(bare, 80, name + ": next to nothing of the canvas shows when it is done"); Assert.Less(first, .05 * 255, name); Assert.That(last, Is.InRange(.90 * 255, Canvases.WHOLE * 255), name + ": all of it is there when the painter is done"); foreach (var o in seen) Assert.Greater(Enumerable.Range(0, W * H).Count(k => Math.Abs(o[k * 4] - px[k * 4]) + Math.Abs(o[k * 4 + 2] - px[k * 4 + 2]) > 30), W * H / 20, name + " is a picture of its own"); seen.Add(px);
                double half = Enumerable.Range(0, W * H).Count(k => px[k * 4 + 3] < 128) / (double)(W * H); Assert.That(half, Is.InRange(.25, .95), name + ": half of the work is to be seen");
            }
            double Mean(byte[] px, int x0, int x1, int y0, int y1) { double s = 0; int n = 0; for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) { s += px[(j * W + i) * 4 + 3]; n++; } return s / n; }
            var light = seen[Canvases.LIGHTHOUSE]; Assert.Less(Mean(light, 5, 60, H - 12, H - 2), Mean(light, 5, 60, 30, 50), "the sky before the sea"); Assert.Less(Mean(light, 5, 60, 30, 50), Mean(light, 126, 139, 75, 100), "the sea before the lighthouse"); CollectionAssert.AreEqual(light, Canvases.Picture(Canvases.LIGHTHOUSE), "the same each time");
            var at = Canvases.At(Canvases.SAIL, .02, .98); Assert.Greater(at[2], at[0], "a blue sky"); Assert.IsTrue(at.All(v => v >= 0 && v <= 1));
        }

        [Test]
        public void ThePainterChoosesWhatThereIsToSee()
        {
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; var cells = Enumerable.Range(0, land.N).Where(c => land.Heights[c] >= 1).ToArray(); int cold = cells.First(c => land.Cold(c)), warm = cells.First(c => land.Hot(c)), home = cells.First(c => !land.Cold(c) && !land.Warm(c) && !land.Hot(c));
            Assert.AreEqual(Canvases.EVENING, Canvases.Next(land, home, .8, Canvases.MILL)); foreach (var (cell, own) in new[] { (cold, Canvases.FIRS), (warm, Canvases.PALM), (home, Canvases.MILL) })
            {
                var all = new HashSet<int>(); int k = Canvases.Next(land, cell, 0, -1); for (int n = 0; n < 12; n++) { int next = Canvases.Next(land, cell, 0, k); Assert.AreNotEqual(k, next, "never the same twice"); all.Add(k = next); } CollectionAssert.Contains(all, own); Assert.GreaterOrEqual(all.Count, 4); CollectionAssert.DoesNotContain(all, Canvases.AUTUMN); CollectionAssert.DoesNotContain(all, Canvases.FROST);
            }
            Assert.Greater(cells.Where(c => !land.Cold(c) && !land.Warm(c)).Select(c => Canvases.Next(land, c, 0, -1)).Distinct().Count(), 3, "two easels side by side seldom begin with the same");
            var ea = new Easel(rig.folk); ea.PaintStart(home); Assert.AreEqual(0, ea.PaintS[home].K, "the page's"); var asked = new List<int>(); ea.Subject = (c, before) => { asked.Add(before); return Canvases.CAT; }; ea.PaintS[home].P = 1; ea.PaintStart(home); Assert.AreEqual(Canvases.CAT, ea.PaintS[home].K); ea.PaintStart(home + 1); CollectionAssert.AreEqual(new[] { 0, -1 }, asked); Assert.AreEqual("У мольберта готова картина «Рыжий кот»", Easel.Told(Canvases.CAT));
        }

        // the hands of Core/Handwork are where the new things are, as they were on the page's
        [Test]
        public void TheHandsHoldTheNewThings()
        {
            double Off(string type, double[] p) { var s = Of(type); double best = 9; for (int k = 0; k < s.P.Count; k += 3) best = Math.Min(best, Math.Sqrt(Math.Pow(s.P[k] - p[0], 2) + Math.Pow(s.P[k + 1] - p[1], 2) + Math.Pow(s.P[k + 2] - p[2], 2))); return best; }
            Assert.Less(Off("paintbrush", new[] { 0, 0, .030 }), .022, "the brush"); Assert.Less(Off("paintpalette", new[] { .020, -.010, -.030 }), .012, "the palette"); Assert.Less(Off("gardencan", new[] { 0, .070, -.010 }), .014, "the handle of the can"); Assert.AreEqual(.169, Of("paintbrush").High(2), .005, "as long as the page's");
            var can = Of("gardencan"); double z = can.High(2); Assert.That(z, Is.InRange(.118, .140), "the water comes out at the end of the spout");
        }

        [Test]
        public void TheLanternsOfTheGreenhouse()
        {
            var rig = new SceneRig(); var land = rig.land; land.ArtRevision = 455; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, rig.lands, rig.sites) { Unseat = rig.folk.Unseat }; int cell = Enumerable.Range(0, land.N).First(k => land.Heights[k] >= 2 && land.Obj[k] == 0 && !rig.lands.Hidden(k));
            var at = new List<double[]>(); Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); int before = at.Count; land.Obj[cell] = Folk.T_GREENHOUSE; land.ObjVersion++; Nooks.Lamps(land, decor, rig.folk, rig.lands.Hidden, 1, at); Assert.AreEqual(before + 2, at.Count); Assert.AreEqual(.4, Math.Sqrt(Math.Pow(at[before][0] - at[before + 1][0], 2) + Math.Pow(at[before][2] - at[before + 1][2], 2)), 1e-6, "one over each bed");
        }
    }
}
