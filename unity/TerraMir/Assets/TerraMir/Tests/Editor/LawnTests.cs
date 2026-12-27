using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U739: the grass and flowers of the meadows
    public class LawnTests
    {
        static LandShape Land() { var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.Turf = new Turf(land).Green; return land; }
        static List<Lawn.Sprig> All(Lawn lawn) { var all = new List<Lawn.Sprig>(); var one = new List<Lawn.Sprig>(); for (int k = 0; k < lawn.Wide * lawn.Deep; k++) { lawn.Fill(k, one); all.AddRange(one); } return all; }

        [Test]
        public void GrassGrowsOnlyOnLevelMeadows()
        {
            var land = Land(); var lawn = new Lawn(land, land.Green, c => false); var one = new List<Lawn.Sprig>(); int n = 0;
            for (int k = 0; k < lawn.Wide * lawn.Deep; k++)
            {
                lawn.Fill(k, one); n += one.Count;
                foreach (var s in one)
                {
                    int i = k % lawn.Wide * Lawn.SIDE + s.Cell % Lawn.SIDE, j = k / lawn.Wide * Lawn.SIDE + s.Cell / Lawn.SIDE, c = land.Idx(i, j);
                    Assert.IsTrue(land.Green(c)); Assert.AreEqual(0, land.Bld[c]); Assert.AreEqual(0, land.Path[c]); Assert.Greater(s.Y, land.Heights[c] == 2 ? 1.1 : Turf.BEACH); Assert.AreEqual(i + .5, s.X, .5 + .28); Assert.AreEqual(j + .5, s.Z, .5 + .28); Assert.IsTrue(s.Size > .7 && s.Size < 1.3 && s.Wood >= 0 && s.Wood <= 1);
                }
                Assert.Less(one.Count, Lawn.SIDE * Lawn.SIDE * (13 + Lawn.MANY), "a mesh of 16-bit indices holds a patch");
            }
            Assert.Greater(n, 2000);
        }

        // step U983: the meadows of the lowlands have grass and flowers too, and there is a field of poppies and one of cornflowers; without the rule of the beach there are none
        [Test]
        public void FieldsOfPoppiesAndCornflowers()
        {
            var land = Land(); var turf = new Turf(land); land.Dry = null; for (int c = 0; c < land.N; c++) Assert.AreEqual(0, Glades.Rich(land, c, out _)); Assert.IsFalse(All(new Lawn(land, land.Green, c => false)).Any(s => s.Kind == Lawn.POPPY));
            land.Dry = turf.Dry; var all = All(new Lawn(land, land.Green, c => false)); int poppies = all.Count(s => s.Kind == Lawn.POPPY), blue = all.Count(s => s.Kind == Lawn.CORNFLOWER); Assert.Greater(poppies, 200); Assert.Greater(blue, 200); int low = 0, fields = 0;
            foreach (var s in all) if (s.Y < Turf.BEACH) low++; Assert.Greater(low, 2000);
            for (int c = 0; c < land.N; c++) { double rich = Glades.Rich(land, c, out int kind); if (rich <= 0) continue; fields++; Assert.LessOrEqual(rich, 1); Assert.IsTrue(kind == Lawn.POPPY || kind == Lawn.CORNFLOWER); Assert.IsTrue(land.Green(c)); Assert.AreEqual(0, land.Climate[c]); } Assert.That(fields, Is.InRange(80, 600));
        }

        [Test]
        public void ItIsTheSameInEveryGameAndNotEven()
        {
            var land = Land(); var a = All(new Lawn(land, land.Green, c => false)); var b = All(new Lawn(Land(), land.Green, c => false)); Assert.AreEqual(a.Count, b.Count); for (int k = 0; k < a.Count; k += 97) { Assert.AreEqual(a[k].X, b[k].X); Assert.AreEqual(a[k].Kind, b[k].Kind); }
            foreach (int kind in new[] { Lawn.GRASS, Lawn.DAISY, Lawn.BUTTERCUP, Lawn.CLOVER, Lawn.BELL }) Assert.IsTrue(a.Any(s => s.Kind == kind), "kind " + kind); int flowers = a.Count(s => s.Kind != Lawn.GRASS); Assert.Less(flowers, a.Count * .4); Assert.Greater(flowers, a.Count * .04);
            Assert.IsEmpty(All(new Lawn(land, land.Green, c => true)), "a land under the clouds");
        }

        [Test]
        public void APatchTellsWhatHasChanged()
        {
            var land = Land(); var lawn = new Lawn(land, land.Green, c => false); var one = new List<Lawn.Sprig>(); int k = 0; for (; ; k++) { lawn.Fill(k, one); if (one.Count > 60) break; }
            var was = new int[Lawn.SIDE * Lawn.SIDE]; Assert.IsTrue(lawn.State(k, was)); Assert.IsFalse(lawn.State(k, was)); int cell = one[0].Cell, before = one.Count, c = land.Idx(k % lawn.Wide * Lawn.SIDE + cell % Lawn.SIDE, k / lawn.Wide * Lawn.SIDE + cell / Lawn.SIDE);
            land.Bld[c] = 1; Assert.IsTrue(lawn.State(k, was)); Assert.AreEqual(0, was[cell]); lawn.Fill(k, one); Assert.IsFalse(one.Any(s => s.Cell == cell), "nothing under a house"); Assert.Less(one.Count, before);
            land.Bld[c] = 0; Assert.IsTrue(lawn.State(k, was)); Assert.AreNotEqual(0, was[cell]); int s0 = was[cell]; land.Heights[c]++; Assert.IsTrue(lawn.State(k, was)); Assert.AreNotEqual(s0, was[cell]); land.Heights[c]--;
        }

        [Test]
        public void TheSunnyPlacesAreEvenlySpread()
        {
            double sum = 0, lo = 1, hi = 0; for (int i = 0; i < 70; i++) for (int j = 0; j < 180; j++) { double s = Lawn.Sunny(i, j); sum += s; lo = Math.Min(lo, s); hi = Math.Max(hi, s); } Assert.AreEqual(.5, sum / (70 * 180), .06); Assert.Less(lo, .2); Assert.Greater(hi, .8);
        }
    }
}
