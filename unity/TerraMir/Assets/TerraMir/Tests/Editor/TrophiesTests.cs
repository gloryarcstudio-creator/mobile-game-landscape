// Step U1280: the rewards of the collections (Core/Trophies, Core/Trophyware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class TrophiesTests
    {
        LandShape land; Construction town; Decor decor;

        static LandShape World(string name) => LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/" + name).text));
        static Decor Of(LandShape land, Construction town, Lands lands) => new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town);
        void Begin(string name) { var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/" + name).text); land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))); decor = Of(land, town, lands); }
        // the shelves with so many things on the one called key
        static Curios Filled(string key, int many) { var all = Curios.Of(new Geodebook(), new Catch(), k => false, new Berrybook(), new Jambook(), new Mowbook(), new Fables.Heard(), new Skybook(), new Honeybook(), new Catbook(), new Woofbook(), new Beaconbook(), new Seekbook(), new Artbook()); foreach (var s in all.Shelves) if (s.Key == key || key == "all") for (int k = 0; k < s.List.Count; k++) { var c = s.List[k]; c.Has = k < many; s.List[k] = c; } return all; }

        [Test]
        public void EveryShelfHasOneAndEachIsToldOf()
        {
            var shelves = Filled("", 0).Shelves; Assert.AreEqual(shelves.Count + 1, Trophies.LIST.Length); CollectionAssert.AreEquivalent(shelves.Select(s => s.Key).Append(Trophies.CARDS), Trophies.LIST.Select(q => q.Of)); foreach (var s in shelves) Assert.That(Trophies.Asks(Trophies.For(s.Key), s.List.Count), Is.InRange(2, s.List.Count - 1), s.Title);
            foreach (var q in Trophies.LIST) { Assert.That(q.Name.Length, Is.InRange(6, 20), q.Name); Assert.That(q.Says.Length, Is.InRange(20, 62), q.Says); Assert.IsTrue(q.Says.EndsWith("."), q.Says); Assert.IsTrue(Trophies.Is(q.T) && Statues.Single(q.T) && !Statues.Is(q.T) && !Souvenirs.Is(q.T) && q.T <= byte.MaxValue); } Assert.AreEqual(Trophies.LIST.Length, Trophies.LIST.Select(q => q.Key).Distinct().Count());
            Assert.AreEqual("", Trophies.Left(0, 7, 34)); Assert.AreEqual("ещё 2 до награды", Trophies.Left(0, 5, 34)); Assert.AreEqual("ещё 6 до награды", Trophies.Left(Trophies.For("stone"), 0, 12)); StringAssert.Contains("Фонтан", Trophies.Said(new List<int> { Trophies.For("fish") })); StringAssert.EndsWith("3", Trophies.Said(new List<int> { 1, 2, 3 }));
        }

        [Test]
        public void HalfAShelfBringsIt()
        {
            Begin("world-u455"); int fish = Trophies.For("fish"), need = Trophies.Asks(fish, Catch.KINDS.Length); Assert.IsNull(Trophies.Give(decor, land, null, 0)); Assert.IsNull(Trophies.Give(decor, land, Filled("fish", need - 1), 6)); CollectionAssert.AreEqual(new[] { fish }, Trophies.Give(decor, land, Filled("fish", need), 6)); Assert.AreEqual(1, decor.Rare("tr_fount")); Assert.IsNull(Trophies.Give(decor, land, Filled("fish", need + 2), 6), "there is one of each");
            CollectionAssert.AreEqual(new[] { 0 }, Trophies.Give(decor, land, Filled("fish", need), 7), "a week of postcards"); var shelf = Shelves.Of(decor, 1, true).Single(q => q.Name == Trophies.SHELF); Assert.AreEqual(2, shelf.Things.Count); Assert.IsTrue(shelf.Fresh);
            // it is put down, turned, taken away, and does not come twice
            int c = Enumerable.Range(0, land.N).First(q => decor.Spot(q, 10) == ""); Assert.IsTrue(decor.Place(c, "tr_fount")); Assert.AreEqual(0, decor.Rare("tr_fount")); Assert.IsNull(Trophies.Give(decor, land, Filled("fish", need), 7)); StringAssert.Contains("коллекцию", decor.Lack("tr_fount")); Assert.AreEqual(0, land.DecorTurn(c), "it shows its face"); Assert.AreEqual(2, Shelves.Of(decor, 1, true).Single(q => q.Name == Trophies.SHELF).Things.Count); Assert.IsTrue(decor.Turn(c)); Assert.IsTrue(decor.Remove(c)); Assert.AreEqual(1, decor.Rare("tr_fount"));
            Assert.AreEqual(Trophies.LIST.Length - 2, Trophies.Give(decor, land, Filled("all", 99), 34).Count);
        }

        [Test]
        public void TheWorldsOfThePageKnowNothingOfThem() { Begin("world"); Assert.Less(land.ArtRevision, 455); Assert.IsFalse(decor.Kinds.ContainsKey("tr_post")); Assert.IsNull(Trophies.Give(decor, land, Filled("all", 99), 34)); Assert.IsFalse(Shelves.Of(decor, 1, true).Any(q => q.Name == Trophies.SHELF)); }

        [Test]
        public void EachIsWholeAndStaysInItsCell([NUnit.Framework.Range(0, 13)] int k)
        {
            var s = Trophies.LIST[k]; var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Trophy(k, p, n, c, t); Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(0, t.Count % 3); Assert.Less(t.Count / 3, 20000, s.Key); Assert.Less(t.Max(), p.Count / 3); double low = 9, high = -9, wide = 0; for (int i = 0; i < p.Count; i += 3)
            {
                wide = Math.Max(wide, Math.Max(Math.Abs(p[i]), Math.Abs(p[i + 2]))); low = Math.Min(low, p[i + 1]); high = Math.Max(high, p[i + 1]); Assert.AreEqual(1, Math.Sqrt(n[i] * n[i] + n[i + 1] * n[i + 1] + n[i + 2] * n[i + 2]), 1e-3, s.Key + " normal"); for (int q = 0; q < 3; q++) Assert.IsTrue(c[i + q] >= 0 && c[i + q] <= 1, s.Key + " colour");
            }
            Assert.Less(wide, .5, s.Key); Assert.Less(low, 0, "it stands in the ground, not on it"); Assert.That(high, Is.InRange(.45, 1.0), s.Key); var deep = new List<double>(); Herds.Trophy(k, deep, new List<double>(), new List<double>(), new List<int>(), Statues.DEEP_IN); Assert.AreEqual(p.Count, deep.Count, s.Key); double under = 9; for (int i = 1; i < deep.Count; i += 3) under = Math.Min(under, deep[i]); Assert.Less(under, -.30, s.Key + " reaches deep enough");
        }
    }
}
