// Checks the opening of the island behind the clouds (step U24) against the running prototype: three shallow
// cells filled to level 2 (443, 444, 445) let the residents walk onto the island, afterChange() then parts its
// clouds and gives 10 wood and 10 stone, once; four more cells (874..877) reach the land on the east, whose clouds
// stay: a toast asks for the house of explorers, once.
using System.Collections.Generic;
using System.Linq;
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

        // step U838: revealIsle(); without it the observatory stayed under its clouds for good
        [Test]
        public void TheWatchtowerShowsTheFarIslet()
        {
            var tower = sites.List.Find(b => b.T == "tower"); var obs = sites.List.Find(b => b.T == "obs"); int there = land.Idx(obs.I, obs.J); void Wait(double s) { for (double t = 0; t < s; t += .1) disc.Update(.1); }
            Assert.IsTrue(lands.Hidden(there)); Wait(20); Assert.IsFalse(lands.FoundD, "the tower is a ruin"); int mask = lands.VisibilityMask();
            tower.Ruin = false; tower.Done = false; Wait(20); Assert.IsFalse(lands.FoundD, "and now a building site");
            tower.Done = true; Wait(3); Assert.IsFalse(lands.FoundD, "its own message goes first"); Wait(4); Assert.IsTrue(lands.FoundD); Assert.IsFalse(lands.Hidden(there)); Assert.AreNotEqual(mask, lands.VisibilityMask());
            Wait(20); CollectionAssert.AreEqual(new[] { Discovery.IsleText }, said);
        }

        // in Glory's world too the islet lies near enough for a bridge
        // step U853: the journal's fifth and twelfth goals, with nothing but taps on the light cells: from the home island to the one behind the clouds, and from there to the land in the east
        [Test]
        public void TheLightCellsLeadThroughTheClouds()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); works.Stock.Wood = 999; var town = new Construction(land, lands, works); town.Campaign.Stage = 4;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); var bridges = new Bridges(land, lands, works.Stock); var disc = new Discovery(land, lands, town, works.Stock);
            int Ways(System.Func<int, bool> there, bool build) { var reach = town.Reach(); int n = 0; for (int c = 0; c < land.N; c++) if (reach[c] != 0) foreach (var r in bridges.From(c % land.W, c / land.W)) if (there(bridges.End(r.Br)) && reach[bridges.End(r.Br)] == 0) { n++; if (build) { Assert.IsTrue(bridges.Build(r)); return n; } } return n; }
            Assert.IsFalse(lands.Found); Assert.Greater(Ways(c => lands.RegionB[c] != 0, false), 5); Ways(c => lands.RegionB[c] != 0, true); disc.AfterChange(); Assert.IsTrue(lands.Found, "the clouds part");
            Assert.Greater(Ways(c => lands.RegionC[c] != 0, true), 0, "and on to the east"); var on = town.Reach(); Assert.IsTrue(System.Linq.Enumerable.Range(0, land.N).Any(c => lands.RegionC[c] != 0 && land.Heights[c] >= 2 && on[c] != 0));
        }

        [Test]
        public void ABridgeReachesTheIslet()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); lands.Found = lands.FoundC = lands.FoundD = true;
            var bridges = new Bridges(land, lands, new Stock { Wood = 900 }); int ways = 0, cells = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (lands.RegionD[c] == 0 || land.Heights[c] < 2) continue; cells++; int i = c % land.W, j = c / land.W;
                for (int d = 2; d <= Bridges.MAX + 1; d++) foreach (var (x, z) in new[] { (i - d, j), (i + d, j), (i, j - d), (i, j + d) }) if (land.Inb(x, z) && lands.RegionD[land.Idx(x, z)] == 0 && bridges.Check(x, z, i, j).Ok) ways++;
            }
            Assert.Greater(cells, 6); Assert.Greater(ways, 0, "of " + cells);
        }
    }
}
