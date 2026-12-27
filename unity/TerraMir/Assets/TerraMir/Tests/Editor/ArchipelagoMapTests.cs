// The map of the archipelago in the campaign's «Острова» tab (step U704): the lands lie where they are, a touch finds them, and what is not open yet is
// under clouds.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ArchipelagoMapTests
    {
        // step U980: the houses of the neighbouring settlements are taken cells, for every scene that asks and after every count of the buildings, and the map shows their roofs
        [Test]
        public void TheHousesOfTheNeighbours()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var town = LandShape.FromWorld(w); var open = Lands.FromWorld(w, town); int n = 0; for (int k = 0; k < open.Open.Length; k++) open.Open[k] = true;
            for (int q = 0; q < 2; q++) { n = 0; for (int c = 0; c < town.N; c++) { Assert.AreEqual(town.NeighbourAt(c), town.Bld[c] == LandShape.THEIRS); if (town.NeighbourAt(c)) n++; } new Construction(town, open, new Earthworks(town, open, new LandSurface(town))).IndexBuildings(); }
            Assert.AreEqual(town.Neighbours.Length * 4, n, "two cells wide each"); var img = ArchipelagoMap.Paint(town, open);
            foreach (var h in town.Neighbours) { var p = At(img, h.i + .6, h.j + .6); int land = town.Protected[town.Idx(h.i, h.j)]; if (land == 2) Assert.Greater(p.R, p.B + 60, "straw"); else if (land == 4) Assert.Greater(p.B, 190, "snow"); else Assert.Greater(p.B, p.R + 40, "blue boards"); }
            // the brook runs where it did, under the porches of two huts, but no fish leaps there and no dipper bobs
            var brook = new Brook(town, open); brook.Build(); int under = 0; for (int k = 0; k < brook.Pts.Count; k++) if (brook.Under(k)) under++; Assert.Greater(under, 10); var fish = new Trout(open, brook); fish.Spots(); Assert.GreaterOrEqual(fish.Sp.Count, 2); foreach (var q in fish.Sp) Assert.IsFalse(brook.Under(q.Kt) || brook.Under(q.Kb));
            var bird = new Dipper(open, brook); bird.Spots(); Assert.GreaterOrEqual(bird.Sp.Count, 4); foreach (var q in bird.Sp) Assert.IsFalse(brook.Under(q.K));
        }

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

        // step U827: the illustration
        [Test]
        public void TheCoastHasASandyRimAndTheSeaGrowsDeeper()
        {
            var img = ArchipelagoMap.Paint(land, lands); int c = -1; for (int j = 8; j < 18 && c < 0; j++) for (int i = 14; i < 24; i++) { int k = land.Idx(i, j); if (land.Heights[k] == 2 && land.Heights[k + 1] < 2 && land.Heights[k + 2] < 2 && land.Bld[k] == 0 && land.Obj[k] == 0 && land.Path[k] == 0) { c = k; break; } }
            Assert.GreaterOrEqual(c, 0); var sand = At(img, c % land.W + .5, c / land.W + .5); Assert.Greater(sand.R, sand.B + 40, "sand"); Assert.Greater(sand.R, 200);
            var shoal = At(img, c % land.W + 2.5, c / land.W + .5); var open = At(img, 35, 76.5); Assert.Greater(shoal.G, open.G + 15, "lighter by the shore");
        }

        [Test]
        public void ARoofAndABridgeAreSeen()
        {
            var bare = ArchipelagoMap.Paint(land, lands); int c = land.Idx(12, 13); for (int q = 0; q < 2; q++) for (int t = 0; t < 2; t++) { land.Bld[c + q * land.W + t] = 200; land.Obj[c + q * land.W + t] = 0; } land.BridgeAt[land.Idx(35, 76)] = 1; var img = ArchipelagoMap.Paint(land, lands);
            Assert.AreNotEqual(At(bare, 13, 13.5), At(img, 13, 13.5), "a roof"); var north = At(img, 13, 13.5); var south = At(img, 13, 14.5); Assert.Greater(north.R + north.G + north.B, south.R + south.G + south.B + 40, "its slope to the light is lighter"); var deck = At(img, 35.5, 76.5); Assert.Greater(deck.R, deck.B + 40, "a bridge is of wood");
        }

        // it is painted beside the game, so what the game does meanwhile must not show
        [Test]
        public void WhatWasTakenIsWhatIsPainted()
        {
            var now = ArchipelagoMap.Paint(land, lands); var art = new ChartArt().Take(land, lands); for (int c = 0; c < land.N; c++) { land.Obj[c] = 0; land.Bld[c] = 0; land.Heights[c] = 3; } Assert.IsTrue(System.Linq.Enumerable.SequenceEqual(now, art.Paint()));
        }

        [Test]
        public void ItIsPaintedInAMoment()
        {
            long take = long.MaxValue, paint = long.MaxValue; var t = new System.Diagnostics.Stopwatch();   // the better of two, for a builder that is busy with something else
            for (int n = 0; n < 2; n++) { t.Restart(); var art = new ChartArt().Take(land, lands); take = System.Math.Min(take, t.ElapsedMilliseconds); art.Paint(); paint = System.Math.Min(paint, t.ElapsedMilliseconds); }
            TestContext.WriteLine("taken in " + take + " ms, painted in " + paint + " ms"); Assert.Less(take, 100); Assert.Less(paint, 4000);
        }
    }
}
