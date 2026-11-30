// Checks the opening of the island behind the clouds (step U24) against the running prototype: three shallow
// cells filled to level 2 (443, 444, 445) let the residents walk onto the island, afterChange() then parts its
// clouds and gives 10 wood and 10 stone, once; four more cells (874..877) reach the land on the east, whose clouds
// stay: a toast asks for the house of explorers, once.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DiscoveryTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Discovery disc; List<string> said;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            disc = new Discovery(land, lands, sites, works.Stock);
            said = new List<string>(); disc.Toast += m => said.Add(m);
        }

        [Test]
        public void AFilledStraitOpensTheIsland()
        {
            Assert.IsFalse(lands.Found);
            Assert.IsTrue(lands.Hidden(446), "the island's shore is under the clouds");
            int wood = works.Stock.Wood, stone = works.Stock.Stone;
            disc.AfterChange();
            Assert.IsFalse(lands.Found, "the strait is still water");
            Assert.AreEqual(0, said.Count);

            foreach (int c in new[] { 443, 444, 445 }) land.Heights[c] = 2;
            Assert.AreEqual(1, sites.Reach()[446], "reach(realH) gets onto the island");
            disc.AfterChange();
            Assert.IsTrue(lands.Found);
            Assert.IsFalse(lands.Hidden(446));
            Assert.AreEqual(wood + 10, works.Stock.Wood);
            Assert.AreEqual(stone + 10, works.Stock.Stone);
            CollectionAssert.AreEqual(new[] { Discovery.FoundText }, said);
            disc.AfterChange();
            Assert.AreEqual(wood + 10, works.Stock.Wood, "once");
        }

        [Test]
        public void TheEastAsksForExplorers()
        {
            foreach (int c in new[] { 443, 444, 445 }) land.Heights[c] = 2;
            disc.AfterChange();
            said.Clear();
            disc.AfterChange();
            Assert.AreEqual(0, said.Count);
            foreach (int c in new[] { 874, 875, 876, 877 }) land.Heights[c] = 2;
            disc.AfterChange();
            Assert.IsFalse(lands.FoundC, "the east's clouds do not part by themselves");
            CollectionAssert.AreEqual(new[] { Discovery.HintCText }, said);
            disc.AfterChange();
            Assert.AreEqual(1, said.Count, "hintC: once");
        }
    }
}
