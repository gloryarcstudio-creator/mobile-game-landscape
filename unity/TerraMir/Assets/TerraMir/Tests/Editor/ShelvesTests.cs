// The showcase of decorations (step U781): which shelves there are, what stands on them early and late, the curiosities from the ship, how many
// of each kind stand on the islands and how many cards fit beside each other.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ShelvesTests
    {
        LandShape land; Decor decor;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))));
        }

        [Test]
        public void EveryDecorationStandsOnOneShelf()
        {
            var all = Shelves.Of(decor, 1, true);
            CollectionAssert.AreEqual(decor.Set.groups.Select(g => g.name).ToArray(), all.Select(s => s.Name).ToArray());
            var things = all.SelectMany(s => s.Things).Select(d => d.k).ToList();
            CollectionAssert.AllItemsAreUnique(things);
            CollectionAssert.AreEquivalent(decor.Set.kinds.Where(d => !d.rare).Select(d => d.k).ToList(), things);
        }

        [Test]
        public void BeforeTheFirstFishOnlySimpleThings()
        {
            var early = Shelves.Of(decor, 0, false); Assert.IsNotEmpty(early);
            foreach (var s in early) { Assert.IsNotEmpty(s.Things, s.Name); foreach (var d in s.Things) Assert.IsTrue(d.stone == 0 && d.planks == 0, d.name); }
            Assert.Greater(Shelves.Of(decor, 0, true).Sum(s => s.Things.Count), early.Sum(s => s.Things.Count));
        }

        [Test]
        public void CuriositiesInStoreComeFirst()
        {
            string key = TradeShip.RARE[1]; decor.RareN[key] = 2;
            var all = Shelves.Of(decor, 1, true);
            Assert.AreEqual(Shelves.RARE, all[0].Name); CollectionAssert.AreEqual(new[] { key }, all[0].Things.Select(d => d.k).ToArray());
            decor.RareN.Clear(); Assert.AreNotEqual(Shelves.RARE, Shelves.Of(decor, 1, true)[0].Name);
        }

        [Test]
        public void AShelfWithSomethingNewIsMarked()
        {
            foreach (var s in Shelves.Of(decor, 1, true)) Assert.AreEqual(s.Things.Any(d => decor.IsNew(d.k)), s.Fresh, s.Name);
            Assert.IsTrue(Shelves.Of(decor, 1, true).Any(s => s.Fresh));
        }

        [Test]
        public void CountsWhatStandsOnTheIslands()
        {
            var was = Shelves.Standing(land); int well = decor.Kinds["well"].t; was.TryGetValue(well, out int before);
            int n = 0; for (int c = 0; c < land.N && n < 3; c++) if (land.Obj[c] == 0) { land.Obj[c] = (byte)well; n++; }
            Assert.AreEqual(before + 3, Shelves.Standing(land)[well]);
            Assert.IsFalse(Shelves.Standing(land).Keys.Any(t => t < 10));
        }

        [Test]
        public void CardsBesideEachOther()
        {
            Assert.AreEqual(5, Shelves.Across(892, 8, 164)); Assert.AreEqual(2, Shelves.Across(100, 8, 164));
            for (int w = 340; w < 1200; w += 7) { int n = Shelves.Across(w, 8, 164); Assert.GreaterOrEqual((w - 8f * (n - 1)) / n, 164f); Assert.Less((w - 8f * n) / (n + 1), 164f); }
        }
    }
}
