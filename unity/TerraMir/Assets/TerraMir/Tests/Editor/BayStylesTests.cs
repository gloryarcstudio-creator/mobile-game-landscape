// Checks the bay house designs of step U100 against the prototype's B[k] (made from bayDesigns, bayStyleNames and bayUp),
// bayLock, the 'place' branch of confirmOp, finishBuilding, popCap and save/load: the forest house with the woodcutters'
// lodge, the stone house once stone is known, a level-2 design once such a house was upgraded on the map; a design builds
// a house of its style and level, a level-2 one gives its places only when finished and licenses its style; the houses'
// meshes are GEO.bay_<style><level>_v<n> (goldens from the running prototype).
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BayStylesTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Bay bay;

        [SetUp]
        public void SetUp() { (land, lands, works, sites, folk, bay) = NewGame(); }

        static (LandShape, Lands, Earthworks, Construction, Folk, Bay) NewGame()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            var land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            var sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            var bay = new Bay(land, sites, works.Stock) { Folk = folk };
            folk.Bay = bay;
            works.Stock.Wood = 60; works.Stock.Stone = 60;
            return (land, lands, works, sites, folk, bay);
        }

        // B[k]: name|wood|planks|stone|time|desc
        static readonly Dictionary<string, string> KINDS = new Dictionary<string, string>
        {
            { "house", "Дом с крыльцом|4|0|0|5|Два места для жителей. Можно надстроить мансарду." },
            { "bayForest", "Лесной сруб|5|0|0|6|Два места. Дом можно улучшить." },
            { "bayStone", "Дом каменщика|0|0|6|6|Два места. Дом можно улучшить." },
            { "bayAttic", "Дом с мансардой|10|0|0|6|Готовый улучшенный дом на четверых." },
            { "bayForest2", "Лесной теремок|12|0|0|6|Готовый улучшенный дом на четверых." },
            { "bayStone2", "Каменный особняк|0|0|14|6|Готовый улучшенный дом на четверых." },
        };
        const string UP = "Сначала улучшите такой дом на карте";

        [Test]
        public void TheDesignsAreThePrototypes()
        {
            foreach (var kv in KINDS)
            {
                var d = Construction.Kinds[kv.Key];
                Assert.AreEqual(kv.Value, string.Join("|", d.Name, d.Wood, d.Planks, d.Stone, d.Time, d.Desc), kv.Key);
            }
            // PLACE's order (with the stilt houses of step U101)
            CollectionAssert.AreEqual(new[] { "house", "bayForest", "bayStone", "bayStilt", "bayAttic", "bayForest2", "bayStone2", "bayStilt2", "lumber" }, new List<string>(Construction.Menu).GetRange(0, 9));
            Assert.AreEqual("forest", Construction.Designs["bayForest2"].Style); Assert.AreEqual(2, Construction.Designs["bayForest2"].Level);
            Assert.AreEqual("cottage", Construction.Designs["bayAttic"].Style); Assert.AreEqual(1, Construction.Designs["house"].Level);
        }

        [Test]
        public void TheLocksAreThePrototypes()
        {
            // lockReason(k) in a new game
            Assert.AreEqual("", sites.LockReason("house"));
            Assert.AreEqual("Откроется у лесорубов", sites.LockReason("bayForest"));
            Assert.AreEqual("Сначала постройте каменоломню", sites.LockReason("bayStone"));
            foreach (var k in new[] { "bayAttic", "bayForest2", "bayStone2" }) Assert.AreEqual(UP, sites.LockReason(k), k);
            // a finished lodge, stone known, a cottage and a forest house upgraded, the boardwalk mended
            var lodge = new Building { T = "lumber", I = 30, J = 30, Done = true, Prog = 1 };
            sites.List.Add(lodge);
            bay.Stones = true; bay.Licensed.Add("cottage"); bay.Licensed.Add("forest"); bay.StiltPlan = true;
            foreach (var k in new[] { "house", "bayForest", "bayStone", "bayAttic", "bayForest2" }) Assert.AreEqual("", sites.LockReason(k), k);
            Assert.AreEqual(UP, sites.LockReason("bayStone2"));
            bay.Licensed.Remove("forest");
            Assert.AreEqual(UP, sites.LockReason("bayForest2"));
            bay.Stones = false;
            Assert.AreEqual("Сначала постройте каменоломню", sites.LockReason("bayStone"));
            sites.List.Remove(lodge);
            Assert.AreEqual("Откроется у лесорубов", sites.LockReason("bayForest"));
        }

        [Test]
        public void PopCapCountsANewTierHouseWhenItIsFinished()
        {
            // popCap() in the prototype: 5, a forest design at level 2 being built 5, finished 9, a stone house upgrading 11
            Assert.AreEqual(5, Folk.START_FOLK);
            Assert.AreEqual(5, sites.PopCap());
            var h1 = new Building { T = "house", Style = "forest", NewTier = true, I = 2, J = 20, Lvl = 2 };
            sites.List.Add(h1);
            Assert.AreEqual(5, sites.PopCap());
            h1.Done = true; h1.Prog = 1; h1.NewTier = false;
            Assert.AreEqual(9, sites.PopCap());
            sites.List.Add(new Building { T = "house", Style = "stone", I = 5, J = 20, Prog = .5, Lvl = 2 });
            Assert.AreEqual(11, sites.PopCap());
        }

        [Test]
        public void ADesignBuildsAHouseOfItsStyleAndLevel()
        {
            sites.List.Add(new Building { T = "lumber", I = 30, J = 30, Done = true, Prog = 1 });
            bay.Licensed.Add("forest");
            Assert.IsTrue(sites.SuggestSpot("house", out int i, out int j));
            Assert.AreEqual("", sites.PlaceCheck(i, j, "bayForest2"));
            int wood = works.Stock.Wood;
            var b = sites.Place(i, j, "bayForest2");
            Assert.IsNotNull(b);
            Assert.AreEqual("house", b.T); Assert.AreEqual("forest", b.Style); Assert.AreEqual(2, b.Lvl);
            Assert.IsTrue(b.NewTier); Assert.IsFalse(b.Done);
            Assert.AreEqual(wood - 12, works.Stock.Wood, "B.bayForest2 costs 12 wood");
            Assert.AreEqual(5, sites.PopCap(), "no places before it is finished");
            Assert.AreEqual("bld_house_forest2_v" + Construction.HouseVariant(i, j), Construction.MeshName(b.T, b.I, b.J, b.Lvl, b.Style));
            bay.Licensed.Remove("forest");
            b.Prog = 1; sites.Finish(b);
            Assert.IsFalse(b.NewTier);
            Assert.IsTrue(bay.Licensed.Contains("forest"), "finishBuilding: bay.licensed[style] = true");
            Assert.AreEqual(9, sites.PopCap());
            Assert.IsNull(Construction.UpCost(b), "a level-2 house has no next level");
            // a plain house keeps the cottage
            Assert.IsTrue(sites.SuggestSpot("house", out int i2, out int j2));
            var c = sites.Place(i2, j2, "house");
            Assert.AreEqual("cottage", c.Style); Assert.AreEqual(1, c.Lvl); Assert.IsFalse(c.NewTier);
        }

        [Test]
        public void TheMeshesAreThePrototypes()
        {
            Assert.AreEqual("bld_house_stone1_v0", Construction.MeshName("bayStone", 4, 4));     // GEO[k] = GEO['bay_' + style + level]
            Assert.AreEqual("bld_house2_v0", Construction.MeshName("bayAttic", 4, 4));
            Assert.AreEqual("bld_house_forest1_v0", Construction.MeshName("bayForest", 4, 4));
            for (int i = 3; i < 9; i++)
            {
                int v = Construction.HouseVariant(i, 7);
                Assert.AreEqual("bld_house_v" + v, Construction.MeshName("house", i, 7));
                Assert.AreEqual("bld_house_v" + v, Construction.MeshName("house", i, 7, 1, "cottage"));
                Assert.AreEqual("bld_house2_v" + v, Construction.MeshName("house", i, 7, 2, "cottage"));
                Assert.AreEqual("bld_house_stone2_v" + v, Construction.MeshName("house", i, 7, 2, "stone"));
                Assert.AreEqual("bld_house_stilt1_v" + v, Construction.MeshName("house", i, 7, 1, "stilt"));
            }
            // the vertices of GEO.bay_<style><level>_v<n> in the prototype
            var want = new Dictionary<string, int>
            {
                { "forest1_v0", 6744 }, { "forest1_v1", 6624 }, { "forest1_v2", 6816 }, { "forest2_v0", 10800 }, { "forest2_v1", 10680 }, { "forest2_v2", 10872 },
                { "stone1_v0", 4980 }, { "stone1_v1", 5088 }, { "stone1_v2", 4980 }, { "stone2_v0", 8928 }, { "stone2_v1", 9036 }, { "stone2_v2", 8928 },
                { "stilt1_v0", 4668 }, { "stilt1_v1", 4920 }, { "stilt1_v2", 4884 }, { "stilt2_v0", 6336 }, { "stilt2_v1", 6588 }, { "stilt2_v2", 6552 },
            };
            var got = new Dictionary<string, int>();
            foreach (var m in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/housemesh").bytes))
            {
                Assert.AreEqual(m.Pos.Length, m.Col.Length, m.Type);
                got[m.Type] = m.N;
            }
            Assert.AreEqual(want.Count, got.Count);
            foreach (var kv in want) Assert.AreEqual(kv.Value, got["bld_house_" + kv.Key], kv.Key);
        }

        [Test]
        public void TheSaveKeepsTheLicencesAndANewTierHouse()
        {
            bay.Licensed.Add("forest"); bay.Licensed.Add("stone");
            var h = new Building { T = "house", Style = "stone", NewTier = true, I = 15, J = 13, Lvl = 2 };
            sites.List.Add(h);
            var s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(SaveGame.Capture(land, lands, works, sites, folk)));
            var (land2, lands2, works2, sites2, folk2, bay2) = NewGame();
            Assert.IsTrue(SaveGame.Apply(s, land2, lands2, works2, sites2, folk2));
            CollectionAssert.AreEquivalent(new[] { "forest", "stone" }, bay2.Licensed);
            var h2 = sites2.List.Find(b => b.T == "house" && b.I == 15 && b.J == 13);
            Assert.IsNotNull(h2);
            Assert.AreEqual("stone", h2.Style); Assert.AreEqual(2, h2.Lvl); Assert.IsTrue(h2.NewTier); Assert.IsFalse(h2.Done);
            Assert.AreEqual(sites.PopCap(), sites2.PopCap());
        }
    }
}
