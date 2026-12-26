using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U940: pollen, dust, spores and snowflakes drift where the ground is of their kind
    public class MotesTests
    {
        static LandShape Land() => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text));

        [Test]
        public void EachKindHasItsPlaces()
        {
            var land = Land(); var b = Motes.Places(land, null); Assert.AreEqual(land.N * Motes.KINDS, b.Length); Assert.AreEqual(Motes.KINDS, Motes.EACH.Length); Assert.AreEqual(Motes.KINDS, Motes.PAINT.Length);
            int At(int i, int j, Motes.Kind k) => b[land.Idx(i, j) * Motes.KINDS + (int)k]; Assert.Greater(At(15, 14, Motes.Kind.Meadow), 200); Assert.Greater(At(59, 14, Motes.Kind.Snow), 200); Assert.Greater(At(18, 86, Motes.Kind.Jungle), 200); Assert.AreEqual(0, At(15, 14, Motes.Kind.Snow)); Assert.AreEqual(0, At(59, 14, Motes.Kind.Meadow));
            for (int k = 0; k < Motes.KINDS; k++) Assert.Greater(Enumerable.Range(0, land.N).Count(c => b[c * Motes.KINDS + k] > 100), 60, ((Motes.Kind)k).ToString()); for (int c = 0; c < land.N; c++) Assert.LessOrEqual(Enumerable.Range(0, Motes.KINDS).Sum(k => b[c * Motes.KINDS + k]), 257);
            bool Alone(int c) { for (int z = -1; z <= 1; z++) for (int x = -1; x <= 1; x++) { int i = c % land.W + x, j = c / land.W + z; if (i >= 0 && i < land.W && j >= 0 && j < land.H && land.Heights[land.Idx(i, j)] >= 2) return false; } return true; }
            var sea = Enumerable.Range(0, land.N).Where(Alone).ToArray(); Assert.Greater(sea.Length, 1000); Assert.IsTrue(sea.All(c => Enumerable.Range(0, Motes.KINDS).All(k => b[c * Motes.KINDS + k] == 0)), "none over the open sea");
        }

        [Test]
        public void NoneOverALandUnderTheClouds() { var land = Land(); Assert.IsTrue(Motes.Places(land, c => true).All(v => v == 0)); int one = land.Idx(15, 14); Assert.AreEqual(0, Motes.Places(land, c => c == one).Skip(one * Motes.KINDS).Take(Motes.KINDS).Sum(v => v)); }

        // nothing on the island is higher than the picture of the ground can say, and over the water they keep above it
        [Test]
        public void TheyDriftOverTheGround()
        {
            var land = Land(); var g = Motes.Ground(land); double most = 0; for (int c = 0; c < land.N; c++) { double y = land.SampleY(c % land.W + .5, c / land.W + .5); most = Math.Max(most, y); Assert.AreEqual(Math.Max(LandShape.WATER, y), g[c] / 255.0 * Motes.TALL, .03); }
            Assert.Less(most, Motes.TALL - .5);
        }

        [Test]
        public void WhenTheyAreSeen()
        {
            Assert.AreEqual(1, Motes.Much(0, 20, 0), 1e-9); Assert.AreEqual(1, Motes.Much(0, 60, 1), 1e-9); Assert.AreEqual(0, Motes.Much(1, 20, 0), 1e-9); Assert.AreEqual(0, Motes.Much(0, 60, 0), 1e-9); Assert.AreEqual(0, Motes.Much(0, 20, .5), 1e-9);
            foreach (Motes.Kind k in Enum.GetValues(typeof(Motes.Kind))) Assert.AreEqual(1, Motes.Left(k, 0), 1e-9); Assert.AreEqual(0, Motes.Left(Motes.Kind.Meadow, 1), 1e-9); Assert.AreEqual(0, Motes.Left(Motes.Kind.Sand, .7), 1e-9); Assert.Greater(Motes.Left(Motes.Kind.Jungle, 1), .8); Assert.Greater(Motes.Shine(Motes.Kind.Jungle, 1), 1.5); Assert.AreEqual(1, Motes.Shine(Motes.Kind.Snow, 1), 1e-9);
            var way = new double[2]; Motes.Drift(way, Math.PI / 2, 1, .1); Assert.Greater(way[0], .01); Assert.AreEqual(0, way[1], 1e-9); double at = way[0]; Motes.Drift(way, Math.PI / 2, 1, 100); Assert.AreEqual(at * 2, way[0], 1e-9, "a long stop is no gust");
        }

        // the sea keeps its glints for an eye near the water
        [Test]
        public void ThePathOfTheLightIsForAWalk() { Assert.AreEqual(1, Heaven.Near(7), 1e-9); Assert.AreEqual(0, Heaven.Near(16), 1e-9); Assert.Less(Heaven.Near(14), .3); }
    }
}
