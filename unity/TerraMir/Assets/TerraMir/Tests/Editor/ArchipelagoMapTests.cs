// The map of the archipelago in the campaign's «Острова» tab (step U704): the lands lie where they are, a touch finds them, and what is not open yet is
// under clouds.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ArchipelagoMapTests
    {
        LandShape land; Lands lands;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land);
        }

        (int R, int G, int B) At(byte[] img, double x, double z)
        {
            int w = land.W * ArchipelagoMap.S, px = (int)(x * ArchipelagoMap.S), py = land.H * ArchipelagoMap.S - 1 - (int)(z * ArchipelagoMap.S), o = (py * w + px) * 4; return (img[o], img[o + 1], img[o + 2]);
        }

        [Test]
        public void ATouchFindsTheLand()
        {
            for (int k = 0; k < Voyage.LANDS.Length; k++) Assert.AreEqual(k, ArchipelagoMap.At(land, ArchipelagoMap.X(k), ArchipelagoMap.Z(k)), "the middle of land " + k);
            Assert.AreEqual(7, ArchipelagoMap.At(land, 20, 150)); Assert.AreEqual(8, ArchipelagoMap.At(land, 55, 160)); Assert.AreEqual(-1, ArchipelagoMap.At(land, 35, 74), "open sea"); Assert.AreEqual(-1, ArchipelagoMap.At(land, -3, 20));
        }

        [Test]
        public void WhatIsNotOpenLiesUnderClouds()
        {
            var img = ArchipelagoMap.Paint(land, lands); Assert.AreEqual(land.N * ArchipelagoMap.S * ArchipelagoMap.S * 4, img.Length);
            var bay = At(img, 7, 13); Assert.Greater(bay.G, bay.B + 25, "the home island is green"); var sea = At(img, 35, 76.5); Assert.Greater(sea.B, sea.R + 60, "the sea is blue");
            var far = At(img, 12, 88); Assert.Greater(System.Math.Min(far.R, System.Math.Min(far.G, far.B)), 185, "clouds over the Far land");
            lands.Open[5] = true; img = ArchipelagoMap.Paint(land, lands); far = At(img, 12, 88); Assert.Greater(far.G, far.R + 40, "its jungle is seen"); var warm = At(img, 20, 150); Assert.Greater(warm.R, 185, "the next land is not");
        }

        [Test]
        public void EveryLandHasItsWordsAndGift()
        {
            Assert.AreEqual(Voyage.LANDS.Length, ArchipelagoMap.ABOUT.Length); Assert.AreEqual("дерево 12, еда 12", ArchipelagoMap.Gift(1)); for (int k = 1; k < 9; k++) Assert.IsNotEmpty(ArchipelagoMap.Gift(k));
        }

        [Test]
        public void ItIsPaintedInAMoment()
        {
            ArchipelagoMap.Paint(land, lands); var t = System.Diagnostics.Stopwatch.StartNew(); ArchipelagoMap.Paint(land, lands); t.Stop(); TestContext.WriteLine("painted in " + t.ElapsedMilliseconds + " ms"); Assert.Less(t.ElapsedMilliseconds, 400);
        }
    }
}
